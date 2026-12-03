(function () {
    'use strict';

    const modalEl = document.getElementById('modalDetalleVenta');
    if (!modalEl) return;

    const el = {
        titulo: document.getElementById('modalDetalleVentaLabel'),
        subtitulo: document.getElementById('detalleSubtitulo'),
        cargando: document.getElementById('detalleCargando'),
        error: document.getElementById('detalleError'),
        contenido: document.getElementById('detalleContenido'),
        clienteNombre: document.getElementById('detalleClienteNombre'),
        clienteDoc: document.getElementById('detalleClienteDoc'),
        tienda: document.getElementById('detalleTienda'),
        vendedor: document.getElementById('detalleVendedor'),
        productosBody: document.getElementById('detalleProductosBody'),
        pagosLista: document.getElementById('detallePagosLista'),
        envioBloque: document.getElementById('detalleEnvioBloque'),
        envioResumen: document.getElementById('detalleEnvioResumen'),
        subtotal: document.getElementById('detalleSubtotal'),
        igv: document.getElementById('detalleIgv'),
        total: document.getElementById('detalleTotal'),
        btnImprimirPedido: document.getElementById('btnImprimirPedidoDetalle')
    };

    function formatearSoles(monto) {
        return 'S/ ' + Number(monto || 0).toFixed(2);
    }

    function etiquetaDoc(codigo) {
        switch (codigo) {
            case '1': return 'DNI';
            case '6': return 'RUC';
            case '4': return 'CE';
            case '7': return 'PASAPORTE';
            default: return 'Sin documento';
        }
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

    function renderDetalle(venta) {
        el.titulo.textContent = `Pedido PED-${String(venta.pedidoId).padStart(6, '0')}`;
        el.subtitulo.textContent = `${formatearFechaHoraPeru(venta.registradoEnUtc)} · ${venta.pedidoEstadoNombre}`;

        el.clienteNombre.textContent = venta.receptorNombre;
        el.clienteDoc.textContent = venta.receptorTipoDoc === '0'
            ? 'Sin documento'
            : `${etiquetaDoc(venta.receptorTipoDoc)} · ${venta.receptorNumeroDoc}`;

        el.tienda.textContent = `${venta.tiendaCodigo} · ${venta.tiendaNombre}`;
        el.vendedor.textContent = `${venta.vendedorNombre} (${venta.codigoVendedor})`;

        el.productosBody.innerHTML = '';
        (venta.detalles || []).forEach(d => {
            const tr = document.createElement('tr');

            const tdSku = document.createElement('td');
            tdSku.className = 'ps-3 text-nowrap';
            const badge = document.createElement('span');
            badge.className = 'badge bg-primary';
            badge.textContent = d.sku;
            tdSku.appendChild(badge);

            const tdDesc = document.createElement('td');
            tdDesc.className = 'fw-medium';
            tdDesc.textContent = d.descripcion;

            const tdCant = document.createElement('td');
            tdCant.className = 'text-center mv-tabular';
            tdCant.textContent = Number(d.cantidad).toString();

            const tdPrecio = document.createElement('td');
            tdPrecio.className = 'text-end text-muted text-nowrap mv-tabular';
            tdPrecio.textContent = formatearSoles(d.precioUnitario);

            const tdImp = document.createElement('td');
            tdImp.className = 'text-end pe-3 fw-semibold text-nowrap mv-tabular';
            tdImp.textContent = formatearSoles(d.importe);

            tr.appendChild(tdSku);
            tr.appendChild(tdDesc);
            tr.appendChild(tdCant);
            tr.appendChild(tdPrecio);
            tr.appendChild(tdImp);
            el.productosBody.appendChild(tr);
        });

        el.pagosLista.innerHTML = '';
        (venta.pagos || []).forEach(p => {
            const fila = document.createElement('div');
            fila.className = 'd-flex justify-content-between gap-2 mv-tabular';

            const izq = document.createElement('span');
            izq.textContent = p.referencia ? `${p.medioNombre} · Ref. ${p.referencia}` : p.medioNombre;

            const der = document.createElement('strong');
            der.textContent = formatearSoles(p.monto);

            fila.appendChild(izq);
            fila.appendChild(der);
            el.pagosLista.appendChild(fila);
        });

        if (venta.envio) {
            const mod = venta.envio.modalidad === 'PUBLICO' ? 'Transporte Público' : 'Transporte Privado';
            const trans = venta.envio.transportistaRazonSocial ? ` · ${venta.envio.transportistaRazonSocial}` : '';
            const fecha = venta.envio.fechaProgramada ? ` · Fecha: ${venta.envio.fechaProgramada}` : '';
            el.envioResumen.textContent = `${mod}: ${venta.envio.puntoLlegada}${trans}${fecha}`;
            el.envioBloque.classList.remove('d-none');
        } else {
            el.envioBloque.classList.add('d-none');
        }

        el.subtotal.textContent = formatearSoles(venta.subtotal);
        el.igv.textContent = formatearSoles(venta.igv);
        el.total.textContent = formatearSoles(venta.total);
    }

    modalEl.addEventListener('show.bs.modal', async function (event) {
        const boton = event.relatedTarget;
        if (!boton) return;

        const url = boton.getAttribute('data-url');
        const pedidoUrl = boton.getAttribute('data-pedido-url') || '';

        el.titulo.textContent = 'Detalle de Venta';
        el.subtitulo.textContent = '';
        el.btnImprimirPedido.setAttribute('data-print-url', pedidoUrl);
        el.error.classList.add('d-none');
        el.contenido.classList.add('d-none');
        el.cargando.classList.remove('d-none');

        try {
            const resp = await fetch(url, { headers: { Accept: 'application/json' } });
            if (!resp.ok) throw new Error('No se pudo cargar el detalle de la venta.');

            const venta = await resp.json();
            renderDetalle(venta);
            el.cargando.classList.add('d-none');
            el.contenido.classList.remove('d-none');
        } catch (err) {
            el.cargando.classList.add('d-none');
            el.error.textContent = err.message || 'Ocurrió un error al consultar la venta.';
            el.error.classList.remove('d-none');
        }
    });
})();
