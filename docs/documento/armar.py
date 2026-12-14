"""Arma los PDF del documento de EventAura desde los capítulos en Markdown.

Uso:  py -3 -X utf8 docs/documento/armar.py is     (Ingeniería de Software)
      py -3 -X utf8 docs/documento/armar.py td     (Trabajo de Diploma)

Pasos: Markdown -> HTML (estilos de la Carpeta modelo) -> PDF con Microsoft Edge sin interfaz ->
PyMuPDF ubica cada título, tabla y figura, completa el índice con sus páginas y vuelve a imprimir
hasta que las páginas no cambian -> estampa el encabezado (todas las hojas menos la portada) y el pie
con el número de página -> borra las marcas de ubicación.

Convenciones del Markdown (ver README.md):
  # Título            capítulo numerado (1., 2., ...); «# Anexo A — ...» numera A.1, A.2
  # Título {-}        sin número y fuera de la numeración
  Tabla: texto        en la línea anterior a una tabla: «Tabla N. texto»; con « {apaisada}» al final, hoja apaisada
  ![texto](ruta)      solo en su línea: figura con «Figura N. texto»
  ![texto](ruta){apaisada}  la figura va sola en una hoja apaisada
  [[...]]             dato pendiente, resaltado
  @@incluir ruta :: desde :: hasta :: niveles   copia un tramo de otro archivo (fuente única)
  Una tabla sin «Tabla:» toma como título el del último encabezado
"""
import html
import os
import re
import subprocess
import sys
import time
from pathlib import Path

import fitz  # PyMuPDF
import markdown

RAIZ = Path(__file__).resolve().parent
EDGE = [r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
        r"C:\Program Files\Microsoft\Edge\Application\msedge.exe"]
ARIAL = r"C:\Windows\Fonts\arial.ttf"
ARIAL_B = r"C:\Windows\Fonts\arialbd.ttf"
FUENTES = {"ar": fitz.Font(fontfile=ARIAL), "arb": fitz.Font(fontfile=ARIAL_B)}

DATOS = {  # datos de la carátula y del encabezado; los que faltan quedan como marcador
    "universidad": "Universidad Abierta Interamericana",
    "facultad": "Facultad de Tecnología Informática",
    "sede": "Sede Rosario",
    "docente": "Ing. Pablo Audoglio",
    "comision": "[[DATO JC: comisión]]",
    "turno": "[[DATO JC: turno]]",
    "anio": "[[DATO JC: año]]",
    "alumnos": [("Ambrosino, Máximo", "[[DATO JC: legajo]]"),
                ("Riggio, Juan Cruz", "[[DATO JC: legajo]]")],
    "fecha": "[[DATO JC: fecha de entrega]]",
}

PDFS = {
    "is": {
        "materia": "Ingeniería de Software",
        "documento": "Documentación del sistema — Entrega de Ingeniería de Software",
        "version": "3.0",
        "archivo": "EventAura_IngenieriaDeSoftware.pdf",
        "capitulos": ["is/01-resumen.md", "is/00-consigna.md"]
                     + [f"comun/{c}" for c in ["01-identificacion.md", "02-objetivos.md", "03-alcance.md",
                                              "04-interesados.md", "05-cronograma.md", "06-aceptacion.md",
                                              "07-supuestos.md", "08-restricciones-riesgos.md",
                                              "09-minutas-prototipos.md", "10-requerimientos.md",
                                              "11-iteraciones.md", "12-iteracion-core.md",
                                              "13-seguridad-diferenciales.md"]]
                     + [f"cierre/{c}.md" for c in ["consideraciones", "conclusiones", "glosario",
                                                   "bibliografia", "seguimiento"]]
                     + [f"is/anexos/{c}.md" for c in ["A-arquitectura", "B-seguridad", "C-metricas", "D-riesgos",
                                                      "E-pruebas", "F-patrones", "G-reporte", "H-instructivo",
                                                      "J-trazabilidad"]],
    },
    "td": {
        "materia": "Trabajo de Diploma",
        "documento": "Documentación del sistema — Entrega de Trabajo de Diploma",
        "version": "3.0",
        "archivo": "EventAura_TrabajoDeDiploma.pdf",
        "capitulos": ["td/01-resumen.md", "td/00-consigna.md"]
                     + [f"comun/{c}" for c in ["01-identificacion.md", "02-objetivos.md", "03-alcance.md",
                                              "04-interesados.md", "05-cronograma.md", "06-aceptacion.md",
                                              "07-supuestos.md", "08-restricciones-riesgos.md",
                                              "09-minutas-prototipos.md", "10-requerimientos.md",
                                              "11-iteraciones.md", "12-iteracion-core.md"]]
                     + ["td/13-iteracion-2.md", "comun/13-seguridad-diferenciales.md", "td/consideraciones.md", "td/conclusiones.md"]
                     + [f"cierre/{c}.md" for c in ["glosario", "bibliografia", "seguimiento"]]
                     + [f"td/anexos/{c}.md" for c in ["A-auditoria", "B-resguardo", "C-patrones", "D-reporte",
                                                      "E-instructivo", "G-trazabilidad"]],
    },
}

