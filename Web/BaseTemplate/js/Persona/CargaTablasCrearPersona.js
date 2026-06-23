//Nivel Educativo
{
    $("#tablaNivelEducativo").dataTable({
        "sDom": "<'dt-toolbar'<'col-xs-12 col-sm-6 hidden-xs'f><'col-sm-6 col-xs-12 hidden-xs'<'toolbar'>>>" +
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
                data: "NivelEducativo"
            },
            {
                data: "Profesion"
            },
            {
                data: "CentroEducativo"
            },
            {
                data: null,
                render: function (data) {
                    return "<button class='btn btn-primary btn-link' name='btnEliminar'><i class='fa fa-trash'></i> </button>"
                }
            }
        ]
    });
}


//Familiares
{
    $("#tablaParientesPorPersona").dataTable({
        "sDom": "<'dt-toolbar'<'col-xs-12 col-sm-6 hidden-xs'f><'col-sm-6 col-xs-12 hidden-xs'<'toolbar'>>>" +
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
                data: "Nombre"
            },
            {
                data: "Apellido"
            },
            {
                data: "Direccion"
            },
            {
                data: "Telefono"
            },
            {
                data: "Parentesco"
            },
            {
                data: null,
                render: function (data) {
                    return "<button class='btn btn-primary btn-link' name='btnEliminar'><i class='fa fa-trash'></i> </button>"
                }
            }
        ]
    });
}
//Antecedentes Laborales
{
    $("#tablaEmpleosPorPersona").dataTable({
        "sDom": "<'dt-toolbar'<'col-xs-12 col-sm-6 hidden-xs'f><'col-sm-6 col-xs-12 hidden-xs'<'toolbar'>>>" +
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
                data: null,
                render: function (data) {
                    return "<button class='btn btn-primary btn-link' name='btnEliminar'><i class='fa fa-trash'></i> </button>"
                }
            },
            {
                data: "Empresa"
            },
            {
                data: "Direccion"
            },
            {
                data: "Telefono"
            },
            {
                data: "TipoEmpresa"
            },
            {
                visible:false,
                data: "Puesto"
            },
            {
                data: "NombreJefe"
            },
            {
                data: null,
                render: function (data) {
                    return data.FechaIngreso;
                }
            },
            {
                data: null,
                render: function (data) {
                    return data.FechaEgreso;
                }
            },
            {
                data: "Motivo"
            },
            {
                data: "DescripcionDeActividades"
            },

        ]
    });
}
//Parientes Laborando
{
    $("#tablaConocidosPorPersona").dataTable({
        "sDom": "<'dt-toolbar'<'col-xs-12 col-sm-6 hidden-xs'f><'col-sm-6 col-xs-12 hidden-xs'<'toolbar'>>>" +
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
                data: "Nombre"
            },
            {
                data: "Parentesco"
            },
            {
                data: "IdParientesPorPersona",
                "visible": false,
            },
            {
                data: "IdPariente",
                "visible": false,
            },
            {
                data: "IdParentesco",
                "visible": false,
            },
            {
                data: null,
                render: function (data) {
                    return "<button class='btn btn-primary btn-link' name='btnEliminar'><i class='fa fa-trash'></i> </button>"
                }
            }

        ]
    });
}
//Referencia Laborales
{
    $("#tablaReferenciaPorPersona").dataTable({
        "sDom": "<'dt-toolbar'<'col-xs-12 col-sm-6 hidden-xs'f><'col-sm-6 col-xs-12 hidden-xs'<'toolbar'>>>" +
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
                data: "Nombre"
            },
            {
                data: "Apellido"
            },
            {
                data: "Telefono"
            },
            {
                data: "Direccion"
            },
            {
                data: null,
                render: function (data) {
                    return "<button class='btn btn-primary btn-link' name='btnEliminar'><i class='fa fa-trash'></i> </button>"
                }
            }
        ]
    });
}

//Idiomas
{
    $("#tablaIdiomasPorPersona").dataTable({
        "sDom": "<'dt-toolbar'<'col-xs-12 col-sm-6 hidden-xs'f><'col-sm-6 col-xs-12 hidden-xs'<'toolbar'>>>" +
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
                data: "Nombre"
            },

            {
                data: "IdIdioma",
                "visible": false,
            },
            {
                data: null,
                render: function (data) {
                    return "<button class='btn btn-primary btn-link' name='btnEliminar'><i class='fa fa-trash'></i> </button>"
                }
            }

        ]
    });
}