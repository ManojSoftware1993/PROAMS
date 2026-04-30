using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BusinessLoginLayer;
using AssetManagementSystem.Filters;
using log4net;

namespace AssetManagementSystem.Controllers
{
    [AuthenticateUser]
    [CheckSessionOut]
    [NoDirectAccess]
   
    public class MasterSparePartController : Controller
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(MasterSparePartController));

        SparePartMasterBLL _objSparPart = new SparePartMasterBLL();
        
        //
        // GET: /MasterSparePart/
        
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult MaterialType(string MaterialTypeName)
        {
            try
            {

                int result = _objSparPart.InsertMaterialType(MaterialTypeName, Session["EmpNumber"].ToString());
                if(result>0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully MaterialType Created!!!";
                    
                }
            }
            catch (Exception ex)
            {
                
                 ModelState.AddModelError("ERROR", ex.Message);
            }
           
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult Machine(string MachineName)
        {
            try
            {
                int result = _objSparPart.InsertMachine(MachineName, Session["EmpNumber"].ToString());
                if (result > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully MaterialType Created!!!";
                    
                }
            }
            catch (Exception ex)
            {

                 ModelState.AddModelError("ERROR", ex.Message);
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult Critical(string critical)
        {
            try
            {
                int result = _objSparPart.InsertCritical(critical, Session["EmpNumber"].ToString());
                if (result > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully critical Created!!!";
                    
                }
            }
            catch (Exception ex)
            {

                 ModelState.AddModelError("ERROR", ex.Message);
            }

            return RedirectToAction("Index"); 
        }
        [HttpPost]
        public ActionResult Customize(string customize)
        {
            try
            {
                int result = _objSparPart.InsertCustomize(customize, Session["EmpNumber"].ToString());
                if (result > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Customize Created!!!";
                    
                }
            }
            catch (Exception ex)
            {

                 ModelState.AddModelError("ERROR", ex.Message);
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult Category(string category)
        {
            try
            {
                int result = _objSparPart.InsertCategory(category, Session["EmpNumber"].ToString());
                if (result > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Category Created!!!";
                    
                }
            }
            catch (Exception ex)
            {

                 ModelState.AddModelError("ERROR", ex.Message);
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult MasterBin(string binName)
        {
            try
            {
                int result = _objSparPart.InsertBin(binName, Session["EmpNumber"].ToString());
                if (result > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Bins Created!!!";
                    
                }
            }
            catch (Exception ex)
            {

                 ModelState.AddModelError("ERROR", ex.Message);
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult UOM(string uom)
        {
            try
            {
                int result = _objSparPart.InsertUom(uom, Session["EmpNumber"].ToString());
                if (result > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully MaterialType Created!!!";
                    
                }
            }
            catch (Exception ex)
            {

                 ModelState.AddModelError("ERROR", ex.Message);
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult Status(string status)
        {
            try
            {
                int result = _objSparPart.InsertSpareStatus(status, Session["EmpNumber"].ToString());
                if (result > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully status Created!!!";
                    
                }
            }
            catch (Exception ex)
            {

                ModelState.AddModelError("ERROR", ex.Message);
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult Module(string module)
        {
            try
            {
                int result = _objSparPart.InsertModule(module, Session["EmpNumber"].ToString());
                if (result > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully module Created!!!";
                    
                }
            }
            catch (Exception ex)
            {

                 ModelState.AddModelError("ERROR", ex.Message);
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult BulkUploadSpare()
        {
            return View();
        }

    }
}
