function cargarDatatable(selector) {
    if ($.fn.DataTable.isDataTable(selector)) {
        $(selector).DataTable().destroy();
    }
    $(selector).DataTable({
        responsive: true,
        ordering: true,
        pageLength: 10,
        language: {
            url: "//cdn.datatables.net/plug-ins/2.1.0/i18n/es-MX.json"
        }
    });
}

$(document).ready(function () {
    // Inicializa la tabla visible
    cargarDatatable('#tblAutor');

    $(document).ready(function () {

        window.EliminarAutor = function (id) {
            $.confirm({
                title: 'Confirmar eliminación',
                content: '¿Estás seguro de que deseas eliminar el autor?',
                theme: 'Modern',
                type: 'red',
                closeIcon: true,
                icon: 'fa fa-question',
                buttons: {
                    confirmar: {
                        text: 'Sí, eliminar',
                        btnClass: 'btn-red',
                        action: function () {
                            $.ajax({
                                url: '/Autor/Delete/' + id,
                                type: 'DELETE',
                                success: function (data) {
                                    if (data.success == true) {
                                        $.alert({
                                            title: 'Eliminado',
                                            content: data.message,
                                            theme: 'Modern',
                                            type: 'green',
                                            closeIcon: true,
                                            icon: 'fa fa-check',
                                        });
                                        setTimeout(() => {
                                            location.reload();
                                        }, "2000")
                                    }
                                    else {
                                        $.alert({
                                            title: 'Error',
                                            content: data.message,
                                            theme: 'Modern',
                                            type: 'red',
                                            closeIcon: true,
                                            icon: 'fa  fa-times-circle',
                                        });
                                    }
                                },
                                error: function (xhr, status, error) {
                                    $.alert({
                                        title: 'Error',
                                        content: 'Hubo un error al eliminar el autor.',
                                        theme: 'light',
                                        type: 'red'
                                    });
                                }
                            });
                        }
                    },
                    cancelar: {
                        text: 'Cancelar',
                        action: function () {
                        }
                    }
                }
            });
        };

    });
});