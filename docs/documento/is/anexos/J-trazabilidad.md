# Anexo I — Trazabilidad

## Requerimiento → caso de uso → diagramas → código → pruebas

Tabla: Trazabilidad del requerimiento core

| Requerimiento | Caso de uso | Diagramas (capítulo 12) | Archivos | Pruebas |
|---|---|---|---|---|
| RF-05 Armado de paquetes | Comprar paquete | Actividad, estados, robustez, dominio, secuencias 1 a 6, clases 2, 4 y 7, DER 1 y 2 | `Repo/GestorCompras.cs`, `Repo/GestorPaquetes.cs`, `Datos/RepositorioCompras.cs`, `Visual/Cliente/FrmCompraCliente.cs`, `Visual/Web/armador-paquete.html` | CA-01 a CA-11 (abajo) |
| RF-05 (descuento) | Aplicar descuento por nivel | Secuencia 2, clases 4 | `Repo/GestorFidelizacion.cs` | CP-01 a CP-05 |
| RF-05 (seguro) | Contratar seguro | Secuencia 6 | `Repo/GestorCompras.cs` (`PolizasDe`) | CP-41, CP-79, CP-61 (CA-10) |
| RF-06 Simulación de pago seguro | Pagar la compra | Secuencias 4 y 5 | `Repo/PasarelaSimulada.cs`, `Visual/Cliente/frmPago.cs` | CP-32, CP-33 (CA-09); CP-34, CP-43 (CA-07) |


## Criterios de aceptación → casos de prueba

@@incluir comun/06-aceptacion.md :: ## Criterios del requerimiento core :: :: 1

## Reglas de negocio → casos de prueba

La matriz completa de las 53 reglas con sus casos de prueba la genera `python tools/GenerarMatrizTrazabilidad.py` y queda en `docs/MATRIZ-TRAZABILIDAD.md`. Cobertura sobre `muestra-10`: 51 de las 53 reglas vigentes tienen al menos un caso (96,2 %); RN-07 y RN-33 no tienen caso automático.

@@incluir comun/trazabilidad-rf.md :: ## Todos :: :: 0

## Comprobaciones de coherencia automatizadas

Un script de lectura recorre los capítulos y anexos y comprueba que cada figura exista, que cada regla citada esté en `docs/02-reglas-negocio.md`, cada caso de prueba en `docs/04-casos-prueba.md` y cada identificador entre comillas inversas (clase, método, tabla, restricción) en el código o en el script de la base. Resultado el 13/12: sin hallazgos. Una segunda comprobación recorre los nombres de método de las secuencias y de los diagramas de clases 4 y 7: ninguno falta.
