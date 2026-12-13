# Anexo F — Verificación del documento

Los 16 errores frecuentes y las 10 comprobaciones de coherencia se corrieron sobre las dos iteraciones. El resultado de la iteración 1 es el del documento de Ingeniería de Software, y para la iteración 2 se agrega:

Tabla: Verificación de la iteración 2

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Estados idénticos en las cuatro listas (diagrama, constantes de `GestorEventos`, `CK_Eventos_Estado`, código) | Sí | Cuatro estados: Borrador, EnRevision, Publicado, Suspendido |
| Transiciones del diagrama contra el código | Sí | `Publicar`, `AprobarPrimerEvento`, `RechazarPrimerEvento`, `Suspender` |
| Métodos de las secuencias en el código | Sí | Comprobación automática: 0 nombres sin código |
| Objetivos medibles | Sí | OE-3 y los criterios CA-12 a CA-17 |
| Lo no implementado se marca | Sí | Límites de auditoría y resguardo declarados en los anexos A y B |


Lectura del PDF de Diploma página por página el 13/12/2026: los defectos de paginado, epígrafes y marcadores que se encontraron se corrigieron en la fuente.
