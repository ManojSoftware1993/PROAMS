using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataObjectLayer
{
    public class SparePart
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
        public int BinId { get; set; }
        public int Quantity { get; set; }
        public int UOMId { get; set; }
        public int StatusId { get; set; }
        public string CreatedBy { get; set; }  
    }
     public class MaterialType
    {
        public int MaterialTypeId { get; set; }
        public string MaterialTypeName { get; set; }
    }
    public class Machine
    {
        public int MachineId { get; set; }
        public string MachineName { get; set; }
    }
    public class Module
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }

        public string FileName { get; set; }

        public string SecondmoduleName { get; set; }
        public string ThirdmoduleName { get; set; }
    }
    public class Critical
    {
        public int CriticalId { get; set; }
        public string CriticalName { get; set; }
    }
    public class Customized
    {
        public int CustomizedId { get; set; }
        public string CustomizedName { get; set; }
    }
    public class SpareCategory
    {
        public int CategoryId { get; set; }
        public string Category { get; set; }

    }
    public class UOM
    {
        public int UomId { get; set; }
        public string UOMName { get; set; }
    }
    public class Bin
    {
        public int BinId { get; set; }
        public string BinName { get; set; }
    }
    public class Status
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; }
    }

}