CSS = """
@page { size: A4; margin: 4cm 2cm 1.5cm 3cm; }
@page apaisada { size: A4 landscape; margin: 3.2cm 1.5cm 1.5cm 1.5cm; }
html { font-family: Arial, Helvetica, sans-serif; font-size: 11pt; line-height: 1.35; color: #000; }
body { margin: 0; }
p, li { text-align: justify; hyphens: auto; }
h1 { font-size: 14pt; margin: 0 0 10pt 0; break-before: page; }
h2 { font-size: 13pt; margin: 14pt 0 6pt 0; break-after: avoid; }
h3 { font-size: 12pt; margin: 12pt 0 4pt 0; break-after: avoid; }
h4 { font-size: 11pt; margin: 10pt 0 4pt 0; break-after: avoid; }
table { border-collapse: collapse; width: 100%; font-size: 9pt; margin: 2pt 0 10pt 0; }
th, td { border: 0.6pt solid #555; padding: 2.5pt 4pt; vertical-align: top; text-align: left; }
th { background: #e6e6e6; }
tr { break-inside: avoid; }
thead { display: table-header-group; }
table.chica { break-inside: avoid; }
p.rot, p:has(+ ul), p:has(+ ol), p:has(+ table) { break-after: avoid; }
thead tr, tr:first-child + tr { break-after: avoid; }
code { font-family: Consolas, monospace; font-size: 9pt; white-space: pre-wrap; overflow-wrap: anywhere; }
/* Sin estos cortes un nombre largo ensancha la página y Edge achica TODA la impresión (0,82). */
pre { font-size: 8.5pt; background: #f4f4f4; padding: 6pt; white-space: pre-wrap; }
.cap { font-size: 9.5pt; font-weight: bold; margin: 10pt 0 2pt 0; text-align: left; break-after: avoid; }
.figcap { font-size: 9.5pt; font-weight: bold; text-align: center; margin: 3pt 0 10pt 0; }
figure { margin: 6pt 0; text-align: center; break-inside: avoid; }
figure img { max-width: 100%; max-height: 22.5cm; }
.apaisada { page: apaisada; break-before: page; }
.apaisada img { max-height: 15.5cm; }
.apaisada table { font-size: 9pt; }
.apaisada td, .apaisada th { padding: 1.5pt 3pt; }
td.id { white-space: nowrap; }
.dato { background: #fff3a0; }
.marca { font-size: 1px; color: #fff; margin-left: 3px; }
blockquote { margin: 6pt 0 6pt 12pt; padding-left: 8pt; border-left: 2pt solid #999; }
.portada { height: 24cm; text-align: center; break-after: page; }
.portada p { text-align: center; }
.portada .u { font-size: 14pt; font-weight: bold; margin-top: 0; }
.portada .t { font-size: 30pt; font-weight: bold; margin-top: 3cm; }
.portada .s { font-size: 14pt; margin-top: 0.4cm; }
.portada .d { font-size: 13pt; margin-top: 2cm; }
.portada table { width: 70%; margin: 2cm auto 0 auto; font-size: 11pt; }
.portada td { border: none; padding: 3pt; }
.indice { break-before: page; }
.indice p { margin: 0; text-align: left; display: flex; font-size: 10.5pt; }
.indice p .x { flex: 1; overflow: hidden; white-space: nowrap; }
.indice p .x::after { content: " ........................................................................................................................................................................................"; }
.indice p .n { width: 1.2cm; text-align: right; }
.indice .i1 { font-weight: bold; margin-top: 4pt; }
.indice .i2 { padding-left: 0.6cm; }
.indice .i3 { padding-left: 1.2cm; font-size: 10pt; }
"""


