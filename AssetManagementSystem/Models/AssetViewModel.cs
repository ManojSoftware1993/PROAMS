using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AssetManagementSystem.Models
{
    public class AssetViewModel
    {
        public int id { get; set; }
        [Required]
        public int LineId { get; set; }
        [Required]
        public string AssetNo { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public String Origin { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public int Weight { get; set; }
        [Required]
        public string Brand { get; set; }
        [Required]
        public string Unit { get; set; }
        [Required]
        public string Size { get; set; }
        [Required]
        public string DurableYear { get; set; }
        [Required]
        public string HSCode { get; set; }
        [Required]
        public string SerialNo { get; set; }
        [Required]
        public string PurchaseDate { get; set; }
        [Required]
        public string ProductionDate { get; set; }
        public Int64? Amount { get; set; }
       
        public HttpPostedFileBase MachinePhoto { get; set; }
        
        public HttpPostedFileBase NamePlatePhoto { get; set; }
        
        public Int64? AmountTax { get; set; }
        [Required]
        public string location { get; set; }
        public List<Line> Lines { get; set; }
        public string Query { get; set; }
        [Required]
        [RegularExpression(@"^[a-zA-Z]{3}$", ErrorMessage = "Please enter a valid three-letter code.")]
       
        public string Currency { get; set; }

        public int ReportingId { get; set; }
       
    }
}