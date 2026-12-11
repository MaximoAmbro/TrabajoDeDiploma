/* Demostración. Aplicar después de 02-semilla.sql y las migraciones del esquema,
   en una base separada que termine en _Demostracion. Programación, aforos de
   muestra, personas y operaciones ficticias. Direcciones de sedes de Rosario.

   Qué carga (reescrita el 26/11 y ampliada el 03/12 a pedido de JC):
   - nueve organizadores (el de la semilla base y ocho nuevos), con 17 sedes en seis ciudades:
     Rosario, Buenos Aires, Córdoba, Santa Fe, Mendoza y Paraná. Una es el local de la semilla
     base, renombrado;
   - **58 eventos de cartelera** en ocho categorías (Concierto, Teatro, Stand-up, Deportivo,
     Festival, Infantil, Danza y Gastronomía): 53 de esta agenda, los tres de la semilla base y
     los dos con el ingreso abierto. Quedan **52 futuros publicados** en el catálogo; de ellos,
     **4 agotados**, **5 con pocas entradas** y **3 en preventa** (todos sus sectores con lugar al 10 % o menos,
     el criterio de la tarjeta del catálogo). Además, **2 suspendidos**, **2 que ya pasaron** y
     los dos en curso. Aparte, los dos «En revisión» de una organizadora nueva;
   - artistas, elencos y obras ficticios. «Duki en Rosario», de la semilla base, pasa a ser
     «Brisa Norte en Rosario»: la semilla base no se toca porque la usan las pruebas;
   - una descripción breve por evento (Eventos.Descripcion) y, si se arma con
     tools/RearmarDemostracion.ps1, una portada por evento (BaseDatos/portadas/);
   - sectores con el precio bajando a medida que se alejan del escenario (Platea preferencial,
     Platea, Cabecera, Popular; VIP, Campo delantero, Campo general). Se insertan en ese orden,
     también los de la semilla base, que se reordenan acá. RN-38: la suma de los sectores no
     pasa la capacidad de la sede;
   - ventas repartidas desparejo: agotados «Clásico Rosarino» (semilla base), «Risas bajo cero»
     y «El circo de las burbujas»; con pocas entradas «Noches de jazz en el puerto», «Contame
     otra», «Raíces: ballet contemporáneo» y «Noche de vinos de altura»; varios a media venta y
     algunos sin ninguna venta;
   - 58 clientes nuevos (14 con nombre fijo y 44 generados) y los tres de la semilla base, con un
     historial que da exactamente su nivel (RN-19: Bronce 0-2, Plata 3-6, Oro 7 o más compras en 12
     meses). Quedan unos 20 por nivel y nadie pasa de 12 compras en el año: la semilla lo comprueba;
   - importes calculados como GestorFidelizacion.CalcularDescuento: descuento solo sobre las
     entradas (RN-20, RN-21), cargo sobre el subtotal con descuento, servicios sin descuento
     y seguro por entrada (RN-28). El nivel de cada compra es el vigente al hacerla: sube
     después de cada compra confirmada (RN-22);
   - ingresos registrados en los eventos que ya pasaron, una lista de espera en el evento
     agotado y solicitudes de Organizador pendientes, aprobada y rechazada (RN-52);
   - Eventos.Categoria admite hoy solo Concierto, Deportivo, Teatro y Cultural en la aplicación
     (GestorEventos.Categorias). Las otras cuatro se muestran, pero filtrarlas y editarlas
     depende de T-149 (Codex).
   - para mostrar en vivo (T-56, 27/11), con fechas relativas al momento de armarla: dos
     eventos del Organizador de la demostración con el ingreso abierto (empezaron hace media
     hora y hora y media; códigos EA-HOY-1-01 a 08 y EA-HOY-2-01 a 08, los pares sin usar) y
     dos eventos «En revisión» de una organizadora nueva sin eventos aprobados (RN-54). Por
     eso la base se arma el mismo día de la demostración.

   La contraseña de los organizadores nuevos es la misma de las cuentas de la semilla base.
   La batería de pruebas no usa esta semilla: corre sobre BddEventAura_Pruebas. Solo la usa
   Pruebas/CapturarReforma.ps1 para la base BddEventAura_Capturas_Demostracion.

   Los CUIT, teléfonos y alias bancarios son ficticios a propósito: pasan las validaciones
   del sistema, pero no corresponden a ninguna persona ni cuenta real. */
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF RIGHT(DB_NAME(), LEN('_Demostracion')) <> '_Demostracion'
    THROW 51000, 'Esta semilla se ejecuta solo en una base _Demostracion.', 1;

DECLARE @organizador INT = (SELECT ID FROM Usuario WHERE Mail = 'organizador@eventaura.com');
DECLARE @admin INT = (SELECT ID FROM Usuario WHERE Mail = 'admin@eventaura.com');
DECLARE @bronce INT = (SELECT ID FROM Usuario WHERE Mail = 'bronce@eventaura.com');
DECLARE @plata INT = (SELECT ID FROM Usuario WHERE Mail = 'plata@eventaura.com');
DECLARE @oro INT = (SELECT ID FROM Usuario WHERE Mail = 'oro@eventaura.com');
IF @organizador IS NULL OR @admin IS NULL OR @bronce IS NULL OR @plata IS NULL OR @oro IS NULL
    THROW 51001, 'Aplicar primero la semilla base y las migraciones.', 1;
IF EXISTS (SELECT 1 FROM Usuario WHERE Mail LIKE '%@demo.eventaura.example')
    RETURN;
IF NOT EXISTS (SELECT 1 FROM Locales WHERE PropietarioID = @organizador AND Nombre = 'Sala Demostrativa EventAura')
   OR NOT EXISTS (SELECT 1 FROM SolicitudesOrganizador WHERE UsuarioID = @bronce AND Estado = 'Pendiente')
    THROW 51002, 'Falta el local o la solicitud de la semilla base.', 1;
IF COL_LENGTH('dbo.Eventos', 'Descripcion') IS NULL
    THROW 51021, 'Falta Eventos.Descripcion: aplicar 01-esquema.sql actualizado o 17-descripcion-eventos.sql.', 1;

DECLARE @hoy DATE = CAST(GETDATE() AS DATE);
DECLARE @ahora DATETIME = GETDATE();
DECLARE @mes DATE = DATEFROMPARTS(YEAR(@hoy), MONTH(@hoy), 1);
DECLARE @hash VARCHAR(200) = (SELECT Contraseña FROM Usuario WHERE ID = @bronce);
-- Porcentajes e importes de los mismos parámetros que usa la aplicación.
DECLARE @cargo DECIMAL(8,4) = (SELECT CAST(Valor AS DECIMAL(8,4)) FROM Parametros WHERE Clave = 'CARGO_SERVICIO');
DECLARE @descuentoPlata DECIMAL(8,4) = (SELECT CAST(Valor AS DECIMAL(8,4)) FROM Parametros WHERE Clave = 'DESCUENTO_PLATA');
DECLARE @descuentoOro DECIMAL(8,4) = (SELECT CAST(Valor AS DECIMAL(8,4)) FROM Parametros WHERE Clave = 'DESCUENTO_ORO');
DECLARE @umbralPlata INT = (SELECT CAST(Valor AS INT) FROM Parametros WHERE Clave = 'FIDELIDAD_UMBRAL_PLATA');
DECLARE @umbralOro INT = (SELECT CAST(Valor AS INT) FROM Parametros WHERE Clave = 'FIDELIDAD_UMBRAL_ORO');
DECLARE @ventana INT = (SELECT CAST(Valor AS INT) FROM Parametros WHERE Clave = 'FIDELIDAD_VENTANA_MESES');
DECLARE @prima DECIMAL(12,2) = (SELECT CAST(Valor AS DECIMAL(12,2)) FROM Parametros WHERE Clave = 'SEGURO_PRECIO');
DECLARE @horasSeguro INT = (SELECT CAST(Valor AS INT) FROM Parametros WHERE Clave = 'SEGURO_HORAS_COBERTURA');
IF @cargo IS NULL OR @descuentoPlata IS NULL OR @descuentoOro IS NULL OR @umbralPlata IS NULL
   OR @umbralOro IS NULL OR @ventana IS NULL OR @prima IS NULL OR @horasSeguro IS NULL
    THROW 51003, 'Faltan parámetros de fidelización, cargo o seguro.', 1;

BEGIN TRANSACTION;

-- La semilla base aproxima el historial de estos perfiles con compras sin detalle.
-- En la demostración lo reemplazamos con las compras y entradas de esta agenda.
DELETE c FROM Compras c
WHERE c.ID_Usuario IN (@plata, @oro)
  AND NOT EXISTS (SELECT 1 FROM Entradas e WHERE e.ID_Compra = c.ID)
  AND NOT EXISTS (SELECT 1 FROM CompraServicios s WHERE s.ID_Compra = c.ID)
  AND NOT EXISTS (SELECT 1 FROM Pagos p WHERE p.ID_Compra = c.ID);

-- ═══════════════ Sedes ═══════════════
-- El local de la semilla base pasa a ser el Galpón 17. Sus eventos de la semilla base siguen
-- ahí, y el de mayor aforo («Duki en Rosario») suma 2.900 lugares: la capacidad no puede
-- bajar de eso (RN-38).
UPDATE Locales
SET Nombre = 'Galpón 17', Direccion = 'Estévez Boero 600, Rosario', Capacidad = 3000
WHERE PropietarioID = @organizador AND Nombre = 'Sala Demostrativa EventAura';

