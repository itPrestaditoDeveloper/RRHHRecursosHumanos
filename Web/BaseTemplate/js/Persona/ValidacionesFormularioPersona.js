$("select").select2();
$("#IdPuesto").css("display", "none");
$("#NumeroIdentidad").mask("9999-9999-99999");
$("#TelefonoFijo").mask("9999-9999");
$("#TelefonoMovil").mask("9999-9999");
$("#TelefonoEmergencia").mask("9999-9999");


$("#FechaNacimiento").datepicker({
    dateFormat: 'dd/MM/yy',
    changeMonth: true,
    changeYear: true,
    prevText: '<i class="fa fa-chevron-left"></i>',
    nextText: '<i class="fa fa-chevron-right"></i>',
    yearRange: '1950:2018',
    maxDate: new Date
});

$('#FechaContratacionInicial').datepicker({
    dateFormat: 'dd/MM/yy',
    changeMonth: true,
    changeYear: true,
    prevText: '<i class="fa fa-chevron-left"></i>',
    nextText: '<i class="fa fa-chevron-right"></i>',
    onSelect: function (selectedDate) {
        $('#FechaContratacionFinal').datepicker('option', 'minDate', selectedDate);
    }
});

$('#FechaContratacionFinal').datepicker({
    dateFormat: 'dd/MM/yy',
    changeMonth: true,
    prevText: '<i class="fa fa-chevron-left"></i>',
    nextText: '<i class="fa fa-chevron-right"></i>',
    onSelect: function (selectedDate) {
        $('#FechaContratacionInicial').datepicker('option', 'maxDate', selectedDate);
    }
});


$("#IdNacionalidad").on("change", function () {
    $.ajax({
        url: "/Persona/GetNacionalidad",
        type: 'GET',
        data: { id: $("#IdNacionalidad").val() },
        cache: false,
        success: function (data) {
            $("#NumeroIdentidad").mask(data.FormatoIdentidad);
        }, error: function () {
           
        }
    });
});

$('#IdTipoContrato').on('select2:select', function (e) {
    var data = e.params.data;
    if (data.id == '') {
        $("#ContainerFechaContratacionFinal").hide();
    } else {
        EsContratoPermanente(data.id);
    }
});

function EsContratoPermanente(Id) {
    $.ajax({
        url: "/Base/EsContratoPermanente",
        method: "get",
        data: { id: Id },
        success: function (resp) {
            if (resp) {
                $("#ContainerFechaContratacionFinal").hide();
            } else {
                $("#ContainerFechaContratacionFinal").show();
            }
        }
    });
}

function readURL(input) {
    if (input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            $('#preViewImg').attr('src', e.target.result);
        }
        reader.readAsDataURL(input.files[0]);
    }
}

$("#Fotografia").on("change", function () {
    readURL(this);
});



function CambiarEstadoTransacciones(table, action, controller, key) {

    $.SmartMessageBox({
        title: "Eliminar Registro",
        content: "Esta Seguro De eliminar este registro?",
        buttons: '[No][Yes]'
    }, function (ButtonPressed) {
        if (ButtonPressed === "Yes") {
            $.ajax({
                url: "/" + controller + "/" + action,
                type: "GET",
                cache: false,
                data: { id: key },
                beforeSend: function () {
                    LoadWaitNotification();
                },
                success: function (response) {
                    if (response.Success) {
                        ShowboxSuccess(response.Message, response.Title);
                        new $.fn.dataTable.Api("#" + table).ajax.reload();
                    } else {
                        ShowboxError(response.Message, response.Title);
                    }
                },
                complete: function () {
                    UnloadWaitNotification();
                }
            });
        }
        if (ButtonPressed === "No") {
        }
    });
}


var modelSeleccion = { /*tablaNivelEducativo,tablaParientesPorPersona,tablaEmpleosPorPersona,tablaConocidosPorPersona,tablaReferenciaPorPersona*/
    tabla: null,
    row: null,
    data: null,
    draw: function () {
        this.tabla.row(this.row).data(this.data).draw(false);
    }
}

//function validateFileType(input) {
//    var fileName = document.getElementById("fileName").value;
//    var idxDot = fileName.lastIndexOf(".") + 1;
//    var extFile = fileName.substr(idxDot, fileName.length).toLowerCase();
//    if (extFile == "jpg" || extFile == "jpeg" || extFile == "png") {
//        input.parentNode.nextSibling.value = this.value
//    } else {
//        ShowboxError("No se permite otro tipo de archivo");
//    }
//}