


$validatorFrmPerfilLaboral = $("#frmPerfilLaboral").validate({
    ignore: [],
    rules: {
        IdPuesto: {
            required: true
        },
        IdCompania: {
            required: true
        },
        IdTipoPanilla: {
            required: true
        },
        IdTurno: {
            required: true
        },
        IdTipoContrato: {
            required: true
        },
        SalarioBase: {
            required: true,
            min: 1
        },
        CodigoEmpleado: {
            required: true
        },
    },
    messages: {
        CodigoEmpleado: { required: "Campo es obligatorio, dejar en 0 si no tiene el codigo" },
        IdPuesto: { required: "Campo es obligatorio." },
        IdCompania: { required: "Campo es obligatorio." },
        IdTipoPanilla: { required: "Campo es obligatorio." },
        IdTurno: { required: "Campo es obligatorio." },
        IdTipoContrato: { required: "Campo es obligatorio." },
        FechaContratacionInicial: { required: "Campo es obligatorio." }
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
        $(element).closest('.form-group').find(".field-validation-valid").html(error);
    }
});

$validatorFrmPersonas = $("#frmPersonas").validate({
    ignore: [],
    rules: {
        Nombre: {
            required: true
        },
        Apellido: {
            required: true
        },
        FechaNacimiento: {
            required: true,
            date: true
        },
        IdNacionalidad: {
            required: true
        },
        NumeroIdentidad: {
            required: true
        },
        Direccion: {
            required: true
        },
        TelefonoMovil: {
            required: true
        },

        IdGenero: {
            required: true
        },
        IdEstadoCivil: {
            required: true
        },
        SalarioBase: {
            required: true,
            min: 1
        },

    },
    messages: {
        Nombre: { required: "Campo es obligatorio." },
        Apellido: { required: "Campo es obligatorio." },
        FechaNacimiento: { required: "Campo es obligatorio.", date: "Campo debe ser fecha." },
        IdNacionalidad: { required: "Campo es obligatorio." },
        NumeroIdentidad: { required: "Campo es obligatorio." },
        IdGenero: { required: "Campo es obligatorio." },
        IdEstadoCivil: { required: "Campo es obligatorio." },
        TelefonoMovil: { required: "Campo es obligatorio." },
        Direccion: { required: "Campo es obligatorio." },
        SalarioBase: { required: "Campo es obligatorio." },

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
        $(element).closest('.form-group').find(".field-validation-valid").html(error);
    }
});




