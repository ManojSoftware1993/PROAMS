using System.Web;
using System.Web.Optimization;

namespace AssetManagementSystem
{
    public class BundleConfig
    {
        // For more information on Bundling, visit http://go.microsoft.com/fwlink/?LinkId=254725
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.IgnoreList.Clear();
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryui").Include(
                        "~/Scripts/jquery-ui-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.unobtrusive*",
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));
            

            bundles.Add(new ScriptBundle("~/AdminLTE-3.2.0/plugins/jquery").Include(
                "~/AdminLTE-3.2.0/plugins/jquery/jquery.js",
                "~/AdminLTE-3.2.0/plugins/jquery-ui/jquery-ui.js",
                "~/AdminLTE-3.2.0/plugins/select2/js/select2.full.min.js",
                "~/AdminLTE-3.2.0/plugins/bootstrap4-duallistbox/jquery.bootstrap-duallistbox.min.js",
                "~/AdminLTE-3.2.0/plugins/bootstrap/js/bootstrap.bundle.min.js",
                "~/AdminLTE-3.2.0/plugins/chart.js/Chart.min.js",
                "~/AdminLTE-3.2.0/plugins/sparklines/sparkline.js",
               "~/AdminLTE-3.2.0/plugins/jqvmap/jquery.vmap.min.js",
                "~/AdminLTE-3.2.0/plugins/jqvmap/maps/jquery.vmap.usa.js",
                "~/AdminLTE-3.2.0/plugins/jquery-knob/jquery.knob.min.js",
                "~/AdminLTE-3.2.0/plugins/moment/moment.min.js",
                "~/AdminLTE-3.2.0/plugins/inputmask/jquery.inputmask.min.js",
                "~/AdminLTE-3.2.0/plugins/bootstrap-colorpicker/js/bootstrap-colorpicker.min.js",
                "~/AdminLTE-3.2.0/plugins/daterangepicker/daterangepicker.js",
                "~/AdminLTE-3.2.0/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js",
                "~/AdminLTE-3.2.0/plugins/bootstrap-switch/js/bootstrap-switch.min.js",
                "~/AdminLTE-3.2.0/plugins/bs-stepper/js/bs-stepper.min.js",
                "~/AdminLTE-3.2.0/plugins/dropzone/min/dropzone.min.js",
                "~/AdminLTE-3.2.0/plugins/summernote/summernote-bs4.min.js",
                "~/AdminLTE-3.2.0/plugins/overlayScrollbars/js/jquery.overlayScrollbars.min.js",
                "~/AdminLTE-3.2.0/dist/js/adminlte.js",
                "~/AdminLTE-3.2.0/dist/js/demo.js",
                "~/Scripts/CommonScripts.js",
                "~/AdminLTE-3.2.0/plugins/bootstrap/js/bootstrap.bundle.min.js",
                "~/AdminLTE-3.2.0/plugins/datatables/jquery.dataTables.min.js",
                "~/AdminLTE-3.2.0/plugins/datatables-bs4/js/dataTables.bootstrap4.min.js",
                "~/AdminLTE-3.2.0/plugins/datatables-responsive/js/dataTables.responsive.min.js",
                "~/AdminLTE-3.2.0/plugins/datatables-responsive/js/responsive.bootstrap4.min.js",
                "~/AdminLTE-3.2.0/plugins/datatables-buttons/js/dataTables.buttons.min.js",
                "~/AdminLTE-3.2.0/plugins/datatables-buttons/js/buttons.bootstrap4.min.js",
                "~/AdminLTE-3.2.0/plugins/jszip/jszip.min.js",
                "~/AdminLTE-3.2.0/plugins/pdfmake/pdfmake.min.js",
                "~/AdminLTE-3.2.0/plugins/pdfmake/vfs_fonts.js",
                "~/AdminLTE-3.2.0/plugins/datatables-buttons/js/buttons.html5.min.js",
                "~/AdminLTE-3.2.0/plugins/datatables-buttons/js/buttons.print.min.js",
                "~/AdminLTE-3.2.0/plugins/datatables-buttons/js/buttons.colVis.min.js",
                "~/AdminLTE-3.2.0/plugins/bs-custom-file-input/bs-custom-file-input.min.js"
                
              //  "~/AdminLTE-3.2.0/dist/js/pages/dashboard.js"
              ));

            bundles.Add(new StyleBundle("~/Content/css").Include("~/Content/site.css"));

            bundles.Add(new StyleBundle("~/Content/themes/base/css").Include(
                        "~/Content/themes/base/jquery.ui.core.css",
                        "~/Content/themes/base/jquery.ui.resizable.css",
                        "~/Content/themes/base/jquery.ui.selectable.css",
                        "~/Content/themes/base/jquery.ui.accordion.css",
                        "~/Content/themes/base/jquery.ui.autocomplete.css",
                        "~/Content/themes/base/jquery.ui.button.css",
                        "~/Content/themes/base/jquery.ui.dialog.css",
                        "~/Content/themes/base/jquery.ui.slider.css",
                        "~/Content/themes/base/jquery.ui.tabs.css",
                        "~/Content/themes/base/jquery.ui.datepicker.css",
                        "~/Content/themes/base/jquery.ui.progressbar.css",
                        "~/Content/themes/base/jquery.ui.theme.css"));



            bundles.Add(new StyleBundle("~/AdminLTE-3.2.0/css").Include(                       
                        "~/AdminLTE-3.2.0/plugins/fontawesome-free/css/all.min.css",
                        "~/Content/ionicons.min.css",
                       "~/AdminLTE-3.2.0/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css",
                       "~/AdminLTE-3.2.0/plugins/icheck-bootstrap/icheck-bootstrap.min.css",
                       "~/AdminLTE-3.2.0/plugins/jqvmap/jqvmap.min.css",                       
                       "~/AdminLTE-3.2.0/dist/css/adminlte.min.css",
                       "~/AdminLTE-3.2.0/plugins/overlayScrollbars/css/OverlayScrollbars.min.css",
                       "~/AdminLTE-3.2.0/plugins/daterangepicker/daterangepicker.css",
                       "~/AdminLTE-3.2.0/plugins/summernote/summernote-bs4.min.css",
                       "~/AdminLTE-3.2.0/plugins/select2/css/select2.min.css",
                       "~/AdminLTE-3.2.0/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css",
                       "~/AdminLTE-3.2.0/plugins/bootstrap4-duallistbox/bootstrap-duallistbox.min.css",
                       "~/AdminLTE-3.2.0/plugins/bs-stepper/css/bs-stepper.min.css",
                       "~/AdminLTE-3.2.0/plugins/dropzone/min/dropzone.min.css",
                       "~/AdminLTE-3.2.0/plugins/datatables-bs4/css/dataTables.bootstrap4.min.css",
                       "~/AdminLTE-3.2.0/plugins/datatables-responsive/css/responsive.bootstrap4.min.css",
                       "~/AdminLTE-3.2.0/plugins/datatables-buttons/css/buttons.bootstrap4.min.css"
                                         
                      
                ));

          
           BundleTable.EnableOptimizations = false;
        }
    }
}