-- ═══════════════ Organizadores ═══════════════
-- Ocho más, ya aprobados y con el primer evento aprobado (RN-54): publican directo.
DECLARE @productoras TABLE (Clave VARCHAR(10) PRIMARY KEY, Nombre VARCHAR(40), Apellido VARCHAR(40), Mail VARCHAR(150));
INSERT @productoras VALUES
('comedia', 'Laura',  'Méndez',  'laura.mendez@demo.eventaura.example'),
('cultura', 'Diego',  'Sosa',    'diego.sosa@demo.eventaura.example'),
('santafe', 'Carla',  'Peralta', 'carla.peralta@demo.eventaura.example'),
('cordoba', 'Ramiro', 'Quiroga', 'ramiro.quiroga@demo.eventaura.example'),
('parana',  'Inés',   'Correa',  'ines.correa@demo.eventaura.example'),
('baires',  'Gabriel','Ortiz',   'gabriel.ortiz@demo.eventaura.example'),
('mendoza', 'Mariana','Funes',   'mariana.funes@demo.eventaura.example'),
('deportes','Hernán', 'Vidal',   'hernan.vidal@demo.eventaura.example');
INSERT Usuario (Nombre, Apellido, Mail, Contraseña, TipoUsuario, Nivel, FechaUltimaEvaluacion)
SELECT Nombre, Apellido, Mail, @hash, 'Organizador', 'Bronce', @mes FROM @productoras;
INSERT Propietario (ID, PrimerEventoAprobado)
SELECT u.ID, 1 FROM Usuario u JOIN @productoras p ON p.Mail = u.Mail;

-- Dieciséis sedes más; con el Galpón 17, 17 en seis ciudades. La dirección termina siempre en
-- «, Ciudad»: es lo que puede usar un filtro por ciudad. Las ocho primeras son las de la versión
-- anterior; las otras ocho tienen nombre ficticio y una dirección verosímil.
INSERT INTO Locales (Nombre, Direccion, Capacidad, PropietarioID)
SELECT s.Nombre, s.Direccion, s.Capacidad, ISNULL(u.ID, @organizador)
FROM (VALUES
    ('Galpón 11',                       'Estévez Boero 980, Rosario',       420, NULL),
    ('Teatro Municipal La Comedia',     'Mitre 958, Rosario',               620, 'comedia'),
    ('Cultural Fontanarrosa',           'San Martín 1080, Rosario',         280, 'cultura'),
    ('Centro Cultural Parque Alem',     'Nansen 100, Rosario',              180, 'cultura'),
    ('Teatro Municipal 1° de Mayo',     'San Martín 2020, Santa Fe',        900, 'santafe'),
    ('Teatro del Libertador',           'Av. Vélez Sarsfield 365, Córdoba', 1000, 'cordoba'),
    ('Teatro 3 de Febrero',             '25 de Junio 60, Paraná',           700, 'parana'),
    ('Teatro Ópera',                    'Av. Corrientes 860, Buenos Aires', 2000, 'baires'),
    ('Sótano de Risas',                 'Corrientes 1150, Rosario',         160, 'comedia'),
    ('Sala Belgrano',                   'Av. Cabildo 2150, Buenos Aires',   450, 'baires'),
    ('Molino Cultural',                 'Bv. Gálvez 1500, Santa Fe',       1200, 'santafe'),
    ('Predio Ferial del Suquía',        'Av. Cárcano 1200, Córdoba',       5000, 'cordoba'),
    ('Teatro Cordillera',               'Av. San Martín 1250, Mendoza',     900, 'mendoza'),
    ('Bodega El Retiro',                'Carril Godoy Cruz 3200, Mendoza',  400, 'mendoza'),
    ('Estadio Cubierto del Parque',     'Bv. 27 de Febrero 1650, Rosario', 4000, 'deportes'),
    ('Estadio Cubierto Costanera',      'Av. Costanera Rafael Obligado 1221, Buenos Aires', 6000, 'deportes')
) AS s(Nombre, Direccion, Capacidad, Clave)
LEFT JOIN @productoras p ON p.Clave = s.Clave
LEFT JOIN Usuario u ON u.Mail = p.Mail;

-- ═══════════════ Clientes ═══════════════
-- Objetivo: compras confirmadas que tendrá cada uno en la ventana de 12 meses. Da su nivel
-- (RN-19). Para los Oro, 0 significa «el mínimo de Oro más lo que sobre del plan de ventas».
DECLARE @personas TABLE (Nombre VARCHAR(40), Apellido VARCHAR(40), Mail VARCHAR(150), Nivel VARCHAR(8), Objetivo INT);
INSERT @personas VALUES
('Malena','Ríos','malena.rios@demo.eventaura.example','Bronce',1),
('Mateo','Luna','mateo.luna@demo.eventaura.example','Bronce',2),
('Lucía','Vega','lucia.vega@demo.eventaura.example','Bronce',1),
('Joaquín','Arias','joaquin.arias@demo.eventaura.example','Bronce',2),
('Agustina','Ferreyra','agustina.ferreyra@demo.eventaura.example','Bronce',2),
('Clara','Molina','clara.molina@demo.eventaura.example','Plata',3),
('Julián','Silva','julian.silva@demo.eventaura.example','Plata',5),
('Emilia','Costa','emilia.costa@demo.eventaura.example','Plata',4),
('Facundo','Godoy','facundo.godoy@demo.eventaura.example','Plata',6),
('Sofía','Acosta','sofia.acosta@demo.eventaura.example','Oro',0),
('Tomás','Ibarra','tomas.ibarra@demo.eventaura.example','Oro',0),
('Valentina','Bernal','valentina.bernal@demo.eventaura.example','Oro',0),
('Martina','Paz','martina.paz@demo.eventaura.example','Oro',0),
('Nicolás','Benítez','nicolas.benitez@demo.eventaura.example','Oro',0);
-- Se dan de alta en Bronce: el nivel final sale del historial, al terminar.
INSERT Usuario (Nombre, Apellido, Mail, Contraseña, TipoUsuario, Nivel, FechaUltimaEvaluacion)
SELECT Nombre, Apellido, Mail, @hash, 'Cliente', 'Bronce', @mes FROM @personas;
INSERT Cliente (ID)
SELECT u.ID FROM Usuario u JOIN @personas p ON p.Mail = u.Mail;

DECLARE @clientes TABLE (ID INT PRIMARY KEY, Nivel VARCHAR(8), Objetivo INT);
INSERT @clientes (ID, Nivel, Objetivo)
SELECT u.ID, p.Nivel, p.Objetivo FROM Usuario u JOIN @personas p ON p.Mail = u.Mail;
-- Los de la semilla base. El cliente Oro ya tiene una compra con entradas (la del evento
-- agotado de la semilla base); con las de acá queda en Oro igual.
INSERT @clientes (ID, Nivel, Objetivo) VALUES (@bronce, 'Bronce', 2), (@plata, 'Plata', 4), (@oro, 'Oro', 0);

-- ═══════════════ Agenda ═══════════════
-- 53 eventos. Con los tres de la semilla base y los dos con el ingreso abierto, 58 de cartelera.
-- Dias es relativo a hoy: uno ya pasó (Milonga de los andenes) y el resto cae en los próximos
-- cuatro meses. Estado: Publicado salvo los dos suspendidos (10 y 20).
DECLARE @agenda TABLE (Pos INT PRIMARY KEY, Nombre VARCHAR(100), Dias INT, Hora INT,
                       Categoria VARCHAR(20), Sede VARCHAR(100), Estado VARCHAR(12), Descripcion NVARCHAR(400),
                       Evento INT NULL);
INSERT @agenda (Pos, Nombre, Dias, Hora, Categoria, Sede, Estado, Descripcion) VALUES
( 1,'Milonga de los andenes',              -20,22,'Concierto','Galpón 11','Publicado',
    N'Orquesta de tango en vivo y pista abierta toda la noche, con clase de baile para principiantes antes del primer set.'),
( 2,'Noches de jazz en el puerto',           9,21,'Concierto','Galpón 11','Publicado',
    N'Un cuarteto de jazz recorre estándares y composiciones propias, con mesas frente al escenario y barra abierta.'),
( 3,'Guitarras del litoral',                17,21,'Concierto','Galpón 11','Publicado',
    N'Tres guitarristas del litoral cruzan chamamé, zamba y milonga en un concierto acústico de dos horas.'),
( 4,'Orquesta Típica del Litoral',          34,21,'Concierto','Teatro Municipal La Comedia','Publicado',
    N'Catorce músicos en escena con un repertorio de tangos clásicos y arreglos nuevos para bandoneón y cuerdas.'),
( 5,'Cuarteto del centro',                  15,22,'Concierto','Teatro del Libertador','Publicado',
    N'La banda de cuarteto más convocante de la temporada presenta su nuevo disco en el centro de Córdoba.'),
( 6,'Los Médanos: gira de verano',          96,21,'Concierto','Teatro Municipal 1° de Mayo','Publicado',
    N'Rock santafesino con guitarras al frente: la banda repasa sus tres discos y estrena canciones.'),
( 7,'La casa del río',                      22,21,'Teatro','Teatro Municipal La Comedia','Publicado',
    N'Una familia vuelve a la casa de la costa para venderla y cada habitación despierta un recuerdo. Drama con humor.'),
( 8,'Una noche en el puerto',               38,21,'Teatro','Teatro Ópera','Publicado',
    N'Comedia musical con veinte artistas en escena, orquesta en vivo y la historia de un bar que no quiere cerrar.'),
( 9,'El último tren a Rufino',              26,20,'Teatro','Teatro Municipal 1° de Mayo','Publicado',
    N'Cuatro desconocidos comparten el último vagón de la noche. Thriller de cámara, apto para mayores de 13 años.'),
(10,'Bajo la misma luna',                   58,21,'Teatro','Teatro 3 de Febrero','Suspendido',
    N'Dos hermanas se reencuentran después de veinte años. Función suspendida por el organizador; la nueva fecha se informará.'),
(11,'La orilla invisible',                  70,20,'Teatro','Teatro Cordillera','Publicado',
    N'Obra de autor sobre un pueblo que desaparece bajo el agua de una represa. Elenco mendocino y música original.'),
(12,'Risas bajo cero',                      11,22,'Stand-up','Sótano de Risas','Publicado',
    N'Cinco comediantes y un presentador en la noche más fría del sótano. Una hora y media de humor sin red.'),
(13,'Contame otra',                         19,22,'Stand-up','Sala Belgrano','Publicado',
    N'Unipersonal de humor sobre las historias que se cuentan en cada familia y que nadie se anima a desmentir.'),
(14,'Monólogos de sobremesa',               31,21,'Stand-up','Sótano de Risas','Publicado',
    N'Ciclo de monólogos con invitados distintos cada mes, en formato de mesa larga y picada para compartir.'),
(15,'Stand-up a la cordobesa',              44,22,'Stand-up','Teatro del Libertador','Publicado',
    N'Lo mejor del humor cordobés en una sola noche: cuatro comediantes, tonada incluida.'),
