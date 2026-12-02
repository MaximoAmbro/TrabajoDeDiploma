"use strict";
const raiz = document.querySelector("#ficha");
const crear = (tag, clase, texto) => { const el = document.createElement(tag); if (clase) el.className = clase; if (texto != null) el.textContent = texto; return el; };
const enviar = mensaje => EventAuraPuente.enviar(mensaje);
function dibujar(m) {
  const sectorConFoco = document.activeElement?.dataset.sectorId;
  raiz.replaceChildren();
  const principal = crear("article", "ficha");
  const portada = crear("div", "portada");
  portada.style.setProperty("--portada", m.portada || "var(--texto-secundario)");
  portada.style.setProperty("--portada-final", m.portadaFinal || "var(--primario)");
  if (m.imagen) portada.style.backgroundImage = `linear-gradient(180deg,transparent 38%,rgba(12,10,18,.78)),url(data:image/jpeg;base64,${m.imagen})`;
  const categoria = crear("span", "categoria", m.categoria || "Evento");
  const titulo = crear("h1", "n1", m.nombre || "Evento");
  portada.append(categoria, titulo);

  const datos = crear("section", "datos");
  datos.setAttribute("aria-label", "Información del evento");
  datos.append(crear("p", "fecha n4", m.fecha || ""));
  if (m.local) datos.append(crear("p", "n4", m.local));
  if (m.direccion) datos.append(crear("p", "secundario", m.direccion));
  datos.append(crear("p", "secundario", m.venta || "Venta general"));

  const seccion = crear("section", "sectores");
  seccion.append(crear("h2", "n3", "Elegí un sector"));
  seccion.append(crear("p", "secundario", "Esquema orientativo; no representa ubicaciones numeradas."));
  const grilla = crear("div", "grilla-sectores");
  (m.sectores || []).forEach(s => {
    const disponible = Number(s.disponibles) > 0;
    const boton = crear("button", "sector" + (s.seleccionado ? " seleccionado" : "") + (!disponible ? " agotado" : ""));
    boton.dataset.sectorId = s.id;
    boton.type = "button"; boton.disabled = !disponible; boton.setAttribute("aria-pressed", String(!!s.seleccionado));
    boton.addEventListener("click", () => enviar({ tipo: "seleccionarSector", id: s.id }));
    boton.append(crear("strong", "n3", s.nombre), crear("span", "precio cifra", s.precio),
      crear("span", "secundario", disponible ? `${s.disponibles} disponibles` : "Agotado"));
    grilla.append(boton);
  });
  if (!grilla.children.length) grilla.append(crear("p", "secundario", "Este evento todavía no tiene sectores disponibles."));
  seccion.append(grilla);

  const acciones = crear("footer", "acciones");
  const volver = crear("button", "boton boton-secundario", "Volver a eventos"); volver.type = "button";
  volver.addEventListener("click", () => enviar({ tipo: "volver" }));
  const haySectores = (m.sectores || []).length > 0;
  const comprar = crear("button", "boton boton-primario", !m.puedeComprar && haySectores ? "Ver lista de espera" : "Armar paquete");
  comprar.type = "button";
  comprar.disabled = !haySectores;
  comprar.addEventListener("click", () => enviar({ tipo: "comprar" }));
  acciones.append(volver, comprar);
  const detalle = crear("div", "detalle-ficha");
  detalle.append(portada, datos, seccion);
  principal.append(detalle, acciones);
  raiz.append(principal);
  const primerSectorDisponible = grilla.querySelector("button:not(:disabled)");
  (primerSectorDisponible || (comprar.disabled ? volver : comprar)).setAttribute("data-foco-inicial", "");
  if (sectorConFoco !== undefined) {
    const sector = grilla.querySelector(`button[data-sector-id="${CSS.escape(sectorConFoco)}"]:not(:disabled)`);
    (sector || primerSectorDisponible || volver).focus({ preventScroll: true });
  }
}
EventAuraPuente.alDibujar(dibujar);
