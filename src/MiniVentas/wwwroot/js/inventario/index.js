(function () {
    'use strict';

    const modalMov = document.getElementById('modalMovimientoStock');
    const modalMin = document.getElementById('modalStockMinimo');

    if (modalMov) {
        const inputProdId = document.getElementById('movProductoId');
        const subtitulo = document.getElementById('movProductoSubtitulo');
        const stockActualTexto = document.getElementById('movStockActualTexto');
        const stockResultanteTexto = document.getElementById('movStockResultanteTexto');
        const selectTipo = document.getElementById('movTipoId');
        const inputCantidad = document.getElementById('movCantidad');
        const inputRef = document.getElementById('movReferencia');
        const inputObs = document.getElementById('movObservacion');

        let stockActual = 0;
        let unidadActual = 'NIU';

        function formatearCantidad(valor) {
            const num = Math.round((valor + Number.EPSILON) * 1000) / 1000;
            return `${num} ${unidadActual}`;
        }

        function actualizarEstimado() {
            if (!selectTipo || !inputCantidad || !stockResultanteTexto) return;

            const opcion = selectTipo.options[selectTipo.selectedIndex];
            const signo = opcion ? Number(opcion.getAttribute('data-signo') || 1) : 1;
            const cant = Number(String(inputCantidad.value || '').replace(',', '.'));

            if (!Number.isFinite(cant) || cant <= 0) {
                stockResultanteTexto.textContent = formatearCantidad(stockActual);
                stockResultanteTexto.className = '';
                return;
            }

            const resultante = stockActual + (cant * signo);
            stockResultanteTexto.textContent = formatearCantidad(resultante);
            stockResultanteTexto.className = resultante < 0 ? 'text-danger' : '';
        }

        modalMov.addEventListener('show.bs.modal', function (event) {
            const btn = event.relatedTarget;
            if (!btn) return;

            const prodId = btn.getAttribute('data-producto-id') || '';
            const sku = btn.getAttribute('data-sku') || '';
            const nombre = btn.getAttribute('data-nombre') || '';
            unidadActual = btn.getAttribute('data-unidad') || 'NIU';
            stockActual = Number(btn.getAttribute('data-stock') || 0);

            if (inputProdId) inputProdId.value = prodId;
            if (subtitulo) subtitulo.textContent = `${sku} · ${nombre}`;
            if (stockActualTexto) stockActualTexto.textContent = formatearCantidad(stockActual);
            if (inputCantidad) inputCantidad.value = '';
            if (inputRef) inputRef.value = '';
            if (inputObs) inputObs.value = '';

            actualizarEstimado();
        });

        modalMov.addEventListener('shown.bs.modal', function () {
            if (inputCantidad) inputCantidad.focus();
        });

        if (selectTipo) selectTipo.addEventListener('change', actualizarEstimado);
        if (inputCantidad) inputCantidad.addEventListener('input', actualizarEstimado);
    }

    if (modalMin) {
        const inputProdId = document.getElementById('minProductoId');
        const subtitulo = document.getElementById('minProductoSubtitulo');
        const inputMin = document.getElementById('minValor');

        modalMin.addEventListener('show.bs.modal', function (event) {
            const btn = event.relatedTarget;
            if (!btn) return;

            const prodId = btn.getAttribute('data-producto-id') || '';
            const sku = btn.getAttribute('data-sku') || '';
            const nombre = btn.getAttribute('data-nombre') || '';
            const minimo = btn.getAttribute('data-minimo') || '5';

            if (inputProdId) inputProdId.value = prodId;
            if (subtitulo) subtitulo.textContent = `${sku} · ${nombre}`;
            if (inputMin) inputMin.value = minimo;
        });

        modalMin.addEventListener('shown.bs.modal', function () {
            if (inputMin) inputMin.focus();
        });
    }
})();
