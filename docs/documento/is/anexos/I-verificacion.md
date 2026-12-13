# Anexo I — Verificación del documento

Este anexo vuelve a correr, sobre **este documento**, los 16 errores frecuentes de diagramas y las 10 comprobaciones de coherencia. Se corrieron el 11/12/2026 contra el código de la rama de entrega y `BaseDatos/01-esquema.sql`, por lectura: ni la batería ni la aplicación. El 13/12 se volvieron a correr las comprobaciones automáticas sobre el código de `muestra-7` y se releyó el PDF página por página; las comprobaciones que dependen de la imagen final quedan cubiertas por esa lectura.

## Los 16 errores frecuentes

Tabla: Los 16 errores frecuentes sobre este documento

| # | Error | Resultado | Cómo se comprobó |
|---|---|---|---|
| 1 | Atributo FK y línea a la vez | Pasa | Las clases de entidad no repiten las propiedades `IdX` como atributo cuando hay línea (regla de las fuentes) |
| 2 | Multiplicidad faltante o en dependencias | Pasa | Cada asociación de `clases-2` y de los dominios lleva multiplicidad en ambos extremos; las dependencias no la llevan |
| 3 | Composición mal usada | Pasa (no hay composiciones) | No se dibuja ninguna |
| 4 | Navegabilidad invertida | Pasa | Las flechas van del que usa al usado (por ejemplo `Pago` → `Compra` por `IdCompra`) |
| 5 | 1:N dibujado 1:1 sin UNIQUE | Pasa | La única relación 1:1 es Entradas → Seguros y tiene `UX_Seguros_ID_Entrada` |
| 6 | N:M sin tabla intermedia | Pasa | Servicios ↔ eventos y ↔ compras pasan por `ServiciosEvento` y `CompraServicios` |
| 7 | Herencia por conveniencia | Pasa | Solo hay herencia en `RepositorioBase` y `Reporte`, que comparten implementación real |
| 8 | include o extend al revés o sin condición | Pasa | Tabla de justificación en 12.4; los extend llevan condición |
| 9 | Robustez con conexiones prohibidas | Pasa | Solo Actor–Frontera, Frontera–Control, Control–Control y Control–Entidad |
| 10 | Secuencia que no coincide con el código | Pasa | Los métodos de las seis secuencias y de las clases 4 y 7 existen en el código (comprobación automática, 0 faltantes) |
| 11 | Clases de software en el dominio | Pasa | El dominio actualizado no tiene gestores ni repositorios |
| 12 | El sistema como actor o carril | Pasa | La actividad tiene carriles de Organizador y Cliente |
| 13 | Estados distintos entre listas | Pasa para la entrada | Cuatro estados idénticos en diagrama, clase, enum `EstadoEntrada` y `CK_Entradas_Estado`; las transiciones están en la tabla de 12.1 |
| 14 | Objetivos que son funciones o no medibles | Pasa | OE-1 a OE-6 con indicador, umbral y plazo |
| 15 | Patrón nombrado sin estructura en el diagrama | Pasa | Singleton, Strategy y Decorator con estereotipo y diagrama |
| 16 | Figuras ilegibles a 100 % | Pasa | Todas las figuras salen a 8,0 pt o más según `Renderizar.py` (todas a 8,5 pt o más; las secuencias 1 y 3 se rehicieron a 10,6 y 9,1 pt); se revisó el PDF página por página el 13/12 |


## Las 10 comprobaciones de coherencia

Tabla: Las 10 comprobaciones de coherencia sobre este documento

| # | Comprobación | Resultado | Evidencia |
|---|---|---|---|
| 1 | RF core → CU, robustez, secuencia y código | Sí | Capítulo 12 y anexo J |
| 2 | Estados idénticos en las cuatro listas y en las transiciones | Sí (entrada) | 12.1; `EstadoEntrada.cs`, `CK_Entradas_Estado` |
| 3 | Clases del dominio en el diagrama de clases | Sí | Cada concepto de 12.5 es una clase de `Entidade/` o un servicio de `Repo/` |
| 4 | Misma multiplicidad en dominio, clases y DER | Sí | Compra → Entradas 1..*; Entradas → Seguros 0..1 |
| 5 | FK y línea a la vez | Sí | No se repiten |
| 6 | Toda relación 1:1 con UNIQUE | Sí | `UX_Seguros_ID_Entrada` |
| 7 | Composición con cascada o baja lógica | Sí (no hay) | — |
| 8 | Métodos de la secuencia en las clases y en el código | Sí | Comprobación automática: 0 nombres sin código |
| 9 | Nombres consistentes y glosario | Sí | Un solo nombre por rol (Cliente, Organizador, Administrador) y glosario al final |
| 10 | Devolución del Parcial 1 en la hoja de seguimiento | Bloqueada | [[DATO JC: devolución del Parcial 1]] |


## Comprobaciones automáticas

Un script de lectura recorre todos los capítulos y anexos y comprueba tres cosas: que cada figura exista, que cada RN citada esté en `docs/02-reglas-negocio.md` y cada CP en `docs/04-casos-prueba.md`, y que cada identificador entre comillas inversas (clase, método, tabla, restricción) aparezca en el código o en el script de la base. Resultado el 13/12: 0 hallazgos (los identificadores de commits no cuentan como nombres de código). Una segunda comprobación recorre los nombres de método de las secuencias y de los diagramas de clases 4 y 7: 0 faltantes.
