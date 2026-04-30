using BusinessLoginLayer;
using DataAccessLayer;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AssetManagementSystem.Models;
using System.Data;
using DataObjectLayer;
using AssetManagementSystem.Filters;
using AssetManagementSystem.Utils;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Text;

namespace AssetManagementSystem.Controllers
{
    [AuthenticateUser]
    [CheckSessionOut]
    // [NoDirectAccess]

    public class ReportsController : Controller
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(ReportsController));
        //ReportsBLL _objReport = new ReportsBLL();
        //TeamEmployeeBLL _objTemEmp = new TeamEmployeeBLL();
        AssetBAL _objAsset = new AssetBAL();
        Converters _cont = new Converters();
        TeamEmployeeBLL _objTemEmp = new TeamEmployeeBLL();
        TeamEmployeeBLL _objTeamEmp = new TeamEmployeeBLL();
        TeamEmployeeDAL _objTeamEmpDal = new TeamEmployeeDAL();


        SparePartBLL _objSpare = new SparePartBLL();
        ExportTypesClass _expClass = new ExportTypesClass();
        AssetDAL _objAssetDAL = new AssetDAL();


        //
        // GET: /Reports/
        #region -->Get Reports for Assets
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult AssetReport()
        {
            ReportViewModel objmodel = new ReportViewModel();
            objmodel.dtReports = new DataTable();
            objmodel.Lines = _objAsset.GetLine();
            objmodel.IsActive = true;
            objmodel.ExportTypes = _expClass.GetExportTypes();
            Session["Line"] = objmodel.Lines;
            return View(objmodel);
        }
        [HttpPost]
        public ActionResult AssetReport(ReportViewModel modelReport, string Command)
        {
            modelReport.Lines = (List<Line>)Session["Line"];
            switch (Command)
            {
                case "Search":
                    modelReport.dtReports = _objReport.GetAsset(modelReport.LineId, modelReport.AssetNo, modelReport.IsActive);
                    Session["Reports"] = modelReport.dtReports;
                    break;
                case "Export":
                    DataTable exportData = (DataTable)Session["Reports"];

                    byte[] rendered;
                    string mini = string.Empty;
                    string ReportName = "AssetReports.rdlc";
                    string ReportFormate = modelReport.ExportTypes[0];
                    if (exportData != null)
                    {
                        _objReport.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);
                        return File(rendered, mini);
                    }
                    break;
            }

            modelReport.ExportTypes = _expClass.GetExportTypes();
            return View(modelReport);
        }
        [HttpPost]
        public ActionResult ShowAsset(string id)
        {
            ReportViewModel model = new ReportViewModel();
            model.dtReports = _objReport.ShowAssetImage(Convert.ToInt32(id));
            return PartialView("_ShowsAsset", model);
        }
        #endregion

        #region -->Get Reports for Team Employee
        [HttpGet]
        public ActionResult TeamEmployee()
        {
            ReportViewModel objmodel = new ReportViewModel();
            objmodel.dtReports = new DataTable();
            objmodel.Lines = _objAsset.GetLine();
            Session["Line"] = objmodel.Lines;
            objmodel.Shifts = _objTemEmp.GetShift();
            Session["Shift"] = objmodel.Shifts;
            objmodel.Categories = _objTemEmp.GetCategoty();
            Session["Category"] = objmodel.Categories;
            objmodel.IsActive = true;
            return View(objmodel);
        }
        [HttpPost]
        public ActionResult TeamEmployee(ReportViewModel modelReport, string commad)
        {
            modelReport.Lines = (List<Line>)Session["Line"];
            modelReport.Shifts = (List<Shift>)Session["Shift"];
            modelReport.Categories = (List<Category>)Session["Category"];
            modelReport.dtReports = _objTemEmp.GetTeamEmployee(modelReport.LineId, modelReport.EmployeeId, modelReport.IsActive, modelReport.CategoryId, modelReport.ShiftId);
            return View(modelReport);
        }
        #endregion

        #region -->Get Reports for Spare Parts
        [HttpGet]
        public ActionResult GetSpareParts()
        {
            ReportViewModel objView = new ReportViewModel();
            objView.dtReports = new DataTable();
            objView.Lines = _objAsset.GetLine();
            Session["Line"] = objView.Lines;
            return View(objView);
        }
        #endregion

        #region -->Post Method for Spare Parts
        [HttpPost]
        public ActionResult GetSpareParts(ReportViewModel moduleView)
        {
            try
            {
                moduleView.dtReports = _objSpare.GetSparePart(moduleView.LineId, moduleView.PartNumber);

            }
            catch (Exception ex)
            {

                ModelState.AddModelError("ERROR", ex.Message);
            }
            moduleView.Lines = (List<Line>)Session["Line"];
            return View(moduleView);
        }
        #endregion

        #region -->Get Bins
        public ActionResult GetBins()
        {
            return View();
        }
        #endregion

        #region -->Get PartNumber
        [HttpGet]
        public ActionResult GetPartNumber()
        {
            ReportViewModel model = new ReportViewModel();
            model.dtReports = new DataTable();
            return View(model);
        }
        #endregion

        #region -->Post Method All Part Number
        [HttpPost]
        public ActionResult GetPartNumber(ReportViewModel model)
        {
            model.dtReports = _objReport.GetAllParts();
            return View(model);
        }
        #endregion

        #region -->GET Inward Material
        [HttpGet]
        public ActionResult InWordMaterial()
        {
            ReportViewModel model = new ReportViewModel();
            model.dtReports = new DataTable();
            return View(model);
        }
        #endregion

        #region -->Post Method InwardMateial
        [HttpPost]
        public ActionResult InWordMaterial(ReportViewModel model)
        {
            model.dtReports = _objReport.GetInwordMaterial(model.Date);
            return View(model);
        }
        #endregion

        #region -->Get History Method
        [HttpGet]
        public ActionResult History()
        {
            ReportViewModel model = new ReportViewModel();
            model.dtReports = new DataTable();
            return View(model);
        }
        #endregion

        #region -->Post Method History
        public ActionResult History(ReportViewModel model)
        {
            model.dtReports = _objReport.History(model.BinNumber, model.PartNumber);
            return View(model);
        }
        #endregion
        private string GetFormattedDate(object dateValue)
        {
            try
            {
                // Check for DBNull first
                if (dateValue == null || dateValue == DBNull.Value)
                    return string.Empty;

                // Try to convert to DateTime
                DateTime date = Convert.ToDateTime(dateValue);
                return date.ToString("dd/MM/yyyy");
            }
            catch
            {
                // Return empty string if conversion fails
                return string.Empty;
            }
        }

        [HttpGet]
        public ActionResult DLEmpDetails()
        {
            ReportViewModel objmodel = new ReportViewModel();
            objmodel.dtReports = new DataTable();
            //objmodel.Stages = _objTemEmp.GetStages();
            //Session["Stage"] = objmodel.Stages;
            //objmodel.Stations = _objTemEmp.GetStations();
            //Session["Station"] = objmodel.Stations;
            //objmodel.Statuss = _objTemEmp.GetStatus();
            //Session["Status"] = objmodel.Statuss;
            objmodel.IsActive = true;
            return View(objmodel);
        }
        [HttpPost]
        public ActionResult DLEmpDetails(ReportViewModel modelReport, string commad)
        {
            //modelReport.Stages = (List<Stage>)Session["Stage"];
            //modelReport.Stations = (List<Station>)Session["Station"];
            //modelReport.Statuss = (List<Status>)Session["Status"];
            modelReport.dtReports = _objTemEmp.GetDLMasterEmpDetails(modelReport.LineId, modelReport.EmployeeId, modelReport.IsActive, modelReport.CategoryId, modelReport.ShiftId);
            return View(modelReport);
        }





        [HttpGet]
        public ActionResult EditDLTeamEmployee(int DLEmpId)
        {

            TeamDLEmployeeViewModel obj = new TeamDLEmployeeViewModel();
            DataTable dt = _objTemEmp.GetDLEmpById(DLEmpId);
            foreach (DataRow dr in dt.Rows)
            {


                obj = new TeamDLEmployeeViewModel
                {
                    Id = dr["DLEmpId"] != DBNull.Value ? Convert.ToInt16(dr["DLEmpId"]) : 0,
                    EmpName = dr["EmpName"] != DBNull.Value ? dr["EmpName"].ToString() : string.Empty,
                    IdNo = dr["IdNo"] != DBNull.Value ? dr["IdNo"].ToString() : string.Empty,
                    //DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? Convert.ToDateTime(dr["DateofJoining"]).ToString("dd-MM-yyyy") : string.Empty,
                    DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? dr["DateofJoining"].ToString() : string.Empty,
                    DayId = dr["DayId"] != DBNull.Value ? Convert.ToInt16(dr["DayId"]) : 0,
                    //OnJobTraining = dr["Stage1"] != DBNull.Value ? Convert.ToInt16(dr["Stage1"]) : 0,
                    StageId = dr["Stage1"] != DBNull.Value ? Convert.ToInt16(dr["Stage1"]) : 0,
                    SopTheory = dr["SopTheory"] != DBNull.Value ? Convert.ToInt16(dr["SopTheory"]) : 0,
                    SOPExamMarks = dr["SOPExamMarks"] != DBNull.Value ? Convert.ToInt16(dr["SOPExamMarks"]) : 0,
                    SopTheoryResult = dr["SopTheoryResult"] != DBNull.Value ? dr["SopTheoryResult"].ToString() : string.Empty,
                    //Basic = dr["Basic"] != DBNull.Value ? Convert.ToInt16(dr["Basic"]) : 0,
                    //SopVideos = dr["SopVideos"] != DBNull.Value ? Convert.ToInt16(dr["SopVideos"]) : 0,
                    OnJobTraining = dr["OnJobTraining"] != DBNull.Value ? Convert.ToInt16(dr["OnJobTraining"]) : 0,
                    //ARRTestResult = dr["ARRTestResult"] != DBNull.Value ? Convert.ToInt16(dr["ARRTestResult"]) : 0,
                    ShopfloorTraining = dr["ShopfloorTraining"] != DBNull.Value ? Convert.ToInt16(dr["ShopfloorTraining"]) : 0,
                    FiveSTraining = dr["FiveSTraining"] != DBNull.Value ? Convert.ToInt16(dr["FiveSTraining"]) : 0,
                    ProjectId = dr["ProjectId"] != DBNull.Value ? Convert.ToInt16(dr["ProjectId"]) : 0,
                    ESDTraining = dr["ESDTraining"] != DBNull.Value ? Convert.ToInt16(dr["ESDTraining"]) : 0,
                    SafetyTraining = dr["SafetyTraining"] != DBNull.Value ? Convert.ToInt16(dr["SafetyTraining"]) : 0,
                    CustomerMILTraining = dr["CustomerMILTraining"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILTraining"]) : 0,
                    QualityAlertTraining = dr["QualityAlertTraining"] != DBNull.Value ? Convert.ToInt16(dr["QualityAlertTraining"]) : 0,
                    Shopfloor = dr["Shopfloor"] != DBNull.Value ? Convert.ToInt16(dr["Shopfloor"]) : 0,
                    SafetyMarks = dr["SafetyMarks"] != DBNull.Value ? Convert.ToInt16(dr["SafetyMarks"]) : 0,
                    CustomerMILMarks = dr["CustomerMILMarks"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILMarks"]) : 0,
                    //Session["Shopfloor"] = Shopfloor,
                    FivesMarks = dr["FivesMarks"] != DBNull.Value ? Convert.ToInt16(dr["FivesMarks"]) : 0,
                    //Session["ARRTestResult"] = ARRTestResult,
                    LineId = dr["Line"] != DBNull.Value ? Convert.ToInt16(dr["Line"]) : 0,
                    //Station = dr["Station"] != DBNull.Value ? Convert.ToInt16(dr["Station"]) : 0,
                    OjtDistribution = dr["OjtDistribution"] != DBNull.Value && Convert.ToBoolean(dr["OjtDistribution"]),
                    TrainingId = dr["TrainingDaysId"] != DBNull.Value ? Convert.ToInt16(dr["TrainingDaysId"]) : 0,
                    ModuleId = dr["ModuleId"] != DBNull.Value ? Convert.ToInt16(dr["ModuleId"]) : 0,
                    IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]),
                    ShiftId = dr["ShiftId"] != DBNull.Value ? Convert.ToInt16(dr["ShiftId"]) : 0,
                    WeekoffId = dr["WeekoffId"] != DBNull.Value ? Convert.ToInt16(dr["WeekoffId"]) : 0,
                    //ShopfloorTraining = dr["ShopfloorTraining"] != DBNull.Value ? Convert.ToInt16(dr["ShopfloorTraining"]) : 0,
                    //CustomerMILTraining = dr["CustomerMILTraining"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILTraining"]) : 0,
                    //QualityAlertTraining = dr["QualityAlertTraining"] != DBNull.Value ? Convert.ToInt16(dr["QualityAlertTraining"]) : 0
                    ZoneId = dr["ZoneId"] != DBNull.Value ? Convert.ToInt16(dr["ZoneId"]) : 0,
                    StationId = dr["StationId"] != DBNull.Value ? Convert.ToInt16(dr["StationId"]) : 0,
                    WorkAssessmentMarks = dr["WorkAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["WorkAssessmentMarks"]) : 0,
                    SOPAssessmentMarks = dr["SOPAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["SOPAssessmentMarks"]) : 0,
                    CycleAssessment = dr["CycleAssessment"] != DBNull.Value ? Convert.ToInt16(dr["CycleAssessment"]) : 0,
                    CommonAssessmentMarks = dr["CommonAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["CommonAssessmentMarks"]) : 0,
                    Image = dr["Image"] != DBNull.Value ? dr["Image"].ToString() : "0",
                    PEBagAssembly = dr["PEBagAssembly"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssembly"]) : 0,
                    PEBagAssemblyMIL = dr["PEBagAssemblyMIL"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssemblyMIL"]) : 0,
                    PEBagAssemblyQuality = dr["PEBagAssemblyQuality"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssemblyQuality"]) : 0,
                    ARRSOPProcessMarks = dr["ARRSOPProcessMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRSOPProcessMarks"]) : 0,
                    ARRWorkQualityMarks = dr["ARRWorkQualityMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRWorkQualityMarks"]) : 0,
                    ARRCycleTimeMarks = dr["ARRCycleTimeMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRCycleTimeMarks"]) : 0
                    //Station = dr["Station"] != DBNull.Value ? Convert.ToInt16(dr["Station"]) : 0,
                };

            }
            Session["ShiftId"] = obj.ShiftId;
            Session["WeekoffId"] = obj.WeekoffId;
            Session["ShopfloorTraining"] = obj.ShopfloorTraining;
            Session["FiveSTraining"] = obj.FiveSTraining;
            Session["ESDTraining"] = obj.ESDTraining;
            Session["CustomerMILTraining"] = obj.CustomerMILTraining;
            Session["QualityAlertTraining"] = obj.QualityAlertTraining;
            Session["SafetyTraining"] = obj.SafetyTraining;
            Session["SopTheory"] = obj.SopTheory;
            Session["OnJobTraining"] = obj.OnJobTraining;
            // Session["FiveSTraining"] = obj;
            obj.Lines = _objAsset.GetLine();
            obj.Projects = _objAsset.GetProject();
            //   obj.Shifts = _objTemEmp.GetShift();
            //   obj.Categories = _objTemEmp.GetCategoty();

            //if ((int?)Session["WeekoffId"] > 0)
            //{
            //    // obj.Statuss = _objTemEmp.GetStatus();
            //    obj.WeekoffId = (int)Session["WeekoffId"];
            //}
            //else
            //{
            //    obj.Weekoffs = _objTemEmp.GetWeekoff();
            //    if (obj.Statuss != null && obj.Weekoffs.Count >= 2)
            //    {
            //        obj.WeekoffId = obj.Weekoffs[1].WeekoffId;  // 2nd value in list
            //    }
            //}

            //if ((int?)Session["ShiftId"] > 0)
            //{
            //    // obj.Statuss = _objTemEmp.GetStatus();
            //    obj.ShiftId = (int)Session["ShiftId"];
            //}
            //else
            //{
            //    obj.Shifts = _objTemEmp.GetShift();
            //    if (obj.Shifts != null && obj.Shifts.Count >= 2)
            //    {
            //        obj.ShiftId = obj.Shifts[1].ShiftId;  // 2nd value in list
            //    }
            //}



            if ((int?)Session["CustomerMILTraining"] > 0)
            {
                // obj.Statuss = _objTemEmp.GetStatus();
                obj.CustomerMILTraining = (int)Session["CustomerMILTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.CustomerMILTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["QualityAlertTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.QualityAlertTraining = (int)Session["QualityAlertTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.QualityAlertTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SafetyTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.SafetyTraining = (int)Session["SafetyTraining"];
            }
            else
            {

                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SafetyTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTheory"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.SopTheory = (int)Session["SopTheory"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTheory = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["OnJobTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.OnJobTraining = (int)Session["OnJobTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.OnJobTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int)Session["ShopfloorTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.ShopfloorTraining = (int)Session["ShopfloorTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ShopfloorTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["FiveSTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.FiveSTraining = (int)Session["FiveSTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.FiveSTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ESDTraining"] > 0)
            {
                obj.ESDTraining = (int)Session["ESDTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ESDTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            //obj.Stages = new List<Stage>();
            obj.Stages = _objTemEmp.GetStages();
            obj.Stations = _objTemEmp.GetStations();
            obj.Dayss = _objTemEmp.GetDays();
            obj.Zones = _objTeamEmp.GetZones();
            obj.TrainingDays = _objTemEmp.GetTrainingDays();
            obj.Modules = _objTemEmp.GetModules();
            obj.Shifts = _objTemEmp.GetShift();
            obj.Statuss = _objTemEmp.GetStatus();
            obj.Weekoffs = _objTemEmp.GetWeekoff();
            if (obj.Shopfloor != 0)
            {
                Session["Shopfloor"] = obj.Shopfloor;
            }

            if (obj.FivesMarks != 0)
            {
                Session["FivesMarks"] = obj.FivesMarks;
            }
            Session["Days"] = obj.Dayss;
            Session["Zones"] = obj.Zones;
            Session["Status"] = obj.Statuss;
            Session["Stagess"] = obj.Stages;
            Session["Station"] = obj.Stations;
            Session["Modules"] = obj.Modules;
            Session["Shift"] = obj.Shifts;
            Session["Weekoff"] = obj.Weekoffs;
            Session["TrainingDays"] = obj.TrainingDays;
            //  Session["Categories"] = obj.Categories;
            //   Session["Shift"] = obj.Shifts;
            Session["Lines"] = obj.Lines;
            return View(obj);

        }

        [HttpPost]
        public ActionResult UpdateDLTeamEmployeeForPending(TeamDLEmployeeViewModel model, HttpPostedFileBase VideoUpload)
        {
            String profilePic = string.Empty;
            string DirectPath = string.Empty;
            model.Dayss = (List<Day>)Session["Dayss"];
            model.Statuss = (List<Status>)Session["Status"];
            model.Zones = (List<Zone>)Session["Zones"];
            model.Stages = (List<Stage>)Session["Stagess"];
            model.Stations = (List<Station>)Session["Station"];
            model.Lines = (List<Line>)Session["Lines"];
            model.TrainingDays = (List<TrainingDays>)Session["TrainingDays"];
            model.Modules = (List<Module>)Session["Modules"];
            model.Shifts = (List<Shift>)Session["Shift"];
            model.Weekoffs = (List<Weekoff>)Session["Weekoff"];

            //if (!ModelState.IsValid)
            //    return View(model);

            if (VideoUpload != null)
            {
                string fileName = Path.GetFileName(VideoUpload.FileName);
                int fileSize = VideoUpload.ContentLength;
                int Size = fileSize / 1000;
                VideoUpload.SaveAs(Server.MapPath("~/VideoFileUpload/" + fileName));
                DirectPath = "~/VideoFileUpload/" + fileName;
            }

            if (VideoUpload != null)
            {
                MemoryStream target = new MemoryStream();
                VideoUpload.InputStream.CopyTo(target);
                byte[] data = target.ToArray();
                profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;
            }

            TeamEmployee objEmp = new TeamEmployee();
            objEmp.Id = model.Id;
            //objEmp.EmpName = model.EmpName;
            //objEmp.IdNo = model.IdNo;
            //objEmp.DateofJoiningg = model.DateofJoiningg;
            //objEmp.Basic = model.Basic;
            //objEmp.SopVideos = model.SopVideos;
            //objEmp.OnJobTraining = model.OnJobTraining;
            //if (Session["ARRTestResult"]==null)
            //{
            //    objEmp.ARRTestResult = model.ARRTestResult;
            //}
            //int resultt;

            if (Session["Shopfloor"] == null)
            {
                objEmp.Shopfloor = model.Shopfloor;
                //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);
            }
            else
            {
                objEmp.Shopfloor = Convert.ToInt32(Session["Shopfloor"]);
                //objEmp.ARRTestResult = model.ARRTestResult;
            }

            if (Session["FivesMarks"] == null)
            {
                objEmp.FivesMarks = model.FivesMarks;
                //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);
            }
            else
            {
                objEmp.FivesMarks = Convert.ToInt32(Session["FivesMarks"]);
                //objEmp.ARRTestResult = model.ARRTestResult;
            }

            //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);//model.ARRTestResult;
            //objEmp.LineId = model.LineId;
            //objEmp.StageId = model.StageId;
            objEmp.OjtDistribution = model.OjtDistribution;
            objEmp.StationId = model.StationId;
            objEmp.ModuleId = model.ModuleId;
            objEmp.SectionId = model.SectionId;
            objEmp.SopTraining = model.SopTraining;
            objEmp.SopTraining2 = model.SopTraining2;
            objEmp.CategoryId = model.CategoryId;
            objEmp.StageId = model.StageId;
            //objEmp.TrainingId = model.TrainingId;
            objEmp.IsActive = model.IsActive;
            objEmp.CreatedBy = Session["EmpNumber"].ToString();
            //objEmp.Image = profilePic;
            objEmp.ShiftId = model.ShiftId;
            objEmp.WeekoffId = model.WeekoffId;
            objEmp.OnJobTraining = model.OnJobTraining;
            objEmp.SopTheory = model.SopTheory;
            objEmp.ShopfloorTraining = model.ShopfloorTraining;
            objEmp.CustomerMILTraining = model.CustomerMILTraining;
            objEmp.QualityAlertTraining = model.QualityAlertTraining;
            objEmp.ESDTraining = model.ESDTraining;
            objEmp.FiveSTraining = model.FiveSTraining;
            objEmp.SafetyTraining = model.SafetyTraining;
            objEmp.FivesMarks = model.FivesMarks;
            objEmp.Shopfloor = model.Shopfloor;
            objEmp.ZoneId = model.ZoneId;
            objEmp.SopTheory = model.SopTheory;
            objEmp.DayId = model.DayId;
            objEmp.SopTheoryResult = model.SopTheoryResult;
            objEmp.SOPExamMarks = model.SOPExamMarks;
            objEmp.TrainingId = model.TrainingId;
            objEmp.TrainingIdd = model.TrainingIdd;

            //objEmp.SOPAssessmentMarks = model.SOPAssessmentMarks;
            //objEmp.WorkAssessmentMarks = model.WorkAssessmentMarks;
            //objEmp.CycleAssessment = model.CycleAssessment;

            int result = _objTemEmp.UpdateDLEmployees(objEmp, Session["EmpNumber"].ToString());

            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully  Created Employee";
                return RedirectToAction("DLEmpDetailsForPending");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create Assets!!!!");
            }

            return View(model);
        }

        [HttpPost]
        public ActionResult UpdateDLTeamEmployeeForFinish(TeamDLEmployeeViewModel model, HttpPostedFileBase VideoUpload)
        {
            String profilePic = string.Empty;
            string DirectPath = string.Empty;
            model.Dayss = (List<Day>)Session["Dayss"];
            model.Statuss = (List<Status>)Session["Status"];
            model.Zones = (List<Zone>)Session["Zones"];
            model.Stages = (List<Stage>)Session["Stagess"];
            model.Stations = (List<Station>)Session["Station"];
            model.Lines = (List<Line>)Session["Lines"];
            model.TrainingDays = (List<TrainingDays>)Session["TrainingDays"];
            model.Modules = (List<Module>)Session["Modules"];
            model.Shifts = (List<Shift>)Session["Shift"];
            model.Weekoffs = (List<Weekoff>)Session["Weekoff"];

            //if (!ModelState.IsValid)
            //    return View(model);

            if (VideoUpload != null)
            {
                string fileName = Path.GetFileName(VideoUpload.FileName);
                int fileSize = VideoUpload.ContentLength;
                int Size = fileSize / 1000;
                VideoUpload.SaveAs(Server.MapPath("~/VideoFileUpload/" + fileName));
                DirectPath = "~/VideoFileUpload/" + fileName;
            }

            if (VideoUpload != null)
            {
                MemoryStream target = new MemoryStream();
                VideoUpload.InputStream.CopyTo(target);
                byte[] data = target.ToArray();
                profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;
            }

            TeamEmployee objEmp = new TeamEmployee();
            objEmp.Id = model.Id;
            //objEmp.EmpName = model.EmpName;
            //objEmp.IdNo = model.IdNo;
            //objEmp.DateofJoiningg = model.DateofJoiningg;
            //objEmp.Basic = model.Basic;
            //objEmp.SopVideos = model.SopVideos;
            //objEmp.OnJobTraining = model.OnJobTraining;
            //if (Session["ARRTestResult"]==null)
            //{
            //    objEmp.ARRTestResult = model.ARRTestResult;
            //}
            //int resultt;

            if (Session["Shopfloor"] == null)
            {
                objEmp.Shopfloor = model.Shopfloor;
                //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);
            }
            else
            {
                objEmp.Shopfloor = Convert.ToInt32(Session["Shopfloor"]);
                //objEmp.ARRTestResult = model.ARRTestResult;
            }

            if (Session["FivesMarks"] == null)
            {
                objEmp.FivesMarks = model.FivesMarks;
                //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);
            }
            else
            {
                objEmp.FivesMarks = Convert.ToInt32(Session["FivesMarks"]);
                //objEmp.ARRTestResult = model.ARRTestResult;
            }

            //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);//model.ARRTestResult;
            objEmp.LineId = model.LineId;
            //objEmp.StageId = model.StageId;
            objEmp.OjtDistribution = model.OjtDistribution;
            objEmp.Station = model.Station;
            objEmp.ModuleId = model.ModuleId;
            objEmp.StageId = model.StageId;
            //objEmp.TrainingId = model.TrainingId;
            objEmp.IsActive = model.IsActive;
            objEmp.CreatedBy = Session["EmpNumber"].ToString();
            objEmp.Image = profilePic;
            objEmp.ShiftId = model.ShiftId;
            objEmp.WeekoffId = model.WeekoffId;
            objEmp.OnJobTraining = model.OnJobTraining;
            objEmp.SopTheory = model.SopTheory;
            objEmp.ShopfloorTraining = model.ShopfloorTraining;
            objEmp.CustomerMILTraining = model.CustomerMILTraining;
            objEmp.QualityAlertTraining = model.QualityAlertTraining;
            objEmp.ESDTraining = model.ESDTraining;
            objEmp.FiveSTraining = model.FiveSTraining;
            objEmp.SafetyTraining = model.SafetyTraining;
            objEmp.FivesMarks = model.FivesMarks;
            objEmp.Shopfloor = model.Shopfloor;
            objEmp.ZoneId = model.ZoneId;
            objEmp.SopTheory = model.SopTheory;
            objEmp.DayId = model.DayId;
            objEmp.SopTheoryResult = model.SopTheoryResult;
            objEmp.SOPExamMarks = model.SOPExamMarks;

            //objEmp.SOPAssessmentMarks = model.SOPAssessmentMarks;
            //objEmp.WorkAssessmentMarks = model.WorkAssessmentMarks;
            //objEmp.CycleAssessment = model.CycleAssessment;

            int result = _objTemEmp.UpdateDLEmployees(objEmp, Session["EmpNumber"].ToString());

            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully  Created Employee";
                return RedirectToAction("DLEmpDetailsForFinish");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create Assets!!!!");
            }

            return View(model);
        }

        [HttpPost]

        public ActionResult UpdateDLTeamEmployee(TeamDLEmployeeViewModel model, HttpPostedFileBase VideoUpload)
        {
            String profilePic = string.Empty;
            String DirectPath = string.Empty;

            model.Dayss = (List<Day>)Session["Dayss"];
            model.Statuss = (List<Status>)Session["Status"];
            model.Zones = (List<Zone>)Session["Zones"];
            model.Stages = (List<Stage>)Session["Stagess"];
            model.Stations = (List<Station>)Session["Station"];
            model.Lines = (List<Line>)Session["Lines"];
            model.TrainingDays = (List<TrainingDays>)Session["TrainingDays"];
            model.Modules = (List<Module>)Session["Modules"];
            model.Shifts = (List<Shift>)Session["Shift"];
            model.Weekoffs = (List<Weekoff>)Session["Weekoff"];

            //if (!ModelState.IsValid)
            //    return View(model);

            if (VideoUpload != null)
            {
                string fileName = Path.GetFileName(VideoUpload.FileName);
                int fileSize = VideoUpload.ContentLength;
                int Size = fileSize / 1000;
                VideoUpload.SaveAs(Server.MapPath("~/VideoFileUpload/" + fileName));
                DirectPath = "~/VideoFileUpload/" + fileName;
            }

            if (VideoUpload != null)
            {
                MemoryStream target = new MemoryStream();
                VideoUpload.InputStream.CopyTo(target);
                byte[] data = target.ToArray();
                profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;
            }

            TeamEmployee objEmp = new TeamEmployee();
            objEmp.Id = model.Id;
            //objEmp.EmpName = model.EmpName;
            //objEmp.IdNo = model.IdNo;
            //objEmp.DateofJoiningg = model.DateofJoiningg;
            //objEmp.Basic = model.Basic;
            //objEmp.SopVideos = model.SopVideos;
            //objEmp.OnJobTraining = model.OnJobTraining;
            //if (Session["ARRTestResult"]==null)
            //{
            //    objEmp.ARRTestResult = model.ARRTestResult;
            //}
            //int resultt;

            if (Session["Shopfloor"] == null)
            {
                objEmp.Shopfloor = model.Shopfloor;
                //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);
            }
            else
            {
                objEmp.Shopfloor = Convert.ToInt32(Session["Shopfloor"]);
                //objEmp.ARRTestResult = model.ARRTestResult;
            }

            if (Session["FivesMarks"] == null)
            {
                objEmp.FivesMarks = model.FivesMarks;
                //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);
            }
            else
            {
                objEmp.FivesMarks = Convert.ToInt32(Session["FivesMarks"]);
                //objEmp.ARRTestResult = model.ARRTestResult;
            }

            //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);//model.ARRTestResult;
            objEmp.LineId = model.LineId;
            //objEmp.StageId = model.StageId;
            objEmp.OjtDistribution = model.OjtDistribution;
            objEmp.Station = model.Station;
            objEmp.ModuleId = model.ModuleId;
            objEmp.StageId = model.StageId;
            //objEmp.TrainingId = model.TrainingId;
            objEmp.IsActive = model.IsActive;
            objEmp.CreatedBy = Session["EmpNumber"].ToString();
            objEmp.Image = profilePic;
            objEmp.ShiftId = model.ShiftId;
            objEmp.WeekoffId = model.WeekoffId;
            objEmp.OnJobTraining = model.OnJobTraining;
            objEmp.SopTheory = model.SopTheory;
            objEmp.ShopfloorTraining = model.ShopfloorTraining;
            objEmp.CustomerMILTraining = model.CustomerMILTraining;
            objEmp.QualityAlertTraining = model.QualityAlertTraining;
            objEmp.ESDTraining = model.ESDTraining;
            objEmp.FiveSTraining = model.FiveSTraining;
            objEmp.SafetyTraining = model.SafetyTraining;
            objEmp.FivesMarks = model.FivesMarks;
            objEmp.Shopfloor = model.Shopfloor;
            objEmp.ZoneId = model.ZoneId;
            objEmp.SopTheory = model.SopTheory;
            objEmp.DayId = model.DayId;
            objEmp.SopTheoryResult = model.SopTheoryResult;
            objEmp.SOPExamMarks = model.SOPExamMarks;

            //objEmp.SOPAssessmentMarks = model.SOPAssessmentMarks;
            //objEmp.WorkAssessmentMarks = model.WorkAssessmentMarks;
            //objEmp.CycleAssessment = model.CycleAssessment;

            int result = _objTemEmp.UpdateDLEmployees(objEmp, Session["EmpNumber"].ToString());

            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully  Created Employee";
                return RedirectToAction("DLEmpDetails");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create Assets!!!!");
            }

            return View(model);
        }

        [HttpGet]
        public ActionResult DLEmpDetailsForPending()
        {
            ReportViewModel objmodel = new ReportViewModel();
            objmodel.dtReports = new DataTable();
            //objmodel.Stages = _objTemEmp.GetStages();
            //Session["Stage"] = objmodel.Stages;
            objmodel.Stations = _objTemEmp.GetStations();
            //objmodel.c = _objTemEmp.GetStations();
            //Session["Station"] = objmodel.Stations;
            //objmodel.Statuss = _objTemEmp.GetStatus();
            //Session["Status"] = objmodel.Statuss;
            objmodel.IsActive = true;
            return View(objmodel);
        }

        [HttpPost]
        public ActionResult DLEmpDetailsForPending(ReportViewModel modelReport, string commad)
        {
            //modelReport.Stages = (List<Stage>)Session["Stage"];
            //modelReport.Stations = (List<Station>)Session["Station"];
            //modelReport.Statuss = (List<Status>)Session["Status"];
            modelReport.dtReports = _objTemEmp.GetDLMasterEmpDetailsForpending(modelReport.LineId, modelReport.EmployeeId, modelReport.IsActive, modelReport.CategoryId, modelReport.ShiftId);
            return View(modelReport);
        }

        [HttpGet]
        public ActionResult EditDLTeamEmployeeForPending(int DLEmpId)
        {

            TeamDLEmployeeViewModel obj = new TeamDLEmployeeViewModel();
            DataTable dt = _objTemEmp.GetDLEmpDetailsByIdForPending(DLEmpId);
            foreach (DataRow dr in dt.Rows)
            {


                obj = new TeamDLEmployeeViewModel
                {

                    Id = dr["DLEmpId"] != DBNull.Value ? Convert.ToInt16(dr["DLEmpId"]) : 0,
                    EmpName = dr["EmpName"] != DBNull.Value ? dr["EmpName"].ToString() : string.Empty,
                    IdNo = dr["IdNo"] != DBNull.Value ? dr["IdNo"].ToString() : string.Empty,
                    //DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? Convert.ToDateTime(dr["DateofJoining"]).ToString("dd-MM-yyyy") : string.Empty,
                    DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? dr["DateofJoining"].ToString() : string.Empty,
                    DayId = dr["DayId"] != DBNull.Value ? Convert.ToInt16(dr["DayId"]) : 0,
                    //OnJobTraining = dr["Stage1"] != DBNull.Value ? Convert.ToInt16(dr["Stage1"]) : 0,
                    StageId = dr["Stage1"] != DBNull.Value ? Convert.ToInt16(dr["Stage1"]) : 0,
                    SopTheory = dr["SopTheory"] != DBNull.Value ? Convert.ToInt16(dr["SopTheory"]) : 0,
                    SOPExamMarks = dr["SOPExamMarks"] != DBNull.Value ? Convert.ToInt16(dr["SOPExamMarks"]) : 0,
                    SopTheoryResult = dr["SopTheoryResult"] != DBNull.Value ? dr["SopTheoryResult"].ToString() : string.Empty,

                    CableCuttingMarks = dr["CableCuttingMarks"] != DBNull.Value ? Convert.ToInt16(dr["CableCuttingMarks"]) : 0,
                    CHIMarks = dr["CHIMarks"] != DBNull.Value ? Convert.ToInt16(dr["CHIMarks"]) : 0,
                    FourSideMarks = dr["FourSideMarks"] != DBNull.Value ? Convert.ToInt16(dr["FourSideMarks"]) : 0,
                    WireCombMarks = dr["WireCombMarks"] != DBNull.Value ? Convert.ToInt16(dr["WireCombMarks"]) : 0,


                    //NewlyAdded
                    OSMarks = dr["OSMarks"] != DBNull.Value ? Convert.ToInt16(dr["OSMarks"]) : 0,
                    HBMarks = dr["HBMarks"] != DBNull.Value ? Convert.ToInt16(dr["HBMarks"]) : 0,
                    InnerMoldMarks = dr["InnerMoldMarks"] != DBNull.Value ? Convert.ToInt16(dr["InnerMoldMarks"]) : 0,
                    ShellCrimpMarks = dr["ShellCrimpMarks"] != DBNull.Value ? Convert.ToInt16(dr["ShellCrimpMarks"]) : 0,
                    KeptonMarks = dr["KeptonMarks"] != DBNull.Value ? Convert.ToInt16(dr["KeptonMarks"]) : 0,
                    //NewlyAdded

                    //261125
                    FacePlateMarks = dr["FacePlateMarks"] != DBNull.Value ? Convert.ToInt16(dr["FacePlateMarks"]) : 0,
                    ATEMarks = dr["ATEMarks"] != DBNull.Value ? Convert.ToInt16(dr["ATEMarks"]) : 0,
                    AOIMarks = dr["AOIMarks"] != DBNull.Value ? Convert.ToInt16(dr["AOIMarks"]) : 0,
                    MeasurementMarks = dr["MeasurementMarks"] != DBNull.Value ? Convert.ToInt16(dr["MeasurementMarks"]) : 0,
                    HankingMarks = dr["HankingMarks"] != DBNull.Value ? Convert.ToInt16(dr["HankingMarks"]) : 0,
                    APPTestMarks = dr["APPTestMarks"] != DBNull.Value ? Convert.ToInt16(dr["APPTestMarks"]) : 0,
                    Cosmetic01Marks = dr["Cosmetic01Marks"] != DBNull.Value ? Convert.ToInt16(dr["Cosmetic01Marks"]) : 0,
                    PCAMarks = dr["PCAMarks"] != DBNull.Value ? Convert.ToInt16(dr["PCAMarks"]) : 0,
                    Cosmetic02Marks = dr["PCAMarks"] != DBNull.Value ? Convert.ToInt16(dr["Cosmetic02Marks"]) : 0,
                    PackingMarks = dr["PackingMarks"] != DBNull.Value ? Convert.ToInt16(dr["PackingMarks"]) : 0,
                    //261125
                    //Basic = dr["Basic"] != DBNull.Value ? Convert.ToInt16(dr["Basic"]) : 0,
                    //SopVideos = dr["SopVideos"] != DBNull.Value ? Convert.ToInt16(dr["SopVideos"]) : 0,
                    OnJobTraining = dr["OnJobTraining"] != DBNull.Value ? Convert.ToInt16(dr["OnJobTraining"]) : 0,
                    //ARRTestResult = dr["ARRTestResult"] != DBNull.Value ? Convert.ToInt16(dr["ARRTestResult"]) : 0,
                    ShopfloorTraining = dr["ShopfloorTraining"] != DBNull.Value ? Convert.ToInt16(dr["ShopfloorTraining"]) : 0,
                    SopTraining = dr["SopTraining"] != DBNull.Value ? Convert.ToInt16(dr["SopTraining"]) : 0,
                    SopTraining2 = dr["SopTraining2"] != DBNull.Value ? Convert.ToInt16(dr["SopTraining2"]) : 0,
                    FiveSTraining = dr["FiveSTraining"] != DBNull.Value ? Convert.ToInt16(dr["FiveSTraining"]) : 0,
                    Image = dr["Image"] != DBNull.Value ? dr["Image"].ToString() : "0",
                    ProjectId = dr["ProjectId"] != DBNull.Value ? Convert.ToInt16(dr["ProjectId"]) : 0,
                    ESDTraining = dr["ESDTraining"] != DBNull.Value ? Convert.ToInt16(dr["ESDTraining"]) : 0,
                    SafetyTraining = dr["SafetyTraining"] != DBNull.Value ? Convert.ToInt16(dr["SafetyTraining"]) : 0,
                    CustomerMILTraining = dr["CustomerMILTraining"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILTraining"]) : 0,
                    QualityAlertTraining = dr["QualityAlertTraining"] != DBNull.Value ? Convert.ToInt16(dr["QualityAlertTraining"]) : 0,
                    Shopfloor = dr["Shopfloor"] != DBNull.Value ? Convert.ToInt16(dr["Shopfloor"]) : 0,
                    SafetyMarks = dr["SafetyMarks"] != DBNull.Value ? Convert.ToInt16(dr["SafetyMarks"]) : 0,
                    CustomerMILMarks = dr["CustomerMILMarks"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILMarks"]) : 0,
                    //CustomerMILMarks = dr["CustomerMILMarks"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILMarks"]) : 0,
                    //Session["Shopfloor"] = Shopfloor,
                    FivesMarks = dr["FivesMarks"] != DBNull.Value ? Convert.ToInt16(dr["FivesMarks"]) : 0,
                    ESDMarks = dr["ESDMarks"] != DBNull.Value ? Convert.ToInt16(dr["ESDMarks"]) : 0,
                    //Session["ARRTestResult"] = ARRTestResult,
                    LineId = dr["Line"] != DBNull.Value ? Convert.ToInt16(dr["Line"]) : 0,
                    //Station = dr["Station"] != DBNull.Value ? Convert.ToInt16(dr["Station"]) : 0,
                    OjtDistribution = dr["OjtDistribution"] != DBNull.Value && Convert.ToBoolean(dr["OjtDistribution"]),
                    TrainingId = dr["TrainingDaysId"] != DBNull.Value ? Convert.ToInt16(dr["TrainingDaysId"]) : 0,
                    ModuleId = dr["ModuleId"] != DBNull.Value ? Convert.ToInt16(dr["ModuleId"]) : 0,
                    IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]),
                    ShiftId = dr["ShiftId"] != DBNull.Value ? Convert.ToInt16(dr["ShiftId"]) : 0,
                    WeekoffId = dr["WeekoffId"] != DBNull.Value ? Convert.ToInt16(dr["WeekoffId"]) : 0,
                    //ShopfloorTraining = dr["ShopfloorTraining"] != DBNull.Value ? Convert.ToInt16(dr["ShopfloorTraining"]) : 0,
                    //CustomerMILTraining = dr["CustomerMILTraining"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILTraining"]) : 0,
                    //QualityAlertTraining = dr["QualityAlertTraining"] != DBNull.Value ? Convert.ToInt16(dr["QualityAlertTraining"]) : 0
                    ZoneId = dr["ZoneId"] != DBNull.Value ? Convert.ToInt16(dr["ZoneId"]) : 0,
                    StationId = dr["StationId"] != DBNull.Value ? Convert.ToInt16(dr["StationId"]) : 0,
                    WorkAssessmentMarks = dr["WorkAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["WorkAssessmentMarks"]) : 0,
                    SOPAssessmentMarks = dr["SOPAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["SOPAssessmentMarks"]) : 0,
                    CycleAssessment = dr["CycleAssessment"] != DBNull.Value ? Convert.ToInt16(dr["CycleAssessment"]) : 0,
                    CommonAssessmentMarks = dr["CommonAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["CommonAssessmentMarks"]) : 0,

                    CategoryId = dr["CategoryId"] != DBNull.Value ? Convert.ToInt16(dr["CategoryId"]) : 0,
                    SectionId = dr["SectionId"] != DBNull.Value ? Convert.ToInt16(dr["SectionId"]) : 0,

                    PEBagAssembly = dr["PEBagAssembly"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssembly"]) : 0,
                    PEBagAssemblyMIL = dr["PEBagAssemblyMIL"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssemblyMIL"]) : 0,
                    PEBagAssemblyQuality = dr["PEBagAssemblyQuality"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssemblyQuality"]) : 0,
                    ARRSOPProcessMarks = dr["ARRSOPProcessMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRSOPProcessMarks"]) : 0,
                    ARRWorkQualityMarks = dr["ARRWorkQualityMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRWorkQualityMarks"]) : 0,
                    ARRCycleTimeMarks = dr["ARRCycleTimeMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRCycleTimeMarks"]) : 0,
                    TrainingIdd = dr["TrainingDaysIdd"] != DBNull.Value ? Convert.ToInt16(dr["TrainingDaysIdd"]) : 0

                    //Station = dr["Station"] != DBNull.Value ? Convert.ToInt16(dr["Station"]) : 0,
                };

            }
            Session["ShiftId"] = obj.ShiftId;
            Session["SopTraining"] = obj.SopTraining;
            Session["SopTraining2"] = obj.SopTraining2;
            Session["WeekoffId"] = obj.WeekoffId;
            Session["ShopfloorTraining"] = obj.ShopfloorTraining;
            Session["FiveSTraining"] = obj.FiveSTraining;
            Session["ESDTraining"] = obj.ESDTraining;
            Session["CustomerMILTraining"] = obj.CustomerMILTraining;
            Session["QualityAlertTraining"] = obj.QualityAlertTraining;
            Session["SafetyTraining"] = obj.SafetyTraining;
            Session["SopTheory"] = obj.SopTheory;
            Session["OnJobTraining"] = obj.OnJobTraining;
            // Session["FiveSTraining"] = obj;
            obj.Lines = _objAsset.GetLine();
            obj.Projects = _objAsset.GetProject();
            //   obj.Shifts = _objTemEmp.GetShift();
            //   obj.Categories = _objTemEmp.GetCategoty();

            //if ((int?)Session["WeekoffId"] > 0)
            //{
            //    // obj.Statuss = _objTemEmp.GetStatus();
            //    obj.WeekoffId = (int)Session["WeekoffId"];
            //}
            //else
            //{
            //    obj.Weekoffs = _objTemEmp.GetWeekoff();
            //    if (obj.Statuss != null && obj.Weekoffs.Count >= 2)
            //    {
            //        obj.WeekoffId = obj.Weekoffs[1].WeekoffId;  // 2nd value in list
            //    }
            //}

            //if ((int?)Session["ShiftId"] > 0)
            //{
            //    // obj.Statuss = _objTemEmp.GetStatus();
            //    obj.ShiftId = (int)Session["ShiftId"];
            //}
            //else
            //{
            //    obj.Shifts = _objTemEmp.GetShift();
            //    if (obj.Shifts != null && obj.Shifts.Count >= 2)
            //    {
            //        obj.ShiftId = obj.Shifts[1].ShiftId;  // 2nd value in list
            //    }
            //}


            if ((int?)Session["SopTraining"] > 0)
            {
                // obj.Statuss = _objTemEmp.GetStatus();
                obj.SopTraining = (int)Session["SopTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTraining2"] > 0)
            {
                // obj.Statuss = _objTemEmp.GetStatus();
                obj.SopTraining2 = (int)Session["SopTraining2"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTraining2 = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["CustomerMILTraining"] > 0)
            {
                // obj.Statuss = _objTemEmp.GetStatus();
                obj.CustomerMILTraining = (int)Session["CustomerMILTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.CustomerMILTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["QualityAlertTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.QualityAlertTraining = (int)Session["QualityAlertTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.QualityAlertTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SafetyTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.SafetyTraining = (int)Session["SafetyTraining"];
            }
            else
            {

                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SafetyTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTheory"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.SopTheory = (int)Session["SopTheory"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTheory = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["OnJobTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.OnJobTraining = (int)Session["OnJobTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.OnJobTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int)Session["ShopfloorTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.ShopfloorTraining = (int)Session["ShopfloorTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ShopfloorTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["FiveSTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.FiveSTraining = (int)Session["FiveSTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.FiveSTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ESDTraining"] > 0)
            {
                obj.ESDTraining = (int)Session["ESDTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ESDTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            //obj.Stages = new List<Stage>();

            obj.Stages = _objTemEmp.GetStages();
            //obj.Stations = _objTemEmp.GetStations();
            obj.Dayss = _objTemEmp.GetDays();
            obj.Zones = _objTeamEmp.GetZones();
            obj.TrainingDays = _objTemEmp.GetTrainingDays();
            obj.TrainingDayss = _objTemEmp.GetTrainingDays();
            obj.Modules = _objTemEmp.GetModules();
            obj.Shifts = _objTemEmp.GetShift();
            obj.Statuss = _objTemEmp.GetStatus();
            obj.Weekoffs = _objTemEmp.GetWeekoff();
            if (obj.Shopfloor != 0)
            {
                Session["Shopfloor"] = obj.Shopfloor;
            }

            if (obj.FivesMarks != 0)
            {
                Session["FivesMarks"] = obj.FivesMarks;
            }
            Session["Days"] = obj.Dayss;
            Session["Zones"] = obj.Zones;
            Session["Status"] = obj.Statuss;
            Session["Stagess"] = obj.Stages;
            Session["Station"] = obj.Stations;
            Session["Modules"] = obj.Modules;
            Session["Shift"] = obj.Shifts;
            Session["Weekoff"] = obj.Weekoffs;
            Session["TrainingDays"] = obj.TrainingDays;
            Session["TrainingDayss"] = obj.TrainingDayss;
            //  Session["Categories"] = obj.Categories;
            //   Session["Shift"] = obj.Shifts;
            Session["Lines"] = obj.Lines;

            //Hemanth
            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;
            //obj.Modules = new List<DataObjectLayer.Module>();
            //Session["Module"] = obj.Modules;

            //Testing
            // Populate Section dropdown always
            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;

            // Dynamically fetch Modules only if SectionId > 0
            if (obj.SectionId > 0)
            {
                DataTable moduleDt = _objTeamEmpDal.GetModuleBySection(obj.SectionId);
                obj.Modules = moduleDt.DataTableToList<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }
            else
            {
                obj.Modules = new List<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }

            // Dynamically fetch Stations only if ModuleId > 0
            if (obj.ModuleId > 0)
            {
                DataTable stationDt = _objTeamEmpDal.GetStationByModule(obj.ModuleId);
                obj.Stations = stationDt.DataTableToList<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }
            else
            {
                obj.Stations = new List<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }

            // Dynamically fetch Categories only if StationId > 0
            if (obj.StationId > 0)
            {
                DataTable categoryDt = _objTeamEmpDal.GetCategoryByStation(obj.StationId);
                obj.Categories = categoryDt.DataTableToList<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }
            else
            {
                obj.Categories = new List<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }

            return View(obj);

        }





        //[HttpPost]
        //public ActionResult DownloadPPT(string fileName)
        //{
        //    string fullPath = Path.Combine(Server.MapPath("~/UploadPPt/"), fileName);
        //    byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);
        //    return File(fileBytes, "application/vnd.openxmlformats-officedocument.presentationml.presentation", fileName);
        //}

        // Controller (PptController.cs)

        //public FileResult GetPPTFile(string fileName)
        //{
        //    // ~/UploadPPt is your real folder
        //    string filePath = Path.Combine(Server.MapPath("~/UploadPdf"), fileName);

        //    // application/vnd.ms-powerpoint  → .ppt (legacy)
        //    // application/vnd.openxmlformats-officedocument.presentationml.presentation → .pptx
        //    string mime =
        //        Path.GetExtension(fileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
        //            ? "application/vnd.ms-powerpoint"
        //            : "application/vnd.openxmlformats-officedocument.presentationml.presentation";

        //    return File(filePath, mime);
        //}

        //public FileResult GetPPTFile(string fileName)
        //{
        //    // 1. Resolve the file on disk
        //    var filePath = Path.Combine(Server.MapPath("~/UploadPdf"), fileName);

        //    // 2. Choose the correct MIME type
        //    string mime;
        //    switch (Path.GetExtension(fileName).ToLowerInvariant())
        //    {
        //        case ".pdf":
        //            mime = "application/pdf";                                           
        //            break;
        //        case ".ppt":
        //            mime = "application/vnd.ms-powerpoint";                             
        //            break;
        //        case ".pptx":
        //            mime = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
        //            break;
        //        default:
        //            mime = "application/octet-stream";
        //            break;
        //    }

        //    // 3. Return the file WITHOUT a “download‑filename” parameter
        //    //    → no Content‑Disposition: attachment → browser will display if it can
        //    return File(filePath, mime);   // FilePathResult
        //}



        [HttpGet]
        public ActionResult DLEmpDetailsForFinish()
        {
            ReportViewModel objmodel = new ReportViewModel();
            objmodel.dtReports = new DataTable();
            //objmodel.Stages = _objTemEmp.GetStages();
            //Session["Stage"] = objmodel.Stages;
            //objmodel.Stations = _objTemEmp.GetStations();
            //Session["Station"] = objmodel.Stations;
            //objmodel.Statuss = _objTemEmp.GetStatus();
            //Session["Status"] = objmodel.Statuss;
            objmodel.IsActive = true;
            return View(objmodel);
        }

        [HttpPost]
        public ActionResult DLEmpDetailsForFinish(ReportViewModel modelReport, string commad)
        {
            //modelReport.Stages = (List<Stage>)Session["Stage"];
            //modelReport.Stations = (List<Station>)Session["Station"];
            //modelReport.Statuss = (List<Status>)Session["Status"];
            modelReport.dtReports = _objTemEmp.GetDLMasterEmpDetailsForFinish(modelReport.LineId, modelReport.EmployeeId, modelReport.IsActive, modelReport.CategoryId, modelReport.ShiftId);
            return View(modelReport);
        }

        [HttpGet]
        public ActionResult EditDLTeamEmployeeForFinish(int DLEmpId)
        {

            TeamDLEmployeeViewModel obj = new TeamDLEmployeeViewModel();
            DataTable dt = _objTemEmp.GetDLEmpDetailsByIdForFinish(DLEmpId);
            foreach (DataRow dr in dt.Rows)
            {


                obj = new TeamDLEmployeeViewModel
                {

                    Id = dr["DLEmpId"] != DBNull.Value ? Convert.ToInt16(dr["DLEmpId"]) : 0,
                    EmpName = dr["EmpName"] != DBNull.Value ? dr["EmpName"].ToString() : string.Empty,
                    IdNo = dr["IdNo"] != DBNull.Value ? dr["IdNo"].ToString() : string.Empty,
                    //DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? Convert.ToDateTime(dr["DateofJoining"]).ToString("dd-MM-yyyy") : string.Empty,
                    DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? dr["DateofJoining"].ToString() : string.Empty,
                    DayId = dr["DayId"] != DBNull.Value ? Convert.ToInt16(dr["DayId"]) : 0,
                    //OnJobTraining = dr["Stage1"] != DBNull.Value ? Convert.ToInt16(dr["Stage1"]) : 0,
                    StageId = dr["Stage1"] != DBNull.Value ? Convert.ToInt16(dr["Stage1"]) : 0,
                    SopTheory = dr["SopTheory"] != DBNull.Value ? Convert.ToInt16(dr["SopTheory"]) : 0,
                    SOPExamMarks = dr["SOPExamMarks"] != DBNull.Value ? Convert.ToInt16(dr["SOPExamMarks"]) : 0,
                    SopTheoryResult = dr["SopTheoryResult"] != DBNull.Value ? dr["SopTheoryResult"].ToString() : string.Empty,
                    CableCuttingMarks = dr["CableCuttingMarks"] != DBNull.Value ? Convert.ToInt16(dr["CableCuttingMarks"]) : 0,

                    //Newly Added
                    KeptonMarks = dr["KeptonMarks"] != DBNull.Value ? Convert.ToInt16(dr["KeptonMarks"]) : 0,
                    HBMarks = dr["HBMarks"] != DBNull.Value ? Convert.ToInt16(dr["HBMarks"]) : 0,
                    OSMarks = dr["OSMarks"] != DBNull.Value ? Convert.ToInt16(dr["OSMarks"]) : 0,
                    InnerMoldMarks = dr["InnerMoldMarks"] != DBNull.Value ? Convert.ToInt16(dr["InnerMoldMarks"]) : 0,
                    ShellCrimpMarks = dr["ShellCrimpMarks"] != DBNull.Value ? Convert.ToInt16(dr["ShellCrimpMarks"]) : 0,
                    //Newly Added
                    //261125
                    FacePlateMarks = dr["FacePlateMarks"] != DBNull.Value ? Convert.ToInt16(dr["FacePlateMarks"]) : 0,
                    ATEMarks = dr["ATEMarks"] != DBNull.Value ? Convert.ToInt16(dr["ATEMarks"]) : 0,
                    AOIMarks = dr["AOIMarks"] != DBNull.Value ? Convert.ToInt16(dr["AOIMarks"]) : 0,
                    MeasurementMarks = dr["MeasurementMarks"] != DBNull.Value ? Convert.ToInt16(dr["MeasurementMarks"]) : 0,
                    HankingMarks = dr["HankingMarks"] != DBNull.Value ? Convert.ToInt16(dr["HankingMarks"]) : 0,
                    APPTestMarks = dr["APPTestMarks"] != DBNull.Value ? Convert.ToInt16(dr["APPTestMarks"]) : 0,
                    Cosmetic01Marks = dr["Cosmetic01Marks"] != DBNull.Value ? Convert.ToInt16(dr["Cosmetic01Marks"]) : 0,
                    PCAMarks = dr["PCAMarks"] != DBNull.Value ? Convert.ToInt16(dr["PCAMarks"]) : 0,
                    Cosmetic02Marks = dr["PCAMarks"] != DBNull.Value ? Convert.ToInt16(dr["Cosmetic02Marks"]) : 0,
                    PackingMarks = dr["PackingMarks"] != DBNull.Value ? Convert.ToInt16(dr["PackingMarks"]) : 0,
                    //261125
                    //Basic = dr["Basic"] != DBNull.Value ? Convert.ToInt16(dr["Basic"]) : 0,
                    //SopVideos = dr["SopVideos"] != DBNull.Value ? Convert.ToInt16(dr["SopVideos"]) : 0,
                    OnJobTraining = dr["OnJobTraining"] != DBNull.Value ? Convert.ToInt16(dr["OnJobTraining"]) : 0,
                    //ARRTestResult = dr["ARRTestResult"] != DBNull.Value ? Convert.ToInt16(dr["ARRTestResult"]) : 0,
                    ShopfloorTraining = dr["ShopfloorTraining"] != DBNull.Value ? Convert.ToInt16(dr["ShopfloorTraining"]) : 0,
                    SopTraining = dr["SopTraining"] != DBNull.Value ? Convert.ToInt16(dr["SopTraining"]) : 0,
                    SopTraining2 = dr["SopTraining2"] != DBNull.Value ? Convert.ToInt16(dr["SopTraining2"]) : 0,
                    FiveSTraining = dr["FiveSTraining"] != DBNull.Value ? Convert.ToInt16(dr["FiveSTraining"]) : 0,
                    Image = dr["Image"] != DBNull.Value ? dr["Image"].ToString() : "0",
                    ProjectId = dr["ProjectId"] != DBNull.Value ? Convert.ToInt16(dr["ProjectId"]) : 0,
                    ESDTraining = dr["ESDTraining"] != DBNull.Value ? Convert.ToInt16(dr["ESDTraining"]) : 0,
                    SafetyTraining = dr["SafetyTraining"] != DBNull.Value ? Convert.ToInt16(dr["SafetyTraining"]) : 0,
                    CustomerMILTraining = dr["CustomerMILTraining"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILTraining"]) : 0,
                    QualityAlertTraining = dr["QualityAlertTraining"] != DBNull.Value ? Convert.ToInt16(dr["QualityAlertTraining"]) : 0,
                    Shopfloor = dr["Shopfloor"] != DBNull.Value ? Convert.ToInt16(dr["Shopfloor"]) : 0,
                    SafetyMarks = dr["SafetyMarks"] != DBNull.Value ? Convert.ToInt16(dr["SafetyMarks"]) : 0,
                    CustomerMILMarks = dr["CustomerMILMarks"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILMarks"]) : 0,
                    //CustomerMILMarks = dr["CustomerMILMarks"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILMarks"]) : 0,
                    //Session["Shopfloor"] = Shopfloor,
                    FivesMarks = dr["FivesMarks"] != DBNull.Value ? Convert.ToInt16(dr["FivesMarks"]) : 0,
                    ESDMarks = dr["ESDMarks"] != DBNull.Value ? Convert.ToInt16(dr["ESDMarks"]) : 0,
                    //Session["ARRTestResult"] = ARRTestResult,
                    LineId = dr["Line"] != DBNull.Value ? Convert.ToInt16(dr["Line"]) : 0,
                    //Station = dr["Station"] != DBNull.Value ? Convert.ToInt16(dr["Station"]) : 0,
                    OjtDistribution = dr["OjtDistribution"] != DBNull.Value && Convert.ToBoolean(dr["OjtDistribution"]),
                    TrainingId = dr["TrainingDaysId"] != DBNull.Value ? Convert.ToInt16(dr["TrainingDaysId"]) : 0,
                    ModuleId = dr["ModuleId"] != DBNull.Value ? Convert.ToInt16(dr["ModuleId"]) : 0,
                    IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]),
                    ShiftId = dr["ShiftId"] != DBNull.Value ? Convert.ToInt16(dr["ShiftId"]) : 0,
                    WeekoffId = dr["WeekoffId"] != DBNull.Value ? Convert.ToInt16(dr["WeekoffId"]) : 0,
                    //ShopfloorTraining = dr["ShopfloorTraining"] != DBNull.Value ? Convert.ToInt16(dr["ShopfloorTraining"]) : 0,
                    //CustomerMILTraining = dr["CustomerMILTraining"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILTraining"]) : 0,
                    //QualityAlertTraining = dr["QualityAlertTraining"] != DBNull.Value ? Convert.ToInt16(dr["QualityAlertTraining"]) : 0
                    ZoneId = dr["ZoneId"] != DBNull.Value ? Convert.ToInt16(dr["ZoneId"]) : 0,
                    StationId = dr["StationId"] != DBNull.Value ? Convert.ToInt16(dr["StationId"]) : 0,
                    WorkAssessmentMarks = dr["WorkAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["WorkAssessmentMarks"]) : 0,
                    SOPAssessmentMarks = dr["SOPAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["SOPAssessmentMarks"]) : 0,
                    CycleAssessment = dr["CycleAssessment"] != DBNull.Value ? Convert.ToInt16(dr["CycleAssessment"]) : 0,
                    CommonAssessmentMarks = dr["CommonAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["CommonAssessmentMarks"]) : 0,

                    CategoryId = dr["CategoryId"] != DBNull.Value ? Convert.ToInt16(dr["CategoryId"]) : 0,
                    SectionId = dr["SectionId"] != DBNull.Value ? Convert.ToInt16(dr["SectionId"]) : 0,

                    PEBagAssembly = dr["PEBagAssembly"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssembly"]) : 0,
                    PEBagAssemblyMIL = dr["PEBagAssemblyMIL"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssemblyMIL"]) : 0,
                    PEBagAssemblyQuality = dr["PEBagAssemblyQuality"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssemblyQuality"]) : 0,
                    ARRSOPProcessMarks = dr["ARRSOPProcessMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRSOPProcessMarks"]) : 0,
                    ARRWorkQualityMarks = dr["ARRWorkQualityMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRWorkQualityMarks"]) : 0,
                    ARRCycleTimeMarks = dr["ARRCycleTimeMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRCycleTimeMarks"]) : 0,
                    TrainingIdd = dr["TrainingDaysIdd"] != DBNull.Value ? Convert.ToInt16(dr["TrainingDaysIdd"]) : 0

                    //Station = dr["Station"] != DBNull.Value ? Convert.ToInt16(dr["Station"]) : 0,
                };

            }
            Session["ShiftId"] = obj.ShiftId;
            Session["SopTraining"] = obj.SopTraining;
            Session["SopTraining2"] = obj.SopTraining2;
            Session["WeekoffId"] = obj.WeekoffId;
            Session["ShopfloorTraining"] = obj.ShopfloorTraining;
            Session["FiveSTraining"] = obj.FiveSTraining;
            Session["ESDTraining"] = obj.ESDTraining;
            Session["CustomerMILTraining"] = obj.CustomerMILTraining;
            Session["QualityAlertTraining"] = obj.QualityAlertTraining;
            Session["SafetyTraining"] = obj.SafetyTraining;
            Session["SopTheory"] = obj.SopTheory;
            Session["OnJobTraining"] = obj.OnJobTraining;
            // Session["FiveSTraining"] = obj;
            obj.Lines = _objAsset.GetLine();
            obj.Projects = _objAsset.GetProject();



            if ((int?)Session["SopTraining"] > 0)
            {
                // obj.Statuss = _objTemEmp.GetStatus();
                obj.SopTraining = (int)Session["SopTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTraining2"] > 0)
            {
                // obj.Statuss = _objTemEmp.GetStatus();
                obj.SopTraining2 = (int)Session["SopTraining2"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTraining2 = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["CustomerMILTraining"] > 0)
            {
                // obj.Statuss = _objTemEmp.GetStatus();
                obj.CustomerMILTraining = (int)Session["CustomerMILTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.CustomerMILTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["QualityAlertTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.QualityAlertTraining = (int)Session["QualityAlertTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.QualityAlertTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SafetyTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.SafetyTraining = (int)Session["SafetyTraining"];
            }
            else
            {

                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SafetyTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTheory"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.SopTheory = (int)Session["SopTheory"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTheory = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["OnJobTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.OnJobTraining = (int)Session["OnJobTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.OnJobTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int)Session["ShopfloorTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.ShopfloorTraining = (int)Session["ShopfloorTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ShopfloorTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["FiveSTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.FiveSTraining = (int)Session["FiveSTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.FiveSTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ESDTraining"] > 0)
            {
                obj.ESDTraining = (int)Session["ESDTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ESDTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            //obj.Stages = new List<Stage>();

            obj.Stages = _objTemEmp.GetStages();
            //obj.Stations = _objTemEmp.GetStations();
            obj.Dayss = _objTemEmp.GetDays();
            obj.Zones = _objTeamEmp.GetZones();
            obj.TrainingDays = _objTemEmp.GetTrainingDays();
            obj.TrainingDayss = _objTemEmp.GetTrainingDays();
            obj.Modules = _objTemEmp.GetModules();
            obj.Shifts = _objTemEmp.GetShift();
            obj.Statuss = _objTemEmp.GetStatus();
            obj.Weekoffs = _objTemEmp.GetWeekoff();
            if (obj.Shopfloor != 0)
            {
                Session["Shopfloor"] = obj.Shopfloor;
            }

            if (obj.FivesMarks != 0)
            {
                Session["FivesMarks"] = obj.FivesMarks;
            }
            Session["Days"] = obj.Dayss;
            Session["Zones"] = obj.Zones;
            Session["Status"] = obj.Statuss;
            Session["Stagess"] = obj.Stages;
            Session["Station"] = obj.Stations;
            Session["Modules"] = obj.Modules;
            Session["Shift"] = obj.Shifts;
            Session["Weekoff"] = obj.Weekoffs;
            Session["TrainingDays"] = obj.TrainingDays;
            Session["TrainingDayss"] = obj.TrainingDayss;
            //  Session["Categories"] = obj.Categories;
            //   Session["Shift"] = obj.Shifts;
            Session["Lines"] = obj.Lines;

            //Hemanth
            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;
            //obj.Modules = new List<DataObjectLayer.Module>();
            //Session["Module"] = obj.Modules;

            //Testing
            // Populate Section dropdown always
            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;

            // Dynamically fetch Modules only if SectionId > 0
            if (obj.SectionId > 0)
            {
                DataTable moduleDt = _objTeamEmpDal.GetModuleBySection(obj.SectionId);
                obj.Modules = moduleDt.DataTableToList<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }
            else
            {
                obj.Modules = new List<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }

            // Dynamically fetch Stations only if ModuleId > 0
            if (obj.ModuleId > 0)
            {
                DataTable stationDt = _objTeamEmpDal.GetStationByModule(obj.ModuleId);
                obj.Stations = stationDt.DataTableToList<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }
            else
            {
                obj.Stations = new List<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }

            // Dynamically fetch Categories only if StationId > 0
            if (obj.StationId > 0)
            {
                DataTable categoryDt = _objTeamEmpDal.GetCategoryByStation(obj.StationId);
                obj.Categories = categoryDt.DataTableToList<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }
            else
            {
                obj.Categories = new List<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }

            return View(obj);

        }

        [HttpGet]
        public ActionResult DLEmpDetailsSummary()
        {
            ReportViewModel objmodel = new ReportViewModel();
            objmodel.dtReports = new DataTable();
            //objmodel.Stages = _objTemEmp.GetStages();
            //Session["Stage"] = objmodel.Stages;
            //objmodel.Stations = _objTemEmp.GetStations();
            //Session["Station"] = objmodel.Stations;
            //objmodel.Statuss = _objTemEmp.GetStatus();
            //Session["Status"] = objmodel.Statuss;
            objmodel.IsActive = true;
            return View(objmodel);
        }

        [HttpPost]
        public ActionResult DLEmpDetailsSummary(ReportViewModel modelReport, string commad)
        {
            //modelReport.Stages = (List<Stage>)Session["Stage"];
            //modelReport.Stations = (List<Station>)Session["Station"];
            //modelReport.Statuss = (List<Status>)Session["Status"];
            modelReport.dtReports = _objTemEmp.GetDLMasterEmpDetailsForFinish(modelReport.LineId, modelReport.EmployeeId, modelReport.IsActive, modelReport.CategoryId, modelReport.ShiftId);
            return View(modelReport);
        }


        #region -->Post Method For  Stages
        [HttpPost]
        public ActionResult GetStageByModule(int ModuleId)
        {
            string PlantCode = string.Empty;
            List<Stage> Stationlist = new List<Stage>();

            DataTable dt = _objTeamEmp.GetStageByModule(ModuleId);


            Stationlist = dt.DataTableToList<Stage>();

            string retStr = string.Empty;


            Session["Stages"] = Stationlist;
            retStr = _cont.ConvertToJson(dt);


            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        #endregion

        [HttpPost]
        public ActionResult PlayVideos(string id)
        {
            ReportViewModel model = new ReportViewModel();
            model.dtReports = _objTemEmp.GetDLEmpById(Convert.ToInt32(id));
            return PartialView("_VideoDisplay", model);
        }
        public ActionResult Video()
        {
            ReportViewModel model = new ReportViewModel();
            model.dtReport = new DataTable();
            return View(model);

        }
        [HttpPost]
        public ActionResult Video(ReportViewModel model)
        {
            model.dtReport = _objReport.GetVideo();
            return View(model);

        }




        //Exam Paper

        [HttpGet]
        public ActionResult ExamReport(string WrittenBy, string EmpName)
        {

            RptExamResultModelView objmodel = new RptExamResultModelView();
            // objmodel.WrittenBy = ViewBag.WrittenBy;
            objmodel.dtReport = new DataTable();
            //objmodel.Exams = _objTemEmp.GetExam();

            //Session["Exams"] = objmodel.Exams;
            return View(objmodel);

        }

        [HttpPost]
        public ActionResult ExamReport(RptExamResultModelView modelReport, string WrittenBy, string EmpName)
        {


            modelReport.dtReport = _objReport.RptExamResults(modelReport.WrittenBy, modelReport.EmpName);


            modelReport.Exams = (List<Exam>)Session["Exams"];
            return View(modelReport);
        }

        [HttpGet]
        public ActionResult ExamReportByExam(int ExamId, string WrittenBy)
        {

            RptExamResultModelView objmodel = new RptExamResultModelView();
            objmodel.Exams = _objTemEmp.GetExam();
            // objmodel.WrittenBy = ViewBag.WrittenBy;
            objmodel.dtReport = new DataTable();
            //objmodel.Exams = _objTemEmp.GetExam();
            Session["Exams"] = objmodel.Exams;
            //Session["Exams"] = objmodel.Exams;
            return View(objmodel);

        }

        [HttpPost]
        public ActionResult ExamReportByExam(RptExamResultModelView modelReport, int ExamId, string WrittenBy)
        {
            modelReport.Exams = (List<Exam>)Session["Exams"];

            modelReport.dtReport = _objReport.RptExamResultsByExam(modelReport.ExamId, modelReport.WrittenBy);


            modelReport.Exams = (List<Exam>)Session["Exams"];
            return View(modelReport);
        }


        // Image Test

        [HttpGet]
        public ActionResult ImageReport(int ImageExamId, string WrittenBy)
        {
            RptImageModelView objmodel = new RptImageModelView();
            objmodel.dtReport = new DataTable();

            objmodel.ImageExams = _objTemEmp.GetExamName();
            //Session["ImageExams"] = model.ImageExams;


            Session["ImageExams"] = objmodel.ImageExams;

            return View(objmodel);

        }

        [HttpPost]
        public ActionResult ImageReport(RptImageModelView modelReport)
        {

            modelReport.ImageExams = (List<ImageExam>)Session["ImageExams"];

            modelReport.dtReport = _objReport.RptImageTestResults(modelReport.WrittenBy, modelReport.ImageExamId);


            return View(modelReport);
        }





        [HttpGet]
        public ActionResult OverAllExamReport()
        {
            RptExamResultModelView objmodel = new RptExamResultModelView();
            objmodel.dtReport = new DataTable();
            objmodel.Exams = _objTemEmp.GetExam();

            Session["Exams"] = objmodel.Exams;
            return View(objmodel);

        }

        [HttpPost]
        public ActionResult OverAllExamReport(RptExamResultModelView modelReport, string writtenBy)
        {


            modelReport.dtReport = _objReport.RptOverAllExamResults(modelReport.WrittenBy);


            modelReport.Exams = (List<Exam>)Session["Exams"];
            return View(modelReport);
        }

        public ActionResult OverAllImageReport()
        {
            RptImageModelView objmodel = new RptImageModelView();
            objmodel.dtReport = new DataTable();
            objmodel.Lines = _objAsset.GetLine();
            objmodel.Stages = _objTemEmp.GetStages2();
            Session["Lines"] = objmodel.Lines;

            objmodel.ImageExams = _objTemEmp.GetExamName();
            //Session["ImageExams"] = model.ImageExams;


            Session["ImageExams"] = objmodel.ImageExams;
            Session["Lines"] = objmodel.Lines;
            Session["Stages"] = objmodel.Stages;
            return View(objmodel);

        }

        [HttpPost]
        public ActionResult OverAllImageReport(RptImageModelView modelReport)
        {

            modelReport.ImageExams = (List<ImageExam>)Session["ImageExams"];
            modelReport.Lines = (List<Line>)Session["Lines"];
            modelReport.Stages = (List<Stage>)Session["Stages"];

            modelReport.dtReport = _objReport.RptOverAllImageTestResults(modelReport.WrittenBy, modelReport.LineId, modelReport.StageId);


            return View(modelReport);
        }



        // [HttpGet]
        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        public ActionResult OutwardCheckListReport(RptOutwardModelView model, string command)
        {
            //RptOutwardModelView model = new RptOutwardModelView();
            model.dtReports = new DataTable();
            model.Lines = _objAsset.GetLine();
            model.Shifts = _objAsset.GetShift();
            model.Projects = _objAsset.GetProject();
            // model.ShiftLeaders = _objAsset.GetApproval();
            //Session["Line"] = model.Lines;
            //Session["Shift"] = model.Shifts;
            //Session["Project"] = model.Projects;

            try
            {
                switch (command)
                {
                    case "Search":
                        model.dtReports = _objAsset.GetParameterOutWardCheckList(model.Date, model.ToDate, model.LineId, model.ShiftId, model.ProjectId);

                        Session["Report"] = model.dtReports;
                        //model.Lines = (List<Line>)Session["Line"];
                        //model.Shifts = (List<Shift>)Session["Shift"];
                        //model.Projects = (List<Project>)Session["Project"];


                        break;
                    case "ALL":
                        DataTable exportData = _objAsset.GetParameterOutWardCheckList2(model.Date, model.ToDate);
                        Session["Data"] = (DataTable)exportData;

                        var gv = new GridView();

                        gv.DataSource = exportData;
                        gv.DataBind();

                        Response.ClearContent();
                        Response.Buffer = true;
                        Response.AddHeader("content-disposition", "attachment; filename=" + command + "OutWardConsildated.xls");
                        Response.ContentType = "application/ms-excel";

                        Response.Charset = "";
                        StringWriter objStringWriter = new StringWriter();
                        HtmlTextWriter objHtmlTextWriter = new HtmlTextWriter(objStringWriter);

                        gv.RenderControl(objHtmlTextWriter);

                        Response.Output.Write(objStringWriter.ToString());
                        Response.Flush();
                        Response.End();

                        //byte[] rendered;
                        //string mini = string.Empty;
                        //string ReportName = "";
                        //if (model.ToDate == null)
                        //{
                        //     ReportName = "OutWard.rdlc";
                        //}
                        //else
                        //{
                        //    //ReportName = "OutWard2.rdlc";ConsumalOutWardConsalidated
                        //    ReportName = "ConsumalOutWardConsalidated.rdlc";
                        //}
                        //string ReportFormate = model.ExportType[0];
                        //if (exportData != null)
                        //{
                        //    _objReport.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);
                        //    return File(rendered, mini);
                        //}
                        break;
                }

            }
            catch (Exception)
            {

                throw;
            }
            //model.ExportType = _expClass.GetExportTypes();
            //model.ExportType = _expClass.GetExportTypes();
            return View(model);
        }


        //[HttpPost]
        //public ActionResult OutwardCheckListReport(RptOutwardModelView model, string command)
        //{
        //    try
        //    {
        //        switch (command)
        //        {
        //            case "Search":
        //                model.dtReports = _objAsset.GetParameterOutWardCheckList(model.FromDate, model.LineId, model.shiftId, model.ProjectId);
        //                Session["Report"] = model.dtReports;
        //                model.Lines = (List<Line>)Session["Line"];
        //                model.Shifts = (List<Shift>)Session["Shift"];
        //                model.Projects = (List<Project>)Session["Project"];

        //                //model.Lines = (List<Line>)Session["Line"] ?? new List<Line>();
        //                //model.Shifts = (List<Shift>)Session["Shift"] ?? new List<Shift>();
        //                //model.Projects = (List<Project>)Session["Project"] ?? new List<Project>();

        //                break;
        //            //case "Export":
        //            //    DataTable exportData = (DataTable)Session["Report"];

        //            //    byte[] rendered;
        //            //    string mini = string.Empty;
        //            //    string ReportName = "ParmeterChecklist.rdlc";
        //            //    string ReportFormate = model.ExportType[0];
        //            //    if (exportData != null)
        //            //    {
        //            //        _objReport.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);
        //            //        return File(rendered, mini);
        //            //    }
        //            //    break;
        //        }

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    model.ExportType = _expClass.GetExportTypes();
        //    return View(model);
        //}


        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        public ActionResult StockReport(GetPhysicalStockHistoryModelView model, string command)
        {
            //RptOutwardModelView model = new RptOutwardModelView();
            //model.dtReports = new DataTable();
            //model.Lines = _objAsset.GetLine();
            //model.Shifts = _objAsset.GetShift();
            //model.Projects = _objAsset.GetProject();
            // model.ShiftLeaders = _objAsset.GetApproval();
            //Session["Line"] = model.Lines;
            //Session["Shift"] = model.Shifts;
            //Session["Project"] = model.Projects;

            try
            {
                //switch (command)
                //{
                //   // case "Search":

                //        //model.Lines = (List<Line>)Session["Line"];
                //        //model.Shifts = (List<Shift>)Session["Shift"];
                //        //model.Projects = (List<Project>)Session["Project"];


                //      //  break;
                //    //case "Export":
                //    //    DataTable exportData = (DataTable)Session["Report"];

                //    //    byte[] rendered;
                //    //    string mini = string.Empty;
                //    //    string ReportName = "";

                //    //        ReportName = "OutWard.rdlc";

                //    //    string ReportFormate = model.ExportType[0];
                //    //    if (exportData != null)
                //    //    {
                //    //        _objReport.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);
                //    //        return File(rendered, mini);
                //    //    }
                //    //    break;
                //}

                model.dtReports = _objAsset.GetPhysicalStockHistory();
                Session["Report"] = model.dtReports;

            }
            catch (Exception)
            {

                throw;
            }
            //model.ExportType = _expClass.GetExportTypes();
            model.ExportType = _expClass.GetExportTypes();
            return View(model);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        public ActionResult WipStockReport(GetWipPhysicalStockHistoryModelView model, string command)
        {


            try
            {


                model.dtReports = _objAsset.GetWipPhysicalStockHistory();
                Session["Report"] = model.dtReports;

            }
            catch (Exception)
            {

                throw;
            }
            //model.ExportType = _expClass.GetExportTypes();
            model.ExportType = _expClass.GetExportTypes();
            return View(model);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        public ActionResult WipActiveStockReport(GetWipPhysicalStockHistoryModelView model, string command)
        {


            try
            {


                model.dtReports = _objAsset.GetPhysicalStockHistoryForInWard();
                Session["Report"] = model.dtReports;

            }
            catch (Exception)
            {

                throw;
            }
            //model.ExportType = _expClass.GetExportTypes();
            model.ExportType = _expClass.GetExportTypes();
            return View(model);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        public ActionResult ARRExamSummary(RptFinalExamSummaryModelVew model, string command)
        {


            try
            {


                model.dtReports = _objAsset.GetRptFinalExamSummary();
                Session["Report"] = model.dtReports;

            }
            catch (Exception)
            {

                throw;
            }
            //model.ExportType = _expClass.GetExportTypes();
            //model.ExportType = _expClass.GetExportTypes();
            return View(model);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        public ActionResult WipOutwardCheckListReport(RptWipOutwardModelView model, string command)
        {
            //RptOutwardModelView model = new RptOutwardModelView();
            model.dtReports = new DataTable();
            model.Lines = _objAsset.GetLine();
            model.Shifts = _objAsset.GetShift();
            model.Projects = _objAsset.GetProject();
            model.Racks = (List<Rackk>)Session["Racks"] ?? new List<Rackk>();
            //model.Racks = new List<Rackk>();//_objAsset.GetRack();
            // model.ShiftLeaders = _objAsset.GetApproval();
            //Session["Line"] = model.Lines;
            //Session["Shift"] = model.Shifts;
            //Session["Project"] = model.Projects;

            try
            {
                switch (command)
                {
                    case "Search":
                        model.dtReports = _objAsset.GetParameterWipOutWardCheckList(model.Date, model.ToDate, model.LineId, model.ProjectId, model.ShiftId, model.RackId);
                        Session["Report"] = model.dtReports;
                        //model.Lines = (List<Line>)Session["Line"];
                        //model.Shifts = (List<Shift>)Session["Shift"];
                        //model.Projects = (List<Project>)Session["Project"];


                        break;
                    case "Export":
                        DataTable exportData = (DataTable)Session["Report"];

                        byte[] rendered;
                        string mini = string.Empty;
                        string ReportName = "";
                        if (model.ToDate == null)
                        {
                            ReportName = "WipOutWard.rdlc";
                        }
                        else
                        {
                            ReportName = "WipOutWard2.rdlc";
                        }
                        string ReportFormate = model.ExportType[0];
                        if (exportData != null)
                        {
                            _objReport.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);
                            return File(rendered, mini);
                        }
                        break;
                }

            }
            catch (Exception)
            {

                throw;
            }
            //model.ExportType = _expClass.GetExportTypes();
            model.ExportType = _expClass.GetExportTypes();
            return View(model);
        }

        [HttpGet]
        public ActionResult WorkStageMappedReport()
        {
            MasterViewModel model = new MasterViewModel();
            model.dtReports = new DataTable();
            //model.ExportTypes = _exportTypes.GetExportTypes();
            model.ProjectModels = _objAsset.GetProjectModel();
            Session["Reports"] = model.dtReports;
            return View(model);
        }

        [HttpPost]
        public ActionResult WorkStageMappedReport(MasterViewModel model, string Command)
        {

            string EmployeeId = Session["EmpNumber"].ToString();
            switch (Command)
            {
                case "Search":
                    model.dtReports = _objAsset.GetSkillMappingData(model.ProjectModelId);
                    Session["Reports"] = model.dtReports;
                    break;
                    //case "Export":
                    //    DataTable exportData = (DataTable)Session["Reports"];

                    //    byte[] rendered;
                    //    string mini = string.Empty;
                    //    string ReportName = "WorkStageMappedReport.rdlc";
                    //    string ReportFormate = model.ExportType;
                    //    if (exportData != null)
                    //    {
                    //        _objMaster.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);

                    //        return File(rendered, mini);
                    //    }

                    //    break;

            }
            model.ProjectModels = _objAsset.GetProjectModel();
            //model.ExportTypes = _exportTypes.GetExportTypes();

            return View(model);
        }


        #region -->Post Method For  RACK
        [HttpPost]
        public ActionResult GetRackByLine(int LineId)
        {
            string PlantCode = string.Empty;
            List<Rackk> Stationlist = new List<Rackk>();

            DataTable dt = _objTeamEmp.GetRackByLine(LineId);


            Stationlist = dt.DataTableToList<Rackk>();

            string retStr = string.Empty;


            Session["Racks"] = Stationlist;
            retStr = _cont.ConvertToJson(dt);


            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        #endregion

        [HttpPost]
        public ActionResult GetModuleBySection(int SectionId)
        {
            string PlantCode = string.Empty;
            List<DataObjectLayer.Module> ModuleList = new List<DataObjectLayer.Module>();
            //DataTable dt = new DataTable();
            DataTable dt = _objTeamEmpDal.GetModuleBySection(SectionId);
            ModuleList = dt.DataTableToList<DataObjectLayer.Module>();
            string retStr = string.Empty;
            Session["Moduless"] = ModuleList;
            retStr = _cont.ConvertToJson(dt);
            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetStationByModule(int ModuleId)
        {
            string PlantCode = string.Empty;
            List<DataObjectLayer.Station> StationList = new List<DataObjectLayer.Station>();
            //DataTable dt = new DataTable();
            DataTable dt = _objTeamEmpDal.GetStationByModule(ModuleId);
            StationList = dt.DataTableToList<DataObjectLayer.Station>();
            string retStr = string.Empty;
            Session["Stationss"] = StationList;
            retStr = _cont.ConvertToJson(dt);
            return Json(retStr, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public ActionResult GetCategoryByStation(int StationId)
        {
            string PlantCode = string.Empty;
            List<DataObjectLayer.Category> CategoryList = new List<DataObjectLayer.Category>();
            DataTable dt = _objTeamEmpDal.GetCategoryByStation(StationId);
            //DataTable dt = new DataTable();
            CategoryList = dt.DataTableToList<DataObjectLayer.Category>();
            string retStr = string.Empty;
            Session["Categoryss"] = CategoryList;
            retStr = _cont.ConvertToJson(dt);
            return Json(retStr, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult GetModuleBySectionForThird(int SectionId)
        {
            string PlantCode = string.Empty;
            List<DataObjectLayer.Module> ModuleList = new List<DataObjectLayer.Module>();
            //DataTable dt = new DataTable();
            DataTable dt = _objTeamEmpDal.GetModuleBySection(SectionId);
            ModuleList = dt.DataTableToList<DataObjectLayer.Module>();
            string retStr = string.Empty;
            Session["Moduless"] = ModuleList;
            retStr = _cont.ConvertToJson(dt);
            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetStationByModuleForThird(int ModuleId)
        {
            string PlantCode = string.Empty;
            List<DataObjectLayer.Station> StationList = new List<DataObjectLayer.Station>();
            //DataTable dt = new DataTable();
            DataTable dt = _objTeamEmpDal.GetStationByModule(ModuleId);
            StationList = dt.DataTableToList<DataObjectLayer.Station>();
            string retStr = string.Empty;
            Session["Stationss"] = StationList;
            retStr = _cont.ConvertToJson(dt);
            return Json(retStr, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public ActionResult GetCategoryByStationForThird(int StationId)
        {
            string PlantCode = string.Empty;
            List<DataObjectLayer.Category> CategoryList = new List<DataObjectLayer.Category>();
            DataTable dt = _objTeamEmpDal.GetCategoryByStation(StationId);
            //DataTable dt = new DataTable();
            CategoryList = dt.DataTableToList<DataObjectLayer.Category>();
            string retStr = string.Empty;
            Session["Categoryss"] = CategoryList;
            retStr = _cont.ConvertToJson(dt);
            return Json(retStr, JsonRequestBehavior.AllowGet);
        }





        [HttpPost]
        public JsonResult GetPdfByModule(int ModuleId)
        {
            string filePath = string.Empty;

            DataTable dt = _objTeamEmpDal.GetPdfByModule(ModuleId);
            if (dt != null && dt.Rows.Count > 0)
            {
                string relativePath = dt.Rows[0]["FilePath"].ToString();
                return Json(new { filePath = Url.Content(relativePath) });
            }

            return Json(new { filePath = "" });
        }

        [HttpPost]
        public JsonResult GetPdfByModuleForThird(int ModuleId)
        {
            string filePath = string.Empty;

            DataTable dt = _objTeamEmpDal.GetPdfByModule(ModuleId);
            if (dt != null && dt.Rows.Count > 0)
            {
                string relativePath = dt.Rows[0]["FilePath"].ToString();
                return Json(new { filePath = Url.Content(relativePath) });
            }

            return Json(new { filePath = "" });
        }



        //[HttpPost]
        //public JsonResult GetPdfByModule(int ModuleId)
        //{
        //    DataTable dt = _objTeamEmpDal.GetPdfByModule(ModuleId);
        //    if (dt != null && dt.Rows.Count > 0)
        //    {
        //        string relativePath = dt.Rows[0]["FilePath"].ToString(); // e.g. "/PDFs/SafetyProtocols.pdf"
        //        return Json(new { filePath = Url.Content(relativePath) });
        //    }
        //    return Json(new { filePath = "" });
        //}

        //[HttpPost]
        //public JsonResult AcknowledgeTraining(int ModuleId)
        //{
        //    // Replace with actual user ID/session logic
        //    string userId = Session["UserId"].ToString();
        //    bool result = _objTeamEmpDal.MarkAcknowledgement(ModuleId, userId);

        //    return Json(new { success = result });
        //}
        //Hemanth


        [HttpPost]
        public JsonResult AcknowledgeSafetyTraining(string fileName)
        {
            var statusList = _objTemEmp.GetStatus();
            int completedId = 0;



            string trainingType = "";
            switch (fileName)
            {
                case "SafetyProtocols.pdf":
                    trainingType = "SafetyTraining";
                    break;
                case "ESDAwareness.pdf":
                    trainingType = "ESDTraining";
                    break;
                case "5SPrinciples.pdf":
                    trainingType = "5SPrinciples";
                    break;
                case "ShopFloorRules&Regulations.pdf":
                    trainingType = "ShopFloorRules&Regulations";
                    break;
                default:
                    return Json(new { success = false, message = "Unknown file name." });
            }

            if (string.IsNullOrEmpty(trainingType))
                return Json(new { success = false, message = "Unknown training type." });

            var completedStatus = statusList.FirstOrDefault(x => x.StatusName == "Completed");
            if (completedStatus != null)
            {
                completedId = completedStatus.StatusId;
                Session[trainingType] = completedId;
            }

            return Json(new { success = completedId != 0, completedStatusId = completedId });
        }



        //[HttpPost]
        //public JsonResult AcknowledgeTraining(string fileName, string trainingType, int completedStatusId)
        //{
        //    var statusList = _objTemEmp.GetStatus();
        //    int completedId = 0;

        //    if (string.IsNullOrWhiteSpace(trainingType) || completedStatusId == 0)
        //    {
        //        return Json(new { success = false, message = "Missing data. Error Occured While Acknowledgement" });
        //    }

        //    // ✅ Set session dynamically
        //    //Session[trainingType] = completedStatusId;

        //    var completedStatus = statusList.FirstOrDefault(x => x.StatusName == "Completed");
        //    if (completedStatus != null)
        //    {
        //        completedId = completedStatus.StatusId;
        //        Session[trainingType] = completedId;
        //    }

        //    return Json(new
        //    {
        //        //success = true,
        //        //completedStatusId = completedId,
        //        //fileName = fileName
        //        success = completedId != 0,completedStatusId = completedId
        //    });
        //}


        [HttpPost]
        public JsonResult AcknowledgeTraining(string fileName, string trainingType, int completedStatusId)
        {
            var statusList = _objTemEmp.GetStatus(); // could come from session or memory
            int completedId = 0;
            completedStatusId = 1;

            if (string.IsNullOrWhiteSpace(trainingType) || completedStatusId == 0)
            {
                return Json(new { success = false, message = "Missing data. Error Occurred While Acknowledgement" });
            }

            // Fix: Case-insensitive, trimmed match
            var completedStatus = statusList
                .FirstOrDefault(x => x.StatusName.Trim().Equals("Completed", StringComparison.OrdinalIgnoreCase));

            if (completedStatus != null)
            {
                completedId = completedStatus.StatusId;
                completedStatusId = completedId;
                Session[trainingType] = completedStatusId;
            }
            else
            {
                return Json(new { success = false, message = "Could not find 'Completed' status." });
            }

            return Json(new
            {
                success = completedId != 0,
                //completedStatusId = completedId
                completedStatusId = completedStatusId
            });
        }

        [HttpPost]
        public JsonResult AcknowledgeTrainingThird(string fileName, string trainingType, int completedStatusIdForThird)
        {
            var statusList = _objTemEmp.GetStatus(); // could come from session or memory
            int completedId = 0;
            completedStatusIdForThird = 1;

            if (string.IsNullOrWhiteSpace(trainingType) || completedStatusIdForThird == 0)
            {
                return Json(new { success = false, message = "Missing data. Error Occurred While Acknowledgement" });
            }

            // Fix: Case-insensitive, trimmed match
            var completedStatus = statusList
                .FirstOrDefault(x => x.StatusName.Trim().Equals("Completed", StringComparison.OrdinalIgnoreCase));

            if (completedStatus != null)
            {
                completedId = completedStatus.StatusId;
                completedStatusIdForThird = completedId;
                Session[trainingType] = completedStatusIdForThird;
            }
            else
            {
                return Json(new { success = false, message = "Could not find 'Completed' status." });
            }

            return Json(new
            {
                success = completedId != 0,
                //completedStatusId = completedId
                completedStatusIdForThird = completedStatusIdForThird
            });
        }


        //[HttpPost]
        //public ActionResult RunExe()
        //{
        //    string exePath = @"C:\Users\2063684\Desktop\OJTPublish\OJTCard.exe";

        //    try
        //    {
        //        if (System.IO.File.Exists(exePath))
        //        {
        //            var startInfo = new ProcessStartInfo
        //            {
        //                FileName = exePath,
        //                UseShellExecute = true
        //            };

        //            Process.Start(startInfo);

        //            return Content("Application started successfully.");
        //        }
        //        else
        //        {
        //            return new HttpNotFoundResult("EXE file not found at: " + exePath);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content("Error: " + ex.Message);
        //    }
        //}

        //[HttpPost]
        //public ActionResult RunExe()
        //{
        //    try
        //    {
        //        // Alternative: Dynamically expand environment path to access Desktop
        //        string userDesktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        //        string exePath = Path.Combine(userDesktop, "OJTPublish", "OJTCard");

        //        if (System.IO.File.Exists(exePath))
        //        {
        //            var startInfo = new ProcessStartInfo
        //            {
        //                FileName = exePath,
        //                UseShellExecute = true
        //            };

        //            Process.Start(startInfo);

        //            return Content("Application started successfully.");
        //        }
        //        else
        //        {
        //            return new HttpNotFoundResult("EXE file not found at: " + exePath);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content("Error: " + ex.Message);
        //    }
        //}

        [HttpPost]
        public ActionResult RunExe()
        {
            string exePath = @"D:\OJTPublish\OJTCard";

            try
            {
                if (System.IO.File.Exists(exePath))
                {
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = exePath,
                        UseShellExecute = true
                    };

                    Process.Start(startInfo);

                    return Content("Application started successfully.");
                }
                else
                {
                    return new HttpNotFoundResult("EXE file not found at: " + exePath);
                }
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }
        }


        public PartialViewResult LoadPPTPartial(string fileName)
        {
            return PartialView("LoadPPTPartial", fileName);
        }

        public PartialViewResult __PdfViewerPForOnJob(string fileName)
        {
            return PartialView("__PdfViewerPForOnJob", fileName);
        }

        public FileResult GetPPTFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                throw new ArgumentException("File name is null or empty.");

            var filePath = Path.Combine(Server.MapPath("~/UploadPdf"), fileName);

            if (!System.IO.File.Exists(filePath))
                throw new FileNotFoundException("The requested file was not found.", filePath);

            string mime;
            switch (Path.GetExtension(fileName).ToLowerInvariant())
            {
                case ".pdf":
                    mime = "application/pdf";
                    break;
                case ".ppt":
                    mime = "application/vnd.ms-powerpoint";
                    break;
                case ".pptx":
                    mime = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                    break;
                default:
                    mime = "application/octet-stream";
                    break;
            }

            return File(filePath, mime);
        }


        //Multi-Skill Hemanth

        public ActionResult MultiSkillReport(ReportViewModel modelReport)
        {
            modelReport.IsActive = true;
            modelReport.dtReports = _objTemEmp.GetDLMasterEmpDetailsMultiskillForPending(modelReport.LineId, modelReport.EmployeeId, modelReport.IsActive, modelReport.CategoryId, modelReport.ShiftId);
            return View(modelReport);
        }

        public ActionResult MultiSkillReportFinishRecords(ReportViewModel modelReport)
        {
            modelReport.IsActive = true;
            modelReport.dtReports = _objTemEmp.GetDLMasterEmpDetailsMultiSkillForFinish(modelReport.LineId, modelReport.EmployeeId, modelReport.IsActive, modelReport.CategoryId, modelReport.ShiftId);
            return View(modelReport);
        }
        [HttpGet]
        public ActionResult MultiSkillEntry(int DLEmpId)
        {

            TeamDLEmployeeViewModel obj = new TeamDLEmployeeViewModel();
            DataTable dt = _objTemEmp.GetDLEmpMultiskillDetailsByIdForPending(DLEmpId);
            foreach (DataRow dr in dt.Rows)
            {


                obj = new TeamDLEmployeeViewModel
                {

                    Id = dr["DLEmpId"] != DBNull.Value ? Convert.ToInt16(dr["DLEmpId"]) : 0,
                    EmpName = dr["EmpName"] != DBNull.Value ? dr["EmpName"].ToString() : string.Empty,
                    IdNo = dr["IdNo"] != DBNull.Value ? dr["IdNo"].ToString() : string.Empty,
                    DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? dr["DateofJoining"].ToString() : string.Empty,
                    Image = dr["Image"] != DBNull.Value ? dr["Image"].ToString() : "0",
                    ProjectId = dr["ProjectId"] != DBNull.Value ? Convert.ToInt16(dr["ProjectId"]) : 0,
                    PrimarySkill = dr["PrimarySkill"] != DBNull.Value ? Convert.ToDecimal(dr["PrimarySkill"]) : 0,
                    SecondarySkill = dr["SecondarySkill"] != DBNull.Value ? Convert.ToDecimal(dr["SecondarySkill"]) : 0,
                    TeritorySkill = dr["TeritorySkill"] != DBNull.Value ? Convert.ToDecimal(dr["TeritorySkill"]) : 0,
                    LineName = dr["LineName"] != DBNull.Value ? dr["LineName"].ToString() : "0",
                    SectionName = dr["SectionName"] != DBNull.Value ? dr["SectionName"].ToString() : string.Empty,
                    StationName = dr["StationName"] != DBNull.Value ? dr["StationName"].ToString() : string.Empty,
                    //Experience = dr["Experience"] != DBNull.Value ? Convert.ToInt16(dr["Experience"]) : 0,
                    Experience = dr["Experience"] != DBNull.Value ? dr["Experience"].ToString() : "0",
                    MultiSkillEligibility = dr["MultiSkillEligibility"] != DBNull.Value ? dr["MultiSkillEligibility"].ToString() : string.Empty,
                    SecondSkillEligibility = dr["SecondSkillEligibility"] != DBNull.Value ? dr["SecondSkillEligibility"].ToString() : string.Empty,
                    TeritorySkillEligibility = dr["TeritorySkillEligibility"] != DBNull.Value ? dr["TeritorySkillEligibility"].ToString() : string.Empty,


                    SecondSopTraining = dr["SecondSopTraining"] != DBNull.Value ? Convert.ToInt32(dr["SecondSopTraining"]) : 0,
                    SecondSopTraining2 = dr["SecondSopTraining2"] != DBNull.Value ? Convert.ToInt32(dr["SecondSopTraining2"]) : 0,
                    SecondSectionId = dr["SecondSectionId"] != DBNull.Value ? Convert.ToInt32(dr["SecondSectionId"]) : 0,
                    SecondModuleId = dr["SecondModuleId"] != DBNull.Value ? Convert.ToInt32(dr["SecondModuleId"]) : 0,
                    SecondStationId = dr["SecondStationId"] != DBNull.Value ? Convert.ToInt32(dr["SecondStationId"]) : 0,
                    SecondCategoryId = dr["SecondCategoryId"] != DBNull.Value ? Convert.ToInt32(dr["SecondCategoryId"]) : 0,
                    SecondTrainingDaysId = dr["SecondTrainingDaysId"] != DBNull.Value ? Convert.ToInt32(dr["SecondTrainingDaysId"]) : 0,
                    SecondOjtDistribution = dr["SecondOjtDistribution"] != DBNull.Value ? Convert.ToBoolean(dr["SecondOjtDistribution"]) : false,
                    SecondCableCuttingMarks = dr["SecondCableCuttingMarks"] != DBNull.Value ? Convert.ToInt32(dr["SecondCableCuttingMarks"]) : 0,
                    SecondSOPAssessmentMarks = dr["SecondSOPAssessmentMarks"] != DBNull.Value ? Convert.ToInt32(dr["SecondSOPAssessmentMarks"]) : 0,
                    SecondWorkAssessmentMarks = dr["SecondWorkAssessmentMarks"] != DBNull.Value ? Convert.ToInt32(dr["SecondWorkAssessmentMarks"]) : 0,
                    SecondCycleAssessment = dr["SecondCycleAssessment"] != DBNull.Value ? Convert.ToInt32(dr["SecondCycleAssessment"]) : 0,
                    ThirdSopTraining = dr["ThirdSopTraining"] != DBNull.Value ? Convert.ToInt32(dr["ThirdSopTraining"]) : 0,
                    ThirdSopTraining2 = dr["ThirdSopTraining2"] != DBNull.Value ? Convert.ToInt32(dr["ThirdSopTraining2"]) : 0,
                    ThirdSectionId = dr["ThirdSectionId"] != DBNull.Value ? Convert.ToInt32(dr["ThirdSectionId"]) : 0,
                    ThirdModuleId = dr["ThirdModuleId"] != DBNull.Value ? Convert.ToInt32(dr["ThirdModuleId"]) : 0,
                    ThirdStationId = dr["ThirdStationId"] != DBNull.Value ? Convert.ToInt32(dr["ThirdStationId"]) : 0,
                    ThirdCategoryId = dr["ThirdCategoryId"] != DBNull.Value ? Convert.ToInt32(dr["ThirdCategoryId"]) : 0,
                    ThirdTrainingDaysId = dr["ThirdTrainingDaysId"] != DBNull.Value ? Convert.ToInt32(dr["ThirdTrainingDaysId"]) : 0,
                    ThirdOjtDistribution = dr["ThirdOjtDistribution"] != DBNull.Value ? Convert.ToBoolean(dr["ThirdOjtDistribution"]) : false,
                    ThirdCableCuttingMarks = dr["ThirdCableCuttingMarks"] != DBNull.Value ? Convert.ToInt32(dr["ThirdCableCuttingMarks"]) : 0,
                    ThirdSOPAssessmentMarks = dr["ThirdSOPAssessmentMarks"] != DBNull.Value ? Convert.ToInt32(dr["ThirdSOPAssessmentMarks"]) : 0,
                    ThirdWorkAssessmentMarks = dr["ThirdWorkAssessmentMarks"] != DBNull.Value ? Convert.ToInt32(dr["ThirdWorkAssessmentMarks"]) : 0,
                    ThirdCycleAssessment = dr["ThirdCycleAssessment"] != DBNull.Value ? Convert.ToInt32(dr["ThirdCycleAssessment"]) : 0,



                };

            }
            Session["SecondCategoryId"] = obj.SecondCategoryId;
            Session["SecondStationId"] = obj.SecondStationId;
            Session["SecondModuleId"] = obj.SecondModuleId;
            Session["SecondSectionId"] = obj.SecondSectionId;

            Session["ThirdCategoryId"] = obj.ThirdCategoryId;
            Session["ThirdStationId"] = obj.ThirdStationId;
            Session["ThirdModuleId"] = obj.ThirdModuleId;
            Session["ThirdSectionId"] = obj.ThirdSectionId;

            Session["ShiftId"] = obj.ShiftId;
            Session["SecondSopTraining"] = obj.SecondSopTraining;
            Session["SecondSopTraining2"] = obj.SecondSopTraining2;

            Session["ThirdSopTraining"] = obj.ThirdSopTraining;
            Session["ThirdSopTraining2"] = obj.ThirdSopTraining2;

            Session["SopTraining2"] = obj.SopTraining2;
            Session["WeekoffId"] = obj.WeekoffId;
            Session["ShopfloorTraining"] = obj.ShopfloorTraining;
            Session["FiveSTraining"] = obj.FiveSTraining;
            Session["ESDTraining"] = obj.ESDTraining;
            Session["CustomerMILTraining"] = obj.CustomerMILTraining;
            Session["QualityAlertTraining"] = obj.QualityAlertTraining;
            Session["SafetyTraining"] = obj.SafetyTraining;
            Session["SopTheory"] = obj.SopTheory;
            Session["OnJobTraining"] = obj.OnJobTraining;

            obj.Lines = _objAsset.GetLine();
            obj.Projects = _objAsset.GetProject();



            if ((int?)Session["SecondSopTraining"] > 0)
            {

                obj.SecondSopTraining = (int)Session["SecondSopTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SecondSopTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SecondSopTraining2"] > 0)
            {

                obj.SecondSopTraining2 = (int)Session["SecondSopTraining2"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SecondSopTraining2 = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ThirdSopTraining"] > 0)
            {

                obj.ThirdSopTraining = (int)Session["ThirdSopTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ThirdSopTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ThirdSopTraining2"] > 0)
            {

                obj.ThirdSopTraining2 = (int)Session["ThirdSopTraining2"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ThirdSopTraining2 = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["CustomerMILTraining"] > 0)
            {

                obj.CustomerMILTraining = (int)Session["CustomerMILTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.CustomerMILTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["QualityAlertTraining"] > 0)
            {

                obj.QualityAlertTraining = (int)Session["QualityAlertTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.QualityAlertTraining = obj.Statuss[1].StatusId;
                }
            }

            if ((int?)Session["SafetyTraining"] > 0)
            {

                obj.SafetyTraining = (int)Session["SafetyTraining"];
            }
            else
            {

                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SafetyTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTheory"] > 0)
            {

                obj.SopTheory = (int)Session["SopTheory"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTheory = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["OnJobTraining"] > 0)
            {

                obj.OnJobTraining = (int)Session["OnJobTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.OnJobTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int)Session["ShopfloorTraining"] > 0)
            {

                obj.ShopfloorTraining = (int)Session["ShopfloorTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ShopfloorTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["FiveSTraining"] > 0)
            {

                obj.FiveSTraining = (int)Session["FiveSTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.FiveSTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ESDTraining"] > 0)
            {
                obj.ESDTraining = (int)Session["ESDTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ESDTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }



            //obj.Stages = _objTemEmp.GetStages();

            //obj.Dayss = _objTemEmp.GetDays();
            //obj.Zones = _objTeamEmp.GetZones();
            obj.TrainingDays = _objTemEmp.GetTrainingDays();
            obj.TrainingDayss = _objTemEmp.GetTrainingDays();
            obj.Modules = _objTemEmp.GetModules();
            //obj.Shifts = _objTemEmp.GetShift();
            obj.Statuss = _objTemEmp.GetStatus();
            //obj.Weekoffs = _objTemEmp.GetWeekoff();



            if (obj.Shopfloor != 0)
            {
                Session["Shopfloor"] = obj.Shopfloor;
            }

            if (obj.FivesMarks != 0)
            {
                Session["FivesMarks"] = obj.FivesMarks;
            }
            Session["Days"] = obj.Dayss;
            Session["Zones"] = obj.Zones;
            Session["Status"] = obj.Statuss;
            Session["Stagess"] = obj.Stages;
            Session["Station"] = obj.Stations;
            Session["Modules"] = obj.Modules;
            Session["Shift"] = obj.Shifts;
            Session["Weekoff"] = obj.Weekoffs;
            Session["TrainingDays"] = obj.TrainingDays;
            Session["TrainingDayss"] = obj.TrainingDayss;

            Session["Lines"] = obj.Lines;

            //Hemanth
            //obj.Sections = _objAssetDAL.GetSections();
            //Session["Sections"] = obj.Sections;
            //obj.Modules = new List<DataObjectLayer.Module>();
            //Session["Module"] = obj.Modules;

            //Testing
            // Populate Section dropdown always
            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;

            // Dynamically fetch Modules only if SectionId > 0
            if (obj.SecondSectionId > 0)
            {
                DataTable moduleDt = _objTeamEmpDal.GetModuleBySection(obj.SecondSectionId);
                obj.Modules = moduleDt.DataTableToList<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }
            else
            {
                obj.Modules = new List<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }

            // Dynamically fetch Stations only if ModuleId > 0
            if (obj.SecondModuleId > 0)
            {
                DataTable stationDt = _objTeamEmpDal.GetStationByModule(obj.SecondModuleId);
                obj.Stations = stationDt.DataTableToList<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }
            else
            {
                obj.Stations = new List<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }

            // Dynamically fetch Categories only if StationId > 0
            if (obj.SecondStationId > 0)
            {
                DataTable categoryDt = _objTeamEmpDal.GetCategoryByStation(obj.SecondStationId);
                obj.Categories = categoryDt.DataTableToList<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }
            else
            {
                obj.Categories = new List<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }

            //

            obj.Sectionss = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sectionss;

            if (obj.ThirdSectionId > 0)
            {
                DataTable moduleDt = _objTeamEmpDal.GetModuleBySection(obj.ThirdSectionId);
                obj.Moduless = moduleDt.DataTableToList<DataObjectLayer.Module>();
                Session["ThirdModule"] = obj.Moduless;
            }
            else
            {
                obj.Moduless = new List<DataObjectLayer.Module>();
                Session["ThirdModule"] = obj.Moduless;
            }

            // Dynamically fetch Stations only if ModuleId > 0
            if (obj.ThirdModuleId > 0)
            {
                DataTable stationDt = _objTeamEmpDal.GetStationByModule(obj.ThirdModuleId);
                obj.Stationss = stationDt.DataTableToList<DataObjectLayer.Station>();
                Session["ThirdStation"] = obj.Stationss;
            }
            else
            {
                obj.Stationss = new List<DataObjectLayer.Station>();
                Session["ThirdStation"] = obj.Stations;
            }

            // Dynamically fetch Categories only if StationId > 0
            if (obj.ThirdStationId > 0)
            {
                DataTable categoryDt = _objTeamEmpDal.GetCategoryByStation(obj.ThirdStationId);
                obj.Categoriess = categoryDt.DataTableToList<DataObjectLayer.Category>();
                Session["ThirdCategory"] = obj.Categoriess;
            }
            else
            {
                obj.Categoriess = new List<DataObjectLayer.Category>();
                Session["Category"] = obj.Categoriess;
            }

            return View(obj);
        }




        [HttpPost]
        public ActionResult MultiSkillEntry(TeamDLEmployeeViewModel model)
        {

            TeamEmployee objEmp = new TeamEmployee();
            objEmp.Id = model.Id;



            objEmp.SecondSopTraining = model.SecondSopTraining;
            objEmp.SecondSopTraining2 = model.SecondSopTraining2;
            objEmp.SecondSectionId = model.SecondSectionId;
            objEmp.SecondModuleId = model.SecondModuleId;
            objEmp.SecondStationId = model.SecondStationId;
            objEmp.SecondCategoryId = model.SecondCategoryId;
            objEmp.SecondTrainingDaysId = model.SecondTrainingDaysId;
            objEmp.SecondOjtDistribution = model.SecondOjtDistribution;

            objEmp.SecondCableCuttingMarks = model.SecondCableCuttingMarks;
            objEmp.SecondSOPAssessmentMarks = model.SecondSOPAssessmentMarks;
            objEmp.SecondWorkAssessmentMarks = model.SecondWorkAssessmentMarks;
            objEmp.SecondCycleAssessment = model.SecondCycleAssessment;

            objEmp.ThirdSopTraining = model.ThirdSopTraining;
            objEmp.ThirdSopTraining2 = model.ThirdSopTraining2;
            objEmp.ThirdSectionId = model.ThirdSectionId;
            objEmp.ThirdModuleId = model.ThirdModuleId;
            objEmp.ThirdStationId = model.ThirdStationId;
            objEmp.ThirdCategoryId = model.ThirdCategoryId;
            objEmp.ThirdTrainingDaysId = model.ThirdTrainingDaysId;
            objEmp.ThirdOjtDistribution = model.ThirdOjtDistribution;

            objEmp.ThirdCableCuttingMarks = model.ThirdCableCuttingMarks;
            objEmp.ThirdSOPAssessmentMarks = model.ThirdSOPAssessmentMarks;
            objEmp.ThirdWorkAssessmentMarks = model.ThirdWorkAssessmentMarks;
            objEmp.ThirdCycleAssessment = model.ThirdCycleAssessment;





            int result = _objTemEmp.InsertDLEmployeesMultiskills(objEmp, Session["EmpNumber"].ToString());

            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully  Created MultiSkill";
                return RedirectToAction("MultiSkillReport");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create MultiSkill For Employee!!!!");
            }

            return View(model);
        }


        public ActionResult MultiSkillEntryForFinishedRecords(int DLEmpId)
        {

            TeamDLEmployeeViewModel obj = new TeamDLEmployeeViewModel();
            DataTable dt = _objTemEmp.GetDLEmpMultiskillDetailsByIdForFinish(DLEmpId);
            foreach (DataRow dr in dt.Rows)
            {


                obj = new TeamDLEmployeeViewModel
                {

                    Id = dr["DLEmpId"] != DBNull.Value ? Convert.ToInt16(dr["DLEmpId"]) : 0,
                    EmpName = dr["EmpName"] != DBNull.Value ? dr["EmpName"].ToString() : string.Empty,
                    IdNo = dr["IdNo"] != DBNull.Value ? dr["IdNo"].ToString() : string.Empty,
                    DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? dr["DateofJoining"].ToString() : string.Empty,
                    Image = dr["Image"] != DBNull.Value ? dr["Image"].ToString() : "0",
                    ProjectId = dr["ProjectId"] != DBNull.Value ? Convert.ToInt16(dr["ProjectId"]) : 0,
                    PrimarySkill = dr["PrimarySkill"] != DBNull.Value ? Convert.ToDecimal(dr["PrimarySkill"]) : 0,
                    SecondarySkill = dr["SecondarySkill"] != DBNull.Value ? Convert.ToDecimal(dr["SecondarySkill"]) : 0,
                    TeritorySkill = dr["TeritorySkill"] != DBNull.Value ? Convert.ToDecimal(dr["TeritorySkill"]) : 0,
                    LineName = dr["LineName"] != DBNull.Value ? dr["LineName"].ToString() : "0",
                    SectionName = dr["SectionName"] != DBNull.Value ? dr["SectionName"].ToString() : string.Empty,
                    StationName = dr["StationName"] != DBNull.Value ? dr["StationName"].ToString() : string.Empty,
                    //Experience = dr["Experience"] != DBNull.Value ? Convert.ToInt16(dr["Experience"]) : 0,
                    Experience = dr["Experience"] != DBNull.Value ? dr["Experience"].ToString() : "0",
                    MultiSkillEligibility = dr["MultiSkillEligibility"] != DBNull.Value ? dr["MultiSkillEligibility"].ToString() : string.Empty,
                    SecondSkillEligibility = dr["SecondSkillEligibility"] != DBNull.Value ? dr["SecondSkillEligibility"].ToString() : string.Empty,
                    TeritorySkillEligibility = dr["TeritorySkillEligibility"] != DBNull.Value ? dr["TeritorySkillEligibility"].ToString() : string.Empty,


                    SecondSopTraining = dr["SecondSopTraining"] != DBNull.Value ? Convert.ToInt32(dr["SecondSopTraining"]) : 0,
                    SecondSopTraining2 = dr["SecondSopTraining2"] != DBNull.Value ? Convert.ToInt32(dr["SecondSopTraining2"]) : 0,
                    SecondSectionId = dr["SecondSectionId"] != DBNull.Value ? Convert.ToInt32(dr["SecondSectionId"]) : 0,
                    SecondModuleId = dr["SecondModuleId"] != DBNull.Value ? Convert.ToInt32(dr["SecondModuleId"]) : 0,
                    SecondStationId = dr["SecondStationId"] != DBNull.Value ? Convert.ToInt32(dr["SecondStationId"]) : 0,
                    SecondCategoryId = dr["SecondCategoryId"] != DBNull.Value ? Convert.ToInt32(dr["SecondCategoryId"]) : 0,
                    SecondTrainingDaysId = dr["SecondTrainingDaysId"] != DBNull.Value ? Convert.ToInt32(dr["SecondTrainingDaysId"]) : 0,
                    SecondOjtDistribution = dr["SecondOjtDistribution"] != DBNull.Value ? Convert.ToBoolean(dr["SecondOjtDistribution"]) : false,
                    SecondCableCuttingMarks = dr["SecondCableCuttingMarks"] != DBNull.Value ? Convert.ToInt32(dr["SecondCableCuttingMarks"]) : 0,
                    SecondSOPAssessmentMarks = dr["SecondSOPAssessmentMarks"] != DBNull.Value ? Convert.ToInt32(dr["SecondSOPAssessmentMarks"]) : 0,
                    SecondWorkAssessmentMarks = dr["SecondWorkAssessmentMarks"] != DBNull.Value ? Convert.ToInt32(dr["SecondWorkAssessmentMarks"]) : 0,
                    SecondCycleAssessment = dr["SecondCycleAssessment"] != DBNull.Value ? Convert.ToInt32(dr["SecondCycleAssessment"]) : 0,
                    ThirdSopTraining = dr["ThirdSopTraining"] != DBNull.Value ? Convert.ToInt32(dr["ThirdSopTraining"]) : 0,
                    ThirdSopTraining2 = dr["ThirdSopTraining2"] != DBNull.Value ? Convert.ToInt32(dr["ThirdSopTraining2"]) : 0,
                    ThirdSectionId = dr["ThirdSectionId"] != DBNull.Value ? Convert.ToInt32(dr["ThirdSectionId"]) : 0,
                    ThirdModuleId = dr["ThirdModuleId"] != DBNull.Value ? Convert.ToInt32(dr["ThirdModuleId"]) : 0,
                    ThirdStationId = dr["ThirdStationId"] != DBNull.Value ? Convert.ToInt32(dr["ThirdStationId"]) : 0,
                    ThirdCategoryId = dr["ThirdCategoryId"] != DBNull.Value ? Convert.ToInt32(dr["ThirdCategoryId"]) : 0,
                    ThirdTrainingDaysId = dr["ThirdTrainingDaysId"] != DBNull.Value ? Convert.ToInt32(dr["ThirdTrainingDaysId"]) : 0,
                    ThirdOjtDistribution = dr["ThirdOjtDistribution"] != DBNull.Value ? Convert.ToBoolean(dr["ThirdOjtDistribution"]) : false,
                    ThirdCableCuttingMarks = dr["ThirdCableCuttingMarks"] != DBNull.Value ? Convert.ToInt32(dr["ThirdCableCuttingMarks"]) : 0,
                    ThirdSOPAssessmentMarks = dr["ThirdSOPAssessmentMarks"] != DBNull.Value ? Convert.ToInt32(dr["ThirdSOPAssessmentMarks"]) : 0,
                    ThirdWorkAssessmentMarks = dr["ThirdWorkAssessmentMarks"] != DBNull.Value ? Convert.ToInt32(dr["ThirdWorkAssessmentMarks"]) : 0,
                    ThirdCycleAssessment = dr["ThirdCycleAssessment"] != DBNull.Value ? Convert.ToInt32(dr["ThirdCycleAssessment"]) : 0,



                };

            }
            Session["SecondCategoryId"] = obj.SecondCategoryId;
            Session["SecondStationId"] = obj.SecondStationId;
            Session["SecondModuleId"] = obj.SecondModuleId;
            Session["SecondSectionId"] = obj.SecondSectionId;

            Session["ThirdCategoryId"] = obj.ThirdCategoryId;
            Session["ThirdStationId"] = obj.ThirdStationId;
            Session["ThirdModuleId"] = obj.ThirdModuleId;
            Session["ThirdSectionId"] = obj.ThirdSectionId;

            Session["ShiftId"] = obj.ShiftId;
            Session["SecondSopTraining"] = obj.SecondSopTraining;
            Session["SecondSopTraining2"] = obj.SecondSopTraining2;

            Session["ThirdSopTraining"] = obj.ThirdSopTraining;
            Session["ThirdSopTraining2"] = obj.ThirdSopTraining2;

            Session["SopTraining2"] = obj.SopTraining2;
            Session["WeekoffId"] = obj.WeekoffId;
            Session["ShopfloorTraining"] = obj.ShopfloorTraining;
            Session["FiveSTraining"] = obj.FiveSTraining;
            Session["ESDTraining"] = obj.ESDTraining;
            Session["CustomerMILTraining"] = obj.CustomerMILTraining;
            Session["QualityAlertTraining"] = obj.QualityAlertTraining;
            Session["SafetyTraining"] = obj.SafetyTraining;
            Session["SopTheory"] = obj.SopTheory;
            Session["OnJobTraining"] = obj.OnJobTraining;

            obj.Lines = _objAsset.GetLine();
            obj.Projects = _objAsset.GetProject();



            if ((int?)Session["SecondSopTraining"] > 0)
            {

                obj.SecondSopTraining = (int)Session["SecondSopTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SecondSopTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SecondSopTraining2"] > 0)
            {

                obj.SecondSopTraining2 = (int)Session["SecondSopTraining2"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SecondSopTraining2 = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ThirdSopTraining"] > 0)
            {

                obj.ThirdSopTraining = (int)Session["ThirdSopTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ThirdSopTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ThirdSopTraining2"] > 0)
            {

                obj.ThirdSopTraining2 = (int)Session["ThirdSopTraining2"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ThirdSopTraining2 = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["CustomerMILTraining"] > 0)
            {

                obj.CustomerMILTraining = (int)Session["CustomerMILTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.CustomerMILTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["QualityAlertTraining"] > 0)
            {

                obj.QualityAlertTraining = (int)Session["QualityAlertTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.QualityAlertTraining = obj.Statuss[1].StatusId;
                }
            }

            if ((int?)Session["SafetyTraining"] > 0)
            {

                obj.SafetyTraining = (int)Session["SafetyTraining"];
            }
            else
            {

                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SafetyTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTheory"] > 0)
            {

                obj.SopTheory = (int)Session["SopTheory"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTheory = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["OnJobTraining"] > 0)
            {

                obj.OnJobTraining = (int)Session["OnJobTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.OnJobTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int)Session["ShopfloorTraining"] > 0)
            {

                obj.ShopfloorTraining = (int)Session["ShopfloorTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ShopfloorTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["FiveSTraining"] > 0)
            {

                obj.FiveSTraining = (int)Session["FiveSTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.FiveSTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ESDTraining"] > 0)
            {
                obj.ESDTraining = (int)Session["ESDTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ESDTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }



            //obj.Stages = _objTemEmp.GetStages();

            //obj.Dayss = _objTemEmp.GetDays();
            //obj.Zones = _objTeamEmp.GetZones();
            obj.TrainingDays = _objTemEmp.GetTrainingDays();
            obj.TrainingDayss = _objTemEmp.GetTrainingDays();
            obj.Modules = _objTemEmp.GetModules();
            //obj.Shifts = _objTemEmp.GetShift();
            obj.Statuss = _objTemEmp.GetStatus();
            //obj.Weekoffs = _objTemEmp.GetWeekoff();



            if (obj.Shopfloor != 0)
            {
                Session["Shopfloor"] = obj.Shopfloor;
            }

            if (obj.FivesMarks != 0)
            {
                Session["FivesMarks"] = obj.FivesMarks;
            }
            Session["Days"] = obj.Dayss;
            Session["Zones"] = obj.Zones;
            Session["Status"] = obj.Statuss;
            Session["Stagess"] = obj.Stages;
            Session["Station"] = obj.Stations;
            Session["Modules"] = obj.Modules;
            Session["Shift"] = obj.Shifts;
            Session["Weekoff"] = obj.Weekoffs;
            Session["TrainingDays"] = obj.TrainingDays;
            Session["TrainingDayss"] = obj.TrainingDayss;

            Session["Lines"] = obj.Lines;

            //Hemanth
            //obj.Sections = _objAssetDAL.GetSections();
            //Session["Sections"] = obj.Sections;
            //obj.Modules = new List<DataObjectLayer.Module>();
            //Session["Module"] = obj.Modules;

            //Testing
            // Populate Section dropdown always
            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;

            // Dynamically fetch Modules only if SectionId > 0
            if (obj.SecondSectionId > 0)
            {
                DataTable moduleDt = _objTeamEmpDal.GetModuleBySection(obj.SecondSectionId);
                obj.Modules = moduleDt.DataTableToList<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }
            else
            {
                obj.Modules = new List<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }

            // Dynamically fetch Stations only if ModuleId > 0
            if (obj.SecondModuleId > 0)
            {
                DataTable stationDt = _objTeamEmpDal.GetStationByModule(obj.SecondModuleId);
                obj.Stations = stationDt.DataTableToList<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }
            else
            {
                obj.Stations = new List<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }

            // Dynamically fetch Categories only if StationId > 0
            if (obj.SecondStationId > 0)
            {
                DataTable categoryDt = _objTeamEmpDal.GetCategoryByStation(obj.SecondStationId);
                obj.Categories = categoryDt.DataTableToList<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }
            else
            {
                obj.Categories = new List<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }

            //

            obj.Sectionss = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sectionss;

            if (obj.ThirdSectionId > 0)
            {
                DataTable moduleDt = _objTeamEmpDal.GetModuleBySection(obj.ThirdSectionId);
                obj.Moduless = moduleDt.DataTableToList<DataObjectLayer.Module>();
                Session["ThirdModule"] = obj.Moduless;
            }
            else
            {
                obj.Moduless = new List<DataObjectLayer.Module>();
                Session["ThirdModule"] = obj.Moduless;
            }

            // Dynamically fetch Stations only if ModuleId > 0
            if (obj.ThirdModuleId > 0)
            {
                DataTable stationDt = _objTeamEmpDal.GetStationByModule(obj.ThirdModuleId);
                obj.Stationss = stationDt.DataTableToList<DataObjectLayer.Station>();
                Session["ThirdStation"] = obj.Stationss;
            }
            else
            {
                obj.Stationss = new List<DataObjectLayer.Station>();
                Session["ThirdStation"] = obj.Stations;
            }

            // Dynamically fetch Categories only if StationId > 0
            if (obj.ThirdStationId > 0)
            {
                DataTable categoryDt = _objTeamEmpDal.GetCategoryByStation(obj.ThirdStationId);
                obj.Categoriess = categoryDt.DataTableToList<DataObjectLayer.Category>();
                Session["ThirdCategory"] = obj.Categoriess;
            }
            else
            {
                obj.Categoriess = new List<DataObjectLayer.Category>();
                Session["Category"] = obj.Categoriess;
            }

            return View(obj);
        }


        public ActionResult MultiSkillReportFinish(ReportViewModel modelReport)
        {
            modelReport.IsActive = true;
            modelReport.dtReports = _objTemEmp.GetDLMasterEmpDetailsForFinish(modelReport.LineId, modelReport.EmployeeId, modelReport.IsActive, modelReport.CategoryId, modelReport.ShiftId);
            return View(modelReport);
        }

        // Re-Training
        public ActionResult DLRetraining(ReportViewModel modelReport)
        {
            modelReport.dtReports = _objTemEmp.GetDLMasterEmpDetailsForFail();
            return View(modelReport);
        }

        [HttpGet]
        public ActionResult EditDLRetraining(int DLEmpId)
        {

            TeamDLEmployeeViewModel obj = new TeamDLEmployeeViewModel();
            DataTable dt = _objTemEmp.GetDLEmpById(DLEmpId);
            foreach (DataRow dr in dt.Rows)
            {


                obj = new TeamDLEmployeeViewModel
                {
                    Id = dr["DLEmpId"] != DBNull.Value ? Convert.ToInt16(dr["DLEmpId"]) : 0,
                    EmpName = dr["EmpName"] != DBNull.Value ? dr["EmpName"].ToString() : string.Empty,
                    IdNo = dr["IdNo"] != DBNull.Value ? dr["IdNo"].ToString() : string.Empty,
                    DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? dr["DateofJoining"].ToString() : string.Empty,
                    DayId = dr["DayId"] != DBNull.Value ? Convert.ToInt16(dr["DayId"]) : 0,
                    StageId = dr["Stage1"] != DBNull.Value ? Convert.ToInt16(dr["Stage1"]) : 0,
                    SopTheory = dr["SopTheory"] != DBNull.Value ? Convert.ToInt16(dr["SopTheory"]) : 0,
                    SOPExamMarks = dr["SOPExamMarks"] != DBNull.Value ? Convert.ToInt16(dr["SOPExamMarks"]) : 0,
                    SopTheoryResult = dr["SopTheoryResult"] != DBNull.Value ? dr["SopTheoryResult"].ToString() : string.Empty,
                    CableCuttingMarks = dr["CableCuttingMarks"] != DBNull.Value ? Convert.ToInt16(dr["CableCuttingMarks"]) : 0,
                    OnJobTraining = dr["OnJobTraining"] != DBNull.Value ? Convert.ToInt16(dr["OnJobTraining"]) : 0,
                    ShopfloorTraining = dr["ShopfloorTraining"] != DBNull.Value ? Convert.ToInt16(dr["ShopfloorTraining"]) : 0,
                    SopTraining = dr["SopTraining"] != DBNull.Value ? Convert.ToInt16(dr["SopTraining"]) : 0,
                    SopTraining2 = dr["SopTraining2"] != DBNull.Value ? Convert.ToInt16(dr["SopTraining2"]) : 0,
                    FiveSTraining = dr["FiveSTraining"] != DBNull.Value ? Convert.ToInt16(dr["FiveSTraining"]) : 0,
                    Image = dr["Image"] != DBNull.Value ? dr["Image"].ToString() : "0",
                    ProjectId = dr["ProjectId"] != DBNull.Value ? Convert.ToInt16(dr["ProjectId"]) : 0,
                    ESDTraining = dr["ESDTraining"] != DBNull.Value ? Convert.ToInt16(dr["ESDTraining"]) : 0,
                    SafetyTraining = dr["SafetyTraining"] != DBNull.Value ? Convert.ToInt16(dr["SafetyTraining"]) : 0,
                    CustomerMILTraining = dr["CustomerMILTraining"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILTraining"]) : 0,
                    QualityAlertTraining = dr["QualityAlertTraining"] != DBNull.Value ? Convert.ToInt16(dr["QualityAlertTraining"]) : 0,
                    Shopfloor = dr["Shopfloor"] != DBNull.Value ? Convert.ToInt16(dr["Shopfloor"]) : 0,
                    SafetyMarks = dr["SafetyMarks"] != DBNull.Value ? Convert.ToInt16(dr["SafetyMarks"]) : 0,
                    CustomerMILMarks = dr["CustomerMILMarks"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILMarks"]) : 0,
                    FivesMarks = dr["FivesMarks"] != DBNull.Value ? Convert.ToInt16(dr["FivesMarks"]) : 0,
                    ESDMarks = dr["ESDMarks"] != DBNull.Value ? Convert.ToInt16(dr["ESDMarks"]) : 0,
                    LineId = dr["Line"] != DBNull.Value ? Convert.ToInt16(dr["Line"]) : 0,
                    OjtDistribution = dr["OjtDistribution"] != DBNull.Value && Convert.ToBoolean(dr["OjtDistribution"]),
                    TrainingId = dr["TrainingDaysId"] != DBNull.Value ? Convert.ToInt16(dr["TrainingDaysId"]) : 0,
                    ModuleId = dr["ModuleId"] != DBNull.Value ? Convert.ToInt16(dr["ModuleId"]) : 0,
                    IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]),
                    ShiftId = dr["ShiftId"] != DBNull.Value ? Convert.ToInt16(dr["ShiftId"]) : 0,
                    WeekoffId = dr["WeekoffId"] != DBNull.Value ? Convert.ToInt16(dr["WeekoffId"]) : 0,
                    ZoneId = dr["ZoneId"] != DBNull.Value ? Convert.ToInt16(dr["ZoneId"]) : 0,
                    StationId = dr["StationId"] != DBNull.Value ? Convert.ToInt16(dr["StationId"]) : 0,
                    WorkAssessmentMarks = dr["WorkAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["WorkAssessmentMarks"]) : 0,
                    SOPAssessmentMarks = dr["SOPAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["SOPAssessmentMarks"]) : 0,
                    CycleAssessment = dr["CycleAssessment"] != DBNull.Value ? Convert.ToInt16(dr["CycleAssessment"]) : 0,
                    CommonAssessmentMarks = dr["CommonAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["CommonAssessmentMarks"]) : 0,
                    CategoryId = dr["CategoryId"] != DBNull.Value ? Convert.ToInt16(dr["CategoryId"]) : 0,
                    SectionId = dr["SectionId"] != DBNull.Value ? Convert.ToInt16(dr["SectionId"]) : 0,
                    PEBagAssembly = dr["PEBagAssembly"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssembly"]) : 0,
                    PEBagAssemblyMIL = dr["PEBagAssemblyMIL"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssemblyMIL"]) : 0,
                    PEBagAssemblyQuality = dr["PEBagAssemblyQuality"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssemblyQuality"]) : 0,
                    ARRSOPProcessMarks = dr["ARRSOPProcessMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRSOPProcessMarks"]) : 0,
                    ARRWorkQualityMarks = dr["ARRWorkQualityMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRWorkQualityMarks"]) : 0,
                    ARRCycleTimeMarks = dr["ARRCycleTimeMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRCycleTimeMarks"]) : 0,
                    TrainingIdd = dr["TrainingDaysIdd"] != DBNull.Value ? Convert.ToInt16(dr["TrainingDaysIdd"]) : 0,
                    Shop_Floor = dr["Shop_Floor"] != DBNull.Value ? dr["Shop_Floor"].ToString() : string.Empty,
                    FiveS_exam = dr["FiveS_exam"] != DBNull.Value ? dr["FiveS_exam"].ToString() : string.Empty,
                    ESD_exam = dr["ESD_exam"] != DBNull.Value ? dr["ESD_exam"].ToString() : string.Empty,
                    Safety_exam = dr["Safety_exam"] != DBNull.Value ? dr["Safety_exam"].ToString() : string.Empty,
                    Cable_Cutting_Machine_Exam = dr["Cable_Cutting_Machine_Exam"] != DBNull.Value ? dr["Cable_Cutting_Machine_Exam"].ToString() : string.Empty,
                    Cable_Cutting_Machine_Exam_secondary = dr["Cable_Cutting_Machine_Exam_secondary"] != DBNull.Value ? dr["Cable_Cutting_Machine_Exam_secondary"].ToString() : string.Empty,
                    Cable_Cutting_Machine_Exam_Teritory = dr["Cable_Cutting_Machine_Exam_Teritory"] != DBNull.Value ? dr["Cable_Cutting_Machine_Exam_Teritory"].ToString() : string.Empty,



                    //CableCuttingMarks = dr["CableCuttingMarks"] != DBNull.Value ? Convert.ToInt16(dr["CableCuttingMarks"]) : 0,
                    CHIMarks = dr["CHIMarks"] != DBNull.Value ? Convert.ToInt16(dr["CHIMarks"]) : 0,
                    FourSideMarks = dr["FourSideMarks"] != DBNull.Value ? Convert.ToInt16(dr["FourSideMarks"]) : 0,
                    WireCombMarks = dr["WireCombMarks"] != DBNull.Value ? Convert.ToInt16(dr["WireCombMarks"]) : 0,


                    //NewlyAdded
                    OSMarks = dr["OSMarks"] != DBNull.Value ? Convert.ToInt16(dr["OSMarks"]) : 0,
                    HBMarks = dr["HBMarks"] != DBNull.Value ? Convert.ToInt16(dr["HBMarks"]) : 0,
                    InnerMoldMarks = dr["InnerMoldMarks"] != DBNull.Value ? Convert.ToInt16(dr["InnerMoldMarks"]) : 0,
                    ShellCrimpMarks = dr["ShellCrimpMarks"] != DBNull.Value ? Convert.ToInt16(dr["ShellCrimpMarks"]) : 0,
                    KeptonMarks = dr["KeptonMarks"] != DBNull.Value ? Convert.ToInt16(dr["KeptonMarks"]) : 0,
                    //NewlyAdded

                    //261125
                    FacePlateMarks = dr["FacePlateMarks"] != DBNull.Value ? Convert.ToInt16(dr["FacePlateMarks"]) : 0,
                    ATEMarks = dr["ATEMarks"] != DBNull.Value ? Convert.ToInt16(dr["ATEMarks"]) : 0,
                    AOIMarks = dr["AOIMarks"] != DBNull.Value ? Convert.ToInt16(dr["AOIMarks"]) : 0,
                    MeasurementMarks = dr["MeasurementMarks"] != DBNull.Value ? Convert.ToInt16(dr["MeasurementMarks"]) : 0,
                    HankingMarks = dr["HankingMarks"] != DBNull.Value ? Convert.ToInt16(dr["HankingMarks"]) : 0,
                    APPTestMarks = dr["APPTestMarks"] != DBNull.Value ? Convert.ToInt16(dr["APPTestMarks"]) : 0,
                    Cosmetic01Marks = dr["Cosmetic01Marks"] != DBNull.Value ? Convert.ToInt16(dr["Cosmetic01Marks"]) : 0,
                    PCAMarks = dr["PCAMarks"] != DBNull.Value ? Convert.ToInt16(dr["PCAMarks"]) : 0,
                    Cosmetic02Marks = dr["PCAMarks"] != DBNull.Value ? Convert.ToInt16(dr["Cosmetic02Marks"]) : 0,
                    PackingMarks = dr["PackingMarks"] != DBNull.Value ? Convert.ToInt16(dr["PackingMarks"]) : 0,
                    //261125


                };

            }
            Session["ShiftId"] = obj.ShiftId;
            Session["SopTraining"] = obj.SopTraining;
            Session["SopTraining2"] = obj.SopTraining2;
            Session["WeekoffId"] = obj.WeekoffId;
            Session["ShopfloorTraining"] = obj.ShopfloorTraining;
            Session["FiveSTraining"] = obj.FiveSTraining;
            Session["ESDTraining"] = obj.ESDTraining;
            Session["CustomerMILTraining"] = obj.CustomerMILTraining;
            Session["QualityAlertTraining"] = obj.QualityAlertTraining;
            Session["SafetyTraining"] = obj.SafetyTraining;
            Session["SopTheory"] = obj.SopTheory;
            Session["OnJobTraining"] = obj.OnJobTraining;
            obj.Lines = _objAsset.GetLine();
            obj.Projects = _objAsset.GetProject();

            if ((int?)Session["SopTraining"] > 0)
            {

                obj.SopTraining = (int)Session["SopTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTraining2"] > 0)
            {

                obj.SopTraining2 = (int)Session["SopTraining2"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTraining2 = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["CustomerMILTraining"] > 0)
            {

                obj.CustomerMILTraining = (int)Session["CustomerMILTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.CustomerMILTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["QualityAlertTraining"] > 0)
            {

                obj.QualityAlertTraining = (int)Session["QualityAlertTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.QualityAlertTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SafetyTraining"] > 0)
            {

                obj.SafetyTraining = (int)Session["SafetyTraining"];
            }
            else
            {

                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SafetyTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTheory"] > 0)
            {

                obj.SopTheory = (int)Session["SopTheory"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTheory = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["OnJobTraining"] > 0)
            {

                obj.OnJobTraining = (int)Session["OnJobTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.OnJobTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int)Session["ShopfloorTraining"] > 0)
            {

                obj.ShopfloorTraining = (int)Session["ShopfloorTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ShopfloorTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["FiveSTraining"] > 0)
            {

                obj.FiveSTraining = (int)Session["FiveSTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.FiveSTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ESDTraining"] > 0)
            {
                obj.ESDTraining = (int)Session["ESDTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ESDTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            obj.Stages = _objTemEmp.GetStages();
            obj.Dayss = _objTemEmp.GetDays();
            obj.Zones = _objTeamEmp.GetZones();
            obj.TrainingDays = _objTemEmp.GetTrainingDays();
            obj.TrainingDayss = _objTemEmp.GetTrainingDays();
            obj.Modules = _objTemEmp.GetModules();
            obj.Shifts = _objTemEmp.GetShift();
            obj.Statuss = _objTemEmp.GetStatus();
            obj.Weekoffs = _objTemEmp.GetWeekoff();
            if (obj.Shopfloor != 0)
            {
                Session["Shopfloor"] = obj.Shopfloor;
            }

            if (obj.FivesMarks != 0)
            {
                Session["FivesMarks"] = obj.FivesMarks;
            }
            Session["Days"] = obj.Dayss;
            Session["Zones"] = obj.Zones;
            Session["Status"] = obj.Statuss;
            Session["Stagess"] = obj.Stages;
            Session["Station"] = obj.Stations;
            Session["Modules"] = obj.Modules;
            Session["Shift"] = obj.Shifts;
            Session["Weekoff"] = obj.Weekoffs;
            Session["TrainingDays"] = obj.TrainingDays;
            Session["TrainingDayss"] = obj.TrainingDayss;

            Session["Lines"] = obj.Lines;

            //Hemanth
            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;


            //Testing
            // Populate Section dropdown always
            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;

            // Dynamically fetch Modules only if SectionId > 0
            if (obj.SectionId > 0)
            {
                DataTable moduleDt = _objTeamEmpDal.GetModuleBySection(obj.SectionId);
                obj.Modules = moduleDt.DataTableToList<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }
            else
            {
                obj.Modules = new List<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }

            // Dynamically fetch Stations only if ModuleId > 0
            if (obj.ModuleId > 0)
            {
                DataTable stationDt = _objTeamEmpDal.GetStationByModule(obj.ModuleId);
                obj.Stations = stationDt.DataTableToList<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }
            else
            {
                obj.Stations = new List<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }

            // Dynamically fetch Categories only if StationId > 0
            if (obj.StationId > 0)
            {
                DataTable categoryDt = _objTeamEmpDal.GetCategoryByStation(obj.StationId);
                obj.Categories = categoryDt.DataTableToList<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }
            else
            {
                obj.Categories = new List<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }

            return View(obj);

        }

        //Re-Training Update
        [HttpPost]
        public ActionResult UpdateDLRetraining(TeamDLEmployeeViewModel model, HttpPostedFileBase VideoUpload)
        {
            String profilePic = string.Empty;
            string DirectPath = string.Empty;
            model.Dayss = (List<Day>)Session["Dayss"];
            model.Statuss = (List<Status>)Session["Status"];
            model.Zones = (List<Zone>)Session["Zones"];
            model.Stages = (List<Stage>)Session["Stagess"];
            model.Stations = (List<Station>)Session["Station"];
            model.Lines = (List<Line>)Session["Lines"];
            model.TrainingDays = (List<TrainingDays>)Session["TrainingDays"];
            model.Modules = (List<Module>)Session["Modules"];
            model.Shifts = (List<Shift>)Session["Shift"];
            model.Weekoffs = (List<Weekoff>)Session["Weekoff"];



            TeamEmployee objEmp = new TeamEmployee();
            objEmp.Id = model.Id;


            if (Session["Shopfloor"] == null)
            {
                objEmp.Shopfloor = model.Shopfloor;

            }
            else
            {
                objEmp.Shopfloor = Convert.ToInt32(Session["Shopfloor"]);

            }

            if (Session["FivesMarks"] == null)
            {
                objEmp.FivesMarks = model.FivesMarks;

            }
            else
            {
                objEmp.FivesMarks = Convert.ToInt32(Session["FivesMarks"]);

            }


            objEmp.LineId = model.LineId;
            //objEmp.StageId = model.StageId;
            objEmp.OjtDistribution = model.OjtDistribution;
            objEmp.StationId = model.StationId;
            objEmp.ModuleId = model.ModuleId;
            objEmp.SectionId = model.SectionId;
            objEmp.SopTraining = model.SopTraining;
            objEmp.SopTraining2 = model.SopTraining2;
            objEmp.CategoryId = model.CategoryId;
            objEmp.StageId = model.StageId;
            //objEmp.TrainingId = model.TrainingId;
            objEmp.IsActive = model.IsActive;
            objEmp.CreatedBy = Session["EmpNumber"].ToString();
            objEmp.Image = profilePic;
            objEmp.ShiftId = model.ShiftId;
            objEmp.WeekoffId = model.WeekoffId;
            objEmp.OnJobTraining = model.OnJobTraining;
            objEmp.SopTheory = model.SopTheory;
            objEmp.ShopfloorTraining = model.ShopfloorTraining;
            objEmp.CustomerMILTraining = model.CustomerMILTraining;
            objEmp.QualityAlertTraining = model.QualityAlertTraining;
            objEmp.ESDTraining = model.ESDTraining;
            objEmp.FiveSTraining = model.FiveSTraining;
            objEmp.SafetyTraining = model.SafetyTraining;
            objEmp.FivesMarks = model.FivesMarks;
            objEmp.Shopfloor = model.Shopfloor;
            objEmp.ZoneId = model.ZoneId;
            objEmp.SopTheory = model.SopTheory;
            objEmp.DayId = model.DayId;
            objEmp.SopTheoryResult = model.SopTheoryResult;
            objEmp.SOPExamMarks = model.SOPExamMarks;
            objEmp.TrainingId = model.TrainingId;
            objEmp.TrainingIdd = model.TrainingIdd;


            int result = _objTemEmp.UpdateDLRetraining(objEmp, Session["EmpNumber"].ToString());

            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully  Created Employee Re-Training";
                return RedirectToAction("DLRetraining");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create Employee Re-Training !!!!");
            }

            return View(model);
        }

        [HttpGet]
        public ActionResult DLEmpDetailsForrefreshment()
        {
            ReportViewModel objmodel = new ReportViewModel();
            objmodel.dtReports = new DataTable();
            //objmodel.Stages = _objTemEmp.GetStages();
            //Session["Stage"] = objmodel.Stages;
            objmodel.Stations = _objTemEmp.GetStations();
            //objmodel.c = _objTemEmp.GetStations();
            //Session["Station"] = objmodel.Stations;
            //objmodel.Statuss = _objTemEmp.GetStatus();
            //Session["Status"] = objmodel.Statuss;
            objmodel.IsActive = true;
            return View(objmodel);
        }

        [HttpPost]
        public ActionResult DLEmpDetailsForrefreshment(ReportViewModel modelReport, string commad)
        {
            //modelReport.Stages = (List<Stage>)Session["Stage"];
            //modelReport.Stations = (List<Station>)Session["Station"];
            //modelReport.Statuss = (List<Status>)Session["Status"];
            modelReport.dtReports = _objTemEmp.GetDLMasterEmpDetailsForFinishMail(modelReport.LineId, modelReport.EmployeeId, modelReport.CategoryId, modelReport.ShiftId, modelReport.IsActive);
            return View(modelReport);
        }

        [HttpGet]
        public ActionResult EditDLTeamEmployeeForRefreshment(int DLEmpId)
        {

            TeamDLEmployeeViewModel obj = new TeamDLEmployeeViewModel();
            DataTable dt = _objTemEmp.GetDLEmpDetailsByIdForFinishMail(DLEmpId);
            foreach (DataRow dr in dt.Rows)
            {


                obj = new TeamDLEmployeeViewModel
                {

                    Id = dr["DLEmpId"] != DBNull.Value ? Convert.ToInt16(dr["DLEmpId"]) : 0,
                    EmpName = dr["EmpName"] != DBNull.Value ? dr["EmpName"].ToString() : string.Empty,
                    IdNo = dr["IdNo"] != DBNull.Value ? dr["IdNo"].ToString() : string.Empty,
                    //DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? Convert.ToDateTime(dr["DateofJoining"]).ToString("dd-MM-yyyy") : string.Empty,
                    DateofJoiningg = dr["DateofJoining"] != DBNull.Value ? dr["DateofJoining"].ToString() : string.Empty,
                    DayId = dr["DayId"] != DBNull.Value ? Convert.ToInt16(dr["DayId"]) : 0,
                    //OnJobTraining = dr["Stage1"] != DBNull.Value ? Convert.ToInt16(dr["Stage1"]) : 0,
                    StageId = dr["Stage1"] != DBNull.Value ? Convert.ToInt16(dr["Stage1"]) : 0,
                    SopTheory = dr["SopTheory"] != DBNull.Value ? Convert.ToInt16(dr["SopTheory"]) : 0,
                    SOPExamMarks = dr["SOPExamMarks"] != DBNull.Value ? Convert.ToInt16(dr["SOPExamMarks"]) : 0,
                    SopTheoryResult = dr["SopTheoryResult"] != DBNull.Value ? dr["SopTheoryResult"].ToString() : string.Empty,
                    CableCuttingMarks = dr["CableCuttingMarks"] != DBNull.Value ? Convert.ToInt16(dr["CableCuttingMarks"]) : 0,
                    //Basic = dr["Basic"] != DBNull.Value ? Convert.ToInt16(dr["Basic"]) : 0,
                    //SopVideos = dr["SopVideos"] != DBNull.Value ? Convert.ToInt16(dr["SopVideos"]) : 0,
                    OnJobTraining = dr["OnJobTraining"] != DBNull.Value ? Convert.ToInt16(dr["OnJobTraining"]) : 0,
                    //ARRTestResult = dr["ARRTestResult"] != DBNull.Value ? Convert.ToInt16(dr["ARRTestResult"]) : 0,
                    ShopfloorTraining = dr["ShopfloorTraining"] != DBNull.Value ? Convert.ToInt16(dr["ShopfloorTraining"]) : 0,
                    SopTraining = dr["SopTraining"] != DBNull.Value ? Convert.ToInt16(dr["SopTraining"]) : 0,
                    SopTraining2 = dr["SopTraining2"] != DBNull.Value ? Convert.ToInt16(dr["SopTraining2"]) : 0,
                    FiveSTraining = dr["FiveSTraining"] != DBNull.Value ? Convert.ToInt16(dr["FiveSTraining"]) : 0,
                    Image = dr["Image"] != DBNull.Value ? dr["Image"].ToString() : "0",
                    ProjectId = dr["ProjectId"] != DBNull.Value ? Convert.ToInt16(dr["ProjectId"]) : 0,
                    ESDTraining = dr["ESDTraining"] != DBNull.Value ? Convert.ToInt16(dr["ESDTraining"]) : 0,
                    SafetyTraining = dr["SafetyTraining"] != DBNull.Value ? Convert.ToInt16(dr["SafetyTraining"]) : 0,
                    CustomerMILTraining = dr["CustomerMILTraining"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILTraining"]) : 0,
                    QualityAlertTraining = dr["QualityAlertTraining"] != DBNull.Value ? Convert.ToInt16(dr["QualityAlertTraining"]) : 0,
                    Shopfloor = dr["Shopfloor"] != DBNull.Value ? Convert.ToInt16(dr["Shopfloor"]) : 0,
                    SafetyMarks = dr["SafetyMarks"] != DBNull.Value ? Convert.ToInt16(dr["SafetyMarks"]) : 0,
                    CustomerMILMarks = dr["CustomerMILMarks"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILMarks"]) : 0,
                    //CustomerMILMarks = dr["CustomerMILMarks"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILMarks"]) : 0,
                    //Session["Shopfloor"] = Shopfloor,
                    FivesMarks = dr["FivesMarks"] != DBNull.Value ? Convert.ToInt16(dr["FivesMarks"]) : 0,
                    ESDMarks = dr["ESDMarks"] != DBNull.Value ? Convert.ToInt16(dr["ESDMarks"]) : 0,
                    //Session["ARRTestResult"] = ARRTestResult,
                    LineId = dr["Line"] != DBNull.Value ? Convert.ToInt16(dr["Line"]) : 0,
                    //Station = dr["Station"] != DBNull.Value ? Convert.ToInt16(dr["Station"]) : 0,
                    OjtDistribution = dr["OjtDistribution"] != DBNull.Value && Convert.ToBoolean(dr["OjtDistribution"]),
                    TrainingId = dr["TrainingDaysId"] != DBNull.Value ? Convert.ToInt16(dr["TrainingDaysId"]) : 0,
                    ModuleId = dr["ModuleId"] != DBNull.Value ? Convert.ToInt16(dr["ModuleId"]) : 0,
                    IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]),
                    ShiftId = dr["ShiftId"] != DBNull.Value ? Convert.ToInt16(dr["ShiftId"]) : 0,
                    WeekoffId = dr["WeekoffId"] != DBNull.Value ? Convert.ToInt16(dr["WeekoffId"]) : 0,
                    //ShopfloorTraining = dr["ShopfloorTraining"] != DBNull.Value ? Convert.ToInt16(dr["ShopfloorTraining"]) : 0,
                    //CustomerMILTraining = dr["CustomerMILTraining"] != DBNull.Value ? Convert.ToInt16(dr["CustomerMILTraining"]) : 0,
                    //QualityAlertTraining = dr["QualityAlertTraining"] != DBNull.Value ? Convert.ToInt16(dr["QualityAlertTraining"]) : 0
                    ZoneId = dr["ZoneId"] != DBNull.Value ? Convert.ToInt16(dr["ZoneId"]) : 0,
                    StationId = dr["StationId"] != DBNull.Value ? Convert.ToInt16(dr["StationId"]) : 0,
                    WorkAssessmentMarks = dr["WorkAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["WorkAssessmentMarks"]) : 0,
                    SOPAssessmentMarks = dr["SOPAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["SOPAssessmentMarks"]) : 0,
                    CycleAssessment = dr["CycleAssessment"] != DBNull.Value ? Convert.ToInt16(dr["CycleAssessment"]) : 0,
                    CommonAssessmentMarks = dr["CommonAssessmentMarks"] != DBNull.Value ? Convert.ToInt16(dr["CommonAssessmentMarks"]) : 0,

                    CategoryId = dr["CategoryId"] != DBNull.Value ? Convert.ToInt16(dr["CategoryId"]) : 0,
                    SectionId = dr["SectionId"] != DBNull.Value ? Convert.ToInt16(dr["SectionId"]) : 0,

                    PEBagAssembly = dr["PEBagAssembly"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssembly"]) : 0,
                    PEBagAssemblyMIL = dr["PEBagAssemblyMIL"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssemblyMIL"]) : 0,
                    PEBagAssemblyQuality = dr["PEBagAssemblyQuality"] != DBNull.Value ? Convert.ToInt16(dr["PEBagAssemblyQuality"]) : 0,
                    ARRSOPProcessMarks = dr["ARRSOPProcessMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRSOPProcessMarks"]) : 0,
                    ARRWorkQualityMarks = dr["ARRWorkQualityMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRWorkQualityMarks"]) : 0,
                    ARRCycleTimeMarks = dr["ARRCycleTimeMarks"] != DBNull.Value ? Convert.ToInt16(dr["ARRCycleTimeMarks"]) : 0,
                    TrainingIdd = dr["TrainingDaysIdd"] != DBNull.Value ? Convert.ToInt16(dr["TrainingDaysIdd"]) : 0

                    //Station = dr["Station"] != DBNull.Value ? Convert.ToInt16(dr["Station"]) : 0,
                };

            }
            Session["ShiftId"] = obj.ShiftId;
            Session["SopTraining"] = obj.SopTraining;
            Session["SopTraining2"] = obj.SopTraining2;
            Session["WeekoffId"] = obj.WeekoffId;
            Session["ShopfloorTraining"] = obj.ShopfloorTraining;
            Session["FiveSTraining"] = obj.FiveSTraining;
            Session["ESDTraining"] = obj.ESDTraining;
            Session["CustomerMILTraining"] = obj.CustomerMILTraining;
            Session["QualityAlertTraining"] = obj.QualityAlertTraining;
            Session["SafetyTraining"] = obj.SafetyTraining;
            Session["SopTheory"] = obj.SopTheory;
            Session["OnJobTraining"] = obj.OnJobTraining;
            // Session["FiveSTraining"] = obj;
            obj.Lines = _objAsset.GetLine();
            obj.Projects = _objAsset.GetProject();



            if ((int?)Session["SopTraining"] > 0)
            {
                // obj.Statuss = _objTemEmp.GetStatus();
                obj.SopTraining = (int)Session["SopTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTraining2"] > 0)
            {
                // obj.Statuss = _objTemEmp.GetStatus();
                obj.SopTraining2 = (int)Session["SopTraining2"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTraining2 = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["CustomerMILTraining"] > 0)
            {
                // obj.Statuss = _objTemEmp.GetStatus();
                obj.CustomerMILTraining = (int)Session["CustomerMILTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.CustomerMILTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["QualityAlertTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.QualityAlertTraining = (int)Session["QualityAlertTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.QualityAlertTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SafetyTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.SafetyTraining = (int)Session["SafetyTraining"];
            }
            else
            {

                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SafetyTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["SopTheory"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.SopTheory = (int)Session["SopTheory"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.SopTheory = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["OnJobTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.OnJobTraining = (int)Session["OnJobTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.OnJobTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int)Session["ShopfloorTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.ShopfloorTraining = (int)Session["ShopfloorTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ShopfloorTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["FiveSTraining"] > 0)
            {
                //obj.Statuss = _objTemEmp.GetStatus();
                obj.FiveSTraining = (int)Session["FiveSTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.FiveSTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            if ((int?)Session["ESDTraining"] > 0)
            {
                obj.ESDTraining = (int)Session["ESDTraining"];
            }
            else
            {
                obj.Statuss = _objTemEmp.GetStatus();
                if (obj.Statuss != null && obj.Statuss.Count >= 2)
                {
                    obj.ESDTraining = obj.Statuss[1].StatusId;  // 2nd value in list
                }
            }

            //obj.Stages = new List<Stage>();

            obj.Stages = _objTemEmp.GetStages();
            //obj.Stations = _objTemEmp.GetStations();
            obj.Dayss = _objTemEmp.GetDays();
            obj.Zones = _objTeamEmp.GetZones();
            obj.TrainingDays = _objTemEmp.GetTrainingDays();
            obj.TrainingDayss = _objTemEmp.GetTrainingDays();
            obj.Modules = _objTemEmp.GetModules();
            obj.Shifts = _objTemEmp.GetShift();
            obj.Statuss = _objTemEmp.GetStatus();
            obj.Weekoffs = _objTemEmp.GetWeekoff();
            if (obj.Shopfloor != 0)
            {
                Session["Shopfloor"] = obj.Shopfloor;
            }

            if (obj.FivesMarks != 0)
            {
                Session["FivesMarks"] = obj.FivesMarks;
            }
            Session["Days"] = obj.Dayss;
            Session["Zones"] = obj.Zones;
            Session["Status"] = obj.Statuss;
            Session["Stagess"] = obj.Stages;
            Session["Station"] = obj.Stations;
            Session["Modules"] = obj.Modules;
            Session["Shift"] = obj.Shifts;
            Session["Weekoff"] = obj.Weekoffs;
            Session["TrainingDays"] = obj.TrainingDays;
            Session["TrainingDayss"] = obj.TrainingDayss;
            //  Session["Categories"] = obj.Categories;
            //   Session["Shift"] = obj.Shifts;
            Session["Lines"] = obj.Lines;

            //Hemanth
            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;
            //obj.Modules = new List<DataObjectLayer.Module>();
            //Session["Module"] = obj.Modules;

            //Testing
            // Populate Section dropdown always
            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;

            // Dynamically fetch Modules only if SectionId > 0
            if (obj.SectionId > 0)
            {
                DataTable moduleDt = _objTeamEmpDal.GetModuleBySection(obj.SectionId);
                obj.Modules = moduleDt.DataTableToList<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }
            else
            {
                obj.Modules = new List<DataObjectLayer.Module>();
                Session["Module"] = obj.Modules;
            }

            // Dynamically fetch Stations only if ModuleId > 0
            if (obj.ModuleId > 0)
            {
                DataTable stationDt = _objTeamEmpDal.GetStationByModule(obj.ModuleId);
                obj.Stations = stationDt.DataTableToList<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }
            else
            {
                obj.Stations = new List<DataObjectLayer.Station>();
                Session["Station"] = obj.Stations;
            }

            // Dynamically fetch Categories only if StationId > 0
            if (obj.StationId > 0)
            {
                DataTable categoryDt = _objTeamEmpDal.GetCategoryByStation(obj.StationId);
                obj.Categories = categoryDt.DataTableToList<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }
            else
            {
                obj.Categories = new List<DataObjectLayer.Category>();
                Session["Category"] = obj.Categories;
            }

            return View(obj);

        }

        [HttpPost]
        public ActionResult UpdateDLTeamEmployeeForRefreshment(TeamDLEmployeeViewModel model, HttpPostedFileBase VideoUpload)
        {
            String profilePic = string.Empty;
            string DirectPath = string.Empty;
            model.Dayss = (List<Day>)Session["Dayss"];
            model.Statuss = (List<Status>)Session["Status"];
            model.Zones = (List<Zone>)Session["Zones"];
            model.Stages = (List<Stage>)Session["Stagess"];
            model.Stations = (List<Station>)Session["Station"];
            model.Lines = (List<Line>)Session["Lines"];
            model.TrainingDays = (List<TrainingDays>)Session["TrainingDays"];
            model.Modules = (List<Module>)Session["Modules"];
            model.Shifts = (List<Shift>)Session["Shift"];
            model.Weekoffs = (List<Weekoff>)Session["Weekoff"];

            //if (!ModelState.IsValid)
            //    return View(model);

            if (VideoUpload != null)
            {
                string fileName = Path.GetFileName(VideoUpload.FileName);
                int fileSize = VideoUpload.ContentLength;
                int Size = fileSize / 1000;
                VideoUpload.SaveAs(Server.MapPath("~/VideoFileUpload/" + fileName));
                DirectPath = "~/VideoFileUpload/" + fileName;
            }

            if (VideoUpload != null)
            {
                MemoryStream target = new MemoryStream();
                VideoUpload.InputStream.CopyTo(target);
                byte[] data = target.ToArray();
                profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;
            }

            TeamEmployee objEmp = new TeamEmployee();
            objEmp.Id = model.Id;
            //objEmp.EmpName = model.EmpName;
            //objEmp.IdNo = model.IdNo;
            //objEmp.DateofJoiningg = model.DateofJoiningg;
            //objEmp.Basic = model.Basic;
            //objEmp.SopVideos = model.SopVideos;
            //objEmp.OnJobTraining = model.OnJobTraining;
            //if (Session["ARRTestResult"]==null)
            //{
            //    objEmp.ARRTestResult = model.ARRTestResult;
            //}
            //int resultt;

            if (Session["Shopfloor"] == null)
            {
                objEmp.Shopfloor = model.Shopfloor;
                //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);
            }
            else
            {
                objEmp.Shopfloor = Convert.ToInt32(Session["Shopfloor"]);
                //objEmp.ARRTestResult = model.ARRTestResult;
            }

            if (Session["FivesMarks"] == null)
            {
                objEmp.FivesMarks = model.FivesMarks;
                //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);
            }
            else
            {
                objEmp.FivesMarks = Convert.ToInt32(Session["FivesMarks"]);
                //objEmp.ARRTestResult = model.ARRTestResult;
            }

            //objEmp.ARRTestResult = Convert.ToInt32(Session["ARRTestResult"]);//model.ARRTestResult;
            //objEmp.LineId = model.LineId;
            //objEmp.StageId = model.StageId;
            objEmp.OjtDistribution = model.OjtDistribution;
            objEmp.StationId = model.StationId;
            objEmp.ModuleId = model.ModuleId;
            objEmp.SectionId = model.SectionId;
            objEmp.SopTraining = model.SopTraining;
            objEmp.SopTraining2 = model.SopTraining2;
            objEmp.CategoryId = model.CategoryId;
            objEmp.StageId = model.StageId;
            //objEmp.TrainingId = model.TrainingId;
            objEmp.IsActive = model.IsActive;
            objEmp.CreatedBy = Session["EmpNumber"].ToString();
            //objEmp.Image = profilePic;
            objEmp.ShiftId = model.ShiftId;
            objEmp.WeekoffId = model.WeekoffId;
            objEmp.OnJobTraining = model.OnJobTraining;
            objEmp.SopTheory = model.SopTheory;
            objEmp.ShopfloorTraining = model.ShopfloorTraining;
            objEmp.CustomerMILTraining = model.CustomerMILTraining;
            objEmp.QualityAlertTraining = model.QualityAlertTraining;
            objEmp.ESDTraining = model.ESDTraining;
            objEmp.FiveSTraining = model.FiveSTraining;
            objEmp.SafetyTraining = model.SafetyTraining;
            objEmp.FivesMarks = model.FivesMarks;
            objEmp.Shopfloor = model.Shopfloor;
            objEmp.ZoneId = model.ZoneId;
            objEmp.SopTheory = model.SopTheory;
            objEmp.DayId = model.DayId;
            objEmp.SopTheoryResult = model.SopTheoryResult;
            objEmp.SOPExamMarks = model.SOPExamMarks;
            objEmp.TrainingId = model.TrainingId;
            objEmp.TrainingIdd = model.TrainingIdd;

            //objEmp.SOPAssessmentMarks = model.SOPAssessmentMarks;
            //objEmp.WorkAssessmentMarks = model.WorkAssessmentMarks;
            //objEmp.CycleAssessment = model.CycleAssessment;

            int result = _objTemEmp.UpdateDLEmployees(objEmp, Session["EmpNumber"].ToString());

            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully  Created Employee";
                return RedirectToAction("DLEmpDetailsForrefreshment");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create Assets!!!!");
            }

            return View(model);
        }

        [HttpGet]
        public ActionResult RptLiveOPManagement()
        {
            LiveOPManagementModelView objmodel = new LiveOPManagementModelView();
            objmodel.dtReports = new DataTable();
            return View(objmodel);
        }

        [HttpPost]
        public ActionResult RptLiveOPManagement(LiveOPManagementModelView modelReport, string FromDate, string ToDate)
        {
            //modelReport.Stages = (List<Stage>)Session["Stage"];
            //modelReport.Stations = (List<Station>)Session["Station"];
            //modelReport.Statuss = (List<Status>)Session["Status"];
            modelReport.dtReports = _objTemEmp.OPManagementPerformanceDashBoardReport(modelReport.FromDate, modelReport.ToDate);
            return View(modelReport);
        }

        [HttpGet]
        public ActionResult RptomsAttendanceReport()
        {
            LiveOPManagementModelView objmodel = new LiveOPManagementModelView();
            objmodel.Lines = _objAsset.GetOmsLine();
            Session["Lines"] = objmodel.Lines;

            objmodel.dtReports = new DataTable();
            return View(objmodel);
        }

        [HttpPost]
        public ActionResult RptomsAttendanceReport(LiveOPManagementModelView modelReport, int Line, string FromDate, string ToDate, string command)
        {
            switch (command)
            {
                case "Search":
                    modelReport.Lines = (List<omsLine>)Session["Lines"];
                    Session["FromDate"] = modelReport.FromDate;
                    Session["ToDate"] = modelReport.ToDate;
                    //modelReport.Stages = (List<Stage>)Session["Stage"];
                    //modelReport.Stations = (List<Station>)Session["Station"];
                    //modelReport.Statuss = (List<Status>)Session["Status"];
                    modelReport.dtReports = _objTemEmp.GetomsAttedanceDashboardReport(modelReport.Line, modelReport.FromDate, modelReport.ToDate);
                    break;
            }
            if (command == "ALL")
            {
                modelReport.dtReports = _objTemEmp.GetomsAttedanceDashboardReportForDownload(modelReport.Line, modelReport.FromDate, modelReport.ToDate);
                Session["Reports"] = modelReport.dtReports;
                return ExportToCsv(modelReport.dtReports, "OMSDashboardData.csv");
            }
            return View("RptomsAttendanceReport", modelReport);
        }



        [HttpGet]
        public ActionResult RptomsAttendanceReportForEmployee(string EmpId)
        {
            LiveOPManagementModelView objmodel = new LiveOPManagementModelView();
            //objmodel.Lines = _objAsset.GetOmsLine();
            //Session["Lines"] = objmodel.Lines;

            //Session["FromDate"] = objmodel.FromDate;
            objmodel.FromDate = Session["FromDate"].ToString();
            objmodel.ToDate = Session["ToDate"].ToString();
            //Session["FromDate"] = objmodel.FromDate;
            //Session["ToDate"] = objmodel.ToDate;

            objmodel.dtReports = new DataTable();
            return View(objmodel);
        }

        [HttpPost]
        public ActionResult RptomsAttendanceReportForEmployee(LiveOPManagementModelView modelReport, string FromDate, string ToDate, string command)
        {
            //modelReport.Lines = (List<omsLine>)Session["Lines"];
            //modelReport.Stages = (List<Stage>)Session["Stage"];
            //modelReport.Stations = (List<Station>)Session["Station"];
            //modelReport.Statuss = (List<Status>)Session["Status"];

            modelReport.dtReports = _objTemEmp.GetomsAttedanceDashboardReportPerEmployee(modelReport.EmpId, modelReport.FromDate, modelReport.ToDate);
            //return View(modelReport);




            return View(modelReport);
        }

        //[HttpGet]
        //public ActionResult RptomsAttendanceReportShiftB()
        //{
        //    LiveOPManagementModelView objmodel = new LiveOPManagementModelView();
        //    objmodel.Lines = _objAsset.GetOmsLine();
        //    Session["Lines"] = objmodel.Lines;

        //    objmodel.dtReports = new DataTable();
        //    return View(objmodel);
        //}

        //[HttpPost]
        //public ActionResult RptomsAttendanceReportShiftB(LiveOPManagementModelView modelReport, int Line, string FromDate, string ToDate, string command)
        //{
        //    switch (command)
        //    {
        //        case "Search":
        //            modelReport.Lines = (List<omsLine>)Session["Lines"];
        //            Session["FromDate"] = modelReport.FromDate;
        //            Session["ToDate"] = modelReport.ToDate;
        //            //modelReport.Stages = (List<Stage>)Session["Stage"];
        //            //modelReport.Stations = (List<Station>)Session["Station"];
        //            //modelReport.Statuss = (List<Status>)Session["Status"];
        //            modelReport.dtReports = _objTemEmp.GetomsAttedanceDashboardReportShiftB(modelReport.Line, modelReport.FromDate, modelReport.ToDate);
        //            break;
        //    }
        //    if (command == "ALL")
        //    {
        //        modelReport.dtReports = _objTemEmp.GetomsAttendanceDailyReportPerEmployeeForDownloadShiftB(modelReport.Line, modelReport.FromDate, modelReport.ToDate);
        //        Session["Reports"] = modelReport.dtReports;
        //        return ExportToCsv(modelReport.dtReports, "OMSDashboardDataShiftB.csv");
        //    }
        //    return View("RptomsAttendanceReport", modelReport);
        //}

        //[HttpGet]
        //public ActionResult RptomsAttendanceReportForEmployeeShiftB(string EmpId)
        //{
        //    LiveOPManagementModelView objmodel = new LiveOPManagementModelView();
        //    //objmodel.Lines = _objAsset.GetOmsLine();
        //    //Session["Lines"] = objmodel.Lines;

        //    //Session["FromDate"] = objmodel.FromDate;
        //    objmodel.FromDate = Session["FromDate"].ToString();
        //    objmodel.ToDate = Session["ToDate"].ToString();
        //    //Session["FromDate"] = objmodel.FromDate;
        //    //Session["ToDate"] = objmodel.ToDate;

        //    objmodel.dtReports = new DataTable();
        //    return View(objmodel);
        //}

        //[HttpPost]
        //public ActionResult RptomsAttendanceReportForEmployeeShiftB(LiveOPManagementModelView modelReport, string FromDate, string ToDate, string command)
        //{
        //    //modelReport.Lines = (List<omsLine>)Session["Lines"];
        //    //modelReport.Stages = (List<Stage>)Session["Stage"];
        //    //modelReport.Stations = (List<Station>)Session["Station"];
        //    //modelReport.Statuss = (List<Status>)Session["Status"];

        //    modelReport.dtReports = _objTemEmp.GetomsAttedanceDashboardReportPerEmployeeShiftB(modelReport.EmpId, modelReport.FromDate, modelReport.ToDate);
        //    //return View(modelReport);




        //    return View(modelReport);
        //}

        //[HttpGet]
        //public ActionResult RptomsAttendanceReportForEmployeeShiftBNew(string EmpId)
        //{
        //    LiveOPManagementModelView objmodel = new LiveOPManagementModelView();
        //    //objmodel.Lines = _objAsset.GetOmsLine();
        //    //Session["Lines"] = objmodel.Lines;

        //    //Session["FromDate"] = objmodel.FromDate;
        //    objmodel.FromDate = Session["FromDate"].ToString();
        //    objmodel.ToDate = Session["ToDate"].ToString();
        //    //Session["FromDate"] = objmodel.FromDate;
        //    //Session["ToDate"] = objmodel.ToDate;

        //    objmodel.dtReports = new DataTable();
        //    return View(objmodel);
        //}

        //[HttpPost]
        //public ActionResult RptomsAttendanceReportForEmployeeShiftBNew(LiveOPManagementModelView modelReport, string FromDate, string ToDate, string command)
        //{
        //    //modelReport.Lines = (List<omsLine>)Session["Lines"];
        //    //modelReport.Stages = (List<Stage>)Session["Stage"];
        //    //modelReport.Stations = (List<Station>)Session["Station"];
        //    //modelReport.Statuss = (List<Status>)Session["Status"];

        //    modelReport.dtReports = _objTemEmp.GetomsAttedanceDashboardReportPerEmployeeShiftB(modelReport.EmpId, modelReport.FromDate, modelReport.ToDate);
        //    //return View(modelReport);




        //    return View(modelReport);
        //}

        #region --> DataTable Helper Method for CSV Export
        private ActionResult ExportToCsv(DataTable data, string fileName)
        {
            var sb = new StringBuilder();

            // Write header
            var columnNames = data.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            sb.AppendLine(string.Join(",", columnNames));

            // Write rows
            foreach (DataRow row in data.Rows)
            {
                var fields = row.ItemArray.Select(field =>
                    "\"" + field.ToString().Replace("\"", "\"\"") + "\""); // handle commas and quotes
                sb.AppendLine(string.Join(",", fields));
            }

            byte[] csvBytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(csvBytes, "text/csv", fileName.EndsWith(".csv") ? fileName : fileName + ".csv");
        }
        #endregion

        private ActionResult ExportToExcel(DataTable data, string fileName, string format = "xlsx")
        {
            var sb = new StringBuilder();

            // Write header
            var columnNames = data.Columns.Cast<DataColumn>().Select(c => c.ColumnName);
            sb.AppendLine(string.Join("\t", columnNames)); // tab-separated

            // Write rows
            foreach (DataRow row in data.Rows)
            {
                var fields = row.ItemArray.Select(field =>
                {
                    if (field == null) return "";
                    var value = field.ToString();
                    // Remove tabs, newlines, carriage returns
                    value = value.Replace("\t", " ").Replace("\n", " ").Replace("\r", " ");
                    // Optional: wrap in quotes if value contains special characters
                    if (value.Contains("\"") || value.Contains(","))
                    {
                        value = "\"" + value.Replace("\"", "\"\"") + "\"";
                    }
                    return value;
                });
                sb.AppendLine(string.Join("\t", fields));
            }

            // Convert to bytes with UTF-8 BOM
            byte[] bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();

            // Determine MIME type and extension based on format
            string mimeType;
            string fileExtension;

            switch (format.ToLower())
            {
                case "xls":
                    mimeType = "application/vnd.ms-excel";
                    fileExtension = ".xls";
                    break;
                case "xlsx":
                    mimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    fileExtension = ".xlsx";
                    break;
                case "csv":
                    mimeType = "text/csv";
                    fileExtension = ".csv";
                    break;
                case "tsv":
                    mimeType = "text/tab-separated-values";
                    fileExtension = ".tsv";
                    break;
                default:
                    mimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    fileExtension = ".xlsx";
                    break;
            }

            // Ensure file has correct extension
            string exportFileName = fileName.EndsWith(fileExtension) ? fileName : fileName + fileExtension;

            return File(bytes, mimeType, exportFileName);
        }






    }
}