(16,'Noche de stand-up',                    64,22,'Stand-up','Teatro Ópera','Publicado',
    N'Seis humoristas de la nueva generación prueban su material en una de las salas más grandes de la avenida.'),
(17,'Copa de verano 3x3',                   13,17,'Deportivo','Centro Cultural Parque Alem','Publicado',
    N'Torneo de básquet 3x3 con dieciséis equipos, concurso de triples y música en vivo entre partidos.'),
(18,'Final de la Liga Rosarina de Básquet', 27,20,'Deportivo','Estadio Cubierto del Parque','Publicado',
    N'Los dos mejores equipos de la temporada definen el campeonato en partido único.'),
(19,'Gala internacional de vóley',          51,21,'Deportivo','Estadio Cubierto Costanera','Publicado',
    N'Partido amistoso entre dos selecciones sudamericanas, con presentación de los planteles y show de luces.'),
(20,'Encuentro de vóley mixto',             40,16,'Deportivo','Centro Cultural Parque Alem','Suspendido',
    N'Jornada de vóley mixto con equipos amateurs de la región. Suspendido por obras en el estadio.'),
(21,'Festival del río',                     52,20,'Festival','Galpón 17','Publicado',
    N'Doce bandas en dos escenarios frente al río, patio de comidas y feria de diseño. De la tarde a la madrugada.'),
(22,'Festival Cumbre del Litoral',          80,18,'Festival','Estadio Cubierto Costanera','Publicado',
    N'El festival de fin de verano reúne rock, pop y electrónica en una sola noche, con sector Platinum frente al escenario.'),
(23,'Fiesta de la cumbia santafesina',      23,23,'Festival','Molino Cultural','Publicado',
    N'Las orquestas de cumbia de la ciudad se suben al mismo escenario en una fiesta de seis horas.'),
(24,'Festival de bandas emergentes',       104,19,'Festival','Predio Ferial del Suquía','Publicado',
    N'Veinte bandas nuevas elegidas por convocatoria abierta, en tres escenarios al aire libre.'),
(25,'El circo de las burbujas',              6,16,'Infantil','Centro Cultural Parque Alem','Publicado',
    N'Payasos, malabares y burbujas gigantes en un espectáculo para toda la familia. Duración: 60 minutos.'),
(26,'Titiriteros del bosque',               16,17,'Infantil','Cultural Fontanarrosa','Publicado',
    N'Títeres de mesa y de guante cuentan tres historias del bosque con canciones para cantar entre todos.'),
(27,'La aventura de Pipo en el mar',        30,16,'Infantil','Teatro 3 de Febrero','Publicado',
    N'Un pequeño barco de papel sale a recorrer el mar. Teatro musical para chicos de 3 a 8 años.'),
(28,'Ciencia divertida: show de experimentos',45,15,'Infantil','Molino Cultural','Publicado',
    N'Explosiones de colores, nubes en un frasco y electricidad que se ve: la ciencia contada como un show.'),
(29,'Raíces: ballet contemporáneo',         12,20,'Danza','Cultural Fontanarrosa','Publicado',
    N'Una compañía de doce bailarines une danza contemporánea y folclore en una obra sobre la tierra y la memoria.'),
(30,'Ballet folclórico serrano',            47,20,'Danza','Teatro del Libertador','Publicado',
    N'Zambas, chacareras y malambo con cuarenta bailarines y músicos en vivo.'),
(31,'Tango de salón: gala de campeones',    35,21,'Danza','Teatro Ópera','Publicado',
    N'Las parejas ganadoras del último campeonato de tango de salón bailan con una orquesta típica en escena.'),
(32,'Danza urbana en escena',               74,20,'Danza','Teatro Cordillera','Publicado',
    N'Breaking, hip hop y house en una obra coreográfica con iluminación y música electrónica en vivo.'),
(33,'Noche de vinos de altura',             24,20,'Gastronomía','Bodega El Retiro','Publicado',
    N'Degustación guiada de ocho vinos de altura con quesos y panes de la región, entre las barricas de la bodega.'),
(34,'Feria de sabores del litoral',         20,12,'Gastronomía','Molino Cultural','Publicado',
    N'Cocineros de la región, pescados de río, dulces caseros y cerveza artesanal. Entrada con o sin degustación.'),
(35,'Asado criollo a cielo abierto',        66,13,'Gastronomía','Predio Ferial del Suquía','Publicado',
    N'Asadores de cinco provincias, fuegos encendidos desde temprano y música folclórica durante la tarde.'),
-- 36 a 53: más variedad para quien entra por primera vez (11/12/2026). 40, 45 y 52 tienen preventa (RN-39, al final).
(36,'Rock en el Molino',                    33,21,'Concierto','Molino Cultural','Publicado',
    N'Tres bandas de rock de la ciudad comparten escenario en el patio del molino, con sonido de estadio y barra propia.'),
(37,'Cantoras del Paraná',                  21,21,'Concierto','Teatro 3 de Febrero','Publicado',
    N'Cuatro voces de la costa entrerriana cantan chamarritas, valses y canciones propias con guitarra y acordeón.'),
(38,'El inspector de pájaros',              29,20,'Teatro','Sala Belgrano','Publicado',
    N'Comedia de enredos sobre un censo de aves que termina revelando los secretos de todo un edificio.'),
(39,'Cartas a una vecina',                  14,20,'Teatro','Cultural Fontanarrosa','Publicado',
    N'Dos vecinas se escriben durante un año sin conocerse. Una obra íntima para dos actrices y un piano.'),
(40,'Humor de sobremesa mendocina',         37,22,'Stand-up','Teatro Cordillera','Publicado',
    N'Tres comediantes cuyanos cuentan la sobremesa de domingo como nadie se animó a contarla. En preventa para suscriptores.'),
(41,'Risas en el litoral',                  55,22,'Stand-up','Teatro 3 de Febrero','Publicado',
    N'Noche de humor con cinco comediantes de Paraná, Santa Fe y Rosario, y un presentador que improvisa con el público.'),
(42,'Torneo de handball del Litoral',       18,19,'Deportivo','Estadio Cubierto del Parque','Publicado',
    N'Los ocho mejores equipos de la región juegan las semifinales y la final en una sola jornada.'),
(43,'Velada de boxeo amateur',              42,21,'Deportivo','Estadio Cubierto Costanera','Publicado',
    N'Doce combates de la liga amateur con la pelea de fondo por el título regional de peso mediano.'),
(44,'Final de futsal femenino',              9,18,'Deportivo','Centro Cultural Parque Alem','Publicado',
    N'Las dos mejores formaciones del torneo local definen el campeonato en una cancha a pocos metros de la tribuna.'),
(45,'Festival de verano en el Suquía',      88,17,'Festival','Predio Ferial del Suquía','Publicado',
    N'Dos escenarios junto al río, quince bandas y patio gastronómico de la tarde a la madrugada. En preventa para suscriptores.'),
(46,'Noche electrónica en el Galpón',       47,23,'Festival','Galpón 17','Publicado',
    N'Seis artistas de música electrónica, pantalla de luces y una pista que no se detiene hasta el amanecer.'),
(47,'Cuentos con canciones',                10,16,'Infantil','Teatro Municipal La Comedia','Publicado',
    N'Una narradora y dos músicos cuentan cuentos clásicos con canciones para cantar entre todos. Para chicos de 3 a 9 años.'),
(48,'Magia para chicos',                    25,16,'Infantil','Teatro Cordillera','Publicado',
    N'Un mago y su ayudante hacen desaparecer objetos, adivinan cartas y suben a los chicos al escenario.'),
(49,'Malambo y bombo legüero',              39,21,'Danza','Teatro Municipal 1° de Mayo','Publicado',
    N'Veinte malambistas y un ensamble de bombos legüeros en una obra sobre el zapateo y el ritmo del norte.'),
(50,'Flamenco del sur',                     61,21,'Danza','Teatro Ópera','Publicado',
    N'Una compañía de flamenco con cante, guitarra y cajón en vivo recorre soleás, alegrías y bulerías.'),
(51,'Ruta de la cerveza artesanal',         13,19,'Gastronomía','Galpón 11','Publicado',
    N'Diez cervecerías de la región, comida al paso y música en vivo. La entrada con degustación incluye cinco pintas chicas.'),
(52,'Cocina de río y fuego',                72,13,'Gastronomía','Galpón 17','Publicado',
    N'Cocineros del litoral preparan pescados de río a la parrilla y al disco frente al público. En preventa para suscriptores.'),
(53,'Vendimia de otoño',                   100,19,'Gastronomía','Bodega El Retiro','Publicado',
    N'Cena de cosecha entre las viñas, con cinco pasos y los vinos de la última vendimia.');

-- Siempre hay algo «este fin de semana» (el filtro de Fecha del catálogo): los títeres (26) van al
-- sábado y la feria (34) al domingo de la semana en que se arma la base. Si se arma un sábado, los
-- dos van al domingo; si se arma un domingo, a los del fin de semana siguiente. Nunca quedan en el
-- pasado: como mínimo, al día siguiente. 1900-01-06 fue sábado; no depende de SET DATEFIRST.
DECLARE @diaSemana INT = DATEDIFF(DAY, '19000106', @hoy) % 7;   -- 0 sábado, 1 domingo, 2 lunes…
UPDATE @agenda SET Dias = CASE @diaSemana WHEN 0 THEN 1 WHEN 1 THEN 6 ELSE 7 - @diaSemana END WHERE Pos = 26;
UPDATE @agenda SET Dias = CASE @diaSemana WHEN 0 THEN 1 WHEN 1 THEN 7 ELSE 8 - @diaSemana END WHERE Pos = 34;

-- Sectores por evento, del más cercano al escenario al más lejano: el precio baja en ese orden.
-- Vendidas = entradas que se cargan. Agotados: 12 y 25 (y «Clásico Rosarino», de la semilla
-- base). Pocas entradas, con todos sus sectores al 10 % o menos de lugar: 2, 13, 29 y 33.
-- Sin ventas: los suspendidos 10 y 20.
DECLARE @sectores TABLE (Pos INT, Orden INT, Nombre VARCHAR(50), Precio DECIMAL(12,2),
                         Capacidad INT, Vendidas INT, Sector INT NULL, PRIMARY KEY (Pos, Orden));
