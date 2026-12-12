using System;
using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Pruebas
{
    [TestClass]
    public class PruebasGuionDemostracion
    {
        // CP-497 — RF-04, RF-05, RN-12, RN-19 (T-214): la semilla de demostración sostiene cada cifra
        // que dice el guion de la presentación. Si alguien cambia la semilla y una cifra se mueve,
        // esta prueba falla antes de que Máximo lo descubra en vivo.
        [TestMethod("CP-497: La semilla de demostración sostiene las cifras del guion de la presentación")]
        public void CP497_CifrasDelGuion()
        {
            string cadena = BaseDePrueba.PrepararBaseGuion();
            using (var c = new SqlConnection(cadena))
            {
                c.Open();
                Func<string, object> uno = sql => { using (var k = new SqlCommand(sql, c)) return k.ExecuteScalar(); };

                // 1:00 «Solo aparecen los eventos publicados y futuros: 52, en ocho categorías.»
                Assert.AreEqual(52, Convert.ToInt32(uno("SELECT COUNT(*) FROM Eventos WHERE Estado='Publicado' AND Fecha > GETDATE()")),
                    "El guion dice 52 eventos en el catálogo.");
                Assert.AreEqual(8, Convert.ToInt32(uno("SELECT COUNT(DISTINCT Categoria) FROM Eventos WHERE Estado='Publicado' AND Fecha > GETDATE()")),
                    "El guion dice ocho categorías.");
                Assert.AreEqual(1, Convert.ToInt32(uno("SELECT COUNT(*) FROM Eventos WHERE Estado='Publicado' AND Fecha > GETDATE() AND Nombre LIKE '%Brisa%'")),
                    "«Brisa» tiene que dar un solo resultado.");
                Assert.AreEqual(1, Convert.ToInt32(uno("SELECT COUNT(*) FROM Eventos WHERE Estado='Publicado' AND Fecha > GETDATE() AND Nombre LIKE '%jazz%'")),
                    "«jazz» tiene que dar un solo resultado.");

                // 0:00 y 0:30 «Paula es una clienta Plata … 5 % sobre las entradas.»
                Assert.AreEqual("Plata", Convert.ToString(uno("SELECT Nivel FROM Usuario WHERE Mail='plata@eventaura.com'")));
                Assert.AreEqual(0.05m, Convert.ToDecimal(uno("SELECT CAST(Valor AS DECIMAL(8,4)) FROM Parametros WHERE Clave='DESCUENTO_PLATA'")));
                Assert.AreEqual(4, Convert.ToInt32(uno(
                    "SELECT COUNT(*) FROM Compras c JOIN Usuario u ON u.ID=c.ID_Usuario WHERE u.Mail='plata@eventaura.com' AND c.Estado='Confirmada'")),
                    "El historial de Paula: 4 compras confirmadas en 12 meses (Plata, RN-19).");

                // 4:15 «ya tenés 2» sale de las 2 que compra en vivo a las 3:00: antes no tiene ninguna de Brisa Norte.
                Assert.AreEqual(0, Convert.ToInt32(uno(
                    "SELECT COUNT(*) FROM Entradas en JOIN Usuario u ON u.ID=en.ID_Usuario JOIN Eventos e ON e.ID=en.ID_Evento " +
                    "WHERE u.Mail='plata@eventaura.com' AND e.Nombre='Brisa Norte en Rosario'")),
                    "Paula no puede llegar con entradas de Brisa Norte: el guion dice «ya tenés 2» después de comprar 2.");
                Assert.AreEqual(6, Convert.ToInt32(uno("SELECT CAST(Valor AS INT) FROM Parametros WHERE Clave='COMPRA_ENTRADAS_MAX'")),
                    "Tope de 6 por evento: con 2 compradas frena en 4.");

                // 2:15 «El total queda en $ 111.625»: 2 Campo con 5 % y 15 % de cargo, más Hospedaje y Traslado.
                decimal campo = Convert.ToDecimal(uno("SELECT s.Precio FROM Sectores s JOIN Eventos e ON e.ID=s.EventoID WHERE e.Nombre='Brisa Norte en Rosario' AND s.Nombre='Campo'"));
                decimal cargo = Convert.ToDecimal(uno("SELECT CAST(Valor AS DECIMAL(8,4)) FROM Parametros WHERE Clave='CARGO_SERVICIO'"));
                decimal servicios = Convert.ToDecimal(uno(
                    "SELECT SUM(x.Precio) FROM Eventos e JOIN ServiciosEvento se ON se.ID_Evento=e.ID JOIN Servicios x ON x.ID=se.ID_Servicio " +
                    "WHERE e.Nombre='Brisa Norte en Rosario' AND x.Tipo IN ('Hospedaje','Traslado')"));
                decimal entradas = 2 * campo * (1 - 0.05m);
                Assert.AreEqual(111625m, Math.Round(entradas + Math.Round(entradas * cargo, 2) + servicios, 2),
                    "El total del paso 2:15 tiene que ser $ 111.625.");

                // 7:30 y 5:00: el evento en revisión y los códigos del control de ingreso.
                Assert.AreEqual(1, Convert.ToInt32(uno("SELECT COUNT(*) FROM Eventos WHERE Nombre='Ciclo de cantautoras del río' AND Estado='EnRevision'")));
                Assert.AreEqual(2, Convert.ToInt32(uno("SELECT COUNT(*) FROM Entradas WHERE CodigoQR IN ('EA-HOY-1-02','EA-HOY-1-04') AND FechaIngreso IS NULL")),
                    "Los códigos del control de ingreso tienen que existir y no haber ingresado.");
            }
        }
    }
}
