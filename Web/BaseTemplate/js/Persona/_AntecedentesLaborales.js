
$("#TelefonoAntecedentesLaborales").mask("9999-9999");

$("#FechaIngresoAntecedentes").datepicker({
    startDate: new Date,
    maxDate: new Date,
    dateFormat: 'dd/MM/yy',
    changeMonth: true,
    changeYear: true,
    prevText: '<i class="fa fa-chevron-left"></i>',
    nextText: '<i class="fa fa-chevron-right"></i>',
    onSelect: function (selectedDate) {
        $('#FechaEgresoAntecedentes').datepicker('option', 'minDate', selectedDate);
    }
});

$("#FechaEgresoAntecedentes").datepicker({
    startDate: new Date,
    maxDate: new Date,
    dateFormat: 'dd/MM/yy',
    changeMonth: true,
    changeYear: true,
    prevText: '<i class="fa fa-chevron-left"></i>',
    nextText: '<i class="fa fa-chevron-right"></i>',
    onSelect: function (selectedDate) {
        $('#FechaIngresoAntecedentes').datepicker('option', 'maxDate', selectedDate);
    }
});

$("#tablaEmpleosPorPersona tbody").on("click", "tr button[name=btnEditar]", function () {
    var table = new $.fn.dataTable.Api("#tablaEmpleosPorPersona");
    var row = $(this).closest("tr");
    var data = table.row(row).data();
    data.FechaIngreso = moment(data.FechaIngreso).format("YYYY-MM-DD");
    data.FechaEgreso = moment(data.FechaEgreso).format("YYYY-MM-DD");

    modelSeleccion.tabla = table;
    modelSeleccion.row = row;
    modelSeleccion.data = data;

    $.ajax({
        url: "/Persona/_EditAntecedentesLaborales",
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


$("#tablaEmpleosPorPersona tbody").on("click", "tr button[name=btnEliminar]", function () {
    var table = new $.fn.dataTable.Api("#tablaEmpleosPorPersona");
    var row = $(this).closest("tr");
    var data = table.row(row).data();
    if (data.IdAntecedentesPorPersona == 0) { table.row(row).remove().draw(false); return; }
    CambiarEstadoTransacciones("tablaEmpleosPorPersona", "CambiarEstadoAntecedentes", "Persona", data.IdAntecedentesPorPersona);
});

$("#addAntecedentesLaborales").on("click", function () {
    var $valid = $("#frmAntecedentesLaborales").valid();
    if (!$valid) return false;

  
    
    var obj = {
        IdAntecedentesPorPersona:0,
        Empresa: $("#EmpresaAntecedentes").val(),
        Telefono: $("#TelefonoAntecedentesLaborales").val(),
        IdTipoEmpresa: $("#TipoEmpresaAntecedentes").val(),
        TipoEmpresa: $("#TipoEmpresaAntecedentes option:selected").text(),
        Direccion: $("#DireccionAntecedentes").val(),
        IdMotivo: $("#MotivoAntecedentes").val(),
        Motivo: $("#MotivoAntecedentes option:selected").text(),
        IdPuesto: $("#PuestoAntecedentes").val(),
        Puesto: $("#PuestoAntecedentes option:selected").text(),
        NombreJefe: $("#NombreJefeAntecedentes").val(),
        FechaEgreso: $("#FechaEgresoAntecedentes").val(),
        FechaIngreso: $("#FechaIngresoAntecedentes").val(),
        DescripcionDeActividades: $("#DescripcionActividadesAntecedentes").val()
    };
    var table = new $.fn.dataTable.Api("#tablaEmpleosPorPersona");
    if (table.rows().data().toArray().some(x => x.Empresa == obj.Empresa && x.Telefono == obj.Telefono)) {
        ShowboxError("Antecedente Laboral ya Existente", "Antecedentes Laborales");
        return false;
    }

    table.row.add(obj).draw(false);
    $("#frmAntecedentesLaborales")[0].reset();
    $("#MotivoAntecedentes").val("").trigger("change");
    $("#PuestoAntecedentes").val("").trigger("change");
    $("#TipoEmpresaAntecedentes").val("").trigger("change");

});


$validatorAntecedentesLaborales = $("#frmAntecedentesLaborales").validate({
    ignore: [],
    rules: {
        EmpresaAntecedentes: {
            required: true
        },
        TelefonoAntecedentesLaborales: {
            required: true
        },
        TipoEmpresaAntecedentes: {
            required: true
        },
        PuestoAntecedentes: {
            required:true
        },
        DireccionAntecedentes: {
            required: true
        },
        MotivoAntecedentes: {
            required: true
        },
        NombreJefeAntecedentes: {
            required: true
        },
        FechaIngresoAntecedentes: {
            required: true,
            date: true
        },
        FechaEgresoAntecedentes: {
            required: true,
            date: true
        },
        DescripcionActividadesAntecedentes: {
            required: true
        }
    },
    messages: {
        EmpresaAntecedentes: { required: "Campo es obligatorio." },
        TelefonoAntecedentesLaborales: { required: "Campo es obligatorio." },
        TipoEmpresaAntecedentes: { required: "Campo es obligatorio." },
        DireccionAntecedentes: { required: "Campo es obligatorio." },
        MotivoAntecedentes: { required: "Campo es obligatorio." },
        NombreJefeAntecedentes: { required: "Campo es obligatorio." },
        FechaIngresoAntecedentes: { required: "Campo es obligatorio." },
        FechaEgresoAntecedentes: { required: "Campo es obligatorio." },
        DescripcionActividadesAntecedentes: { required: "Campo es obligatorio." },
        PuestoAntecedentes: { required: "Campo es obligatorio." }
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