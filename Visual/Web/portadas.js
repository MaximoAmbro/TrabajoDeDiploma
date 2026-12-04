"use strict";
const Portadas = (() => {
    const iconos = {
        Concierto: "M9 18V5l12-2v13M9 18a3 2 0 1 1-6 0 3 2 0 0 1 6 0Zm12-2a3 2 0 1 1-6 0 3 2 0 0 1 6 0Z",
        Deportivo: "M12 2a10 10 0 1 0 0 20 10 10 0 0 0 0-20Zm0 5 5 4-2 6H9l-2-6 5-4Zm0 0V2m5 9 5-1m-7 7 3 3m-9-3-3 3m1-9-5-1",
        Teatro: "M3 5c6 2 12 2 18 0v6c0 6-4 10-9 11-5-1-9-5-9-11V5Zm4 5h2m6 0h2m-8 5c2 2 4 2 6 0",
        "Stand-up": "M12 15a4 4 0 0 0 4-4V7a4 4 0 1 0-8 0v4a4 4 0 0 0 4 4Zm-7-4a7 7 0 0 0 14 0m-7 7v4m-4 0h8",
        Festival: "M2 5c6 6 14 6 20 0M5 8l-1 7 6-4m4 0 6 4-1-7M5 20h14",
        Infantil: "M12 2l2.9 6 6.6.9-4.8 4.7 1.2 6.6-5.9-3.1-5.9 3.1 1.2-6.6L2.5 8.9l6.6-.9z",
        Danza: "M15 3a2 2 0 1 0 .01 0ZM4 8l7 3 5-4 4 2m-9 2-2 5-5 4m5-4 6 2 4 4",
        "Gastronomía": "M5 3v7m3-7v7M2 3v7c0 3 6 3 6 0M5 12v9m15-18c-4 3-5 7-5 11h5m0-11v18",
        Cultural: "M12 5C9 3 6 3 2 4v15c4-1 7-1 10 1 3-2 6-2 10-1V4c-4-1-7-1-10 1Zm0 0v15"
    };
    function icono(tipo) {
        const espacio = "http://www.w3.org/2000/svg";
        const svg = document.createElementNS(espacio, "svg");
        svg.setAttribute("viewBox", "0 0 24 24");
        svg.setAttribute("aria-hidden", "true");
        svg.setAttribute("fill", "none");
        svg.setAttribute("stroke", "currentColor");
        svg.setAttribute("stroke-width", "1.25");
        svg.setAttribute("stroke-linecap", "round");
        svg.setAttribute("stroke-linejoin", "round");
        svg.classList.add("icono-portada");
        const trazo = document.createElementNS(espacio, "path");
        trazo.setAttribute("d", iconos[tipo] || iconos.Cultural);
        svg.append(trazo);
        return svg;
    }


    const tonos = { "Concierto": 4, "Deportivo": 5, "Teatro": 2, "Cultural": 3, "Stand-up": 1,
        "Festival": 2, "Infantil": 5, "Danza": 4, "Gastronomía": 3 };
    const ultimas = new WeakMap();
    function pintar(contenedor, categoria, datos, tono = tonos[categoria] ?? 1) {
        const anterior = ultimas.get(contenedor);
        if (anterior && anterior.categoria === categoria && anterior.datos === datos && anterior.tono === tono) return;
        ultimas.set(contenedor, { categoria, datos, tono });
        contenedor.classList.add("arte-portada");
        contenedor.style.backgroundImage = "linear-gradient(135deg,var(--portada-" + tono + "),var(--portada-" + ((tono + 2) % 6) + "))";
        contenedor.replaceChildren(icono(categoria));
        if (!datos) return;
        const foto = document.createElement("img");
        foto.alt = "";
        foto.decoding = "async";
        foto.addEventListener("error", () => foto.remove(), { once: true });
        foto.src = "data:image/jpeg;base64," + datos;
        contenedor.append(foto);
    }
    return { icono, pintar };
})();