INSERT @sectores (Pos, Orden, Nombre, Precio, Capacidad, Vendidas) VALUES
( 1,1,'Mesas',                    19000,  12, 10),( 1,2,'General',              13000,  50, 40),
( 2,1,'Mesas frente al escenario',26000,  16, 15),( 2,2,'General',              18500,  40, 37),
( 3,1,'Mesas frente al escenario',31000,  24,  6),( 3,2,'General',              23500, 120, 18),
( 4,1,'Platea',                   22000, 300, 40),( 4,2,'Palcos',               18000,  60,  6),( 4,3,'Tertulia',12000,200,10),
( 5,1,'Platea preferencial',      38000, 200, 20),( 5,2,'Platea',               28000, 400, 30),( 5,3,'Cazuela', 16000,300, 4),
( 6,1,'Platea baja',              28000, 300,  6),( 6,2,'Platea alta',          20000, 300,  0),( 6,3,'Paraíso', 11000,200, 0),
( 7,1,'Platea',                   16000, 300, 45),( 7,2,'Palcos',               13000,  60,  8),( 7,3,'Tertulia', 9000,200, 6),
( 8,1,'Platea preferencial',      55000, 400, 30),( 8,2,'Platea',               42000, 800, 35),( 8,3,'Pullman', 30000,500,15),
( 8,4,'Superpullman',             20000, 300,  0),
( 9,1,'Platea baja',              26000, 300, 30),( 9,2,'Platea alta',          19000, 300, 12),( 9,3,'Paraíso', 10000,200, 2),
(10,1,'Platea',                   24000, 300,  0),(10,2,'Pullman',              17000, 200,  0),(10,3,'Galería', 10000,150, 0),
(11,1,'Platea',                   26000, 400, 14),(11,2,'Pullman',              18000, 300,  6),
(12,1,'Mesas',                    16000,  40, 40),(12,2,'Barra',                12000,  60, 60),
(13,1,'Platea',                   22000,  90, 84),(13,2,'Pullman',              16000,  50, 46),
(14,1,'Mesas',                    15000,  40, 12),(14,2,'Barra',                11000,  60,  9),
(15,1,'Platea',                   25000, 400, 22),(15,2,'Cazuela',              15000, 300,  5),
(16,1,'Platea',                   35000, 800, 25),(16,2,'Pullman',              25000, 600, 10),(16,3,'Superpullman',15000,400,0),
(17,1,'Preferencial',             13000,  40, 14),(17,2,'General',              10500, 100, 20),
(18,1,'Platea preferencial',      30000, 400, 40),(18,2,'Platea',               22000,1200, 50),(18,3,'Cabecera',14000,800,20),
(18,4,'Popular',                   9000,1200, 10),
(19,1,'Platea preferencial',      42000, 600, 25),(19,2,'Platea',               30000,2000, 30),(19,3,'Cabecera',18000,1200,10),
(19,4,'Popular',                  11000,1500,  5),
(20,1,'Preferencial',             12000,  30,  0),(20,2,'General',               9500, 120,  0),
(21,1,'VIP',                      89000,  60,  6),(21,2,'Campo delantero',      52000, 400, 20),(21,3,'Campo general',36000,1200,24),
(22,1,'Platinum',                120000, 200, 12),(22,2,'Campo VIP',            75000,1500, 20),(22,3,'Campo general',45000,3500,28),
(23,1,'VIP frente al escenario',  28000, 100,  6),(23,2,'Campo',                15000, 900, 30),
(24,1,'Campo delantero',          26000, 800, 10),(24,2,'Campo general',        18000,3000, 20),
(25,1,'Platea',                   12000,  80, 80),(25,2,'General',               8000,  40, 40),
(26,1,'Platea',                   11000, 150, 40),(26,2,'Pullman',               8500, 100, 12),
(27,1,'Platea',                   14000, 300, 24),(27,2,'Pullman',              10000, 200,  6),
(28,1,'Platea',                   12000, 300, 12),(28,2,'General',               8000, 500, 10),
(29,1,'Platea',                   18000,  60, 56),(29,2,'Pullman',              13000,  40, 37),
(30,1,'Platea preferencial',      34000, 200, 12),(30,2,'Platea',               24000, 400,  8),(30,3,'Cazuela', 14000,300, 0),
(31,1,'Platea preferencial',      48000, 400, 20),(31,2,'Platea',               36000, 800, 15),(31,3,'Pullman', 24000,500, 4),
(32,1,'Platea',                   20000, 400,  8),(32,2,'Pullman',              14000, 300,  2),
(33,1,'Experiencia con maridaje', 65000,  30, 28),(33,2,'Degustación general',  32000,  60, 55),
(34,1,'Acceso con degustación',   18000, 300, 20),(34,2,'Acceso general',        9000, 600, 20),
(35,1,'Mesa preferencial',        42000, 120,  8),(35,2,'Acceso general',       22000, 600, 14),
-- Agotado: 44. Pocas entradas: 39. Con preventa y sin ventas todavía: 40, 45 y 52.
(36,1,'Campo delantero', 30000, 300, 12),(36,2,'Campo general', 20000, 700,  8),
(37,1,'Platea', 24000, 300,  6),(37,2,'Pullman', 16000, 300,  3),
(38,1,'Platea', 30000, 250,  8),(38,2,'Pullman', 21000, 180,  2),
(39,1,'Platea', 17000,  40, 37),(39,2,'Pullman', 12000,  30, 28),
(40,1,'Platea',                   23000, 500,  0),(40,2,'Pullman',              15000, 300,  0),
(41,1,'Platea', 21000, 400,  4),(41,2,'Galería', 13000, 250,  0),
(42,1,'Platea', 15000,1000, 10),(42,2,'Popular', 8000,2000,  6),
(43,1,'Ringside', 50000, 200,  6),(43,2,'Platea', 30000,1500, 10),(43,3,'Popular', 12000,3000,  8),
(44,1,'Preferencial', 11000,  20, 20),(44,2,'General', 8000,  30, 30),
(45,1,'Campo VIP',                60000, 500,  0),(45,2,'Campo general',        32000,3500,  0),
(46,1,'VIP', 45000, 200,  4),(46,2,'Campo', 25000,2500, 10),
(47,1,'Platea', 10000, 300, 12),(47,2,'Tertulia', 8000, 200,  4),
(48,1,'Platea', 11000, 400,  5),(48,2,'Pullman', 8000, 300,  2),
(49,1,'Platea', 26000, 400,  4),(49,2,'Paraíso', 12000, 300,  0),
(50,1,'Platea preferencial', 46000, 500,  6),(50,2,'Platea', 34000, 900,  8),(50,3,'Pullman', 22000, 500,  2),
(51,1,'Acceso con degustación', 20000, 150, 10),(51,2,'Acceso general', 9000, 250,  6),
(52,1,'Mesa preferencial',        38000, 200,  0),(52,2,'Acceso general',       18000, 800,  0),
(53,1,'Experiencia con maridaje', 70000,  40,  2),(53,2,'Degustación general', 34000, 120,  3);

-- Servicios que ofrece cada evento (RN-14), por tipo de servicio de la semilla base.
DECLARE @ofertas TABLE (Pos INT, Tipo VARCHAR(20));
INSERT @ofertas VALUES
(1,'Merchandising'),(2,'Merchandising'),(3,'Merchandising'),(4,'Traslado'),
(5,'Hospedaje'),(5,'Merchandising'),(6,'Traslado'),(6,'Merchandising'),
(8,'Hospedaje'),(8,'Traslado'),(8,'VIP'),(9,'Hospedaje'),(11,'Hospedaje'),
(12,'Merchandising'),(13,'Hospedaje'),(15,'Hospedaje'),(16,'Hospedaje'),
(17,'Merchandising'),(18,'Merchandising'),(18,'Traslado'),(19,'Hospedaje'),(19,'Merchandising'),
(21,'Merchandising'),(21,'Traslado'),(21,'Hospedaje'),(21,'VIP'),
(22,'Hospedaje'),(22,'Traslado'),(22,'Merchandising'),(22,'VIP'),
(23,'Merchandising'),(23,'Traslado'),(24,'Merchandising'),(26,'Merchandising'),
(31,'Hospedaje'),(33,'Traslado'),(33,'Hospedaje'),(35,'Traslado'),
(36,'Merchandising'),(38,'Hospedaje'),(40,'Hospedaje'),(43,'Traslado'),(45,'Hospedaje'),(45,'Traslado'),
(45,'Merchandising'),(45,'VIP'),(46,'Merchandising'),(46,'Traslado'),(50,'Hospedaje'),(50,'VIP'),(53,'Traslado');

DECLARE @pos INT = 1, @evento INT;
WHILE @pos <= (SELECT MAX(Pos) FROM @agenda)
BEGIN
    INSERT Eventos (Nombre, Fecha, LocalID, Categoria, Estado, Descripcion)
    SELECT a.Nombre, DATEADD(HOUR, a.Hora, CONVERT(DATETIME, DATEADD(DAY, a.Dias, @hoy))), l.ID, a.Categoria, a.Estado, a.Descripcion
    FROM @agenda a JOIN Locales l ON l.Nombre = a.Sede
    WHERE a.Pos = @pos;
    SET @evento = SCOPE_IDENTITY();
    UPDATE @agenda SET Evento = @evento WHERE Pos = @pos;
    INSERT Sectores (EventoID, Nombre, Precio, Capacidad)
    SELECT @evento, Nombre, Precio, Capacidad FROM @sectores WHERE Pos = @pos ORDER BY Orden;
    INSERT ServiciosEvento (ID_Evento, ID_Servicio)
    SELECT @evento, MIN(s.ID) FROM @ofertas o JOIN Servicios s ON s.Tipo = o.Tipo AND s.Activo = 1
    WHERE o.Pos = @pos GROUP BY o.Tipo;
    SET @pos += 1;
END;
UPDATE s SET Sector = x.ID
FROM @sectores s JOIN @agenda a ON a.Pos = s.Pos JOIN Sectores x ON x.EventoID = a.Evento AND x.Nombre = s.Nombre;

