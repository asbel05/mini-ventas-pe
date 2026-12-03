(function () {
    'use strict';

    const scriptContexto = document.getElementById('posContextoData');
    if (!scriptContexto) return;

    const contexto = JSON.parse(scriptContexto.textContent || '{}');
    const csrfInput = document.querySelector('#posAntiForgeryForm input[name="__RequestVerificationToken"]');
    const csrfToken = csrfInput ? csrfInput.value : '';

    const estado = {
        operacionId: contexto.operacionId,
        tipoComprobante: (contexto.series || []).some(s => s.tipo === 'BOLETA') ? 'BOLETA' : 'FACTURA',
        cliente: contexto.clienteVarios ? { ...contexto.clienteVarios } : null,
        sugerencias: [],
        indiceSugerencia: -1,
        dropdownAbierto: false,
        carrito: []
    };

    const el = {
        searchWrapper: document.getElementById('posSearchWrapper'),
        inputBuscarProducto: document.getElementById('inputBuscarProducto'),
        btnLimpiarBusqueda: document.getElementById('btnLimpiarBusqueda'),
        autocompleteLista: document.getElementById('posAutocompleteLista'),

        btnTipoBoleta: document.getElementById('btnTipoBoleta'),
        btnTipoFactura: document.getElementById('btnTipoFactura'),

        clienteBadge: document.getElementById('posClienteBadge'),
        clienteNombre: document.getElementById('posClienteNombre'),
        clienteDoc: document.getElementById('posClienteDoc'),
        btnResetClienteVarios: document.getElementById('btnResetClienteVarios'),
        alertaFiscal: document.getElementById('posAlertaFiscal'),

        cantidadItems: document.getElementById('posCantidadItems'),
        btnVaciarCarrito: document.getElementById('btnVaciarCarrito'),
        pedidoBody: document.getElementById('posPedidoBody'),
        subtotal: document.getElementById('posSubtotal'),
        igv: document.getElementById('posIgv'),
        total: document.getElementById('posTotal'),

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

    function redondear2(valor) {
        return Math.round((valor + Number.EPSILON) * 100) / 100;
    }

    function formatearSoles(monto) {
        return 'S/ ' + Number(monto || 0).toFixed(2);
    }

    function etiquetaTipoDocumento(codigo) {
        switch (codigo) {
            case '1': return 'DNI';
            case '6': return 'RUC';
            case '4': return 'CE';
            case '7': return 'PASAPORTE';
            case '0': return 'VARIOS';
            default: return 'DOC';
        }
    }

    function claseBadgeDocumento(codigo) {
        switch (codigo) {
            case '1': return 'badge bg-primary';
            case '6': return 'badge bg-dark';
            case '4': return 'badge bg-info';
            default: return 'badge bg-secondary';
        }
    }

    function calcularTotales() {
        const total = redondear2(
            estado.carrito.reduce((acc, item) => acc + redondear2(item.cantidad * item.precioVenta), 0)
        );
        const subtotal = redondear2(total / 1.18);
        const igv = redondear2(total - subtotal);
        return { subtotal, igv, total };
    }

    function evaluarReglasFiscales(total) {
        if (!estado.cliente) {
            return 'Selecciona un cliente para continuar.';
        }

        if (estado.tipoComprobante === 'FACTURA' && estado.cliente.tipoDocumento !== '6') {
            return 'La factura requiere seleccionar un cliente con RUC.';
        }

        if (estado.tipoComprobante === 'BOLETA' && estado.cliente.tipoDocumento === '0' && total > 700) {
            return 'Una boleta mayor a S/ 700.00 requiere identificar al cliente.';
        }

        return null;
    }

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

    function renderTotalesYAlertas() {
        const { subtotal, igv, total } = calcularTotales();
        el.subtotal.textContent = formatearSoles(subtotal);
        el.igv.textContent = formatearSoles(igv);
        el.total.textContent = formatearSoles(total);

        const avisoFiscal = evaluarReglasFiscales(total);
        if (avisoFiscal) {
            el.alertaFiscal.textContent = avisoFiscal;
            el.alertaFiscal.classList.remove('d-none');
        } else {
            el.alertaFiscal.textContent = '';
            el.alertaFiscal.classList.add('d-none');
        }
    }

    function renderCarrito() {
        const totalUnidades = estado.carrito.reduce((acc, i) => acc + i.cantidad, 0);
        const cantidadTexto = Number.isInteger(totalUnidades) ? String(totalUnidades) : totalUnidades.toFixed(2);
        el.cantidadItems.textContent = `${cantidadTexto} ${totalUnidades === 1 ? 'ítem' : 'ítems'}`;

        const estaVacio = estado.carrito.length === 0;
        el.btnVaciarCarrito.classList.toggle('d-none', estaVacio);
        el.pedidoBody.innerHTML = '';

        if (estaVacio) {
            const tr = document.createElement('tr');
            const td = document.createElement('td');
            td.colSpan = 6;
            td.className = 'text-center py-5 text-muted';
            td.innerHTML = '<i class="bi bi-cart3 fs-2 d-block mb-2"></i>Busca un producto arriba para agregarlo al pedido.';
            tr.appendChild(td);
            el.pedidoBody.appendChild(tr);
            renderTotalesYAlertas();
            return;
        }

        estado.carrito.forEach(item => {
            const tr = document.createElement('tr');

            const tdSku = document.createElement('td');
            tdSku.className = 'ps-3 text-nowrap';
            const badgeSku = document.createElement('span');
            badgeSku.className = 'badge bg-primary';
            badgeSku.textContent = item.sku;
            tdSku.appendChild(badgeSku);

            const tdNombre = document.createElement('td');
            tdNombre.className = 'fw-medium';
            tdNombre.textContent = item.nombre;

            const tdPrecio = document.createElement('td');
            tdPrecio.className = 'text-end text-muted text-nowrap mv-tabular';
            tdPrecio.textContent = formatearSoles(item.precioVenta);

            const tdCantidad = document.createElement('td');
            tdCantidad.className = 'text-center';

            const stepper = document.createElement('div');
            stepper.className = 'pos-stepper';

            const btnMenos = document.createElement('button');
            btnMenos.type = 'button';
            btnMenos.setAttribute('aria-label', 'Disminuir cantidad');
            btnMenos.textContent = '−';
            btnMenos.addEventListener('click', () => cambiarCantidad(item.productoId, item.cantidad - 1));

            const inputCant = document.createElement('input');
            inputCant.type = 'number';
            inputCant.min = '1';
            inputCant.step = '1';
            inputCant.value = String(item.cantidad);
            inputCant.setAttribute('aria-label', 'Cantidad');
            inputCant.addEventListener('change', () => {
                const parsed = parseFloat(inputCant.value);
                if (Number.isNaN(parsed) || parsed <= 0) {
                    eliminarDelCarrito(item.productoId);
                } else {
                    cambiarCantidad(item.productoId, redondear2(parsed));
                }
            });

            const btnMas = document.createElement('button');
            btnMas.type = 'button';
            btnMas.setAttribute('aria-label', 'Aumentar cantidad');
            btnMas.textContent = '+';
            btnMas.addEventListener('click', () => cambiarCantidad(item.productoId, item.cantidad + 1));

            stepper.appendChild(btnMenos);
            stepper.appendChild(inputCant);
            stepper.appendChild(btnMas);
            tdCantidad.appendChild(stepper);

            const tdImporte = document.createElement('td');
            tdImporte.className = 'text-end fw-semibold text-nowrap mv-tabular';
            tdImporte.textContent = formatearSoles(redondear2(item.cantidad * item.precioVenta));

            const tdAccion = document.createElement('td');
            tdAccion.className = 'text-center';
            const btnQuitar = document.createElement('button');
            btnQuitar.type = 'button';
            btnQuitar.className = 'btn btn-sm btn-danger';
            btnQuitar.title = 'Quitar producto';
            btnQuitar.innerHTML = '<i class="bi bi-trash"></i>';
            btnQuitar.addEventListener('click', () => eliminarDelCarrito(item.productoId));
            tdAccion.appendChild(btnQuitar);

            tr.appendChild(tdSku);
            tr.appendChild(tdNombre);
            tr.appendChild(tdPrecio);
            tr.appendChild(tdCantidad);
            tr.appendChild(tdImporte);
            tr.appendChild(tdAccion);

            el.pedidoBody.appendChild(tr);
        });

        renderTotalesYAlertas();
    }

    function agregarAlCarrito(producto) {
        const existente = estado.carrito.find(i => i.productoId === producto.productoId);
        if (existente) {
            existente.cantidad = redondear2(existente.cantidad + 1);
        } else {
            estado.carrito.push({
                productoId: producto.productoId,
                sku: producto.sku,
                nombre: producto.nombre,
                precioVenta: Number(producto.precioVenta),
                cantidad: 1
            });
        }
        renderCarrito();
        cerrarAutocomplete();
        el.inputBuscarProducto.value = '';
        el.btnLimpiarBusqueda.classList.add('d-none');
        el.inputBuscarProducto.focus();
    }

    function cambiarCantidad(productoId, nuevaCantidad) {
        if (nuevaCantidad <= 0) {
            eliminarDelCarrito(productoId);
            return;
        }
        const item = estado.carrito.find(i => i.productoId === productoId);
        if (!item) return;
        item.cantidad = nuevaCantidad;
        renderCarrito();
    }

    function eliminarDelCarrito(productoId) {
        estado.carrito = estado.carrito.filter(i => i.productoId !== productoId);
        renderCarrito();
    }

    function abrirAutocomplete() {
        estado.dropdownAbierto = true;
        el.autocompleteLista.classList.remove('d-none');
        el.inputBuscarProducto.setAttribute('aria-expanded', 'true');
    }

    function cerrarAutocomplete() {
        estado.dropdownAbierto = false;
        estado.indiceSugerencia = -1;
        el.autocompleteLista.classList.add('d-none');
        el.inputBuscarProducto.setAttribute('aria-expanded', 'false');
    }

    function actualizarSugerenciaActiva() {
        const nodos = el.autocompleteLista.querySelectorAll('.pos-autocomplete-item');
        nodos.forEach((nodo, idx) => {
            const activo = idx === estado.indiceSugerencia;
            nodo.classList.toggle('is-active', activo);
            if (activo) {
                nodo.scrollIntoView({ block: 'nearest' });
            }
        });
    }

    function renderSugerencias(productos) {
        el.autocompleteLista.innerHTML = '';
        estado.indiceSugerencia = productos.length > 0 ? 0 : -1;

        if (!productos || productos.length === 0) {
            const vacio = document.createElement('div');
            vacio.className = 'text-center text-muted small py-3';
            vacio.textContent = 'No se encontraron productos activos con ese criterio.';
            el.autocompleteLista.appendChild(vacio);
            abrirAutocomplete();
            return;
        }

        productos.forEach((prod, idx) => {
            const item = document.createElement('button');
            item.type = 'button';
            item.className = 'pos-autocomplete-item' + (idx === 0 ? ' is-active' : '');
            item.setAttribute('role', 'option');

            item.addEventListener('mouseenter', () => {
                estado.indiceSugerencia = idx;
                actualizarSugerenciaActiva();
            });

            item.addEventListener('mousedown', (e) => {
                e.preventDefault();
                agregarAlCarrito(prod);
            });

            const izq = document.createElement('div');
            izq.className = 'd-flex align-items-center gap-2 min-w-0';

            const sku = document.createElement('span');
            sku.className = 'badge bg-primary flex-shrink-0';
            sku.textContent = prod.sku;

            const nombre = document.createElement('span');
            nombre.className = 'fw-medium small text-truncate';
            nombre.textContent = prod.nombre;

            izq.appendChild(sku);
            izq.appendChild(nombre);

            const der = document.createElement('div');
            der.className = 'd-flex align-items-center gap-2 flex-shrink-0';

            const precio = document.createElement('span');
            precio.className = 'pos-autocomplete-precio';
            precio.textContent = formatearSoles(prod.precioVenta);

            const chipAdd = document.createElement('span');
            chipAdd.className = 'badge bg-success';
            chipAdd.textContent = '+ Agregar';

            der.appendChild(precio);
            der.appendChild(chipAdd);

            item.appendChild(izq);
            item.appendChild(der);
            el.autocompleteLista.appendChild(item);
        });

        abrirAutocomplete();
    }

    let timerProductos = null;
    async function buscarSugerencias(termino) {
        const q = (termino || '').trim();
        el.btnLimpiarBusqueda.classList.toggle('d-none', q.length === 0);

        try {
            const url = new URL(contexto.urls.buscarProductos, window.location.origin);
            if (q) url.searchParams.set('termino', q);

            const resp = await fetch(url, { headers: { Accept: 'application/json' } });
            if (!resp.ok) throw new Error('Error consultando productos');

            const data = await resp.json();
            estado.sugerencias = Array.isArray(data) ? data : [];
            renderSugerencias(estado.sugerencias);
        } catch {
            estado.sugerencias = [];
            el.autocompleteLista.innerHTML = '<div class="text-center text-danger small py-3">No se pudo consultar el catálogo.</div>';
            abrirAutocomplete();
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

    function seleccionarCliente(cliente) {
        estado.cliente = { ...cliente };
        renderCliente();
        renderTotalesYAlertas();
        if (modalCliente) modalCliente.hide();
    }

    let timerClientes = null;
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

    el.inputBuscarProducto.addEventListener('focus', () => {
        buscarSugerencias(el.inputBuscarProducto.value);
    });

    el.inputBuscarProducto.addEventListener('input', () => {
        clearTimeout(timerProductos);
        timerProductos = setTimeout(() => buscarSugerencias(el.inputBuscarProducto.value), 180);
    });

    el.inputBuscarProducto.addEventListener('keydown', (e) => {
        if (!estado.dropdownAbierto) {
            if (e.key === 'ArrowDown') {
                e.preventDefault();
                buscarSugerencias(el.inputBuscarProducto.value);
            }
            return;
        }

        if (e.key === 'ArrowDown') {
            e.preventDefault();
            if (estado.sugerencias.length > 0) {
                estado.indiceSugerencia = (estado.indiceSugerencia + 1) % estado.sugerencias.length;
                actualizarSugerenciaActiva();
            }
        } else if (e.key === 'ArrowUp') {
            e.preventDefault();
            if (estado.sugerencias.length > 0) {
                estado.indiceSugerencia = (estado.indiceSugerencia - 1 + estado.sugerencias.length) % estado.sugerencias.length;
                actualizarSugerenciaActiva();
            }
        } else if (e.key === 'Enter') {
            e.preventDefault();
            if (estado.indiceSugerencia >= 0 && estado.sugerencias[estado.indiceSugerencia]) {
                agregarAlCarrito(estado.sugerencias[estado.indiceSugerencia]);
            }
        } else if (e.key === 'Escape') {
            cerrarAutocomplete();
        }
    });

    document.addEventListener('click', (e) => {
        if (!el.searchWrapper.contains(e.target)) {
            cerrarAutocomplete();
        }
    });

    el.btnLimpiarBusqueda.addEventListener('click', () => {
        el.inputBuscarProducto.value = '';
        el.btnLimpiarBusqueda.classList.add('d-none');
        el.inputBuscarProducto.focus();
        buscarSugerencias('');
    });

    function cambiarTipoComprobante(tipo) {
        if (estado.tipoComprobante === tipo) return;
        estado.tipoComprobante = tipo;
        renderTipoComprobante();
        renderCliente();
        renderTotalesYAlertas();
    }

    el.btnTipoBoleta.addEventListener('click', () => cambiarTipoComprobante('BOLETA'));
    el.btnTipoFactura.addEventListener('click', () => cambiarTipoComprobante('FACTURA'));

    el.btnResetClienteVarios.addEventListener('click', () => {
        if (contexto.clienteVarios) {
            estado.cliente = { ...contexto.clienteVarios };
            renderCliente();
            renderTotalesYAlertas();
        }
    });

    el.btnVaciarCarrito.addEventListener('click', () => {
        estado.carrito = [];
        renderCarrito();
        el.inputBuscarProducto.focus();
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

    window.MiniVentasPos = {
        contexto,
        estado,
        csrfToken,
        calcularTotales,
        evaluarReglasFiscales,
        formatearSoles,
        renderCarrito,
        renderCliente,
        renderTipoComprobante,
        renderTotalesYAlertas
    };

    renderTipoComprobante();
    renderCliente();
    renderCarrito();
})();
