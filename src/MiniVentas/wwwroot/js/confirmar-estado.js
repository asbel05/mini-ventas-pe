document.addEventListener('DOMContentLoaded', function () {
    const modal = document.getElementById('modalCambiarEstado');
    if (!modal) return;

    const textoActivar = modal.getAttribute('data-mensaje-activar') || '¿Desea activar "{nombre}"?';
    const textoDesactivar = modal.getAttribute('data-mensaje-desactivar') || '¿Desea desactivar "{nombre}"?';

    modal.addEventListener('show.bs.modal', function (event) {
        const boton = event.relatedTarget;
        if (!boton) return;

        const id = boton.getAttribute('data-id') || '';
        const nombre = boton.getAttribute('data-nombre') || '';
        const activo = boton.getAttribute('data-activo') === 'true';

        document.getElementById('inputEstadoId').value = id;
        document.getElementById('inputEstadoActivo').value = activo ? 'true' : 'false';

        const mensaje = document.getElementById('modalMensajeEstado');
        const btnConfirmar = document.getElementById('btnConfirmarEstado');

        if (activo) {
            mensaje.textContent = textoActivar.replace('{nombre}', nombre);
            btnConfirmar.textContent = 'Sí, activar';
            btnConfirmar.className = 'btn btn-success';
        } else {
            mensaje.textContent = textoDesactivar.replace('{nombre}', nombre);
            btnConfirmar.textContent = 'Sí, desactivar';
            btnConfirmar.className = 'btn btn-danger';
        }
    });
});
