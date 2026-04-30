using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AssetManagementSystem.Models;
using DataObjectLayer;
using BusinessLoginLayer;
using System.IO;
using System.Data;
using AssetManagementSystem.Filters;

namespace AssetManagementSystem.Controllers
{
    [AuthenticateUser]
    [CheckSessionOut]
    [NoDirectAccess]

    #region--> Asset Controll
    public class AssetController : Controller
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(AssetController));
        AssetBAL _objAsset = new AssetBAL();
        ReportsBLL _objReport = new ReportsBLL();
        Models.Mail objmail = new Models.Mail();
        //
        // GET: /Asset/
        #region -->Get Mothed Asset
        public ActionResult Asset()
        {
            AssetViewModel objasset = new AssetViewModel();
            objasset.Lines = _objAsset.GetLine();
            Session["Line"] = objasset.Lines;
            return View(objasset);
        }
        #endregion

        #region -->Post Mothed Assets
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Asset(AssetViewModel model)
        {
            model.Lines = (List<Line>)Session["Line"];
            if (!ModelState.IsValid)
                return View(model);

            DataObjectLayer.Asset objAsst = new DataObjectLayer.Asset();
            objAsst.Amount = model.Amount is Nullable ? 0 : Convert.ToInt64(model.Amount);
            objAsst.AmountTax = model.AmountTax is Nullable ? 0 : Convert.ToInt64(model.AmountTax);
            objAsst.AssetNo = model.AssetNo;
            objAsst.Brand = model.Brand;
            objAsst.CreatedBy = Session["EmpNumber"].ToString();
            objAsst.Description = model.Description;
            objAsst.DurableYear = model.DurableYear;
            objAsst.HSCode = model.HSCode;
            objAsst.LineId = model.LineId;
            objAsst.Location = model.location;
            objAsst.Currency = model.Currency.ToUpper();


            if (model.MachinePhoto != null)
            {
                MemoryStream target = new MemoryStream();
                model.MachinePhoto.InputStream.CopyTo(target);

                byte[] data = target.ToArray();
                String profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;
                objAsst.MachinePhoto = profilePic;
            }

            if (model.NamePlatePhoto != null)
            {
                MemoryStream target = new MemoryStream();
                model.NamePlatePhoto.InputStream.CopyTo(target);

                byte[] data = target.ToArray();
                String profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;
                objAsst.NamePlatePhoto = profilePic;
            }
            objAsst.Origin = model.Origin;
            objAsst.ProductionDate = model.ProductionDate;
            objAsst.PurchaseDate = model.PurchaseDate;
            objAsst.Quantity = model.Quantity;
            objAsst.SerialNo = model.SerialNo;
            objAsst.Size = model.Size;
            objAsst.Unit = model.Unit;
            objAsst.Weight = model.Weight;


            DataTable dt = _objAsset.InsertAsset(objAsst);
            if (dt.Rows.Count > 0)
            {


                objmail.NotificationEmail(dt.Rows[0]["ApproveId"].ToString(), dt.Rows[0]["ApproveName"].ToString(), dt.Rows[0]["Email"].ToString(), Convert.ToInt32(dt.Rows[0]["PID"]), "Approve");

                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully Pid is Created Approval is pending with !!!" + dt.Rows[0]["ApproveName"].ToString() + "";
                return RedirectToAction("Asset");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create Assets!!!!");
            }
            return View(model);
        }
        #endregion

        #region -->Get Mothed for  Edit Asset 
        public ActionResult EditAsset(int id)
        {
            AssetViewModel model = new AssetViewModel();
            Asset objAsst = new Asset();
            model.Lines = _objAsset.GetLine();
            Session["Lines"] = model.Lines;
            DataTable dtSingleAsset = _objReport.ShowAssetImage(id);


            model.Amount = Convert.ToInt64(dtSingleAsset.Rows[0]["Amount"].ToString());
            model.AmountTax = Convert.ToInt64(dtSingleAsset.Rows[0]["AmountTax"].ToString());
            model.AssetNo = dtSingleAsset.Rows[0]["AssetNo"].ToString();
            model.Brand = dtSingleAsset.Rows[0]["Brand"].ToString();

            model.Description = dtSingleAsset.Rows[0]["Description"].ToString();
            model.DurableYear = dtSingleAsset.Rows[0]["DurableYear"].ToString();
            model.HSCode = dtSingleAsset.Rows[0]["HSCode"].ToString();
            model.LineId = dtSingleAsset.Rows[0]["LineId"].ToString() == "" ? 0 : Convert.ToInt32(dtSingleAsset.Rows[0]["LineId"].ToString());
            model.location = dtSingleAsset.Rows[0]["location"].ToString();
            model.Origin = dtSingleAsset.Rows[0]["Origin"].ToString();
            DateTime dateTime;
            model.ProductionDate = DateTime.TryParse(dtSingleAsset.Rows[0]["ProductionDate"].ToString(), out dateTime) == true ? Convert.ToDateTime(dtSingleAsset.Rows[0]["ProductionDate"]).ToString("MM/dd/yyyy") : dtSingleAsset.Rows[0]["ProductionDate"].ToString();
            model.PurchaseDate = DateTime.TryParse(dtSingleAsset.Rows[0]["PurchaseDate"].ToString(), out dateTime) == true ? Convert.ToDateTime(dtSingleAsset.Rows[0]["PurchaseDate"]).ToString("MM/dd/yyyy") : dtSingleAsset.Rows[0]["PurchaseDate"].ToString();
            model.Quantity = Convert.ToInt32(dtSingleAsset.Rows[0]["Quantity"].ToString());
            model.SerialNo = dtSingleAsset.Rows[0]["SerialNo"].ToString();
            model.Size = dtSingleAsset.Rows[0]["Size"].ToString();
            model.Unit = dtSingleAsset.Rows[0]["Unit"].ToString();
            model.Weight = dtSingleAsset.Rows[0]["Weight"].ToString() == "" ? 0 : Convert.ToInt32(dtSingleAsset.Rows[0]["Weight"].ToString());
            model.Currency = dtSingleAsset.Rows[0]["Currency"].ToString();

            return View(model);
        }
        #endregion

        #region -->Post Method for Edit Asset
        [HttpPost]
        public ActionResult EditAsset(AssetViewModel model)
        {

            Asset objAsst = new Asset();

            if (model.MachinePhoto != null)
            {
                MemoryStream target = new MemoryStream();
                model.MachinePhoto.InputStream.CopyTo(target);

                byte[] data = target.ToArray();
                String profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;
                objAsst.MachinePhoto = profilePic;
            }

            if (model.NamePlatePhoto != null)
            {
                MemoryStream target = new MemoryStream();
                model.NamePlatePhoto.InputStream.CopyTo(target);

                byte[] data = target.ToArray();
                String profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;
                objAsst.NamePlatePhoto = profilePic;
            }

            objAsst.Location = model.location;
            objAsst.CreatedBy = Session["EmpNumber"].ToString();
            objAsst.id = model.id;
            objAsst.Description = model.Description;
            objAsst.AssetNo = model.AssetNo;
            objAsst.SerialNo = model.SerialNo;
            objAsst.PurchaseDate = model.PurchaseDate;
            objAsst.ProductionDate = model.ProductionDate;
            objAsst.LineId = model.LineId;
            objAsst.Origin = model.Origin;
            objAsst.Brand = model.Brand;
            objAsst.Quantity = model.Quantity;
            objAsst.Unit = model.Unit;
            objAsst.Weight = model.Weight;
            objAsst.Size = model.Size;
            objAsst.HSCode = model.HSCode;
            objAsst.DurableYear = model.DurableYear;
            objAsst.Amount = Convert.ToInt64(model.Amount);
            objAsst.AmountTax = Convert.ToInt64(model.AmountTax);
            objAsst.Currency = model.Currency;


            DataTable dt = _objAsset.UpdateAsset(objAsst, model.Query);

            if (dt.Rows.Count > 0)
            {
                objmail.NotificationEmail(dt.Rows[0]["ApproveId"].ToString(), dt.Rows[0]["ApproveName"].ToString(), dt.Rows[0]["Email"].ToString(), Convert.ToInt32(dt.Rows[0]["PID"]), "Approve");
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully Pid is Created Approval is pending with !!!" + dt.Rows[0]["ApproveName"].ToString() + "PID IS" + dt.Rows[0]["PID"].ToString() + "";
                return RedirectToAction("AssetReport", "Reports");
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Update  Assets!!!!");
            }
            model.Lines = (List<Line>)Session["Lines"];
            return View(model);
        }
        #endregion


    }
    #endregion
}
