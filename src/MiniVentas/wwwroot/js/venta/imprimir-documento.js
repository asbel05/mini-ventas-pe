(function () {
    'use strict';

    document.addEventListener('click', function (event) {
        const boton = event.target.closest('.btn-imprimir-doc');
        if (!boton) return;

        const url = boton.getAttribute('data-print-url');
        if (!url || url === '#') return;

        event.preventDefault();
        window.open(url, '_blank');
    });
})();
