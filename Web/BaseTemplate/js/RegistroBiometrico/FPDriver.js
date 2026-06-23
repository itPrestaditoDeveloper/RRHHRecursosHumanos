

var ISSOnlineUrl = "http://127.0.0.1:24008/ISSOnline";

function initFPDriver() {
    var FPDriver = function () { }
    FPDriver.prototype.dealFPDriverResponse = function (result) {
        this.dealResult(result);
    }
    FPDriver.prototype.ajaxAccess = function (url, async) {
        console.log(ISSOnlineUrl + url);
        var result = null;
        var parent = this;
        var xhr = getXMLRequest();
        xhr.open("GET", ISSOnlineUrl + url, async);
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4) { 
                if (xhr.status == 200) {
                    var resultData = xhr.responseText;
                    resultData = resultData.replace(/\\/g, "/");
                    result = JSON.parse(resultData);
                    parent.dealFPDriverResponse(result);
                } else {
                }
            }
        }
        xhr.send();
    }
    //IE8、IE9
    FPDriver.prototype.xDomainAccess = function (url, async) {
        var parent = this;
        var xDomainRequest = new XDomainRequest();
        if (xDomainRequest) {
            xDomainRequest.timeout = 10000;
            xDomainRequest.open('GET', ISSOnlineUrl + url, async);
            xDomainRequest.onload = function () {
                var resultData = xDomainRequest.responseText;
                resultData = resultData.replace(/\\/g, "/");
                var obj = JSON.parse(resultData);
                parent.dealFPDriverResponse(obj);
            };
            xDomainRequest.onerror = function () {
               
                xDomainRequest = null;
            };
            xDomainRequest.ontimeout = function () {
               
                xDomainRequest = null;
            };
            xDomainRequest.send();
        }
    }
    var browserFlag = getBrowserType() || "";
    FPDriver.prototype.accessDriver = function () {
       
        if (browserFlag == "html5") {
            this.ajaxAccess(this.url, this.async);
        }
        else if (browserFlag == "simple") {
            this.xDomainAccess(this.url, this.async);
        }
        else {
            if (window.console) {
                console.error("browserFlag is missing");
            }
        }
    }
    FPDriver.prototype.createDriver = function (setting) {
        var Driver = function () { };
        var driver = this.initSetting(Driver, setting);
        return driver;
    }
    FPDriver.prototype.initSetting = function (Driver, setting) {
        ZK.extend(Driver, FPDriver, {
            url: setting.url,
            async: setting.async,
            dealResult: setting.callback
        })
        return new Driver();
    }
    FPDriver.prototype.getFPDriver = function (setting) {
        var driver = new FPDriver();
        var mydriver = driver.createDriver(setting);
        mydriver.accessDriver();
    }
    return new FPDriver();
}

function checkDriver(isFPLogin) {

}

var driver = initFPDriver();

function excute(setting) {
    driver.getFPDriver(setting);
}


function getBrowserType() {
    var browserFlag = "";
    var ieVersion = parseInt($.browser.version.split(".")[0]);
    if (typeof (Worker) !== "undefined") {
        browserFlag = "html5";
    }
    else if (navigator.userAgent.indexOf("MSIE 8.0") > 0 || navigator.userAgent.indexOf("MSIE 9.0") > 0) {
        browserFlag = "simple";
    }
    else {
        browserFlag = "upgradeBrowser";
    }
    return browserFlag;
};

