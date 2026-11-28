// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener("DOMContentLoaded", () => {
    const input = document.getElementById("buscarProducto");
    const estado = document.getElementById("resultadoBusqueda");

    if (!input || !estado) return;

    let timer;
    let solicitud;

    input.addEventListener("input", () => {
        clearTimeout(timer);
        solicitud?.abort();

        timer = setTimeout(async () => {
            solicitud = new AbortController();

            try {
                estado.textContent = "Buscando...";

                const respuesta = await fetch(
                    input.dataset.url + "?q=" +
                    encodeURIComponent(input.value),
                    { signal: solicitud.signal }
                );

                if (!respuesta.ok)
                    throw new Error("Error de consulta");

                const ids = new Set(await respuesta.json());
                let visibles = 0;

                document.querySelectorAll("[data-producto-id]")
                    .forEach(celda => {
                        const visible = ids.has(
                            Number(celda.dataset.productoId)
                        );

                        celda.closest("tr").hidden = !visible;

                        if (visible) visibles++;
                    });

                estado.textContent =
                    visibles + " producto(s) encontrado(s)";

            } catch (error) {
                if (error.name !== "AbortError")
                    estado.textContent = "Error al buscar productos.";
            }
        }, 300);
    });
});
