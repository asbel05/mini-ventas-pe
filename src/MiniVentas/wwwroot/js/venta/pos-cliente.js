(function () {
    'use strict';

    const pos = window.MiniVentasPos;
    if (!pos) return;

    const { estado, contexto, csrfToken, etiquetaTipoDocumento, claseBadgeDocumento } = pos;

    const el = {
        btnTipoBoleta: document.getElementById('btnTipoBoleta'),
        btnTipoFactura: document.getElementById('btnTipoFactura'),
        clienteBadge: document.getElementById('posClienteBadge'),
        clienteNombre: document.getElementById('posClienteNombre'),
        clienteDoc: document.getElementById('posClienteDoc'),
        btnResetClienteVarios: document.getElementById('btnResetClienteVarios'),

        modalClienteEl: document.getElementById('modalClientePos'),
        tabBuscarClienteBtn: document.getElementById('tabBuscarClienteBtn'),
        tabNuevoClienteBtn: document.getElementById('tabNuevoClienteBtn'),
        panelBuscarCliente: document.getElementById('panelBuscarCliente'),
        panelNuevoCliente: document.getElementById('panelNuevoCliente'),
        inputBuscarClienteModal: document.getElementById('inputBuscarClienteModal'),
        btnUsarClientesVariosModal: document.getElementById('btnUsarClientesVariosModal'),
        modalClienteFiltroInfo: document.getElementById('modalClienteFiltroInfo'),
        listaResultadosClientes: document.getElementById('listaResultadosClientes'),

        formClienteRapido: document.getElementById('formClienteRapido'),
        errorClienteRapido: document.getElementById('errorClienteRapido'),
        rapidoTipoDoc: document.getElementById('rapidoTipoDoc'),
        rapidoNumDoc: document.getElementById('rapidoNumDoc'),
        rapidoNombre: document.getElementById('rapidoNombre'),
        btnGuardarClienteRapido: document.getElementById('btnGuardarClienteRapido')
    };

    const modalCliente = el.modalClienteEl ? bootstrap.Modal.getOrCreateInstance(el.modalClienteEl) : null;
    let timerClientes = null;

    function renderCliente() {
        if (!estado.cliente) {
            el.clienteBadge.className = 'badge bg-secondary';
            el.clienteBadge.textContent = 'SIN CLIENTE';
            el.clienteNombre.textContent = 'Selecciona un cliente';
            el.clienteDoc.textContent = '';
            el.btnResetClienteVarios.classList.add('d-none');
            return;
        }

        el.clienteBadge.className = claseBadgeDocumento(estado.cliente.tipoDocumento);
        el.clienteBadge.textContent = etiquetaTipoDocumento(estado.cliente.tipoDocumento);
        el.clienteNombre.textContent = estado.cliente.nombre;

        if (estado.cliente.tipoDocumento === '0') {
            el.clienteDoc.textContent = 'Sin documento';
            el.btnResetClienteVarios.classList.add('d-none');
        } else {
            el.clienteDoc.textContent = estado.cliente.numeroDocumento;
            const mostrarReset = estado.tipoComprobante === 'BOLETA' && Boolean(contexto.clienteVarios);
            el.btnResetClienteVarios.classList.toggle('d-none', !mostrarReset);
        }
    }

    function renderTipoComprobante() {
        el.btnTipoBoleta.classList.toggle('active', estado.tipoComprobante === 'BOLETA');
        el.btnTipoFactura.classList.toggle('active', estado.tipoComprobante === 'FACTURA');
    }

    function cambiarTipoComprobante(tipo) {
        if (estado.tipoComprobante === tipo) return;
        estado.tipoComprobante = tipo;
        pos.ui.mostrarErrorVenta(null);
        renderTipoComprobante();
        renderCliente();
        pos.ui.actualizarResumen();
    }

    function aplicarReglasDocumentoRapido() {
        const tipo = el.rapidoTipoDoc.value;
        if (tipo === '1') {
            el.rapidoNumDoc.maxLength = 8;
            el.rapidoNumDoc.value = el.rapidoNumDoc.value.replace(/\D/g, '').slice(0, 8);
        } else if (tipo === '6') {
            el.rapidoNumDoc.maxLength = 11;
            el.rapidoNumDoc.value = el.rapidoNumDoc.value.replace(/\D/g, '').slice(0, 11);
        } else {
            el.rapidoNumDoc.maxLength = 12;
            el.rapidoNumDoc.value = el.rapidoNumDoc.value.replace(/[^A-Za-z0-9]/g, '').slice(0, 12);
        }
    }

    function activarTabModalCliente(tab) {
        const esBuscar = tab === 'buscar';
        el.tabBuscarClienteBtn.classList.toggle('active', esBuscar);
        el.tabNuevoClienteBtn.classList.toggle('active', !esBuscar);
        el.panelBuscarCliente.classList.toggle('d-none', !esBuscar);
        el.panelNuevoCliente.classList.toggle('d-none', esBuscar);

        if (esBuscar) {
            el.inputBuscarClienteModal.focus();
        } else {
            el.errorClienteRapido.classList.add('d-none');
            if (estado.tipoComprobante === 'FACTURA') {
                el.rapidoTipoDoc.value = '6';
            }
            aplicarReglasDocumentoRapido();
            el.rapidoNumDoc.focus();
        }
    }

    function seleccionarCliente(cliente) {
        estado.cliente = { ...cliente };
        pos.ui.mostrarErrorVenta(null);
        renderCliente();
        pos.ui.actualizarResumen();
        if (modalCliente) modalCliente.hide();
    }

    async function cargarClientesModal(termino) {
        const q = (termino || '').trim();
        const soloRuc = estado.tipoComprobante === 'FACTURA';

        el.btnUsarClientesVariosModal.classList.toggle('d-none', soloRuc || !contexto.clienteVarios);
        if (soloRuc) {
            el.modalClienteFiltroInfo.textContent = 'Mostrando únicamente clientes con RUC para emitir Factura.';
            el.modalClienteFiltroInfo.classList.remove('d-none');
        } else {
            el.modalClienteFiltroInfo.classList.add('d-none');
        }

        el.listaResultadosClientes.innerHTML = '<div class="text-center text-muted small py-3">Buscando clientes...</div>';

        try {
            const url = new URL(contexto.urls.buscarClientes, window.location.origin);
            if (q) url.searchParams.set('termino', q);
            if (soloRuc) url.searchParams.set('tipoDocumento', '6');

            const resp = await fetch(url, { headers: { Accept: 'application/json' } });
            if (!resp.ok) throw new Error('Error buscando clientes');

            const clientes = await resp.json();
            el.listaResultadosClientes.innerHTML = '';

            if (!Array.isArray(clientes) || clientes.length === 0) {
                el.listaResultadosClientes.innerHTML = '<div class="text-center text-muted small py-3">No se encontraron clientes. Puedes registrarlo en la pestaña "Nuevo cliente".</div>';
                return;
            }

            clientes.forEach(cli => {
                const btn = document.createElement('button');
                btn.type = 'button';
                btn.className = 'pos-cliente-resultado';
                btn.addEventListener('click', () => seleccionarCliente(cli));

                const izq = document.createElement('div');
                izq.className = 'min-w-0';

                const nom = document.createElement('div');
                nom.className = 'fw-semibold small text-truncate';
                nom.textContent = cli.nombre;

                const doc = document.createElement('div');
                doc.className = 'text-muted mv-tabular';
                doc.style.fontSize = '0.78rem';
                doc.textContent = cli.numeroDocumento;

                izq.appendChild(nom);
                izq.appendChild(doc);

                const badge = document.createElement('span');
                badge.className = claseBadgeDocumento(cli.tipoDocumento);
                badge.textContent = etiquetaTipoDocumento(cli.tipoDocumento);

                btn.appendChild(izq);
                btn.appendChild(badge);
                el.listaResultadosClientes.appendChild(btn);
            });
        } catch {
            el.listaResultadosClientes.innerHTML = '<div class="text-center text-danger small py-3">No se pudo consultar la lista de clientes.</div>';
        }
    }

    el.btnTipoBoleta.addEventListener('click', () => cambiarTipoComprobante('BOLETA'));
    el.btnTipoFactura.addEventListener('click', () => cambiarTipoComprobante('FACTURA'));

    el.btnResetClienteVarios.addEventListener('click', () => {
        if (contexto.clienteVarios) {
            estado.cliente = { ...contexto.clienteVarios };
            pos.ui.mostrarErrorVenta(null);
            renderCliente();
            pos.ui.actualizarResumen();
        }
    });

    el.tabBuscarClienteBtn.addEventListener('click', () => activarTabModalCliente('buscar'));
    el.tabNuevoClienteBtn.addEventListener('click', () => activarTabModalCliente('nuevo'));

    el.modalClienteEl.addEventListener('shown.bs.modal', () => {
        activarTabModalCliente('buscar');
        el.inputBuscarClienteModal.value = '';
        cargarClientesModal('');
    });

    el.inputBuscarClienteModal.addEventListener('input', () => {
        clearTimeout(timerClientes);
        timerClientes = setTimeout(() => cargarClientesModal(el.inputBuscarClienteModal.value), 200);
    });

    el.btnUsarClientesVariosModal.addEventListener('click', () => {
        if (contexto.clienteVarios) {
            seleccionarCliente(contexto.clienteVarios);
        }
    });

    el.rapidoTipoDoc.addEventListener('change', () => {
        aplicarReglasDocumentoRapido();
        el.rapidoNumDoc.focus();
    });

    el.rapidoNumDoc.addEventListener('input', aplicarReglasDocumentoRapido);

    el.formClienteRapido.addEventListener('submit', async (e) => {
        e.preventDefault();
        el.errorClienteRapido.classList.add('d-none');

        const payload = {
            tipoDocumento: el.rapidoTipoDoc.value,
            numeroDocumento: el.rapidoNumDoc.value.trim(),
            nombre: el.rapidoNombre.value.trim()
        };

        el.btnGuardarClienteRapido.disabled = true;
        try {
            const resp = await fetch(contexto.urls.crearClienteRapido, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': csrfToken
                },
                body: JSON.stringify(payload)
            });

            const data = await resp.json().catch(() => ({}));
            if (!resp.ok) {
                el.errorClienteRapido.textContent = data.mensaje || 'No se pudo registrar el cliente.';
                el.errorClienteRapido.classList.remove('d-none');
                return;
            }

            el.formClienteRapido.reset();
            seleccionarCliente(data);
        } catch {
            el.errorClienteRapido.textContent = 'Ocurrió un error de conexión al registrar el cliente.';
            el.errorClienteRapido.classList.remove('d-none');
        } finally {
            el.btnGuardarClienteRapido.disabled = false;
        }
    });

    pos.ui.renderCliente = renderCliente;
    pos.ui.renderTipoComprobante = renderTipoComprobante;
})();
