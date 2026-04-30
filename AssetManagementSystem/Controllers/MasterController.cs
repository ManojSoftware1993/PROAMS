using AssetManagementSystem.Filters;
using AssetManagementSystem.Models;
using BusinessLoginLayer;
using DataAccessLayer;
using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AssetManagementSystem.Utils;
using System.Data.SqlClient;
namespace AssetManagementSystem.Controllers
{
    [AuthenticateUser]
    [CheckSessionOut]
   // [NoDirectAccess]
   
    public class MasterController : Controller
    {
        string connectionString = @"Data Source=10.52.1.126;Initial Catalog=ProAMS;Persist Security Info=True;User ID=Foxlink;Password=India@123;";
        AssetBAL _objAsset = new AssetBAL();
        TeamEmployeeBLL _objTeamEmp = new TeamEmployeeBLL();
        TeamEmployeeBLL _objTemEmp = new TeamEmployeeBLL();
        AssetDAL _objAssetDAL = new AssetDAL();
        TeamEmployeeDAL _objTeamEmpDal = new TeamEmployeeDAL();
        Converters _cont = new Converters();
        ExportTypesClass _expClass = new ExportTypesClass();

        //ReportsBLL _objReport = new ReportsBLL();
        //
        // GET: /Master/

        public ActionResult Index()
        {
            return View();
        }
        #region -->Asset upload Get Method
        [HttpGet]
        public ActionResult UplaodAsset()
        {
            ReportViewModel model = new ReportViewModel();
            model.Lines = _objAsset.GetLine();
            Session["Lines"] = model.Lines;
            return View(model);
        }
        #endregion

