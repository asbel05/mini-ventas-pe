(function () {
    'use strict';

    const pos = window.MiniVentasPos;
    if (!pos) return;

    const { estado, contexto, redondear2, formatearSoles } = pos;

    const el = {
        searchWrapper: document.getElementById('posSearchWrapper'),
        inputBuscarProducto: document.getElementById('inputBuscarProducto'),
        btnLimpiarBusqueda: document.getElementById('btnLimpiarBusqueda'),
        autocompleteLista: document.getElementById('posAutocompleteLista'),
        cantidadItems: document.getElementById('posCantidadItems'),
        btnVaciarCarrito: document.getElementById('btnVaciarCarrito'),
        pedidoBody: document.getElementById('posPedidoBody')
    };

    let sugerencias = [];
    let indiceSugerencia = -1;
    let dropdownAbierto = false;
    let timerProductos = null;
    let solicitudActualId = 0;

    function abrirAutocomplete() {
        dropdownAbierto = true;
        el.autocompleteLista.classList.remove('d-none');
        el.inputBuscarProducto.setAttribute('aria-expanded', 'true');
    }

    function cerrarAutocomplete() {
        dropdownAbierto = false;
        indiceSugerencia = -1;
        el.autocompleteLista.classList.add('d-none');
        el.inputBuscarProducto.setAttribute('aria-expanded', 'false');
    }

    function actualizarSugerenciaActiva() {
        const nodos = el.autocompleteLista.querySelectorAll('.pos-autocomplete-item');
        nodos.forEach((nodo, idx) => {
            const activo = idx === indiceSugerencia;
            nodo.classList.toggle('is-active', activo);
            if (activo) {
                nodo.scrollIntoView({ block: 'nearest' });
            }
        });
    }

    function renderSugerencias(productos) {
        el.autocompleteLista.innerHTML = '';
        indiceSugerencia = productos.length > 0 ? 0 : -1;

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
                indiceSugerencia = idx;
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

    async function buscarSugerencias(termino) {
        const q = (termino || '').trim();
        el.btnLimpiarBusqueda.classList.toggle('d-none', q.length === 0);

        if (q.length === 0) {
            sugerencias = [];
            cerrarAutocomplete();
            return;
        }

        const solicitudId = ++solicitudActualId;
        try {
            const url = new URL(contexto.urls.buscarProductos, window.location.origin);
            url.searchParams.set('termino', q);

            const resp = await fetch(url, { headers: { Accept: 'application/json' } });
            if (!resp.ok) throw new Error('Error consultando productos');

            const data = await resp.json();
            if (solicitudId !== solicitudActualId) return;
            if (el.inputBuscarProducto.value.trim().length === 0) return;

            sugerencias = Array.isArray(data) ? data : [];
            renderSugerencias(sugerencias);
        } catch {
            if (solicitudId !== solicitudActualId) return;
            sugerencias = [];
            el.autocompleteLista.innerHTML = '<div class="text-center text-danger small py-3">No se pudo consultar el catálogo.</div>';
            abrirAutocomplete();
        }
    }

    function crearStepperCantidad(item) {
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
        return stepper;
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
            td.innerHTML = '<i class="bi bi-cart3 fs-2 d-block mb-2"></i>Escribe arriba para buscar y agregar productos al pedido.';
            tr.appendChild(td);
            el.pedidoBody.appendChild(tr);
            pos.ui.actualizarResumen();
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
            tdCantidad.appendChild(crearStepperCantidad(item));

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

        pos.ui.mostrarErrorVenta(null);
        pos.ui.actualizarResumen();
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
        sugerencias = [];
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

    el.inputBuscarProducto.addEventListener('focus', () => {
        if (el.inputBuscarProducto.value.trim().length > 0 && sugerencias.length > 0) {
            abrirAutocomplete();
        }
    });

    el.inputBuscarProducto.addEventListener('input', () => {
        clearTimeout(timerProductos);
        const valor = el.inputBuscarProducto.value;
        el.btnLimpiarBusqueda.classList.toggle('d-none', valor.trim().length === 0);

        if (valor.trim().length === 0) {
            solicitudActualId++;
            sugerencias = [];
            cerrarAutocomplete();
            return;
        }

        timerProductos = setTimeout(() => buscarSugerencias(valor), 180);
    });

    el.inputBuscarProducto.addEventListener('keydown', (e) => {
        if (!dropdownAbierto) {
            if (e.key === 'ArrowDown' && el.inputBuscarProducto.value.trim().length > 0) {
                e.preventDefault();
                buscarSugerencias(el.inputBuscarProducto.value);
            }
            return;
        }

        if (e.key === 'ArrowDown') {
            e.preventDefault();
            if (sugerencias.length > 0) {
                indiceSugerencia = (indiceSugerencia + 1) % sugerencias.length;
                actualizarSugerenciaActiva();
            }
        } else if (e.key === 'ArrowUp') {
            e.preventDefault();
            if (sugerencias.length > 0) {
                indiceSugerencia = (indiceSugerencia - 1 + sugerencias.length) % sugerencias.length;
                actualizarSugerenciaActiva();
            }
        } else if (e.key === 'Enter') {
            e.preventDefault();
            if (indiceSugerencia >= 0 && sugerencias[indiceSugerencia]) {
                agregarAlCarrito(sugerencias[indiceSugerencia]);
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
        clearTimeout(timerProductos);
        solicitudActualId++;
        el.inputBuscarProducto.value = '';
        el.btnLimpiarBusqueda.classList.add('d-none');
        sugerencias = [];
        cerrarAutocomplete();
        el.inputBuscarProducto.focus();
    });

    el.btnVaciarCarrito.addEventListener('click', () => {
        estado.carrito = [];
        renderCarrito();
        el.inputBuscarProducto.focus();
    });

    pos.ui.renderCarrito = renderCarrito;
})();
