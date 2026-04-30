using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AssetManagementSystem.Models
{
    public class SparePartViewModel
    {
        public int SpareId { get; set; }
        public int MaterialTypeId { get; set; }
        public int MachineId { get; set; }
        public int LineId { get; set; }
        public int ModuleId { get; set; }
        public string PartNumber { get; set; }
        public string PartDescription { get; set; }
        public string AlterPartNumber { get; set; }
        public string FlkPartNumber { get; set; }
      
        public string FlkNumberAssign { get; set; }
        public decimal Rate { get; set; }
        public int PartId { get; set; }
        public int CriticalId { get; set; }
        public int CustomizedId { get; set; }
        public int CategoryId { get; set; }
        //public int BinId { get; set; }
        public int Quantity { get; set; }
        public int UOMId { get; set; }
        public int StatusId { get; set; }
        public List<Line> Lines { get; set; }
        public List<MaterialType> MaterialTypes { get; set; }
        public List<Machine> Machines { get; set; }
        public List<Module> Modules { get; set; }
        public List<Critical> Criticals { get; set; }
        public List<Customized> Customizes { get; set; }
        public List<SpareCategory> Categories { get; set; }
        public List<UOM> Uoms { get; set; }
        //public List<Bin> Bins { get; set; }
        public List<Status> Statauss { get; set; }
    }
}