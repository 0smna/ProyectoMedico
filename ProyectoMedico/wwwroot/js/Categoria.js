(() => {

    const Categoria = {
        tabla: null,

        init() {
            this.inicializarTabla();
            this.registrarEventos();
        },

        inicializarTabla() {
            this.tabla = $('#tblCategoria').DataTable({
                ajax: {
                    url: '/Categoria/ObtenerCategorias',
                    type: 'GET',
                    dataSrc: 'data'
                },
                columns: [
                    { data: 'id' },
                    { data: 'nombre' },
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

            $('#tblCategoria').on('click', '.btn-editar', function () {
                const id = $(this).data('id');
                Categoria.cargarDatos(id);
            });

            $('#tblCategoria').on('click', '.btn-eliminar', function () {
                const id = $(this).data('id');
                Categoria.eliminar(id);
            });

            $('#btnGuardarCategoria').on('click', function () {
                Categoria.guardar();
            });

            $('#btnEditarCategoria').on('click', function () {
                Categoria.editar();
            });
        },

        guardar() {
            let form = $('#formCrearCategoria');

            if (!form.valid()) return;

            $.ajax({
                url: form.attr('action'),
                type: 'POST',
                data: form.serialize(),
                success: function (response) {

                    if (response.esCorrecto) {

                        $('#modalCrearCategoria').modal('hide');
                        form[0].reset();
                        Categoria.tabla.ajax.reload();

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
                error: function (error) {
                    Swal.fire({
                        title: 'Error',
                        text: error.responseJSON?.description ?? 'Error del servidor',
                        icon: 'error'
                    });
                }
            });
        },

        cargarDatos(id) {

            $.get(`/Categoria/ObtenerCategoriaPorId?id=${id}`, function (result) {

                if (result.esCorrecto) {

                    $('#CategoriaId').val(result.data.id);
                    $('#Nombre').val(result.data.nombre);

                    $('#modalEditarCategoria').modal('show');

                } else {
                    Swal.fire('Error', result.mensaje, 'warning');
                }

            });
        },

        editar() {

            let form = $('#formEditarCategoria');

            if (!form.valid()) return;

            $.ajax({
                url: form.attr('action'),
                type: 'POST',
                data: form.serialize(),
                success: function (response) {

                    if (response.esCorrecto) {

                        $('#modalEditarCategoria').modal('hide');
                        form[0].reset();
                        Categoria.tabla.ajax.reload();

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
                        url: '/Categoria/EliminarCategoria',
                        type: 'POST',
                        data: { id: id },
                        success: function (response) {

                            if (response.esCorrecto) {

                                Categoria.tabla.ajax.reload();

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

    $(document).ready(() => Categoria.init());

})();