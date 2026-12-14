"use strict";
const app = document.querySelector("#app");
const nodo = (tag, clase, texto) => { const e = document.createElement(tag); if (clase) e.className = clase; if (texto != null) e.textContent = texto; return e; };
const enviar = mensaje => window.chrome.webview.postMessage(mensaje);
const seccion = titulo => { const s = nodo("section", "seccion"); s.append(nodo("h2", "encabezado", titulo)); return s; };
function estadoVacio(mensaje, accion, tipo) {
  const v = nodo("div", "vacio"); v.append(nodo("strong", "", mensaje));
  if (accion) { const b = nodo("button", "accion", accion); b.type = "button"; b.addEventListener("click", () => enviar({ tipo })); v.append(b); }
  return v;
}
function cantidadEntradas(texto) { return texto + (Number(texto) === 1 ? " entrada" : " entradas"); }
function dibujarHistorial(m) {
  app.replaceChildren();
  const compras = seccion("Compras recientes"); const lista = nodo("div", "grilla");
  (m.compras || []).forEach(c => {
    const t = nodo("article", "tarjeta" + (c.id === m.seleccionada ? " activa" : ""));
    const b = nodo("button", "principal", c.evento || "Evento"); b.type = "button";
    // T-239: toda la tarjeta elige el pedido (antes solo el nombre del evento); el botón sigue siendo el foco de teclado.
    t.addEventListener("click", () => enviar({ tipo: "compra", id: c.id }));
    t.append(b, nodo("span", "secundario", "Pedido " + c.pedido + " · " + c.fecha + " · " + c.estado));
    const importes = nodo("div", "dato importes-compra");
    importes.append(nodo("span", "", cantidadEntradas(c.entradas) + " ·"), nodo("span", "", c.total));
    if (c.devuelto) importes.append(nodo("span", "importe-devuelto", "Devuelto " + c.devuelto));
    t.append(importes); lista.append(t);
  });
  if (!m.compras || !m.compras.length) lista.append(estadoVacio("Todavía no compraste entradas.", "Ver eventos", "eventos"));
  compras.append(lista);
  const detalle = seccion(m.detalle || "Entradas"); const filas = nodo("div", "entradas");
  (m.entradas || []).forEach(e => {
    const f = nodo("label", "entrada-ticket"); const check = document.createElement("input"); check.type = "checkbox"; check.checked = e.devolver; check.disabled = !e.puedeDevolver;
    check.addEventListener("change", () => enviar({ tipo: "entrada", id: e.id, devolver: check.checked }));
    f.append(check, nodo("span", "", e.sector + " · " + e.precio + " · " + e.estado + (e.seguro === "Sí" ? " · con seguro" : " · sin seguro")));
    const tarjeta = nodo("article", "entrada-historial");
    tarjeta.append(f);
    if (e.qr) {
      const detalleQr = nodo("details", "qr-entrada");
      detalleQr.dataset.entrada = e.id;
      detalleQr.setAttribute("name", "qr-del-pedido");
      const titulo = nodo("summary", "", "Ver QR");
      titulo.setAttribute("aria-label", "Ver QR de la entrada " + e.codigo);
      const contenido = nodo("div", "qr-contenido");
      const imagen = nodo("img");
      imagen.src = "data:image/png;base64," + e.qr;
      imagen.alt = "QR de ingreso";
      imagen.loading = "lazy";
      contenido.append(imagen, nodo("span", "codigo", e.codigo));
      detalleQr.append(titulo, contenido);
      tarjeta.append(detalleQr);
    } else {
      f.append(nodo("span", "codigo", e.codigo));
    }
    filas.append(tarjeta);
  });
  if (!m.entradas || !m.entradas.length) filas.append(nodo("div", "vacio secundario", "Elegí un pedido para ver sus entradas."));
  detalle.append(filas);
  const acciones = nodo("div", "acciones-gestion acciones-historial");
  const devolver = nodo("button", "accion", "Devolver entradas"); devolver.type = "button"; devolver.id = "devolver-entradas";
  devolver.disabled = !m.puedeDevolver;
  devolver.textContent = m.textoDevolver || "Devolver";
  devolver.addEventListener("click", () => enviar({ tipo: "devolver" }));
  const volver = nodo("button", "accion accion-neutra", "Volver");
  volver.type = "button";
  volver.addEventListener("click", () => enviar({ tipo: "volver" }));
  // Sin compras: un solo estado vacío con su invitación; el detalle y «Devolver» no tienen nada que mostrar.
  if (!m.compras || !m.compras.length) { acciones.append(volver); compras.append(acciones); app.append(compras); return; }
  acciones.append(volver, devolver); detalle.append(acciones); app.append(compras, detalle);
}
function dibujarLocales(m) {
  app.replaceChildren(); const s = seccion("Mis locales"); const grilla = nodo("div", "grilla");
  (m.locales || []).forEach(l => {
    const t = nodo("button", "tarjeta seleccionable" + (l.id === m.seleccionado ? " activa" : "")); t.type = "button";
    t.addEventListener("click", () => enviar({ tipo: "local", id: l.id }));
    t.append(nodo("strong", "dato", l.nombre), nodo("span", "secundario", l.direccion), nodo("span", "dato", "Capacidad " + l.capacidad)); grilla.append(t);
  });
  if (!m.locales || !m.locales.length) grilla.append(estadoVacio("Todavía no registraste un local.", "Registrar local", "registro"));
  s.append(grilla); app.append(s);
}
function dibujarEventosLocal(m) {
  app.replaceChildren(); const s = seccion("Eventos del local");
  if (m.local) s.append(nodo("p", "secundario", m.local));
  if (m.aviso) {
    const aviso = nodo("p", "aviso aviso-borrador", m.aviso);
    aviso.id = "aviso-borrador";
    aviso.setAttribute("role", "status");
    s.append(aviso);
    setTimeout(() => aviso.remove(), 6000);
  }
  const grilla = nodo("div", "grilla eventos-local");
  (m.eventos || []).forEach(e => {
    const t = nodo("button", "tarjeta seleccionable" + (e.id === m.seleccionado ? " activa" : "")); t.type = "button";
    t.addEventListener("click", () => enviar({ tipo: "eventoLocal", id: e.id }));
    t.append(nodo("strong", "dato", e.nombre), nodo("span", "secundario", e.fecha), nodo("span", "etiqueta", e.estado));
    if (e.motivo) t.append(nodo("span", "secundario", "Motivo: " + e.motivo)); grilla.append(t);
  });
  if (!m.eventos || !m.eventos.length) grilla.append(estadoVacio("Todavía no hay eventos en este local.", "Agregar evento", "agregar"));
  const acciones = nodo("div", "acciones-gestion");
  [["Volver", "volver", "accion accion-neutra"], ["Eliminar evento", "eliminar", "accion accion-neutra"],
    ["Administrar evento", "administrar", "accion accion-neutra"], ["Agregar evento", "agregar", "accion"]].forEach(([texto, accion, clase]) => {
    const boton = nodo("button", clase, texto); boton.type = "button";
    boton.disabled = (accion === "eliminar" || accion === "administrar") && !m.seleccionado;
    boton.addEventListener("click", () => enviar({ tipo: "accionEventoLocal", accion, id: m.seleccionado })); acciones.append(boton);
  });
  s.append(grilla, acciones); app.append(s);
}
function dibujarControlIngreso(m) {
  const volverAlCodigo = m.enfocarCodigo || !app.firstChild || document.activeElement?.hasAttribute("data-foco-inicial");
  app.replaceChildren(); const s = seccion("Control de ingreso");
  if (!m.eventos || !m.eventos.length) s.append(estadoVacio("No hay eventos con ingreso abierto en tus locales.", "Volver al panel", "volver"));
  else {
    const form = nodo("form", "formulario"); const labelEvento = nodo("label", "campo"); labelEvento.append(nodo("span", "encabezado", "Evento"));
    const select = document.createElement("select"); (m.eventos || []).forEach(e => { const o = document.createElement("option"); o.value = e.id; o.textContent = e.nombre; o.selected = e.id === m.seleccionado; select.append(o); }); labelEvento.append(select);
    const labelCodigo = nodo("label", "campo"); labelCodigo.append(nodo("span", "encabezado", "Código del ticket"));
    const codigo = document.createElement("input"); codigo.dataset.focoInicial = ""; codigo.autocomplete = "off"; codigo.spellcheck = false; codigo.value = m.codigo || ""; codigo.placeholder = "Escaneá el QR o escribí el código"; labelCodigo.append(codigo);
    const boton = nodo("button", "accion", "Registrar ingreso"); boton.type = "submit";
    form.append(labelEvento, labelCodigo, boton);
    form.addEventListener("submit", e => { e.preventDefault(); enviar({ tipo: "ingreso", id: Number(select.value), codigo: codigo.value }); });
    const resultado = nodo("div", "resultado" + (m.resultadoValido === true ? " resultado-ok" : m.resultadoValido === false ? " resultado-rechazo" : ""), m.resultado || "Escaneá una entrada.");
    resultado.setAttribute("role", "status"); resultado.setAttribute("aria-live", "polite");
    const acciones = nodo("div", "acciones-gestion");
    const volver = nodo("button", "accion accion-neutra", "Volver al panel"); volver.type = "button";
    volver.addEventListener("click", () => enviar({ tipo: "volver" })); acciones.append(volver);
    s.append(form, resultado, nodo("p", "secundario dato", m.contador || ""), acciones);
  }
  app.append(s);
  if (volverAlCodigo) app.querySelector("[data-foco-inicial]")?.focus({preventScroll:true});
}
function dibujarAuditoria(m) {
  app.replaceChildren(); const s = m.tituloNativo ? nodo("section", "seccion") : seccion("Auditoría");
  const tabla = nodo("table", "tabla"); tabla.tabIndex = 0;
  tabla.setAttribute("aria-label", "Movimientos de auditoría");
  const head = document.createElement("thead"); const hr = document.createElement("tr");
  ["Fecha y hora", "Usuario", "Acción", "Qué se modificó", "Antes → después", "Resultado"].forEach(x => hr.append(nodo("th", "", x))); head.append(hr); tabla.append(head);
  const body = document.createElement("tbody"); (m.filas || []).forEach(f => { const tr = document.createElement("tr");
    tr.append(nodo("td", "celda-fecha", f.fecha || "—"));
    const quien = nodo("td", "", f.nombre || f.correo || "—");   // T-218: la persona por su nombre y, debajo, su correo
    if (f.nombre && f.correo) {
      // Si no entra, el correo se parte solo después de la «@»: el dominio queda entero.
      const correo = nodo("span", "secundario celda-detalle"); const arroba = f.correo.indexOf("@");
      if (arroba > 0) correo.append(document.createTextNode(f.correo.slice(0, arroba + 1)), document.createElement("wbr"), document.createTextNode(f.correo.slice(arroba + 1)));
      else correo.textContent = f.correo;
      quien.append(correo);
    }
    tr.append(quien);
    [f.accion, f.entidad, f.cambio, f.resultado].forEach(x => tr.append(nodo("td", "", x || "—"))); body.append(tr); }); tabla.append(body);
  if (!m.filas || !m.filas.length) {
    const vacio = estadoVacio("No hay movimientos con estos filtros. Probá con otro usuario o acción, o ampliá el período.", null, null);
    vacio.tabIndex = 0;
    s.append(vacio);
  } else {
    s.append(tabla);
  }
  app.append(s);
}
function dibujarRevision(m) {
  app.replaceChildren(); const s = seccion("Revisión de eventos"); const layout = nodo("div", "revision"); const lista = nodo("div", "grilla");
  (m.eventos || []).forEach(e => { const b = nodo("button", "tarjeta seleccionable" + (e.id === m.seleccionado ? " activa" : "")); b.type = "button";
    b.addEventListener("click", () => enviar({ tipo: "revision", id: e.id })); b.append(nodo("strong", "dato", e.nombre), nodo("span", "secundario", e.fecha)); lista.append(b); });
  if (!m.eventos || !m.eventos.length) {
    const vacio = estadoVacio("No hay eventos pendientes de revisión.", null, null);
    const acciones = nodo("div", "accionesRevision");
    const actualizar = nodo("button", "accion", "Actualizar");
    actualizar.type = "button";
    actualizar.addEventListener("click", () => enviar({ tipo: "actualizar" }));
    const cerrar = nodo("button", "accion accion-neutra", "Cerrar");
    cerrar.type = "button";
    cerrar.id = "accion-revision-cerrar";
    cerrar.addEventListener("click", () => enviar({ tipo: "cerrar" }));
    acciones.append(actualizar, cerrar);
    vacio.append(acciones);
    s.append(vacio);
    app.append(s);
    return;
  }
  const detalle = nodo("article", "tarjeta detalleRevision"); detalle.append(nodo("h3", "dato", m.nombre || "Elegí un evento"), nodo("p", "secundario", m.detalle || ""));
  const etiqueta = nodo("label", "campo", "Motivo del rechazo (obligatorio)");
  etiqueta.htmlFor = "motivo-revision";
  const motivo = document.createElement("textarea");
  motivo.id = etiqueta.htmlFor;
  motivo.value = m.motivo || "";
  detalle.append(etiqueta);
  motivo.addEventListener("input", () => {
    const e = document.querySelector("#error-motivo-revision");
    if (e) { e.remove(); motivo.removeAttribute("aria-invalid"); motivo.removeAttribute("aria-describedby"); }
    enviar({ tipo: "motivoRevision", texto: motivo.value });
  });
  detalle.append(motivo);
  if (m.errorMotivo) {   // T-187: error del motivo junto al campo, con el color de error
    const error = nodo("p", "error-campo", m.errorMotivo); error.id = "error-motivo-revision"; error.setAttribute("role", "alert");
    motivo.setAttribute("aria-invalid", "true"); motivo.setAttribute("aria-describedby", error.id);
    detalle.append(error);
    setTimeout(() => motivo.focus(), 0);
  }
  const acciones = nodo("div", "accionesRevision");
  [["Aprobar y publicar", "aprobar", "accion"], ["Rechazar y devolver", "rechazar", "accion accion-neutra"], ["Cerrar", "cerrar", "accion accion-neutra"]].forEach(([texto, accion, clase]) => {
    const b = nodo("button", clase, texto); b.id = "accion-revision-" + accion; b.type = "button"; b.disabled = accion !== "cerrar" && !m.seleccionado;
    b.addEventListener("click", () => enviar(accion === "cerrar" ? { tipo: "cerrar" } : { tipo: "accionRevision", accion, id: m.seleccionado, motivo: motivo.value })); acciones.append(b);
  });
  detalle.append(acciones); layout.append(lista, detalle); s.append(layout); app.append(s);
}
window.eventAuraDibujar = m => {
  switch (m && m.vista) {
    case "historial": dibujarHistorial(m); break;
    case "locales": dibujarLocales(m); break;
    case "eventosLocal": dibujarEventosLocal(m); break;
    case "controlIngreso": dibujarControlIngreso(m); break;
    case "auditoria": dibujarAuditoria(m); break;
    case "revisionEventos": dibujarRevision(m); break;
    default: app.replaceChildren(estadoVacio("Vista no disponible.", null, null)); return;
  }
};
