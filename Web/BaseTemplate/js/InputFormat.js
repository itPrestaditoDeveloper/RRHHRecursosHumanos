

$(document).ready(function () {
    $(".DateTimeClass").datepicker({
        dateFormat: 'dd/MM/yy',
        changeMonth: true,
        changeYear: true,
        prevText: '<i class="fa fa-chevron-left"></i>',
        nextText: '<i class="fa fa-chevron-right"></i>',
    });

    //$(document).on('keyup', "*[type=text]", function (e) {
    //    $(this).val($(this).val().toUpperCase());
    //});
    //$(document).on('keyup', "*[type=email]", function (e) {
    //    $(this).val($(this).val().toUpperCase());
    //});
    //$(document).on('keyup', "textarea", function (e) {
    //    $(this).val($(this).val().toUpperCase());
    //});

    $(document).on('keyup', ".InputPorcentaje", function (e) {
        var valor = $(this).val();
        if (valor > 100) $(this).val(100);
        if (valor < 0) $(this).val(0);
    });

    $(document).on('keypress', "input[type=number]", function (e) {
        var teclaPulsada = window.event ? window.event.keyCode : e.which;
        var valor = $(this).val();
        if ($(this).hasClass("InputDecimal") || $(this).hasClass("InputPorcentaje")) {
            if (teclaPulsada === 46 && valor.indexOf(".") === -1) return true;
            return /\d/.test(String.fromCharCode(teclaPulsada));
        }
        if ($(this).hasClass("InputConNegativos")) {
            if (teclaPulsada === 45 && valor.indexOf("-") === -1) $(this).val("-" + valor);
        }


        if (!isNumberKey(e)) e.preventDefault();
    });



    $(document).on('focus', "input[type=number]", function (e) {
        $(this).on('mousewheel.disableScroll', function (e) {
            e.preventDefault();
        });
    });

    $(document).on('blur', "input[type=number]", function (e) {
        $(this).off('mousewheel.disableScroll');
    });

    $('table').on('focus', 'input[type=number]', function (e) {
        $(this).on('mousewheel.disableScroll', function (e) {
            e.preventDefault();
        });
    });

    $('table').on('blur', 'input[type=number]', function (e) {
        $(this).off('mousewheel.disableScroll');
    });





});