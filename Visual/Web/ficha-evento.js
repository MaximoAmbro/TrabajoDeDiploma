"use strict";
const raiz = document.querySelector("#ficha");
const crear = (tag, clase, texto) => { const el = document.createElement(tag); if (clase) el.className = clase; if (texto != null) el.textContent = texto; return el; };
const enviar = mensaje => EventAuraPuente.enviar(mensaje);
function dibujar(m) {
  const sectorConFoco = document.activeElement?.dataset.sectorId;
  raiz.replaceChildren();
  const principal = crear("article", "ficha");
  const portada = crear("div", "portada");
  principal.style.setProperty("--portada", m.portada || "var(--texto-secundario)");
  principal.style.setProperty("--portada-final", m.portadaFinal || "var(--primario)");
  if (m.imagen) portada.style.backgroundImage = `linear-gradient(180deg,transparent 38%,rgba(12,10,18,.78)),url(data:image/jpeg;base64,${m.imagen})`;
  const categoria = crear("span", "categoria", m.categoria || "Evento");
  const titulo = crear("h1", "n1", m.nombre || "Evento");
  if (!m.imagen) portada.append(Portadas.icono(m.categoria));
  portada.append(categoria, titulo);

  const datos = crear("section", "datos");
  datos.setAttribute("aria-label", "Información del evento");
  datos.append(crear("p", "fecha n4", m.fecha || ""));
  if (m.local) datos.append(crear("p", "n4", m.local));
  if (m.direccion) datos.append(crear("p", "secundario", m.direccion));
  datos.append(crear("p", "secundario", m.venta || "Venta general"));

  const seccion = crear("section", "sectores");
  seccion.append(crear("h2", "n3", "Elegí un sector"));
  seccion.append(crear("p", "secundario", "Mapa orientativo: los sectores de mayor precio se muestran más cerca. Elegí la cantidad al armar tu paquete."));
  const mapa = crear("div", "mapa-sectores");
  const plano = crear("div", "plano-sectores");
  const grilla = crear("div", "grilla-sectores");
  const sectores = m.sectores || [];
  const precios = [...new Set(sectores.map(s => s.importe))];
  if (sectores.length) {
    const escenario = crear("div", "escenario-sector", m.categoria === "Deportivo" ? "Cancha" : "Escenario");
    plano.append(escenario);
  }
  sectores.forEach((s, indice) => {
    const disponible = Number(s.disponibles) > 0;
    const boton = crear("button", "sector" + (s.seleccionado ? " seleccionado" : "") + (!disponible ? " agotado" : ""));
    boton.dataset.sectorId = s.id;
    const cercania = precios.length > 1 ? precios.indexOf(s.importe) / (precios.length - 1) : 0;
    boton.style.setProperty("--densidad-sector", (22 - cercania * 14) + "%");
    boton.style.setProperty("--ancho-sector", (sectores.length > 1 ? 72 + indice * 28 / (sectores.length - 1) : 100) + "%");
    boton.type = "button"; boton.disabled = !disponible; boton.setAttribute("aria-pressed", String(!!s.seleccionado));
    boton.addEventListener("click", () => enviar({ tipo: "seleccionarSector", id: s.id }));
    boton.append(crear("strong", "nombre-sector", s.nombre), crear("span", "cupo-sector secundario", disponible ? (s.disponibles === 1 ? "1 disponible" : `${s.disponibles} disponibles`) : "Agotado"),
      crear("span", "precio cifra", s.precio));
    grilla.append(boton);
  });
  if (!grilla.children.length) grilla.append(crear("p", "secundario", "Este evento todavía no tiene sectores disponibles."));
  plano.append(grilla);
  mapa.append(plano);
  if (sectores.length) {
    const resumen = crear("aside", "resumen-sector");
    resumen.id = "resumen-sector";
    resumen.setAttribute("aria-live", "polite");
    resumen.append(crear("h3", "n6", "Tu sector"));
    const elegido = sectores.find(s => s.seleccionado && s.disponibles > 0);
    if (elegido) {
      const nombre = crear("strong", "n3", elegido.nombre);
      nombre.id = "sector-elegido";
      resumen.append(nombre, crear("span", "precio cifra", elegido.precio),
        crear("span", "secundario", elegido.disponibles === 1 ? "1 entrada disponible" : `${elegido.disponibles} entradas disponibles`));
    } else {
      resumen.append(crear("p", "secundario", m.puedeComprar ? "Seleccioná un sector del mapa." : "No quedan entradas disponibles."));
    }
    mapa.append(resumen);
  }
  seccion.append(mapa);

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
  detalle.append(portada, datos);
  if (m.descripcion?.trim()) {
    const descripcion = crear("section", "descripcion-evento");
    descripcion.append(crear("h2", "n3", "Sobre el evento"), crear("p", "", m.descripcion));
    detalle.append(descripcion);
  }
  detalle.append(seccion);
  const relacionados = crear("section", "relacionados");
  relacionados.append(crear("h2", "n3", "Eventos relacionados"));
  if (m.relacionados?.length) {
    const grilla = crear("div", "grilla-relacionados");
    for (const evento of m.relacionados) {
      const tarjeta = crear("button", "boton relacionado");
      tarjeta.type = "button";
      tarjeta.dataset.relacionado = evento.id;
      tarjeta.append(crear("strong", "", evento.nombre), crear("span", "secundario", evento.fecha + " · " + evento.categoria));
      tarjeta.addEventListener("click", () => enviar({ tipo: "relacionado", id: evento.id }));
      grilla.append(tarjeta);
    }
    relacionados.append(grilla);
  } else {
    relacionados.append(crear("p", "secundario", "Por ahora no hay otros eventos relacionados."));
  }
  detalle.append(relacionados);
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
