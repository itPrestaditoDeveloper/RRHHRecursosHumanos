$("#NivelEducativo").on("change", function () {
    $.ajax({
        url: "/Persona/GetProfesionesByIdNivelEducativo",
        type: 'GET',
        data: { id: $("#NivelEducativo").val() },
        cache: false,
        success: function (data) {
            $("#Profesion").val("").trigger("change");
            $("#Profesion").html('').select2({ data: data.ListaProfesiones });

            $("#CentroEducativo").val("").trigger("change");
            $("#CentroEducativo").html('').select2({ data: data.ListaCentros });


        }, error: function () {
          
        }
    });
});


$("#addNivelEducativo").on("click", function () {
    var $valid = $("#frmNivelEducativo").valid();
    if (!$valid) return false;
    var table = new $.fn.dataTable.Api("#tablaNivelEducativo");
 
    var obj = {
        IdNivelEducativoPorPersona: 0,
        IdNivelEducativo: $("#NivelEducativo").val(),
        NivelEducativo: $("#NivelEducativo option:selected").text(),
        IdProfesion: $("#Profesion").val(),
        Profesion: $("#Profesion option:selected").text(),
        IdCentroEducativo: $("#CentroEducativo").val(),
        CentroEducativo: $("#CentroEducativo option:selected").text()
    };

    if (table.rows().data().toArray().some(x => x.IdNivelEducativo == obj.IdNivelEducativo && x.IdProfesion == obj.IdProfesion && x.IdCentroEducativo == obj.IdCentroEducativo  )) {
        ShowboxError("Registro ya Existente","Nivel Educativo");
        return false;
    }


    table.row.add(obj).draw(false);
    $("#frmNivelEducativo")[0].reset();
    $("#NivelEducativo").val("").trigger("change");
    $("#Profesion").val("").trigger("change");
    $("#CentroEducativo").val("").trigger("change");
    
});


$("#tablaNivelEducativo tbody").on("click", "tr button[name=btnEliminar]", function () {
    var table = new $.fn.dataTable.Api("#tablaNivelEducativo");
    var row = $(this).closest("tr");
    var data = table.row(row).data();
    if (data.IdNivelEducativoPorPersona == 0) { table.row(row).remove().draw(false); return; }
    CambiarEstadoTransacciones("tablaNivelEducativo", "CambiarEstadoNivelEducativo", "Persona", data.IdNivelEducativoPorPersona);
});

$("#tablaNivelEducativo tbody").on("click", "tr button[name=btnEditar]", function () {
    var table = new $.fn.dataTable.Api("#tablaNivelEducativo");
    var row = $(this).closest("tr");
    var data = table.row(row).data();

    modelSeleccion.tabla = table;
    modelSeleccion.row = row;
    modelSeleccion.data = data;

    $.ajax({
        url: "/Persona/_EditNivelEducativo",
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


$validatorFrmNivelEducativo = $("#frmNivelEducativo").validate({
    ignore:[],
    rules: {
        NivelEducativo: {
            required: true
        },
        Profesion: {
            required: true
        },
        CentroEducativo: {
            required: true
        }
    },
    messages: {
        NivelEducativo: { required: "Campo es obligatorio." },
        Profesion: { required: "Campo es obligatorio." },
        CentroEducativo: { required: "Campo es obligatorio." }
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




