"use strict";
const $ = id => document.getElementById(id);
const form = $("alta");
const campos = ["nombre", "capacidad", "precio"];
const enviar = (tipo, datos = {}) => window.chrome.webview.postMessage({ tipo, ...datos });
function limpiar(campo) {
  $(campo).removeAttribute("aria-invalid");
  $("estado-" + campo).textContent = "";
}
for (const campo of campos) $(campo).addEventListener("input", () => limpiar(campo));
form.addEventListener("submit", evento => {
  evento.preventDefault();
  enviar("registrar", { nombre: $("nombre").value, capacidad: $("capacidad").value, precio: $("precio").value });
});
$("volver").addEventListener("click", () => enviar("volver"));
window.eventAuraDibujar = datos => {
  if (datos.nombreEvento) {
    $("evento").textContent = datos.nombreEvento;
    $("evento").classList.remove("oculto");
  }
  if (datos.limpiar) {
    form.reset();
    campos.forEach(limpiar);
    $("nombre").focus();
  }
  if (datos.error) {
    const campo = $(datos.campo);
    campo.setAttribute("aria-invalid", "true");
    $("estado-" + campo.id).textContent = datos.error;
    campo.focus();
    campo.select();
  }
};