function GetFormData() {

    tablaNiveles = new $.fn.dataTable.Api("#tablaNivelEducativo");
    tablaFamiliares = new $.fn.dataTable.Api("#tablaParientesPorPersona");
    tablaAntecedentes = new $.fn.dataTable.Api("#tablaEmpleosPorPersona");
    tablaParientes = new $.fn.dataTable.Api("#tablaConocidosPorPersona");
    tablaReferencias = new $.fn.dataTable.Api("#tablaReferenciaPorPersona");
    tablaDeducciones = new $.fn.dataTable.Api("#tablaDeducciones");
    tablaIngresos = new $.fn.dataTable.Api("#tablaIngresos");
    tablaDocumentos = new $.fn.dataTable.Api("#tablaDocumentos");
    tablaIdiomas = new $.fn.dataTable.Api("#tablaIdiomasPorPersona");

    var formData = new FormData();
    formData.append("IdTipoPersona", $("#IdTipoPersona").val());
    formData.append("IdCompania", $("#IdCompania").val());
    formData.append("Nombre", $("#Nombre").val());
    formData.append("Apellido", $("#Apellido").val());
    formData.append("NumeroIdentidad", $("#NumeroIdentidad").val());
    formData.append("Direccion", $("#Direccion").val());
    formData.append("TelefonoMovil", $("#TelefonoMovil").val());
    formData.append("TelefonoFijo", $("#TelefonoFijo").val());
    formData.append("FechaNacimiento", $("#FechaNacimiento").val());
    formData.append("Fotografia", document.getElementById("Fotografia").files[0]);
    formData.append("PoseeVehiculo", $("#PoseeVehiculo").val());
    formData.append("IdGenero", $("#IdGenero").val());
    formData.append("IdEstadoCivil", $("#IdEstadoCivil").val());
    formData.append("EstadoContrato", $("#EstadoContrato").val());

    formData.append("CodigoEmpleado", $("#CodigoEmpleado").val());
    formData.append("IdPuesto", $("#IdPuesto").val());
    formData.append("SalarioBase", $("#SalarioBase").val());
    formData.append("IdNacionalidad", $("#IdNacionalidad").val());
    formData.append("IdTurno", $("#IdTurno").val());
    formData.append("IdTipoContrato", $("#IdTipoContrato").val());
    formData.append("IdTipoPanilla", $("#IdTipoPanilla").val());
    formData.append("FechaContratacionInicial", $("#FechaContratacionInicial").val());
    formData.append("FechaContratacionFinal", $("#FechaContratacionFinal").val());
    formData.append("Enfermedades[TipoSangre]", $("#TipoSangre").val() == null ? "" : $("#TipoSangre").val());
    formData.append("Enfermedades[PadeceAlergia]", $("#PadeceAlergia").prop("checked"));
    formData.append("Enfermedades[Alergia]", $("#Alergia").val());
    formData.append("Enfermedades[PadeceEnfermedad]", $("#PadeceEnfermedad").prop("checked"));
    formData.append("Enfermedades[Enfermedad]", $("#Enfermedad").val());
    formData.append("ContactoEmergencia", $("#ContactoEmergencia").val());
    formData.append("ParentezcoEmergencia", $("#ParentezcoEmergencia").val());
    formData.append("TelefonoEmergencia", $("#TelefonoEmergencia").val());
   
    formData.append("CorreoElectronicoPersonal", $("#CorreoElectronicoPersonal").val());
    formData.append("CorreoElectronicoLaboral", $("#CorreoElectronicoLaboral").val());
    
    

    tablaDeducciones.rows().every(function (idx, dt) {
        formData.append("Deducciones[" + idx + "][IdDeduccionesPorPersona]", 0);
        formData.append("Deducciones[" + idx + "][IdDeduccion]", this.data().IdDeduccion);
        formData.append("Deducciones[" + idx + "][Descripcion]", this.data().Descripcion);
        formData.append("Deducciones[" + idx + "][Leyenda]", this.data().Leyenda);
        formData.append("Deducciones[" + idx + "][EsAcumulativo]", this.data().EsAcumulativo);
    });
    tablaIngresos.rows().every(function (idx, dt) {
        formData.append("Ingresos[" + idx + "][IdIngresosPorPersona]", 0);
        formData.append("Ingresos[" + idx + "][IdIngreso]", this.data().IdIngreso);
        formData.append("Ingresos[" + idx + "][Descripcion]", this.data().Descripcion);
        formData.append("Ingresos[" + idx + "][Leyenda]", this.data().Leyenda);
    });
    tablaNiveles.rows().every(function (idx, dt) {
        formData.append("NivelesEducativosPorPersona[" + idx + "][IdNivelEducativoPorPersona]", 0);
        formData.append("NivelesEducativosPorPersona[" + idx + "][IdNivelEducativo]", this.data().IdNivelEducativo);
        formData.append("NivelesEducativosPorPersona[" + idx + "][IdProfesion]", this.data().IdProfesion);
        formData.append("NivelesEducativosPorPersona[" + idx + "][NivelEducativo]", this.data().NivelEducativo);
        formData.append("NivelesEducativosPorPersona[" + idx + "][Profesion]", this.data().Profesion);
        formData.append("NivelesEducativosPorPersona[" + idx + "][IdCentroEducativo]", this.data().IdCentroEducativo);
        formData.append("NivelesEducativosPorPersona[" + idx + "][CentroEducativo]", this.data().CentroEducativo);
    });
    tablaFamiliares.rows().every(function (idx, dt) {
        formData.append("FamiliaresPorPersona[" + idx + "][IdFamiliaresPorPersona]", 0);
        formData.append("FamiliaresPorPersona[" + idx + "][Nombre]", this.data().Nombre);
        formData.append("FamiliaresPorPersona[" + idx + "][Apellido]", this.data().Apellido);
        formData.append("FamiliaresPorPersona[" + idx + "][Telefono]", this.data().Telefono);
        formData.append("FamiliaresPorPersona[" + idx + "][Direccion]", this.data().Direccion == null || this.data().Direccion == "" ? " " : this.data().Direccion);
        formData.append("FamiliaresPorPersona[" + idx + "][IdParentesco]", this.data().IdParentesco);
        formData.append("FamiliaresPorPersona[" + idx + "][Parentesco]", this.data().Parentesco);
    });
    tablaAntecedentes.rows().every(function (idx, dt) {
        formData.append("AntecedentesPorPersona[" + idx + "][IdAntecedentesPorPersona]", 0);
        formData.append("AntecedentesPorPersona[" + idx + "][Empresa]", this.data().Empresa);
        formData.append("AntecedentesPorPersona[" + idx + "][Telefeno]", this.data().Telefono);
        formData.append("AntecedentesPorPersona[" + idx + "][IdTipoEmpresa]", this.data().IdTipoEmpresa);
        formData.append("AntecedentesPorPersona[" + idx + "][TipoEmpresa]", this.data().TipoEmpresa);
        formData.append("AntecedentesPorPersona[" + idx + "][Direccion]", this.data().Direccion);
        formData.append("AntecedentesPorPersona[" + idx + "][IdMotivo]", this.data().IdMotivo);
        formData.append("AntecedentesPorPersona[" + idx + "][Motivo]", this.data().Motivo);
        formData.append("AntecedentesPorPersona[" + idx + "][IdPuesto]", this.data().IdPuesto);
        formData.append("AntecedentesPorPersona[" + idx + "][Puesto]", this.data().Puesto);
        formData.append("AntecedentesPorPersona[" + idx + "][NombreJefe]", this.data().NombreJefe);
        formData.append("AntecedentesPorPersona[" + idx + "][FechaIngreso]", moment(this.data().FechaIngreso).format());
        formData.append("AntecedentesPorPersona[" + idx + "][FechaEgreso]", moment(this.data().FechaEgreso).format());
        formData.append("AntecedentesPorPersona[" + idx + "][DescripcionDeActividades]", this.data().DescripcionDeActividades);
    });
    tablaParientes.rows().every(function (idx, dt) {
        formData.append("ParientesPorPersona[" + idx + "][IdParientesPorPersona]", 0);
        formData.append("ParientesPorPersona[" + idx + "][IdPariente]", this.data().IdPariente);
        formData.append("ParientesPorPersona[" + idx + "][Nombre]", this.data().Nombre);
        formData.append("ParientesPorPersona[" + idx + "][IdParentesco]", this.data().IdParentesco);
        formData.append("ParientesPorPersona[" + idx + "][Parentesco]", this.data().Parentesco);
    });
    tablaReferencias.rows().every(function (idx, dt) {
        formData.append("ReferenciasLaboralesPorPersona[" + idx + "][IdReferenciasLaboralesPorPersona]", 0);
        formData.append("ReferenciasLaboralesPorPersona[" + idx + "][Nombre]", this.data().Nombre);
        formData.append("ReferenciasLaboralesPorPersona[" + idx + "][Apellido]", this.data().Apellido);
        formData.append("ReferenciasLaboralesPorPersona[" + idx + "][Telefono]", this.data().Telefono);
        formData.append("ReferenciasLaboralesPorPersona[" + idx + "][Direccion]", this.data().Direccion);
    });

    tablaDocumentos.rows().every(function (idx, dt) {
        var inputFileId = $($(this.node()).find("input[data-file]")[0]).attr("id");
        formData.append("Documentos[" + idx + "][IdDocumentosPorPersona]", 0);
        formData.append("Documentos[" + idx + "][IdDocumento]", this.data().IdDocumento);
        formData.append("Documentos[" + idx + "][Descripcion]", this.data().Descripcion);
        formData.append("Documentos[" + idx + "][DocumentoAdjunto]", document.getElementById(inputFileId).files[0]);
    });

    tablaIdiomas.rows().every(function (idx, dt) {
        formData.append("IdiomasPorPersona[" + idx + "][IdIdiomaPorPersona]", this.data().IdIdiomaPorPersona);
        formData.append("IdiomasPorPersona[" + idx + "][IdIdioma]", this.data().IdIdioma);
        formData.append("IdiomasPorPersona[" + idx + "][Nombre]", this.data().Nombre);

    });

    return formData;

}