# Las fuentes comunes citan los anexos con las letras de Ingeniería de Software; en Diploma se traducen.
ANEXOS_TD = {"F": "C", "G": "D", "H": "E", "I": "F"}


def anexos_de_diploma(texto):
    def cambiar(m):
        letra = m.group(2)
        if letra in ANEXOS_TD:
            return f"{m.group(1)} {ANEXOS_TD[letra]}"
        return f"{m.group(1)} {letra} de la entrega de Ingeniería de Software"
    return re.sub(r"(?m)(?<!# )\b([Aa]nexo) ([A-J])\b", cambiar, texto)


def leer_tramo(ruta, desde, hasta, niveles):
    texto = (RAIZ / ruta).resolve().read_text(encoding="utf-8")
    i = texto.find(desde) if desde else 0
    if i < 0:
        sys.exit(f"@@incluir: no encuentro «{desde}» en {ruta}")
    j = texto.find(hasta, i + len(desde)) if hasta else -1
    tramo = texto[i: j if j >= 0 else len(texto)]
    if "Trabajo de Diploma" == MATERIA[0] and ruta.startswith(("is/", "comun/", "cierre/", "../is/", "../comun/")):
        tramo = anexos_de_diploma(tramo)
    if ruta.endswith("02-reglas-negocio.md"):  # los hashes de commit son ruido en el documento
        tramo = re.sub(r" *\*\(Nueva, [0-9/]+, `[0-9a-f]{7}`\.\)\*", "", tramo)
        tramo = re.sub(r" \(`[0-9a-f]{7}`\)", "", tramo)
    if niveles:
        tramo = re.sub(r"(?m)^(#+) ", lambda m: "#" * (len(m.group(1)) + niveles) + " ", tramo)
    return tramo


MATERIA = [""]


