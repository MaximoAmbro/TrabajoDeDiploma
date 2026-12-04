"use strict";
// Portadas decorativas de los eventos de demostración.
(function () {
    const eventos = [
        ["Brisa Norte en Rosario", "Concierto", 1], ["Clásico Rosarino", "Deportivo", 4], ["Noche de Teatro Independiente", "Teatro", 3],
        ["Orquesta Típica del Litoral", "Concierto", 2], ["Copa Costanera de básquet 3x3", "Deportivo", 4], ["Feria gráfica del Litoral", "Cultural", 3],
        ["Fiesta de los Galpones", "Concierto", 3], ["La casa del río", "Teatro", 5], ["Noches de jazz en el puerto", "Concierto", 2],
        ["La orilla invisible", "Teatro", 2], ["Mapas de la memoria", "Cultural", 4], ["Torneo de vóley de la costanera", "Deportivo", 0],
        ["Milonga de los andenes", "Concierto", 4], ["Bajo la misma luna", "Teatro", 1], ["Taller de fotografía urbana", "Cultural", 2],
        ["Guitarras del litoral", "Concierto", 4], ["Fiesta de la cumbia santafesina", "Concierto", 0], ["Copa de verano 3x3", "Deportivo", 4],
        ["Una noche en el puerto", "Teatro", 5], ["Festival del río", "Concierto", 0], ["Laboratorio de historietas", "Cultural", 3],
        ["Encuentro de vóley mixto", "Deportivo", 1], ["Fiesta de fin de temporada", "Concierto", 5]
    ];
    document.querySelectorAll(".muro").forEach(muro => {
        const cantidad = Number(muro.dataset.cantidad || 9);
        for (let n = 0; n < cantidad; n++) {
            const [nombre, categoria, i] = eventos[(n * 7) % eventos.length];
            const portada = document.createElement("div");
            portada.className = "portada";
            portada.dataset.evento = nombre;
            Portadas.pintar(portada, categoria, null, i);
            muro.append(portada);
        }
        muro.setAttribute("aria-hidden", "true");
    });
})();
