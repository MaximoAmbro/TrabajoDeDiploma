"use strict";
const $ = id => document.getElementById(id);
const campos = ["responsable", "cuit", "telefono", "codigo", "local", "direccion", "capacidad", "cbu"];
function enviar(tipo) {
  const datos = Object.fromEntries(campos.map(id => [id, $(id).value]));
  window.chrome.webview.postMessage({ tipo, ...datos });
}
document.querySelectorAll("[data-accion]").forEach(boton =>
  boton.addEventListener("click", () => enviar(boton.dataset.accion)));
$("solicitud").addEventListener("submit", evento => {
  evento.preventDefault();
  enviar("solicitar");
});
for (const id of ["cuit", "capacidad"]) $(id).addEventListener("input", () => {
  $(id).removeAttribute("aria-invalid");
  $("estado-" + id).textContent = "";
});
window.eventAuraDibujar = datos => {
  if (datos.maximo != null) {
    $("capacidad").max = datos.maximo;
    $("capacidad").value = datos.capacidad;
  }
  if (datos.adjunto != null) $("archivo").textContent = datos.adjunto;
  if (datos.estadoTelefono != null) $("estado-telefono").textContent = datos.estadoTelefono;
  if (datos.error) {
    const campo = $(datos.campo);
    campo.setAttribute("aria-invalid", "true");
    $("estado-" + campo.id).textContent = datos.error;
    campo.focus();
    campo.select();
  }
};
