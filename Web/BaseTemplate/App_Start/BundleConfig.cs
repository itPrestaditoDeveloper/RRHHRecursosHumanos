using System.Web;
using System.Web.Optimization;

namespace BaseTemplate
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                       "~/js/libs/jquery-{version}.min.js",
                       "~/js/plugin/js-migrate/jquery-migrate-1.2.1.min.js",
                       "~/js/libs/jquery-ui-{version}.min.js"
                      // "~/Scripts/jquery.signalR-2.3.0.min.js"
                       
                       ));


            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*",
                         "~/js/ValidateLocalization.js"
                        ));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));


            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));

            bundles.Add(new ScriptBundle("~/bundles/personalized").Include(
            "~/js/RespuestaMensaje.js",
            "~/js/InputFormat.js",
             "~/js/ValidateLocalization.js"
            ));

            bundles.Add(new ScriptBundle("~/bundles/smartadmin").Include(       
            "~/js/Layout.js",
            "~/js/app.config.js",
            "~/js/app.min.js",

            "~/js/bootstrap/bootstrap.min.js",
            "~/js/notification/SmartNotification.min.js",
            "~/js/smartwidgets/jarvis.widget.min.js",

           "~/js/plugin/moment/moment.js",
           "~/js/plugin/moment/moment-with-locales.js",

            "~/js/plugin/jquery-touch/jquery.ui.touch-punch.min.js",
            "~/js/plugin/easy-pie-chart/jquery.easy-pie-chart.min.js",
            "~/js/plugin/sparkline/jquery.sparkline.min.js",
            "~/js/plugin/jquery-validate/jquery.validate.min.js",
            "~/js/plugin/masked-input/jquery.maskedinput.min.js",
            "~/js/plugin/select2/select2.min.js",
            "~/js/plugin/bootstrap-slider/bootstrap-slider.min.js",
            "~/js/plugin/msie-fix/jquery.mb.browser.min.js",
            "~/js/plugin/fastclick/fastclick.min.js",
             "~/js/plugin/jquey-form/jquery-form.min.js",

            "~/js/plugin/datatables/jquery.dataTables.min.js",
            "~/js/plugin/datatables/dataTables.bootstrap.min.js",
            "~/js/plugin/datatables/dataTables.colReorder.min.js",
            "~/js/plugin/datatables/dataTables.colVis.min.js",
            "~/js/plugin/datatables/dataTables.tableTools.min.js",
            "~/js/plugin/datatable-responsive/datatables.responsive.min.js",
            "~/js/plugin/datatables/dataTables.rowGroup.min.js",

            //Para imprimir pdf/excel
            "~/js/plugin/datatables/Buttons/js/dataTables.buttons.min.js",
            "~/js/plugin/datatables/Buttons/jzip.min.js",
            "~/js/plugin/datatables/Buttons/pdfmake.min.js",
            "~/js/plugin/datatables/Buttons/vfs_fonts.js",
            "~/js/plugin/datatables/Buttons/js/buttons.html5.min.js",
            "~/js/plugin/datatables/Buttons/js/buttons.print.min.js",

           "~/js/plugin/ion-slider/ion.rangeSlider.min.js",
           "~/js/plugin/fullcalendar/jquery.fullcalendar.min.js",
           "~/js/plugin/clockpicker/clockpicker.min.js",
           "~/js/plugin/x-editable/x-editable.min.js",
           "~/js/plugin/bootstrap-timepicker/bootstrap-timepicker.min.js",

           "~/js/plugin/bootstrap-wizard/jquery.bootstrap.wizard.min.js",
           "~/js/plugin/fuelux/wizard/wizard.min.js",
           "~/js/plugin/bootstrap-duallistbox/jquery.bootstrap-duallistbox.min.js",
           "~/js/plugin/bootstrap-sweetalert/sweetalert.min.js",
           "~/js/accounting.min.js",
            "~/js/plugin/bootstrap-datetimepicker/bootstrap-datetimepicker.min.js",
            "~/js/Hubs/NotificationHubs.js"

           ));

            bundles.Add(new ScriptBundle("~/bundles/Datatable").Include(
            "~/js/RespuestaMensaje.js",
            "~/js/InputFormat.js"
            ));

            bundles.Add(new StyleBundle("~/bundles/css").Include(
                
                       "~/css/bootstrap.min.css",
                       "~/Content/Site.css",
                        "~/css/font-awesome.css",
                        "~/css/Layout.css",
                        "~/css/smartadmin-production.min.css",
                        "~/css/smartadmin-skins.min.css",
                        "~/css/smartadmin-rtl.min.css",
                        "~/css/jarvis.widget.min.css",
                        "~/css/lockscreen.css",
                        "~/css/smartadmin-production-plugins.min.css",
                        "~/css/load-awesome/timer.css",
                        "~/css/load-awesome/ball-atom.css",
                        "~/css/load-awesome/ball-grid-pulse.css",
                        "~/js/plugin/bootstrap-sweetalert/sweetalert.css",
                        "~/js/animatedModal/css/animate.min.css",
                        "~/css/rowGroup.dataTable.min.css",
                         "~/css/buttons.dataTables.min.css",
                        "~/css/NotificationHeader.css",
                        "~/js/plugin/bootstrap-datetimepicker/bootstrap-datetimepicker.min.css"
                        ));
            bundles.Add(new StyleBundle("~/bundles/loginCss").Include(
                        "~/css/bootstrap.min.css",
                        "~/css/smartadmin-production.min.css",
                        "~/css/smartadmin-skins.min.css",
                        "~/Content/login.css",
                        "~/css/font-awesome.css"
                        ));

            bundles.Add(new ScriptBundle("~/bundles/loginJs").Include(
                        "~/js/libs/jquery-{version}.min.js",
                        "~/js/libs/jquery-ui-{version}.min.js",
                        "~/js/bootstrap/bootstrap.min.js",
                        "~/js/plugin/jquery-validate/jquery.validate.min.js",
                        "~/js/plugin/masked-input/jquery.maskedinput.min.js",
                        "~/js/app.min.js",
                        "~/js/login.js",
                        "~/js/Layout.js"
                    ));

            BundleTable.EnableOptimizations = true;

        }
    }
}
