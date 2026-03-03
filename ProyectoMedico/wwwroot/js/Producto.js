(() => {

    const Producto = {
        tabla: null,

        init() {
            this.inicializarTabla();
            this.registrarEventos();
        },

        inicializarTabla() {
            this.tabla = $('#tblProducto').DataTable({
                ajax: {
                    url: '/Producto/ObtenerProductos',
                    type: 'GET',
                    dataSrc: 'data'
                },
                columns: [
                    { data: 'id' },
                    { data: 'nombre' },
                    { data: 'precio' },
                    { data: 'categoriaNombre' },
                    {
                        data: null,
                        title: 'Acciones',
                        orderable: false,
                        render: function (data, type, row) {
                            return `
                                <button class="btn btn-sm btn-primary btn-editar" data-id="${row.id}">
                                    <i class="bi bi-pencil"></i> Editar
                                </button>
                                <button class="btn btn-sm btn-danger btn-eliminar" data-id="${row.id}">
                                    <i class="bi bi-trash"></i> Eliminar
                                </button>`;
                        }
                    }
                ],
                language: {
                    url: 'https://cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json'
                }
            });
        },

        registrarEventos() {

            $('#tblProducto').on('click', '.btn-editar', function () {
                const id = $(this).data('id');
                Producto.cargarDatos(id);
            });

            $('#tblProducto').on('click', '.btn-eliminar', function () {
                const id = $(this).data('id');
                Producto.eliminar(id);
            });

            $('#btnGuardarProducto').on('click', function () {
                Producto.guardar();
            });

            $('#btnEditarProducto').on('click', function () {
                Producto.editar();
            });
        },

        // 🔥 BURASI EKSİKTİ
        cargarDatos(id) {

            $.ajax({
                url: '/Producto/ObtenerProductoPorId',
                type: 'GET',
                data: { id: id },
                success: function (response) {

                    if (response.esCorrecto) {

                        $('#ProductoId').val(response.data.id);
                        $('#Nombre').val(response.data.nombre);
                        $('#Precio').val(response.data.precio);
                        $('#CategoriaId').val(response.data.categoriaId);

                        $('#modalEditarProducto').modal('show');

                    } else {

                        Swal.fire({
                            title: 'Error',
                            text: response.mensaje,
                            icon: 'error'
                        });
                    }
                },
                error: function () {
                    Swal.fire({
                        title: 'Error',
                        text: 'Error al obtener los datos del producto.',
                        icon: 'error'
                    });
                }
            });
        },

        guardar() {

            let form = $('#formCrearProducto');

            if (!form.valid()) return;

            $.ajax({
                url: form.attr('action'),
                type: 'POST',
                data: form.serialize(),
                success: function (response) {

                    if (response.esCorrecto) {

                        $('#modalCrearProducto').modal('hide');
                        form[0].reset();
                        Producto.tabla.ajax.reload();

                        Swal.fire({
                            title: 'Éxito',
                            text: response.mensaje,
                            icon: 'success'
                        });

                    } else {

                        Swal.fire({
                            title: 'Error',
                            text: response.mensaje,
                            icon: 'warning'
                        });
                    }
                }
            });
        },

        editar() {

            let form = $('#formEditarProducto');

            if (!form.valid()) return;

            $.ajax({
                url: form.attr('action'),
                type: 'POST',
                data: form.serialize(),
                success: function (response) {

                    if (response.esCorrecto) {

                        $('#modalEditarProducto').modal('hide');
                        form[0].reset();
                        Producto.tabla.ajax.reload();

                        Swal.fire({
                            title: 'Éxito',
                            text: response.mensaje,
                            icon: 'success'
                        });

                    } else {

                        Swal.fire({
                            title: 'Error',
                            text: response.mensaje,
                            icon: 'warning'
                        });
                    }
                },
                error: function () {
                    Swal.fire({
                        title: 'Error',
                        text: 'Error al actualizar el producto.',
                        icon: 'error'
                    });
                }
            });
        },

        eliminar(id) {

            Swal.fire({
                title: '¿Estás seguro?',
                text: '¡No podrás revertir esta operación!',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Sí, eliminar'
            }).then((result) => {

                if (result.isConfirmed) {

                    $.ajax({
                        url: '/Producto/EliminarProducto',
                        type: 'POST',
                        data: { id: id },
                        success: function (response) {

                            if (response.esCorrecto) {

                                Producto.tabla.ajax.reload();

                                Swal.fire({
                                    title: 'Éxito',
                                    text: response.mensaje,
                                    icon: 'success'
                                });
                            }
                        }
                    });
                }
            });
        }
    };

    $(document).ready(() => Producto.init());

})();