"""Genera docs/MATRIZ-TRAZABILIDAD.md: RN -> CP -> evidencia.

Fuentes, todas del repositorio:
  - docs/02-reglas-negocio.md    las reglas (ID, texto, si está dada de baja);
  - docs/04-casos-prueba.md      cada fila «| CP-xx |» y las RN que nombra;
  - Pruebas/*.cs                 comentarios «// CP-xx ... RN-yy» y el archivo de cada CP;
  - docs/TICKETS.md              tickets cuya fila de resumen nombra la RN.
Uso, en la raíz:  python tools/GenerarMatrizTrazabilidad.py
"""
import glob, io, os, re, sys

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def leer(r): return io.open(os.path.join(RAIZ, r), encoding='utf-8').read()

def rango_ids(texto, pref):
    """'CP-11 a CP-14', 'CP-11 y CP-12', 'CP-11' -> {11,12,13,14}."""
    ids = set()
    for a, b in re.findall(pref + r'-(\d+)\s*a\s*' + pref + r'-(\d+)', texto):
        a, b = int(a), int(b)
        if 0 < b - a < 60: ids.update(range(a, b + 1))
    ids.update(int(x) for x in re.findall(pref + r'-(\d+)', texto))
    return ids

# Reglas
reglas = {}
for l in leer('docs/02-reglas-negocio.md').splitlines():
    m = re.match(r'\| RN-(\d+) \| (.*?) \| ([A-Z—-]) \|', l)
    if m:
        n = int(m.group(1)); txt = re.sub(r'\*\*|\*', '', m.group(2))
        reglas[n] = {'texto': txt, 'baja': 'DADA DE BAJA' in m.group(2)}

# CP -> RN desde el catálogo
cp_rn, cp_desc, cp_cat = {}, {}, set()
for l in leer('docs/04-casos-prueba.md').splitlines():
    m = re.match(r'\| (CP-\d+[^|]*?) \|(.*)\|\s*$', l)
    if not m: continue
    ids = rango_ids(m.group(1), 'CP')
    rns = rango_ids(m.group(2), 'RN')
    cols = [c.strip() for c in m.group(2).split('|')]
    for i in ids:
        cp_cat.add(i)
        cp_rn.setdefault(i, set()).update(rns)
        cp_desc.setdefault(i, cols[1] if len(cols) > 3 else cols[0])

# CP -> RN y archivo desde el código de pruebas
cp_arch = {}
for f in glob.glob(os.path.join(RAIZ, 'Pruebas', '*.cs')):
    nombre = os.path.splitext(os.path.basename(f))[0]
    for l in io.open(f, encoding='utf-8-sig').read().splitlines():
        m = re.search(r'//\s*(CP-\d+(?:\s*(?:a|y|,)\s*CP-\d+)*)(.*)', l)
        if m:
            for i in rango_ids(m.group(1), 'CP'):
                cp_rn.setdefault(i, set()).update(rango_ids(m.group(2), 'RN'))
                cp_arch.setdefault(i, set()).add(nombre)
        for i in rango_ids(' '.join(re.findall(r'"(CP-\d+)[:\s]', l)), 'CP'):
            cp_arch.setdefault(i, set()).add(nombre)

# RN -> tickets (fila de resumen de TICKETS.md)
rn_tk = {}
for l in leer('docs/TICKETS.md').splitlines():
    m = re.match(r'\| (T-\d+)', l)
    if not m: continue
    for n in rango_ids(l, 'RN'):
        rn_tk.setdefault(n, []).append(m.group(1))

rn_cp = {}
for cp, rns in cp_rn.items():
    for n in rns: rn_cp.setdefault(n, set()).add(cp)

def fmt_cps(cps):
    cps = sorted(cps)
    if len(cps) > 14:
        return ', '.join('CP-%02d' % c for c in cps[:14]) + ' y %d más' % (len(cps) - 14)
    return ', '.join('CP-%02d' % c for c in cps)

sal = []
w = sal.append
w('# Matriz de trazabilidad: regla → caso de prueba → evidencia\n')
w('**Generada** con `python tools/GenerarMatrizTrazabilidad.py`; no se edita a mano. Fuentes: '
  '`docs/02-reglas-negocio.md` (reglas), `docs/04-casos-prueba.md` (columna «Reglas» de cada caso), los comentarios '
  '`// CP-xx … RN-yy` de `Pruebas/*.cs` y la fila de resumen de `docs/TICKETS.md`.\n')
