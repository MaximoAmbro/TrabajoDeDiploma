"use strict";
(function () {
    const puente = window.EventAuraPuente;
    const $ = s => document.querySelector(s);
    function dibujar(datos) {
        $("#pedido").textContent = datos.pedido || "";
        $("#total").textContent = datos.total || "";
        $("#carpeta").textContent = datos.carpeta || "";
        $("#tarjeta").textContent = datos.tarjeta || "";
        $("#aviso-ticket").textContent = datos.aviso || "Los archivos PDF con código QR quedaron guardados.";
        $("#abrir-carpeta").classList.toggle("oculto", !datos.abrirCarpeta);
        const detalle = $("#detalle");
        detalle.replaceChildren();
        let grupoActual = null;
        (datos.detalle || []).forEach(fila => {
            if (fila.grupo !== grupoActual) {
                grupoActual = fila.grupo;
                const encabezado = document.createElement("h2");
                encabezado.className = "grupo-detalle-titulo n6 secundario";
                encabezado.textContent = grupoActual;
                detalle.append(encabezado);
            }
            const item = document.createElement("div");
            item.className = "grupo-detalle";
            const concepto = document.createElement("span"); concepto.textContent = fila.concepto;
            const importe = document.createElement("span"); importe.className = "importe"; importe.textContent = fila.importe;
            item.append(concepto, importe); detalle.append(item);
        });
        const lista = $("#tickets"); lista.replaceChildren();
        (datos.tickets || []).forEach(ticket => { const item = document.createElement("li"); item.textContent = ticket; lista.append(item); });
    }
    $("#abrir-carpeta").addEventListener("click", () => puente.enviar({ tipo: "abrirCarpeta" }));
    $("#aceptar").addEventListener("click", () => puente.enviar({ tipo: "aceptar" }));
    puente.alDibujar(dibujar);
    puente.simular(() => {}, {}, {});
})();
