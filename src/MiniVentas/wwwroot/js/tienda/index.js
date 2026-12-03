document.addEventListener('DOMContentLoaded', function () {
    const formulariosDesactivar = document.querySelectorAll('.form-desactivar');

    formulariosDesactivar.forEach(function (form) {
        form.addEventListener('submit', function (e) {
            e.preventDefault();

            Swal.fire({
                title: '¿Desactivar tienda?',
                text: 'Los vendedores asignados a esta tienda no podrán registrar ventas mientras esté inactiva.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#dc3545',
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Sí, desactivar',
                cancelButtonText: 'Cancelar',
                reverseButtons: true
            }).then(function (result) {
                if (result.isConfirmed) {
                    HTMLFormElement.prototype.submit.call(form);
                }
            });
        });
    });
});