w('**Evidencia de ejecución común a todos los casos:** la batería completa, **572 de 572 en dos corridas seguidas** sobre '
  '`d97b1bf` (14/12/2026, rama `JC-ajustes`), desde un clon limpio de GitHub, por el autor '
  '(`docs/verificaciones/ajustes/bateria1.log` y `bateria2.log`). La versión etiquetada anterior, `muestra-9` (código '
  '`0ff68df`), dio 570 de 570 dos veces, del autor y de la B3 (`docs/verificaciones/final/`, `docs/verificaciones/b3/final/`). '
  'Un caso listado acá pasó en esas corridas.\n')
w('**Límites de esta matriz:**\n')
w('- Liga por **mención**: un caso cuenta para una regla si su fila del catálogo o su comentario la nombra. No mide '
  'cuánto de la regla cubre el caso. Una regla con un solo caso puede tener ramas sin probar.')
w('- Un caso del código que no figura en el catálogo se marca con *; T-31 y T-152 siguen abiertos por eso.')
w('- Los tickets son los que nombran la regla en su fila de resumen: defectos, decisiones o verificaciones en pantalla.\n')

activas = [n for n in sorted(reglas) if not reglas[n]['baja']]
sin = [n for n in activas if not rn_cp.get(n)]
pocas = [n for n in activas if 0 < len(rn_cp.get(n, ())) <= 1]
w('## Resumen\n')
w('| Dato | Valor |')
w('|---|---|')
w('| Reglas vigentes | %d (más %d dadas de baja: %s) |' % (len(activas), len(reglas) - len(activas),
  ', '.join('RN-%02d' % n for n in sorted(reglas) if reglas[n]['baja'])))
w('| Con al menos un caso | %d |' % (len(activas) - len(sin)))
w('| **Sin ningún caso** | **%d**: %s |' % (len(sin), ', '.join('RN-%02d' % n for n in sin) or 'ninguna'))
w('| Con un solo caso | %d: %s |' % (len(pocas), ', '.join('RN-%02d' % n for n in pocas) or 'ninguna'))
w('| Casos en el catálogo | %d |' % len(cp_cat))
w('| Casos del código sin fila en el catálogo | %d |' % len(set(cp_arch) - cp_cat))
w('')
w('## Matriz\n')
w('| Regla | Qué dice (resumido) | Casos de prueba | Archivos de prueba | Tickets | Cobertura |')
w('|---|---|---|---|---|---|')
for n in sorted(reglas):
    r = reglas[n]
    txt = r['texto'].split('. ')[0]
    if len(txt) > 110: txt = txt[:107].rstrip() + '…'
    txt = txt.replace('|', '/')
    if r['baja']:
        w('| RN-%02d | %s | — | — | — | dada de baja |' % (n, txt)); continue
    cps = rn_cp.get(n, set())
    marcados = set(c for c in cps if c not in cp_cat)
    lista = fmt_cps(cps)
    for c in marcados: lista = lista.replace('CP-%02d,' % c, 'CP-%02d*,' % c)
    archs = sorted(set(a for c in cps for a in cp_arch.get(c, ())))
    tk = ', '.join(sorted(set(rn_tk.get(n, [])), key=lambda t: int(t[2:]))[:8]) or '—'
    cob = '**SIN CASO**' if not cps else ('un caso' if len(cps) == 1 else '%d casos' % len(cps))
    w('| RN-%02d | %s | %s | %s | %s | %s |' % (n, txt, lista or '—', ', '.join(archs) or '—', tk, cob))
w('')
w('## Reglas sin caso automático: qué las respalda\n')
w('Completar a mano debajo de esta línea no sirve: el archivo se regenera. La explicación de cada una va en '
  '`docs/PREGUNTAS-DE-DEFENSA.md` (pregunta sobre trazabilidad) o en un ticket.\n')
for n in sin:
    w('- **RN-%02d:** %s' % (n, reglas[n]['texto'][:220].replace('|', '/')))
io.open(os.path.join(RAIZ, 'docs', 'MATRIZ-TRAZABILIDAD.md'), 'w', encoding='utf-8', newline='\n').write('\n'.join(sal) + '\n')
print('reglas', len(activas), 'sin caso', sin, 'un caso', pocas)