IF EXISTS (SELECT 1 FROM @agenda WHERE Evento IS NULL) OR EXISTS (SELECT 1 FROM @sectores WHERE Sector IS NULL)
    THROW 51004, 'No se pudo ubicar una sede o un sector de la agenda.', 1;

-- Preventa (RN-39): solo los suscriptores compran hasta FinPreventa. Ninguno de los tres tiene ventas cargadas.
UPDATE e SET FinPreventa = DATEADD(HOUR, 10, CONVERT(DATETIME, DATEADD(DAY, p.Dias, @hoy)))
FROM Eventos e JOIN @agenda a ON a.Evento = e.ID JOIN (VALUES (40, 8), (45, 15), (52, 12)) AS p(Pos, Dias) ON p.Pos = a.Pos;

-- ═══════════════ Los eventos de la semilla base ═══════════════
-- «Duki en Rosario» nombra a un artista real: acá pasa a ser una banda ficticia. La semilla base
-- no cambia, porque la usan las pruebas. «Clásico Rosarino» se juega en un estadio, no en un
-- galpón. Los sectores de los tres se reordenan del más caro al más barato, que es el orden de
-- cercanía al escenario: se intercambia el contenido de las filas y las entradas siguen a su
-- sector (las del evento agotado), así cada entrada conserva su precio.
UPDATE Eventos SET Nombre = 'Brisa Norte en Rosario', Categoria = 'Concierto',
       Descripcion = N'La banda presenta su tercer disco con un show de dos horas, pantallas y un sector VIP frente al escenario.'
WHERE Nombre = 'Duki en Rosario';
UPDATE e SET LocalID = l.ID,
       Descripcion = N'El partido más esperado del año. Entradas por sector: los tres se agotaron en la preventa.'
FROM Eventos e JOIN Locales l ON l.Nombre = 'Estadio Cubierto del Parque'
WHERE e.Nombre = 'Clásico Rosarino';
UPDATE Eventos SET Descripcion = N'Tres obras breves de grupos independientes de la ciudad, en una sola función.'
WHERE Nombre = 'Noche de Teatro Independiente';
DECLARE @orden TABLE (Viejo INT PRIMARY KEY, Nuevo INT, Nombre VARCHAR(50), Precio DECIMAL(12,2), Capacidad INT, Reservada INT);
WITH base AS (
    SELECT x.ID, x.EventoID, x.Nombre, x.Precio, x.Capacidad, x.CantidadReservada,
           ROW_NUMBER() OVER (PARTITION BY x.EventoID ORDER BY x.Precio DESC, x.ID) AS porPrecio,
           ROW_NUMBER() OVER (PARTITION BY x.EventoID ORDER BY x.ID) AS porId
    FROM Sectores x JOIN Eventos e ON e.ID = x.EventoID
    WHERE e.Nombre IN ('Brisa Norte en Rosario', 'Clásico Rosarino', 'Noche de Teatro Independiente'))
INSERT @orden (Viejo, Nuevo, Nombre, Precio, Capacidad, Reservada)
SELECT a.ID, b.ID, a.Nombre, a.Precio, a.Capacidad, a.CantidadReservada
FROM base a JOIN base b ON b.EventoID = a.EventoID AND b.porId = a.porPrecio;
UPDATE x SET Nombre = o.Nombre, Precio = o.Precio, Capacidad = o.Capacidad, CantidadReservada = o.Reservada
FROM Sectores x JOIN @orden o ON o.Nuevo = x.ID;
UPDATE en SET ID_Sector = o.Nuevo FROM Entradas en JOIN @orden o ON o.Viejo = en.ID_Sector;

IF EXISTS (SELECT 1 FROM Sectores x JOIN Eventos e ON e.ID = x.EventoID JOIN Locales l ON l.ID = e.LocalID
           GROUP BY e.ID, l.Capacidad HAVING SUM(x.Capacidad) > l.Capacidad)
    THROW 51005, 'Un evento supera la capacidad de su sede (RN-38).', 1;

-- ═══════════════ Plan de ventas ═══════════════
-- Cada sector se vende en compras de 1 a 6 entradas. Las compras van hacia atrás desde la
-- víspera del evento (o desde hoy, si el evento es futuro), separadas por día y medio.
DECLARE @plan TABLE (ID INT IDENTITY PRIMARY KEY, Pos INT, Sector INT, Precio DECIMAL(12,2),
                     Cantidad INT, Venta DATETIME, Comprador INT NULL);
DECLARE @tandas TABLE (n INT PRIMARY KEY, Cantidad INT);
INSERT @tandas VALUES (0,2),(1,4),(2,1),(3,3),(4,2),(5,5),(6,6);
DECLARE @sPos INT, @sOrden INT, @sSector INT, @sPrecio DECIMAL(12,2), @restan INT, @k INT,
        @q INT, @fin DATETIME, @fechaEvento DATETIME;
DECLARE sectoresCur CURSOR LOCAL FAST_FORWARD FOR
    SELECT s.Pos, s.Orden, s.Sector, s.Precio, s.Vendidas, e.Fecha
    FROM @sectores s JOIN @agenda a ON a.Pos = s.Pos JOIN Eventos e ON e.ID = a.Evento
    WHERE s.Vendidas > 0 ORDER BY s.Pos, s.Orden;
OPEN sectoresCur;
FETCH NEXT FROM sectoresCur INTO @sPos, @sOrden, @sSector, @sPrecio, @restan, @fechaEvento;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @fin = IIF(DATEADD(DAY, -1, @fechaEvento) < @ahora, DATEADD(DAY, -1, @fechaEvento), DATEADD(HOUR, -2, @ahora));
    SET @k = 0;
    WHILE @restan > 0
    BEGIN
        SET @q = (SELECT Cantidad FROM @tandas WHERE n = (@sPos + @sOrden + @k) % 7);
        IF @q > @restan SET @q = @restan;
        INSERT @plan (Pos, Sector, Precio, Cantidad, Venta)
        VALUES (@sPos, @sSector, @sPrecio, @q, DATEADD(MINUTE, -(2160 * @k + 47 * @sOrden + 13 * @sPos), @fin));
        SET @restan -= @q;
        SET @k += 1;
    END;
    FETCH NEXT FROM sectoresCur INTO @sPos, @sOrden, @sSector, @sPrecio, @restan, @fechaEvento;
END;
CLOSE sectoresCur; DEALLOCATE sectoresCur;

-- Más clientes para repartir el plan de ventas con cantidades verosímiles (RN-19: Bronce de 0 a 2
-- compras en 12 meses, Plata de 3 a 6, Oro desde 7). Sin esto, los pocos clientes Oro absorbían
-- todo lo que sobraba y quedaban con más de 40 compras cada uno. Se suman de a tres (Bronce, Plata y
-- Oro), mientras alcancen las compras; para el cálculo, un Oro cuenta como 9.
DECLARE @compras INT = (SELECT COUNT(*) FROM @plan);
DECLARE @libres INT = @compras - (SELECT SUM(Objetivo) FROM @clientes WHERE Nivel <> 'Oro')
                    - (SELECT COUNT(*) FROM @clientes WHERE Nivel = 'Oro') * 9;
DECLARE @nombres TABLE (Orden INT, Nombre VARCHAR(40), Clave VARCHAR(40));
INSERT @nombres VALUES (1,'Camila','camila'),(2,'Gonzalo','gonzalo'),(3,'Rocío','rocio'),(4,'Ignacio','ignacio'),
    (5,'Florencia','florencia'),(6,'Lautaro','lautaro'),(7,'Milagros','milagros'),(8,'Santiago','santiago'),
    (9,'Abril','abril'),(10,'Franco','franco'),(11,'Josefina','josefina'),(12,'Benjamín','benjamin'),
    (13,'Delfina','delfina'),(14,'Thiago','thiago'),(15,'Catalina','catalina'),(16,'Bautista','bautista');
DECLARE @apellidos TABLE (Orden INT, Apellido VARCHAR(40), Clave VARCHAR(40));
INSERT @apellidos VALUES (1,'Gómez','gomez'),(2,'Romero','romero'),(3,'Medina','medina'),
    (4,'Herrera','herrera'),(5,'Domínguez','dominguez'),(6,'Ojeda','ojeda');
DECLARE @extra TABLE (k INT PRIMARY KEY, Nombre VARCHAR(40), Apellido VARCHAR(40), Mail VARCHAR(150),
                      Nivel VARCHAR(8), Objetivo INT, Peso INT);
INSERT @extra (k, Nombre, Apellido, Mail)
SELECT ROW_NUMBER() OVER (ORDER BY a.Orden, n.Orden), n.Nombre, a.Apellido,
       n.Clave + '.' + a.Clave + '@demo.eventaura.example'
FROM @nombres n CROSS JOIN @apellidos a;
UPDATE @extra SET Nivel = CHOOSE(k % 3 + 1, 'Oro', 'Bronce', 'Plata'),
                  Objetivo = CHOOSE(k % 3 + 1, 0, 1 + k % 2, 3 + k % 4);
UPDATE @extra SET Peso = IIF(Nivel = 'Oro', 9, Objetivo);
DELETE e FROM @extra e
WHERE e.k > ISNULL((SELECT MAX(t.k) FROM (SELECT k, SUM(Peso) OVER (ORDER BY k) AS acumulado FROM @extra) t
                    WHERE t.acumulado <= @libres), 0);
INSERT Usuario (Nombre, Apellido, Mail, Contraseña, TipoUsuario, Nivel, FechaUltimaEvaluacion)
SELECT Nombre, Apellido, Mail, @hash, 'Cliente', 'Bronce', @mes FROM @extra;
INSERT Cliente (ID) SELECT u.ID FROM Usuario u JOIN @extra e ON e.Mail = u.Mail;
INSERT @clientes (ID, Nivel, Objetivo) SELECT u.ID, e.Nivel, e.Objetivo FROM Usuario u JOIN @extra e ON e.Mail = u.Mail;

-- Los Oro se reparten lo que sobra después de los objetivos de Bronce y Plata.
DECLARE @fijas INT = (SELECT SUM(Objetivo) FROM @clientes WHERE Nivel <> 'Oro');
DECLARE @cantOro INT = (SELECT COUNT(*) FROM @clientes WHERE Nivel = 'Oro');
DECLARE @sobran INT = @compras - @fijas - @cantOro * @umbralOro;
IF @sobran < 0
    THROW 51006, 'El plan de ventas no alcanza para el historial de los clientes Oro.', 1;
