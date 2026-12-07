"use strict";
const $ = selector => document.querySelector(selector);
const enviar = (tipo, datos = {}) => window.chrome.webview.postMessage({ tipo, ...datos });
const habilitada = $("#habilitada");
const fin = $("#fin");
const cuerpo = $("#sectores tbody");
let sectorElegido;
let ultimaPreventa;
let tiempoAviso;
let tiempoSalida;

function mostrarAviso(texto, error) {
  const aviso = $("#aviso-publicacion");
  clearTimeout(tiempoAviso);
  clearTimeout(tiempoSalida);
  aviso.textContent = texto;
  aviso.classList.toggle("aviso-error", error);
  aviso.classList.remove("oculto", "saliendo");
  tiempoAviso = setTimeout(() => {
    const ocultar = () => { aviso.classList.add("oculto"); aviso.textContent = ""; };
    if (matchMedia("(prefers-reduced-motion: reduce)").matches) ocultar();
    else {
      aviso.classList.add("saliendo");
      tiempoSalida = setTimeout(ocultar, 160);
    }
  }, error ? 3000 : 6000);
}

document.querySelectorAll("[data-accion]").forEach(boton =>
  boton.addEventListener("click", () => enviar(boton.dataset.accion)));
function limpiarErrorFecha() {
  $("#error-fin").textContent = "";
  fin.removeAttribute("aria-invalid");
}

habilitada.addEventListener("change", () => {
  fin.disabled = !habilitada.checked;
  fin.required = habilitada.checked;
  limpiarErrorFecha();
});
fin.addEventListener("input", limpiarErrorFecha);
$("#editar-categoria").addEventListener("submit", evento => {
  evento.preventDefault();
  enviar("categoria", { categoria: $("#categoria-evento").value });
});
$("#preventa").addEventListener("submit", evento => {
  evento.preventDefault();
  if (habilitada.checked && !fin.value) {
    $("#error-fin").textContent = "Ingresá la fecha y hora de fin de la preventa.";
    fin.setAttribute("aria-invalid", "true");
    fin.focus({ preventScroll: true });
    $("#preventa button").scrollIntoView({ block: "nearest" });
    return;
  }
  enviar("guardar", { preventa: habilitada.checked ? fin.value : "" });
});
$("#eliminar").addEventListener("click", () => enviar("eliminar", { id: sectorElegido }));

function filaSector(sector) {
  const fila = document.createElement("tr");
  const nombre = document.createElement("td");
  const etiqueta = document.createElement("label");
  const radio = document.createElement("input");
  radio.type = "radio";
  radio.name = "sector";
  radio.value = sector.id;
  radio.checked = sector.id === sectorElegido;
  radio.addEventListener("change", () => sectorElegido = sector.id);
  etiqueta.append(radio, sector.nombre);
  nombre.append(etiqueta);
  fila.append(nombre);
  for (const dato of [sector.capacidad, sector.precio]) {
    const celda = document.createElement("td");
    celda.textContent = dato;
    fila.append(celda);
  }
  return fila;
}

window.eventAuraDibujar = modelo => {
  if (modelo.aviso) {
    mostrarAviso(modelo.aviso, modelo.error);
    return;
  }
  $("#evento").textContent = modelo.nombre;
  const categoria = $("#categoria-evento");
  if (!categoria.options.length)
    categoria.replaceChildren(...modelo.categorias.map(valor => new Option(valor, valor)));
  categoria.value = modelo.categoria;
  $("#estado").textContent = [modelo.categoria, modelo.estado].filter(Boolean).join(" · ");
  Portadas.pintar($("#imagen"), modelo.categoria, modelo.imagen);
  document.querySelector("header").style.setProperty("--portada", modelo.color);
  if (modelo.preventa !== ultimaPreventa) {
    ultimaPreventa = modelo.preventa;
    habilitada.checked = Boolean(modelo.preventa);
    fin.value = modelo.preventa || "";
    fin.disabled = !habilitada.checked;
    fin.required = habilitada.checked;
  }
  $("#publicar").classList.toggle("oculto", !modelo.puedePublicar);
  const sectores = modelo.sectores || [];
  if (!sectores.some(sector => sector.id === sectorElegido)) sectorElegido = sectores[0]?.id;
  const sectorConFoco = document.activeElement?.name === "sector";
  cuerpo.replaceChildren(...sectores.map(filaSector));
  if (sectorConFoco) (cuerpo.querySelector(":checked") || $("#agregar")).focus({ preventScroll: true });
  for (const selector of ["#sectores", "#eliminar"]) $(selector).classList.toggle("oculto", !sectores.length);
  $("#vacio").classList.toggle("oculto", Boolean(sectores.length));
};
