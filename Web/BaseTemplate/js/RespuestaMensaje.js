

function AlertaAjax(data) {
    swal(data.Title, data.Message, data.Success ? 'success' : 'error');
}

function AlertaError() {
    swal("Error de red", "", 'error');
}



function AlertaCrear(data, urlRetorno) {
    if (data.Success) {
        swal({
            html: "<hr>",
            title: '<span class="text-success">' + data.Title + '</span> <br> <small>' + data.Message + '</small>',
            text: "Que desea hacer a continuacion?",
            type: "success",
            showCancelButton: true,
            confirmButtonText: 'Ir a Lista',
            cancelButtonColor: '#739e73',
            cancelButtonText: 'Volver',
            allowOutsideClick: false
        }).then(function () {
            window.location.href = urlRetorno;

        },
            function (dismiss) {
                if (dismiss === 'cancel') {
                    location.reload();


                }
            });
    } else {
        AlertaAjax(data);
    }
}




function DeshabilitarRegistro(Id, boton, url) {
    swal({
        html: "<hr>",
        title: '<span class="text-danger">Deshabilitar Registro</span>',
        type: "warning",
        showCancelButton: true,
        confirmButtonText: 'Si',
        confirmButtonColor: '#d33',
        cancelButtonText: 'No',
        allowOutsideClick: false
    }).then(function () {
        $.ajax({
            url: url,
            type: "post",
            data: { id: Id },
            success: function (data) {
                if (data.Success) {
                    $.fn.dataTable.Api($(boton).closest("table")).ajax.reload().draw(false);
                }
                AlertaAjax(data);
            },
            error: function (data) {

                swal('Error de red', '', 'error');

            },
        });
    });
}







//MESSAGE NOTIFICATION
function ShowboxError(message, title) {
    $.smallBox({
        title: title,
        content: message,
        color: "#C46A69",
        timeout: 8000,
        icon: "fa fa-warning shake animated"
    });
}

function ShowboxSuccess(message, title) {
    $.smallBox({
        title: title,
        content: message,
        color: "#739E73",
        timeout: 8000,
        icon: "fa fa-check shake animated"
    });
}
function ShowboxWarning(message, title) {
    $.smallBox({
        title: title,
        content: message,
        color: "#C79121",
        timeout: 8000,
        icon: "fa fa-warning shake animated"
    });

}


function ShowboxInfo(message, title) {
    $.smallBox({
        title: title,
        content: message,
        color: "#00c2ff",
        timeout: 8000,
        icon: "fa fa-info-circle"
    });
}

function ShowSmartAlert(Title, message, Funcion) {
    $.SmartMessageBox({
        title: Title,
        content: message,
        buttons: '[No][Yes]'
    }, function (ButtonPressed) {
        if (ButtonPressed === "Yes") {
            Funcion();
        }
        if (ButtonPressed === "No") {

        }
    });
}




/////BIG MESSAGE BOX

function ShowBigMessageBoxWarning(obj) {
    $.bigBox({
        title: obj.Title,
        content: obj.Body,
        color: "#C79121",
        timeout: 4000,
        icon: "fa fa-shield fadeInLeft animated",
        //number: "3"
    });
}

function ShowBigMessageBoxDanger(obj) {
    $.bigBox({
        title: obj.Title,
        content: obj.Body,
        color: "#C46A69",
        timeout: 4000,
        icon: "fa fa-shield fadeInLeft animated",
        //number: "3"
    });
}


function ShowBigMessageBoxSuccess(obj) {
    $.bigBox({
        title: obj.Title,
        content: obj.Body,
        color: "#739E73",
        timeout: 4000,
        icon: "fa fa-shield fadeInLeft animated",
        //number: "3"
    });
}