WITH oros AS (SELECT ID, ROW_NUMBER() OVER (ORDER BY ID) AS n FROM @clientes WHERE Nivel = 'Oro')
UPDATE c SET Objetivo = @umbralOro + @sobran / @cantOro + IIF(o.n <= @sobran % @cantOro, 1, 0)
FROM @clientes c JOIN oros o ON o.ID = c.ID;

-- Cada cliente aparece tantas veces como su objetivo, repartido a lo largo del semestre; la
-- compra n-ésima en el tiempo va al cliente del lugar n-ésimo.
WITH numeros AS (SELECT TOP (200) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS k FROM sys.all_objects),
lugares AS (
    SELECT c.ID, ROW_NUMBER() OVER (ORDER BY (n.k - 0.5) / c.Objetivo, c.ID) AS orden
    FROM @clientes c JOIN numeros n ON n.k <= c.Objetivo),
ventas AS (SELECT ID, ROW_NUMBER() OVER (ORDER BY Venta, ID) AS orden FROM @plan)
UPDATE p SET Comprador = l.ID
FROM @plan p JOIN ventas v ON v.ID = p.ID JOIN lugares l ON l.orden = v.orden;
IF EXISTS (SELECT 1 FROM @plan WHERE Comprador IS NULL)
    THROW 51007, 'Quedó una compra sin comprador.', 1;

-- ═══════════════ Compras, pagos, entradas, servicios y seguros ═══════════════
-- En orden cronológico: el nivel de cada compra es el que el cliente tenía al hacerla
-- (compras confirmadas previas en la ventana; RN-19 y RN-22).
DECLARE @pID INT, @pPos INT, @pSector INT, @pPrecio DECIMAL(12,2), @pCant INT, @pVenta DATETIME,
        @cliente INT, @previas INT, @nivel VARCHAR(8), @tasa DECIMAL(8,4), @base DECIMAL(12,2),
        @descuento DECIMAL(12,2), @subtotal DECIMAL(12,2), @comision DECIMAL(12,2),
        @servicio INT, @precioServicio DECIMAL(12,2), @conSeguro BIT, @seguro DECIMAL(12,2),
        @compra INT, @eventoCompra INT, @tarjeta CHAR(4);
DECLARE comprasCur CURSOR LOCAL FAST_FORWARD FOR
    SELECT p.ID, p.Pos, p.Sector, p.Precio, p.Cantidad, p.Venta, p.Comprador, a.Evento, e.Fecha
    FROM @plan p JOIN @agenda a ON a.Pos = p.Pos JOIN Eventos e ON e.ID = a.Evento
    ORDER BY p.Venta, p.ID;
OPEN comprasCur;
FETCH NEXT FROM comprasCur INTO @pID, @pPos, @pSector, @pPrecio, @pCant, @pVenta, @cliente, @eventoCompra, @fechaEvento;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @previas = (SELECT COUNT(*) FROM Compras WHERE ID_Usuario = @cliente AND Estado = 'Confirmada'
                    AND FechaCompra >= DATEADD(MONTH, -@ventana, @pVenta) AND FechaCompra < @pVenta);
    SET @nivel = CASE WHEN @previas >= @umbralOro THEN 'Oro' WHEN @previas >= @umbralPlata THEN 'Plata' ELSE 'Bronce' END;
    SET @tasa = CASE @nivel WHEN 'Plata' THEN @descuentoPlata WHEN 'Oro' THEN @descuentoOro ELSE 0 END;
    SET @base = @pPrecio * @pCant;
    SET @descuento = ROUND(@base * @tasa, 2);
    SET @subtotal = @base - @descuento;
    SET @comision = ROUND(@subtotal * @cargo, 2);
    -- Una de cada tres compras de un evento con servicios suma uno de ellos, rotando.
    SET @servicio = NULL; SET @precioServicio = 0;
    IF @pID % 3 = 0
        SELECT @servicio = s.ID, @precioServicio = s.Precio
        FROM (SELECT x.ID, x.Precio, ROW_NUMBER() OVER (ORDER BY x.ID) - 1 AS n,
                     COUNT(*) OVER () AS total
              FROM ServiciosEvento se JOIN Servicios x ON x.ID = se.ID_Servicio
              WHERE se.ID_Evento = @eventoCompra) s
        WHERE s.n = (@pID / 3) % s.total;
    -- Una de cada cuatro compras contrata el seguro. Ningún cliente de esta semilla tiene
    -- suscripción, así que paga la prima entera (RN-37 no aplica).
    SET @conSeguro = IIF(@pID % 4 = 1, 1, 0);
    SET @seguro = IIF(@conSeguro = 1, @prima * @pCant, 0);

    INSERT Compras (ID_Usuario, FechaCompra, Estado, NivelAplicado, DescuentoAplicado,
                    BaseEntradas, MontoDescuento, MontoServicios, CargoServicio, MontoSeguro, ConSeguro, TotalPagado)
    VALUES (@cliente, @pVenta, 'Confirmada', @nivel, @tasa, @base, @descuento, @precioServicio,
            @comision, @seguro, @conSeguro, @subtotal + @precioServicio + @comision + @seguro);
    SET @compra = SCOPE_IDENTITY();

    SET @tarjeta = CHOOSE(@pID % 5 + 1, '4242', '1881', '0457', '7310', '5096');
    -- Algunas compras se confirman al segundo intento (RN-31).
    IF @pID % 9 = 4
        INSERT Pagos (ID_Compra, FechaPago, Estado, Ultimos4, Token, Motivo)
        VALUES (@compra, DATEADD(MINUTE, -3, @pVenta), 'Rechazado', @tarjeta,
                'demo-' + CONVERT(VARCHAR(36), NEWID()), 'Fondos insuficientes');
    INSERT Pagos (ID_Compra, FechaPago, Estado, Ultimos4, Token)
    VALUES (@compra, @pVenta, 'Aprobado', @tarjeta, 'demo-' + CONVERT(VARCHAR(36), NEWID()));

    IF @servicio IS NOT NULL
        INSERT CompraServicios (ID_Compra, ID_Servicio, Cantidad, PrecioUnit)
        VALUES (@compra, @servicio, 1, @precioServicio);

    INSERT Entradas (ID_Evento, ID_Sector, ID_Usuario, Precio, CantidadVendida, FechaVenta, ID_Compra, Estado, CodigoQR)
    SELECT @eventoCompra, @pSector, @cliente, @pPrecio, 1, @pVenta, @compra, 'Confirmada',
           'EA-DEMO-' + CONVERT(VARCHAR(36), NEWID())
    FROM (VALUES (1),(2),(3),(4),(5),(6)) AS numeros(n) WHERE n <= @pCant;

    IF @conSeguro = 1
        INSERT Seguros (ID_Entrada, Precio, VenceEl)
        SELECT ID, @prima, DATEADD(HOUR, -@horasSeguro, @fechaEvento) FROM Entradas WHERE ID_Compra = @compra;

    FETCH NEXT FROM comprasCur INTO @pID, @pPos, @pSector, @pPrecio, @pCant, @pVenta, @cliente, @eventoCompra, @fechaEvento;
END;
CLOSE comprasCur; DEALLOCATE comprasCur;

-- La compra con entradas de la semilla base (cliente Oro, evento agotado) quedó grabada como
-- Plata sin descuento. Con el historial de esta semilla se recalcula con el nivel que el
-- cliente tenía en esa fecha, igual que las demás. No tiene servicios ni seguro.
UPDATE c SET NivelAplicado = n.Nivel, DescuentoAplicado = n.Tasa,
             MontoDescuento = ROUND(c.BaseEntradas * n.Tasa, 2),
             CargoServicio = ROUND((c.BaseEntradas - ROUND(c.BaseEntradas * n.Tasa, 2)) * @cargo, 2),
             TotalPagado = c.BaseEntradas - ROUND(c.BaseEntradas * n.Tasa, 2) + c.MontoServicios
                           + ROUND((c.BaseEntradas - ROUND(c.BaseEntradas * n.Tasa, 2)) * @cargo, 2) + c.MontoSeguro
FROM Compras c
CROSS APPLY (SELECT COUNT(*) AS previas FROM Compras p WHERE p.ID_Usuario = c.ID_Usuario AND p.Estado = 'Confirmada'
             AND p.FechaCompra >= DATEADD(MONTH, -@ventana, c.FechaCompra) AND p.FechaCompra < c.FechaCompra) x
CROSS APPLY (SELECT CASE WHEN x.previas >= @umbralOro THEN 'Oro' WHEN x.previas >= @umbralPlata THEN 'Plata' ELSE 'Bronce' END AS Nivel) v
CROSS APPLY (SELECT v.Nivel, CASE v.Nivel WHEN 'Plata' THEN @descuentoPlata WHEN 'Oro' THEN @descuentoOro ELSE 0 END AS Tasa) n
WHERE c.ID_Usuario = @oro AND c.MontoReembolsado = 0
  AND EXISTS (SELECT 1 FROM Entradas e WHERE e.ID_Compra = c.ID AND e.CodigoQR LIKE 'EA-SEED-%');

-- Nivel final: el que da el historial en la ventana (RN-19). Solo sube respecto del de la
-- evaluación del mes, así que coincide con lo que dejaría RN-22 compra a compra.
UPDATE u SET Nivel = CASE WHEN h.n >= @umbralOro THEN 'Oro' WHEN h.n >= @umbralPlata THEN 'Plata' ELSE 'Bronce' END,
             FechaUltimaEvaluacion = @mes
FROM Usuario u JOIN @clientes c ON c.ID = u.ID
CROSS APPLY (SELECT COUNT(*) AS n FROM Compras x WHERE x.ID_Usuario = u.ID AND x.Estado = 'Confirmada'
             AND x.FechaCompra >= DATEADD(MONTH, -@ventana, @ahora)) h;
IF EXISTS (SELECT 1 FROM Usuario u JOIN @clientes c ON c.ID = u.ID WHERE u.Nivel <> c.Nivel)
    THROW 51008, 'El historial no da el nivel previsto para algún cliente.', 1;

