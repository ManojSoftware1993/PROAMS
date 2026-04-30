using AssetManagementSystem.Filters;
using AssetManagementSystem.Models;
using AssetManagementSystem.Utils;
using BusinessLoginLayer;
using DataAccessLayer;
using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;
//using AssetManagementSystem.Utils;
//using AssetManagementSystem.Filters;

namespace AssetManagementSystem.Controllers
{
  //  [AuthenticateUser]
  //  [CheckSessionOut]
   // [NoDirectAccess]
   
    #region -->TeamEmployee
    public class TeamEmployeeController : Controller
    {
        //AssetBAL _objAsset = new AssetBAL();
        TeamEmployeeBLL _objTemEmp = new TeamEmployeeBLL();
        Models.MailForExams objmail = new Models.MailForExams();
        Models.Mail objmailfaca = new Models.Mail();
        Models.MailForFACA objmail4 = new Models.MailForFACA();
        string connectionString = @"Data Source=10.52.1.126;Initial Catalog=ProAMS;Persist Security Info=True;User ID=Foxlink;Password=India@123;";
        AssetBAL _objAsset = new AssetBAL();
        AssetDAL _objAssetDAL = new AssetDAL();
        Converters converter = new Converters();
        //
        // GET: /TeamEmployee/
        #region --> Get Method for Team Employee
       
        [HttpGet]
        public ActionResult CreateTeamEmployee()
        {
            TeamEmployeeViewModel obj = new TeamEmployeeViewModel();
            obj.Lines = _objAsset.GetLine();
            obj.Shifts = _objTemEmp.GetShift();
            obj.Categories = _objTemEmp.GetCategoty();
            obj.ReportingTos =new List<ReportingTo>();
            Session["Categories"] = obj.Categories;
            Session["Shift"] = obj.Shifts;
            Session["Line"] = obj.Lines;
            return View(obj);
        }
        #endregion

        #region --> Post Method for team Employee
        [HttpPost]
        public ActionResult CreateTeamEmployee(TeamEmployeeViewModel model)
        {
            model.Lines = (List<Line>)Session["Line"];
            model.Shifts=(List<Shift>)Session["Shift"];
            model.Categories = (List<Category>)Session["Categories"];
            model.ReportingTos = (List<ReportingTo>)Session["ReportingTos"];

            if (!ModelState.IsValid)
                return View(model);

            TeamEmployee objEmp = new TeamEmployee();
            objEmp.EmployeeId = model.EmployeeId;
            objEmp.EmployeeName = model.EmployeeName;
            objEmp.DateofJoin = model.DateofJoin;
            objEmp.MobileNumber = model.MobileNumber;
            objEmp.Qualification = model.Qualification;
            objEmp.BusPoint = model.BusPoint;
            objEmp.LineId = model.LineId;
            objEmp.CategoryId = model.CategoryId;
            objEmp.Machine = model.Machine;
            objEmp.Project = model.Project;
            objEmp.ShiftId = model.ShiftId;
            objEmp.Experience = model.Experience;
            objEmp.ReportToId = model.ReportingId;


            objEmp.CreatedBy = Session["EmpNumber"].ToString();

            int result= _objTemEmp.InsertTeamEmployee(objEmp);
            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully  Created Employee";
                return RedirectToAction("CreateTeamEmployee");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create Assets!!!!");
            }

            return View(model);
        }
        #endregion

        #region -->Get Mothed Reports by Category
        [HttpPost]
        public ActionResult GetReportToByCategory(int categoryId,string shiftId)
        {
            string PlantCode = string.Empty;
            List<ReportingTo> objReportList = new List<DataObjectLayer.ReportingTo>();
            DataTable dt = new DataTable();
            DataTable EdtDt = _objTemEmp.ReportingTo(categoryId,shiftId);
            string retStr = string.Empty;


            foreach (DataRow dr in EdtDt.Rows)
            {
                objReportList.Add(new ReportingTo { id = Convert.ToInt32(dr["id"]), EmployeeId = dr["EmployeeId"].ToString(), EmployeeName = dr["EmployeeName"].ToString(), Category = dr["CategoryName"].ToString() });
            }
            
            Session["Reports"] = objReportList;
            retStr = converter.ConvertToJson(EdtDt);

            return Json(retStr, JsonRequestBehavior.AllowGet);
        }
        
        #endregion

        #region -->Get Method for Team Employee Edit
        public ActionResult EditTeamEmployee(int id)
        {
            DataTable dt=  _objTemEmp.GetIdByTeamEmployee(id);

            TeamEmployeeViewModel modleEmp = new TeamEmployeeViewModel();
            List<ReportingTo> listreports = new List<ReportingTo>();
            modleEmp.Lines = _objAsset.GetLine();
            Session["Line"] = modleEmp.Lines;
            modleEmp.Shifts = _objTemEmp.GetShift();
            Session["Shift"] = modleEmp.Shifts;
            modleEmp.Categories = _objTemEmp.GetCategoty();
            Session["Categories"] = modleEmp.Categories;
            
            modleEmp.EmployeeId = dt.Rows[0]["EmployeeId"].ToString();
            modleEmp.EmployeeName = dt.Rows[0]["EmployeeName"].ToString();
            modleEmp.DateofJoin = dt.Rows[0]["DateofJoin"].ToString();
            modleEmp.MobileNumber = dt.Rows[0]["MobileNumber"].ToString();
            modleEmp.Qualification = dt.Rows[0]["Qualification"].ToString();
            modleEmp.BusPoint = dt.Rows[0]["BusPoint"].ToString();
            modleEmp.LineId =Convert.ToInt32( dt.Rows[0]["LineId"].ToString());
            modleEmp.CategoryId = Convert.ToInt32( dt.Rows[0]["Category"].ToString());
            modleEmp.Machine = dt.Rows[0]["Machine"].ToString();
            modleEmp.Project = dt.Rows[0]["Project"].ToString();
            modleEmp.IsActive =Convert.ToBoolean( dt.Rows[0]["IsActive"].ToString());
           
            modleEmp.ShiftId = Convert.ToInt32(dt.Rows[0]["Shift"].ToString());
            modleEmp.Experience = dt.Rows[0]["Experience"].ToString();
            modleEmp.Id =Convert.ToInt32( dt.Rows[0]["Id"].ToString());
            DataTable dtCat = _objTemEmp.ReportingTo(modleEmp.CategoryId, dt.Rows[0]["Shift"].ToString());
            foreach (DataRow dr in dtCat.Rows)
          {
              listreports.Add(new ReportingTo { id = Convert.ToInt32(dr["id"]), EmployeeId = dr["EmployeeId"].ToString(), EmployeeName = dr["EmployeeName"].ToString(), Category = dr["CategoryName"].ToString() });
          }
            modleEmp.ReportingTos = listreports;
            Session["ReportingTos"] = modleEmp.ReportingTos;
            modleEmp.ReportingId = Convert.ToInt32(dt.Rows[0]["ReportedId"].ToString());

            return View(modleEmp);
        }
        #endregion

        #region --> Get Method for Team Update
        public ActionResult UpdateTeamEmployee(TeamEmployeeViewModel model)
        {
            model.Lines = (List<Line>)Session["Line"];
            model.Shifts = (List<Shift>)Session["Shift"];
            model.Categories = (List<Category>)Session["Categories"];
            model.ReportingTos = (List<ReportingTo>)Session["ReportingTos"];

            if (!ModelState.IsValid)
                return View("EditTeamEmployee", model);

            TeamEmployee objEmp = new TeamEmployee();
            objEmp.Id = model.Id;
            objEmp.EmployeeId = model.EmployeeId;
            
            objEmp.MobileNumber = model.MobileNumber;
          
            objEmp.BusPoint = model.BusPoint;
            objEmp.DateofJoin = model.DateofJoin;
            objEmp.LineId = model.LineId;
            objEmp.CreatedBy = Session["EmpNumber"].ToString();
            objEmp.IsActive = model.IsActive;
            objEmp.CategoryId = model.CategoryId;
            objEmp.Machine = model.Machine;
            objEmp.Project = model.Project;
            objEmp.ShiftId = model.ShiftId;
            objEmp.Experience = model.Experience;
            objEmp.Qualification = model.Qualification;
            objEmp.EmployeeName = model.EmployeeName;
            objEmp.ReportToId = model.ReportingId;
          

            int result = _objTemEmp.UpdateTeamEmployee(objEmp,model.Query);
            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully Modified ";
                return RedirectToAction("TeamEmployee","Reports");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create Assets!!!!");
            }

