
//Deducciones
{
    $("#tablaDeducciones tbody").on("click", "tr button[name=btnEliminar]", function () {
        var table = new $.fn.dataTable.Api("#tablaDeducciones");
        var row = $(this).closest("tr");
        table.row(row).remove().draw(false);
    });

    $("#tablaDeducciones").dataTable({
        "sDom": "<'dt-toolbar'<'col-xs-12 col-sm-6 hidden-xs'f><'col-sm-6 col-xs-12 hidden-xs'<'toolbar'>>r>" +
        "t" +
        "<'dt-toolbar-footer'<'col-sm-6 col-xs-12 hidden-xs'i><'col-xs-12 col-sm-6'p>>",
        "autoWidth": true,
        "scrollX": true,
        "language": {
            "emptyTable": "No se encontraron resultados.",
            "search": '<div class="icon-addon addon-md"><label for="search" class="glyphicon glyphicon-search"></label>',
            "paginate": {
                first: "Primero",
                previous: "Anterior",
                next: "Siguiente",
                last: "Ultimo"
            },
            "lengthMenu": " _MENU_ ",
            "info": "Mostrando registros del _START_ al _END_ de _TOTAL_ registros totales.",
            "infoEmpty": "No hay registros para mostrar.",
        },
        columns: [
            {
                data: "Descripcion"
            },
            {
                data: "Leyenda"
            },
            {
                data: null,
                render: function (data) {
                    var registro = !data.EsAcumulativo ? '<span class="fa fa-remove text-danger" align="center"></span>' : '<span class="fa fa-check text-success" align="center"></span>';
                    return registro;
                }
            },
            {
                data: null,
                render: function (data) {
                    return "<button class='btn btn-primary btn-link' name='btnEliminar'><i class='fa fa-trash'></i> </button>"
                }
            }
        ]
    });
    $("#tablaDeducciones tbody").on("click", "tr button[name=btnEliminar]", function () {
        var table = new $.fn.dataTable.Api("#tablaDeducciones");
        var row = $(this).closest("tr");
        table.row(row).remove().draw(false);
    });

}

//Ingresos
{
    $("#tablaIngresos").dataTable({
        "sDom": "<'dt-toolbar'<'col-xs-12 col-sm-6 hidden-xs'f><'col-sm-6 col-xs-12 hidden-xs'<'toolbar'>>r>" +
        "t" +
        "<'dt-toolbar-footer'<'col-sm-6 col-xs-12 hidden-xs'i><'col-xs-12 col-sm-6'p>>",
        "autoWidth": true,
        "scrollX": true,
        "language": {
            "emptyTable": "No se encontraron resultados.",
            "search": '<div class="icon-addon addon-md"><label for="search" class="glyphicon glyphicon-search"></label>',
            "paginate": {
                first: "Primero",
                previous: "Anterior",
                next: "Siguiente",
                last: "Ultimo"
            },
            "lengthMenu": " _MENU_ ",
            "info": "Mostrando registros del _START_ al _END_ de _TOTAL_ registros totales.",
            "infoEmpty": "No hay registros para mostrar.",
        },
        columns: [
            {
                data: "Descripcion"
            },
            {
                data: "Leyenda"
            },
            {
                data: null,
                render: function (data) {
                    return "<button class='btn btn-primary btn-link' name='btnEliminar'><i class='fa fa-trash'></i> </button>"
                }
            }
        ]
    });
    $("#tablaIngresos tbody").on("click", "tr button[name=btnEliminar]", function () {
        var table = new $.fn.dataTable.Api("#tablaIngresos");
        var row = $(this).closest("tr");
        table.row(row).remove().draw(false);
    });
}

//Documentos
{
    $("#tablaDocumentos").dataTable({
        "sDom": "<'dt-toolbar'<'col-xs-12 col-sm-6 hidden-xs'f><'col-sm-6 col-xs-12 hidden-xs'<'toolbar'>>r>" +
        "t" +
        "<'dt-toolbar-footer'<'col-sm-6 col-xs-12 hidden-xs'i><'col-xs-12 col-sm-6'p>>",
        "autoWidth": true,
        "scrollX": true,
        "language": {
            "emptyTable": "No se encontraron resultados.",
            "search": '<div class="icon-addon addon-md"><label for="search" class="glyphicon glyphicon-search"></label>',
            "paginate": {
                first: "Primero",
                previous: "Anterior",
                next: "Siguiente",
                last: "Ultimo"
            },
            "lengthMenu": " _MENU_ ",
            "info": "Mostrando registros del _START_ al _END_ de _TOTAL_ registros totales.",
            "infoEmpty": "No hay registros para mostrar.",
        },
        columns: [
            {
                data: "Descripcion"
            },
            {
                data: null,
                render: function (data) {
                    return '<div class="smart-form">' +
                        '<label for="Documento-' + data.IdDocumento + '" class="input input-file">' +
                        '   <div class="button">' +
                        '      <input type="file" data-file name="Documento-' + data.IdDocumento + '" id="Documento-' + data.IdDocumento + '" onchange="this.parentNode.nextSibling.value = this.value">Buscar Documento' +
                        ' </div><input type="text" placeholder="Incluir Documento" readonly="">' +
                        '</label>';
                }
            },
            {
                data: null,
                render: function (data) {
                    return "<button class='btn btn-primary btn-link' name='btnEliminar'><i class='fa fa-trash'></i> </button>"
                }
            }
        ]
    });

    $("#tablaDocumentos tbody").on("click", "tr button[name=btnEliminar]", function () {
        var table = new $.fn.dataTable.Api("#tablaDocumentos");
        var row = $(this).closest("tr");
        table.row(row).remove().draw(false);
    });


}



