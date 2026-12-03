"use strict";
const catalogo = document.querySelector("#catalogo");
const enviar = mensaje => window.chrome.webview.postMessage(mensaje);
const iconos = {
    Concierto: "M9 18V5l12-2v13M9 18a3 2 0 1 1-6 0 3 2 0 0 1 6 0Zm12-2a3 2 0 1 1-6 0 3 2 0 0 1 6 0Z",
    Deportivo: "M12 2a10 10 0 1 0 0 20 10 10 0 0 0 0-20Zm0 5 5 4-2 6H9l-2-6 5-4Zm0 0V2m5 9 5-1m-7 7 3 3m-9-3-3 3m1-9-5-1",
    Teatro: "M3 5c6 2 12 2 18 0v6c0 6-4 10-9 11-5-1-9-5-9-11V5Zm4 5h2m6 0h2m-8 5c2 2 4 2 6 0",
    Cultural: "M12 5C9 3 6 3 2 4v15c4-1 7-1 10 1 3-2 6-2 10-1V4c-4-1-7-1-10 1Zm0 0v15"
};
let revision = 0;
let porId = new Map();
const visibilidad = new IntersectionObserver(entradas => {
    const ids = [];
    for (const entrada of entradas) {
        if (!entrada.isIntersecting) continue;
        visibilidad.unobserve(entrada.target);
        ids.push(Number(entrada.target.dataset.evento));
    }
    for (let i = 0; i < ids.length; i += 18) enviar({ tipo: "portadas", revision, ids: ids.slice(i, i + 18) });
}, { rootMargin: "180px" });

function elemento(tipo, clase, texto) {
    const nodo = document.createElement(tipo);
    nodo.className = clase;
    if (texto) nodo.textContent = texto;
    return nodo;
}

function simbolo(tipo) {
    const espacio = "http://www.w3.org/2000/svg";
    const svg = document.createElementNS(espacio, "svg");
    svg.setAttribute("viewBox", "0 0 24 24");
    svg.setAttribute("aria-hidden", "true");
    svg.classList.add("icono-portada");
    const trazo = document.createElementNS(espacio, "path");
    trazo.setAttribute("d", iconos[tipo] || iconos.Cultural);
    svg.append(trazo);
    return svg;
}

function tarjetaEvento(evento) {
    const tarjeta = elemento("article", "evento");
    tarjeta.dataset.evento = evento.id;
    const portada = elemento("div", "portada");
    portada.style.backgroundImage = "linear-gradient(130deg, " + evento.color + ", " + evento.colorFinal + ")";
    portada.append(simbolo(evento.categoria));
    const sellos = elemento("div", "sellos");
    sellos.append(elemento("span", "categoria", evento.categoria));
    if (evento.nuevo) sellos.append(elemento("span", "novedad", "Nuevo"));
    sellos.append(elemento("span", "estado " + evento.estado, evento.disponibilidad));
    portada.append(sellos);
    const detalle = elemento("div", "detalle");
    const accion = elemento("button", "accion", "Ver entradas");
    accion.type = "button";
    accion.disabled = evento.estado === "suspendido";
    accion.addEventListener("click", () => enviar({ tipo: "evento", id: evento.id }));
    const lugar = [evento.local, evento.ciudad].filter(Boolean).join(" · ");
    detalle.append(elemento("h2", "nombre", evento.nombre), elemento("span", "fecha", evento.fecha));
    if (lugar) detalle.append(elemento("span", "secundario", lugar));
    detalle.append(elemento("span", "precio", evento.precio), accion);
    tarjeta.append(portada, detalle);
    return tarjeta;
}

window.eventAuraDibujar = modelo => {
    if (modelo.portadas) {
        if (modelo.revision !== revision) return;
        for (const { id, datos } of modelo.portadas) {
            const portada = porId.get(id)?.querySelector(".portada");
            if (!portada || portada.querySelector("img")) continue;
            const imagen = elemento("img", "");
            imagen.alt = "";
            imagen.loading = "lazy";
            imagen.decoding = "async";
            imagen.width = 640;
            imagen.height = 360;
            imagen.addEventListener("error", () => imagen.remove(), { once: true });
            imagen.src = "data:image/jpeg;base64," + datos;
            portada.prepend(imagen);
        }
        return;
    }
    visibilidad.disconnect();
    revision = modelo.revision;
    const eventos = modelo.eventos || [];
    porId = new Map(eventos.map(evento => [evento.id, tarjetaEvento(evento)]));
    catalogo.replaceChildren(...porId.values());
    for (const evento of eventos)
        if (evento.tieneImagen) visibilidad.observe(porId.get(evento.id));
};
