using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BusinessLoginLayer;
using AssetManagementSystem.Models;
using System.Data;
using AssetManagementSystem.Filters;
using System.Configuration;
using System.Net.Mail;
using System.Text;
using MailFactory;

namespace AssetManagementSystem.Controllers
{
    [AuthenticateUser]
    [CheckSessionOut]
   // [NoDirectAccess]
   
    public class WorkFlowController : Controller
    {
        WorkflowBLL _objWorkflow = new WorkflowBLL();
        Models.Mail objmail = new Models.Mail();
        //
        // GET: /WorkFlow/

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Todo()
        {
            WorkFlowViewModel model = new WorkFlowViewModel();
            string User =(string) Session["EmpNumber"];
            model.dtWork = _objWorkflow.GetTodo(User);
            return View(model);
        }
        public ActionResult Finish()
        {
            WorkFlowViewModel model = new WorkFlowViewModel();
            string User = (string)Session["EmpNumber"];
            model.dtWork = _objWorkflow.GetFinish(User);
            return View(model);
          
        }
        [HttpPost]

        public ActionResult Approve(List<WorkFlowViewModel> viewModelsResult)
        {
            DataTable dt = new DataTable(); 
            string User = (string)Session["EmpNumber"];
            foreach (var item in viewModelsResult)
            {
                dt = _objWorkflow.UpdateStatusTask(item.Pid, User,item.Query, "Approve");
                if( dt.Rows.Count > 0 )
                {

                    objmail.NotificationEmail(dt.Rows[0]["ApproveId"].ToString(), dt.Rows[0]["ApproveName"].ToString(), dt.Rows[0]["Email"].ToString(), Convert.ToInt32(dt.Rows[0]["PID"]), "Approve");
                }
            }
           if (dt.Rows.Count > 0)
           {
               TempData["mgs"] = "Sucess";
               TempData["Alert"] = "Sucessfully Approval !!!";

               return RedirectToAction("Todo");
           }
           else
           {
               ModelState.AddModelError("ERROR", "your leave is not apply some issue connect IT Administrator");
           }
            return RedirectToAction("Todo");
        }
        [HttpPost]

        public ActionResult Reject(List<WorkFlowViewModel> viewModelsResult)
        {
            DataTable dt = new DataTable();
            string User = (string)Session["EmpNumber"];
            foreach (var item in viewModelsResult)
            {
                dt = _objWorkflow.UpdateStatusTask(item.Pid, User, item.Query, "Reject");
                objmail.NotificationEmail(dt.Rows[0]["ApproveId"].ToString(), dt.Rows[0]["ApproveName"].ToString(), dt.Rows[0]["Mail"].ToString(), Convert.ToInt32(dt.Rows[0]["PID"]), "Approve");

            }
            if (dt.Rows.Count > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully Reject !!!";

                return RedirectToAction("Todo");
            }
            else
            {
                ModelState.AddModelError("ERROR", "your leave is not apply some issue connect IT Administrator");
            }
            return RedirectToAction("Todo");
        }
        #region -->Get Method for Flow  Task
        public ActionResult FlowTask(string id)
        {
            WorkFlowViewModel workFlowViewModel = new WorkFlowViewModel();
            workFlowViewModel.EmployeeId = 1;
            workFlowViewModel.dtWork = _objWorkflow.GetFlowTask(Convert.ToInt32(id), workFlowViewModel.EmployeeId);
            return PartialView("FlowTask", workFlowViewModel);
        }
        #endregion
        public ActionResult sendMail()
        {
            objmail.NotificationEmail("2063649", "Siva", "Sivakumar_p@foxlink.com", 11, "Approve");
            return View();
        }
        
     
    }
}