-- Ingreso registrado en los eventos que ya pasaron: nueve de cada diez entradas (RN-18).
UPDATE en SET FechaIngreso = DATEADD(MINUTE, -45 + en.ID % 60, e.Fecha)
FROM Entradas en JOIN Eventos e ON e.ID = en.ID_Evento JOIN @agenda a ON a.Evento = e.ID
WHERE e.Fecha < @ahora AND en.ID % 10 <> 0;

-- ═══════════════ Para mostrar en vivo (T-56, 27/11) ═══════════════
-- Fechas relativas al momento en que se arma la base, para que las dos pantallas se puedan
-- mostrar cualquier día: hay que armarla el mismo día de la demostración.
DECLARE @horasAntes INT = (SELECT CAST(Valor AS INT) FROM Parametros WHERE Clave = 'INGRESO_HORAS_ANTES');
DECLARE @horasDespues INT = (SELECT CAST(Valor AS INT) FROM Parametros WHERE Clave = 'INGRESO_HORAS_DESPUES');
IF @horasAntes IS NULL OR @horasDespues IS NULL
    THROW 51014, 'Faltan los parámetros de la ventana de ingreso (RN-18).', 1;

-- Control de ingreso: dos eventos del Organizador de la demostración que empezaron hace media
-- hora y hora y media. Su ingreso sigue abierto INGRESO_HORAS_DESPUES horas después del inicio
-- (RN-18; con 12, hasta 11 h y media después de armar la base). No figuran en el catálogo,
-- que muestra solo los que no empezaron. Códigos cortos para tipear en vivo: EA-HOY-1-01 a
-- EA-HOY-1-08 y EA-HOY-2-01 a EA-HOY-2-08. Los de número impar ya ingresaron; los pares no.
-- Cada compra es de dos entradas, de un cliente Oro distinto: siguen en Oro y con 12 compras
-- o menos en el año.
DECLARE @enCurso TABLE (Pos INT PRIMARY KEY, Nombre VARCHAR(100), Inicio DATETIME, Sede VARCHAR(100),
                        Categoria VARCHAR(20), Sector VARCHAR(50), Precio DECIMAL(12,2), Capacidad INT,
                        Evento INT NULL, IdSector INT NULL);
INSERT @enCurso (Pos, Nombre, Inicio, Sede, Categoria, Sector, Precio, Capacidad) VALUES
(1, 'Peña de los viernes', DATEADD(MINUTE, -30, @ahora), 'Galpón 11', 'Concierto', 'General', 14000, 150),
(2, 'Cumbia en el andén',  DATEADD(MINUTE, -90, @ahora), 'Galpón 17', 'Concierto', 'Campo',   16000, 300);
INSERT Eventos (Nombre, Fecha, LocalID, Categoria, Estado, Descripcion)
SELECT c.Nombre, c.Inicio, l.ID, c.Categoria, 'Publicado',
       IIF(c.Pos = 1, N'Peña folclórica con guitarras, bombo y empanadas, como cada viernes en el galpón.',
                      N'Noche de cumbia con dos orquestas en vivo y pista libre hasta el cierre.')
FROM @enCurso c JOIN Locales l ON l.Nombre = c.Sede AND l.PropietarioID = @organizador;
UPDATE c SET Evento = e.ID FROM @enCurso c JOIN Eventos e ON e.Nombre = c.Nombre AND e.Fecha = c.Inicio;
INSERT Sectores (EventoID, Nombre, Precio, Capacidad)
SELECT Evento, Sector, Precio, Capacidad FROM @enCurso;
UPDATE c SET IdSector = x.ID FROM @enCurso c JOIN Sectores x ON x.EventoID = c.Evento AND x.Nombre = c.Sector;
IF EXISTS (SELECT 1 FROM @enCurso WHERE Evento IS NULL OR IdSector IS NULL)
    THROW 51015, 'No se pudo ubicar un local del Organizador de la demostración.', 1;

DECLARE @compradores TABLE (n INT IDENTITY PRIMARY KEY, ID INT);
INSERT @compradores (ID)
SELECT TOP (8) c.ID FROM @clientes c
WHERE c.Nivel = 'Oro' AND c.ID <> @oro
  AND (SELECT COUNT(*) FROM Compras x WHERE x.ID_Usuario = c.ID AND x.Estado = 'Confirmada'
       AND x.FechaCompra >= DATEADD(MONTH, -@ventana, @ahora)) <= 11
ORDER BY c.ID DESC;
IF (SELECT COUNT(*) FROM @compradores) < 8
    THROW 51016, 'No hay ocho clientes Oro con lugar para una compra más.', 1;

DECLARE @hPos INT = 1, @hCompra INT, @hN INT, @hCliente INT, @hEvento INT, @hSector INT,
        @hPrecio DECIMAL(12,2), @hVenta DATETIME, @hBase DECIMAL(12,2), @hDesc DECIMAL(12,2), @hInicio DATETIME;
WHILE @hPos <= 2
BEGIN
    SELECT @hEvento = Evento, @hSector = IdSector, @hPrecio = Precio, @hInicio = Inicio FROM @enCurso WHERE Pos = @hPos;
    SET @hN = 1;
    WHILE @hN <= 4
    BEGIN
        SET @hCliente = (SELECT ID FROM @compradores WHERE n = (@hPos - 1) * 4 + @hN);
        SET @hVenta = DATEADD(HOUR, -(30 * @hN + 7 * @hPos), @ahora);
        SET @hBase = @hPrecio * 2;
        SET @hDesc = ROUND(@hBase * @descuentoOro, 2);
        INSERT Compras (ID_Usuario, FechaCompra, Estado, NivelAplicado, DescuentoAplicado,
                        BaseEntradas, MontoDescuento, MontoServicios, CargoServicio, MontoSeguro, ConSeguro, TotalPagado)
        VALUES (@hCliente, @hVenta, 'Confirmada', 'Oro', @descuentoOro, @hBase, @hDesc, 0,
                ROUND((@hBase - @hDesc) * @cargo, 2), 0, 0, @hBase - @hDesc + ROUND((@hBase - @hDesc) * @cargo, 2));
        SET @hCompra = SCOPE_IDENTITY();
        INSERT Pagos (ID_Compra, FechaPago, Estado, Ultimos4, Token)
        VALUES (@hCompra, @hVenta, 'Aprobado', '4242', 'demo-' + CONVERT(VARCHAR(36), NEWID()));
        INSERT Entradas (ID_Evento, ID_Sector, ID_Usuario, Precio, CantidadVendida, FechaVenta, ID_Compra, Estado,
                         CodigoQR, FechaIngreso)
        SELECT @hEvento, @hSector, @hCliente, @hPrecio, 1, @hVenta, @hCompra, 'Confirmada',
               'EA-HOY-' + CAST(@hPos AS VARCHAR(1)) + '-' + RIGHT('0' + CAST(2 * @hN - 2 + k AS VARCHAR(2)), 2),
               IIF(k = 1, DATEADD(MINUTE, -20 + 3 * @hN, @hInicio), NULL)
        FROM (VALUES (1), (2)) AS par(k);
        SET @hN += 1;
    END;
    SET @hPos += 1;
END;

-- Revisión de eventos: una organizadora nueva, aprobada pero sin ningún evento aprobado todavía,
-- con dos eventos «En revisión» (RN-54). El Administrador los aprueba o rechaza en vivo.
INSERT Usuario (Nombre, Apellido, Mail, Contraseña, TipoUsuario, Nivel, FechaUltimaEvaluacion)
VALUES ('Pilar', 'Navarro', 'pilar.navarro@demo.eventaura.example', @hash, 'Organizador', 'Bronce', @mes);
DECLARE @nueva INT = SCOPE_IDENTITY();
INSERT Propietario (ID, PrimerEventoAprobado) VALUES (@nueva, 0);
INSERT Locales (Nombre, Direccion, Capacidad, PropietarioID)
VALUES ('La Usina del Bajo', 'Av. Belgrano 1250, Rosario', 350, @nueva);
DECLARE @usina INT = SCOPE_IDENTITY();
DECLARE @revision TABLE (Pos INT PRIMARY KEY, Nombre VARCHAR(100), Dias INT, Hora INT, Categoria VARCHAR(20));
INSERT @revision VALUES
(1, 'Ciclo de cantautoras del río', 31, 21, 'Concierto'),
(2, 'Feria de diseño independiente', 46, 17, 'Cultural');
INSERT Eventos (Nombre, Fecha, LocalID, Categoria, Estado, Descripcion)
SELECT Nombre, DATEADD(HOUR, Hora, CONVERT(DATETIME, DATEADD(DAY, Dias, @hoy))), @usina, Categoria, 'EnRevision',
       IIF(Pos = 1, N'Cuatro cantautoras de la región comparten escenario, canciones propias y una zamba final entre todas.',
                    N'Más de cuarenta puestos de diseño de autor: indumentaria, objetos, ilustración y cerámica.')
FROM @revision;
INSERT Sectores (EventoID, Nombre, Precio, Capacidad)
SELECT e.ID, x.Nombre, x.Precio, x.Capacidad
FROM @revision r JOIN Eventos e ON e.LocalID = @usina AND e.Nombre = r.Nombre
CROSS APPLY (VALUES ('Platea',  CAST(IIF(r.Pos = 1, 18000, 6000) AS DECIMAL(12,2)), IIF(r.Pos = 1, 120, 300)),
                    ('General', CAST(12000 AS DECIMAL(12,2)), IIF(r.Pos = 1, 200, 0))) AS x(Nombre, Precio, Capacidad)
WHERE x.Capacidad > 0;

-- ═══════════════ Lista de espera ═══════════════
-- «Clásico Rosarino», de la semilla base, es el agotado que usa el guion. Se anotan tres clientes
-- que no compraron para ese evento, después de la última venta. Ninguno tiene suscripción (RN-35).
DECLARE @agotado INT = (SELECT TOP (1) ID FROM Eventos WHERE Nombre = 'Clásico Rosarino');
DECLARE @ultimaVenta DATETIME = (SELECT MAX(FechaVenta) FROM Entradas WHERE ID_Evento = @agotado);
INSERT ListaEspera (ID_Evento, ID_Usuario, FechaAlta, ConSuscripcion)
SELECT TOP (3) @agotado, c.ID,
       DATEADD(MINUTE, 90 * ROW_NUMBER() OVER (ORDER BY c.Nivel DESC, c.ID), @ultimaVenta), 0