            return View("EditTeamEmployee", model);
        }
        #endregion
        #region --> Get Organization Chart
        public ActionResult OrganizationChart()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetEmpChartData()
        {
            TeamEmployee obj = new TeamEmployee();
            List<ChartEmployee> objemployeeList = new List<ChartEmployee>();
            DataTable dt = _objTemEmp.GetTeamEmployee(obj.LineId, "", true, obj.ShiftId, obj.CategoryId);
            foreach (DataRow dr in dt.Rows)
            {
                objemployeeList.Add(new ChartEmployee
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    FirstName = dr["EmployeeName"].ToString(),
                    Designation = dr["Category"].ToString(),
                    Email = "",
                    ReportID = dr["ReportedId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ReportedId"])
                });

            }
            return Json(objemployeeList, JsonRequestBehavior.AllowGet);
        }

        #endregion
        public class ChartEmployee
        {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Designation { get; set; }
            public string Email { get; set; }
            public int ReportID { get; set; }
            public bool IsActive { get; set; }
        } 
     


        [HttpGet]

        public ActionResult DLMasterEmpDetails()
        {
            TeamDLEmployeeViewModel obj = new TeamDLEmployeeViewModel();
            obj.Lines = _objAsset.GetLine();
            obj.Projects = _objAsset.GetTeamProject();
         //   obj.Shifts = _objTemEmp.GetShift();
         //   obj.Categories = _objTemEmp.GetCategoty();

            obj.Statuss = _objTemEmp.GetStatus();

            //obj.Stages = 

            obj.Stations = _objTemEmp.GetStations();
            obj.Modules = _objTemEmp.GetModules();
            obj.Shifts = _objTemEmp.GetShift();
            obj.Weekoffs = _objTemEmp.GetWeekoff();

            obj.TrainingDays = _objTemEmp.GetTrainingDays();
            obj.Stages = new List<Stage>();

          //  obj.ReportingTos = new List<ReportingTo>();
           // obj.Stages = new List<Stage>();
           // obj.Stations = new List<Station>();
          //  obj.Statuss = new List<Status>();
          //  obj.Basics= new List<Basic>();

            Session["Projects"] = obj.Projects;
            Session["Status"] = obj.Statuss;
            Session["Stage"] = obj.Stages;
            Session["Station"] = obj.Stations;
            Session["Module"] = obj.Modules;
            Session["Weekoff"] = obj.Weekoffs;
            Session["TrainingDays"] = obj.TrainingDays;

          //  Session["Categories"] = obj.Categories;
           Session["Shift"] = obj.Shifts;

            Session["Lines"] = obj.Lines;
            Session["TrainingDays"] = obj.TrainingDays;
            return View(obj);
        }

      [HttpPost]
        public ActionResult DLMasterEmpDetails(TeamDLEmployeeViewModel model, HttpPostedFileBase VideoUpload)
       {
          //String profilePic = string.Empty;
            String DirectPath = string.Empty;

           model.Projects = (List<Project>)Session["Projects"];
           model.Statuss = (List<Status>)Session["Status"];
           model.Stages = (List<Stage>)Session["Stage"];
           model.Stations = (List<Station>)Session["Station"];
           model.Modules = (List<Module>)Session["Module"];
           model.TrainingDays = (List<TrainingDays>)Session["TrainingDays"];
           model.Shifts = (List<Shift>)Session["Shift"];
           model.Weekoffs = (List<Weekoff>)Session["Weekoff"];



           model.Lines = (List<Line>)Session["Lines"];

           if (!ModelState.IsValid)
               return View(model);

           if (VideoUpload != null)
           {
               string fileName = Path.GetFileName(VideoUpload.FileName);
               int fileSize = VideoUpload.ContentLength;
               int Size = fileSize / 1000;
               VideoUpload.SaveAs(Server.MapPath("~/UploadImage/" + fileName));
               DirectPath = "~/UploadImage/" + fileName;
           }

           MemoryStream target = new MemoryStream();
           VideoUpload.InputStream.CopyTo(target);
           byte[] data = target.ToArray();
           String profilePic = Convert.ToBase64String(data);
           profilePic = "data:image/jpeg;base64," + profilePic;


           TeamEmployee objEmp = new TeamEmployee();
           objEmp.ProjectId = model.ProjectId;
           objEmp.EmpName = model.EmpName;
           objEmp.IdNo = model.IdNo;
           objEmp.DateofJoining = model.DateofJoining;
           objEmp.TrainingId = model.TrainingId;
           //objEmp.FiveSTraining = model.FiveSTraining;
           //objEmp.ESDTraining = model.ESDTraining;
           //objEmp.SafetyTraining = model.SafetyTraining;
           //objEmp.SopVideos = model.SopVideos;
           //objEmp.OnJobTraining = model.OnJobTraining;
           //objEmp.ARRTestResult = model.ARRTestResult;
            objEmp.LineId = model.LineId;
           //objEmp.Stage = model.Stage;
           //objEmp.OjtDistribution = model.OjtDistribution;
            //objEmp.StationId = model.StationId;
           //objEmp.Module = model.Module;
           //
         //  objEmp.DirectPath = DirectPath;
          // objEmp.StageId = model.StageId;
   
           objEmp.CreatedBy = Session["EmpNumber"].ToString();
           objEmp.Image = profilePic;
           //objEmp.ProjectId = model.ProjectId;
           objEmp.ShiftId = model.ShiftId;
           objEmp.WeekoffId = model.WeekoffId;
           int result = _objTemEmp.InsertDLEmployees(objEmp, Session["EmpNumber"].ToString());

           if (result > 0)
           {
               TempData["mgs"] = "Sucess";
               TempData["Alert"] = "Sucessfully  Created Employee";
               return RedirectToAction("DLMasterEmpDetails");
           }

           else
           {
               ModelState.AddModelError("ERROR", "Not Create Assets!!!!");
           }
         
           return View(model);
       }

      [HttpGet]

      public ActionResult DLMasterEmpDetails2()
      {
          TeamDLEmployeeViewModel obj = new TeamDLEmployeeViewModel();
          obj.Lines = _objAsset.GetLine();
          obj.Projects = _objAsset.GetTeamProject();
          //   obj.Shifts = _objTemEmp.GetShift();
          //   obj.Categories = _objTemEmp.GetCategoty();

          obj.Statuss = _objTemEmp.GetStatus();

          //obj.Stages = 

          obj.Stations = _objTemEmp.GetStations();
          obj.Modules = _objTemEmp.GetModules();
          obj.Shifts = _objTemEmp.GetShift();
          obj.Weekoffs = _objTemEmp.GetWeekoff();

          obj.TrainingDays = _objTemEmp.GetTrainingDays();
          obj.Stages = new List<Stage>();

          //  obj.ReportingTos = new List<ReportingTo>();
          // obj.Stages = new List<Stage>();
          // obj.Stations = new List<Station>();
          //  obj.Statuss = new List<Status>();
          //  obj.Basics= new List<Basic>();

          Session["Projects"] = obj.Projects;
          Session["Status"] = obj.Statuss;
          Session["Stage"] = obj.Stages;
          Session["Station"] = obj.Stations;
          Session["Module"] = obj.Modules;
          Session["Weekoff"] = obj.Weekoffs;
          Session["TrainingDays"] = obj.TrainingDays;

          //  Session["Categories"] = obj.Categories;
          Session["Shift"] = obj.Shifts;

          Session["Lines"] = obj.Lines;
          Session["TrainingDays"] = obj.TrainingDays;
          return View(obj);
      }

      [HttpPost]
      public ActionResult DLMasterEmpDetails2(TeamDLEmployeeViewModel model, HttpPostedFileBase VideoUpload)
      {
          //String profilePic = string.Empty;
          String DirectPath = string.Empty;

          model.Projects = (List<Project>)Session["Projects"];
          model.Statuss = (List<Status>)Session["Status"];
          model.Stages = (List<Stage>)Session["Stage"];
          model.Stations = (List<Station>)Session["Station"];
          model.Modules = (List<Module>)Session["Module"];
          model.TrainingDays = (List<TrainingDays>)Session["TrainingDays"];
          model.Shifts = (List<Shift>)Session["Shift"];
          model.Weekoffs = (List<Weekoff>)Session["Weekoff"];



          model.Lines = (List<Line>)Session["Lines"];

          if (!ModelState.IsValid)
              return View(model);

          if (VideoUpload != null)
          {
              string fileName = Path.GetFileName(VideoUpload.FileName);
              int fileSize = VideoUpload.ContentLength;
              int Size = fileSize / 1000;
              VideoUpload.SaveAs(Server.MapPath("~/VideoFileUpload/" + fileName));
              DirectPath = "~/VideoFileUpload/" + fileName;
          }

          MemoryStream target = new MemoryStream();
          VideoUpload.InputStream.CopyTo(target);
          byte[] data = target.ToArray();
          String profilePic = Convert.ToBase64String(data);
          profilePic = "data:image/jpeg;base64," + profilePic;


          TeamEmployee objEmp = new TeamEmployee();
          objEmp.ProjectId = model.ProjectId;
          objEmp.EmpName = model.EmpName;
          objEmp.IdNo = model.IdNo;
          objEmp.DateofJoining = model.DateofJoining;
          objEmp.TrainingId = model.TrainingId;
          //objEmp.FiveSTraining = model.FiveSTraining;
          //objEmp.ESDTraining = model.ESDTraining;
          //objEmp.SafetyTraining = model.SafetyTraining;
          //objEmp.SopVideos = model.SopVideos;
          //objEmp.OnJobTraining = model.OnJobTraining;
          //objEmp.ARRTestResult = model.ARRTestResult;
          objEmp.LineId = model.LineId;
          //objEmp.Stage = model.Stage;
          //objEmp.OjtDistribution = model.OjtDistribution;
          //objEmp.StationId = model.StationId;
          //objEmp.Module = model.Module;
          //
          //  objEmp.DirectPath = DirectPath;
          // objEmp.StageId = model.StageId;

          objEmp.CreatedBy = Session["EmpNumber"].ToString();
          objEmp.Image = profilePic;
          //objEmp.ProjectId = model.ProjectId;
          objEmp.ShiftId = model.ShiftId;
          objEmp.WeekoffId = model.WeekoffId;
          int result = _objTemEmp.InsertDLEmployees(objEmp, Session["EmpNumber"].ToString());

          if (result > 0)
          {
              TempData["mgs"] = "Sucess";
              TempData["Alert"] = "Sucessfully  Created Employee";
              return RedirectToAction("DLMasterEmpDetails");
          }

          else
          {
              ModelState.AddModelError("ERROR", "Not Create Assets!!!!");
          }

          return View(model);
      }

      #region -->Get Mothed Reports by Category
      [HttpPost]
      public ActionResult GetStagesById(int ModuleId)
      {
          string PlantCode = string.Empty;
         List<Stage> objReportList = new List<DataObjectLayer.Stage>();
          DataTable dt = new DataTable();
          DataTable EdtDt = _objTemEmp.GetStageById(ModuleId);
          string retStr = string.Empty;


          foreach (DataRow dr in EdtDt.Rows)
          {
              objReportList.Add(new Stage { StageId = Convert.ToInt32(dr["StageId"]), StageName = dr["StageName"].ToString() });
          }

          Session["Stages"] = objReportList;
          retStr = converter.ConvertToJson(EdtDt);

          return Json(retStr, JsonRequestBehavior.AllowGet);
      }

      #endregion


        //Question Paper


      [HttpGet]
      public ActionResult Exam()
      {
          ExamViewModel obj = new ExamViewModel();
          obj.dt = _objTemEmp.GetExamForDisplay();
          return View(obj);
      }
      [HttpPost]
      public ActionResult Exam(ExamViewModel model)
      {
          if (!ModelState.IsValid)
              return View(model);


          DataObjectLayer.Exam obj = new DataObjectLayer.Exam();
          obj.ExamName = model.ExamName;
          
          
          obj.CreatedBy = Session["EmpNumber"].ToString();

          int i = _objTemEmp.Exam(obj);
          if (i > 0)
          {
              TempData["mgs"] = "Sucess";
              TempData["Alert"] = "Exam Saved Sucessfully!!!";
              return RedirectToAction("Exam");
          }
          else
          {
              ModelState.AddModelError("ERROR", "Already Exists This Exam !!!");
          }
          return View(model);
      }

      public ActionResult ExamDelete(int ExamId)
      {


          using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
          {
              using (SqlCommand mCommand = new SqlCommand("dbo.InsertExams", mConnection))
              {

                  mCommand.CommandType = CommandType.StoredProcedure;
                  mCommand.Parameters.AddWithValue("@action", "Delete");
                  mCommand.Parameters.AddWithValue("@ExamId", ExamId);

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

          return RedirectToAction("Exam");
      }

      public ActionResult ExamEdit(int ExamId)
      {
          ExamViewModel CategoryModel = new ExamViewModel();
          DataTable dt = new DataTable();
          using (SqlConnection sqlCon = new SqlConnection(connectionString))
          {
              sqlCon.Open();
              string query = "SELECT * from dbo.Exams where ExamId= @ExamId";
              SqlDataAdapter sqlData = new SqlDataAdapter(query, sqlCon);
              sqlData.SelectCommand.Parameters.AddWithValue("@ExamId", ExamId);
              sqlData.Fill(dt);
              //sqlCon.Close();
          }

          if (dt.Rows.Count == 1)
          {
              CategoryModel.ExamId = Convert.ToInt32(dt.Rows[0][0].ToString());
              CategoryModel.ExamName = dt.Rows[0][1].ToString();
              //CategoryModel.Category = dt.Rows[0][2].ToString();

              return View(CategoryModel);
          }
          else

              return RedirectToAction("Exam");

          //return View(dt);
      }

      [HttpPost]
      public ActionResult ExamEdit(ExamViewModel CategoryModel)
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
              using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
              {
                  using (SqlCommand mCommand = new SqlCommand("dbo.InsertExams", mConnection))
                  {

                      mCommand.CommandType = CommandType.StoredProcedure;
                      mCommand.Parameters.AddWithValue("@action", "Update");
                      mCommand.Parameters.AddWithValue("@ExamId", CategoryModel.ExamId);
                      mCommand.Parameters.AddWithValue("@ExamName", CategoryModel.ExamName);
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

          return RedirectToAction("Exam");
      }


      [HttpGet]
      public ActionResult ImageExam()
      {
          ImageExamViewModel obj = new ImageExamViewModel();
          obj.dt = _objTemEmp.GetImageExamsForDisplay();
          return View(obj);
      }

      [HttpPost]
      public ActionResult ImageExam(ImageExamViewModel model)
      {
          if (!ModelState.IsValid)
              return View(model);


          DataObjectLayer.Exam obj = new DataObjectLayer.Exam();

          obj.ExamName = model.ExamName;


          obj.CreatedBy = Session["EmpNumber"].ToString();

          int i = _objTemEmp.InsertImageExams(obj);
          if (i > 0)
          {
              TempData["mgs"] = "Sucess";
              TempData["Alert"] = "Exam Saved Sucessfully!!!";
              return RedirectToAction("ImageExam");
          }
          else
          {
              ModelState.AddModelError("ERROR", "Already Exists This Exam !!!");
          }
          return View(model);
      }

      public ActionResult ImageExamEdit(int ImageExamId)
      {
          ImageExamViewModel CategoryModel = new ImageExamViewModel();
          DataTable dt = new DataTable();
          using (SqlConnection sqlCon = new SqlConnection(connectionString))
          {
              sqlCon.Open();
              string query = "SELECT * from dbo.ImageExams where ImageExamId= @ImageExamId";
              SqlDataAdapter sqlData = new SqlDataAdapter(query, sqlCon);
              sqlData.SelectCommand.Parameters.AddWithValue("@ImageExamId", ImageExamId);
              sqlData.Fill(dt);
              //sqlCon.Close();
          }

          if (dt.Rows.Count == 1)
          {
              CategoryModel.ImageExamId = Convert.ToInt32(dt.Rows[0][0].ToString());
              CategoryModel.ExamName = dt.Rows[0][1].ToString();
              //CategoryModel.Category = dt.Rows[0][2].ToString();

              return View(CategoryModel);
          }
          else

              return RedirectToAction("ImageExam");

          //return View(dt);
      }

      [HttpPost]
      public ActionResult ImageExamEdit(ImageExamViewModel CategoryModel)
      {
          
          try
          {
              using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
              {
                  using (SqlCommand mCommand = new SqlCommand("dbo.InsertImageExams", mConnection))
                  {

                      mCommand.CommandType = CommandType.StoredProcedure;
                      mCommand.Parameters.AddWithValue("@action", "Update");
                      mCommand.Parameters.AddWithValue("@ImageExamId", CategoryModel.ImageExamId);
                      mCommand.Parameters.AddWithValue("@ExamName", CategoryModel.ExamName);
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

          return RedirectToAction("ImageExam");
      }

      public ActionResult ImageExamDelete(int ImageExamId)
      {


          using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
          {
              using (SqlCommand mCommand = new SqlCommand("dbo.InsertImageExams", mConnection))
              {

                  mCommand.CommandType = CommandType.StoredProcedure;
                  mCommand.Parameters.AddWithValue("@action", "Delete");
                  mCommand.Parameters.AddWithValue("@ImageExamId", ImageExamId);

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

          return RedirectToAction("ImageExam");
      }


      [HttpGet]
      public ActionResult Question()
      {



          QuestionViewModel obj = new QuestionViewModel();
          obj.dt = _objTemEmp.GetQuestionsFordisplay();
          obj.Exams = _objTemEmp.GetExam();
          Session["Exam"] = obj.Exams;

          
          return View(obj);
      }
      [HttpPost]
      public ActionResult Question(QuestionViewModel model)
      {


          if (!ModelState.IsValid)
              return View(model);


          DataObjectLayer.Question obj = new DataObjectLayer.Question();
          obj.QuestionText = model.QuestionText;
          model.Exams = (List<Exam>)Session["Exam"];
          obj.ExamId = model.ExamId;
          obj.CreatedBy = Session["EmpNumber"].ToString();

          //obj.CreatedBy = Session["EmpNumber"].ToString();
          int i = _objTemEmp.InsertQuestion(obj);
          if (i > 0)
          {
              TempData["mgs"] = "Sucess";
              TempData["Alert"] = "Question Created!!!";
              return RedirectToAction("Question");
          }
          else
          {
              ModelState.AddModelError("ERROR", "Already Exists This Question !!!");
          }
          return View(model);
      }

      public ActionResult QuestionEdit(int QuestionId)
      {
          QuestionViewModel CategoryModel = new QuestionViewModel();
          CategoryModel.Exams = _objTemEmp.GetExam();
          Session["Exam"] = CategoryModel.Exams;
          DataTable dt = new DataTable();
          using (SqlConnection sqlCon = new SqlConnection(connectionString))
          {
              sqlCon.Open();
              string query = "SELECT * from dbo.Questions where QuestionId= @QuestionId";
              SqlDataAdapter sqlData = new SqlDataAdapter(query, sqlCon);
              sqlData.SelectCommand.Parameters.AddWithValue("@QuestionId", QuestionId);
              sqlData.Fill(dt);
              //sqlCon.Close();
          }

          if (dt.Rows.Count == 1)
          {
              CategoryModel.QuestionId = Convert.ToInt32(dt.Rows[0][0].ToString());
              CategoryModel.QuestionText = dt.Rows[0][1].ToString();
              CategoryModel.ExamId = Convert.ToInt32(dt.Rows[0][2].ToString());
              //CategoryModel.Category = dt.Rows[0][2].ToString();

              return View(CategoryModel);
          }
          else

              return RedirectToAction("Question");

          //return View(dt);
      }

      [HttpPost]
      public ActionResult QuestionEdit(QuestionViewModel CategoryModel)
      {
          CategoryModel.Exams = (List<Exam>)Session["Exam"];
          try
          {
              using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
              {
                  using (SqlCommand mCommand = new SqlCommand("dbo.InsertQuestions", mConnection))
                  {

                      mCommand.CommandType = CommandType.StoredProcedure;
                      mCommand.Parameters.AddWithValue("@action", "Update");
                      mCommand.Parameters.AddWithValue("@QuestionId", CategoryModel.QuestionId);
                      mCommand.Parameters.AddWithValue("@ExamId", CategoryModel.ExamId);
                      mCommand.Parameters.AddWithValue("@QuestionText", CategoryModel.QuestionText);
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

          return RedirectToAction("Question");
      }

      public ActionResult QuestionDelete(int QuestionId)
      {


          using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
          {
              using (SqlCommand mCommand = new SqlCommand("dbo.InsertQuestions", mConnection))
              {

                  mCommand.CommandType = CommandType.StoredProcedure;
                  mCommand.Parameters.AddWithValue("@action", "Delete");
                  mCommand.Parameters.AddWithValue("@QuestionId", QuestionId);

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

          return RedirectToAction("Question");
      }


      //[HttpGet]
      //public ActionResult Answer()
      //{
      //    AnswerViewModel obj = new AnswerViewModel();
      //    obj.Exams = _objTemEmp.GetExam();
      //    //obj.Questions = _objTemEmp.GetQuestions();
      //    obj.Questions = new List<DataObjectLayer.Question>();
          
      //    Session["Exam"] = obj.Exams;


      //    return View(obj);
      //}
      [HttpGet]
      public ActionResult Answer()
      {
          AnswerViewModel obj = new AnswerViewModel();
          obj.dt = _objTemEmp.GetAnswerForDisplay();
          obj.Exams = _objTemEmp.GetExam();
          //obj.Questions = _objTemEmp.GetQuestions();
          obj.Questions = new List<DataObjectLayer.Question>();
          obj.Choices = new List<Choice>();

          Session["Exam"] = obj.Exams;


          return View(obj);
      }
      //[HttpPost]
      //public ActionResult Answer(AnswerViewModel model)
      //{


      //    model.Questions = (List<Question>)Session["Question"];
      //    model.Exams = (List<Exam>)Session["Exam"];
      //    if (!ModelState.IsValid)
      //        return View(model);


      //    DataObjectLayer.Answer obj = new DataObjectLayer.Answer();
      //    obj.AnswerText = model.AnswerText;
      //    obj.QuestionId = model.QuestionId;
      //    obj.ExamId = model.ExamId;
      //    obj.CreatedBy = Session["EmpNumber"].ToString();

          
      //    int i = _objTemEmp.InsertAnswer(obj);
      //    if (i > 0)
      //    {
      //        TempData["mgs"] = "Sucess";
      //        TempData["Alert"] = "Answer Created!!!";
      //        return RedirectToAction("Answer");
      //    }
      //    else
      //    {
      //        ModelState.AddModelError("ERROR", "Already Exists This Answer !!!");
      //    }
      //    return View(model);
      //}

      [HttpPost]
      public ActionResult Answer(AnswerViewModel model)
      {


          model.Questions = (List<Question>)Session["Question"];
          model.Exams = (List<Exam>)Session["Exam"];
          model.Choices = (List<Choice>)Session["Choice"];
          if (!ModelState.IsValid)
              return View(model);


          DataObjectLayer.Answer obj = new DataObjectLayer.Answer();
          obj.AnswerId = model.AnswerId;
          obj.QuestionId = model.QuestionId;
          obj.ExamId = model.ExamId;
          obj.CreatedBy = Session["EmpNumber"].ToString();


          int i = _objTemEmp.InsertAnswer(obj);
          if (i > 0)
          {
              TempData["mgs"] = "Sucess";
              TempData["Alert"] = "Answer Created!!!";
              return RedirectToAction("Answer");
          }
          else
          {
              ModelState.AddModelError("ERROR", "Already Exists This Answer !!!");
          }
          return View(model);
      }

      public ActionResult AnswerEdit(int Id)
      {
          AnswerViewModel CategoryModel = new AnswerViewModel();
          CategoryModel.Exams = _objTemEmp.GetExam();
          Session["ExamE"] = CategoryModel.Exams;

          CategoryModel.Questions = _objTemEmp.GetQuestions();
          Session["QuestionE"] = CategoryModel.Questions;

          CategoryModel.Answers = _objTemEmp.GetAnswers();
          Session["AnswersE"] = CategoryModel.Answers;
          DataTable dt = new DataTable();
          using (SqlConnection sqlCon = new SqlConnection(connectionString))
          {
              sqlCon.Open();
              string query = "SELECT  Exams.ExamId,Questions.QuestionId,Answers.AnswerId,Choices.ChoiceText	from Answers inner join Exams on Exams.ExamId = Answers.ExamId inner join Questions on Questions.QuestionId = Answers.QuestionId inner join Choices on Choices.ChoiceId = Answers.AnswerId  where Id= @Id";
              SqlDataAdapter sqlData = new SqlDataAdapter(query, sqlCon);
              sqlData.SelectCommand.Parameters.AddWithValue("@Id", Id);
              sqlData.Fill(dt);
              //sqlCon.Close();
          }

          if (dt.Rows.Count == 1)
          {
              //CategoryModel.Id = Convert.ToInt32(dt.Rows[0][0].ToString());
              CategoryModel.ExamId = Convert.ToInt32(dt.Rows[0][0].ToString());
              CategoryModel.QuestionId = Convert.ToInt32(dt.Rows[0][1].ToString());
              CategoryModel.AnswerId = Convert.ToInt32(dt.Rows[0][2].ToString());
              CategoryModel.ChoiceText = dt.Rows[0][3].ToString();
              //CategoryModel.Category = dt.Rows[0][2].ToString();

              return View(CategoryModel);
          }
          else

              return RedirectToAction("Answer");

          //return View(dt);
      }

      [HttpPost]
      public ActionResult AnswerEdit(AnswerViewModel CategoryModel)
      {
          CategoryModel.Questions = (List<Question>)Session["QuestionE"];
          CategoryModel.Exams = (List<Exam>)Session["ExamE"];
          CategoryModel.Answers = (List<Answer>)Session["AnswersE"];

          try
          {
              using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
              {
                  using (SqlCommand mCommand = new SqlCommand("dbo.InsertAnswer", mConnection))
                  {

                      mCommand.CommandType = CommandType.StoredProcedure;
                      mCommand.Parameters.AddWithValue("@action", "Update");
                      mCommand.Parameters.AddWithValue("@Id", CategoryModel.Id);
                      mCommand.Parameters.AddWithValue("@ExamId", CategoryModel.ExamId);
                      mCommand.Parameters.AddWithValue("@QuestionId", CategoryModel.QuestionId);
                      mCommand.Parameters.AddWithValue("@AnswerId", CategoryModel.AnswerId);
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

          return RedirectToAction("Answer");
      }

      public ActionResult AnswerDelete(int Id)
      {


          using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
          {
              using (SqlCommand mCommand = new SqlCommand("dbo.InsertAnswer", mConnection))
              {

                  mCommand.CommandType = CommandType.StoredProcedure;
                  mCommand.Parameters.AddWithValue("@action", "Delete");
                  mCommand.Parameters.AddWithValue("@Id", Id);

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

          return RedirectToAction("Answer");
      }



      [HttpGet]
      public ActionResult Choice()
      {
          ChoiceViewModel obj = new ChoiceViewModel();
          obj.dt = _objTemEmp.GetChoicesForDisplay();
          obj.Exams = _objTemEmp.GetExam();
          obj.Questions = new List<DataObjectLayer.Question>();
          //obj.Questions = _objTemEmp.GetQuestions();
          Session["Question"] = obj.Questions;
          //obj.Exams = _objTemEmp.GetExam();
          Session["Exam"] = obj.Exams;
          //obj.Answers = _objTemEmp.GetAnswers();
         // obj.Answers = new List<DataObjectLayer.Answer>();
          //obj.Choices = _objTemEmp.GetChoices();
          //Session["Choice"] = obj.Choices;

          return View(obj);
      }
      [HttpPost]
      public ActionResult Choice(ChoiceViewModel model)
      {

          model.Questions = (List<Question>)Session["Question"];
          model.Exams = (List<Exam>)Session["Exam"];
        //  model.Answers = (List<Answer>)Session["Answer"];
          

          if (!ModelState.IsValid)
              return View(model);


          DataObjectLayer.Choice obj = new DataObjectLayer.Choice();
          obj.ChoiceText = model.ChoiceText;
          obj.QuestionId = model.QuestionId;
          //obj.AnswerId = model.AnswerId;
          obj.ExamId = model.ExamId;
          
          obj.CreatedBy = Session["EmpNumber"].ToString();


          int i = _objTemEmp.InsertChoices(obj);
          if (i > 0)
          {
              TempData["mgs"] = "Sucess";
              TempData["Alert"] = "Choice Created!!!";
              return RedirectToAction("Choice");
          }
          else
          {
              ModelState.AddModelError("ERROR", "Already Exists This Choice !!!");
          }
          return View(model);
      }


      public ActionResult ChoiceEdit(int ChoiceId)
       {
          ChoiceViewModel CategoryModel = new ChoiceViewModel();
          CategoryModel.Exams = _objTemEmp.GetExam();
          Session["ExamE"] = CategoryModel.Exams;
          //CategoryModel.Questions = new List<DataObjectLayer.Question>();
          CategoryModel.Questions = _objTemEmp.GetQuestions();
          Session["QuestionE"] = CategoryModel.Questions;
          DataTable dt = new DataTable();
          using (SqlConnection sqlCon = new SqlConnection(connectionString))
          {
              sqlCon.Open();
              string query = "SELECT * from dbo.Choices where ChoiceId= @ChoiceId";
              SqlDataAdapter sqlData = new SqlDataAdapter(query, sqlCon);
              sqlData.SelectCommand.Parameters.AddWithValue("@ChoiceId", ChoiceId);
              sqlData.Fill(dt);
              //sqlCon.Close();
          }

          if (dt.Rows.Count == 1)
          {
              CategoryModel.ChoiceId = Convert.ToInt32(dt.Rows[0][0].ToString());
              CategoryModel.ChoiceText = dt.Rows[0][1].ToString();
              CategoryModel.ExamId = Convert.ToInt32(dt.Rows[0][2].ToString());
              CategoryModel.QuestionId = Convert.ToInt32(dt.Rows[0][3].ToString());
              //CategoryModel.Category = dt.Rows[0][2].ToString();

              return View(CategoryModel);
          }
          else

              return RedirectToAction("Choice");

          //return View(dt);
      }

      [HttpPost]
      public ActionResult ChoiceEdit(ChoiceViewModel CategoryModel)
      {
          CategoryModel.Questions = (List<Question>)Session["QuestionE"];
          CategoryModel.Exams = (List<Exam>)Session["ExamE"];

          try
          {
              using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
              {
                  using (SqlCommand mCommand = new SqlCommand("dbo.InsertChoices", mConnection))
                  {

                      mCommand.CommandType = CommandType.StoredProcedure;
                      mCommand.Parameters.AddWithValue("@action", "Update");
                      mCommand.Parameters.AddWithValue("@ChoiceId", CategoryModel.ChoiceId);
                      mCommand.Parameters.AddWithValue("@ChoiceText", CategoryModel.ChoiceText);
                      mCommand.Parameters.AddWithValue("@ExamId", CategoryModel.ExamId);
                      mCommand.Parameters.AddWithValue("@QuestionId", CategoryModel.QuestionId);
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

          return RedirectToAction("Choice");
      }

      public ActionResult ChoiceDelete(int ChoiceId)
      {


          using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
          {
              using (SqlCommand mCommand = new SqlCommand("dbo.InsertChoices", mConnection))
              {

                  mCommand.CommandType = CommandType.StoredProcedure;
                  mCommand.Parameters.AddWithValue("@action", "Delete");
                  mCommand.Parameters.AddWithValue("@ChoiceId", ChoiceId);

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

          return RedirectToAction("Choice");
      }
      [HttpPost]
      public ActionResult GetQuestionByExam(int ExamId)
      {
          string PlantCode = string.Empty;
          List<DataObjectLayer.Question> Questionlist = new List<DataObjectLayer.Question>();

          DataTable dt = _objTemEmp.GetQuestionByExam(ExamId);


          Questionlist = dt.DataTableToList<DataObjectLayer.Question>();

          string retStr = string.Empty;


          Session["Question"] = Questionlist;
          retStr = converter.ConvertToJson(dt);


          return Json(retStr, JsonRequestBehavior.AllowGet);
      }


      [HttpPost]
      public ActionResult GetAnswerByQuestion(int QuestionId)
      {
          string PlantCode = string.Empty;
          List<DataObjectLayer.Answer> Answerlist = new List<DataObjectLayer.Answer>();

          DataTable dt = _objTemEmp.GetAnswerByQuestion(QuestionId);


          Answerlist = dt.DataTableToList<DataObjectLayer.Answer>();

          string retStr = string.Empty;


          Session["Answer"] = Answerlist;
          retStr = converter.ConvertToJson(dt);


          return Json(retStr, JsonRequestBehavior.AllowGet);
      }

    //  [HttpGet]
    //  public ActionResult CheckListExam()
    //  {
    //      CheckListExamResultModelView model = new CheckListExamResultModelView();

    //      model.dtexam = new DataTable();

    //      model.Exams = _objTemEmp.GetExam();
    //      Session["Exams"] = model.Exams;


    //      return View(model);
    //  }
    //[HttpPost]
    //    public ActionResult CheckListExam(CheckListExamResultModelView model)
    //  {
    //    if (!ModelState.IsValid)
    //            return View(model);
    //    try
    //    {
    //        model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
    //        model.Exams = (List<Exam>)Session["Exams"];

    //    }
    //    catch (Exception ex)
    //    {

    //        ModelState.AddModelError("ERROR", ex.Message);
    //    }
    //    return View(model);
    //  }

    //public ActionResult SaveCheckListExam(CheckListExamResultModelView model)
    //    {
    //        DataTable dtExamCheckList = new DataTable("CheckListExamResults");
    //        dtExamCheckList.Columns.Add("Id");
    //        dtExamCheckList.Columns.Add("ChoiceId");
    //        dtExamCheckList.Columns.Add("Valuee");

    //       try
    //        {
    //            //  HttpFileCollectionBase files = Request.Files;

    //            int Uid = 1;

    //            foreach (var row in model.CheckListExamResults)
    //            {
    //                dtExamCheckList.Rows.Add(Uid, row.ChoiceId, row.Valuee);
    //                Uid++;

    //            }

    //            int i = _objTemEmp.InsertBulkExamCheckList(dtExamCheckList, Session["EmpNumber"].ToString(), model.WrittenBy, model.EmpName, model.State, model.Station);

    //            //model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);



    //            if (i > 0)
    //            {
    //                TempData["mgs"] = "Sucess";
    //                TempData["Alert"] = "Sucessfully Results Saved!!!";

    //                return RedirectToAction("CheckListExam");
    //            }
    //            else
    //            {
    //                ModelState.AddModelError("ERROR", "Already Existed !!!");
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            ModelState.AddModelError("ERROR", ex.Message);
    //            //Log.Error("Error", ex);
    //        }

    //        //return RedirectToAction("Index");
    //        //  model.dtLaser = _objchecklistResults.InsertLaserResults(model.LineId);

    //        //model.dtLaser = _checkResult.GetLaserSize(model.LineId,model.ProjectId);

    //        model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
    //        model.Exams = (List<Exam>)Session["Exams"];
    //        return View("CheckListExam", model);
    //    }
        




        // Image Test

    [HttpGet]
    public ActionResult ImageTest()
    {
        ImageTestViewModelModelView model = new ImageTestViewModelModelView();

        model.dtexam = new DataTable();
        model.ImageExams = _objTemEmp.GetExamName();
        Session["ImageExams"] = model.ImageExams;
        //model.Categories = _objTemEmp.GetExamCategory();
        //model.Sections = _objTemEmp.GetExamSectionName();
        //model.Stages = _objTemEmp.GetExamStageName();
        //Session["ImageExams"] = model.ImageExams;

        //Session["Categories"] = model.Categories;
        //Session["Sections"] = model.Sections;
        //Session["Stages"] = model.Stages;
        model.dtexam = _objTemEmp.GetImageTestForDisplay();

        return View(model);
    }
    [HttpPost]
    public ActionResult ImageTest(ImageTestViewModelModelView model, HttpPostedFileBase file)
    {
        if (!ModelState.IsValid)
            return View(model);
        model.ImageExams = (List<ImageExam>)Session["ImageExams"];

        //model.Categories = (List<Category>)Session["Categories"];
        //model.Sections = (List<Section>)Session["Sections"];
        //model.Stages = (List<Stage>)Session["Stages"];
        try
        {
            //model.dtexam = _objTemEmp.GetBulkIMageExamCheckList();
            DataObjectLayer.ImageTest obj = new DataObjectLayer.ImageTest();

            MemoryStream target = new MemoryStream();
            file.InputStream.CopyTo(target);
            byte[] data = target.ToArray();
            String profilePic = Convert.ToBase64String(data);
            profilePic = "data:image/jpeg;base64," + profilePic;

            obj.ImageExamId = model.ImageExamId;
            obj.SNo = model.SNo;
            obj.Description = model.Description;
            obj.Image = profilePic;
            obj.Choices = model.Choices;
            obj.Answer = model.Answer;
            

            //obj.Image = "Image";
            obj.CreatedBy = Session["EmpNumber"].ToString();


            int i = _objTemEmp.InsertImageTest(obj);
            if (i > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Image Saved Sucessfully!!!";
                return RedirectToAction("ImageTest");
            }
            else
            {
                ModelState.AddModelError("ERROR", "Already Exists This Image !!!");
            }


        }
        catch (Exception ex)
        {

            ModelState.AddModelError("ERROR", ex.Message);
        }
        //return View(model);


        
        return View(model);
    }

    public ActionResult ImageTestEdit(int Idd)
    {
        ImageTestViewModelModelView CategoryModel = new ImageTestViewModelModelView();
        DataTable dt = new DataTable();

        CategoryModel.ImageExams = _objTemEmp.GetExamName();
        Session["ImageExams"] = CategoryModel.ImageExams;

        CategoryModel.dtexam = _objTemEmp.DisplayForImageTestById(Idd);

        using (SqlConnection sqlCon = new SqlConnection(connectionString))
        {
            sqlCon.Open();
            string query = "SELECT * from dbo.ImageTest where Idd= @Idd";
            SqlDataAdapter sqlData = new SqlDataAdapter(query, sqlCon);
            sqlData.SelectCommand.Parameters.AddWithValue("@Idd", Idd);
            sqlData.Fill(dt);
            //sqlCon.Close();
        }

        if (dt.Rows.Count == 1)
        {
            CategoryModel.Idd = Convert.ToInt32(dt.Rows[0][0].ToString());
            CategoryModel.SNo = dt.Rows[0][1].ToString();
            CategoryModel.ImageExamId = Convert.ToInt32(dt.Rows[0][2].ToString());
            CategoryModel.Description = dt.Rows[0][3].ToString();
            CategoryModel.Image = dt.Rows[0][4].ToString();
            CategoryModel.Choices = dt.Rows[0][5].ToString();
            CategoryModel.Answer = dt.Rows[0][6].ToString();

            return View(CategoryModel);
        }
        else

            return RedirectToAction("ImageTest");

    }

    [HttpPost]
    public ActionResult ImageTestEdit(ImageTestViewModelModelView CategoryModel, HttpPostedFileBase file)
    {

        try
        {
            DataObjectLayer.ImageTest obj = new DataObjectLayer.ImageTest();

            DataTable dt = new DataTable();

            CategoryModel.ImageExams = _objTemEmp.GetExamName();

            MemoryStream target = new MemoryStream();
            file.InputStream.CopyTo(target);
            byte[] data = target.ToArray();
            String profilePic = Convert.ToBase64String(data);
            profilePic = "data:image/jpeg;base64," + profilePic;

            //CategoryModel.ImageExams = (List<ImageExam>)Session["ImageExams"];

            using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
            {
                using (SqlCommand mCommand = new SqlCommand("dbo.GetImageTest", mConnection))
                {

                    mCommand.CommandType = CommandType.StoredProcedure;
                    mCommand.Parameters.AddWithValue("@action", "Update");
                    mCommand.Parameters.AddWithValue("@Idd", CategoryModel.Idd);
                    mCommand.Parameters.AddWithValue("@SNo", CategoryModel.SNo);
                    mCommand.Parameters.AddWithValue("@ImageExamId", CategoryModel.ImageExamId);
                    mCommand.Parameters.AddWithValue("@Description", CategoryModel.Description);
                    mCommand.Parameters.AddWithValue("@Image", profilePic);
                    mCommand.Parameters.AddWithValue("@Choices", CategoryModel.Choices);
                    mCommand.Parameters.AddWithValue("@Answer", CategoryModel.Answer);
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

        return RedirectToAction("ImageTest");
    }

    public ActionResult ImageTestDelete(int Idd)
    {


        using (SqlConnection mConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString))
        {
            using (SqlCommand mCommand = new SqlCommand("dbo.GetImageTest", mConnection))
            {

                mCommand.CommandType = CommandType.StoredProcedure;
                mCommand.Parameters.AddWithValue("@action", "Delete");
                mCommand.Parameters.AddWithValue("@Idd", Idd);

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

        return RedirectToAction("ImageTest");
    }


    [HttpGet]
    public ActionResult ImageCheckList()
    {
        ImageTestViewModelModelView model = new ImageTestViewModelModelView();

           

        model.dtexam = new DataTable();
        model.ImageExams = _objTemEmp.GetExamName();
        //Session["ImageExams"] = model.ImageExams;

        model.Categories = _objTemEmp.GetExamCategory();
        model.Sections = _objTemEmp.GetExamSectionName();
        model.Stages = _objTemEmp.GetExamStageName();
        Session["ImageExams"] = model.ImageExams;

        Session["Categories"] = model.Categories;
        Session["Sections"] = model.Sections;
        Session["Stages"] = model.Stages;


        if (model.dtexam.Rows.Count > 0)
        {
            foreach (DataRow dr in model.dtexam.Rows)
            {

                model.Image = dr["Image"].ToString();
            }
        }


        return View(model);

        
    }

    [HttpPost]
    public ActionResult ImageCheckList(ImageTestViewModelModelView model)
    {

       

        if (!ModelState.IsValid)
            return View(model);



        model.ImageExams = (List<ImageExam>)Session["ImageExams"];
        
        model.Categories = (List<Category>)Session["Categories"];
        model.Sections = (List<Section>)Session["Sections"];
        model.Stages = (List<Stage>)Session["Stages"];



        DataSet ds = _objTemEmp.HasEmployeeAttemptedExams(model.ExamId, model.ImageExamId, model.WrittenBy);

        if (Convert.ToInt16(ds.Tables[0].Rows[0][2]) == 0)
        {
            ModelState.AddModelError("ERROR", "First ,You have to  Attempt The ARR Theoritical Exam  ..");
            model.dtexam = new DataTable();
            return View(model);
        }
        else if ((Convert.ToInt16(ds.Tables[0].Rows[0][1]) == 1) && (TempData["WrittenBy"] != null))
        {
            TempData["mgs"] = "Sucess";
            TempData["Alert"] = "Sucessfully Results Saved!!!";

            model.dtexam = new DataTable();

            return View(model);
        }
        else if (Convert.ToInt16(ds.Tables[0].Rows[0][1]) == 1)
        {
            ModelState.AddModelError("ERROR", "You have already attempted this exam..");
            model.dtexam = new DataTable();
            return View(model);
        }
        else
        {
            model.dtexam = _objTemEmp.GetBulkIMageExamCheckList(model.ImageExamId);
            return View(model);
        }

        //if ((Convert.ToInt16(dt1.Rows[0][1]) == 1) && (TempData["WrittenBy"] != null))
        //{
        //    TempData["mgs"] = "Sucess";
        //    TempData["Alert"] = "Sucessfully Results Saved!!!";

        //    model.dtexam = new DataTable();

        //    return View(model);
        //}
        //else if ((Convert.ToInt16(dt1.Rows[0][1]) == 1) && (TempData["WrittenBy"] != null) && (Convert.ToInt16(dt1.Rows[0][6]) >=85 ))
        //{
        //    ModelState.AddModelError("ERROR", "You have already attempted this exam..");
        //    model.dtexam = new DataTable();
        //}
        //else if ((Convert.ToInt16(dt1.Rows[0][4]) == 3) && (Convert.ToInt16(dt1.Rows[0][6]) >= 85))
        //{
        //    ModelState.AddModelError("ERROR", "Your Three Attempts completed Please Contact Quality Team..");
        //    model.dtexam = new DataTable();
        //    return View(model);
        //}
        //else
        //{
        //    DataTable dt = _objTemEmp.HasEmployeeAttemptedExams(model.ExamId, model.ImageExamId, model.WrittenBy);
        //    return View(model);
        //}

        return View(model);
        
        

        
        //return View("ImageCheckList", model);
        //return View(model);
    }
        [HttpPost]
    public ActionResult SaveImageCheckList(ImageTestViewModelModelView model)
    {
        DataTable dtExamCheckList = new DataTable("ImageTestViewModelResults");
        dtExamCheckList.Columns.Add("Id");
        dtExamCheckList.Columns.Add("Idd");
        dtExamCheckList.Columns.Add("Valuee");
        //dtExamCheckList.Columns.Add("ImageExamId");

       // int ExamId = Convert.ToInt32(Session["ExamId"]);
        TempData["WrittenBy"] = model.WrittenBy;
        

        try
        {
            //  HttpFileCollectionBase files = Request.Files;

            int Uid = 1;

            foreach (var row in model.ImageTestViewModelResults)
            {
                dtExamCheckList.Rows.Add(Uid, row.Idd,row.Valuee);
                Uid++;

            }

            int i = _objTemEmp.InsertBulkIMageExamCheckList(dtExamCheckList, model.ImageExamId, model.CategoryId, model.SectionId, model.StageId, model.WrittenBy, model.EmpName, Session["EmpNumber"].ToString());

            //model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);

            DataTable dt = _objTemEmp.RptimageExamResultsForEmployee(model.WrittenBy);

            if (dt.Rows.Count > 0)
            {
                if (Convert.ToInt16(dt.Rows[0][6]) == 5)
                {
                    objmail.NotificationEmail(dt.Rows[0]["WrittenBy"].ToString(), dt.Rows[0]["EmpName"].ToString(), dt.Rows[0]["OverAllMarks"].ToString(), dt.Rows[0]["Average"].ToString(), dt.Rows[0]["Status"].ToString(), dt.Rows[0]["Email"].ToString());
                }


                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully Results Saved!!!";


                return RedirectToAction("ImageCheckList");
                
  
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

        model.dtexam = _objTemEmp.GetBulkIMageExamCheckList(model.ImageExamId);
        model.ImageExams = (List<ImageExam>)Session["ImageExams"];
        model.Categories = (List<Category>)Session["Categories"];
        model.Sections = (List<Section>)Session["Sections"];
        model.Stages = (List<Stage>)Session["Stages"];
        return View("ImageCheckList", model);
    }




        [HttpGet]
        public ActionResult CheckListExam(string IdNo, int ExamIdd)
        {
            int SectionId;
            string empName = string.Empty;
            string empIdNo = string.Empty;
            int section = 0;
            int Module = 0;
            int Station = 0;
            int Category = 0;
            Session["IdNo"] = IdNo;
            if (Session["IdNo"] != null)
            {
                Session["SectionId"] = 0;
            }
            else
            {
                Session["SectionId"] = 1;
            }
            
            //Session["ID"] = IdNo;
            //if(((!string.IsNullOrEmpty(Session["ID"] as string))))
            //{
            //    IdNo = Session["ID"].ToString();
            //}

            if ((int)Session["SectionId"] == 0)
            {

                DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

                //DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

                if (dt1.Rows.Count > 0)
                {
                    if (dt1.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt1.Rows[0]["SectionId"]);
                        ViewData["SectionId"] = SectionId;
                    }

                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }

                    if (dt1.Columns.Contains("SectionId"))
                    {
                        section = Convert.ToInt16(dt1.Rows[0]["SectionId"]);
                    }
                    if (dt1.Columns.Contains("ModuleId"))
                    {
                        Module = Convert.ToInt16(dt1.Rows[0]["ModuleId"]);
                    }
                    if (dt1.Columns.Contains("StationId"))
                    {
                        Station = Convert.ToInt16(dt1.Rows[0]["StationId"]);
                    }
                    if (dt1.Columns.Contains("CategoryId"))
                    {
                        Category = Convert.ToInt16(dt1.Rows[0]["CategoryId"]);
                    }
                }

              
            }
            if ((int)Session["SectionId"] != 0)
            {
                DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
                if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (IdNo != null && ((int)Session["SectionId"] != 0))))
            {

                if (dt2.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SectionId"]);
                        Session["SectionId"] = SectionId;
                        ViewData["SectionId"] = SectionId;
                    }

                    if (dt2.Columns.Contains("EmpName"))
                    {
                        empName = dt2.Rows[0]["EmpName"].ToString();
                    }

                    if (dt2.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt2.Rows[0]["IdNo"].ToString();
                    }
                    if (dt2.Columns.Contains("SectionId"))
                    {
                        section = Convert.ToInt16(dt2.Rows[0]["SectionId"]);
                    }
                if (dt2.Columns.Contains("ModuleId"))
                    {
                        Module = Convert.ToInt16(dt2.Rows[0]["ModuleId"]);
                    }
                if (dt2.Columns.Contains("StationId"))
                    {
                        Station = Convert.ToInt16(dt2.Rows[0]["StationId"]);
                    }
                if (dt2.Columns.Contains("CategoryId"))
                    {
                        Category = Convert.ToInt16(dt2.Rows[0]["CategoryId"]);
                    }
            }
            }
            

            //if (Session["ID"] != null && !string.IsNullOrEmpty(Session["ID"].ToString()))
            //{
            //    DataTable dtM = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
            //}

            //else
            //{
            //    DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

            //    if (dt.Rows.Count > 0)
            //    {
            //        if (dt.Columns.Contains("ZoneId"))
            //        {
            //            zoneId = Convert.ToInt32(dt.Rows[0]["ZoneId"]);
            //        }

            //        if (dt.Columns.Contains("EmpName"))
            //        {
            //            empName = dt.Rows[0]["EmpName"].ToString();
            //        }

            //        if (dt.Columns.Contains("IdNo"))
            //        {
            //            empIdNo = dt.Rows[0]["IdNo"].ToString();
            //        }
            //    }
            //    ViewBag.ZoneId = zoneId;

                
            //}

            //string id = Session["IdNo"].ToString();

            //   DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(id);
            CheckListExamResultModelView model = new CheckListExamResultModelView();

            model.dtexam = new DataTable();
            if (!string.IsNullOrEmpty(empName) && !string.IsNullOrEmpty(empIdNo))
            {
                model.EmpName = empName;
                model.WrittenBy = empIdNo;
                model.ExamId = ExamIdd;
            }

            if (section != 0 && Module != 0 && Category != 0 && Station != 0)
            {
                model.SectionId = section;
                model.ModuleId = Module;
                model.CategoryId = Category;
                model.StationId = Station;
                
            }
            if (section == 0 && Module == 0 && Category == 0 && Station == 0)
            {
                //var model1 = new CheckListExamResultModelView   // whatever your VM is called
                //{
                   model.Exams = _objTemEmp.GetExamsForBasic();
                    model.ExamId = ExamIdd;               // <-- copy the parameter into the model
                //};

                model.Exams = _objTemEmp.GetExamsForBasic();
                //model.ExamId = ExamIdd;
            }
            else
            {
                model.Exams = _objTemEmp.GetExam();
            }
            
            //model.Exams = _objTemEmp.GetExam();
            model.Sections = _objAssetDAL.GetSections();
            model.Stations = _objTemEmp.GetTeamStations();
            model.Moduless = _objTemEmp.GetTeamModules();
            model.Categorys = _objTemEmp.GetTeamCategory();
            Session["Exams"] = model.Exams;
            Session["Sections"] = model.Sections;
            Session["Stations"] = model.Stations;
            //Session["Stages"] = model.Stages;
            Session["Moduless"] = model.Moduless;
            Session["Categorys"] = model.Categorys;
            //model.Stages = _objTemEmp.GetStages();
            Session["Stages"] = model.Stages;

            return View(model);
        }
        [HttpPost]
        public ActionResult CheckListExam(CheckListExamResultModelView model, string Command)
        {
            if (!ModelState.IsValid)
                return View(model);
           
            
            model.Exams = (List<Exam>)Session["Exams"];
            
            model.Categorys = (List<Category>)Session["Categorys"];
            model.Sections = (List<Section>)Session["Sections"];
            model.Stations = (List<Station>)Session["Stations"];
            model.Moduless = (List<Module>)Session["Moduless"];
            string Id = string.Empty;
            int SectionId;
            string empName = string.Empty;
            string empIdNo = string.Empty;
            int section = 0;
            int Module = 0;
            int Stage = 0;
            int Category = 0;

            if (Session["IdNo"] != null)
            {
                if((int)Session["SectionId"]==0)
                {
                     Id = Session["IdNo"].ToString();
                     Session["ID"] = Id.ToString();
                }

                ViewData["SectionId"] = 0;
                DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
                if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (Id != null && ((int)Session["SectionId"] != 0))))
                {

                    if (dt2.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SectionId"]);
                        Session["SectionId"] = SectionId;
                        ViewData["SectionId"] = SectionId;
                    }

                    if (dt2.Columns.Contains("EmpName"))
                    {
                        empName = dt2.Rows[0]["EmpName"].ToString();
                    }

                    if (dt2.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt2.Rows[0]["IdNo"].ToString();
                    }
                    if (dt2.Columns.Contains("SectionId"))
                    {
                        section = Convert.ToInt16(dt2.Rows[0]["SectionId"]);
                    }
                    if (dt2.Columns.Contains("ModuleId"))
                    {
                        Module = Convert.ToInt16(dt2.Rows[0]["ModuleId"]);
                    }
                    if (dt2.Columns.Contains("Stage1"))
                    {
                        Stage = Convert.ToInt16(dt2.Rows[0]["Stage1"]);
                    }
                    if (dt2.Columns.Contains("Station"))
                    {
                        Category = Convert.ToInt16(dt2.Rows[0]["Station"]);
                    }
                }
            }
            else
            {
                SectionId = 0;
                Id = Session["ID"].ToString();
                DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Id);
                if (dt2.Rows.Count > 0)
                {
                    if (dt2.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SectionId"]);
                        Session["SectionId"] = SectionId;
                    }

                }

                ViewData["SectionId"] = SectionId;
            }
            
            
            
            

            

            //int zoneId = 0;
            //string empName = string.Empty;
            //string empIdNo = string.Empty;
            //int section = 0;
            //int Module = 0;
            //int Stage = 0;
            //int Category = 0;

            //DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["IdNo"].ToString());
            //if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (Session["ID"] != null && !string.IsNullOrEmpty(Session["ID"].ToString()))))
            //{
            //    ViewData["ZoneId"] = zoneId;
            //    if (dt2.Columns.Contains("ZoneId"))
            //    {
            //        zoneId = Convert.ToInt32(dt2.Rows[0]["ZoneId"]);
            //    }

            //    if (dt2.Columns.Contains("EmpName"))
            //    {
            //        empName = dt2.Rows[0]["EmpName"].ToString();
            //    }

            //    if (dt2.Columns.Contains("IdNo"))
            //    {
            //        empIdNo = dt2.Rows[0]["IdNo"].ToString();
            //    }
            //    if (dt2.Columns.Contains("ZoneId"))
            //    {
            //        section = Convert.ToInt16(dt2.Rows[0]["ZoneId"]);
            //    }
            //    if (dt2.Columns.Contains("ModuleId"))
            //    {
            //        Module = Convert.ToInt16(dt2.Rows[0]["ModuleId"]);
            //    }
            //    if (dt2.Columns.Contains("Stage1"))
            //    {
            //        Stage = Convert.ToInt16(dt2.Rows[0]["Stage1"]);
            //    }
            //    if (dt2.Columns.Contains("Station"))
            //    {
            //        Category = Convert.ToInt16(dt2.Rows[0]["Station"]);
            //    }
            //}

            DataSet ds = _objTemEmp.HasEmployeeAttemptedExams(model.ExamId, model.ImageExamId, model.WrittenBy);

            if(ds.Tables[1].Rows.Count==0)
            {
                model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
                return View(model);
            }

            //else if (ds.Tables[1].Rows[0]["Status"].ToString() == "FAIL")
            //{
                if ((Convert.ToInt16(ds.Tables[0].Rows[0][3]) <3) && (model.WrittenBy != null))
                {
                    //ModelState.AddModelError("ERROR", "You are attempting this Exam" + ds.Tables[0].Rows[0][3]);
                    int attemptNumber = Convert.ToInt32(ds.Tables[0].Rows[0][3]) + 1;
                    ModelState.AddModelError("ERROR", "You are attempting this Exam Attempt: " + attemptNumber);
                    model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);

                    return View(model);
                }
                else
                {
                    ModelState.AddModelError("ERROR", "You have Completed attempted this exam more than 3 times..");
                    model.dtexam = new DataTable();
                    return View(model);
                }
            //}
            //else
            //{
            //    ModelState.AddModelError("ERROR", "You have already attempted this exam..");
            //    model.dtexam = new DataTable();
            //    return View(model);
            //}

            //if ((Convert.ToInt16(dt1.Rows[0][0]) == 1) && (model.WrittenBy != null))
            //{
            //    TempData["mgs"] = "Sucess";
            //    TempData["Alert"] = "Sucessfully Results Saved!!!";

            //    model.dtexam = new DataTable();

            //    return View(model);
            //}
            //else if (Convert.ToInt16(dt1.Rows[0][0]) == 1)
            //{
            //    ModelState.AddModelError("ERROR", "You have already attempted this exam..");
            //    model.dtexam = new DataTable();
            //    return View(model);
            //}


            //else
            //{
            //    model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);

            //    return View(model);

            //}

            //if ((Convert.ToInt16(dt1.Rows[0][0]) == 1) && (TempData["WrittenBy"] != null))
            //{
            //    TempData["mgs"] = "Sucess";
            //    TempData["Alert"] = "Sucessfully Results Saved!!!";

            //    model.dtexam = new DataTable();

            //    return View(model);
            //}
            //else if ((Convert.ToInt16(dt1.Rows[0][0]) == 1)  && Convert.ToInt16(dt1.Rows[0][5]) >= 85)
            //{
            //    ModelState.AddModelError("ERROR", "You have already attempted this exam..");
            //    model.dtexam = new DataTable();

            //    return View(model);
            //}
            //else if ((Convert.ToInt16(dt1.Rows[0][3]) == 3) && (Convert.ToInt16(dt1.Rows[0][5]) < 85))
            //{
            //    ModelState.AddModelError("ERROR", "Your Three Attempts completed,You Failed In This Examination  Please Contact Quality Team..");
            //    model.dtexam = new DataTable();
            //    return View(model);
            //}
            //else
            //{
            //    model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
            //    return View(model);
            //}
            
           
            //return View(model);
        }
        [HttpPost]
        public ActionResult SaveCheckListExam(CheckListExamResultModelView viewModel)
        {
            DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            dtExamCheckList.Columns.Add("Id");
            dtExamCheckList.Columns.Add("ChoiceId");
            dtExamCheckList.Columns.Add("Valuee");

           

           // TempData["WrittenBy"] = model.WrittenBy;

            
            try
            {
                //  HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in viewModel.CheckListExamResults)
                {
                    dtExamCheckList.Rows.Add(Uid, row.ChoiceId, row.Valuee);
                    Uid++;

                }

                int i = _objTemEmp.InsertBulkExamCheckList(dtExamCheckList, Session["EmpNumber"].ToString(), viewModel.WrittenBy, viewModel.EmpName, viewModel.SectionId, viewModel.ModuleId, viewModel.StationId, viewModel.CategoryId);

                string Id = Session["IdNo"].ToString();
                Session["ID"] = Id;
                Session["SectionId"] = 1;
                DataTable dt = _objTemEmp.RptExamResultsForEmployee(viewModel.WrittenBy);

                if (dt.Rows.Count > 0)
                {
                    if (Convert.ToInt16(dt.Rows[0][6]) == 7)
                    {
                        objmail.NotificationEmail(dt.Rows[0]["WrittenBy"].ToString(), dt.Rows[0]["EmpName"].ToString(), dt.Rows[0]["OverAllMarks"].ToString(), dt.Rows[0]["Average"].ToString(), dt.Rows[0]["Status"].ToString(), dt.Rows[0]["Email"].ToString());
                    }
                    

                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";


                    CheckListExamResultModelView model1 = new CheckListExamResultModelView();

                    return RedirectToAction("CheckListExam", new CheckListExamResultModelView());
                   // return Json("Success",JsonRequestBehavior.AllowGet);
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



            viewModel.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(viewModel.ExamId);

            viewModel.Exams = (List<Exam>)Session["Exams"];

            viewModel.Sections = (List<Section>)Session["Sections"];
            viewModel.Stations = (List<Station>)Session["Stations"];
            viewModel.Moduless = (List<Module>)Session["Moduless"];
            viewModel.Categorys = (List<Category>)Session["Categorys"];
            return RedirectToAction("CheckListExam", viewModel);
            

            
        }

        #region -->Asset upload Get Method
        [HttpGet]
        public ActionResult UplaodImageTest()
        {
            ImageTestChecklistModelView model = new ImageTestChecklistModelView();
            model.Lines = _objAsset.GetLine();
            Session["Lines"] = model.Lines;
            return View(model);
        }
        #endregion


        #region --> Raw data upload Post Method
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UplaodImageTest(ImageTestChecklistModelView model)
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
                            cmdExcel.CommandText = "SELECT * From [" + sheetName + "] WHERE Id IS NOT NULL";
                            odaExcel.SelectCommand = cmdExcel;
                            odaExcel.Fill(dt);
                            connExcel.Close();


                            //int j = 1;
                            int j = _objAsset.InsertBulkImageTestChecklist(dt, EmpNumber);
                            if (j > 0)
                            {
                                TempData["mgs"] = "Sucess";
                                TempData["Alert"] = "Sucessfully Image Created!!!";

                                return RedirectToAction("UplaodImageTest");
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
            ImageTestChecklistModelView objMaster = new ImageTestChecklistModelView();
            objMaster.Lines = (List<Line>)Session["Lines"];

            return View(objMaster);
        }

        #endregion

        [HttpGet]
       // public ActionResult CheckListAssessmentExam(string IdNo)
        public ActionResult CheckListAssessmentExam(string IdNo)
        {
            //string IdNo
            AsseessmentExamResultModelView model = new AsseessmentExamResultModelView();
            string empName = string.Empty;
            string empIdNo = string.Empty;

            Session["IdNo"] = IdNo;

            if (Session["IdNo"] != null)
            {
                DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);
                if (dt1.Rows.Count > 0)
                {


                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }
                }

            }

            if (Session["ID"] != null)
            {
                DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
                if (dt1.Rows.Count > 0)
                {


                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }
                }
            }

            model.dtexam = new DataTable();

            if (!string.IsNullOrEmpty(empName) && !string.IsNullOrEmpty(empIdNo))
            {
                model.EmpName = empName;
                model.WrittenBy = empIdNo;
            }
            model.dtexam = new DataTable();
            model.Exams = _objTemEmp.GetAssessmentExams();
            model.Results = _objTemEmp.GetAssessmentResult();
            Session["Exams"] = model.Exams;
            Session["Results"] = model.Results;

            return View(model);
        }

        [HttpPost]
        public ActionResult CheckListAssessmentExam(AsseessmentExamResultModelView model, string Command)
        {
            model.dtexam = _objTemEmp.GetAssessmentSNo(model.ExamId);
            if (!ModelState.IsValid)
                return View(model);


            model.Exams = (List<Exam>)Session["Exams"];
            model.Results = (List<Resultt>)Session["Results"];

            string Id = string.Empty;

            string empName = string.Empty;
            string empIdNo = string.Empty;

            if (Session["IdNo"] != null)
            {

                Id = Session["IdNo"].ToString();
                Session["ID"] = Id.ToString();
            }
            else
            {
                Id = Session["ID"].ToString();
            }


            model.dtexam = _objTemEmp.GetAssessmentSNo(model.ExamId);

            DataSet ds = _objTemEmp.HasEmployeeAttemptedAssessmentARRExams(model.ExamId, 0, model.WrittenBy);

            if ((Convert.ToInt16(ds.Tables[0].Rows[0][3]) < 3) && (model.WrittenBy != null))
            {
                //ModelState.AddModelError("ERROR", "You are attempting this Exam" + ds.Tables[0].Rows[0][3]);
                int attemptNumber = Convert.ToInt32(ds.Tables[0].Rows[0][3]) + 1;
                ModelState.AddModelError("ERROR", "You are attempting this Exam Attempt: " + attemptNumber);
                model.dtexam = _objTemEmp.GetAssessmentSNo(model.ExamId);
                return View(model);
            }
            else
            {
                ModelState.AddModelError("ERROR", "You have Completed attempted this exam more than 3 times..");
                model.dtexam = new DataTable();
                return View(model);
            }

            
           return View(model);
            
        }

        [HttpPost]
        public ActionResult SaveCheckListAssessmentExam(AsseessmentExamResultModelView viewModel)
        {
            //DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            dtExamCheckList.Columns.Add("Id");
            dtExamCheckList.Columns.Add("SNoId");
            //dtExamCheckList.Columns.Add("ExamId");
            dtExamCheckList.Columns.Add("Result");



            // TempData["WrittenBy"] = model.WrittenBy;


            try
            {
                //  HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in viewModel.AsseessmentExamResults)
                {
                    dtExamCheckList.Rows.Add(Uid, row.SNoId, row.Result);
                    Uid++;

                }

                int i = _objTemEmp.InsertBulkAssessmentExamCheckList(dtExamCheckList, Session["EmpNumber"].ToString(), viewModel.WrittenBy, viewModel.EmpName);

                string Id = Session["IdNo"].ToString();
                Session["ID"] = Id;

                //DataTable dt = _objTemEmp.RptExamResultsForEmployee(viewModel.WrittenBy);

                if (i > 0)
                {
                    //if (Convert.ToInt16(dt.Rows[0][6]) == 7)
                    //{
                    //    objmail.NotificationEmail(dt.Rows[0]["WrittenBy"].ToString(), dt.Rows[0]["EmpName"].ToString(), dt.Rows[0]["OverAllMarks"].ToString(), dt.Rows[0]["Average"].ToString(), dt.Rows[0]["Status"].ToString(), dt.Rows[0]["Email"].ToString());
                    //}


                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";


                    //CheckListExamResultModelView model1 = new CheckListExamResultModelView();

                    return RedirectToAction("CheckListAssessmentExam", new CheckListExamResultModelView());
                    // return Json("Success",JsonRequestBehavior.AllowGet);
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



            viewModel.dtexam = _objTemEmp.GetAssessmentSNo(viewModel.ExamId);

            viewModel.Exams = (List<Exam>)Session["Exams"];

            //viewModel.Sections = (List<Section>)Session["Sections"];
            //viewModel.Stages = (List<Stage>)Session["Stages"];
            //viewModel.Moduless = (List<Modules>)Session["Moduless"];
            //viewModel.Categorys = (List<Category>)Session["Categorys"];
            return RedirectToAction("CheckListAssessmentExam", viewModel);
        }

        [HttpGet]
        // public ActionResult CheckListAssessmentExam(string IdNo)
        public ActionResult CheckListARRExams()
        {

            AsseessmentExamResultModelView model = new AsseessmentExamResultModelView();

            //string empName = string.Empty;
            //string empIdNo = string.Empty;

            //Session["IdNo"] = IdNo;

            //if (Session["IdNo"] != null)
            //{
            //    DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);
            //    if (dt1.Rows.Count > 0)
            //    {


            //        if (dt1.Columns.Contains("EmpName"))
            //        {
            //            empName = dt1.Rows[0]["EmpName"].ToString();
            //        }

            //        if (dt1.Columns.Contains("IdNo"))
            //        {
            //            empIdNo = dt1.Rows[0]["IdNo"].ToString();
            //        }
            //    }

            //}

            //if (Session["ID"] != null)
            //{
            //    DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
            //    if (dt1.Rows.Count > 0)
            //    {


            //        if (dt1.Columns.Contains("EmpName"))
            //        {
            //            empName = dt1.Rows[0]["EmpName"].ToString();
            //        }

            //        if (dt1.Columns.Contains("IdNo"))
            //        {
            //            empIdNo = dt1.Rows[0]["IdNo"].ToString();
            //        }
            //    }
            //}

            model.dtexam = new DataTable();

            //if (!string.IsNullOrEmpty(empName) && !string.IsNullOrEmpty(empIdNo))
            //{
            //    model.EmpName = empName;
            //    model.WrittenBy = empIdNo;
            //}

            model.dtexam = new DataTable();
            model.Exams = _objTemEmp.GetARRExams();
            model.Results = _objTemEmp.GetAssessmentResult();
            Session["Exams"] = model.Exams;
            Session["Results"] = model.Results;

            return View(model);
        }

        [HttpPost]
        public ActionResult CheckListARRExams(AsseessmentExamResultModelView model)
        {
            model.dtexam = _objTemEmp.GetARRAssessmentSNo(model.ExamId);
            if (!ModelState.IsValid)
                return View(model);


            model.Exams = (List<Exam>)Session["Exams"];
            model.Results = (List<Resultt>)Session["Results"];

            //string Id = string.Empty;

            //string empName = string.Empty;
            //string empIdNo = string.Empty;

            //if (Session["IdNo"] != null)
            //{

            //    Id = Session["IdNo"].ToString();
            //    Session["ID"] = Id.ToString();
            //}
            //else
            //{
            //    Id = Session["ID"].ToString();
            //}


            model.dtexam = _objTemEmp.GetARRAssessmentSNo(model.ExamId);


            return View(model);

        }

        [HttpPost]
        public ActionResult SaveCheckListARRExams(AsseessmentExamResultModelView viewModel)
        {
            DataTable dtExamCheckList = new DataTable("AsseessmentExamResults");
            dtExamCheckList.Columns.Add("Id");
            dtExamCheckList.Columns.Add("SNoId");
            //dtExamCheckList.Columns.Add("ExamId");
            dtExamCheckList.Columns.Add("Result");



            // TempData["WrittenBy"] = model.WrittenBy;


            try
            {
                //  HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in viewModel.AsseessmentExamResults)
                {
                    dtExamCheckList.Rows.Add(Uid, row.SNoId, row.Result);
                    Uid++;

                }

                int i = _objTemEmp.InsertBulkARRExamsCheckList(dtExamCheckList, Session["EmpNumber"].ToString(), viewModel.WrittenBy, viewModel.EmpName);

                //string Id = Session["IdNo"].ToString();
                //Session["ID"] = Id;

                //DataTable dt = _objTemEmp.RptExamResultsForEmployee(viewModel.WrittenBy);

                if (i > 0)
                {
                    //if (Convert.ToInt16(dt.Rows[0][6]) == 7)
                    //{
                    //    objmail.NotificationEmail(dt.Rows[0]["WrittenBy"].ToString(), dt.Rows[0]["EmpName"].ToString(), dt.Rows[0]["OverAllMarks"].ToString(), dt.Rows[0]["Average"].ToString(), dt.Rows[0]["Status"].ToString(), dt.Rows[0]["Email"].ToString());
                    //}


                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";


                    //CheckListExamResultModelView model1 = new CheckListExamResultModelView();

                    return RedirectToAction("CheckListARRExams", new CheckListExamResultModelView());
                    // return Json("Success",JsonRequestBehavior.AllowGet);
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



            viewModel.dtexam = _objTemEmp.GetARRAssessmentSNo(viewModel.ExamId);

            viewModel.Exams = (List<Exam>)Session["Exams"];

            //viewModel.Sections = (List<Section>)Session["Sections"];
            //viewModel.Stages = (List<Stage>)Session["Stages"];
            //viewModel.Moduless = (List<Modules>)Session["Moduless"];
            //viewModel.Categorys = (List<Category>)Session["Categorys"];
            return RedirectToAction("CheckListARRExams", viewModel);
        }


        //[HttpPost]
        //public JsonResult SaveCheckListAssessmentExam(AsseessmentExamResultModelView viewModel)
        //{
        //    DataTable dtExamCheckList = new DataTable("CheckListExamResults");
        //    dtExamCheckList.Columns.Add("Id");
        //    dtExamCheckList.Columns.Add("SNoId");
        //    dtExamCheckList.Columns.Add("Result");

        //    try
        //    {
        //        int Uid = 1;
        //        foreach (var row in viewModel.AsseessmentExamResults)
        //        {
        //            dtExamCheckList.Rows.Add(Uid, row.SNoId, row.Result);
        //            Uid++;
        //        }

        //        int i = _objTemEmp.InsertBulkAssessmentExamCheckList(
        //            dtExamCheckList,
        //            Session["EmpNumber"].ToString(),
        //            viewModel.WrittenBy,
        //            viewModel.EmpName
        //        );

        //        if (i > 0)
        //        {
        //            return Json(new { success = true, message = " RecordS Saved Successfully ss for this employee and exam." });
        //        }
        //        else
        //        {
        //            // This handles the case where the record already exists
        //            return Json(new { success = false, message = "❗ Record already exists for this employee and exam." });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Error: " + ex.Message });
        //    }
        //}

        [HttpPost]
        public ActionResult GetChoiceByQuestionId(int QuestionId)
        {
            string PlantCode = string.Empty;
            List<DataObjectLayer.Choice> Answerlist = new List<DataObjectLayer.Choice>();

            DataTable dt = _objTemEmp.GetChoiceByQuestionId(QuestionId);


            Answerlist = dt.DataTableToList<DataObjectLayer.Choice>();

            string retStr = string.Empty;


            Session["Choice"] = Answerlist;
            retStr = converter.ConvertToJson(dt);


            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]
        //public ActionResult GetQuestionByExam(int ExamId)
        //{
        //    string PlantCode = string.Empty;
        //    List<DataObjectLayer.Question> Questionlist = new List<DataObjectLayer.Question>();

        //    DataTable dt = _objTemEmp.GetQuestionByExam(ExamId);


        //    Questionlist = dt.DataTableToList<DataObjectLayer.Question>();

        //    string retStr = string.Empty;


        //    Session["Question"] = Questionlist;
        //    retStr = converter.ConvertToJson(dt);


        //    return Json(retStr, JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //public ActionResult GetStageByModule(int ModuleId)
        //{
        //    string PlantCode = string.Empty;
        //    List<DataObjectLayer.Stage> Stagelist = new List<DataObjectLayer.Stage>();

        //    DataTable dt = _objTemEmp.GetStageByModule(ModuleId);


        //    Stagelist = dt.DataTableToList<DataObjectLayer.Stage>();

        //    string retStr = string.Empty;


        //    Session["Stage"] = Stagelist;
        //    retStr = converter.ConvertToJson(dt);


        //    return Json(retStr, JsonRequestBehavior.AllowGet);
        //}



        [HttpGet]

        public ActionResult DLMasterEmpMultiSkillDetails()
        {
            MultiSkillModelView obj = new MultiSkillModelView();
            obj.Lines = _objAsset.GetLine();
            obj.Projects = _objAsset.GetTeamProject();
            obj.DLEmpDetailss = _objAsset.GetDLEmpDetails();
            //   obj.Shifts = _objTemEmp.GetShift();
            //   obj.Categories = _objTemEmp.GetCategoty();
            obj.Statuss = _objTemEmp.GetStatus();
            obj.Stations = _objTemEmp.GetStations();
            obj.Modules = _objTemEmp.GetModules();
            obj.Shifts = _objTemEmp.GetShift();
            obj.Weekoffs = _objTemEmp.GetWeekoff();

            obj.TrainingDays = _objTemEmp.GetTrainingDays();
            obj.Stages = new List<Stage>();

            //  obj.ReportingTos = new List<ReportingTo>();
            // obj.Stages = new List<Stage>();
            // obj.Stations = new List<Station>();
            //  obj.Statuss = new List<Status>();
            //  obj.Basics= new List<Basic>();
            Session["DLEmpDetailss"] = obj.DLEmpDetailss;
            Session["Projects"] = obj.Projects;
            Session["Status"] = obj.Statuss;
            Session["Stage"] = obj.Stages;
            Session["Station"] = obj.Stations;
            Session["Module"] = obj.Modules;
            Session["Weekoff"] = obj.Weekoffs;
            Session["TrainingDays"] = obj.TrainingDays;

            //  Session["Categories"] = obj.Categories;
            Session["Shift"] = obj.Shifts;

            Session["Lines"] = obj.Lines;
            Session["TrainingDays"] = obj.TrainingDays;
            return View(obj);
        }

        [HttpPost]
        public ActionResult DLMasterEmpMultiSkillDetails(MultiSkillModelView model)
        {
            model.DLEmpDetailss = (List<DLEmpDetails>)Session["DLEmpDetailss"];
            model.Projects = (List<Project>)Session["Projects"];
            model.Statuss = (List<Status>)Session["Status"];
            model.Stages = (List<Stage>)Session["Stage"];
            model.Stations = (List<Station>)Session["Station"];
            model.Modules = (List<Module>)Session["Module"];
            model.TrainingDays = (List<TrainingDays>)Session["TrainingDays"];
            model.Shifts = (List<Shift>)Session["Shift"];
            model.Weekoffs = (List<Weekoff>)Session["Weekoff"];



            model.Lines = (List<Line>)Session["Lines"];

            if (ModelState.IsValid)
                return View(model);




            MultiSkill objEmp = new MultiSkill();
            objEmp.ProjectId = model.ProjectId;
            objEmp.EmpName = model.EmpName;
            objEmp.DLEmpId = model.DLEmpId;
            objEmp.DateofJoining = model.DateofJoining;
            objEmp.TrainingId = model.TrainingId;
            //objEmp.FiveSTraining = model.FiveSTraining;
            //objEmp.ESDTraining = model.ESDTraining;
            //objEmp.SafetyTraining = model.SafetyTraining;
            //objEmp.SopVideos = model.SopVideos;
            //objEmp.OnJobTraining = model.OnJobTraining;
            //objEmp.ARRTestResult = model.ARRTestResult;
            objEmp.LineId = model.LineId;
            //objEmp.Stage = model.Stage;
            //objEmp.OjtDistribution = model.OjtDistribution;
            objEmp.Station = model.Station;
            //objEmp.Module = model.Module;
            //
            //  objEmp.DirectPath = DirectPath;
            // objEmp.StageId = model.StageId;

            objEmp.CreatedBy = Session["EmpNumber"].ToString();
            //objEmp.Image = profilePic;
            //objEmp.ProjectId = model.ProjectId;
            objEmp.ShiftId = model.ShiftId;
            objEmp.WeekoffId = model.WeekoffId;
            int result = _objTemEmp.InsertDLEmployeesMultiskills(objEmp, Session["EmpNumber"].ToString());

            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully  Created Employee";
                return RedirectToAction("DLMasterEmpMultiSkillDetails");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create Assets!!!!");
            }

            return View(model);
        }

        //

        [HttpGet]
        public ActionResult MutliskillCheckListExam(string IdNo, int ExamIdd)
        {
            int SectionId;
            string empName = string.Empty;
            string empIdNo = string.Empty;
            int section = 0;
            int Module = 0;
            int Station = 0;
            int Category = 0;
            Session["IdNo"] = IdNo;
            if (Session["IdNo"] != null)
            {
                Session["SecondSectionId"] = 0;
            }
            else
            {
                Session["SecondSectionId"] = 1;
            }

            //Session["ID"] = IdNo;
            //if(((!string.IsNullOrEmpty(Session["ID"] as string))))
            //{
            // IdNo = Session["ID"].ToString();
            //}

            if ((int)Session["SecondSectionId"] == 0)
            {

                DataTable dt1 = _objTemEmp.GetDLEmpMultiskillDetailsByIdNo(IdNo);

                //DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

                if (dt1.Rows.Count > 0)
                {
                    if (dt1.Columns.Contains("SecondSectionId"))
                    {
                        SectionId = Convert.ToInt32(dt1.Rows[0]["SecondSectionId"]);
                        ViewData["SecondSectionId"] = SectionId;
                    }

                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }

                    if (dt1.Columns.Contains("SecondSectionId"))
                    {
                        section = Convert.ToInt16(dt1.Rows[0]["SecondSectionId"]);
                    }
                    if (dt1.Columns.Contains("SecondModuleId"))
                    {
                        Module = Convert.ToInt16(dt1.Rows[0]["SecondModuleId"]);
                    }
                    if (dt1.Columns.Contains("SecondStationId"))
                    {
                        Station = Convert.ToInt16(dt1.Rows[0]["SecondStationId"]);
                    }
                    if (dt1.Columns.Contains("SecondCategoryId"))
                    {
                        Category = Convert.ToInt16(dt1.Rows[0]["SecondCategoryId"]);
                    }

                                        
                }


            }
            if ((int)Session["SecondSectionId"] != 0)
            {
                DataTable dt2 = _objTemEmp.GetDLEmpMultiskillDetailsByIdNo(Session["ID"].ToString());
                if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (IdNo != null && ((int)Session["SecondSectionId"] != 0))))
                {

                    if (dt2.Columns.Contains("SecondSectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SecondSectionId"]);
                        Session["SecondSectionId"] = SectionId;
                        ViewData["SecondSectionId"] = SectionId;
                    }

                    if (dt2.Columns.Contains("EmpName"))
                    {
                        empName = dt2.Rows[0]["EmpName"].ToString();
                    }

                    if (dt2.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt2.Rows[0]["IdNo"].ToString();
                    }
                    if (dt2.Columns.Contains("SecondSectionId"))
                    {
                        section = Convert.ToInt16(dt2.Rows[0]["SecondSectionId"]);
                    }
                    if (dt2.Columns.Contains("SecondModuleId"))
                    {
                        Module = Convert.ToInt16(dt2.Rows[0]["SecondModuleId"]);
                    }
                    if (dt2.Columns.Contains("SecondStationId"))
                    {
                        Station = Convert.ToInt16(dt2.Rows[0]["SecondStationId"]);
                    }
                    if (dt2.Columns.Contains("SecondCategoryId"))
                    {
                        Category = Convert.ToInt16(dt2.Rows[0]["SecondCategoryId"]);
                    }
                }
            }


            //if (Session["ID"] != null && !string.IsNullOrEmpty(Session["ID"].ToString()))
            //{
            // DataTable dtM = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
            //}

            //else
            //{
            // DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

            // if (dt.Rows.Count > 0)
            // {
            // if (dt.Columns.Contains("ZoneId"))
            // {
            // zoneId = Convert.ToInt32(dt.Rows[0]["ZoneId"]);
            // }

            // if (dt.Columns.Contains("EmpName"))
            // {
            // empName = dt.Rows[0]["EmpName"].ToString();
            // }

            // if (dt.Columns.Contains("IdNo"))
            // {
            // empIdNo = dt.Rows[0]["IdNo"].ToString();
            // }
            // }
            // ViewBag.ZoneId = zoneId;


            //}

            //string id = Session["IdNo"].ToString();

            // DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(id);
            CheckListExamResultModelView model = new CheckListExamResultModelView();

            model.dtexam = new DataTable();
            if (!string.IsNullOrEmpty(empName) && !string.IsNullOrEmpty(empIdNo))
            {
                model.EmpName = empName;
                model.WrittenBy = empIdNo;
                model.ExamId = ExamIdd;
            }

            if (section != 0 && Module != 0 && Category != 0 && Station != 0)
            {
                model.SectionId = section;
                model.ModuleId = Module;
                model.CategoryId = Category;
                model.StationId = Station;

            }
            if (section == 0 && Module == 0 && Category == 0 && Station == 0)
            {
                //var model1 = new CheckListExamResultModelView // whatever your VM is called
                //{
                model.Exams = _objTemEmp.GetExamsForBasic();
                model.ExamId = ExamIdd; // <-- copy the parameter into the model
                //};

                model.Exams = _objTemEmp.GetExamsForBasic();
                //model.ExamId = ExamIdd;
            }
            else
            {
                model.Exams = _objTemEmp.GetExam();
            }

            //model.Exams = _objTemEmp.GetExam();
            model.Sections = _objAssetDAL.GetSections();
            model.Stations = _objTemEmp.GetTeamStations();
            model.Moduless = _objTemEmp.GetTeamModules();
            model.Categorys = _objTemEmp.GetTeamCategory();
            Session["Exams"] = model.Exams;
            Session["Sections"] = model.Sections;
            Session["Stations"] = model.Stations;
            //Session["Stages"] = model.Stages;
            Session["Moduless"] = model.Moduless;
            Session["Categorys"] = model.Categorys;
            //model.Stages = _objTemEmp.GetStages();
            Session["Stages"] = model.Stages;

            return View(model);
        }

        [HttpPost]
        public ActionResult MutliskillCheckListExam(CheckListExamResultModelView model, string Command)
        {
            if (!ModelState.IsValid)
                return View(model);


            model.Exams = (List<Exam>)Session["Exams"];

            model.Categorys = (List<Category>)Session["Categorys"];
            model.Sections = (List<Section>)Session["Sections"];
            model.Stations = (List<Station>)Session["Stations"];
            model.Moduless = (List<Module>)Session["Moduless"];
            string Id = string.Empty;
            int SectionId;
            string empName = string.Empty;
            string empIdNo = string.Empty;
            int section = 0;
            int Module = 0;
            int Stage = 0;
            int Category = 0;

            if (Session["IdNo"] != null)
            {
                if ((int)Session["SecondSectionId"] == 0)
                {
                    Id = Session["IdNo"].ToString();
                    Session["ID"] = Id.ToString();
                }

                ViewData["SecondSectionId"] = 0;
                DataTable dt2 = _objTemEmp.GetDLEmpMultiskillDetailsByIdNo(Session["ID"].ToString());
                if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (Id != null && ((int)Session["SecondSectionId"] != 0))))
                {

                    if (dt2.Columns.Contains("SecondSectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SecondSectionId"]);
                        Session["SecondSectionId"] = SectionId;
                        ViewData["SecondSectionId"] = SectionId;
                    }

                    if (dt2.Columns.Contains("EmpName"))
                    {
                        empName = dt2.Rows[0]["EmpName"].ToString();
                    }

                    if (dt2.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt2.Rows[0]["IdNo"].ToString();
                    }
                    if (dt2.Columns.Contains("SecondSectionId"))
                    {
                        section = Convert.ToInt16(dt2.Rows[0]["SecondSectionId"]);
                    }
                    if (dt2.Columns.Contains("SecondModuleId"))
                    {
                        Module = Convert.ToInt16(dt2.Rows[0]["SecondModuleId"]);
                    }
                    //if (dt2.Columns.Contains("Stage1"))
                    //{
                    //    Stage = Convert.ToInt16(dt2.Rows[0]["Stage1"]);
                    //}
                    if (dt2.Columns.Contains("SecondStationId"))
                    {
                        Category = Convert.ToInt16(dt2.Rows[0]["SecondStationId"]);
                    }
                }
                
            }
            else
            {
                SectionId = 0;
                Id = Session["ID"].ToString();
                DataTable dt2 = _objTemEmp.GetDLEmpMultiskillDetailsByIdNo(Id);
                if (dt2.Rows.Count > 0)
                {
                    if (dt2.Columns.Contains("SecondSectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SecondSectionId"]);
                        Session["SecondSectionId"] = SectionId;
                    }

                }

                ViewData["SecondSectionId"] = SectionId;
            }







            

            DataSet ds = _objTemEmp.HasEmployeeAttemptedExams(model.ExamId, model.ImageExamId, model.WrittenBy);

            if (ds.Tables[1].Rows.Count == 0)
            {
                model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
                return View(model);
            }

            else if (ds.Tables[1].Rows[0]["Status"].ToString() == "FAIL")
            {
                if ((Convert.ToInt16(ds.Tables[0].Rows[0][3]) <= 3) && (model.WrittenBy != null))
                {
                    ModelState.AddModelError("ERROR", "You are attempting this Exam" + ds.Tables[0].Rows[0][0]);
                    model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);

                    return View(model);
                }
                else
                {
                    ModelState.AddModelError("ERROR", "You have Completed attempted this exam more than 3 times..");
                    model.dtexam = new DataTable();
                    return View(model);
                }
            }
            else
            {
                ModelState.AddModelError("ERROR", "You have already attempted this exam..");
                model.dtexam = new DataTable();
                return View(model);
            }

            


            
        }

        [HttpPost]
        public ActionResult SaveMutliskillCheckListExam(CheckListExamResultModelView viewModel)
        {
            DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            dtExamCheckList.Columns.Add("Id");
            dtExamCheckList.Columns.Add("ChoiceId");
            dtExamCheckList.Columns.Add("Valuee");



            // TempData["WrittenBy"] = model.WrittenBy;


            try
            {
                // HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in viewModel.CheckListExamResults)
                {
                    dtExamCheckList.Rows.Add(Uid, row.ChoiceId, row.Valuee);
                    Uid++;

                }

                int i = _objTemEmp.InsertBulkMultiSkillExamCheckList(dtExamCheckList, Session["EmpNumber"].ToString(), viewModel.WrittenBy, viewModel.EmpName, viewModel.SectionId, viewModel.ModuleId, viewModel.StationId, viewModel.CategoryId);

                string Id = Session["IdNo"].ToString();
                Session["ID"] = Id;
                Session["SecondSectionId"] = 1;
                //DataTable dt = _objTemEmp.RptExamResultsForEmployee(viewModel.WrittenBy);

                if (i > 0)
                {
                    //if (Convert.ToInt16(dt.Rows[0][6]) == 7)
                    //{
                    //    objmail.NotificationEmail(dt.Rows[0]["WrittenBy"].ToString(), dt.Rows[0]["EmpName"].ToString(), dt.Rows[0]["OverAllMarks"].ToString(), dt.Rows[0]["Average"].ToString(), dt.Rows[0]["Status"].ToString(), dt.Rows[0]["Email"].ToString());
                    //}


                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";


                    CheckListExamResultModelView model1 = new CheckListExamResultModelView();

                    return RedirectToAction("MutliskillCheckListExam", new CheckListExamResultModelView());
                    // return Json("Success",JsonRequestBehavior.AllowGet);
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



            viewModel.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(viewModel.ExamId);

            viewModel.Exams = (List<Exam>)Session["Exams"];

            viewModel.Sections = (List<Section>)Session["Sections"];
            viewModel.Stations = (List<Station>)Session["Stations"];
            viewModel.Moduless = (List<Module>)Session["Moduless"];
            viewModel.Categorys = (List<Category>)Session["Categorys"];
            return RedirectToAction("MutliskillCheckListExam", viewModel);



        }
        //

        [HttpGet]
        public ActionResult MutliskillCheckListExam2(string IdNo, int ExamIdd)
        {
            int SectionId;
            string empName = string.Empty;
            string empIdNo = string.Empty;
            int section = 0;
            int Module = 0;
            int Station = 0;
            int Category = 0;
            Session["IdNo"] = IdNo;
            if (Session["IdNo"] != null)
            {
                Session["ThirdSectionId"] = 0;
            }
            else
            {
                Session["ThirdSectionId"] = 1;
            }

            if ((int)Session["ThirdSectionId"] == 0)
            {
                DataTable dt1 = _objTemEmp.GetDLEmpMultiskillDetailsByIdNo(IdNo);

                if (dt1.Rows.Count > 0)
                {
                    if (dt1.Columns.Contains("ThirdSectionId"))
                    {
                        SectionId = Convert.ToInt32(dt1.Rows[0]["ThirdSectionId"]);
                        ViewData["ThirdSectionId"] = SectionId;
                    }

                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }

                    if (dt1.Columns.Contains("ThirdSectionId"))
                    {
                        section = Convert.ToInt16(dt1.Rows[0]["ThirdSectionId"]);
                    }
                    if (dt1.Columns.Contains("ThirdModuleId"))
                    {
                        Module = Convert.ToInt16(dt1.Rows[0]["ThirdModuleId"]);
                    }
                    if (dt1.Columns.Contains("ThirdStationId"))
                    {
                        Station = Convert.ToInt16(dt1.Rows[0]["ThirdStationId"]);
                    }
                    if (dt1.Columns.Contains("ThirdCategoryId"))
                    {
                        Category = Convert.ToInt16(dt1.Rows[0]["ThirdCategoryId"]);
                    }
                }
            }

            if ((int)Session["ThirdSectionId"] != 0)
            {
                DataTable dt2 = _objTemEmp.GetDLEmpMultiskillDetailsByIdNo(Session["ID"].ToString());
                if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (IdNo != null && ((int)Session["ThirdSectionId"] != 0))))
                {
                    if (dt2.Columns.Contains("ThirdSectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["ThirdSectionId"]);
                        Session["ThirdSectionId"] = SectionId;
                        ViewData["ThirdSectionId"] = SectionId;
                    }

                    if (dt2.Columns.Contains("EmpName"))
                    {
                        empName = dt2.Rows[0]["EmpName"].ToString();
                    }

                    if (dt2.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt2.Rows[0]["IdNo"].ToString();
                    }
                    if (dt2.Columns.Contains("ThirdSectionId"))
                    {
                        section = Convert.ToInt16(dt2.Rows[0]["ThirdSectionId"]);
                    }
                    if (dt2.Columns.Contains("ThirdModuleId"))
                    {
                        Module = Convert.ToInt16(dt2.Rows[0]["ThirdModuleId"]);
                    }
                    if (dt2.Columns.Contains("ThirdStationId"))
                    {
                        Station = Convert.ToInt16(dt2.Rows[0]["ThirdStationId"]);
                    }
                    if (dt2.Columns.Contains("ThirdCategoryId"))
                    {
                        Category = Convert.ToInt16(dt2.Rows[0]["ThirdCategoryId"]);
                    }
                }
            }

            CheckListExamResultModelView model = new CheckListExamResultModelView();
            model.dtexam = new DataTable();

            if (!string.IsNullOrEmpty(empName) && !string.IsNullOrEmpty(empIdNo))
            {
                model.EmpName = empName;
                model.WrittenBy = empIdNo;
                model.ExamId = ExamIdd;
            }

            if (section != 0 && Module != 0 && Category != 0 && Station != 0)
            {
                model.SectionId = section;
                model.ModuleId = Module;
                model.CategoryId = Category;
                model.StationId = Station;
            }

            if (section == 0 && Module == 0 && Category == 0 && Station == 0)
            {
                model.Exams = _objTemEmp.GetExamsForBasic();
                model.ExamId = ExamIdd;
            }
            else
            {
                model.Exams = _objTemEmp.GetExam();
            }

            model.Sections = _objAssetDAL.GetSections();
            model.Stations = _objTemEmp.GetTeamStations();
            model.Moduless = _objTemEmp.GetTeamModules();
            model.Categorys = _objTemEmp.GetTeamCategory();

            Session["Exams"] = model.Exams;
            Session["Sections"] = model.Sections;
            Session["Stations"] = model.Stations;
            Session["Moduless"] = model.Moduless;
            Session["Categorys"] = model.Categorys;
            Session["Stages"] = model.Stages;

            return View(model);
        }


        [HttpPost]
        public ActionResult MutliskillCheckListExam2(CheckListExamResultModelView model, string Command)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Exams = (List<Exam>)Session["Exams"];
            model.Categorys = (List<Category>)Session["Categorys"];
            model.Sections = (List<Section>)Session["Sections"];
            model.Stations = (List<Station>)Session["Stations"];
            model.Moduless = (List<Module>)Session["Moduless"];

            string Id = string.Empty;
            int SectionId;
            string empName = string.Empty;
            string empIdNo = string.Empty;
            int section = 0;
            int Module = 0;
            int Stage = 0;
            int Category = 0;

            if (Session["IdNo"] != null)
            {
                if ((int)Session["ThirdSectionId"] == 0)
                {
                    Id = Session["IdNo"].ToString();
                    Session["ID"] = Id.ToString();
                }

                ViewData["ThirdSectionId"] = 0;
                DataTable dt2 = _objTemEmp.GetDLEmpMultiskillDetailsByIdNo(Session["ID"].ToString());
                if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (Id != null && ((int)Session["ThirdSectionId"] != 0))))
                {
                    if (dt2.Columns.Contains("ThirdSectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["ThirdSectionId"]);
                        Session["ThirdSectionId"] = SectionId;
                        ViewData["ThirdSectionId"] = SectionId;
                    }

                    if (dt2.Columns.Contains("EmpName"))
                    {
                        empName = dt2.Rows[0]["EmpName"].ToString();
                    }

                    if (dt2.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt2.Rows[0]["IdNo"].ToString();
                    }
                    if (dt2.Columns.Contains("ThirdSectionId"))
                    {
                        section = Convert.ToInt16(dt2.Rows[0]["ThirdSectionId"]);
                    }
                    if (dt2.Columns.Contains("ThirdModuleId"))
                    {
                        Module = Convert.ToInt16(dt2.Rows[0]["ThirdModuleId"]);
                    }
                    // if (dt2.Columns.Contains("Stage1"))
                    // {
                    //     Stage = Convert.ToInt16(dt2.Rows[0]["Stage1"]);
                    // }
                    if (dt2.Columns.Contains("ThirdStationId"))
                    {
                        Category = Convert.ToInt16(dt2.Rows[0]["ThirdStationId"]);
                    }
                }
            }
            else
            {
                SectionId = 0;
                Id = Session["ID"].ToString();
                DataTable dt2 = _objTemEmp.GetDLEmpMultiskillDetailsByIdNo(Id);
                if (dt2.Rows.Count > 0)
                {
                    if (dt2.Columns.Contains("ThirdSectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["ThirdSectionId"]);
                        Session["ThirdSectionId"] = SectionId;
                    }
                }

                ViewData["ThirdSectionId"] = SectionId;
            }

            DataSet ds = _objTemEmp.HasEmployeeAttemptedExams(model.ExamId, model.ImageExamId, model.WrittenBy);

            if (ds.Tables[1].Rows.Count == 0)
            {
                model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
                return View(model);
            }
            else if (ds.Tables[1].Rows[0]["Status"].ToString() == "FAIL")
            {
                if ((Convert.ToInt16(ds.Tables[0].Rows[0][3]) <= 3) && (model.WrittenBy != null))
                {
                    ModelState.AddModelError("ERROR", "You are attempting this Exam " + ds.Tables[0].Rows[0][0]);
                    model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
                    return View(model);
                }
                else
                {
                    ModelState.AddModelError("ERROR", "You have completed this exam more than 3 times.");
                    model.dtexam = new DataTable();
                    return View(model);
                }
            }
            else
            {
                ModelState.AddModelError("ERROR", "You have already attempted this exam.");
                model.dtexam = new DataTable();
                return View(model);
            }
        }



        public ActionResult SaveMutliskillCheckListExam2(CheckListExamResultModelView viewModel)
        {
            DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            dtExamCheckList.Columns.Add("Id");
            dtExamCheckList.Columns.Add("ChoiceId");
            dtExamCheckList.Columns.Add("Valuee");

            try
            {
                int Uid = 1;

                foreach (var row in viewModel.CheckListExamResults)
                {
                    dtExamCheckList.Rows.Add(Uid, row.ChoiceId, row.Valuee);
                    Uid++;
                }

                int i = _objTemEmp.InsertBulkMultiSkillExamCheckList(
                    dtExamCheckList,
                    Session["EmpNumber"].ToString(),
                    viewModel.WrittenBy,
                    viewModel.EmpName,
                    viewModel.SectionId,
                    viewModel.ModuleId,
                    viewModel.StationId,
                    viewModel.CategoryId
                );

                string Id = Session["IdNo"].ToString();
                Session["ID"] = Id;
                Session["ThirdSectionId"] = 1;

                if (i > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";

                    return RedirectToAction("MutliskillCheckListExam", new CheckListExamResultModelView());
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Already Existed !!!");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("ERROR", ex.Message);
            }

            viewModel.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(viewModel.ExamId);

            viewModel.Exams = (List<Exam>)Session["Exams"];
            viewModel.Sections = (List<Section>)Session["Sections"];
            viewModel.Stations = (List<Station>)Session["Stations"];
            viewModel.Moduless = (List<Module>)Session["Moduless"];
            viewModel.Categorys = (List<Category>)Session["Categorys"];

            return RedirectToAction("MutliskillCheckListExam", viewModel);
        }


        public JsonResult GetDLReportRows(int? id)
        {
            if (id == null)
                return Json(Enumerable.Empty<object>(), JsonRequestBehavior.AllowGet);

            var table = _objTemEmp.GetDLEmpDetailsForMultiSkill(id.Value);

            var rows = table.AsEnumerable()        // LINQ‑to‑Objects, safe for .NET methods
                            .Select(r => new
                            {
                                EmployeeId = r.Field<int>("EmployeeId"),
                                ProjectName = r.Field<string>("ProjectName"),
                                LineName = r.Field<string>("LineName"),
                                DateOfJoin = r.Field<DateTime>("DateOfJoin")
                                                  .ToString("yyyy-MM-dd"),
                                TrainingDays = r.Field<int>("TrainingDays")
                            })
                            .ToList();

            return Json(rows, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        // public ActionResult CheckListAssessmentExam(string IdNo)
        public ActionResult CheckListMultiSkillAssessmentExam(string IdNo)
        {
            //string IdNo
            AsseessmentExamResultModelView model = new AsseessmentExamResultModelView();
            string empName = string.Empty;
            string empIdNo = string.Empty;

            Session["IdNo"] = IdNo;

            if (Session["IdNo"] != null)
            {
                DataTable dt1 = _objTemEmp.GetDLEmpMultiskillDetailsByIdNo(IdNo);
                if (dt1.Rows.Count > 0)
                {


                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }
                }

            }

            if (Session["ID"] != null)
            {
                DataTable dt1 = _objTemEmp.GetDLEmpMultiskillDetailsByIdNo(Session["ID"].ToString());
                if (dt1.Rows.Count > 0)
                {


                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }
                }
            }

            model.dtexam = new DataTable();

            if (!string.IsNullOrEmpty(empName) && !string.IsNullOrEmpty(empIdNo))
            {
                model.EmpName = empName;
                model.WrittenBy = empIdNo;
            }
            model.dtexam = new DataTable();
            model.Exams = _objTemEmp.GetMultiSkillAssessmentExams();
            model.Results = _objTemEmp.GetAssessmentResult();
            Session["Exams"] = model.Exams;
            Session["Results"] = model.Results;

            return View(model);
        }

        [HttpPost]
        public ActionResult CheckListMultiSkillAssessmentExam(AsseessmentExamResultModelView model, string Command)
        {
            model.dtexam = _objTemEmp.GetMultiSkillAssessmentSNo(model.ExamId);
            if (!ModelState.IsValid)
                return View(model);


            model.Exams = (List<Exam>)Session["Exams"];
            model.Results = (List<Resultt>)Session["Results"];

            string Id = string.Empty;

            string empName = string.Empty;
            string empIdNo = string.Empty;

            if (Session["IdNo"] != null)
            {

                Id = Session["IdNo"].ToString();
                Session["ID"] = Id.ToString();
            }
            else
            {
                Id = Session["ID"].ToString();
            }


            model.dtexam = _objTemEmp.GetMultiSkillAssessmentSNo(model.ExamId);


            return View(model);

        }

        [HttpPost]
        public ActionResult SaveCheckListMultiSkillAssessmentExam(AsseessmentExamResultModelView viewModel)
        {
            //DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            dtExamCheckList.Columns.Add("Id");
            dtExamCheckList.Columns.Add("SNoId");
            //dtExamCheckList.Columns.Add("ExamId");
            dtExamCheckList.Columns.Add("Result");



            // TempData["WrittenBy"] = model.WrittenBy;


            try
            {
                //  HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in viewModel.AsseessmentExamResults)
                {
                    dtExamCheckList.Rows.Add(Uid, row.SNoId, row.Result);
                    Uid++;

                }

                int i = _objTemEmp.InsertBulkMultiSkillAssessmentExamCheckList(dtExamCheckList, Session["EmpNumber"].ToString(), viewModel.WrittenBy, viewModel.EmpName);

                string Id = Session["IdNo"].ToString();
                Session["ID"] = Id;

                //DataTable dt = _objTemEmp.RptExamResultsForEmployee(viewModel.WrittenBy);

                if (i > 0)
                {
                    //if (Convert.ToInt16(dt.Rows[0][6]) == 7)
                    //{
                    //    objmail.NotificationEmail(dt.Rows[0]["WrittenBy"].ToString(), dt.Rows[0]["EmpName"].ToString(), dt.Rows[0]["OverAllMarks"].ToString(), dt.Rows[0]["Average"].ToString(), dt.Rows[0]["Status"].ToString(), dt.Rows[0]["Email"].ToString());
                    //}


                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";


                    //CheckListExamResultModelView model1 = new CheckListExamResultModelView();

                    return RedirectToAction("CheckListMultiSkillAssessmentExam", new CheckListExamResultModelView());
                    // return Json("Success",CheckListMultiSkillAssessmentExam.AllowGet);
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



            viewModel.dtexam = _objTemEmp.GetMultiSkillAssessmentSNo(viewModel.ExamId);

            viewModel.Exams = (List<Exam>)Session["Exams"];

            //viewModel.Sections = (List<Section>)Session["Sections"];
            //viewModel.Stages = (List<Stage>)Session["Stages"];
            //viewModel.Moduless = (List<Modules>)Session["Moduless"];
            //viewModel.Categorys = (List<Category>)Session["Categorys"];
            return RedirectToAction("CheckListMultiSkillAssessmentExam", viewModel);
        }


        [HttpGet]
        public ActionResult RetrainigCheckListExam(string IdNo, int ExamIdd)
        {
            int SectionId;
            string empName = string.Empty;
            string empIdNo = string.Empty;
            int section = 0;
            int Module = 0;
            int Station = 0;
            int Category = 0;
            Session["IdNo"] = IdNo;
            if (Session["IdNo"] != null)
            {
                Session["SectionId"] = 0;
            }
            else
            {
                Session["SectionId"] = 1;
            }

            //Session["ID"] = IdNo;
            //if(((!string.IsNullOrEmpty(Session["ID"] as string))))
            //{
            // IdNo = Session["ID"].ToString();
            //}

            if ((int)Session["SectionId"] == 0)
            {

                DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

                //DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

                if (dt1.Rows.Count > 0)
                {
                    if (dt1.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt1.Rows[0]["SectionId"]);
                        ViewData["SectionId"] = SectionId;
                    }

                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }

                    if (dt1.Columns.Contains("SectionId"))
                    {
                        section = Convert.ToInt16(dt1.Rows[0]["SectionId"]);
                    }
                    if (dt1.Columns.Contains("ModuleId"))
                    {
                        Module = Convert.ToInt16(dt1.Rows[0]["ModuleId"]);
                    }
                    if (dt1.Columns.Contains("StationId"))
                    {
                        Station = Convert.ToInt16(dt1.Rows[0]["StationId"]);
                    }
                    if (dt1.Columns.Contains("CategoryId"))
                    {
                        Category = Convert.ToInt16(dt1.Rows[0]["CategoryId"]);
                    }
                }


            }
            if ((int)Session["SectionId"] != 0)
            {
                DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
                if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (IdNo != null && ((int)Session["SectionId"] != 0))))
                {

                    if (dt2.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SectionId"]);
                        Session["SectionId"] = SectionId;
                        ViewData["SectionId"] = SectionId;
                    }

                    if (dt2.Columns.Contains("EmpName"))
                    {
                        empName = dt2.Rows[0]["EmpName"].ToString();
                    }

                    if (dt2.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt2.Rows[0]["IdNo"].ToString();
                    }
                    if (dt2.Columns.Contains("SectionId"))
                    {
                        section = Convert.ToInt16(dt2.Rows[0]["SectionId"]);
                    }
                    if (dt2.Columns.Contains("ModuleId"))
                    {
                        Module = Convert.ToInt16(dt2.Rows[0]["ModuleId"]);
                    }
                    if (dt2.Columns.Contains("StationId"))
                    {
                        Station = Convert.ToInt16(dt2.Rows[0]["StationId"]);
                    }
                    if (dt2.Columns.Contains("CategoryId"))
                    {
                        Category = Convert.ToInt16(dt2.Rows[0]["CategoryId"]);
                    }
                }
            }


            //if (Session["ID"] != null && !string.IsNullOrEmpty(Session["ID"].ToString()))
            //{
            // DataTable dtM = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
            //}

            //else
            //{
            // DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

            // if (dt.Rows.Count > 0)
            // {
            // if (dt.Columns.Contains("ZoneId"))
            // {
            // zoneId = Convert.ToInt32(dt.Rows[0]["ZoneId"]);
            // }

            // if (dt.Columns.Contains("EmpName"))
            // {
            // empName = dt.Rows[0]["EmpName"].ToString();
            // }

            // if (dt.Columns.Contains("IdNo"))
            // {
            // empIdNo = dt.Rows[0]["IdNo"].ToString();
            // }
            // }
            // ViewBag.ZoneId = zoneId;


            //}

            //string id = Session["IdNo"].ToString();

            // DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(id);
            CheckListExamResultModelView model = new CheckListExamResultModelView();

            model.dtexam = new DataTable();
            if (!string.IsNullOrEmpty(empName) && !string.IsNullOrEmpty(empIdNo))
            {
                model.EmpName = empName;
                model.WrittenBy = empIdNo;
                model.ExamId = ExamIdd;
            }

            if (section != 0 && Module != 0 && Category != 0 && Station != 0)
            {
                model.SectionId = section;
                model.ModuleId = Module;
                model.CategoryId = Category;
                model.StationId = Station;

            }
            if (section == 0 && Module == 0 && Category == 0 && Station == 0)
            {
                //var model1 = new CheckListExamResultModelView // whatever your VM is called
                //{
                model.Exams = _objTemEmp.GetExamsForBasic();
                model.ExamId = ExamIdd; // <-- copy the parameter into the model
                //};

                model.Exams = _objTemEmp.GetExamsForBasic();
                //model.ExamId = ExamIdd;
            }
            else
            {
                model.Exams = _objTemEmp.GetExam();
            }

            //model.Exams = _objTemEmp.GetExam();
            model.Sections = _objAssetDAL.GetSections();
            model.Stations = _objTemEmp.GetTeamStations();
            model.Moduless = _objTemEmp.GetTeamModules();
            model.Categorys = _objTemEmp.GetTeamCategory();
            Session["Exams"] = model.Exams;
            Session["Sections"] = model.Sections;
            Session["Stations"] = model.Stations;
            //Session["Stages"] = model.Stages;
            Session["Moduless"] = model.Moduless;
            Session["Categorys"] = model.Categorys;
            //model.Stages = _objTemEmp.GetStages();
            Session["Stages"] = model.Stages;

            return View(model);
        }


        [HttpPost]
        public ActionResult RetrainigCheckListExam(CheckListExamResultModelView model, string Command)
        {
            if (!ModelState.IsValid)
                return View(model);


            model.Exams = (List<Exam>)Session["Exams"];

            model.Categorys = (List<Category>)Session["Categorys"];
            model.Sections = (List<Section>)Session["Sections"];
            model.Stations = (List<Station>)Session["Stations"];
            model.Moduless = (List<Module>)Session["Moduless"];
            string Id = string.Empty;
            int SectionId;
            string empName = string.Empty;
            string empIdNo = string.Empty;
            int section = 0;
            int Module = 0;
            int Stage = 0;
            int Category = 0;

            if (Session["IdNo"] != null)
            {
                if ((int)Session["SectionId"] == 0)
                {
                    Id = Session["IdNo"].ToString();
                    Session["ID"] = Id.ToString();
                }

                ViewData["SectionId"] = 0;
                DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
                if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (Id != null && ((int)Session["SectionId"] != 0))))
                {

                    if (dt2.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SectionId"]);
                        Session["SectionId"] = SectionId;
                        ViewData["SectionId"] = SectionId;
                    }

                    if (dt2.Columns.Contains("EmpName"))
                    {
                        empName = dt2.Rows[0]["EmpName"].ToString();
                    }

                    if (dt2.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt2.Rows[0]["IdNo"].ToString();
                    }
                    if (dt2.Columns.Contains("SectionId"))
                    {
                        section = Convert.ToInt16(dt2.Rows[0]["SectionId"]);
                    }
                    if (dt2.Columns.Contains("ModuleId"))
                    {
                        Module = Convert.ToInt16(dt2.Rows[0]["ModuleId"]);
                    }
                    if (dt2.Columns.Contains("Stage1"))
                    {
                        Stage = Convert.ToInt16(dt2.Rows[0]["Stage1"]);
                    }
                    if (dt2.Columns.Contains("Station"))
                    {
                        Category = Convert.ToInt16(dt2.Rows[0]["Station"]);
                    }
                }
            }
            else
            {
                SectionId = 0;
                Id = Session["ID"].ToString();
                DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Id);
                if (dt2.Rows.Count > 0)
                {
                    if (dt2.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SectionId"]);
                        Session["SectionId"] = SectionId;
                    }

                }

                ViewData["SectionId"] = SectionId;
            }







            //int zoneId = 0;
            //string empName = string.Empty;
            //string empIdNo = string.Empty;
            //int section = 0;
            //int Module = 0;
            //int Stage = 0;
            //int Category = 0;

            //DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["IdNo"].ToString());
            //if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (Session["ID"] != null && !string.IsNullOrEmpty(Session["ID"].ToString()))))
            //{
            // ViewData["ZoneId"] = zoneId;
            // if (dt2.Columns.Contains("ZoneId"))
            // {
            // zoneId = Convert.ToInt32(dt2.Rows[0]["ZoneId"]);
            // }

            // if (dt2.Columns.Contains("EmpName"))
            // {
            // empName = dt2.Rows[0]["EmpName"].ToString();
            // }

            // if (dt2.Columns.Contains("IdNo"))
            // {
            // empIdNo = dt2.Rows[0]["IdNo"].ToString();
            // }
            // if (dt2.Columns.Contains("ZoneId"))
            // {
            // section = Convert.ToInt16(dt2.Rows[0]["ZoneId"]);
            // }
            // if (dt2.Columns.Contains("ModuleId"))
            // {
            // Module = Convert.ToInt16(dt2.Rows[0]["ModuleId"]);
            // }
            // if (dt2.Columns.Contains("Stage1"))
            // {
            // Stage = Convert.ToInt16(dt2.Rows[0]["Stage1"]);
            // }
            // if (dt2.Columns.Contains("Station"))
            // {
            // Category = Convert.ToInt16(dt2.Rows[0]["Station"]);
            // }
            //}

            DataSet ds = _objTemEmp.HasEmployeeAttemptedExams(model.ExamId, model.ImageExamId, model.WrittenBy);

            if (ds.Tables[1].Rows.Count == 0)
            {
                model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
                return View(model);
            }

            //else if (ds.Tables[1].Rows[0]["Status"].ToString() == "FAIL")
            //{
            if ((Convert.ToInt16(ds.Tables[0].Rows[0][3]) < 3) && (model.WrittenBy != null))
            {
                //ModelState.AddModelError("ERROR", "You are attempting this Exam" + ds.Tables[0].Rows[0][3]);
                int attemptNumber = Convert.ToInt32(ds.Tables[0].Rows[0][3]) + 1;
                ModelState.AddModelError("ERROR", "You are attempting this Exam Attempt: " + attemptNumber);
                model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);

                return View(model);
            }
            else
            {
                ModelState.AddModelError("ERROR", "You have Completed attempted this exam more than 3 times..");
                model.dtexam = new DataTable();
                return View(model);
            }
            //}
            //else
            //{
            // ModelState.AddModelError("ERROR", "You have already attempted this exam..");
            // model.dtexam = new DataTable();
            // return View(model);
            //}

            //if ((Convert.ToInt16(dt1.Rows[0][0]) == 1) && (model.WrittenBy != null))
            //{
            // TempData["mgs"] = "Sucess";
            // TempData["Alert"] = "Sucessfully Results Saved!!!";

            // model.dtexam = new DataTable();

            // return View(model);
            //}
            //else if (Convert.ToInt16(dt1.Rows[0][0]) == 1)
            //{
            // ModelState.AddModelError("ERROR", "You have already attempted this exam..");
            // model.dtexam = new DataTable();
            // return View(model);
            //}


            //else
            //{
            // model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);

            // return View(model);

            //}

            //if ((Convert.ToInt16(dt1.Rows[0][0]) == 1) && (TempData["WrittenBy"] != null))
            //{
            // TempData["mgs"] = "Sucess";
            // TempData["Alert"] = "Sucessfully Results Saved!!!";

            // model.dtexam = new DataTable();

            // return View(model);
            //}
            //else if ((Convert.ToInt16(dt1.Rows[0][0]) == 1) && Convert.ToInt16(dt1.Rows[0][5]) >= 85)
            //{
            // ModelState.AddModelError("ERROR", "You have already attempted this exam..");
            // model.dtexam = new DataTable();

            // return View(model);
            //}
            //else if ((Convert.ToInt16(dt1.Rows[0][3]) == 3) && (Convert.ToInt16(dt1.Rows[0][5]) < 85))
            //{
            // ModelState.AddModelError("ERROR", "Your Three Attempts completed,You Failed In This Examination Please Contact Quality Team..");
            // model.dtexam = new DataTable();
            // return View(model);
            //}
            //else
            //{
            // model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
            // return View(model);
            //}


            //return View(model);
        }


        [HttpPost]
        public ActionResult SaveRetrainigCheckListExam(CheckListExamResultModelView viewModel)
        {
            DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            dtExamCheckList.Columns.Add("Id");
            dtExamCheckList.Columns.Add("ChoiceId");
            dtExamCheckList.Columns.Add("Valuee");



            // TempData["WrittenBy"] = model.WrittenBy;


            try
            {
                // HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in viewModel.CheckListExamResults)
                {
                    dtExamCheckList.Rows.Add(Uid, row.ChoiceId, row.Valuee);
                    Uid++;

                }

                int i = _objTemEmp.InsertBulkExamCheckList(dtExamCheckList, Session["EmpNumber"].ToString(), viewModel.WrittenBy, viewModel.EmpName, viewModel.SectionId, viewModel.ModuleId, viewModel.StationId, viewModel.CategoryId);

                string Id = Session["IdNo"].ToString();
                Session["ID"] = Id;
                Session["SectionId"] = 1;
                DataTable dt = _objTemEmp.RptExamResultsForEmployee(viewModel.WrittenBy);

                if (dt.Rows.Count > 0)
                {
                    if (Convert.ToInt16(dt.Rows[0][6]) == 7)
                    {
                        objmail.NotificationEmail(dt.Rows[0]["WrittenBy"].ToString(), dt.Rows[0]["EmpName"].ToString(), dt.Rows[0]["OverAllMarks"].ToString(), dt.Rows[0]["Average"].ToString(), dt.Rows[0]["Status"].ToString(), dt.Rows[0]["Email"].ToString());
                    }


                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";


                    CheckListExamResultModelView model1 = new CheckListExamResultModelView();

                    return RedirectToAction("RetrainigCheckListExam", new CheckListExamResultModelView());
                    // return Json("Success",JsonRequestBehavior.AllowGet);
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



            viewModel.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(viewModel.ExamId);

            viewModel.Exams = (List<Exam>)Session["Exams"];

            viewModel.Sections = (List<Section>)Session["Sections"];
            viewModel.Stations = (List<Station>)Session["Stations"];
            viewModel.Moduless = (List<Module>)Session["Moduless"];
            viewModel.Categorys = (List<Category>)Session["Categorys"];
            return RedirectToAction("RetrainigCheckListExam", viewModel);



        }

        [HttpGet]
        public ActionResult RetrainingCheckListAssessmentExam(string IdNo)
        {
            //string IdNo
            AsseessmentExamResultModelView model = new AsseessmentExamResultModelView();
            string empName = string.Empty;
            string empIdNo = string.Empty;

            Session["IdNo"] = IdNo;

            if (Session["IdNo"] != null)
            {
                DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);
                if (dt1.Rows.Count > 0)
                {


                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }
                }

            }

            if (Session["ID"] != null)
            {
                DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
                if (dt1.Rows.Count > 0)
                {


                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }
                }
            }

            model.dtexam = new DataTable();

            if (!string.IsNullOrEmpty(empName) && !string.IsNullOrEmpty(empIdNo))
            {
                model.EmpName = empName;
                model.WrittenBy = empIdNo;
            }
            model.dtexam = new DataTable();
            model.Exams = _objTemEmp.GetAssessmentExams();
            model.Results = _objTemEmp.GetAssessmentResult();
            Session["Exams"] = model.Exams;
            Session["Results"] = model.Results;

            return View(model);
        }


        [HttpPost]
        public ActionResult RetrainingCheckListAssessmentExam(AsseessmentExamResultModelView model, string Command)
        {
            model.dtexam = _objTemEmp.GetAssessmentSNo(model.ExamId);
            if (!ModelState.IsValid)
                return View(model);


            model.Exams = (List<Exam>)Session["Exams"];
            model.Results = (List<Resultt>)Session["Results"];

            string Id = string.Empty;

            string empName = string.Empty;
            string empIdNo = string.Empty;

            if (Session["IdNo"] != null)
            {

                Id = Session["IdNo"].ToString();
                Session["ID"] = Id.ToString();
            }
            else
            {
                Id = Session["ID"].ToString();
            }




            DataSet ds = _objTemEmp.HasEmployeeAttemptedAssessmentARRExams(model.ExamId, 0, model.WrittenBy);

            //if (Convert.ToDecimal(ds.Tables[1].Rows[0]["SOPAssessmentMarks"]) >= 42.5m && !string.IsNullOrEmpty(model.WrittenBy))
            //{
            //    ModelState.AddModelError("ERROR", "You have already attempted the SOP Assessment exam.");
            //    model.dtexam = new DataTable();
            //    return View(model);
            //}

            //if (Convert.ToDecimal(ds.Tables[1].Rows[0]["WorkAssessmentMarks"]) >= 42.5m && !string.IsNullOrEmpty(model.WrittenBy))
            //{
            //    ModelState.AddModelError("ERROR", "You have already attempted the Work Assessment exam.");
            //    model.dtexam = new DataTable();
            //    return View(model);
            //}

            //if (Convert.ToDecimal(ds.Tables[1].Rows[0]["CycleAssessment"]) >= 42.5m && !string.IsNullOrEmpty(model.WrittenBy))
            //{
            //    ModelState.AddModelError("ERROR", "You have already attempted the Cycle Assessment exam.");
            //    model.dtexam = new DataTable();
            //    return View(model);
            //}


            //else if (ds.Tables[1].Rows[0]["Status"].ToString() == "FAIL")
            //{
            if ((Convert.ToInt16(ds.Tables[0].Rows[0][3]) < 3) && (model.WrittenBy != null))
            {
                //ModelState.AddModelError("ERROR", "You are attempting this Exam" + ds.Tables[0].Rows[0][3]);
                int attemptNumber = Convert.ToInt32(ds.Tables[0].Rows[0][3]) + 1;
                ModelState.AddModelError("ERROR", "You are attempting this Exam Attempt: " + attemptNumber);
                model.dtexam = _objTemEmp.GetAssessmentSNo(model.ExamId);
                return View(model);
            }

            //if (Convert.ToDecimal(ds.Tables[1].Rows[0]["SOPAssessmentMarks"]) >= 42.5m)
            //{
            //    ModelState.AddModelError("ERROR", "You have already completed the SOP Assessment exam.");
            //    model.dtexam = new DataTable();
            //    // return View(model);
            //}
            //else if (Convert.ToDecimal(ds.Tables[1].Rows[0]["WorkAssessmentMarks"]) >= 42.5m)
            //{
            //    ModelState.AddModelError("ERROR", "You have already completed the Work Quality exam.");
            //    model.dtexam = new DataTable();
            //    // return View(model);
            //}
            //else if (Convert.ToDecimal(ds.Tables[1].Rows[0]["CycleAssessment"]) >= 42.5m)
            //{
            //    ModelState.AddModelError("ERROR", "You have already completed the Cycle Time exam.");
            //    model.dtexam = new DataTable();
            //    // return View(model);
            //}
            
            else
            {
                ModelState.AddModelError("ERROR", "You have Completed attempted this exam more than 3 times..");
                model.dtexam = new DataTable();
                return View(model);
            }


            return View(model);

        }


        //[HttpPost]
        //public ActionResult SaveRetrainingCheckListAssessmentExam(AsseessmentExamResultModelView viewModel)
        //{
        //    //DataTable dtExamCheckList = new DataTable("CheckListExamResults");
        //    DataTable dtExamCheckList = new DataTable("CheckListExamResults");
        //    dtExamCheckList.Columns.Add("Id");
        //    dtExamCheckList.Columns.Add("SNoId");
        //    //dtExamCheckList.Columns.Add("ExamId");
        //    dtExamCheckList.Columns.Add("Result");



        //    // TempData["WrittenBy"] = model.WrittenBy;


        //    try
        //    {
        //        // HttpFileCollectionBase files = Request.Files;

        //        int Uid = 1;

        //        foreach (var row in viewModel.AsseessmentExamResults)
        //        {
        //            dtExamCheckList.Rows.Add(Uid, row.SNoId, row.Result);
        //            Uid++;

        //        }

        //        int i = _objTemEmp.InsertBulkAssessmentExamCheckList(dtExamCheckList, Session["EmpNumber"].ToString(), viewModel.WrittenBy, viewModel.EmpName);

        //        string Id = Session["IdNo"].ToString();
        //        Session["ID"] = Id;

        //        //DataTable dt = _objTemEmp.RptExamResultsForEmployee(viewModel.WrittenBy);

        //        if (i > 0)
        //        {
        //            //if (Convert.ToInt16(dt.Rows[0][6]) == 7)
        //            //{
        //            // objmail.NotificationEmail(dt.Rows[0]["WrittenBy"].ToString(), dt.Rows[0]["EmpName"].ToString(), dt.Rows[0]["OverAllMarks"].ToString(), dt.Rows[0]["Average"].ToString(), dt.Rows[0]["Status"].ToString(), dt.Rows[0]["Email"].ToString());
        //            //}


        //            TempData["mgs"] = "Sucess";
        //            TempData["Alert"] = "Sucessfully Results Saved!!!";


        //            //CheckListExamResultModelView model1 = new CheckListExamResultModelView();
        //            return RedirectToAction("RetrainigCheckListAssessmentExam", viewModel);
        //            //return RedirectToAction("RetrainigCheckListAssessmentExam", new CheckListExamResultModelView());
        //            // return Json("Success",JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            ModelState.AddModelError("ERROR", "Already Existed !!!");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ModelState.AddModelError("ERROR", ex.Message);
        //        //Log.Error("Error", ex);
        //    }



        //    viewModel.dtexam = _objTemEmp.GetAssessmentSNo(viewModel.ExamId);

        //    viewModel.Exams = (List<Exam>)Session["Exams"];

        //    //viewModel.Sections = (List<Section>)Session["Sections"];
        //    //viewModel.Stages = (List<Stage>)Session["Stages"];
        //    //viewModel.Moduless = (List<Modules>)Session["Moduless"];
        //    //viewModel.Categorys = (List<Category>)Session["Categorys"];
        //    return RedirectToAction("RetrainigCheckListAssessmentExam", viewModel);
        //}


        [HttpPost]
        public JsonResult SaveRetrainingCheckListAssessmentExam(AsseessmentExamResultModelView viewModel)
        {
            DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            dtExamCheckList.Columns.Add("Id");
            dtExamCheckList.Columns.Add("SNoId");
            dtExamCheckList.Columns.Add("Result");

            try
            {
                int Uid = 1;

                foreach (var row in viewModel.AsseessmentExamResults)
                {
                    dtExamCheckList.Rows.Add(Uid, row.SNoId, row.Result);
                    Uid++;
                }

                if (Session["EmpNumber"] == null)
                {
                    return Json(new { success = false, message = "Session expired. Please login again." });
                }

                int result = _objTemEmp.InsertBulkAssessmentExamCheckList(
                    dtExamCheckList,
                    Session["EmpNumber"].ToString(),
                    viewModel.WrittenBy,
                    viewModel.EmpName
                );

                if (result > 0)
                {
                    return Json(new { success = true, message = "✔️ Exam Details Saved Successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "❌ Exam already exists for this user." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "❌ Error: " + ex.Message });
            }
        }


        //Assessmnet For Refreshement

        [HttpGet]
        // public ActionResult CheckListAssessmentExam(string IdNo)
        public ActionResult CheckListAssessmentExamForRefreshment(string IdNo)
        {
            //string IdNo
            AsseessmentExamResultModelView model = new AsseessmentExamResultModelView();
            string empName = string.Empty;
            string empIdNo = string.Empty;

            Session["IdNo"] = IdNo;

            if (Session["IdNo"] != null)
            {
                DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);
                if (dt1.Rows.Count > 0)
                {


                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }
                }

            }

            if (Session["ID"] != null)
            {
                DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
                if (dt1.Rows.Count > 0)
                {


                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }
                }
            }

            model.dtexam = new DataTable();

            if (!string.IsNullOrEmpty(empName) && !string.IsNullOrEmpty(empIdNo))
            {
                model.EmpName = empName;
                model.WrittenBy = empIdNo;
            }
            model.dtexam = new DataTable();
            model.Exams = _objTemEmp.GetAssessmentExams();
            model.Results = _objTemEmp.GetAssessmentResult();
            Session["Exams"] = model.Exams;
            Session["Results"] = model.Results;

            return View(model);
        }

        [HttpPost]
        public ActionResult CheckListAssessmentExamForRefreshment(AsseessmentExamResultModelView model, string Command)
        {
            model.dtexam = _objTemEmp.GetAssessmentSNo(model.ExamId);
            if (!ModelState.IsValid)
                return View(model);


            model.Exams = (List<Exam>)Session["Exams"];
            model.Results = (List<Resultt>)Session["Results"];

            string Id = string.Empty;

            string empName = string.Empty;
            string empIdNo = string.Empty;

            if (Session["IdNo"] != null)
            {

                Id = Session["IdNo"].ToString();
                Session["ID"] = Id.ToString();
            }
            else
            {
                Id = Session["ID"].ToString();
            }


            model.dtexam = _objTemEmp.GetAssessmentSNo(model.ExamId);

            DataSet ds = _objTemEmp.HasEmployeeAttemptedAssessmentARRExams(model.ExamId, 0, model.WrittenBy);

            if ((Convert.ToInt16(ds.Tables[0].Rows[0][3]) < 3) && (model.WrittenBy != null))
            {
                //ModelState.AddModelError("ERROR", "You are attempting this Exam" + ds.Tables[0].Rows[0][3]);
                int attemptNumber = Convert.ToInt32(ds.Tables[0].Rows[0][3]) + 1;
                ModelState.AddModelError("ERROR", "You are attempting this Exam Attempt: " + attemptNumber);
                model.dtexam = _objTemEmp.GetAssessmentSNo(model.ExamId);
                return View(model);
            }
            else
            {
                ModelState.AddModelError("ERROR", "You have Completed attempted this exam more than 3 times..");
                model.dtexam = new DataTable();
                return View(model);
            }


            return View(model);

        }


        [HttpPost]
        public ActionResult SaveCheckListAssessmentExamForRefreshment(AsseessmentExamResultModelView viewModel)
        {
            //DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            dtExamCheckList.Columns.Add("Id");
            dtExamCheckList.Columns.Add("SNoId");
            //dtExamCheckList.Columns.Add("ExamId");
            dtExamCheckList.Columns.Add("Result");



            // TempData["WrittenBy"] = model.WrittenBy;


            try
            {
                //  HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in viewModel.AsseessmentExamResults)
                {
                    dtExamCheckList.Rows.Add(Uid, row.SNoId, row.Result);
                    Uid++;

                }

                int i = _objTemEmp.InsertBulkAssessmentExamCheckList(dtExamCheckList, Session["EmpNumber"].ToString(), viewModel.WrittenBy, viewModel.EmpName);

                string Id = Session["IdNo"].ToString();
                Session["ID"] = Id;

                //DataTable dt = _objTemEmp.RptExamResultsForEmployee(viewModel.WrittenBy);

                if (i > 0)
                {
                    //if (Convert.ToInt16(dt.Rows[0][6]) == 7)
                    //{
                    //    objmail.NotificationEmail(dt.Rows[0]["WrittenBy"].ToString(), dt.Rows[0]["EmpName"].ToString(), dt.Rows[0]["OverAllMarks"].ToString(), dt.Rows[0]["Average"].ToString(), dt.Rows[0]["Status"].ToString(), dt.Rows[0]["Email"].ToString());
                    //}


                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";


                    //CheckListExamResultModelView model1 = new CheckListExamResultModelView();

                    return RedirectToAction("CheckListAssessmentExamForRefreshment", new CheckListExamResultModelView());
                    // return Json("Success",JsonRequestBehavior.AllowGet);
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



            viewModel.dtexam = _objTemEmp.GetAssessmentSNo(viewModel.ExamId);

            viewModel.Exams = (List<Exam>)Session["Exams"];

            //viewModel.Sections = (List<Section>)Session["Sections"];
            //viewModel.Stages = (List<Stage>)Session["Stages"];
            //viewModel.Moduless = (List<Modules>)Session["Moduless"];
            //viewModel.Categorys = (List<Category>)Session["Categorys"];
            return RedirectToAction("CheckListAssessmentExamForRefreshment", viewModel);
        }


        [HttpGet]
        public ActionResult CheckListExamForRefreshment(string IdNo, int ExamIdd)
        {
            int SectionId;
            string empName = string.Empty;
            string empIdNo = string.Empty;
            int section = 0;
            int Module = 0;
            int Station = 0;
            int Category = 0;
            Session["IdNo"] = IdNo;
            if (Session["IdNo"] != null)
            {
                Session["SectionId"] = 0;
            }
            else
            {
                Session["SectionId"] = 1;
            }

            //Session["ID"] = IdNo;
            //if(((!string.IsNullOrEmpty(Session["ID"] as string))))
            //{
            //    IdNo = Session["ID"].ToString();
            //}

            if ((int)Session["SectionId"] == 0)
            {

                DataTable dt1 = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

                //DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

                if (dt1.Rows.Count > 0)
                {
                    if (dt1.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt1.Rows[0]["SectionId"]);
                        ViewData["SectionId"] = SectionId;
                    }

                    if (dt1.Columns.Contains("EmpName"))
                    {
                        empName = dt1.Rows[0]["EmpName"].ToString();
                    }

                    if (dt1.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt1.Rows[0]["IdNo"].ToString();
                    }

                    if (dt1.Columns.Contains("SectionId"))
                    {
                        section = Convert.ToInt16(dt1.Rows[0]["SectionId"]);
                    }
                    if (dt1.Columns.Contains("ModuleId"))
                    {
                        Module = Convert.ToInt16(dt1.Rows[0]["ModuleId"]);
                    }
                    if (dt1.Columns.Contains("StationId"))
                    {
                        Station = Convert.ToInt16(dt1.Rows[0]["StationId"]);
                    }
                    if (dt1.Columns.Contains("CategoryId"))
                    {
                        Category = Convert.ToInt16(dt1.Rows[0]["CategoryId"]);
                    }
                }


            }
            if ((int)Session["SectionId"] != 0)
            {
                DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
                if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (IdNo != null && ((int)Session["SectionId"] != 0))))
                {

                    if (dt2.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SectionId"]);
                        Session["SectionId"] = SectionId;
                        ViewData["SectionId"] = SectionId;
                    }

                    if (dt2.Columns.Contains("EmpName"))
                    {
                        empName = dt2.Rows[0]["EmpName"].ToString();
                    }

                    if (dt2.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt2.Rows[0]["IdNo"].ToString();
                    }
                    if (dt2.Columns.Contains("SectionId"))
                    {
                        section = Convert.ToInt16(dt2.Rows[0]["SectionId"]);
                    }
                    if (dt2.Columns.Contains("ModuleId"))
                    {
                        Module = Convert.ToInt16(dt2.Rows[0]["ModuleId"]);
                    }
                    if (dt2.Columns.Contains("StationId"))
                    {
                        Station = Convert.ToInt16(dt2.Rows[0]["StationId"]);
                    }
                    if (dt2.Columns.Contains("CategoryId"))
                    {
                        Category = Convert.ToInt16(dt2.Rows[0]["CategoryId"]);
                    }
                }
            }


            //if (Session["ID"] != null && !string.IsNullOrEmpty(Session["ID"].ToString()))
            //{
            //    DataTable dtM = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
            //}

            //else
            //{
            //    DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(IdNo);

            //    if (dt.Rows.Count > 0)
            //    {
            //        if (dt.Columns.Contains("ZoneId"))
            //        {
            //            zoneId = Convert.ToInt32(dt.Rows[0]["ZoneId"]);
            //        }

            //        if (dt.Columns.Contains("EmpName"))
            //        {
            //            empName = dt.Rows[0]["EmpName"].ToString();
            //        }

            //        if (dt.Columns.Contains("IdNo"))
            //        {
            //            empIdNo = dt.Rows[0]["IdNo"].ToString();
            //        }
            //    }
            //    ViewBag.ZoneId = zoneId;


            //}

            //string id = Session["IdNo"].ToString();

            //   DataTable dt = _objTemEmp.GetDLEmpDetailsByIdNo(id);
            CheckListExamResultModelView model = new CheckListExamResultModelView();

            model.dtexam = new DataTable();
            if (!string.IsNullOrEmpty(empName) && !string.IsNullOrEmpty(empIdNo))
            {
                model.EmpName = empName;
                model.WrittenBy = empIdNo;
                model.ExamId = ExamIdd;
            }

            if (section != 0 && Module != 0 && Category != 0 && Station != 0)
            {
                model.SectionId = section;
                model.ModuleId = Module;
                model.CategoryId = Category;
                model.StationId = Station;

            }
            if (section == 0 && Module == 0 && Category == 0 && Station == 0)
            {
                //var model1 = new CheckListExamResultModelView   // whatever your VM is called
                //{
                model.Exams = _objTemEmp.GetExamsForBasic();
                model.ExamId = ExamIdd;               // <-- copy the parameter into the model
                //};

                model.Exams = _objTemEmp.GetExamsForBasic();
                //model.ExamId = ExamIdd;
            }
            else
            {
                model.Exams = _objTemEmp.GetExam();
            }

            //model.Exams = _objTemEmp.GetExam();
            model.Sections = _objAssetDAL.GetSections();
            model.Stations = _objTemEmp.GetTeamStations();
            model.Moduless = _objTemEmp.GetTeamModules();
            model.Categorys = _objTemEmp.GetTeamCategory();
            Session["Exams"] = model.Exams;
            Session["Sections"] = model.Sections;
            Session["Stations"] = model.Stations;
            //Session["Stages"] = model.Stages;
            Session["Moduless"] = model.Moduless;
            Session["Categorys"] = model.Categorys;
            //model.Stages = _objTemEmp.GetStages();
            Session["Stages"] = model.Stages;

            return View(model);
        }

        [HttpPost]
        public ActionResult CheckListExamForRefreshment(CheckListExamResultModelView model, string Command)
        {
            if (!ModelState.IsValid)
                return View(model);


            model.Exams = (List<Exam>)Session["Exams"];

            model.Categorys = (List<Category>)Session["Categorys"];
            model.Sections = (List<Section>)Session["Sections"];
            model.Stations = (List<Station>)Session["Stations"];
            model.Moduless = (List<Module>)Session["Moduless"];
            string Id = string.Empty;
            int SectionId;
            string empName = string.Empty;
            string empIdNo = string.Empty;
            int section = 0;
            int Module = 0;
            int Stage = 0;
            int Category = 0;

            if (Session["IdNo"] != null)
            {
                if ((int)Session["SectionId"] == 0)
                {
                    Id = Session["IdNo"].ToString();
                    Session["ID"] = Id.ToString();
                }

                ViewData["SectionId"] = 0;
                DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["ID"].ToString());
                if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (Id != null && ((int)Session["SectionId"] != 0))))
                {

                    if (dt2.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SectionId"]);
                        Session["SectionId"] = SectionId;
                        ViewData["SectionId"] = SectionId;
                    }

                    if (dt2.Columns.Contains("EmpName"))
                    {
                        empName = dt2.Rows[0]["EmpName"].ToString();
                    }

                    if (dt2.Columns.Contains("IdNo"))
                    {
                        empIdNo = dt2.Rows[0]["IdNo"].ToString();
                    }
                    if (dt2.Columns.Contains("SectionId"))
                    {
                        section = Convert.ToInt16(dt2.Rows[0]["SectionId"]);
                    }
                    if (dt2.Columns.Contains("ModuleId"))
                    {
                        Module = Convert.ToInt16(dt2.Rows[0]["ModuleId"]);
                    }
                    if (dt2.Columns.Contains("Stage1"))
                    {
                        Stage = Convert.ToInt16(dt2.Rows[0]["Stage1"]);
                    }
                    if (dt2.Columns.Contains("Station"))
                    {
                        Category = Convert.ToInt16(dt2.Rows[0]["Station"]);
                    }
                }
            }
            else
            {
                SectionId = 0;
                Id = Session["ID"].ToString();
                DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Id);
                if (dt2.Rows.Count > 0)
                {
                    if (dt2.Columns.Contains("SectionId"))
                    {
                        SectionId = Convert.ToInt32(dt2.Rows[0]["SectionId"]);
                        Session["SectionId"] = SectionId;
                    }

                }

                ViewData["SectionId"] = SectionId;
            }







            //int zoneId = 0;
            //string empName = string.Empty;
            //string empIdNo = string.Empty;
            //int section = 0;
            //int Module = 0;
            //int Stage = 0;
            //int Category = 0;

            //DataTable dt2 = _objTemEmp.GetDLEmpDetailsByIdNo(Session["IdNo"].ToString());
            //if ((dt2.Rows.Count > 0) || ((dt2.Rows.Count > 0) && (Session["ID"] != null && !string.IsNullOrEmpty(Session["ID"].ToString()))))
            //{
            //    ViewData["ZoneId"] = zoneId;
            //    if (dt2.Columns.Contains("ZoneId"))
            //    {
            //        zoneId = Convert.ToInt32(dt2.Rows[0]["ZoneId"]);
            //    }

            //    if (dt2.Columns.Contains("EmpName"))
            //    {
            //        empName = dt2.Rows[0]["EmpName"].ToString();
            //    }

            //    if (dt2.Columns.Contains("IdNo"))
            //    {
            //        empIdNo = dt2.Rows[0]["IdNo"].ToString();
            //    }
            //    if (dt2.Columns.Contains("ZoneId"))
            //    {
            //        section = Convert.ToInt16(dt2.Rows[0]["ZoneId"]);
            //    }
            //    if (dt2.Columns.Contains("ModuleId"))
            //    {
            //        Module = Convert.ToInt16(dt2.Rows[0]["ModuleId"]);
            //    }
            //    if (dt2.Columns.Contains("Stage1"))
            //    {
            //        Stage = Convert.ToInt16(dt2.Rows[0]["Stage1"]);
            //    }
            //    if (dt2.Columns.Contains("Station"))
            //    {
            //        Category = Convert.ToInt16(dt2.Rows[0]["Station"]);
            //    }
            //}

            DataSet ds = _objTemEmp.HasEmployeeAttemptedExams(model.ExamId, model.ImageExamId, model.WrittenBy);

            if (ds.Tables[1].Rows.Count == 0)
            {
                model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
                return View(model);
            }

            //else if (ds.Tables[1].Rows[0]["Status"].ToString() == "FAIL")
            //{
            if ((Convert.ToInt16(ds.Tables[0].Rows[0][3]) < 3) && (model.WrittenBy != null))
            {
                //ModelState.AddModelError("ERROR", "You are attempting this Exam" + ds.Tables[0].Rows[0][3]);
                int attemptNumber = Convert.ToInt32(ds.Tables[0].Rows[0][3]) + 1;
                ModelState.AddModelError("ERROR", "You are attempting this Exam Attempt: " + attemptNumber);
                model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);

                return View(model);
            }
            else
            {
                ModelState.AddModelError("ERROR", "You have Completed attempted this exam more than 3 times..");
                model.dtexam = new DataTable();
                return View(model);
            }
            //}
            //else
            //{
            //    ModelState.AddModelError("ERROR", "You have already attempted this exam..");
            //    model.dtexam = new DataTable();
            //    return View(model);
            //}

            //if ((Convert.ToInt16(dt1.Rows[0][0]) == 1) && (model.WrittenBy != null))
            //{
            //    TempData["mgs"] = "Sucess";
            //    TempData["Alert"] = "Sucessfully Results Saved!!!";

            //    model.dtexam = new DataTable();

            //    return View(model);
            //}
            //else if (Convert.ToInt16(dt1.Rows[0][0]) == 1)
            //{
            //    ModelState.AddModelError("ERROR", "You have already attempted this exam..");
            //    model.dtexam = new DataTable();
            //    return View(model);
            //}


            //else
            //{
            //    model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);

            //    return View(model);

            //}

            //if ((Convert.ToInt16(dt1.Rows[0][0]) == 1) && (TempData["WrittenBy"] != null))
            //{
            //    TempData["mgs"] = "Sucess";
            //    TempData["Alert"] = "Sucessfully Results Saved!!!";

            //    model.dtexam = new DataTable();

            //    return View(model);
            //}
            //else if ((Convert.ToInt16(dt1.Rows[0][0]) == 1)  && Convert.ToInt16(dt1.Rows[0][5]) >= 85)
            //{
            //    ModelState.AddModelError("ERROR", "You have already attempted this exam..");
            //    model.dtexam = new DataTable();

            //    return View(model);
            //}
            //else if ((Convert.ToInt16(dt1.Rows[0][3]) == 3) && (Convert.ToInt16(dt1.Rows[0][5]) < 85))
            //{
            //    ModelState.AddModelError("ERROR", "Your Three Attempts completed,You Failed In This Examination  Please Contact Quality Team..");
            //    model.dtexam = new DataTable();
            //    return View(model);
            //}
            //else
            //{
            //    model.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(model.ExamId);
            //    return View(model);
            //}


            //return View(model);
        }

        [HttpPost]
        public ActionResult SaveCheckListExamForRefreshment(CheckListExamResultModelView viewModel)
        {
            DataTable dtExamCheckList = new DataTable("CheckListExamResults");
            dtExamCheckList.Columns.Add("Id");
            dtExamCheckList.Columns.Add("ChoiceId");
            dtExamCheckList.Columns.Add("Valuee");



            // TempData["WrittenBy"] = model.WrittenBy;


            try
            {
                //  HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in viewModel.CheckListExamResults)
                {
                    dtExamCheckList.Rows.Add(Uid, row.ChoiceId, row.Valuee);
                    Uid++;

                }

                int i = _objTemEmp.InsertBulkExamCheckList(dtExamCheckList, Session["EmpNumber"].ToString(), viewModel.WrittenBy, viewModel.EmpName, viewModel.SectionId, viewModel.ModuleId, viewModel.StationId, viewModel.CategoryId);

                string Id = Session["IdNo"].ToString();
                Session["ID"] = Id;
                Session["SectionId"] = 1;
                DataTable dt = _objTemEmp.RptExamResultsForEmployee(viewModel.WrittenBy);

                if (dt.Rows.Count > 0)
                {
                    if (Convert.ToInt16(dt.Rows[0][6]) == 7)
                    {
                        objmail.NotificationEmail(dt.Rows[0]["WrittenBy"].ToString(), dt.Rows[0]["EmpName"].ToString(), dt.Rows[0]["OverAllMarks"].ToString(), dt.Rows[0]["Average"].ToString(), dt.Rows[0]["Status"].ToString(), dt.Rows[0]["Email"].ToString());
                    }


                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Results Saved!!!";


                    CheckListExamResultModelView model1 = new CheckListExamResultModelView();

                    return RedirectToAction("CheckListExamForRefreshment", new CheckListExamResultModelView());
                    // return Json("Success",JsonRequestBehavior.AllowGet);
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



            viewModel.dtexam = _objTemEmp.GetExamAndQuestionAndAnswer(viewModel.ExamId);

            viewModel.Exams = (List<Exam>)Session["Exams"];

            viewModel.Sections = (List<Section>)Session["Sections"];
            viewModel.Stations = (List<Station>)Session["Stations"];
            viewModel.Moduless = (List<Module>)Session["Moduless"];
            viewModel.Categorys = (List<Category>)Session["Categorys"];
            return RedirectToAction("CheckListExamForRefreshment", viewModel);



        }




        [HttpGet]
        public ActionResult FACAQualityAuditChecklist()
        {
            ProdCheckListQualityAuditModelView model = new ProdCheckListQualityAuditModelView();
            model.dtChecklist = new DataTable(); // _checkResult.GetFormByProject(); 
            model.Lines = _objAsset.GetIPQCLine();
            Session["Lines"] = model.Lines;
            return View(model);
        }

        [HttpPost]
        public ActionResult FACAQualityAuditChecklist(ProdCheckListQualityAuditModelView model)
        {

            model.dtChecklist = _objTemEmp.MailParameterProdQualityAudit(model.LineId);

            model.Lines = (List<Line>)Session["Lines"];

            if (!ModelState.IsValid)
                return View(model);



            try
            {
                model.Lines = (List<Line>)Session["Lines"];
                model.dtChecklist = _objTemEmp.MailParameterProdQualityAudit(model.LineId);

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("ERROR", ex.Message);
            }


            
            return View(model);

        }

        [HttpPost]
        public ActionResult SaveFACAQualityAuditChecklist(ProdCheckListQualityAuditModelView model)
        {
            DataTable dtChecklist = new DataTable("ProdCheckListQualityAuditResults");
            dtChecklist.Columns.Add("Id");
            dtChecklist.Columns.Add("ResultId");
            dtChecklist.Columns.Add("Descrription");
            dtChecklist.Columns.Add("RootCause");
            dtChecklist.Columns.Add("CorrectiveAction");
            dtChecklist.Columns.Add("PreventiveAction");
            dtChecklist.Columns.Add("Image");
            try
            {
                //  HttpFileCollectionBase files = Request.Files;

                int Uid = 1;

                foreach (var row in model.ProdCheckListQualityAuditResults)
                {




                    dtChecklist.Rows.Add(Uid, row.ResultId, row.Descrription, row.RootCause, row.CorrectiveAction, row.PreventiveAction, row.Image);
                    Uid++;

                }

                //int i = _checkResult.InsertCheckListResult(dtChecklist,Session["EmpNumber"].ToString());

                int i = _objTemEmp.InsertBulkFACAProdQualityAuditCheckList(dtChecklist, Session["EmpNumber"].ToString());

                if (i > 0)
                {
                    //objmail.NotificationEmail("Rokeshkumar_D@foxlink.com");
                    objmailfaca.NotificationEmail("", "", "Thanuja_C@foxlink.com,R_Sathishkumar@foxlink.com,Ipqc1_Tpt@india", 0, "FACA");
                    //TempData["mgs"] = "Sucess";
                    //TempData["Alert"] = "Sucessfully Results Saved!!!";
                    return RedirectToAction("FACAQualityAuditChecklist");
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
            model.dtChecklist = _objTemEmp.MailParameterProdQualityAudit(model.LineId);

            model.Lines = (List<Line>)Session["Lines"];
            return View("FACAProdQualityAuditChecklist", model);
        }



        [HttpGet]
        public ActionResult QualityTodoTask()
        {
            QualityWorkFlowViewModel workFlowViewModel = new QualityWorkFlowViewModel();
            workFlowViewModel.EmployeeId = (string)Session["EmpNumber"];
            workFlowViewModel.WorkFlowList = _objTemEmp.GetTodo(workFlowViewModel.EmployeeId);
            return View(workFlowViewModel);
        }

        

        [HttpPost]
        public ActionResult Approve(List<QualityWorkFlowViewModel> viewModelsResult)
        {
            DataTable dtTaskListItem = new DataTable("TaskList");
            dtTaskListItem.Columns.Add("Id");
            dtTaskListItem.Columns.Add("Pid");
            dtTaskListItem.Columns.Add("FACAId");
            dtTaskListItem.Columns.Add("Applicant");
            dtTaskListItem.Columns.Add("TaskId");
            dtTaskListItem.Columns.Add("Reason");


            QualityWorkFlowViewModel obj = new QualityWorkFlowViewModel();

            try
            {
                int Uid = 1;
                string employeeId = Session["EmpNumber"].ToString();

                foreach (var item in viewModelsResult)
                {
                    dtTaskListItem.Rows.Add(Uid, item.Pid, item.FACAId, item.Applicant, item.TaskId, item.Reason);
                    Uid++;
                }

                DataTable dt = _objTemEmp.ApproveTask(dtTaskListItem);


                if (dt.Rows.Count > 0)
                {
                    //Mail mail = new Mail();



                    //if (dt.Rows[0][0].ToString() == "Final")
                    //{
                    //    Session["ResultId"] = viewModelsResult.Select(p => p.ResultId).FirstOrDefault();
                    //    mail.NotificationEmail("", Session["ResultId"].ToString(), "", 0, "Final", "");
                    //}
                    //else
                    //{
                    //    mail.NotificationEmail(dt.Rows[0]["ApproveId"].ToString(), dt.Rows[0]["Name"].ToString(), dt.Rows[0]["Email"].ToString(), Convert.ToInt32(dt.Rows[0]["Pid"]), "Approve", "");
                    //}


                    //  mail.NotificationEmail(dt.Rows[0]["ApproveId"].ToString(), dt.Rows[0]["Name"].ToString(), dt.Rows[0]["Email"].ToString(), Convert.ToInt32(dt.Rows[0]["Pid"]), "Approve", "");


                   // objmail4.NotificationEmail(dt.Rows[0]["Email"].ToString(), dt.Rows[0]["ApproveId"].ToString());
                    objmail4.NotificationEmail(dt.Rows[0]["Email"].ToString(), dt.Rows[0]["ApproveId"].ToString());
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully User Created!!!";

                    return RedirectToAction("QualityTodoTask");
                }
                else
                {
                    //ModelState.AddModelError("ERROR", "your leave is not apply some issue connect IT Administrator");
                    return RedirectToAction("QualityTodoTask");
                }
            }
            catch (Exception)
            {

                throw;

            }
            return RedirectToAction("QualityTodoTask");
        }

        public ActionResult Reject(List<QualityWorkFlowViewModel> viewModelsResult)
        {
            //if (viewModelsResult.All(v => v.ApprovedId != null))
            //{

            //    if (viewModelsResult.All(v => v.ApprovedId == "2062944"))
            //    {
                    
            //    }

            //    //else
            //    //{
            //    //    DataTable dtTaskListItem = new DataTable("TaskList");
            //    //    dtTaskListItem.Columns.Add("Id");
            //    //    dtTaskListItem.Columns.Add("Pid");
            //    //    dtTaskListItem.Columns.Add("FACAId");
            //    //    dtTaskListItem.Columns.Add("Applicant");
            //    //    dtTaskListItem.Columns.Add("ApprovedId");
            //    //    dtTaskListItem.Columns.Add("TaskId");
            //    //    dtTaskListItem.Columns.Add("Reason");
            //    //    try
            //    //    {
            //    //        int Uid = 1;
            //    //        string employeeId = Session["EmpNumber"].ToString();
            //    //        foreach (var item in viewModelsResult)
            //    //        {
            //    //            dtTaskListItem.Rows.Add(Uid, item.Pid, item.FACAId, item.Applicant, item.ApprovedId, item.TaskId, item.Reason);
            //    //            Uid++;
            //    //        }

            //    //        int Result = _objTemEmp.RejectApproval2(dtTaskListItem);
            //    //        if (Result > 0)
            //    //        {
            //    //            TempData["mgs"] = "Sucess";
            //    //            TempData["Alert"] = "Sucessfully User Created!!!";

            //    //            return RedirectToAction("QualityTodoTask");
            //    //        }
            //    //        else
            //    //        {
            //    //            ModelState.AddModelError("ERROR", "your leave is not apply some issue connect IT Administrator");
            //    //        }
            //    //    }
            //    //    catch (Exception)
            //    //    {

            //    //        throw;
            //    //    }

            //    //}

            //}
            DataTable dtTaskListItem1 = new DataTable("TaskList");
            dtTaskListItem1.Columns.Add("Id");
            dtTaskListItem1.Columns.Add("Pid");
            dtTaskListItem1.Columns.Add("FACAId");
            dtTaskListItem1.Columns.Add("Applicant");
            dtTaskListItem1.Columns.Add("TaskId");
            dtTaskListItem1.Columns.Add("Reason");
            try
            {
                int Uid = 1;
                string employeeId = Session["EmpNumber"].ToString();
                foreach (var item in viewModelsResult)
                {
                    dtTaskListItem1.Rows.Add(Uid, item.Pid, item.FACAId, item.Applicant, item.TaskId, item.Reason);
                    Uid++;
                }
                int Result = _objTemEmp.RejectApproval(dtTaskListItem1);
                if (Result > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully User Created!!!";

                    return RedirectToAction("QualityTodoTask");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "your leave is not apply some issue connect IT Administrator");
                }
            }
            catch (Exception)
            {

                throw;
            }


            return RedirectToAction("QualityTodoTask");
        }

        [HttpGet]
        public ActionResult QualityFinishedTask()
        {
            QualityWorkFlowViewModel workFlowViewModel = new QualityWorkFlowViewModel();
            workFlowViewModel.EmployeeId = (string)Session["EmpNumber"];
            workFlowViewModel.WorkFlowList = _objTemEmp.GetFinish(workFlowViewModel.EmployeeId);
            return View(workFlowViewModel);
        }

        public ActionResult QualityOverallFinishedTask()
        {
            QualityWorkFlowViewModel workFlowViewModel = new QualityWorkFlowViewModel();
            workFlowViewModel.EmployeeId = (string)Session["EmpNumber"];
            workFlowViewModel.WorkFlowList = _objTemEmp.GetQualityAuditOverallFinishTask();
            return View(workFlowViewModel);
        }


        [HttpPost]
        public ActionResult UploadDocument()
        {
            string dbrelativepath = string.Empty;
            string CheckedItempic = string.Empty;
            HttpFileCollectionBase files = Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFileBase file = files[i];
                string OriginalName = file.FileName;
                string targetfolder = Server.MapPath("~/Images/");
                string uniquename = DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(OriginalName);
                var path = Path.Combine(targetfolder, uniquename);

                file.SaveAs(path);
                dbrelativepath = Url.Content(Path.Combine("~/Images/", uniquename));

                //MemoryStream target = new MemoryStream();

                //file.InputStream.CopyTo( target );
                //byte[] data = target.ToArray();
                // CheckedItempic = Convert.ToBase64String( data );
                //CheckedItempic = "data:image/jpeg;base64," + CheckedItempic;

            }

            return Json(dbrelativepath, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult RptomsAttendanceReportShiftB()
        {
            LiveOPManagementModelView objmodel = new LiveOPManagementModelView();
            objmodel.Lines = _objAsset.GetOmsLine();
            Session["Lines"] = objmodel.Lines;

            objmodel.dtReports = new DataTable();
            return View(objmodel);
        }

        [HttpPost]
        public ActionResult RptomsAttendanceReportShiftB(LiveOPManagementModelView modelReport, int Line, string FromDate, string ToDate, string command)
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
                    modelReport.dtReports = _objTemEmp.GetomsAttedanceDashboardReportShiftB(modelReport.Line, modelReport.FromDate, modelReport.ToDate);
                    break;
            }
            if (command == "ALL")
            {
                modelReport.dtReports = _objTemEmp.GetomsAttendanceDailyReportPerEmployeeForDownloadShiftB(modelReport.Line, modelReport.FromDate, modelReport.ToDate);
                Session["Reports"] = modelReport.dtReports;
                return ExportToCsv(modelReport.dtReports, "OMSDashboardDataShiftB.csv");
            }
            return View("RptomsAttendanceReportShiftB", modelReport);
        }

        [HttpGet]
        public ActionResult RptomsAttendanceReportForEmployeeShiftB(string EmpId)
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
        public ActionResult RptomsAttendanceReportForEmployeeShiftB(LiveOPManagementModelView modelReport, string FromDate, string ToDate, string command)
        {
            //modelReport.Lines = (List<omsLine>)Session["Lines"];
            //modelReport.Stages = (List<Stage>)Session["Stage"];
            //modelReport.Stations = (List<Station>)Session["Station"];
            //modelReport.Statuss = (List<Status>)Session["Status"];

            modelReport.dtReports = _objTemEmp.GetomsAttedanceDashboardReportPerEmployeeShiftB(modelReport.EmpId, modelReport.FromDate, modelReport.ToDate);
            //return View(modelReport);




            return View(modelReport);
        }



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


        #region -->Get File Download
        [HttpGet]
        public FileResult Download(string Image)
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("~/" + Image));
            return File(fileBytes, "text/plain");
            // return File(Url.Content("~/" + fileName), "text/plain");
        }
        #endregion



}   
}
#endregion
