using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using Entidades;
using Microsoft.Data.SqlClient;

namespace Datos
{
    // RF-06 + RF-07: ciclo de vida de una compra. Cada operación es una sola transacción:
    // reservar, confirmar y liberar no pueden dejar media compra escrita.
    //
    // Compras.ReservaVence indica si la compra retiene cupo: con valor, sus entradas Pendiente
    // están sumadas en Sectores.CantidadReservada; en NULL, el cupo ya se devolvió (pago
    // rechazado, RN-32) y un reintento tiene que volver a reservar.
    //
    // RN-29: la devolución pasa entradas Confirmada a Reembolsada. TotalPagado no se toca: es lo
    // que el cliente pagó. Lo devuelto se acumula en MontoReembolsado.
    internal sealed class RepositorioCompras : RepositorioBase
    {
        private static RepositorioCompras _instance;

        public static RepositorioCompras Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new RepositorioCompras();
                }
                return _instance;
            }
        }

        private RepositorioCompras() { }

        internal long EntradasActivasPorEvento(int usuario, int evento)
        {
            using (var conexion = AbrirConexion())
                return EntradasActivasPorEvento(usuario, evento, 0, conexion, null);
        }

        private long EntradasActivasPorEvento(int usuario, int evento, int excluirCompra, SqlConnection conexion, SqlTransaction transaccion)
        {
            const string consulta = "SELECT COALESCE(SUM(CAST(e.CantidadVendida AS BIGINT)),0) "
                + "FROM Entradas e JOIN Compras c ON c.ID=e.ID_Compra "
                + "WHERE c.ID_Usuario=@Usuario AND e.ID_Evento=@Evento AND c.ID<>@Excluir "
                + "AND ((c.Estado='Confirmada' AND e.Estado='Confirmada') "
                + "OR (c.Estado='Pendiente' AND e.Estado='Pendiente' AND c.ReservaVence>GETDATE()))";
            using (var comando = CrearComando(conexion, consulta, transaccion))
            {
                AgregarParametro(comando, "@Usuario", usuario);
                AgregarParametro(comando, "@Evento", evento);
                AgregarParametro(comando, "@Excluir", excluirCompra);
                return Convert.ToInt64(comando.ExecuteScalar());
            }
        }

        private void BloquearReservasDeCliente(int usuario, SqlConnection conexion, SqlTransaction transaccion)
        {
            const string consulta = "DECLARE @Codigo int; EXEC @Codigo=sys.sp_getapplock "
                + "@Resource=@Recurso,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000; SELECT @Codigo;";
            using (var comando = CrearComando(conexion, consulta, transaccion))
            {
                AgregarParametro(comando, "@Recurso", "eventaura:entradas:cliente:" + usuario.ToString(CultureInfo.InvariantCulture));
                if (Convert.ToInt32(comando.ExecuteScalar()) < 0)
                    throw new InvalidOperationException("No se pudo validar el cupo de tu cuenta. Intentá de nuevo.");
            }
        }

        private void VerificarTopeEvento(int usuario, IEnumerable<Entrada> entradas, int excluirCompra,
            SqlConnection conexion, SqlTransaction transaccion)
        {
            const string consulta = "SELECT CONVERT(INT,Valor) FROM Parametros WHERE Clave='COMPRA_ENTRADAS_MAX'";
            int maximo;
            using (var comando = CrearComando(conexion, consulta, transaccion))
            {
                object valor = comando.ExecuteScalar();
                if (valor == null || valor == DBNull.Value)
                    throw new InvalidOperationException("Falta configurar el límite de entradas del evento.");
                maximo = Convert.ToInt32(valor);
            }

            foreach (var grupo in entradas.GroupBy(e => e.IdEvento))
            {
                long activas = EntradasActivasPorEvento(usuario, grupo.Key, excluirCompra, conexion, transaccion);
                if (grupo.Sum(e => (long)e.CantidadVendida) + activas > maximo)
                    throw new TopeEntradasEventoException(maximo, activas);
            }
        }

        // RN-15 + RN-16: inserta la compra Pendiente con sus importes congelados, sus servicios y sus
        // entradas Pendiente, y reserva el cupo. Lanza CupoInsuficienteException si un sector no
        // alcanza; en ese caso no queda nada escrito. Devuelve el ID de la compra.
        public int Iniciar(Compra compra, List<CompraServicio> servicios, List<Entrada> entradas)
        {
            const string insertarCompra =
                "INSERT INTO Compras (ID_Usuario, FechaCompra, Estado, NivelAplicado, DescuentoAplicado, " +
                "                     BaseEntradas, MontoDescuento, MontoServicios, CargoServicio, " +
                "                     MontoSeguro, ConSeguro, TotalPagado, ReservaVence) " +
                "OUTPUT INSERTED.ID " +
                "VALUES (@IdUsuario, @FechaCompra, @Estado, @NivelAplicado, @DescuentoAplicado, " +
                "        @BaseEntradas, @MontoDescuento, @MontoServicios, @CargoServicio, " +
                "        @MontoSeguro, @ConSeguro, @TotalPagado, @ReservaVence)";
            const string insertarServicio =
                "INSERT INTO CompraServicios (ID_Compra, ID_Servicio, Cantidad, PrecioUnit) " +
                "VALUES (@IdCompra, @IdServicio, @Cantidad, @PrecioUnit)";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlTransaction transaccion = conexion.BeginTransaction())
            {
                try
                {
                    BloquearReservasDeCliente(compra.IdUsuario, conexion, transaccion);
                    VerificarTopeEvento(compra.IdUsuario, entradas, 0, conexion, transaccion);
                    int idCompra;
                    using (SqlCommand comando = CrearComando(conexion, insertarCompra, transaccion))
                    {
                        AgregarParametro(comando, "@IdUsuario", compra.IdUsuario);
                        AgregarParametro(comando, "@FechaCompra", compra.FechaCompra);
                        AgregarParametro(comando, "@Estado", compra.Estado.ToString());
                        AgregarParametro(comando, "@NivelAplicado", compra.NivelAplicado.ToString());
                        AgregarParametro(comando, "@DescuentoAplicado", compra.DescuentoAplicado);
                        AgregarParametro(comando, "@BaseEntradas", compra.BaseEntradas);
                        AgregarParametro(comando, "@MontoDescuento", compra.MontoDescuento);
                        AgregarParametro(comando, "@MontoServicios", compra.MontoServicios);
                        AgregarParametro(comando, "@CargoServicio", compra.CargoServicio);
                        AgregarParametro(comando, "@MontoSeguro", compra.MontoSeguro);
                        AgregarParametro(comando, "@ConSeguro", compra.ConSeguro);
                        AgregarParametro(comando, "@TotalPagado", compra.TotalPagado);
                        AgregarParametro(comando, "@ReservaVence", compra.ReservaVence);
                        idCompra = Convert.ToInt32(comando.ExecuteScalar());
                    }

                    foreach (CompraServicio servicio in servicios)
                    {
                        using (SqlCommand comando = CrearComando(conexion, insertarServicio, transaccion))
                        {
                            AgregarParametro(comando, "@IdCompra", idCompra);
                            AgregarParametro(comando, "@IdServicio", servicio.IdServicio);
                            AgregarParametro(comando, "@Cantidad", servicio.Cantidad);
                            AgregarParametro(comando, "@PrecioUnit", servicio.PrecioUnit);
                            comando.ExecuteNonQuery();
                        }
                        servicio.IdCompra = idCompra;
                    }

                    RepositorioEntradas.Instance.Insertar(entradas, idCompra, conexion, transaccion);

                    int? sinCupo = RepositorioSectores.Instance.ReservarCompra(idCompra, conexion, transaccion);
                    if (sinCupo.HasValue)
                    {
                        throw new CupoInsuficienteException(sinCupo.Value);
                    }

                    transaccion.Commit();
                    compra.Id = idCompra;
                    return idCompra;
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        // Devuelve null si no existe.
        public Compra ObtenerPorId(int idCompra)
        {
            string consulta = "SELECT " + ColumnasCompra + " FROM Compras c WHERE c.ID = @ID";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@ID", idCompra);
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    return lector.Read() ? LeerCompra(lector) : null;
                }
            }
        }

        // CU-03: compras del cliente en los estados pedidos, la más reciente primero, con la
        // cantidad de entradas y el nombre del evento (NULL si la compra no tiene entradas).
        public List<Compra> ObtenerPorUsuario(int idUsuario, IEnumerable<EstadoCompra> estados)
        {
            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, ""))
            {
                var parametros = new List<string>();
                foreach (EstadoCompra estado in estados)
                {
                    string parametro = "@Estado" + parametros.Count;
                    parametros.Add(parametro);
                    AgregarParametro(comando, parametro, estado.ToString());
                }
                AgregarParametro(comando, "@IdUsuario", idUsuario);
                comando.CommandText =
                    "SELECT " + ColumnasCompra + ", " +
                    "       (SELECT COUNT(*) FROM Entradas e WHERE e.ID_Compra = c.ID) AS CantidadEntradas, " +
                    "       (SELECT TOP 1 ev.Nombre FROM Entradas e JOIN Eventos ev ON ev.ID = e.ID_Evento " +
                    "        WHERE e.ID_Compra = c.ID) AS NombreEvento " +
                    "FROM Compras c " +
                    "WHERE c.ID_Usuario = @IdUsuario AND c.Estado IN (" + string.Join(", ", parametros) + ") " +
                    "ORDER BY c.FechaCompra DESC, c.ID DESC";

                var compras = new List<Compra>();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Compra compra = LeerCompra(lector);
                        compra.CantidadEntradas = Convert.ToInt32(lector["CantidadEntradas"]);
                        compra.NombreEvento = LeerString(lector, "NombreEvento");
                        compras.Add(compra);
                    }
                }
                return compras;
            }
        }

        // RN-28 + RN-29: pólizas de las entradas de la compra.
        public List<Seguro> ObtenerSeguros(int idCompra)
        {
            const string consulta =
                "SELECT s.ID, s.ID_Entrada, s.Precio, s.VenceEl " +
                "FROM Seguros s JOIN Entradas e ON e.ID = s.ID_Entrada " +
                "WHERE e.ID_Compra = @IdCompra ORDER BY s.ID_Entrada";
            var seguros = new List<Seguro>();

            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@IdCompra", idCompra);
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        seguros.Add(new Seguro
                        {
                            Id = Convert.ToInt32(lector["ID"]),
                            IdEntrada = Convert.ToInt32(lector["ID_Entrada"]),
                            Precio = LeerDecimal(lector, "Precio"),
                            VenceEl = Convert.ToDateTime(lector["VenceEl"])
                        });
                    }
                }
            }
            return seguros;
        }

        // RN-29: en una sola transacción pasa las entradas a Reembolsada, suma el monto a
        // MontoReembolsado y, si en la compra no queda ninguna Confirmada, la compra pasa a
        // Reembolsada. El cupo se libera solo: el disponible cuenta únicamente las Confirmada.
        // compraCompleta es lo que Negocio supuso al calcular el monto (con o sin servicios); si la
        // base dice otra cosa es que otra operación se cruzó, y no se escribe nada.
        // Devuelve false, sin escribir nada, si alguna entrada ya no estaba Confirmada.
        public bool Reembolsar(int idCompra, List<int> idsEntradas, decimal monto, bool compraCompleta)
        {
            const string reembolsarEntrada =
                "UPDATE Entradas SET Estado = 'Reembolsada' " +
                "WHERE ID = @ID AND ID_Compra = @IdCompra AND Estado = 'Confirmada' AND FechaIngreso IS NULL";
            const string actualizarCompra =
                "UPDATE Compras " +
                "SET MontoReembolsado = MontoReembolsado + @Monto, " +
                "    Estado = CASE WHEN EXISTS (SELECT 1 FROM Entradas " +
                "                               WHERE ID_Compra = @IdCompra AND Estado = 'Confirmada') " +
                "                  THEN Estado ELSE 'Reembolsada' END " +
                "OUTPUT INSERTED.Estado " +
                "WHERE ID = @IdCompra AND Estado = 'Confirmada'";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlTransaction transaccion = conexion.BeginTransaction())
            {
                try
                {
                    foreach (int idEntrada in idsEntradas)
                    {
                        using (SqlCommand comando = CrearComando(conexion, reembolsarEntrada, transaccion))
                        {
                            AgregarParametro(comando, "@ID", idEntrada);
                            AgregarParametro(comando, "@IdCompra", idCompra);
                            if (comando.ExecuteNonQuery() != 1)
                            {
                                transaccion.Rollback();
                                return false;
                            }
                        }
                    }

                    // Solo los sectores efectivamente reembolsados, en la misma transacción.
                    foreach (int idEntrada in idsEntradas)
                    using (SqlCommand comando = CrearComando(conexion,
                        "UPDATE Sectores SET CupoLiberadoEl=GETDATE() WHERE ID=(SELECT ID_Sector FROM Entradas WHERE ID=@Entrada)", transaccion))
                    {
                        AgregarParametro(comando, "@Entrada", idEntrada);
                        comando.ExecuteNonQuery();
                    }
                    object estado;
                    using (SqlCommand comando = CrearComando(conexion, actualizarCompra, transaccion))
                    {
                        AgregarParametro(comando, "@Monto", monto);
                        AgregarParametro(comando, "@IdCompra", idCompra);
                        estado = comando.ExecuteScalar();
                    }
                    bool quedoReembolsada = Convert.ToString(estado) == EstadoCompra.Reembolsada.ToString();
                    if (estado == null || quedoReembolsada != compraCompleta)
                    {
                        transaccion.Rollback();
                        return false;
                    }

                    transaccion.Commit();
                    return true;
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        private const string ColumnasCompra =
            "c.ID, c.ID_Usuario, c.FechaCompra, c.Estado, c.NivelAplicado, c.DescuentoAplicado, " +
            "c.BaseEntradas, c.MontoDescuento, c.MontoServicios, c.CargoServicio, c.MontoSeguro, c.ConSeguro, " +
            "c.TotalPagado, c.MontoReembolsado, c.ReservaVence";

        private static Compra LeerCompra(SqlDataReader lector)
        {
            EstadoCompra estado;
            Enum.TryParse(LeerString(lector, "Estado"), out estado);
            NivelFidelidad nivel;
            Enum.TryParse(LeerString(lector, "NivelAplicado"), out nivel);
            return new Compra
            {
                Id = Convert.ToInt32(lector["ID"]),
                IdUsuario = Convert.ToInt32(lector["ID_Usuario"]),
                FechaCompra = Convert.ToDateTime(lector["FechaCompra"]),
                Estado = estado,
                NivelAplicado = nivel,
                DescuentoAplicado = LeerDecimal(lector, "DescuentoAplicado"),
                BaseEntradas = LeerDecimal(lector, "BaseEntradas"),
                MontoDescuento = LeerDecimal(lector, "MontoDescuento"),
                MontoServicios = LeerDecimal(lector, "MontoServicios"),
                CargoServicio = LeerDecimal(lector, "CargoServicio"),
                MontoSeguro = LeerDecimal(lector, "MontoSeguro"),
                ConSeguro = Convert.ToBoolean(lector["ConSeguro"]),
                TotalPagado = LeerDecimal(lector, "TotalPagado"),
                MontoReembolsado = LeerDecimal(lector, "MontoReembolsado"),
                ReservaVence = LeerFechaNula(lector, "ReservaVence")
            };
        }

        // RN-17: pago aprobado. Compra a Confirmada, devuelve el cupo reservado (que ahora pasa a
        // contarse como vendido), confirma las entradas con su QR y graba las pólizas.
        // Devuelve false, sin escribir nada, si la compra ya no estaba Pendiente con cupo reservado.
        public bool Confirmar(int idCompra, List<Entrada> entradas, DateTime fechaVenta, List<Seguro> seguros)
        {
            const string confirmarCompra =
                "UPDATE Compras SET Estado = 'Confirmada' " +
                "WHERE ID = @ID AND Estado = 'Pendiente' AND ReservaVence IS NOT NULL";
            const string insertarSeguro =
                "INSERT INTO Seguros (ID_Entrada, Precio, VenceEl) VALUES (@IdEntrada, @Precio, @VenceEl)";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlTransaction transaccion = conexion.BeginTransaction())
            {
                try
                {
                    using (SqlCommand comando = CrearComando(conexion, confirmarCompra, transaccion))
                    {
                        AgregarParametro(comando, "@ID", idCompra);
                        if (comando.ExecuteNonQuery() != 1)
                        {
                            transaccion.Rollback();
                            return false;
                        }
                    }

                    // Antes de cambiar el estado de las entradas: LiberarCompra suma las Pendiente.
                    RepositorioSectores.Instance.LiberarCompra(idCompra, conexion, transaccion, false);
                    RepositorioEntradas.Instance.Confirmar(entradas, fechaVenta, conexion, transaccion);

                    foreach (Seguro seguro in seguros)
                    {
                        using (SqlCommand comando = CrearComando(conexion, insertarSeguro, transaccion))
                        {
                            AgregarParametro(comando, "@IdEntrada", seguro.IdEntrada);
                            AgregarParametro(comando, "@Precio", seguro.Precio);
                            AgregarParametro(comando, "@VenceEl", seguro.VenceEl);
                            comando.ExecuteNonQuery();
                        }
                    }

                    transaccion.Commit();
                    return true;
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        // RN-32: devuelve el cupo de una compra Pendiente y deja ReservaVence en NULL. La compra
        // sigue Pendiente para admitir un reintento. Devuelve false si no retenía cupo.
        public bool Liberar(int idCompra)
        {
            const string soltarReserva =
                "UPDATE Compras SET ReservaVence = NULL " +
                "WHERE ID = @ID AND Estado = 'Pendiente' AND ReservaVence IS NOT NULL";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlTransaction transaccion = conexion.BeginTransaction())
            {
                try
                {
                    using (SqlCommand comando = CrearComando(conexion, soltarReserva, transaccion))
                    {
                        AgregarParametro(comando, "@ID", idCompra);
                        if (comando.ExecuteNonQuery() != 1)
                        {
                            transaccion.Rollback();
                            return false;
                        }
                    }
                    RepositorioSectores.Instance.LiberarCompra(idCompra, conexion, transaccion);
                    transaccion.Commit();
                    return true;
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        // Reintento tras un rechazo: vuelve a reservar el cupo de las entradas Pendiente hasta
        // reservaVence. Lanza CupoInsuficienteException si ya no alcanza (y no reserva nada).
        // Devuelve false si la compra no estaba Pendiente sin reserva.
        public bool Rereservar(int idCompra, DateTime reservaVence)
        {
            const string tomarReserva =
                "UPDATE Compras SET ReservaVence = @ReservaVence " +
                "WHERE ID = @ID AND Estado = 'Pendiente' AND ReservaVence IS NULL";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlTransaction transaccion = conexion.BeginTransaction())
            {
                try
                {
                    int usuario;
                    using (var comando = CrearComando(conexion, "SELECT ID_Usuario FROM Compras WHERE ID=@Id", transaccion))
                    {
                        AgregarParametro(comando, "@Id", idCompra);
                        usuario = Convert.ToInt32(comando.ExecuteScalar());
                    }
                    if (usuario <= 0)
                    {
                        transaccion.Rollback();
                        return false;
                    }

                    BloquearReservasDeCliente(usuario, conexion, transaccion);
                    var cantidades = new List<Entrada>();
                    const string consulta = "SELECT ID_Evento,SUM(CantidadVendida) AS Cantidad FROM Entradas "
                        + "WHERE ID_Compra=@Id AND Estado='Pendiente' GROUP BY ID_Evento";
                    using (var comando = CrearComando(conexion, consulta, transaccion))
                    {
                        AgregarParametro(comando, "@Id", idCompra);
                        using (var lector = comando.ExecuteReader())
                            while (lector.Read()) cantidades.Add(new Entrada { IdEvento = lector.GetInt32(0), CantidadVendida = lector.GetInt32(1) });
                    }
                    VerificarTopeEvento(usuario, cantidades, idCompra, conexion, transaccion);
                    using (SqlCommand comando = CrearComando(conexion, tomarReserva, transaccion))
                    {
                        AgregarParametro(comando, "@ReservaVence", reservaVence);
                        AgregarParametro(comando, "@ID", idCompra);
                        if (comando.ExecuteNonQuery() != 1)
                        {
                            transaccion.Rollback();
                            return false;
                        }
                    }
                    int? sinCupo = RepositorioSectores.Instance.ReservarCompra(idCompra, conexion, transaccion);
                    if (sinCupo.HasValue)
                    {
                        throw new CupoInsuficienteException(sinCupo.Value);
                    }
                    transaccion.Commit();
                    return true;
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        // Cierra como Vencida cada compra Pendiente que devuelve la consulta (una columna ID_Compra,
        // con @ID como parámetro): devuelve el cupo que retenga y vence sus entradas Pendiente.
        // Lo usan las bajas de eventos y sectores, dentro de su transacción.
        internal void VencerAbiertas(string consultaIds, int id, SqlConnection conexion, SqlTransaction transaccion)
        {
            const string vencer =
                "UPDATE Compras SET Estado = 'Vencida' " +
                "OUTPUT CASE WHEN DELETED.ReservaVence IS NULL THEN 0 ELSE 1 END " +
                "WHERE ID = @IdCompra AND Estado = 'Pendiente'";
            const string vencerEntradas =
                "UPDATE Entradas SET Estado = 'Vencida' WHERE ID_Compra = @IdCompra AND Estado = 'Pendiente'";

            var compras = new List<int>();
            using (SqlCommand comando = CrearComando(conexion, consultaIds, transaccion))
            {
                AgregarParametro(comando, "@ID", id);
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        compras.Add(Convert.ToInt32(lector[0]));
                    }
                }
            }

            foreach (int idCompra in compras)
            {
                object teniaReserva;
                using (SqlCommand comando = CrearComando(conexion, vencer, transaccion))
                {
                    AgregarParametro(comando, "@IdCompra", idCompra);
                    teniaReserva = comando.ExecuteScalar();
                }
                if (teniaReserva == null)
                {
                    continue;   // ya no estaba Pendiente
                }
                // Antes de vencer las entradas: LiberarCompra suma las Pendiente.
                if (Convert.ToInt32(teniaReserva) == 1)
                {
                    RepositorioSectores.Instance.LiberarCompra(idCompra, conexion, transaccion);
                }
                using (SqlCommand comando = CrearComando(conexion, vencerEntradas, transaccion))
                {
                    AgregarParametro(comando, "@IdCompra", idCompra);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // RN-15: pasa a Vencida las compras Pendiente cuyo plazo terminó y devuelve el cupo de las
        // que todavía lo retenían. El plazo es ReservaVence; si ya es NULL (cupo devuelto por un
        // rechazo), FechaCompra + minutosReserva. El UPDATE con OUTPUT toma cada compra una sola
        // vez aunque dos pantallas corran esto a la vez. Devuelve cuántas compras venció.
        // La prioridad empieza con el reloj de SQL Server, el mismo que usa la siguiente reserva.
        public int MarcarVencidas(DateTime ahora, int minutosReserva)
        {
            const string consulta =
                "DECLARE @Vencidas TABLE (ID INT, TeniaReserva BIT); " +
                "UPDATE Compras SET Estado = 'Vencida' " +
                "OUTPUT INSERTED.ID, CASE WHEN DELETED.ReservaVence IS NULL THEN 0 ELSE 1 END INTO @Vencidas " +
                "WHERE Estado = 'Pendiente' " +
                "  AND (   (ReservaVence IS NOT NULL AND ReservaVence <= @Ahora) " +
                "       OR (ReservaVence IS NULL AND DATEADD(MINUTE, @Minutos, FechaCompra) <= @Ahora)); " +
                "UPDATE s SET s.CantidadReservada = s.CantidadReservada - r.Cantidad, CupoLiberadoEl=GETDATE() " +
                "FROM Sectores s " +
                "JOIN (SELECT e.ID_Sector, SUM(e.CantidadVendida) AS Cantidad " +
                "      FROM Entradas e JOIN @Vencidas v ON v.ID = e.ID_Compra AND v.TeniaReserva = 1 " +
                "      WHERE e.Estado = 'Pendiente' GROUP BY e.ID_Sector) r ON r.ID_Sector = s.ID; " +
                "UPDATE e SET e.Estado = 'Vencida' " +
                "FROM Entradas e JOIN @Vencidas v ON v.ID = e.ID_Compra " +
                "WHERE e.Estado = 'Pendiente'; " +
                "SELECT COUNT(*) FROM @Vencidas;";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlTransaction transaccion = conexion.BeginTransaction())
            {
                try
                {
                    int cantidad;
                    using (SqlCommand comando = CrearComando(conexion, consulta, transaccion))
                    {
                        AgregarParametro(comando, "@Ahora", ahora);
                        AgregarParametro(comando, "@Minutos", minutosReserva);
                        cantidad = Convert.ToInt32(comando.ExecuteScalar());
                    }
                    transaccion.Commit();
                    return cantidad;
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }
    }
    internal sealed class TopeEntradasEventoException : Exception
    {
        public int Maximo { get; }
        public long Activas { get; }

        public TopeEntradasEventoException(int maximo, long activas)
        {
            Maximo = maximo;
            Activas = activas;
        }
    }
}
