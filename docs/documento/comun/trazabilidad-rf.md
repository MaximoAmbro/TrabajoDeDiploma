## Todos los requerimientos

La cantidad sale de `docs/04-casos-prueba.md`, que anota en cada caso el requerimiento que comprueba.

Tabla: Trazabilidad de todos los requerimientos funcionales {apaisada}

| RF | Casos de uso | Clases de Negocio | Tablas | Casos de prueba que lo citan |
|---|---|---|---|---|
| RF-01 | CU-04 | `GestorUsuarios` | Usuario, Cliente | 21 casos: CP-14, CP-15, CP-26… |
| RF-02 | CU-05 | `GestorUsuarios`, `GestorSesion` | Usuario | 25 casos: CP-27, CP-28, CP-29… |
| RF-03 | CU-01 | `GestorEventos` | Eventos, Locales | 19 casos: CP-16, CP-17, CP-18… |
| RF-04 | CU-01 | `GestorPaquetes` | Sectores | 18 casos: CP-20, CP-31, CP-40… |
| RF-05 | CU-01, CU-13 | `GestorPaquetes`, `GestorCompras` | Compras, CompraServicios, Seguros | 29 casos: CP-11, CP-13, CP-19… |
| RF-06 | CU-01 | `GestorCompras`, `PasarelaSimulada` | Pagos | 23 casos: CP-32, CP-33, CP-34… |
| RF-07 | CU-01, CU-12 | `GeneradorQR`, `GestorIngresos` | Entradas | 35 casos: CP-32, CP-33, CP-65… |
| RF-08 | CU-01, CU-03 | `GestorFidelizacion` | Usuario, Compras | 7 casos: CP-11, CP-42, CP-91… |
| RF-09 | — | — | — | — (no construido) |
| RF-10 | CU-07 | `GestorListaEspera` | ListaEspera | 14 casos: CP-24, CP-37, CP-83… |
| RF-11 | CU-08 | `GestorReportes` | Compras, Entradas, Eventos | 25 casos: CP-35, CP-36, CP-37… |
| RF-12 | CU-02, CU-10, CU-11 | `GestorEventos`, `GestorLocales` | Eventos, Sectores, Locales | 38 casos: CP-21, CP-56, CP-60… |
| RF-13 | CU-06 | `GestorSuscripciones` | Suscripciones | 10 casos: CP-58, CP-61, CP-76… |
| RF-14 | CU-04, CU-14 | `GestorCodigosCorreo` | CodigosCorreo | 14 casos: CP-167, CP-168, CP-171… |
| RF-15 | CU-15 | `GestorCodigosCorreo` | CodigosCorreo | 14 casos: CP-169, CP-170, CP-171… |
| RF-16 | CU-20 | `GestorAuditoria` | Auditoria | 8 casos: CP-174, CP-175, CP-189… |
| RF-17 | CU-05, CU-09 | `GestorSesion`, `Seguridad` | Usuario, Parametros | 5 casos: CP-170, CP-172, CP-174… |
| RF-18 | CU-01 | `GestorEventos` | Sectores | 5 casos: CP-150, CP-151, CP-160… |
| RF-19 | CU-02 | `GestorEventos` | Eventos | 8 casos: CP-158, CP-160, CP-177… |
| RF-20 | CU-16, CU-18 | `GestorSolicitudesOrganizador` | SolicitudesOrganizador | 18 casos: CP-184, CP-185, CP-186… |
| RF-21 | CU-17, CU-19 | `GestorEventos` | Eventos, Propietario | 5 casos: CP-198, CP-199, CP-204… |
| RF-22 | CU-05, CU-21 | `GestorSesion`, `GestorUsuarios` | Usuario, Cliente, Propietario, Administrador | 19 casos: CP-85, CP-141, CP-142… |
