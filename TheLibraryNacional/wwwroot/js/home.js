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
        },
        width: "100%"
    });
}
$(document).ready(function () {
    cargarDatatable('#tblLibro');

    $('a[data-bs-toggle="tab"]').on('shown.bs.tab', function (e) {
        var target = $(e.target).attr("href");
        if (target === '#editorialesTab') {
            cargarDatatable('#tblEditorial');
        }
        if (target === '#librosTab') {
            cargarDatatable('#tblLibro');
        }
    });

});