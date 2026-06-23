
$("#addPariente").on("click", function () {
    var $valid = $("#frmParientes").valid();
    if (!$valid) return false;
  
    var obj = {
        IdParientesPorPersona: 0,
        IdPariente: $("#ParientePersona").val(),
        Nombre: $("#ParientePersona option:selected").text(),
        Parentesco: $("#ParentescoPersona option:selected").text(),
        IdParentesco: $("#ParentescoPersona").val()
    };

    var table = new $.fn.dataTable.Api("#tablaConocidosPorPersona");
    if (table.rows().data().toArray().some(x => x.IdPariente == obj.IdPariente)) {
        ShowboxError("Pariente ya Existente", "Pariente Lab.");
        return false;
    }
    table.row.add(obj).draw(false);
    $("#frmParientes")[0].reset();
    $("#ParientePersona").val("").trigger("change");
    $("#ParentescoPersona").val("").trigger("change");


});

$("#tablaConocidosPorPersona tbody").on("click", "tr button[name=btnEditar]", function () {
    var table = new $.fn.dataTable.Api("#tablaConocidosPorPersona");
    var row = $(this).closest("tr");
    var data = table.row(row).data();

    modelSeleccion.tabla = table;
    modelSeleccion.row = row;
    modelSeleccion.data = data;

    $.ajax({
        url: "/Persona/_EditParientes",
        method: "Post",
        data: { model: data },
        success: function (response) {
            $("#Modal").modal().show();
            $("#BodyModal").html(response);
        },
        error: function () {
           
        }
    });
});

$("#tablaConocidosPorPersona tbody").on("click", "tr button[name=btnEliminar]", function () {
    var table = new $.fn.dataTable.Api("#tablaConocidosPorPersona");
    var row = $(this).closest("tr");
    var data = table.row(row).data();
    if (data.IdParientesPorPersona == 0) { table.row(row).remove().draw(false); return; }
    CambiarEstadoTransacciones("tablaConocidosPorPersona", "CambiarEstadoParientes", "Persona", data.IdParientesPorPersona);
});


$validatorFrmParientes = $("#frmParientes").validate({
    ignore: [],
    rules: {
        ParientePersona: {
            required: true
        },
        ParentescoPersona: {
            required: true
        }
    },
    messages: {
        ParientePersona: { required: "Campo es obligatorio." },
        ParentescoPersona: { required: "Campo es obligatorio." }
    },
    highlight: function (element) {
        $(element).closest('.form-group').removeClass('has-success').addClass('has-error');
    },
    unhighlight: function (element) {
        $(element).closest('.form-group').removeClass('has-error').addClass('has-success');
    },
    errorElement: 'span',
    errorClass: 'help-block',
    errorPlacement: function (error, element) {
        error.insertAfter(element.parent());
    }
});