# Conclusiones {-}

EventAura entrega, como producto verificable, el armado personalizado de paquetes y el control de la publicación de eventos: el primer evento de cada organizador lo revisa un Administrador antes de llegar al catálogo.

**Qué se logró.** 21 de 22 requerimientos construidos y 51 de las 53 reglas de negocio vigentes con al menos un caso automático, en una batería de pruebas de integración y de interfaz con entrada real. La publicación tiene cuatro estados y reglas verificadas en el código y en la base. La versión entregada, `muestra-6`, pasa 546 de 546 casos en dos corridas seguidas, con verificación independiente (13/12).

**Qué falta, dicho sin adornos.** La auditoría no registra el cierre de sesión ni los valores anteriores de cada cambio, y el sistema no trae resguardo ni restauración de la base: ambos están diseñados en los anexos A y B y marcados como pendientes de código. No hay un patrón estructural en el código. Un evento suspendido no se puede reactivar desde la aplicación.

**Qué aprendimos.** Que una prueba sola no basta y que un documento que se copia se contradice: por eso las reglas se incluyen desde un único archivo y los nombres se verifican contra el código antes de entregar.
