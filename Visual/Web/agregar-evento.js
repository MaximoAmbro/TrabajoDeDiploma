"use strict";
const $ = id => document.getElementById(id);
const enviar = (tipo, datos = {}) => window.chrome.webview.postMessage({ tipo, ...datos });
const nombre = $("nombre");
const fin = $("fin-preventa");
const categoria = $("categoria");
const habilitar = $("habilitar");
function portada() { $("inicial").textContent = Array.from(nombre.value.trim())[0]?.toLocaleUpperCase("es") || "E"; }
function limpiar(campo) {
  $(campo).removeAttribute("aria-invalid");
  $("estado-" + campo).textContent = "";
}
for (const campo of ["nombre", "categoria", "fecha", "fin-preventa"])
  $(campo).addEventListener("input", () => limpiar(campo));
nombre.addEventListener("input", portada);
habilitar.addEventListener("change", () => {
  fin.disabled = !habilitar.checked;
  if (fin.disabled) limpiar(fin.id);
});
$("portada").addEventListener("click", () => enviar("portada"));
$("volver").addEventListener("click", () => enviar("volver"));
$("alta").addEventListener("submit", evento => {
  evento.preventDefault();
  enviar("registrar", { nombre: nombre.value, categoria: categoria.value, fecha: $("fecha").value,
    preventa: habilitar.checked ? fin.value : null });
});
window.eventAuraDibujar = datos => {
  if (datos.categorias) {
    for (const tipo of datos.categorias) categoria.add(new Option(tipo, tipo));
    $("fecha").value = datos.fecha;
    fin.value = datos.preventa;
    portada();
  }
  if (datos.portada) {
    $("imagen").src = "data:image/jpeg;base64," + datos.portada;
    $("imagen").classList.remove("oculto");
  }
  if (datos.error) {
    const campo = $(datos.campo);
    campo.setAttribute("aria-invalid", "true");
    $("estado-" + campo.id).textContent = datos.error;
    campo.focus();
  }
};
