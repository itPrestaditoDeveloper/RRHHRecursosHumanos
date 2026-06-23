$("#addIdioma").on("click", function () {
    var $valid = $("#frmIdiomas").valid();
    if (!$valid) return false;

    var table = new $.fn.dataTable.Api("#tablaIdiomasPorPersona");
    var obj = {
        IdIdiomaPorPersona: 0,
        IdIdioma: $("#IdiomasPersona").val(),
        Nombre: $("#IdiomasPersona option:selected").text()
    };
    if (table.rows().data().toArray().some(x => x.IdIdioma == obj.IdIdioma)) {
        ShowboxError("Registro ya Existente", "Idioma");
        return false;
    }

    table.row.add(obj).draw(false);
    $("#frmIdiomas")[0].reset();
    $("#IdiomasPersona").val("").trigger("change");

    
});

$("#tablaIdiomasPorPersona tbody").on("click", "tr button[name=btnEliminar]", function () {
    var table = new $.fn.dataTable.Api("#tablaIdiomasPorPersona");
    var row = $(this).closest("tr");
    var data = table.row(row).data();
    if (data.IdIdiomaPorPersona == 0) { table.row(row).remove().draw(false); return; }
    CambiarEstadoTransacciones("tablaIdiomasPorPersona", "CambiarEstadoIdiomas", "Persona", data.IdIdiomaPorPersona);
});


$validatorFrmIdiomas = $("#frmIdiomas").validate({
    ignore: [],
    rules: {
        IdiomasPersona: {
            required: true
        },
    },
    messages: {
        IdiomasPersona: { required: "Campo es obligatorio." },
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