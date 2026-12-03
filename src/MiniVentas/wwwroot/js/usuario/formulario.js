document.addEventListener('DOMContentLoaded', function () {
    const selectRol = document.getElementById('RolId');
    const contenedorSwitch = document.getElementById('contenedorHabilitarVentas');
    const checkHabilitarVentas = document.getElementById('HabilitarVentas');
    const bloquePerfilVentas = document.getElementById('bloquePerfilVentas');

    if (!selectRol || !contenedorSwitch || !checkHabilitarVentas || !bloquePerfilVentas) {
        return;
    }

    function actualizarPerfilVentas() {
        const esVendedor = selectRol.value === '2';
        contenedorSwitch.hidden = esVendedor;
        if (esVendedor) {
            checkHabilitarVentas.checked = true;
        }
        bloquePerfilVentas.hidden = !(esVendedor || checkHabilitarVentas.checked);
    }

    selectRol.addEventListener('change', actualizarPerfilVentas);
    checkHabilitarVentas.addEventListener('change', actualizarPerfilVentas);
    actualizarPerfilVentas();
});