$("#addDocumento").on("click", function () {
    $.ajax({
        url: "/Documentos/MostrarDocumentosEnCrearPersona",
        type: 'GET',
        cache: false,
        beforeSend: function () {
            LoadWaitNotification();
        },
        success: function (data) {
            $("#Modal").modal().show();
            $("#BodyModal").html(data);
        }, complete: function () {
            UnloadWaitNotification();
        }
    });
});

$("#addTablaDeducciones").on("click", function () {
    $.ajax({
        url: "/Deducciones/MostrarDeduccionesEnCrearPersona",
        type: 'GET',
        cache: false,
        beforeSend: function () {
            LoadWaitNotification();
        },
        success: function (data) {
            $("#Modal").modal().show();
            $("#BodyModal").html(data);
        }, complete: function () {
            UnloadWaitNotification();
        }
    });
});

$("#addTablaIngresos").on("click", function () {
    $.ajax({
        url: "/Ingresos/MostrarIngresosEnCrearPersona",
        type: 'GET',
        cache: false,
        beforeSend: function () {
            LoadWaitNotification();
        },
        success: function (data) {
            $("#Modal").modal().show();
            $("#BodyModal").html(data);
        }, complete: function () {
            UnloadWaitNotification();
        }
    });
});

$("#IdTipoPersona").on("change", function () {

    var idTipoPersona = this.value;
    if (idTipoPersona != "") {
        Contratado(idTipoPersona);

    } else {
        DeshabilitarCamposDePersonaContratada();
    }
});

function Contratado(value) {
    $.ajax({
        url: "/Persona/GetContratado",
        type: 'GET',
        cache: false,
        data: { idTipoPersona: value },
        beforeSend: function () {
            LoadWaitNotification();
        },
        success: function (data) {
            flagContratado = data;
            if (data) {
                HabilitarCamposDePersonaContratada();
            } else {
                DeshabilitarCamposDePersonaContratada();
            }
        }, complete: function () {
            UnloadWaitNotification();
        }
    });
}

function DeshabilitarCamposDePersonaContratada() {
    cmbPuesto.attr(claseDeshabilitado, claseDeshabilitado);
    cmbTurno.attr(claseDeshabilitado, claseDeshabilitado);
    cmbTipoContrato.attr(claseDeshabilitado, claseDeshabilitado);
    cmbTipoPlanilla.attr(claseDeshabilitado, claseDeshabilitado);
    txtFechaContratacion.attr(claseDeshabilitado, claseDeshabilitado);
    txtSueldoBase.attr(claseDeshabilitado, claseDeshabilitado);
    ckEstadoContratado.attr(claseDeshabilitado, claseDeshabilitado);
    ckEstadoContratado.prop("checked", false);
    $(cmbPuesto).val("").trigger("change");
    $(cmbTurno).val("").trigger("change");
    $(cmbTipoContrato).val("").trigger("change");
    $(cmbTipoPlanilla).val("").trigger("change");
    $(txtFechaContratacion).val("").trigger("change");
    $(txtSueldoBase).val("0").trigger("change");
}

function HabilitarCamposDePersonaContratada() {
    cmbPuesto.removeAttr(claseDeshabilitado);
    cmbTurno.removeAttr(claseDeshabilitado);
    cmbTipoContrato.removeAttr(claseDeshabilitado);
    cmbTipoPlanilla.removeAttr(claseDeshabilitado);
    txtFechaContratacion.removeAttr(claseDeshabilitado);
    txtSueldoBase.removeAttr(claseDeshabilitado);
    //ckEstadoContratado.removeAttr(claseDeshabilitado);
    ckEstadoContratado.prop("checked", true);
}

let cmbPuesto = $("#IdPuesto");
let cmbCompania = $("#IdCompania");
let cmbTurno = $("#IdTurno");
let cmbTipoContrato = $("#IdTipoContrato");
let cmbTipoPlanilla = $("#IdTipoPanilla");
let txtFechaContratacion = $("#FechaPanilla");
let txtSueldoBase = $("#SalarioBase");
let ckEstadoContratado = $("#EstadoContrato");
let claseDeshabilitado = 'disabled';
let flagContratado = false;