def preprocesar(md, base, estado):
    lineas, salida = md.splitlines(), []
    for k, linea in enumerate(lineas):
        if linea.startswith("@@incluir "):
            partes = [p.strip() for p in linea[10:].split("::")] + ["", "", "0"]
            salida.extend(leer_tramo(partes[0], partes[1], partes[2], int(partes[3] or 0)).splitlines())
            continue
        salida.append(linea)
    lineas, salida = salida, []
    for linea in lineas:  # Markdown exige una línea en blanco antes de una lista
        if (re.match(r"^\s*(- |\d+\. )", linea) and salida and salida[-1].strip()
                and not re.match(r"^\s*(- |\d+\. )", salida[-1]) and not salida[-1].startswith("|")):
            salida.append("")
        salida.append(linea)
    lineas, salida = salida, []
    ultimo = ""
    for k, linea in enumerate(lineas):
        es_tabla = (linea.startswith("|") and k + 1 < len(lineas) and re.match(r"^\|[ :|-]+\|\s*$", lineas[k + 1])
                    and not (k > 0 and lineas[k - 1].startswith("|")))
        if es_tabla:
            previa = next((x for x in reversed(salida) if x.strip()), "")
            if 'class="cap' not in previa:
                estado["t"] += 1
                tid = f"t{estado['t']}"
                estado["tablas"].append((f"Tabla {estado['t']}. {ultimo}", tid))
                salida += [f'<p class="cap" id="{tid}">Tabla {estado["t"]}. {html.escape(ultimo)}'
                           f'<span class="marca">ZQ{tid}ZQ</span></p>', ""]
        m = re.match(r"^(#{1,3}) (.*?)( \{-\})?$", linea)
        if m:
            nivel, texto, sin_numero = len(m.group(1)), m.group(2), bool(m.group(3))
            estado["h"] += 1
            hid = f"h{estado['h']}"
            numero = ""
            if nivel == 1:
                estado["sinnum"] = sin_numero
            elif estado.get("sinnum"):
                sin_numero = True
            if not sin_numero:
                anexo = re.match(r"Anexo ([A-Z])\b", texto) if nivel == 1 else None
                if nivel == 1:
                    if anexo:
                        estado["pref"] = anexo.group(1)
                    else:
                        estado["cap"] += 1
                        estado["pref"] = str(estado["cap"])
                    estado["sub"] = [0, 0]
                    numero = "" if anexo else f"{estado['pref']}."
                elif nivel == 2:
                    estado["sub"] = [estado["sub"][0] + 1, 0]
                    numero = f"{estado['pref']}.{estado['sub'][0]}"
                else:
                    estado["sub"][1] += 1
                    numero = f"{estado['pref']}.{estado['sub'][0]}.{estado['sub'][1]}"
            titulo = f"{numero} {texto}".strip()
            ultimo = re.sub(r"[*`]", "", texto)
            estado["titulos"].append((nivel, titulo, hid))
            salida.append(f'<h{nivel} id="{hid}">{html.escape(titulo)}<span class="marca">ZQ{hid}ZQ</span></h{nivel}>')
            continue
        m = re.match(r"^Tabla: (.*?)( \{apaisada\})?$", linea)
        if m:
            estado["t"] += 1
            tid = f"t{estado['t']}"
            estado["tablas"].append((f"Tabla {estado['t']}. {m.group(1)}", tid))
            clase = "cap capa" if m.group(2) else "cap"
            salida.append(f'<p class="{clase}" id="{tid}">Tabla {estado["t"]}. {html.escape(m.group(1))}'
                          f'<span class="marca">ZQ{tid}ZQ</span></p>')
            salida.append("")
            continue
        m = re.match(r"^!\[(.*?)\]\((.*?)\)(\{apaisada\})?\s*$", linea)
        if m:
            estado["f"] += 1
            fid = f"f{estado['f']}"
            ruta = (base / m.group(2)).resolve()
            if not ruta.exists():
                sys.exit(f"Falta la imagen {m.group(2)} (desde {base.name})")
            estado["figuras"].append((f"Figura {estado['f']}. {m.group(1)}", fid))
            clase = ' class="apaisada"' if m.group(3) else ""
            if m.group(3):
                estado["apaisadas"].add(fid)
            if "diagramas" in m.group(2):
                estado["diagramas"].add(fid)
            salida.append(f'<figure{clase} id="{fid}"><img src="{ruta.as_uri()}">'
                          f'<div class="figcap">Figura {estado["f"]}. {html.escape(m.group(1))}'
                          f'<span class="marca">ZQ{fid}ZQ</span></div></figure>')
            continue
        salida.append(linea)
    return "\n".join(salida)


def posprocesar(texto):
    # Una tabla marcada {apaisada} va con su título en una hoja apaisada.
    texto = re.sub(r'(<p class="cap capa".*?</p>\s*<table>.*?</table>)', r'<div class="apaisada">\1</div>', texto, flags=re.S)
    # Los identificadores cortos (RF-05, R-03*, CA-10...) no se parten en dos renglones.
    texto = re.sub(r'<table>(.*?)</table>', lambda m: ('<table class="chica">' if m.group(1).count('<tr>') <= 8 and len(re.sub(r"<[^>]+>", "", m.group(1))) < 700 else '<table>') + m.group(1) + '</table>', texto, flags=re.S)
    texto = re.sub(r"<p>(<strong>[^<]{1,90}</strong>)</p>", r'<p class="rot">\1</p>', texto)  # rótulo suelto: va con lo que sigue
    return re.sub(r"<td>([A-Z]{1,3}-\d+\*?|M-0\d)</td>", r'<td class="id">\1</td>', texto)


