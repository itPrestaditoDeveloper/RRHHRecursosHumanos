///GLOBAL
var IdSelectActual;
function VerModalCrearParaSelect(ActionName, IdSelect) {

    $.ajax({
        url: '/Mantenimientos/'+ActionName,
        type: 'GET',
        cache: false,
        success: function (data) {
            IdSelectActual = IdSelect;
            ShowModal("Crear Nuevo", data);
        }
    });
}

function VerPerfilPersona(id) {
    $.ajax({
        url: "/Persona/Informacion",
        type: 'GET',
        cache: false,
        data: { id: id },
        success: function (data) {
            ShowModalBig("Informacion del Empleado", data);

        }
    });
}

function VerNotificacion(id) {

    $.ajax({
        url: "/Notificaciones/VerInfoNotificacion",
        type: 'GET',
        cache: false,
        data: { idNotificacion: id },
        success: function (data) {
            $("#MyModalBodyNotificacion").html(data);
            $("#MyModalNotificacion").modal("show");
            ActualizarCantidadNotificacionesPendientes();
            $("#Noti-" + id).removeClass("unread");
        }
    });
}


function ActualizarCantidadNotificacionesPendientes() {

    $.ajax({
        url: "/Notificaciones/VerCantidadNotificacionesSinLeer",
        type: "GET",
        global: false,
        success: function (partialView) {
            
            $('#activity >.badge').addClass("bg-color-red");
            $('#activity >.badge').text(partialView); 
        }

    });
}


function ActualizarNotificaciones() {

    $.ajax({
        url: "/Notificaciones/VerNotificacionesEnHeader",
        type: 'GET',
        global: false,
        beforeSend: function () {
            var data = '<center><div style= "margin-bottom:100px;" ></div><div style="color: #64d6e2" class="la-ball-atom"><div></div><div></div><div></div><div></div></div></center >';
            $("#ContenidoNotificaciones").html(data);
        },
        success: function (data) {
            $("#ContenidoNotificaciones").html(data);
        },
        complete: function () {

        }
    });
}



//BOTON ACCIONES EN DATATABLE//////////////////////////////////////

$(document).on("click", "tr a[data-toggle=dropdown],tr button[data-toggle=dropdown]", function () {
    var row = $(this).closest("tr");
    var ulHeight = $(this).closest("div").find("ul").height();
    $(row).css("height", ulHeight + $(this).height() + $(row).height());
    $(row).css("background-color", "#e7fce0");
});

$(document).on('hide.bs.dropdown', "tr", function () {
    var row = $(this).closest("tr");
    $(row).removeAttr("style");
});


//boton notificaciones
//$(document).on("click", "#activityNotification", function () {
//    var $this = $(this);

//    if ($this.find('.badge').hasClass('bg-color-red')) {
//        $this.find('.badge').removeClassPrefix('bg-color-');
//        //$this.find('.badge').text(0);
//        }

//    if (!$this.next('.ajax-dropdown').is(':visible')) {
//        $this.next('.ajax-dropdown').fadeIn(150);
//        $this.addClass('active');
//    } else {
//        $this.next('.ajax-dropdown').fadeOut(150);
//        $this.removeClass('active');
//    }
//});



//MODALS////////////////////////////////////////////////////////

function ShowModal(Title, data) {
    $("#MyModalTitle").html(Title);
    $("#MyModalBody").html(data);
    $("#MyModal").modal("show");

}

function ShowModalBig(Title, data) {
    $("#MyModalTitleBig").html(Title);
    $("#MyModalBodyBig").html(data);
    $("#MyModalBig").modal("show");

}

function ShowModalLG(Title, data) {
    $("#MyModalTitleLG").html(Title);
    $("#MyModalBodyLG").html(data);
    $("#MyModalLG").modal("show");

}

function ExpandirModal(boton) {
    $("#MyModalSize").toggleClass("modal-dialog");
}

function CerrarModal() {
    $("#MyModal").modal("hide");
    $("#MyModalLG").modal("hide");
    $("#MyModalBig").modal("hide");
    $("#MyModalBody").empty();
    $("#MyModalBodyLG").empty();
    $("#MyModalBodyBig").empty();

}


///////////////////////////////////////////////////////////////


$('form').on('keyup keypress', function (e) {
    var keyCode = e.keyCode || e.which;
    if (keyCode === 13) {
        e.preventDefault();
        return false;
    }
});


function str2bool(strvalue) {
    return (strvalue && typeof strvalue === 'string') ? (strvalue.toLowerCase() === 'true') : (strvalue === true);
}

function ConvertirDecimal(valor) {
    return accounting.formatNumber(valor, 2);//  valor.toFixed(2).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
}


function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 31 && (charCode < 48 || charCode > 57)) return false;
    return true;
}




///LOADING ////////////////////////////////////////////////////////////////////////////////////////////////////
function LoadWaitNotification() {
    $("#modalWaitingTime").modal({ backdrop: 'static', keyboard: false }, "show");
    $('#statusID').fadeIn();
}

function UnloadWaitNotification() {
    $("#modalWaitingTime").modal("hide");
    $('#statusID').hide();
}

$(document).bind("ajaxSend", function () {
    LoadWaitNotification();

}).bind("ajaxComplete", function () {
    UnloadWaitNotification();
    });


$(document).ajaxSend(function () {
    LoadWaitNotification();
});

$(document).ajaxComplete(function () {
    UnloadWaitNotification();
});

window.onbeforeunload = function () {
    LoadWaitNotification();
};

window.onload = function () {
    UnloadWaitNotification();
};

//PASSWORD
//////////////////////////////////////////////////////////////////////////
function ShowForgotPassword() {
    $.ajax({
        url: '/Account/ForgotPassword',
        type: "GET",
        success: function (data) {
            $("#MyModalBodyClean").html(data);
            $("#MyModalClean").modal("show");
        },
        error: function (data) {
            alert("error");
        }
    });

}

function ShowChangePasswordUserLogged() {
    $.ajax({
        url: "/Manage/ChangePassword",
        type: "GET",
        success: function (data) {
            ShowModal("Cambiar Contraseña", data);
        },
        error: function (data) {
            alert("error");
        }
    });
}


var TablaLenguaje = {
   
    "sProcessing":     "Procesando...",
        "sLengthMenu":     "Mostrar _MENU_ registros",
            "sZeroRecords":    "No se encontraron resultados",
                "sEmptyTable":     "Ningún dato disponible en esta tabla",
                    "sInfo":           "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                        "sInfoEmpty":      "Mostrando registros del 0 al 0 de un total de 0 registros",
                            "sInfoFiltered":   "(filtrado de un total de _MAX_ registros)",
                                "sInfoPostFix":    "",
                                "sSearch": '<div class="icon-addon addon-md"><label for="search" class="glyphicon glyphicon-search"></label>',
                                        "sUrl":            "",
                                            "sInfoThousands":  ",",
                                                "sLoadingRecords": "Cargando...",
                                                    "oPaginate": {
        "sFirst":    "Primero",
            "sLast":     "Último",
                "sNext":     "Siguiente",
                    "sPrevious": "Anterior"
    },
    "oAria": {
        "sSortAscending":  ": Activar para ordenar la columna de manera ascendente",
            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
    }
}





