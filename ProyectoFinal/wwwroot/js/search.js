/*
    search.js
    Script para gestionar la búsqueda/autocompletado en la aplicación.
    Maneja la consulta al backend, renderizado de resultados y navegación por los ítems sugeridos.
*/

// =============================
// Inicialización de eventos DOM
// =============================
document.addEventListener("DOMContentLoaded", () => {
    // Elementos principales de búsqueda
    const input = document.getElementById("searchInput");
    const resultsBox = document.getElementById("searchResults");
    if (!input || !resultsBox) return;

    // =========================================
    // Evento de entrada en el input de búsqueda
    // =========================================
    input.addEventListener("input", async () => {
        const q = input.value.trim();
        if (q.length < 2) {
            resultsBox.classList.add("d-none");
            resultsBox.innerHTML = "";
            return;
        }
        try {
            const res = await fetch(`/Buscar/Autocomplete?q=${encodeURIComponent(q)}`);
            const data = await res.json();
            let html = "";
            data.actividades.forEach(a => {
                html += `
    <div class="search-item" data-url="${a.url}" style="cursor:pointer;">
        <img src="${a.imagen}" class="me-2" style="width:40px;height:40px;object-fit:cover;border-radius:4px;">
        <div>
            <strong>${a.nombre}</strong>
            <div class="muted">Creado por ${a.anfitrion}</div>
        </div>
    </div>`;
            });
            data.usuarios.forEach(u => {
                html += `
    <div class="search-item" data-url="${u.url}" style="cursor:pointer;">
        <img src="${u.avatar}" class="me-2" style="width:40px;height:40px;object-fit:cover;border-radius:50%;">
        <div>
            <strong>${u.nombre}</strong>
            <div class="muted">Usuario</div>
        </div>
    </div>`;
            });
            resultsBox.innerHTML = html || `<div class="empty">Sin resultados</div>`;
            resultsBox.classList.remove("d-none");
        } catch (err) {
            resultsBox.innerHTML = `<div class="empty">Error al buscar</div>`;
            resultsBox.classList.remove("d-none");
        }
    });

    // =================================================
    // Delegación de eventos: click en ítem de resultado
    // =================================================
    resultsBox.addEventListener("click", e => {
        const item = e.target.closest(".search-item");
        if (item && item.dataset.url) {
            window.location.href = item.dataset.url;
        }
    });

    // =======================================
    // Ocultar resultados al hacer click fuera
    // =======================================
    document.addEventListener("click", e => {
        if (!resultsBox.contains(e.target) && e.target !== input) {
            resultsBox.classList.add("d-none");
        }
    });
});