def portada(cfg):
    filas = "".join(f"<tr><td>{a}</td><td>Legajo {l}</td></tr>" for a, l in DATOS["alumnos"])
    return f"""<div class="portada">
<p class="u">{DATOS['universidad']}<br>{DATOS['facultad']}</p>
<p class="t">EventAura</p>
<p class="s">Plataforma de venta de entradas y paquetes para espectáculos de Rosario</p>
<p class="d">{cfg['documento']}<br>Versión {cfg['version']}</p>
<table>
<tr><td>Materia</td><td>{cfg['materia']}</td></tr>
<tr><td>Docente</td><td>{DATOS['docente']}</td></tr>
{filas}
<tr><td>Localización</td><td>{DATOS['sede']}</td></tr>
<tr><td>Comisión y turno</td><td>{DATOS['comision']} · {DATOS['turno']}</td></tr>
<tr><td>Año</td><td>{DATOS['anio']}</td></tr>
<tr><td>Fecha de entrega</td><td>{DATOS['fecha']}</td></tr>
</table></div>"""


def indice(estado, paginas):
    def linea(clase, texto, ident):
        n = paginas.get(ident, "")
        return f'<p class="{clase}"><span class="x">{html.escape(texto)}</span><span class="n">{n}</span></p>'
    partes = ['<div class="indice"><h1 style="break-before:auto">Índice</h1>']
    partes += [linea(f"i{n}", t, i) for n, t, i in estado["titulos"]]
    if estado["figuras"]:
        partes.append('<h2>Índice de figuras</h2>')
        partes += [linea("i2", t, i) for t, i in estado["figuras"]]
    if estado["tablas"]:
        partes.append('<h2>Índice de tablas</h2>')
        partes += [linea("i2", t, i) for t, i in estado["tablas"]]
    return "\n".join(partes) + "</div>"


def imprimir(html_texto, pdf, tmp):
    archivo = Path(tmp) / "doc.html"
    archivo.write_text(html_texto, encoding="utf-8")
    edge = next(e for e in EDGE if os.path.exists(e))
    if os.path.exists(pdf):
        os.remove(pdf)
    subprocess.run([edge, "--headless=new", "--disable-gpu", "--no-pdf-header-footer",
                    f"--user-data-dir={Path(tmp) / 'perfil'}", "--allow-file-access-from-files",
                    f"--print-to-pdf={pdf}", archivo.as_uri()], check=True, capture_output=True, timeout=300)
    # Edge puede devolver el control antes de terminar de escribir: se espera a que el tamaño se estabilice.
    anterior, quieto = -1, 0
    for _ in range(600):
        tam = os.path.getsize(pdf) if os.path.exists(pdf) else -1
        quieto = quieto + 1 if tam > 0 and tam == anterior else 0
        if quieto >= 6:
            return
        anterior = tam
        time.sleep(0.5)
    sys.exit("Edge no generó el PDF")


def ubicar(pdf):
    doc, paginas = fitz.open(pdf), {}
    for numero, pagina in enumerate(doc, start=1):
        for ident in re.findall(r"ZQ([htf]\d+)ZQ", pagina.get_text()):
            paginas.setdefault(ident, numero)
    doc.close()
    return paginas


def ajustar_figuras(pdf, estado, paginas, altos, fallidas, cuerpo, flotadas):
    """Achica (hasta un mínimo legible) la figura que saltó de hoja y dejó la anterior con un hueco."""
    doc, nuevos = fitz.open(pdf), {}
    for _, fid in estado["figuras"]:
        n = paginas.get(fid)
        if not n or n < 3 or fid in altos or fid in fallidas or fid in estado["apaisadas"]:
            continue
        hoja, previa = doc[n - 1], doc[n - 2]
        marca = hoja.search_for(f"ZQ{fid}ZQ")
        imagenes = [fitz.Rect(i["bbox"]) for i in hoja.get_image_info()]
        if not marca or not imagenes or hoja.rect.width > previa.rect.width:
            continue
        imagen = max((r for r in imagenes if r.y0 < marca[0].y0), key=lambda r: r.y1, default=None)
        if imagen is None:
            continue
        tope = min(b[1] for b in hoja.get_text("blocks"))
        bloque = marca[0].y1 - min(tope, imagen.y0)
        limite = previa.rect.height - 43
        usado = [b[3] for b in previa.get_text("blocks")] + [i["bbox"][3] for i in previa.get_image_info()]
        hueco = limite - max(usado, default=limite)
        if hueco < 0.22 * (limite - 113):
            continue
        alto = imagen.height - max(bloque + 30 - hueco, 0)
        minimo = 0.84 if fid in estado["diagramas"] else 0.62
        if minimo * imagen.height <= alto < imagen.height:
            nuevos[fid] = (int(alto), n)
            break  # de a una: cada ajuste corre las hojas que siguen
        if fid not in flotadas:
            flotadas.add(fid)
            if flotar(cuerpo, fid):
                nuevos["flotada"] = fid
                break
    doc.close()
    return nuevos


