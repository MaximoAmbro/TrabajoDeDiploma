using System;
using System.Linq;
using Datos;
using Entidades;
using Microsoft.Data.SqlClient;
using Negocio;

namespace Pruebas
{
    // Constructor de datos de prueba. Todo lo que crea lleva una marca reconocible y Limpiar borra
    // por esa marca, como 03-datos-reporte.sql: usuarios con mail test…@pruebas.eventaura.com,
    // locales y servicios cuyo nombre empieza con «test ». Nunca modifica los datos de la semilla.
    //
    // Prepara el ESTADO con SQL directo (usuarios, compras históricas, eventos, precios), así una
    // prueba no depende de la regla que está probando para armar su escenario. Las OPERACIONES
    // bajo prueba (armar el paquete, iniciar, confirmar) van siempre por los gestores.
    public static class Fake
    {
        private const string DominioMail = "@pruebas.eventaura.com";
        private const string Prefijo = "test ";

        private static int contador;

        public static void ComoCliente(Entidades.Cliente cliente)
        {
            GestorSesion.Instance.Iniciar(cliente);
        }

        public static void ComoAdministrador()
        {
            GestorSesion.Instance.Iniciar(Administrador());
        }

        public static void ComoOrganizador()
        {
            GestorSesion.Instance.Iniciar(Organizador());
        }

        public static void ComoOrganizador(Usuario organizador)
        {
            GestorSesion.Instance.Iniciar(organizador);
        }

        public static string MailNuevo()
        {
            return $"test{++contador:0000}{DominioMail}";
        }

