
$("#TelefonoFamiliar").mask("9999-9999");

$("#addFamiliar").on("click", function () {
    var $valid = $("#frmFamiliares").valid();
    if (!$valid) return;
    $validatorFrmFamiliares.focusInvalid();
   
    var obj = {
        IdFamiliaresPorPersona: 0,
        Nombre: $("#NombreFamiliar").val(),
        Apellido: $("#ApellidoFamiliar").val(),
        Direccion: $("#DireccionFamiliar").val(),
        Telefono: $("#TelefonoFamiliar").val(),
        Parentesco: $("#ParentesoFamiliar option:selected").text(),
        IdParentesco: $("#ParentesoFamiliar").val(),
    };
    var table = new $.fn.dataTable.Api("#tablaParientesPorPersona");
    if (table.rows().data().toArray().some(x => x.Nombre == obj.Nombre && x.Apellido == obj.Apellido && x.IdParentesco == obj.IdParentesco)) { 
        ShowboxError("Familiar ya Existente", "Familiar");
        return false;
    }

    table.row.add(obj).draw(false);
    $("#frmFamiliares")[0].reset();
    $("#ParentesoFamiliar").val("").trigger("change");



});

$("#tablaParientesPorPersona tbody").on("click", "tr button[name=btnEliminar]", function () {
    var table = new $.fn.dataTable.Api("#tablaParientesPorPersona");
    var row = $(this).closest("tr");
    var data = table.row(row).data();
    if (data.IdFamiliaresPorPersona == 0) { table.row(row).remove().draw(false); return; }
    CambiarEstadoTransacciones("tablaParientesPorPersona", "CambiarEstadoFamiliares", "Persona", data.IdFamiliaresPorPersona);
});

$("#tablaParientesPorPersona tbody").on("click", "tr button[name=btnEditar]", function () {
    var table = new $.fn.dataTable.Api("#tablaParientesPorPersona");
    var row = $(this).closest("tr");
    var data = table.row(row).data();

    modelSeleccion.tabla = table;
    modelSeleccion.row = row;
    modelSeleccion.data = data;

    $.ajax({
        url: "/Persona/_EditFamiliares",
        type: "POST",
        cache: false,
        data: { model: data },
        success: function (response) {
            $("#Modal").modal().show();
            $("#BodyModal").html(response);
        },
        error: function () {

        }
    });
});


$validatorFrmFamiliares = $("#frmFamiliares").validate({
    ignore: [],
    rules: {
        NombreFamiliar: {
            required: true
        },
        ApellidoFamiliar: {
            required: true
        },
        TelefonoFamiliar: {
            required: true
        },
        ParentesoFamiliar: {
            required: true
        }
    },
    messages: {
        NombreFamiliar: { required: "Campo es obligatorio." },
        ApellidoFamiliar: { required: "Campo es obligatorio." },
        TelefonoFamiliar: { required: "Campo es obligatorio." },
        ParentesoFamiliar: { required: "Campo es obligatorio." },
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