def flotar(cuerpo, fid):
    """Figura que no entra en el hueco: el texto que la sigue (hasta el próximo título) sube delante de ella."""
    patron = rf'(<figure[^>]* id="{fid}">.*?</figure>)((?:(?!<h[1-6]|<figure|<div class="apaisada").)+)'
    for k, parte in enumerate(cuerpo):
        nueva, n = re.subn(patron, lambda m: m.group(2) + "\n" + m.group(1) if m.group(2).strip() else m.group(0),
                           parte, count=1, flags=re.S)
        if n and nueva != parte:
            cuerpo[k] = nueva
            return True
    return False


def estampar(pdf, final, cfg, estado, paginas):
    doc = fitz.open(pdf)
    total = len(doc)
    secciones = sorted((paginas[i], t) for n, t, i in estado["titulos"] if n == 1 and i in paginas)
    corto = lambda v: "[[DATO JC]]" if v.startswith("[[") else v  # el encabezado entra en letra legible
    alumnos = " · ".join(f"{a} (legajo {corto(l)})" for a, l in DATOS["alumnos"])
    for numero, pagina in enumerate(doc, start=1):
        for bloque in re.findall(r"ZQ[htf]\d+ZQ", pagina.get_text()):
            for r in pagina.search_for(bloque):
                pagina.add_redact_annot(r + (0.4, 0, 0, 0))  # sin tocar la última letra del epígrafe
        pagina.apply_redactions(images=fitz.PDF_REDACT_IMAGE_NONE)
        if numero == 1:
            continue
        pagina.insert_font(fontname="ar", fontfile=ARIAL)
        pagina.insert_font(fontname="arb", fontfile=ARIAL_B)
        ancho, alto = pagina.rect.width, pagina.rect.height
        izq, der = (85, ancho - 57) if ancho < alto else (42, ancho - 42)
        seccion = next((t for p, t in reversed(secciones) if p <= numero), "Índice")
        cursada = [f"{n}: {DATOS[k]}" for n, k in (("Comisión", "comision"), ("Turno", "turno"), ("Año", "anio"))
                   if not DATOS[k].startswith("[[")]
        cursada += [f"{a} (legajo {l})" for a, l in DATOS["alumnos"] if not l.startswith("[[")]
        renglones = [
            (f"UAI · {cfg['materia']} · Docente: {DATOS['docente']} · EventAura v{cfg['version']} · "
             f"{' · '.join(a for a, _ in DATOS['alumnos'])}", "", "ar"),
            (f"Sección: {seccion}", "", "arb"),
        ]
        if cursada:
            renglones.insert(1, (" · ".join(cursada), "", "ar"))
        y = 34
        for texto, derecha, fuente in renglones:
            letra = FUENTES[fuente]
            disponible = der - izq - (letra.text_length(derecha, 7.5) + 12 if derecha else 0)
            tam = min(8, 8 * disponible / max(letra.text_length(texto, 8), 1))
            pagina.insert_text((izq, y), texto, fontname=fuente, fontsize=tam)
            if derecha:
                w = letra.text_length(derecha, 7.5)
                pagina.insert_text((der - w, y), derecha, fontname="arb", fontsize=7.5)
            y += 10
        pagina.draw_line((izq, y - 4), (der, y - 4), width=0.6)
        w = FUENTES["ar"].text_length(str(numero), 9)
        pagina.insert_text(((izq + der) / 2 - w / 2, alto - 20), str(numero), fontname="ar", fontsize=9)
    indice_pdf, previo = [], 0
    for nivel, titulo, hid in estado["titulos"]:
        previo = max(1, min(nivel, previo + 1))  # set_toc no admite saltos de nivel
        indice_pdf.append([previo, titulo, paginas[hid]])
    doc.set_toc(indice_pdf)
    doc.set_metadata({"title": f"EventAura — {cfg['documento']}", "author": "Ambrosino, Máximo; Riggio, Juan Cruz"})
    doc.save(final, garbage=3, deflate=True)