        // Preparación aislada: nunca cambia parámetros en la base de desarrollo.
        public static void ConfigurarParametro(string clave, string valor)
        {
            string cadena = BaseDePrueba.CadenaDePrueba();
            if (!new SqlConnectionStringBuilder(cadena).InitialCatalog.EndsWith(BaseDePrueba.SufijoObligatorio, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Solo se preparan parámetros en la base de pruebas.");
            using (var conexion = new SqlConnection(cadena))
            using (var comando = conexion.CreateCommand())
            {
                conexion.Open();
                comando.CommandText = "UPDATE Parametros SET Valor=@Valor WHERE Clave=@Clave";
                comando.Parameters.AddWithValue("@Valor", valor);
                comando.Parameters.AddWithValue("@Clave", clave);
                if (comando.ExecuteNonQuery() != 1) throw new InvalidOperationException("No existe el parámetro de prueba.");
            }
            GestorParametros.Instance.Recargar();
        }

        public static void VencerBloqueo(string mail)
        {
            Ejecutar("UPDATE Usuario SET BloqueadoHasta = @Pasado WHERE Mail = @Mail",
                "@Pasado", DateTime.Now.AddMinutes(-1), "@Mail", mail);
        }

        public static void CambiarFechaDeEvento(int idEvento, DateTime fecha)
        {
            Ejecutar("UPDATE Eventos SET Fecha = @Fecha WHERE ID = @ID", "@Fecha", fecha, "@ID", idEvento);
        }

        public static void CambiarNombreDeEvento(int idEvento, string nombre)
        {
            Ejecutar("UPDATE Eventos SET Nombre = @Nombre WHERE ID = @ID", "@Nombre", nombre, "@ID", idEvento);
        }

        public static void CambiarEstadoDeEvento(int idEvento, string estado)
        {
            Ejecutar("UPDATE Eventos SET Estado = @Estado WHERE ID = @ID", "@Estado", estado, "@ID", idEvento);
        }

        public static void RetrasarInicioDeCompra(int idCompra, int minutos)
        {
            Ejecutar("UPDATE Compras SET FechaCompra = DATEADD(MINUTE, -@Minutos, FechaCompra), " +
                "ReservaVence = DATEADD(MINUTE, -@Minutos, ReservaVence) WHERE ID = @ID",
                "@Minutos", minutos, "@ID", idCompra);
        }

        public static void VencerReserva(int idCompra)
        {
            Ejecutar("UPDATE Compras SET ReservaVence = DATEADD(MINUTE, -1, GETDATE()) WHERE ID = @ID",
                "@ID", idCompra);
        }

        public static Usuario Administrador()
        {
            string mail = Escalar<string>("SELECT TOP 1 Mail FROM Usuario WHERE TipoUsuario = @Tipo ORDER BY ID",
                "@Tipo", "Administrador");
            return RepositorioUsuarios.Instance.ObtenerPorMail(mail);
        }

        public static Usuario Organizador()
        {
            string mail = Escalar<string>("SELECT TOP 1 Mail FROM Usuario WHERE TipoUsuario = @Tipo ORDER BY ID",
                "@Tipo", "Organizador");
            return RepositorioUsuarios.Instance.ObtenerPorMail(mail);
        }

        public static void Limpiar()
        {
            const string consulta =
                "DECLARE @U TABLE (ID INT PRIMARY KEY); " +
                "INSERT INTO @U SELECT ID FROM Usuario WHERE Mail LIKE 'test%' + @Dominio; " +
                "DECLARE @L TABLE (ID INT PRIMARY KEY); " +
                "INSERT INTO @L SELECT ID FROM Locales WHERE PropietarioID IN (SELECT ID FROM @U) OR Nombre LIKE @Prefijo + '%'; " +
                "DECLARE @E TABLE (ID INT PRIMARY KEY); " +
                "INSERT INTO @E SELECT ID FROM Eventos WHERE LocalID IN (SELECT ID FROM @L); " +
                "DECLARE @S TABLE (ID INT PRIMARY KEY); " +
                "INSERT INTO @S SELECT ID FROM Servicios WHERE Nombre LIKE @Prefijo + '%'; " +
                "DECLARE @C TABLE (ID INT PRIMARY KEY); " +
                "INSERT INTO @C SELECT ID FROM Compras WHERE ID_Usuario IN (SELECT ID FROM @U) " +
                "UNION SELECT ID_Compra FROM Entradas WHERE ID_Evento IN (SELECT ID FROM @E) AND ID_Compra IS NOT NULL; " +
                "DELETE s FROM Seguros s JOIN Entradas e ON e.ID = s.ID_Entrada " +
                "  WHERE e.ID_Compra IN (SELECT ID FROM @C) OR e.ID_Evento IN (SELECT ID FROM @E); " +
                "DELETE FROM Entradas WHERE ID_Compra IN (SELECT ID FROM @C) OR ID_Evento IN (SELECT ID FROM @E); " +
                "DELETE FROM CompraServicios WHERE ID_Compra IN (SELECT ID FROM @C) OR ID_Servicio IN (SELECT ID FROM @S); " +
                "DELETE FROM Pagos WHERE ID_Compra IN (SELECT ID FROM @C); " +
                "DELETE FROM Compras WHERE ID IN (SELECT ID FROM @C); " +
                "DELETE FROM ListaEspera WHERE ID_Usuario IN (SELECT ID FROM @U) OR ID_Evento IN (SELECT ID FROM @E); " +
                "DELETE FROM SolicitudesOrganizador WHERE UsuarioID IN (SELECT ID FROM @U); " +
                "DELETE FROM Suscripciones WHERE ID_Usuario IN (SELECT ID FROM @U); " +
                "DELETE FROM ServiciosEvento WHERE ID_Evento IN (SELECT ID FROM @E) OR ID_Servicio IN (SELECT ID FROM @S); " +
                "DELETE FROM Servicios WHERE ID IN (SELECT ID FROM @S); " +
                "DELETE FROM Sectores WHERE EventoID IN (SELECT ID FROM @E); " +
                "DELETE FROM Eventos WHERE ID IN (SELECT ID FROM @E); " +
                "DELETE FROM Locales WHERE ID IN (SELECT ID FROM @L); " +
                "DELETE FROM Administrador WHERE ID IN (SELECT ID FROM @U); " +
                "DELETE FROM Cliente WHERE ID IN (SELECT ID FROM @U); " +
                "DELETE FROM Propietario WHERE ID IN (SELECT ID FROM @U); " +
                "DELETE FROM Usuario WHERE ID IN (SELECT ID FROM @U);";
            Ejecutar(consulta, "@Dominio", DominioMail, "@Prefijo", Prefijo);
        }

        // Cliente con el nivel persistido indicado y evaluado este mes: ReevaluarNivel no lo toca
        // (RN-23), así que la compra se cobra con ese nivel (RN-22). No tiene compras.
        public static Entidades.Cliente Cliente(NivelFidelidad nivel)
        {
            int n = ++contador;
            int id = Escalar<int>(
                "INSERT INTO Usuario (Nombre, Apellido, Mail, Contraseña, TipoUsuario, Nivel, FechaUltimaEvaluacion) " +
                "OUTPUT INSERTED.ID VALUES ('Cliente', @Apellido, @Mail, 'Cliente123', 'Cliente', @Nivel, @Hoy)",
                "@Apellido", "Prueba " + n, "@Mail", $"test{n:0000}{DominioMail}",
                "@Nivel", nivel.ToString(), "@Hoy", DateTime.Today);
            Ejecutar("INSERT INTO Cliente (ID) VALUES (@ID)", "@ID", id);
            return RepositorioFidelizacion.Instance.ObtenerCliente(id);
        }

        // Cliente con «cantidad» compras confirmadas de hace «haceMeses» meses. El nivel persistido
        // queda en el que corresponde a esas compras, como lo dejaría la reevaluación mensual.
        public static Entidades.Cliente ClienteConCompras(int cantidad, int haceMeses)
        {
            Entidades.Cliente c = Cliente(NivelFidelidad.Bronce);
            for (int i = 0; i < cantidad; i++)
            {
                AgregarCompra(c, haceMeses, EstadoCompra.Confirmada);
            }
            ComoCliente(c);
            NivelFidelidad nivel = GestorFidelizacion.Instance.DeterminarNivel(c.Id, DateTime.Now);
            Ejecutar("UPDATE Usuario SET Nivel = @Nivel WHERE ID = @ID", "@Nivel", nivel.ToString(), "@ID", c.Id);
            return RepositorioFidelizacion.Instance.ObtenerCliente(c.Id);
        }

        // Una compra histórica, sin entradas: para la ventana de RN-19 solo cuenta la fila de
        // Compras. Cierra Base − Descuento + Servicios + Cargo + Seguro = TotalPagado.
        public static void AgregarCompra(Entidades.Cliente c, int haceMeses, EstadoCompra estado)
        {
            DateTime fecha = DateTime.Now.AddMonths(-haceMeses).AddMinutes(-(++contador));
            Ejecutar(
                "INSERT INTO Compras (ID_Usuario, FechaCompra, Estado, NivelAplicado, DescuentoAplicado, BaseEntradas, " +
                "                     MontoDescuento, MontoServicios, CargoServicio, MontoSeguro, ConSeguro, TotalPagado) " +
                "VALUES (@Usuario, @Fecha, @Estado, 'Bronce', 0, 50000, 0, 0, 7500, 0, 0, 57500)",
                "@Usuario", c.Id, "@Fecha", fecha, "@Estado", estado.ToString());
        }

        // Evento Publicado dentro de 30 días, en un local propio, con un sector «Campo».
        public static Evento EventoPublicado(decimal precio, int capacidad)
        {
            return EventoPublicadoPara(Organizador(), precio, capacidad);
        }

        public static Evento EventoPublicadoPara(Usuario organizador, decimal precio, int capacidad)
        {
            int n = ++contador;
            int propietario = organizador.Id;
            int local = Escalar<int>(
                "INSERT INTO Locales (Nombre, Direccion, Capacidad, PropietarioID) OUTPUT INSERTED.ID " +
                "VALUES (@Nombre, 'Calle de prueba 123', 100000, @Propietario)",
                "@Nombre", $"{Prefijo}Local {n}", "@Propietario", propietario);
            int evento = Escalar<int>(
                "INSERT INTO Eventos (Nombre, Fecha, LocalID, Categoria, Estado) OUTPUT INSERTED.ID " +
                "VALUES (@Nombre, @Fecha, @Local, 'Concierto', 'Publicado')",
                "@Nombre", $"{Prefijo}Evento {n}", "@Fecha", DateTime.Today.AddDays(30).AddHours(21), "@Local", local);
            Ejecutar("INSERT INTO Sectores (EventoID, Nombre, Precio, Capacidad) VALUES (@Evento, 'Campo', @Precio, @Capacidad)",
                     "@Evento", evento, "@Precio", precio, "@Capacidad", capacidad);
            return Releer(evento);
        }

        public static void CambiarFechaEvento(int id, DateTime fecha)
        {
            Ejecutar("UPDATE Eventos SET Fecha = @Fecha WHERE ID = @ID", "@Fecha", fecha, "@ID", id);
        }

        public static Evento EventoBorradorSinSectores(Usuario organizador = null)
        {
            Evento evento = EventoPublicadoPara(organizador ?? Organizador(), 1000m, 0);
            Ejecutar("DELETE FROM Sectores WHERE EventoID = @ID; UPDATE Eventos SET Estado = @Estado WHERE ID = @ID",
                "@ID", evento.Id, "@Estado", GestorEventos.EstadoBorrador);
            return Releer(evento.Id);
        }

        public static void CambiarCapacidadDeLocal(int idLocal, int capacidad)
        {
            Ejecutar("UPDATE Locales SET Capacidad = @Capacidad WHERE ID = @ID",
                "@Capacidad", capacidad, "@ID", idLocal);
        }

        public static Usuario PropietarioSinLocales()
        {
            string mail = MailNuevo();
            byte[] marca = Guid.NewGuid().ToByteArray();
            string clave = ((char)('A' + marca[0] % 26)).ToString() + Guid.NewGuid().ToString("N") + marca[1].ToString();
            GestorUsuarios.Instance.Registrar(mail, clave, "Organizador", "Prueba", "Organizador");
            return RepositorioUsuarios.Instance.ObtenerPorMail(mail);
        }

        public static void LimpiarDatosReporte()
        {
            Ejecutar("DECLARE @L TABLE (ID INT PRIMARY KEY); " +
                "INSERT INTO @L SELECT ID FROM Locales WHERE Nombre=@Nombre; " +
                "DECLARE @E TABLE (ID INT PRIMARY KEY); INSERT INTO @E SELECT ID FROM Eventos WHERE LocalID IN (SELECT ID FROM @L); " +
                "DECLARE @U TABLE (ID INT PRIMARY KEY); INSERT INTO @U SELECT ID FROM Usuario WHERE Mail LIKE @Mail; " +
                "DECLARE @C TABLE (ID INT PRIMARY KEY); INSERT INTO @C SELECT ID FROM Compras WHERE ID_Usuario IN (SELECT ID FROM @U) " +
                "UNION SELECT ID_Compra FROM Entradas WHERE ID_Evento IN (SELECT ID FROM @E) AND ID_Compra IS NOT NULL; " +
                "DELETE s FROM Seguros s JOIN Entradas e ON e.ID=s.ID_Entrada WHERE e.ID_Compra IN (SELECT ID FROM @C) OR e.ID_Evento IN (SELECT ID FROM @E); " +
                "DELETE FROM Entradas WHERE ID_Compra IN (SELECT ID FROM @C) OR ID_Evento IN (SELECT ID FROM @E); " +
                "DELETE FROM CompraServicios WHERE ID_Compra IN (SELECT ID FROM @C); DELETE FROM Pagos WHERE ID_Compra IN (SELECT ID FROM @C); " +
                "DELETE FROM Compras WHERE ID IN (SELECT ID FROM @C); " +
                "DELETE FROM ListaEspera WHERE ID_Usuario IN (SELECT ID FROM @U) OR ID_Evento IN (SELECT ID FROM @E); " +
                "DELETE FROM Suscripciones WHERE ID_Usuario IN (SELECT ID FROM @U); DELETE FROM ServiciosEvento WHERE ID_Evento IN (SELECT ID FROM @E); " +
                "DELETE FROM Sectores WHERE EventoID IN (SELECT ID FROM @E); DELETE FROM Eventos WHERE ID IN (SELECT ID FROM @E); " +
                "DELETE FROM Cliente WHERE ID IN (SELECT ID FROM @U); DELETE FROM Usuario WHERE ID IN (SELECT ID FROM @U); " +
                "DELETE FROM Locales WHERE ID IN (SELECT ID FROM @L);",
                "@Nombre", "Predio Rosario (datos de reporte)", "@Mail", "rpt[0-9][0-9][0-9][0-9]@datos.eventaura.com");
        }

        public static int ContarDatosReporte()
        {
            return Escalar<int>("SELECT (SELECT COUNT(*) FROM Locales WHERE Nombre=@Nombre) + " +
                "(SELECT COUNT(*) FROM Usuario WHERE Mail LIKE @Mail)",
                "@Nombre", "Predio Rosario (datos de reporte)", "@Mail", "rpt[0-9][0-9][0-9][0-9]@datos.eventaura.com");
        }

        public static int ContarSuscripcionesVigentes(int idUsuario)
        {
            return Escalar<int>("SELECT COUNT(*) FROM Suscripciones WHERE ID_Usuario = @Usuario " +
                "AND Activa = 1 AND FechaInicio <= @Hoy AND FechaFin > @Hoy",
                "@Usuario", idUsuario, "@Hoy", DateTime.Today);
        }

        public static Sector AgregarSector(Evento e, decimal precio, int capacidad)
        {
            int id = Escalar<int>(
                "INSERT INTO Sectores (EventoID, Nombre, Precio, Capacidad) OUTPUT INSERTED.ID " +
                "VALUES (@Evento, @Nombre, @Precio, @Capacidad)",
                "@Evento", e.Id, "@Nombre", "Sector " + (++contador), "@Precio", precio, "@Capacidad", capacidad);
            e.Sectores = GestorEventos.Instance.Sectores(e.Id);
            return e.Sectores.First(s => s.Id == id);
        }

        // RN-14: un servicio propio, habilitado para el evento.
        public static Servicio ServicioHabilitado(Evento e, string tipo, decimal precio)
        {
            int id = Escalar<int>(
                "INSERT INTO Servicios (Nombre, Tipo, Precio, Activo) OUTPUT INSERTED.ID VALUES (@Nombre, @Tipo, @Precio, 1)",
                "@Nombre", $"{Prefijo}{tipo} {++contador}", "@Tipo", tipo, "@Precio", precio);
            Ejecutar("INSERT INTO ServiciosEvento (ID_Evento, ID_Servicio) VALUES (@Evento, @Servicio)",
                     "@Evento", e.Id, "@Servicio", id);
            return GestorPaquetes.Instance.ServiciosDe(e.Id).First(s => s.Id == id);
        }

        // Paquete armado con los gestores: «entradasPorSector» entradas en cada sector del evento.
        // Los eventos de Fake no tienen preventa, así que el usuario de Nuevo no interviene (RN-39).
        public static Paquete Paquete(Evento e, int entradasPorSector, bool conSeguro)
        {
            Paquete p = GestorPaquetes.Instance.Nuevo(e.Id, GestorSesion.Instance.UsuarioActual.Id);
            foreach (Sector s in GestorEventos.Instance.Sectores(e.Id))
            {
                GestorPaquetes.Instance.AgregarEntradas(p, s.Id, entradasPorSector);
            }
            p.ConSeguro = conSeguro;
            return p;
        }

        // Cambio de tarifa por fuera de la aplicación (CP-07).
        public static void CambiarPrecioDeSector(int idSector, decimal nuevoPrecio)
        {
            Ejecutar("UPDATE Sectores SET Precio = @Precio WHERE ID = @ID", "@Precio", nuevoPrecio, "@ID", idSector);
        }

        public static void VencerSuscripcion(int idUsuario)
        {
            Ejecutar("UPDATE Suscripciones SET FechaInicio=@Inicio, FechaFin=@Fin WHERE ID_Usuario=@Usuario AND Activa=1",
                "@Inicio", DateTime.Today.AddMonths(-2), "@Fin", DateTime.Today, "@Usuario", idUsuario);
        }

        public static Suscripcion SuscripcionActiva(Entidades.Cliente c, string plan)
        {
            DateTime hoy = DateTime.Today;
            Ejecutar(
                "INSERT INTO Suscripciones (ID_Usuario, [Plan], FechaInicio, FechaFin, Precio, Activa) " +
                "VALUES (@Usuario, @Plan, @Inicio, @Fin, @Precio, 1)",
                "@Usuario", c.Id, "@Plan", plan, "@Inicio", hoy,
                "@Fin", plan == GestorSuscripciones.PlanAnual ? hoy.AddYears(1) : hoy.AddMonths(1),
                "@Precio", GestorSuscripciones.Instance.PrecioDe(plan));
            return RepositorioSuscripciones.Instance.ObtenerActiva(c.Id);
        }

        // Compra completa con los gestores: Nuevo, AgregarEntradas, Iniciar y Confirmar con una
        // tarjeta que la pasarela simulada aprueba. Devuelve la compra releída de la base.
        public static Compra CompraConfirmada(Entidades.Cliente c, Evento e, int entradas, bool conSeguro)
        {
            ComoCliente(c);
            Paquete p = GestorPaquetes.Instance.Nuevo(e.Id, c.Id);
            GestorPaquetes.Instance.AgregarEntradas(p, GestorEventos.Instance.Sectores(e.Id).First().Id, entradas);
            p.ConSeguro = conSeguro;
            Compra compra = GestorCompras.Instance.Iniciar(p, GestorFidelizacion.Instance.ObtenerCliente(c.Id));
            if (!GestorCompras.Instance.Confirmar(compra, Tarjeta()))
            {
                throw new InvalidOperationException("La pasarela simulada rechazó la tarjeta de prueba.");
            }
            return GestorCompras.Instance.ObtenerPorId(compra.Id);
        }

        // La pasarela simulada aprueba cualquier número que no termine en 0000.
        public static DatosTarjeta Tarjeta()
        {
            return new DatosTarjeta
            {
                Titular = "Cliente de Prueba",
                Numero = "4111 1111 1111 1111",
                Vencimiento = DateTime.Today.AddYears(2).ToString("MM/yy"),
                Cvv = "123"
            };
        }

        // ------------------------------------- privados -------------------------------------

        private static Evento Releer(int idEvento)
        {
            Evento evento = GestorEventos.Instance.ObtenerPorId(idEvento);
            evento.Sectores = GestorEventos.Instance.Sectores(idEvento);
            return evento;
        }

        public static void CambiarEstadoDeEntrada(int idEntrada, string estado)
        {
            Ejecutar("UPDATE Entradas SET Estado=@Estado WHERE ID=@ID", "@Estado", estado, "@ID", idEntrada);
        }
        public static void EnvejecerLiberacion(int idSector)
        {
            Ejecutar("UPDATE Sectores SET CupoLiberadoEl=DATEADD(MINUTE,-60,GETDATE()) WHERE ID=@ID", "@ID", idSector);
        }

        internal static void Ejecutar(string consulta, params object[] parametros)
        {
            using (SqlConnection conexion = Conexion.Instance.Crear())
            using (SqlCommand comando = Comando(consulta, conexion, parametros))
            {
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        internal static T Escalar<T>(string consulta, params object[] parametros)
        {
            using (SqlConnection conexion = Conexion.Instance.Crear())
            using (SqlCommand comando = Comando(consulta, conexion, parametros))
            {
                conexion.Open();
                return (T)Convert.ChangeType(comando.ExecuteScalar(), typeof(T));
            }
        }

        private static SqlCommand Comando(string consulta, SqlConnection conexion, object[] parametros)
        {
            var comando = new SqlCommand(consulta, conexion);
            for (int i = 0; i < parametros.Length; i += 2)
            {
                comando.Parameters.AddWithValue((string)parametros[i], parametros[i + 1] ?? DBNull.Value);
            }
            return comando;
        }
    }
}
