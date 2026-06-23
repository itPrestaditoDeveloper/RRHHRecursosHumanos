
//var notificationHubs = $.connection.notificationHub;
////$.connection.hub.start();


////Receptor
//notificationHubs.client.reloadInbox = function () {
//    ActualizarNotificaciones();
//}

//$.connection.hub.start().done(function () {
//    ActualizarNotificaciones();
//});


////Emisor
//function ReloadInbox() {
//    notificationHubs.server.sendRefreshInbox();
//}



////General Notification

//notificationHubs.client.addNotificationToPage = function (obj) {
//    if (obj.Status) {
//        ShowBigMessageBoxSuccess(obj);
//    } else {
//        ShowBigMessageBoxWarning(obj);
//    }
//}

//function SendNotification(obj) {
//    $.connection.hub.start().done(function () {
//        notificationHubs.server.sendGeneralNotification(obj);
//    });
//}


////Marking Notification

//notificationHubs.client.addNotificationToPageInDropdown = function (obj) {
//    if (obj.Status) {
//        ShowBigMessageBoxSuccess(obj);
//    } else {
//        ShowBigMessageBoxWarning(obj);
//    }
//}

//function SendNotificationMarking(obj) {
//    $.connection.hub.start().done(function () {
//        notificationHubs.server.sendMarkingNotification(obj);
//    });
//}

