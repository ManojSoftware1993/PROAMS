using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AssetManagementSystem.Models
{
    public class GRNViewModel
    {
        [Required]
        public int PartId { get; set; }
         [Required]
        public int Quantity { get; set; }
         [Required]
        public string PoNumber { get; set; }
         [Required]
        public string Invoice { get; set; }
         [Required]
        public string Description { get; set; }
        public string  Remark { get; set; }
        public string RecievedBy { get; set; }
         [Required]
        public int BinId { get; set; }
        public List<Bin> Bins { get; set; }
        public List<Parts> part { get; set; }
    }
    

}