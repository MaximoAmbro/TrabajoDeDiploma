# Dibuja la primera página del ticket PDF más nuevo. Uso: python -I Ticket.py salida.png [carpeta]
# Necesita pymupdf; lo busca también en TestResults/Cierre16/pythondeps.
import sys, pathlib
raiz = pathlib.Path(__file__).resolve().parents[2]
sys.path.insert(0, str(raiz / 'TestResults' / 'Cierre16' / 'pythondeps'))
import pymupdf
if len(sys.argv) > 2:
    carpetas = [pathlib.Path(sys.argv[2])]
else:
    casa = pathlib.Path.home()
    carpetas = [casa / d / 'A1.Tickets EVENTAURA' for d in ('OneDrive/Documentos', 'Documents', 'OneDrive/Documents')]
pdfs = sorted((f for c in carpetas if c.exists() for f in c.glob('*.pdf')), key=lambda f: f.stat().st_mtime)
doc = pymupdf.open(pdfs[-1])
doc[0].get_pixmap(dpi=150).save(sys.argv[1])
print(pdfs[-1].name)
