
$("#TelefonoReferencia").mask("9999-9999");

$("#tablaReferenciaPorPersona tbody").on("click", "tr button[name=btnEliminar]", function () {
    var table = new $.fn.dataTable.Api("#tablaReferenciaPorPersona");
    var row = $(this).closest("tr");
    var data = table.row(row).data();
    if (data.IdReferenciasLaboralesPorPersona == 0) { table.row(row).remove().draw(false); return; }
    CambiarEstadoTransacciones("tablaReferenciaPorPersona", "CambiarEstadoReferencias", "Persona", data.IdReferenciasLaboralesPorPersona);
});

$("#addReferenciaLaborales").on("click", function () {
    var $valid = $("#frmReferenciasPersonales").valid();
    if (!$valid) return false;
  
    var obj = {
        IdReferenciasLaboralesPorPersona:0,
        Nombre: $("#NombreReferencia").val(),
        Apellido: $("#ApellidoReferencia").val(),
        Telefono: $("#TelefonoReferencia").val(),
        Direccion: $("#DireccionReferencia").val()
    };

    var table = new $.fn.dataTable.Api("#tablaReferenciaPorPersona");
    if (table.rows().data().toArray().some(x => x.Telefono == obj.Telefono)) {
        ShowboxError("Referencia ya Existente", "Referencia");
        return false;
    }
    table.row.add(obj).draw(false);
    $("#frmReferenciasPersonales")[0].reset();

});


$("#tablaReferenciaPorPersona tbody").on("click", "tr button[name=btnEditar]", function () {
    var table = new $.fn.dataTable.Api("#tablaReferenciaPorPersona");
    var row = $(this).closest("tr");
    var data = table.row(row).data();

    modelSeleccion.tabla = table;
    modelSeleccion.row = row;
    modelSeleccion.data = data;

    $.ajax({
        url: "/Persona/_EditReferencias",
        method: "Post",
        data: { model: data },
        beforeSend: function () {
            LoadWaitNotification();
        },
        success: function (response) {
            $("#Modal").modal().show();
            $("#BodyModal").html(response);
        },
        complete: function () {
            UnloadWaitNotification();
        }
    });
});


$validatorReferenciaPersonales = $("#frmReferenciasPersonales").validate({
    rules: {
        NombreReferencia: {
            required: true
        },
        ApellidoReferencia: {
            required: true
        },
        TelefonoReferencia: {
            required: true
        },
        DireccionReferencia: {
            required: true
        }
    },
    messages: {
        NombreReferencia: { required: "Campo es obligatorio." },
        ApellidoReferencia: { required: "Campo es obligatorio." },
        TelefonoReferencia: { required: "Campo es obligatorio." },
        DireccionReferencia: { required: "Campo es obligatorio." }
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

