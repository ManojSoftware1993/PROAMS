using AssetManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BusinessLoginLayer;
using AssetManagementSystem.Models;
using DataObjectLayer;
using System.Data;
using AssetManagementSystem.Filters;

namespace AssetManagementSystem.Controllers
{
    [AuthenticateUser]
    [CheckSessionOut]
    [NoDirectAccess]
   
    public class SparePartController : Controller
    {
        SparePartMasterBLL _objSpareMaster = new SparePartMasterBLL();
        AssetBAL _objasset = new AssetBAL();
        SparePartBLL _objSpare = new SparePartBLL();
       [HttpGet]
       public ActionResult Create()
       {
           SparePartViewModel objspare = new Models.SparePartViewModel();
          
           objspare.Categories = _objSpareMaster.GetCategory();
           Session["Categories"] = objspare.Categories;
           objspare.Criticals = _objSpareMaster.GetCritical();
           Session["Criticals"] = objspare.Criticals;
           objspare.Customizes = _objSpareMaster.GetCustomize();
           Session["Customizes"] = objspare.Customizes;
           objspare.Lines = _objasset.GetLine();
           Session["Lines"] = objspare.Lines;
           objspare.Machines = _objSpareMaster.GetMachine();
           Session["Machines"] = objspare.Machines;
           objspare.MaterialTypes = _objSpareMaster.GetMaterialType();
           Session["MaterialTypes"] = objspare.MaterialTypes;
           objspare.Modules = _objSpareMaster.GetModule();
           Session["Modules"] = objspare.Modules;
           objspare.Uoms = _objSpareMaster.GetUom();
           Session["Uoms"] = objspare.Uoms;
           objspare.Statauss = _objSpareMaster.SpareStatus();
           Session["Status"] = objspare.Statauss;
           return View(objspare);
       }
       [HttpPost]
       public ActionResult Create(SparePartViewModel model)
       {
          
           model.Categories = (List<SpareCategory>)Session["Categories"];
           model.Criticals = (List<Critical>)Session["Criticals"];
           model.Customizes = (List<Customized>)Session["Customizes"];
           model.Lines = (List<Line>)Session["Lines"];
           model.Machines = (List<Machine>)Session["Machines"];
           model.MaterialTypes = (List<MaterialType>)Session["MaterialTypes"];
           model.Modules = (List<Module>)Session["Modules"];
           model.Uoms = (List<UOM>)Session["Uoms"];
           model.Statauss = (List<Status>)Session["Status"];
           try
           {
               if(ModelState.IsValid)
               {
                   SparePart objSpare = new SparePart();
                   objSpare.AlterPartNumber = model.AlterPartNumber;
                   objSpare.BinId = 0;
                   objSpare.CategoryId = model.CategoryId;
                   objSpare.CriticalId = model.CategoryId;
                   objSpare.CustomizedId = model.CustomizedId;
                   objSpare.FlkNumberAssign = model.FlkNumberAssign;
                   objSpare.FlkPartNumber = model.FlkPartNumber;
                   objSpare.LineId = model.LineId;
                   objSpare.MachineId = model.MachineId;
                   objSpare.MaterialTypeId = model.MaterialTypeId;
                   objSpare.ModuleId = model.ModuleId;
                   objSpare.PartDescription = model.PartDescription;
                   objSpare.PartId = model.PartId;
                   objSpare.PartNumber = model.PartNumber;
                   objSpare.Quantity = model.Quantity;
                   objSpare.Rate = model.Rate;
                   objSpare.StatusId = model.StatusId;
                   objSpare.UOMId = model.UOMId;
                   objSpare.CreatedBy = Session["EmpNumber"].ToString();

                   int result = _objSpare.InsertSpare(objSpare);
                   if( result > 0 )
                   {
                       TempData["mgs"] = "Sucess";
                       TempData["Alert"] = "Sucessfully  Created Spare Parts";
                       return RedirectToAction("Create");
                   }else
                   {
                       ModelState.AddModelError("ERROR", "Not Create Spare Part!!!!");
                   }
                   
               }
           }
           catch (Exception ex)
           {

               ModelState.AddModelError("ERROR",ex.Message);
           }
           return View(model);
       }
        [HttpGet]
        public ActionResult CreateGrn()
        {
            GRNViewModel model = new GRNViewModel();
            model.part = _objSpare.GetPart();
            Session["Parts"] = model.part;
            model.Bins = _objSpareMaster.GetBins();
            Session["Bins"] = model.Bins;
           return View(model);
        }
        [HttpPost]
        public ActionResult CreateGrn(GRNViewModel model)
        {
            model.Bins = (List<Bin>)Session["Bins"];
            model.part = (List<Parts>)Session["Parts"];
            try
            {
                if (ModelState.IsValid)
                {
                    Grn objgrn = new Grn();
                    objgrn.PartId = model.PartId;
                    objgrn.BinId = model.BinId;
                    objgrn.Description = model.Description;
                    objgrn.Invoice = model.Invoice;
                    objgrn.PoNumber = model.PoNumber;
                    objgrn.Quantity = model.Quantity;
                    objgrn.Remark = model.Remark;
                    objgrn.RecievedBy = Session["EmpNumber"].ToString();
                    int result = _objSpare.InsertInwardMaterial(objgrn);
                    if (result > 0)
                    {
                        TempData["mgs"] = "Sucess";
                        TempData["Alert"] = "Sucessfully  Inward the material";
                        return RedirectToAction("CreateGrn");
                    }
                    else
                    {
                        ModelState.AddModelError("ERROR", "Not Create Inward Material!!!!");
                    }
                }
            }
            catch (Exception ex)
            {

                ModelState.AddModelError("ERROR", ex.Message);
            }
           
            return View(model);
        }
        [HttpGet]
        public ActionResult AvailableStock()
        {
            PickingViewModal module = new PickingViewModal();
            module.PickingList = _objSpare.GetAvailableStock();
            module.Lines = _objasset.GetLine();
            Session["Line"] = module.Lines;
            return View(module);
        }
        [HttpPost]
        public ActionResult SavePickRequest(PickingViewModal modalReq)
        {
            string EmpNumber = Session["EmpNumber"].ToString();

            DataTable dtpickReqQty = new DataTable("PickRequestList");
            dtpickReqQty.Columns.Add("PartId");
            dtpickReqQty.Columns.Add("RequistQty");
            dtpickReqQty.Columns.Add("PostedQty");
            dtpickReqQty.Columns.Add("FromLoaction");
            dtpickReqQty.Columns.Add("ToLoaction");

            string LineName = _objasset.GetLine().Where(a => a.LineId == modalReq.LineId).Select(a => a.LineName).FirstOrDefault(); 
            
            if(LineName=="")
            {
                LineName = "Production";
            }


            int Uid = 1;
            foreach (var row in modalReq.PickingReqList)
            {
                dtpickReqQty.Rows.Add(row.PartId, row.PickRequestQty, 0, "Store", LineName);
                Uid++;
            }
            string TrackNo = _objSpare.InsertPickRequest(dtpickReqQty, EmpNumber);
            //PickingViewModal myViewModal = new PickingViewModal();
            //myViewModal.Plants = (List<Plant>)Session["Plants"];
            //myViewModal.FromLocations = (List<Location>)Session["Locations"];
            //myViewModal.ToLocations = (List<Location>)Session["Locations"];
            //myViewModal.PickingList = new DataTable();
            //myViewModal.ExportTypes = expClass.GetExportTypes();
            TrackNo = "Succesfully TO created with TrackNo ( " + TrackNo + " )";
            // return View("PickRequest", myViewModal);
            return Json(TrackNo, JsonRequestBehavior.AllowGet);
            
        }
        [HttpGet]
        public ActionResult Tos()
        {
            PickingViewModal module = new PickingViewModal();
            module.Lines = _objasset.GetLine();
            module.PickingList = new DataTable();
            return View(module);
        }
        [HttpPost]
        public ActionResult Tos(PickingViewModal module)
        {

            module.Lines = _objasset.GetLine();
            module.PickingList = _objSpare.GetTos();
            return View(module);
        }
        [HttpGet]
        public ActionResult PickSheet()
        {
            PickingViewModal pickRqt = new PickingViewModal();
            pickRqt.TrackNumbers = _objSpare.GetTrack();
            Session["Track"] = pickRqt.TrackNumbers;
            pickRqt.PickingList = new DataTable();
            return View(pickRqt);
        }
        [HttpPost]
        public ActionResult PickSheet(PickingViewModal module,string command)
        {
             string EmpNumber = Session["EmpNumber"].ToString();

             module.TrackNumbers = (List<TrackNumber>)Session["Track"];
            try
            {
                switch (command)
                { 
                    case "Search":
                         module.PickingList = _objSpare.GetPicksheet(module.TrackNo);
                         
                        break;
                    case "Genarate":
                        module.PickingList = _objSpare.GetPickSuggesionSheet(module.TrackNo, EmpNumber);
                        break;
               
                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return View(module);
        }
        [HttpPost]
        public ActionResult SavePickPost(PickingViewModal module)
        {
            try
            {
                string EmpNumber = Session["EmpNumber"].ToString();

                DataTable dtpickReqQty = new DataTable("PickPostList");
                dtpickReqQty.Columns.Add("Id");
                dtpickReqQty.Columns.Add("PickId");
                dtpickReqQty.Columns.Add("PartId");
                dtpickReqQty.Columns.Add("BinId");
                dtpickReqQty.Columns.Add("TrackNumber");
                dtpickReqQty.Columns.Add("RequistQty");
                dtpickReqQty.Columns.Add("PostedQty");
                int Uid = 1;
                foreach (var row in module.PickingReqList)
                {
                    dtpickReqQty.Rows.Add(Uid, row.Id, row.PartId, row.BinId, module.TrackNo, row.RequestQty, row.PickRequestQty);
                    Uid++;
                }
                int result = _objSpare.UpdateStockSpare(dtpickReqQty, EmpNumber);
                if (result > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully  Posted the material";
                    return RedirectToAction("PickSheet");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Not Posted Material!!!!");
                }
            }
            catch (Exception ex)
            {

                ModelState.AddModelError("ERROR", ex.Message);
            }
            return View(module);
        }
    }
}