def main():
    clave = sys.argv[1] if len(sys.argv) > 1 else "is"
    cfg = PDFS[clave]
    estado = {"h": 0, "cap": 0, "pref": "", "sub": [0, 0], "t": 0, "f": 0,
              "titulos": [], "tablas": [], "figuras": [],
              "apaisadas": set(), "diagramas": set()}
    cuerpo = []
    MATERIA[0] = cfg["materia"]
    for cap in cfg["capitulos"]:
        ruta = RAIZ / cap
        texto = ruta.read_text(encoding="utf-8")
        if clave == "td" and cap.startswith(("comun/", "cierre/")):
            texto = anexos_de_diploma(texto)
        md = preprocesar(texto, ruta.parent, estado)
        md = re.sub(r"\[\[(.*?)\]\]", lambda m: f'<span class="dato">[[{m.group(1)}]]</span>', md)
        cuerpo.append(posprocesar(markdown.markdown(md, extensions=["tables", "sane_lists", "fenced_code"])))
    salida = RAIZ / "salida"
    salida.mkdir(exist_ok=True)
    tmp = salida / "tmp"
    tmp.mkdir(exist_ok=True)
    if os.environ.get("SOLO_HTML"):  # verificación sin Edge: solo arma el HTML y cuenta
        (tmp / "doc.html").write_text(f'<html><body>{"".join(cuerpo)}</body></html>', encoding="utf-8")
        print(f"HTML ok: {len(estado['titulos'])} títulos, {estado['t']} tablas, {estado['f']} figuras")
        return
    if True:
        pdf = str(tmp / "borrador.pdf")
        paginas = {}
        altos, fallidas, probando, flotadas = {}, set(), {}, set()
        for vuelta in range(60):
            estilo = CSS + "".join(f"#{f} img {{ max-height: {a}pt; }}\n" for f, a in altos.items())
            documento = (f'<!DOCTYPE html><html lang="es"><head><meta charset="utf-8"><style>{estilo}</style>'
                         f"</head><body>{portada(cfg)}{indice(estado, paginas)}{''.join(cuerpo)}</body></html>")
            imprimir(documento, pdf, tmp)
            nuevas = ubicar(pdf)
            for fid, (_, antes) in probando.items():
                if nuevas.get(fid, antes) >= antes:  # no sirvió: vuelve a su tamaño
                    altos.pop(fid)
                    fallidas.add(fid)
            estable = nuevas == paginas and not probando
            paginas, probando = nuevas, {}
            if estable or vuelta > 1:
                probando = ajustar_figuras(pdf, estado, paginas, altos, fallidas, cuerpo, flotadas)
                movio = probando.pop("flotada", None)
                altos.update({f: a for f, (a, _) in probando.items()})
                if estable and not probando and not movio:
                    break
        print("figuras achicadas:", len(altos), "- texto adelantado:", len(flotadas))
        faltan = [i for _, _, i in estado["titulos"] if i not in paginas]
        if faltan:
            sys.exit(f"No ubiqué {len(faltan)} títulos en el PDF")
        estampar(pdf, str(salida / cfg["archivo"]), cfg, estado, paginas)
    print(f"{salida / cfg['archivo']}: {len(fitz.open(salida / cfg['archivo']))} páginas, "
          f"{len(estado['titulos'])} títulos, {estado['t']} tablas, {estado['f']} figuras, "
          f"{vuelta + 1} vueltas de paginado")


if __name__ == "__main__":
    main()
