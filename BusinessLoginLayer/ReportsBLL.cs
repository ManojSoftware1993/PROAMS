using DataAccessLayer;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;


namespace BusinessLoginLayer
{
    public class ReportsBLL
    {
        ReportsDAL _reportDAL = new ReportsDAL();

        public DataTable GetAsset(int lineId, string assetNo, bool isActive)
        {
            return _reportDAL.GetAsset(lineId, assetNo, isActive);
        }
        public DataTable ShowAssetImage(int id)
        {
            return _reportDAL.ShowAssetImage(id);
        }
        public DataTable GetAllParts()
        {
            try
            {
                return _reportDAL.GetAllParts();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable GetVideo()
        {
            return _reportDAL.GetVideo();
        }
        public DataTable GetInwordMaterial(string date)
        {
            try
            {
                return _reportDAL.GetInwordMaterial(date);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable History(string partId, string BinId)
        {
            try
            {
                return _reportDAL.History(partId, BinId);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void generateReports(DataTable rfcDetails, out byte[] rendered, out string mini, string ReportName, string ReportFormate)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(HttpContext.Current.Server.MapPath("~/Reports"), ReportName);
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }


            ReportDataSource rd = new ReportDataSource("DataSet1", rfcDetails);
            lr.DataSources.Add(rd);
            string reportType = ReportFormate;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo = "";
            //string deviceInfo = "<DeviceInfo>" + "<OutputForma>" + ReportFormate + "</OutputForma>" +
            //    "<PageWidth>11in</PageWidth>" +
            //    "<PageHeight>11in</PageHeight>" +
            //    "<MarginTop>0.5in</MarginTop>" +
            //    "<MarginRight>0.1in</MarginRight>" +
            //    "<MarginBottom>0.1in</MarginBottom>" +
            //    "</DeviceInfo>";
            Warning[] warning;
            string[] streams;
            byte[] renderedBytes;
            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,

                out warning
                );
            rendered = renderedBytes;
            mini = mimeType;

        }




        public DataTable RptExamResults(string WrittenBy, string EmpName)
        {
            try
            {
                return _reportDAL.RptExamResults(WrittenBy, EmpName);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable RptExamResultsByExam(int ExamId, string WrittenBy)
        {
            try
            {
                return _reportDAL.RptExamResultsByExam(ExamId, WrittenBy);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable RptOverAllExamResults(string WrittenBy)
        {
            try
            {
                return _reportDAL.RptOverAllExamResults(WrittenBy);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable RptOverAllImageTestResults(string WrittenBy, int LineId, int StageId)
        {
            try
            {
                return _reportDAL.RptOverAllImageTestResults(WrittenBy, LineId, StageId);
            }
            catch (Exception)
            {

                throw;
            }
        }


        public DataTable RptImageTestResults(string WrittenBy, int ImageExamId)
        {
            try
            {
                return _reportDAL.RptImageTestResults(WrittenBy, ImageExamId);
            }
            catch (Exception)
            {

                throw;
            }
        }












    }
}