        #region --> Raw data upload Post Method
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UplaodAsset(ReportViewModel model)
        {
            string filepath = string.Empty;


            string EmpNumber = (string)Session["EmpNumber"];
            if (model.UploadFile != null)
            {
                string path = Server.MapPath("~/Upload_Files/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filepath = path + "Temp";
                string extension = Path.GetExtension(model.UploadFile.FileName);
                model.UploadFile.SaveAs(filepath);

                string conString = string.Empty;
                //if (extension != ".xls")
                //{
                    switch (extension)
                    {
                        case ".xls": //Excel 97-03.
                            conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                            break;
                        case ".xlsx": //Excel 07 and above.
                            conString = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                            break;
                    }

                    conString = string.Format(conString, filepath);

                    using (OleDbConnection connExcel = new OleDbConnection(conString))
                    {
                        using (OleDbCommand cmdExcel = new OleDbCommand())
                        {
                            using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                            {
                                DataTable dt = new DataTable();
                                cmdExcel.Connection = connExcel;

                                //Get the name of First Sheet.
                                connExcel.Open();
                                DataTable dtExcelSchema;
                                dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                                string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                                connExcel.Close();

                                //Read Data from First Sheet.
                                connExcel.Open();
                                cmdExcel.CommandText = "SELECT * From [" + sheetName + "] WHERE [AssetNo] IS NOT NULL";
                                odaExcel.SelectCommand = cmdExcel;
                                odaExcel.Fill(dt);
                                connExcel.Close();


                                //int j = 1;
                                int j = _objAsset.InsertBulkAssets(dt, EmpNumber);
                                if (j > 0)
                                {
                                    TempData["mgs"] = "Sucess";
                                    TempData["Alert"] = "Sucessfully Asset Created!!!";

                                    return RedirectToAction("UplaodAsset");
                                }
                                else
                                {
                                    ModelState.AddModelError("ERROR", "Asset  Details already Inserted");
                                }


                            }
                        }
                    }
                //}
                //else
                //{
                //    ModelState.AddModelError("ERROR", "Dont use lower vesion you can use excel 2007 above vesion");
                //}
            }
            ReportViewModel objMaster = new ReportViewModel();
            objMaster.Lines = (List<Line>)Session["Lines"];

            return View(objMaster);
        }

        #endregion

        #region -->Team Employee Get Method
        public ActionResult UploadTeamEmployee()
        {
            ReportViewModel model = new ReportViewModel();
            model.Lines = _objAsset.GetLine();
            Session["Lines"] = model.Lines;
            return View(model);
        }
        #endregion

        #region --> Team Employee Post Method
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadTeamEmployee(ReportViewModel model)
        {
            string filepath = string.Empty;


            string EmpNumber = (string)Session["EmpNumber"];
            if (model.UploadFile != null)
            {
                string path = Server.MapPath("~/Upload_Files/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filepath = path + "Temp";
                string extension = Path.GetExtension(model.UploadFile.FileName);
                model.UploadFile.SaveAs(filepath);

                string conString = string.Empty;
                //if (extension != ".xls")
                //{
                switch (extension)
                {
                    case ".xls": //Excel 97-03.
                        conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                        break;
                    case ".xlsx": //Excel 07 and above.
                        conString = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                        break;
                }

                conString = string.Format(conString, filepath);

                using (OleDbConnection connExcel = new OleDbConnection(conString))
                {
                    using (OleDbCommand cmdExcel = new OleDbCommand())
                    {
                        using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                        {
                            DataTable dt = new DataTable();
                            cmdExcel.Connection = connExcel;

                            //Get the name of First Sheet.
                            connExcel.Open();
                            DataTable dtExcelSchema;
                            dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                            string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                            connExcel.Close();

                            //Read Data from First Sheet.
                            connExcel.Open();
                            cmdExcel.CommandText = "SELECT * From [" + sheetName + "] WHERE [EmployeeId] IS NOT NULL";
                            odaExcel.SelectCommand = cmdExcel;
                            odaExcel.Fill(dt);
                            connExcel.Close();


                            //int j = 1;
                            int j = _objTeamEmp.InsertBulkTeamEmployee(dt, EmpNumber);
                            if (j > 0)
                            {
                                TempData["mgs"] = "Sucess";
                                TempData["Alert"] = "Sucessfully Asset Created!!!";

                                return RedirectToAction("UplaodAsset");
                            }
                            else
                            {
                                ModelState.AddModelError("ERROR", "Asset  Details already Inserted");
                            }


                        }
                    }
                }
                //}
                //else
                //{
                //    ModelState.AddModelError("ERROR", "Dont use lower vesion you can use excel 2007 above vesion");
                //}
            }
            ReportViewModel objMaster = new ReportViewModel();
            objMaster.Lines = (List<Line>)Session["Lines"];

            return View(objMaster);
        }
        #endregion

        #region -->Team DLEmployee Get Method
        public ActionResult DLUploadTeamEmployee()
        {
            ReportViewModel model = new ReportViewModel();
            model.Lines = _objAsset.GetLine();
            Session["Lines"] = model.Lines;
            return View(model);
        }
        #endregion
        #region --> Team Employee Post Method
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DLUploadTeamEmployee(ReportViewModel model)
        {
            string filepath = string.Empty;


            string EmpNumber = (string)Session["EmpNumber"];
            if (model.UploadFile != null)
            {
                string path = Server.MapPath("~/Upload_Files/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filepath = path + "Temp";
                string extension = Path.GetExtension(model.UploadFile.FileName);
                model.UploadFile.SaveAs(filepath);

                string conString = string.Empty;
                //if (extension != ".xls")
                //{
                switch (extension)
                {
                    case ".xls": //Excel 97-03.
                        conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                        break;
                    case ".xlsx": //Excel 07 and above.
                        conString = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                        break;
                }

                conString = string.Format(conString, filepath);

                using (OleDbConnection connExcel = new OleDbConnection(conString))
                {
                    using (OleDbCommand cmdExcel = new OleDbCommand())
                    {
                        using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                        {
                            DataTable dt = new DataTable();
                            cmdExcel.Connection = connExcel;

                            //Get the name of First Sheet.
                            connExcel.Open();
                            DataTable dtExcelSchema;
                            dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                            string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                            connExcel.Close();

                            //Read Data from First Sheet.
                            connExcel.Open();
                            cmdExcel.CommandText = "SELECT * From [" + sheetName + "] WHERE [IdNo] IS NOT NULL";
                            odaExcel.SelectCommand = cmdExcel;
                            odaExcel.Fill(dt);
                            connExcel.Close();


                            //int j = 1;
                            int j = _objTeamEmp.InsertBulkDLTeamEmployee(dt, EmpNumber);
                            if (j > 0)
                            {
                                TempData["mgs"] = "Sucess";
                                TempData["Alert"] = "Sucessfully DLEmployee Created!!!";

                                return RedirectToAction("DLUploadTeamEmployee");
                            }
                            else
                            {
                                ModelState.AddModelError("ERROR", "DLEmployee  Details already Inserted");
                            }


                        }
                    }
                }
                //}
                //else
                //{
                //    ModelState.AddModelError("ERROR", "Dont use lower vesion you can use excel 2007 above vesion");
                //}
            }
            ReportViewModel objMaster = new ReportViewModel();
            objMaster.Lines = (List<Line>)Session["Lines"];

            return View(objMaster);
        }
        #endregion
        [HttpGet]
        public ActionResult UploadVideo()
        {
            
            return View();
        }

        [HttpPost]
        public ActionResult UploadVideo(HttpPostedFileBase fileupload, ReportViewModel model)
        {
             string filepath = string.Empty;

         string EmpNumber = (string)Session["EmpNumber"];
         if (fileupload != null)
         {
             string path = Server.MapPath("~/Upload_Videos/");
             if (!Directory.Exists(path))
             {
                 Directory.CreateDirectory(path);
             }

             filepath = path + fileupload.FileName;
             string extension = Path.GetExtension(fileupload.FileName);
             fileupload.SaveAs(filepath);


             int j = _objAsset.InsertVideo(model.Name, fileupload.ContentType, fileupload.FileName, fileupload.ContentLength / 1000, EmpNumber);
             if (j > 0)
             {
                 TempData["mgs"] = "Sucess";
                 TempData["Alert"] = "Sucessfully User Created!!!";

                 return RedirectToAction("UploadVideo");
             }
             else
             {
                 ModelState.AddModelError("ERROR", "Employee already Inserted");
             }
         }
             else
             {
                 ModelState.AddModelError("ERROR", "");
             }
         

         //ReportViewModel viewmodel = new ReportViewModel();

         return View(model);
            }
       //[HttpGet]
       //  public ActionResult Exam()
       //    {
       //      ReportViewModel model = new ReportViewModel();
             
             
       //      return View(model);
       //     }
       //[HttpPost]
       //  public ActionResult Exam()
       //     {

       //          return View();

       //    }

        #region -->Post Method For  Usage Type
        [HttpPost]
        public ActionResult GetUsageTypeByProject(int ProjectId)
        {
            string PlantCode = string.Empty;
            List<UsageType> Stationlist = new List<UsageType>();

            DataTable dt = _objAsset.GetUsageTypeByProject(ProjectId);


            Stationlist = dt.DataTableToList<UsageType>();

            string retStr = string.Empty;


            Session["UsageTypes"] = Stationlist;
            retStr = _cont.ConvertToJson(dt);


            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        #endregion

        

        [HttpGet]
        public ActionResult Meterial()
        {
            MeterialDescriptionModelView obj = new MeterialDescriptionModelView();
            obj.Projects = _objAsset.GetProject();
            
            //obj.UsageTypes = new List<UsageType>();
            obj.dt = _objTemEmp.GetMeterialForDisplay();

            Session["Meterial"] = obj.dt;
            Session["Projects"] = obj.Projects;
            obj.UsageTypes = _objAsset.GetUsageType();
            Session["UsageTypes"] = obj.UsageTypes;
            return View(obj);
        }

        [HttpPost]
        public ActionResult Meterial(MeterialDescriptionModelView model)
        {
           // model.dt = _objTemEmp.GetMeterialForDisplay();
            try
            {
                model.Projects = (List<Project>)Session["Projects"];
                model.UsageTypes = (List<UsageType>)Session["UsageTypes"];
                model.dt = (DataTable)Session["Meterial"];
                //model.Stations = (List<DOL.A246CCTPMCStations>)Session["Stations"];
                // model.ProdModules = (List<DOL.ProdModule>)Session["ProdModules"];
                if (!ModelState.IsValid)
                    return View(model);

                MeterialDescription obj = new MeterialDescription();

                obj.Material = model.Material;
                obj.GST = model.GST;
                obj.ProjectId = model.ProjectId;
                obj.UOM = model.UOM;
                obj.UnitPrice = model.UnitPrice;
                obj.Vendor = model.Vendor;
                obj.CreatedBy = Session["EmpNumber"].ToString();
                obj.UsageId = model.UsageId;
                int i = _objAsset.InsertMaterial(obj);

                if (i > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Meterial Details Created!!!";
                    return RedirectToAction("Meterial");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Already Exists This Meterial Details !!!");
                }


            }

            catch (Exception ex)
            {

                ModelState.AddModelError("ERROR", ex.Message);

            }
            model.Projects = (List<Project>)Session["Projects"];
            //model.ProdModules = (List<DOL.ProdModule>)Session["ProdModules"];

            return View(model);


        }

        public ActionResult MeterialEdit(int MaterialId)
        {
            MeterialDescriptionModelView CategoryModel = new MeterialDescriptionModelView();
            DataTable dt = new DataTable();
            CategoryModel.Projects = _objAsset.GetProject();
            //CategoryModel.UsageTypes = _objAsset.GetUsageType();
            Session["Projects"] = CategoryModel.Projects;
            //Session["UsageTypess"] = CategoryModel.UsageTypes;
            //CategoryModel.UsageTypes = new List<UsageType>();
            CategoryModel.UsageTypes = _objAsset.GetUsageType();
            Session["UsageTypes"] = CategoryModel.UsageTypes;
            using (SqlConnection sqlCon = new SqlConnection(connectionString))
            {
                sqlCon.Open();
                string query = "SELECT * from Consume.Material where MaterialId=@MaterialId";
                SqlDataAdapter sqlData = new SqlDataAdapter(query, sqlCon);
                sqlData.SelectCommand.Parameters.AddWithValue("@MaterialId", MaterialId);
                sqlData.Fill(dt);
                //sqlCon.Close();
            }

            if (dt.Rows.Count == 1)
            {
                CategoryModel.MaterialId = Convert.ToInt32(dt.Rows[0][0].ToString());
                CategoryModel.Material = dt.Rows[0][1].ToString();
                CategoryModel.UOM = dt.Rows[0][2].ToString();
                CategoryModel.Vendor = dt.Rows[0][3].ToString();
                CategoryModel.UnitPrice = Convert.ToDecimal(dt.Rows[0][6].ToString());
                CategoryModel.GST = Convert.ToDecimal(dt.Rows[0][7].ToString());
                CategoryModel.OpeningBalance = Convert.ToDecimal(dt.Rows[0][8].ToString());
                CategoryModel.UsageId = Convert.ToInt32(dt.Rows[0][9].ToString());
                CategoryModel.ProjectId = Convert.ToInt32(dt.Rows[0][10].ToString());
                CategoryModel.QPA = Convert.ToDecimal(dt.Rows[0][13].ToString());
                return View(CategoryModel);
            }
            else

                return RedirectToAction("Meterial");

            //return View(dt);
        }

        [HttpPost]
        public ActionResult MeterialEdit(MeterialDescriptionModelView CategoryModel)
        {
            //using(SqlConnection sqlConn= new SqlConnection(connectionString))
            //{
            //    sqlConn.Open();
            //    string query = "UPDATE cost.Category SET Category=@Category where CategoryId=@CategoryId";
            //    SqlCommand sqlCmd=  new SqlCommand(query, sqlConn);
            //    sqlCmd.Parameters.AddWithValue("@CategoryId", CategoryModel.CategoryId);
            //    sqlCmd.Parameters.AddWithValue("@Category", CategoryModel.Category);
            //    sqlCmd.ExecuteNonQuery();
            //}
            try
            {
                CategoryModel.Projects = (List<Project>)Session["Projects"];
                CategoryModel.UsageTypes = (List<UsageType>)Session["UsageTypes"];
                //model.UsageTypes = (List<UsageType>)Session["UsageTypes"];
                using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
                {
                    using (SqlCommand mCommand = new SqlCommand("Consume.GetMaterial", mConnection))
                    {

                        mCommand.CommandType = CommandType.StoredProcedure;
                        mCommand.Parameters.AddWithValue("@action", "Update");
                        mCommand.Parameters.AddWithValue("@MaterialId", CategoryModel.MaterialId);
                        mCommand.Parameters.AddWithValue("@ProjectId", CategoryModel.ProjectId);
                        mCommand.Parameters.AddWithValue("@UsageId", CategoryModel.UsageId);
                        mCommand.Parameters.AddWithValue("@Material", CategoryModel.Material);
                        mCommand.Parameters.AddWithValue("@UOM", CategoryModel.UOM);
                        mCommand.Parameters.AddWithValue("@UnitPrice", CategoryModel.UnitPrice);
                        mCommand.Parameters.AddWithValue("@GST", CategoryModel.GST);
                        mCommand.Parameters.AddWithValue("@OpeningBalance", CategoryModel.OpeningBalance);
                        mCommand.Parameters.AddWithValue("@QPA", CategoryModel.QPA);
                        mCommand.Parameters.AddWithValue("@Vendor", CategoryModel.Vendor);
                        mCommand.Parameters.AddWithValue("@ModifiedBy", Session["EmpNumber"].ToString());
                        //mCommand.Parameters.AddWithValue("@Category", CategoryModel.Category);

                        try
                        {
                            mConnection.Open();
                            mCommand.ExecuteNonQuery();
                        }
                        catch (Exception)
                        {
                            throw;
                        }

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

            return RedirectToAction("Meterial");
        }

        public ActionResult MeterialDelete(int MaterialId)
        {


            using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
            {
                using (SqlCommand mCommand = new SqlCommand("Consume.GetMaterial", mConnection))
                {

                    mCommand.CommandType = CommandType.StoredProcedure;
                    mCommand.Parameters.AddWithValue("@action", "Delete");
                    mCommand.Parameters.AddWithValue("@MaterialId", MaterialId);

                    try
                    {
                        mConnection.Open();
                        mCommand.ExecuteNonQuery();
                    }
                    catch (Exception)
                    {
                        throw;
                    }

                }
            }

            return RedirectToAction("Meterial");
        }

        //#region -->Post Method For  Usage Type

        //[HttpPost]
        //public ActionResult GetUsageTypeByProject2(int ProjectId)
        //{
        //    string PlantCode = string.Empty;
        //    List<UsageType> Stationlist = new List<UsageType>();

        //    DataTable dt = _objAsset.GetUsageTypeByProject2(ProjectId);


        //    Stationlist = dt.DataTableToList<UsageType>();

        //    string retStr = string.Empty;


        //    Session["UsageTypes"] = Stationlist;
        //    retStr = _cont.ConvertToJson(dt);


        //    return Json(retStr, JsonRequestBehavior.AllowGet);
        //}

        //#endregion


        [HttpGet]
        public ActionResult InwardEntry()
        {
            InwardModelView obj = new InwardModelView();
            obj.Projects = _objAsset.GetProject();
            obj.Meterials = new List<MeterialDescription>();
            obj.dt = _objTemEmp.GetInWardForDisplay();
            Session["Data"] = obj.dt;
            Session["Projects"] = obj.Projects;
            return View(obj);
        }

        [HttpPost]
        public ActionResult InwardEntry(InwardModelView model)
        {
            // model.dt = _objTemEmp.GetMeterialForDisplay();
            try
            {
                model.Projects = (List<Project>)Session["Projects"];
                model.Meterials = (List<MeterialDescription>)Session["Meterials"];
                model.dt = (DataTable)Session["Data"];
                //model.Stations = (List<DOL.A246CCTPMCStations>)Session["Stations"];
                // model.ProdModules = (List<DOL.ProdModule>)Session["ProdModules"];
                if (!ModelState.IsValid)
                    return View(model);

                Inward obj = new Inward();

                obj.MaterialId = model.MaterialId;
                obj.ProjectId = model.ProjectId;
                obj.ProjecttId = model.ProjecttId;
                obj.PRNumber = model.PRNumber;
                obj.PRQuantity = model.PRQuantity;
                obj.ReceivedQuantity = model.ReceivedQuantity;
                obj.PRStatus = model.PRStatus;
                obj.CreatedBy = Session["EmpNumber"].ToString();
                obj.Date = model.Date;
                
                int i = _objAsset.InsertInward(obj);

                if (i > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Inward Entry Details Created!!!";
                    return RedirectToAction("InwardEntry");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Already Exists This Inward Entry Details !!!");
                }


            }

            catch (Exception ex)
            {

                ModelState.AddModelError("ERROR", ex.Message);

            }
            model.Projects = (List<Project>)Session["Projects"];
            //model.ProdModules = (List<DOL.ProdModule>)Session["ProdModules"];

            return View(model);


        }

        #region -->Post Method For  Meterial
        [HttpPost]
        public ActionResult GetMeterailByProject(int ProjectId)
        {
            string PlantCode = string.Empty;
            List<MeterialDescription> Stationlist = new List<MeterialDescription>();

            DataTable dt = _objTeamEmp.GetMeterailByProject(ProjectId);

          
            Stationlist = dt.DataTableToList<MeterialDescription>();

            string retStr = string.Empty;


            Session["Meterials"] = Stationlist;
            retStr = _cont.ConvertToJson(dt);


            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        #endregion


        #region -->Post Method For  Model
        [HttpPost]
        public ActionResult GetModelByProject(int ProjectId)
        {
            string PlantCode = string.Empty;
            List<ModelNo> Stationlist = new List<ModelNo>();

            DataTable dt = _objTeamEmp.GetModelByProject(ProjectId);


            Stationlist = dt.DataTableToList<ModelNo>();

            string retStr = string.Empty;


            Session["ModelNos"] = Stationlist;
            retStr = _cont.ConvertToJson(dt);


            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region -->Post Method For  Stages
        [HttpPost]
        public ActionResult GetStagesByRack(int RackId)
        {
            string PlantCode = string.Empty;
            List<Stagees> Stationlist = new List<Stagees>();

            DataTable dt = _objTeamEmp.GetStagesByRack(RackId);


            Stationlist = dt.DataTableToList<Stagees>();

            string retStr = string.Empty;


            Session["Stagees"] = Stationlist;
            retStr = _cont.ConvertToJson(dt);


            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region -->Post Method For  Stages
        [HttpPost]
        public ActionResult GetSubRackByRack(int RackId)
        {
            string PlantCode = string.Empty;
            List<SubRackk> Stationlist = new List<SubRackk>();

            DataTable dt = _objTeamEmp.GetSubRackByRack(RackId);


            Stationlist = dt.DataTableToList<SubRackk>();

            string retStr = string.Empty;


            Session["SubRacks"] = Stationlist;
            retStr = _cont.ConvertToJson(dt);


            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        #endregion

         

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


        [HttpGet]
        public ActionResult OutwardCheckList()
        {
            CheckListOutwardModelView model = new CheckListOutwardModelView();
            model.dtChecklist = new DataTable(); // _checkResult.GetFormByProject();
            model.Lines = _objAsset.GetLine();
            //model.Shifts = _objAsset.GetShift();
            model.Projects = _objAsset.GetProject();
            model.Shifts = _objAsset.GetShift();
            model.ModelNos = new List<ModelNo>();
            //model.PartNos = new List<DOL.PartNo>();
            Session["Shifts"] = model.Shifts;
            Session["Projects"] = model.Projects;
            Session["Lines"] = model.Lines;
            Session["Shifts"] = model.Shifts;
            return View(model);

        }

        [HttpPost]
        public ActionResult OutwardCheckList(CheckListOutwardModelView mode)
        {
            if (!ModelState.IsValid)
                return View(mode);

            try
            {
                mode.dtChecklist = _objAsset.GetFromByOutWardCheckList(mode.LineId, mode.ProjectId);
                mode.Lines = (List<Line>)Session["Lines"];
                mode.Shifts = (List<Shift>)Session["Shifts"];
                mode.Projects = (List<Project>)Session["Projects"];
                mode.ModelNos = (List<ModelNo>)Session["ModelNos"];
                mode.Shifts = (List<Shift>)Session["Shifts"];
                //mode.PartNos = (List<DOL.PartNo>)Session["PartNos"];
                Session["Lines"] = mode.Lines;
                Session["Shifts"] = mode.Shifts;
                Session["ModelNos"] = mode.ModelNos;
                //Session["PartNos"] = mode.PartNos;
                //Session["Model"] = mode;
            }
            catch (Exception ex)
            {

                ModelState.AddModelError("ERROR", ex.Message);
            }


            //return RedirectToAction("LaserSize");
            return View(mode);
            //return View("SaveCheckListLaser", mode);
        }

        [HttpPost]
        public ActionResult SaveOutwardCheckList(CheckListOutwardModelView model)
        {
            DataTable dtLaserlist = new DataTable("CheckListOutwards");
            dtLaserlist.Columns.Add("Id");
            dtLaserlist.Columns.Add("InwardId");
            dtLaserlist.Columns.Add("Value");
            dtLaserlist.Columns.Add("Remarks");

         
            try
            {
                //  HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in model.CheckListOutwards)
                {
                    dtLaserlist.Rows.Add(Uid, row.InwardId, row.Value, row.Remarks);
                    Uid++;

                }

                int i = _objAsset.InsertOutWardCheckList(dtLaserlist, Session["EmpNumber"].ToString(), model.LineId, model.ProjectId,model.ShiftId, model.ShiftLeader, model.MaterialLeader, model.ReceivedBy, model.ModelId,model.Date);

                //model.dtChecklist = _objAsset.GetLaserSize(model.LineId, model.ProjectId);



                if (i > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";

                    return RedirectToAction("OutwardCheckList");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Already Existed !!!");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("ERROR", ex.Message);
                //Log.Error("Error", ex);
            }

            //return RedirectToAction("Index");
            //  model.dtLaser = _objchecklistResults.InsertLaserResults(model.LineId);

            //model.dtLaser = _checkResult.GetLaserSize(model.LineId,model.ProjectId);
            model.dtChecklist = _objAsset.GetFromByOutWardCheckList(model.LineId, model.ProjectId);
            model.Lines = (List<Line>)Session["Lines"];
            model.Shifts = (List<Shift>)Session["Shifts"];
            model.Projects = (List<Project>)Session["Projects"];
            model.ModelNos = (List<ModelNo>)Session["ModelNos"];
            //model.PartNos = (List<DOL.PartNo>)Session["PartNos"];
            return View("OutwardCheckList", model);
        }


        [HttpGet]
        public ActionResult WipInwardEntry()
        {
            WipInwardModelView obj = new WipInwardModelView();
            obj.Racks = new List<Rackk>();
            obj.Projects = _objAsset.GetProject();
            obj.Lines = _objAsset.GetLine();
            obj.Shifts = _objAsset.GetShift();
            obj.SubRacks = new List<SubRackk>();
            obj.Stages = new List<Stagees>();
            //obj.Lines = new List<Line>();
            //obj.Shifts = new List<Shift>();
            obj.dt = _objTemEmp.GetWipInWardForDisplay();
            Session["Racks"] = obj.Racks;
            Session["Data"] = obj.dt;
            Session["Lines"] = obj.Lines;
            Session["Shifts"] = obj.Shifts;
            Session["Projects"] = obj.Projects;
            return View(obj);
        }

        [HttpPost]
        public ActionResult WipInwardEntry(WipInwardModelView model)
        {
            // model.dt = _objTemEmp.GetMeterialForDisplay();
            try
            {
                model.Racks = (List<Rackk>)Session["Racks"];
                model.SubRacks = (List<SubRackk>)Session["SubRacks"];
                model.Stages = (List<Stagees>)Session["Stagees"];
                model.Lines = (List<Line>)Session["Lines"];
                model.Shifts = (List<Shift>)Session["Shifts"];
                model.Projects = (List<Project>)Session["Projects"];
                model.dt = (DataTable)Session["Data"];
                //model.Stations = (List<DOL.A246CCTPMCStations>)Session["Stations"];
                // model.ProdModules = (List<DOL.ProdModule>)Session["ProdModules"];
                if (!ModelState.IsValid)
                    return View(model);

                WipInward obj = new WipInward();

                obj.RackId = model.RackId;
                obj.RackSubId = model.RackSubId;
                obj.StageId = model.StageId;
                obj.LineId = model.LineId;
                obj.ShiftId = model.ShiftId;
                obj.ReceivedQuantity = model.ReceivedQuantity;
                //obj.PRStatus = model.PRStatus;
                obj.CreatedBy = Session["EmpNumber"].ToString();
                obj.Date = model.Date;
                obj.ProjectId = model.ProjectId;
                obj.InwardReason = model.InwardReason;
                obj.ReceivedPerson = model.ReceivedPerson;
                obj.HandoveredPerson = model.HandoveredPerson;

                int i = _objAsset.InsertWipInward(obj);

                if (i > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully WIP Inward Entry Details Created!!!";
                    return RedirectToAction("WipInwardEntry");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Already Exists This WIP Inward Entry Details !!!");
                }


            }

            catch (Exception ex)
            {

                ModelState.AddModelError("ERROR", ex.Message);

            }
            //model.Projects = (List<Project>)Session["Projects"];
            //model.ProdModules = (List<DOL.ProdModule>)Session["ProdModules"];

            return View(model);


        }


        [HttpGet]
        public ActionResult WipOutwardCheckList()
        {
            CheckListWipOutwardModelView model = new CheckListWipOutwardModelView();
            model.dtChecklist = new DataTable(); 
            model.Lines = _objAsset.GetLine();
            model.Projects = _objAsset.GetProject();
            model.Shifts = _objAsset.GetShift();
            model.Racks = new List<Rackk>();//_objAsset.GetRack();
            model.SubRacks = new List<SubRackk>();
            model.Stages = new List<Stagees>();
            Session["Racks"] = model.Racks;
            Session["Lines"] = model.Lines;
            Session["Shifts"] = model.Shifts;
            Session["Projects"] = model.Projects;
            return View(model);

        }

        [HttpPost]
        public ActionResult WipOutwardCheckList(CheckListWipOutwardModelView mode)
        {
            if (!ModelState.IsValid)
                return View(mode);

            try
            {
                mode.dtChecklist = _objAsset.GetFromByWipOutWardCheckList(mode.RackId);
                mode.Projects = (List<Project>)Session["Projects"];
                mode.Racks = (List<Rackk>)Session["Racks"];
                mode.SubRacks = (List<SubRackk>)Session["SubRacks"];
                mode.Stages = (List<Stagees>)Session["Stagees"];
                mode.Lines = (List<Line>)Session["Lines"];
                mode.Shifts = (List<Shift>)Session["Shifts"];

                //mode.PartNos = (List<DOL.PartNo>)Session["PartNos"];
                Session["Lines"] = mode.Lines;
                Session["Shifts"] = mode.Shifts;

                //Session["PartNos"] = mode.PartNos;
                //Session["Model"] = mode;
            }
            catch (Exception ex)
            {

                ModelState.AddModelError("ERROR", ex.Message);
            }


            //return RedirectToAction("LaserSize");
            return View(mode);
            //return View("SaveCheckListLaser", mode);
        }


        [HttpPost]
        public ActionResult SaveWipOutwardCheckList(CheckListWipOutwardModelView model)
        {
            DataTable dtLaserlist = new DataTable("CheckListWipOutwards");
            dtLaserlist.Columns.Add("Id");
            dtLaserlist.Columns.Add("InwardId");
            dtLaserlist.Columns.Add("Value");
            dtLaserlist.Columns.Add("Remarks");


            try
            {
                //  HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in model.CheckListWipOutwards)
                {
                    dtLaserlist.Rows.Add(Uid, row.InwardId, row.Value, row.Remarks);
                    Uid++;

                }

                int i = _objAsset.InsertWipOutWardCheckList(dtLaserlist, Session["EmpNumber"].ToString(),model.LineId,model.ProjectId, model.ShiftId,model.Date,model.ReceivedPerson,model.HandoveredPerson);

                //model.dtChecklist = _objAsset.GetLaserSize(model.LineId, model.ProjectId);



                if (i > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";

                    return RedirectToAction("WipOutwardCheckList");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Already Existed !!!");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("ERROR", ex.Message);
                //Log.Error("Error", ex);
            }

            //return RedirectToAction("Index");
            //  model.dtLaser = _objchecklistResults.InsertLaserResults(model.LineId);

            //model.dtLaser = _checkResult.GetLaserSize(model.LineId,model.ProjectId);
            model.dtChecklist = _objAsset.GetFromByWipOutWardCheckList(model.RackId);
            model.Racks = (List<Rackk>)Session["Racks"];
            model.SubRacks = (List<SubRackk>)Session["SubRacks"];
            model.Stages = (List<Stagees>)Session["Stagees"];
            model.Lines = (List<Line>)Session["Lines"];
            model.Shifts = (List<Shift>)Session["Shifts"];
            //model.PartNos = (List<DOL.PartNo>)Session["PartNos"];
            return View("WipOutwardCheckList", model);
        }

        [HttpGet]
        public ActionResult ProductionOutputEntry()
        {
            ProductionOutputModelView obj = new ProductionOutputModelView();
            obj.Modules = new List<Module>();
            obj.Projects = _objAsset.GetProject();
            obj.Lines = _objAsset.GetLine();
            obj.Team = _objAsset.GetTeam(); 
            //obj.Team = _objAsset.GetShift();
            //obj.Stages = new List<SubRackk>();
            obj.Stages = new List<ProdStages>();
            //obj.Lines = new List<Line>();
            //obj.Shifts = new List<Shift>();
            obj.dt = _objTemEmp.GetWipInWardForDisplay();
            //Session["Racks"] = obj.Racks;
            Session["Data"] = obj.dt;
            Session["Lines"] = obj.Lines;
            //Session["Shifts"] = obj.Shifts;
            Session["Projects"] = obj.Projects;
            Session["Team"] = obj.Team;
            return View(obj);
        }

        [HttpPost]
        public ActionResult ProductionOutputEntry(ProductionOutputModelView model)
        {
            // model.dt = _objTemEmp.GetMeterialForDisplay();
            try
            {
                model.Team = (List<ProductionTeam>)Session["Team"];
                //model.SubRacks = (List<SubRackk>)Session["SubRacks"];
                model.Stages = (List<ProdStages>)Session["ProdStages"];
                model.Lines = (List<Line>)Session["Lines"];
                //model.Shifts = (List<Shift>)Session["Shifts"];
                model.Projects = (List<Project>)Session["Projects"];
                model.Modules = (List<Module>)Session["Modules"];
                model.dt = (DataTable)Session["Data"];
                //model.Stations = (List<DOL.A246CCTPMCStations>)Session["Stations"];
                // model.ProdModules = (List<DOL.ProdModule>)Session["ProdModules"];
                if (!ModelState.IsValid)
                    return View(model);

                ProductionOutput obj = new ProductionOutput();

                obj.ProjectId = model.ProjectId;
                obj.ProdId = model.ProdId;
                obj.LineId = model.LineId;
                obj.ModuleId = model.ModuleId;
                obj.StageId = model.StageId;
                obj.OutputQuantity = model.OutputQuantity;
                //obj.PRStatus = model.PRStatus;
                obj.CreatedBy = Session["EmpNumber"].ToString();
                obj.Date = model.Date;
                //obj.ProjectId = model.ProjectId;
                //obj.InwardReason = model.InwardReason;
                //obj.ReceivedPerson = model.ReceivedPerson;
                //obj.HandoveredPerson = model.HandoveredPerson;

                int i = _objAsset.InsertProductionOutputInward(obj);

                if (i > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Production Output Entry Details Created!!!";
                    return RedirectToAction("ProductionOutputEntry");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Already Exists This WIP Inward Entry Details !!!");
                }


            }

            catch (Exception ex)
            {

                ModelState.AddModelError("ERROR", ex.Message);

            }
            //model.Projects = (List<Project>)Session["Projects"];
            //model.ProdModules = (List<DOL.ProdModule>)Session["ProdModules"];

            return View(model);


        }

        [HttpGet]
        public ActionResult UploadPPT()
        {
            CheckListExamResultModelView obj = new CheckListExamResultModelView();

            obj.Sections = _objAssetDAL.GetSections();
            Session["Sections"] = obj.Sections;
            obj.Modules = new List<DataObjectLayer.Module>();
            Session["Module"] = obj.Modules;

            obj.Stations = new List<DataObjectLayer.Station>();
            Session["Station"] = obj.Stations;

            obj.Categories = new List<DataObjectLayer.Category>();
            Session["Category"] = obj.Categories;


            return View(obj);
        }

        [HttpPost]
        public ActionResult UploadPPT(HttpPostedFileBase fileupload, CheckListExamResultModelView model)
        {
            string filepath = string.Empty;

            string EmpNumber = (string)Session["EmpNumber"];
            if (fileupload != null)
            {
                string path = Server.MapPath("~/UploadPdf/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filepath = path + fileupload.FileName;
                string extension = Path.GetExtension(fileupload.FileName);
                fileupload.SaveAs(filepath);


                int j = _objAssetDAL.InsertPPT(model.SectionId, model.ModuleId, model.StationId, model.CategoryId, model.Name, fileupload.ContentType, fileupload.FileName, fileupload.ContentLength / 1000, EmpNumber);
                if (j > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully PPT Uploaded!!!";

                    return RedirectToAction("UploadPPT");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Already PPT Uploaded");
                }
            }
            else
            {
                ModelState.AddModelError("ERROR", "");
            }
            model.Sections = (List<Section>)Session["Sections"];
            model.Modules = (List<Module>)Session["Module"];
            model.Stations = (List<Station>)Session["Station"];
            model.Categories = (List<Category>)Session["Category"];
            return View(model);
        }


        #region -->Post Method For  Modules
        [HttpPost]
        public ActionResult GetModuleByLine(int LineId)
        {
            string PlantCode = string.Empty;
            List<Module> Stationlist = new List<Module>();

            DataTable dt = _objTeamEmp.GetModuleByLine(LineId);


            Stationlist = dt.DataTableToList<Module>();

            string retStr = string.Empty;


            Session["Modules"] = Stationlist;
            retStr = _cont.ConvertToJson(dt);


            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region -->Post Method For  Stages
        [HttpPost]
        public ActionResult GetStageByModule(int ModuleId)
        {
            string PlantCode = string.Empty;
            List<ProdStages> Stationlist = new List<ProdStages>();

            DataTable dt = _objTeamEmp.GetStageByModule(ModuleId);


            Stationlist = dt.DataTableToList<ProdStages>();

            string retStr = string.Empty;


            Session["ProdStages"] = Stationlist;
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
            Session["Module"] = ModuleList;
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
            Session["Station"] = StationList;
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
            Session["Category"] = CategoryList;
            retStr = _cont.ConvertToJson(dt);
            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

    }
 }

