"use strict";
const catalogo = document.querySelector("#catalogo");
const enviar = mensaje => window.chrome.webview.postMessage(mensaje);
let revision = 0;
let porId = new Map();
let eventos = [];
let categoria = "";
let limite = 12;
const porPagina = 12;
const $ = id => document.getElementById(id);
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

function tarjetaEvento(evento) {
    const tarjeta = elemento("article", "evento");
    tarjeta.dataset.evento = evento.id;
    const portada = elemento("div", "portada");
    portada.style.backgroundImage = "linear-gradient(130deg, " + evento.color + ", " + evento.colorFinal + ")";
    portada.append(Portadas.icono(evento.categoria));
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

function fechaDe(dia) {
    return [dia.getFullYear(), dia.getMonth() + 1, dia.getDate()].map(x => String(x).padStart(2, "0")).join("-");
}

function rango() {
    const periodo = $("periodo").value;
    const hoy = new Date();
    if (periodo === "elegir") return [$("fecha-desde").value, $("fecha-hasta").value];
    if (periodo === "mes") return [
        fechaDe(new Date(hoy.getFullYear(), hoy.getMonth(), 1)),
        fechaDe(new Date(hoy.getFullYear(), hoy.getMonth() + 1, 0))
    ];
    if (periodo === "fin-semana") {
        hoy.setDate(hoy.getDate() + (hoy.getDay() === 0 ? -1 : 6 - hoy.getDay()));
        const sabado = fechaDe(hoy);
        hoy.setDate(hoy.getDate() + 1);
        return [sabado, fechaDe(hoy)];
    }
    return ["", ""];
}

function resultados() {
    const ciudad = $("ciudad").value;
    const maximo = $("precio-maximo").value;
    const [desde, hasta] = rango();
    const orden = $("orden").value;
    return eventos.filter(ev => {
        const dia = ev.ordenFecha.slice(0, 10);
        return (!categoria || ev.categoria === categoria) && (!ciudad || ev.ciudad === ciudad)
            && (!desde || dia >= desde) && (!hasta || dia <= hasta)
            && (!maximo || (ev.importe != null && ev.importe <= Number(maximo)))
            && (!$("disponibles").checked || ev.restantes > 0);
    }).sort((a, b) => {
        const disponibles = Number(a.restantes <= 0) - Number(b.restantes <= 0);
        if (disponibles) return disponibles;
        const fecha = a.ordenFecha.localeCompare(b.ordenFecha);
        if (orden === "lejanos") return -fecha;
        if (orden === "baratos" || orden === "caros") {
            if (a.importe == null || b.importe == null)
                return Number(a.importe == null) - Number(b.importe == null) || fecha;
            return (orden === "baratos" ? a.importe - b.importe : b.importe - a.importe) || fecha;
        }
        return fecha;
    });
}

function actualizarResultados(enviarFiltros = true) {
    visibilidad.disconnect();
    const filtrados = resultados();
    const pagina = filtrados.slice(0, limite);
    catalogo.replaceChildren(...pagina.map(ev => porId.get(ev.id)));
    for (const evento of pagina) {
        const tarjeta = porId.get(evento.id);
        if (evento.tieneImagen && !tarjeta.querySelector("img")) visibilidad.observe(tarjeta);
    }
    $("cuenta-resultados").dataset.total = filtrados.length;
    $("cuenta-resultados").textContent = filtrados.length === 1 ? "1 evento" : `${filtrados.length} eventos`;
    $("sin-resultados").classList.toggle("oculto", filtrados.length !== 0);
    $("limpiar-filtros").classList.toggle("oculto", filtrados.length === 0);
    $("ver-mas").classList.toggle("oculto", filtrados.length <= limite);
    if (enviarFiltros) enviar({ tipo: "filtros", revision, ids: filtrados.map(ev => ev.id) });
}

function aplicarFiltros() {
    limite = porPagina;
    $("rango-fechas").classList.toggle("oculto", $("periodo").value !== "elegir");
    actualizarResultados();
}

function restaurarFiltros() {
    categoria = "";
    for (const id of ["ciudad", "precio-maximo", "periodo", "fecha-desde", "fecha-hasta"]) $(id).value = "";
    $("orden").value = "proximos";
    $("disponibles").checked = false;
    $("rango-fechas").classList.add("oculto");
}

function dibujarFiltros(categorias) {
    const ciudad = $("ciudad").value;
    const ciudades = [...new Set(eventos.map(ev => ev.ciudad).filter(Boolean))].sort((a, b) => a.localeCompare(b, "es"));
    $("ciudad").replaceChildren(new Option("Todas las ciudades", ""), ...ciudades.map(x => new Option(x, x)));
    $("ciudad").value = ciudades.includes(ciudad) ? ciudad : "";
    if (!categorias.includes(categoria)) categoria = "";
    $("categorias").replaceChildren(...["", ...categorias].map(tipo => {
        const boton = elemento("button", "boton boton-secundario", tipo || "Todas");
        boton.type = "button";
        boton.dataset.categoria = tipo;
        boton.setAttribute("aria-pressed", String(tipo === categoria));
        boton.addEventListener("click", () => {
            categoria = tipo;
            for (const chip of $("categorias").children) chip.setAttribute("aria-pressed", String(chip === boton));
            aplicarFiltros();
        });
        return boton;
    }));
}

for (const id of ["ciudad", "periodo", "fecha-desde", "fecha-hasta", "orden", "disponibles"])
    $(id).addEventListener("change", aplicarFiltros);
$("precio-maximo").addEventListener("input", aplicarFiltros);
for (const id of ["limpiar-filtros", "restablecer"]) $(id).addEventListener("click", () => {
    restaurarFiltros();
    aplicarFiltros();
    enviar({ tipo: "limpiar" });
});
$("ver-mas").addEventListener("click", () => {
    const anterior = limite;
    limite += porPagina;
    actualizarResultados(false);
    catalogo.children[anterior]?.querySelector("button")?.focus({ preventScroll: true });
});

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
    revision = modelo.revision;
    eventos = modelo.eventos || [];
    if (modelo.reiniciarFiltros) restaurarFiltros();
    limite = porPagina;
    porId = new Map(eventos.map(evento => [evento.id, tarjetaEvento(evento)]));
    if (eventos.length || !modelo.preservarOpciones || !$("categorias").childElementCount) {
        const categoriasVisibles = new Set(eventos.map(evento => evento.categoria));
        dibujarFiltros((modelo.categorias || []).filter(tipo => categoriasVisibles.has(tipo)));
    } else if (!eventos.length) {
        // T-197: sin resultados se conservan la ciudad y los demás filtros, pero no los chips de la búsqueda anterior;
        // queda «Todas» y, si había, la categoría elegida, para poder soltarla.
        for (const chip of [...$("categorias").children])
            if (chip.dataset.categoria && chip.dataset.categoria !== categoria) chip.remove();
    }
    actualizarResultados(Boolean(categoria || $("ciudad").value || $("periodo").value || $("precio-maximo").value ||
        $("disponibles").checked || $("orden").value !== "proximos"));
};