FROM @clientes c
WHERE c.ID NOT IN (SELECT ID_Usuario FROM Entradas WHERE ID_Evento = @agotado)
  AND c.ID <> @plata   -- Paula se anota en vivo (guion, sección 6, paso 4)
ORDER BY c.Nivel DESC, c.ID;

-- ═══════════════ Solicitudes para ser Organizador ═══════════════
-- CUIT con dígito verificador válido y alias bancario con el formato de RN-52. Teléfonos de
-- Rosario con una característica sin asignar (341 000).
DECLARE @doc VARBINARY(MAX) = (SELECT TOP (1) Documentacion FROM SolicitudesOrganizador WHERE UsuarioID = @bronce);
UPDATE SolicitudesOrganizador
SET Responsable = N'Bruno Bronce', CUIT = '20000000044', Telefono = '+5493410000101',
    NombreLocal = N'Espacio Ribera', Direccion = N'Bv. Oroño 1450, Rosario', Capacidad = 150,
    NombreArchivo = N'habilitacion-espacio-ribera.png', CBUAlias = 'espacio.ribera.demo',
    CreadaEl = DATEADD(DAY, -2, SYSUTCDATETIME())
WHERE UsuarioID = @bronce AND Estado = 'Pendiente';
INSERT SolicitudesOrganizador (UsuarioID, Responsable, CUIT, Telefono, TelefonoVerificado,
        NombreLocal, Direccion, Capacidad, Documentacion, NombreArchivo, CBUAlias, Estado,
        MotivoRevision, RevisadaPor, RevisadaEl, CreadaEl)
VALUES ((SELECT ID FROM Usuario WHERE Mail = 'malena.rios@demo.eventaura.example'), N'Malena Ríos',
        '27000000022', '+5493410000102', 1, N'Patio de la Siesta', N'Córdoba 3150, Rosario', 120,
        @doc, N'habilitacion-patio-de-la-siesta.png', 'patio.siesta.demo', 'Pendiente',
        NULL, NULL, NULL, DATEADD(HOUR, -20, SYSUTCDATETIME())),
       ((SELECT ID FROM Usuario WHERE Mail = 'mateo.luna@demo.eventaura.example'), N'Mateo Luna',
        '20000000095', '+5493410000103', 1, N'Sótano Luna', N'Entre Ríos 1720, Rosario', 90,
        @doc, N'habilitacion-sotano-luna.png', 'sotano.luna.demo', 'Rechazada',
        N'La habilitación adjunta está vencida. Puede presentar una nueva solicitud con la vigente.',
        @admin, DATEADD(DAY, -9, SYSUTCDATETIME()), DATEADD(DAY, -12, SYSUTCDATETIME())),
       (@organizador, N'Organizador Demostración', '30000000031', '+5493410000104', 1,
        N'Galpón 17', N'Estévez Boero 600, Rosario', 3000, @doc, N'habilitacion-galpon-17.png',
        'galpones.puerto.demo', 'Aprobada', N'Documentación y datos fiscales verificados.',
        @admin, DATEADD(DAY, -185, SYSUTCDATETIME()), DATEADD(DAY, -188, SYSUTCDATETIME()));

-- ═══════════════ Comprobaciones de lo que pidió JC (26/11 y 03/12) ═══════════════
-- Cartelera: todo lo publicado o suspendido; los dos «En revisión» van aparte.
IF (SELECT COUNT(*) FROM Eventos WHERE Estado IN ('Publicado', 'Suspendido')) <> 58
    THROW 51009, 'La cartelera no tiene exactamente 58 eventos.', 1;
IF (SELECT COUNT(*) FROM Eventos WHERE Estado = 'Publicado' AND Fecha > @ahora) <> 52
    THROW 51022, 'El catálogo no tiene exactamente 52 eventos futuros publicados.', 1;
IF (SELECT COUNT(DISTINCT Categoria) FROM Eventos WHERE Estado IN ('Publicado', 'Suspendido')) <> 8
    THROW 51023, 'La cartelera no tiene exactamente ocho categorías.', 1;
IF (SELECT COUNT(DISTINCT l.PropietarioID) FROM Eventos e JOIN Locales l ON l.ID = e.LocalID
    WHERE e.Estado = 'Publicado' AND e.Fecha > @ahora) NOT BETWEEN 8 AND 10
    THROW 51010, 'Los eventos futuros no son de 8 a 10 organizadores.', 1;
-- Disponibles por sector: capacidad menos entradas pendientes o confirmadas.
DECLARE @cupos TABLE (Evento INT, Sector INT, Capacidad INT, Quedan INT);
INSERT @cupos
SELECT e.ID, x.ID, x.Capacidad, x.Capacidad - (SELECT COUNT(*) FROM Entradas en WHERE en.ID_Sector = x.ID
                                                AND en.Estado IN ('Pendiente','Confirmada'))
FROM Eventos e JOIN Sectores x ON x.EventoID = e.ID
WHERE e.Estado = 'Publicado' AND e.Fecha > @ahora;
IF (SELECT COUNT(*) FROM (SELECT Evento FROM @cupos GROUP BY Evento HAVING MAX(Quedan) <= 0) t) <> 4
    THROW 51011, 'No hay exactamente cuatro eventos futuros agotados.', 1;
-- «Pocas entradas», como la tarjeta del catálogo: no agotado y todos los sectores con lugar
-- tienen como mucho el 10 % de su capacidad (mínimo 1).
IF (SELECT COUNT(*) FROM (SELECT Evento FROM @cupos GROUP BY Evento
        HAVING MAX(Quedan) > 0
           AND SUM(IIF(Quedan > 0 AND Quedan > IIF(Capacidad / 10 > 1, Capacidad / 10, 1), 1, 0)) = 0) t) <> 5
    THROW 51024, 'No hay exactamente cinco eventos con pocas entradas.', 1;
IF (SELECT COUNT(*) FROM Eventos WHERE Estado = 'Suspendido') <> 2
    THROW 51025, 'No hay exactamente dos eventos suspendidos.', 1;
IF (SELECT COUNT(*) FROM Eventos WHERE Estado = 'Publicado' AND Fecha < DATEADD(DAY, -1, @ahora)) <> 2
    THROW 51026, 'No hay exactamente dos eventos que ya pasaron.', 1;
IF EXISTS (SELECT 1 FROM Eventos WHERE Descripcion IS NULL OR LEN(Descripcion) < 40)
    THROW 51027, 'Un evento no tiene descripción.', 1;
IF EXISTS (SELECT 1 FROM @sectores WHERE Precio NOT BETWEEN 8000 AND 120000)
    THROW 51028, 'Un precio de la agenda está fuera de 8.000 a 120.000.', 1;
IF EXISTS (SELECT 1 FROM Eventos e WHERE e.Estado IN ('Publicado', 'Suspendido') AND e.Fecha > DATEADD(DAY, 125, @ahora))
    THROW 51029, 'Un evento cae más allá de los próximos cuatro meses.', 1;
-- En cada evento, el sector insertado después es más barato: el orden de los ID es el de
-- cercanía al escenario.
IF EXISTS (SELECT 1 FROM Sectores a JOIN Sectores b ON b.EventoID = a.EventoID AND b.ID > a.ID
           WHERE b.Precio >= a.Precio)
    THROW 51012, 'Un sector más lejano del escenario no es más barato que el anterior.', 1;
IF EXISTS (SELECT 1 FROM Compras WHERE Estado = 'Confirmada' AND FechaCompra >= DATEADD(MONTH, -@ventana, @ahora)
           GROUP BY ID_Usuario HAVING COUNT(*) > 12)
    THROW 51013, 'Un cliente quedó con más de 12 compras en 12 meses: no es verosímil.', 1;

-- T-56: las dos pantallas que se muestran en vivo.
IF (SELECT COUNT(*) FROM Eventos e JOIN Locales l ON l.ID = e.LocalID JOIN Propietario p ON p.ID = l.PropietarioID
    WHERE e.Estado = 'EnRevision' AND e.Fecha > @ahora AND p.PrimerEventoAprobado = 0
      AND EXISTS (SELECT 1 FROM Sectores x WHERE x.EventoID = e.ID AND x.Capacidad > 0)) < 2
    THROW 51017, 'No hay al menos dos eventos en revisión, con sectores, de un organizador sin eventos aprobados.', 1;
IF (SELECT COUNT(*) FROM Eventos e JOIN Locales l ON l.ID = e.LocalID
    WHERE l.PropietarioID = @organizador AND e.Estado = 'Publicado'
      AND e.Fecha >= DATEADD(HOUR, -@horasDespues, @ahora) AND e.Fecha <= DATEADD(HOUR, @horasAntes, @ahora)
      AND EXISTS (SELECT 1 FROM Entradas en WHERE en.ID_Evento = e.ID AND en.Estado = 'Confirmada'
                  AND en.FechaIngreso IS NULL)) < 2
    THROW 51018, 'No hay al menos dos eventos del Organizador con el ingreso abierto y entradas sin usar.', 1;
IF EXISTS (SELECT 1 FROM Sectores x JOIN Eventos e ON e.ID = x.EventoID JOIN Locales l ON l.ID = e.LocalID
           GROUP BY e.ID, l.Capacidad HAVING SUM(x.Capacidad) > l.Capacidad)
    THROW 51019, 'Un evento supera la capacidad de su sede (RN-38).', 1;
IF EXISTS (SELECT 1 FROM Usuario u JOIN @clientes c ON c.ID = u.ID
           CROSS APPLY (SELECT COUNT(*) AS n FROM Compras x WHERE x.ID_Usuario = u.ID AND x.Estado = 'Confirmada'
                        AND x.FechaCompra >= DATEADD(MONTH, -@ventana, @ahora)) h
           WHERE u.Nivel <> CASE WHEN h.n >= @umbralOro THEN 'Oro' WHEN h.n >= @umbralPlata THEN 'Plata' ELSE 'Bronce' END)
    THROW 51020, 'Con las compras de los eventos en curso, un cliente no tiene el nivel de su historial.', 1;

COMMIT TRANSACTION;
