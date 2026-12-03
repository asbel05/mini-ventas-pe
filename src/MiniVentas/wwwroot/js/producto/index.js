(function () {
    'use strict';

    const modalEl = document.getElementById('modalHistorialPrecios');
    if (!modalEl) return;

    const el = {
        titulo: document.getElementById('modalHistorialPreciosLabel'),
        subtitulo: document.getElementById('historialProductoSubtitulo'),
        cargando: document.getElementById('historialCargando'),
        error: document.getElementById('historialError'),
        vacio: document.getElementById('historialVacio'),
        contenido: document.getElementById('historialContenido'),
        body: document.getElementById('historialPreciosBody')
    };

    function formatearSoles(monto) {
        if (monto === null || monto === undefined) return '—';
        return 'S/ ' + Number(monto).toFixed(2);
    }

    function formatearFechaHoraPeru(fechaUtcIso) {
        if (!fechaUtcIso) return '';
        const isoConZ = fechaUtcIso.endsWith('Z') ? fechaUtcIso : fechaUtcIso + 'Z';
        const fecha = new Date(isoConZ);
        if (Number.isNaN(fecha.getTime())) return '';

        return new Intl.DateTimeFormat('es-PE', {
            timeZone: 'America/Lima',
            day: '2-digit',
            month: '2-digit',
            year: 'numeric',
            hour: '2-digit',
            minute: '2-digit',
            hour12: false
        }).format(fecha);
    }

    function renderFilas(historial) {
        el.body.innerHTML = '';

        historial.forEach(item => {
            const tr = document.createElement('tr');

            const tdFecha = document.createElement('td');
            tdFecha.className = 'ps-3 text-nowrap mv-tabular';
            tdFecha.textContent = formatearFechaHoraPeru(item.cambiadoEnUtc);

            const tdPrecio = document.createElement('td');
            tdPrecio.className = 'text-end text-nowrap mv-tabular';
            tdPrecio.textContent = `${formatearSoles(item.precioAnterior)} → ${formatearSoles(item.precioNuevo)}`;

            const tdCosto = document.createElement('td');
            tdCosto.className = 'text-end text-nowrap text-muted mv-tabular';
            tdCosto.textContent = item.costoAnterior === null && item.costoNuevo === null
                ? '—'
                : `${formatearSoles(item.costoAnterior)} → ${formatearSoles(item.costoNuevo)}`;

            const tdUsuario = document.createElement('td');
            tdUsuario.textContent = item.usuarioNombre || 'Sistema';

            const tdMotivo = document.createElement('td');
            tdMotivo.className = 'pe-3 text-muted';
            tdMotivo.textContent = item.motivo || 'Sin motivo registrado';

            tr.appendChild(tdFecha);
            tr.appendChild(tdPrecio);
            tr.appendChild(tdCosto);
            tr.appendChild(tdUsuario);
            tr.appendChild(tdMotivo);
            el.body.appendChild(tr);
        });
    }

    modalEl.addEventListener('show.bs.modal', async function (event) {
        const boton = event.relatedTarget;
        if (!boton) return;

        const url = boton.getAttribute('data-url');
        el.titulo.textContent = 'Historial de Precios';
        el.subtitulo.textContent = '';
        el.error.classList.add('d-none');
        el.vacio.classList.add('d-none');
        el.contenido.classList.add('d-none');
        el.cargando.classList.remove('d-none');

        try {
            const resp = await fetch(url, { headers: { Accept: 'application/json' } });
            if (!resp.ok) throw new Error('No se pudo cargar el historial de precios.');

            const data = await resp.json();
            if (data.producto) {
                el.titulo.textContent = `${data.producto.sku} · Historial de Precios`;
                el.subtitulo.textContent = `${data.producto.nombre} · Actual: ${formatearSoles(data.producto.precioVenta)}`;
            }

            el.cargando.classList.add('d-none');

            const lista = Array.isArray(data.historial) ? data.historial : [];
            if (lista.length === 0) {
                el.vacio.classList.remove('d-none');
                return;
            }

            renderFilas(lista);
            el.contenido.classList.remove('d-none');
        } catch (err) {
            el.cargando.classList.add('d-none');
            el.error.textContent = err.message || 'Ocurrió un error al consultar el historial.';
            el.error.classList.remove('d-none');
        }
    });
})();
