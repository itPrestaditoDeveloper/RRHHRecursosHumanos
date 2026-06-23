var globalContext = null;

function RegistrarBiometricoInit() {
    globalContext = getCanvasContext(document.getElementById("canvas"));
    IniciarCaptura();
}


function IniciarCaptura() {
    var setting = {};
    setting.url = "/beginCapture?type=2&random=" + getRandomNum();
    setting.async = true;
    setting.callback = function (result) {
        console.log("iniciarcap");
        console.log(result);
        var ret = result.ret;
        if (ret == 0) {
            RespuestaEscaner("Por favor, coloque su dedo para escanear");
            CheckEscaner();
        }
        else if (ret == -2001) {
            RespuestaEscaner("No se detectó ningún escaner de huellas digitales");
        }
        else if (ret == -2002) {
            getWebServerInfo(null, "1");
        }
        else if (ret == -2005) {
            CancelarCaptura();
            IniciarCaptura();
        }
    };
    excute(setting);
}

function CancelarCaptura() {
    var setting = {};
    setting.url = "/cancelCapture?random=" + getRandomNum();
    setting.async = true;
    setting.callback = function (result) {

    }
    excute(setting);
}


function CheckEscaner() {
    var setting = {};
    var base64FPImg = "";
    setting.url = "/getImage?random=" + getRandomNum();
    setting.async = false;
    setting.callback = function (result) {
        var ret = result.ret;
        if (ret == 0) {
            RenderizarHuellaCuadrada(result.data.jpg_base64);
        }
        else {
            setTimeout(function () {
                CheckEscaner();
            }, 1000);
        }
    }
    excute(setting);
}



function RespuestaEscaner(mensaje) {

    globalContext.fillStyle = "#F3F5F0";
    globalContext.fillRect(2, 8, 600, 30);
    var canvas = document.getElementById("canvas");
    var metrics = globalContext.measureText(mensaje);
    var textWidth = metrics.width;
    canvas != null ? canvasWidth = canvas.width : canvasWidth = 450;
    var x = textWidth / 2 + (canvasWidth - textWidth) / 2;
    globalContext.fillStyle = "rgb(122,193,66)";
    globalContext.font = "24px Times New Roman";
    globalContext.textAlign = "center";
    autoWordBreak(globalContext, mensaje, canvasWidth, x);
    globalContext.restore();
}


function EscanearHuella() {
    CancelarCaptura();
    IniciarCaptura();
}





///////////Renderizar huella  ///////////////////////////////////////////////////


function RenderizarHuellaRedonda(base64FPImg) {

    var imgSrc = "data:image/jpg;base64," + base64FPImg;
    var img = new Image();
    img.src = "";
    img.src = imgSrc;
    img.onload = function () {
        globalContext.save();
        globalContext.beginPath();
        globalContext.oval(152, 180, 150, 178);
        globalContext.closePath();
        globalContext.clip();
        globalContext.drawImage(img, 75, 90, 152, 185);
        globalContext.restore();
    }
}

function RenderizarHuellaCuadrada(base64FPImg) {

    var imgSrc = "data:image/jpg;base64," + base64FPImg;
    var img = new Image();
    img.src = "";
    img.src = imgSrc;
    img.onload = function () {
        globalContext.save();
        globalContext.drawImage(img, 75, 90, 152, 185);
        globalContext.restore();
    }
}

CanvasRenderingContext2D.prototype.oval = function (x, y, width, height) {
    var k = (width / 0.75) / 2, w = width / 2, h = height / 2;
    this.strokeStyle = "rgb(0, 0, 0)";
    this.beginPath();
    this.lineWidth = 0.5;
    this.strokeStyle = 'grey';
    this.moveTo(x, y - h);
    this.bezierCurveTo(x + k, y - h, x + k, y + h, x, y + h);
    this.bezierCurveTo(x - k, y + h, x - k, y - h, x, y - h);
    this.closePath();
    this.stroke();

    return this;
};

CanvasRenderingContext2D.prototype.clear = CanvasRenderingContext2D.prototype.clear || function (preserveTransform) {
    if (preserveTransform) {
        this.save();
        this.setTransform(1, 0, 0, 1, 0, 0);
    }

    this.clearRect(0, 0, this.canvas.width, this.canvas.height);

    if (preserveTransform) {
        this.restore();
    }
};