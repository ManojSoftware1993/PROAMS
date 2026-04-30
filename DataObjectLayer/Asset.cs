using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataObjectLayer
{
    public class Asset
    {
        public int id { get; set; }
        public int LineId { get; set; }
        public string AssetNo { get; set; }
        public string Description { get; set; }
        public string Origin { get; set; }
        public int Quantity { get; set; }
        public int Weight { get; set; }
        public string Brand { get; set; }
        public string Unit { get; set; }
        public string Size { get; set; }
        public string DurableYear { get; set; }
        public string HSCode { get; set; }
        public string SerialNo { get; set; }
        public string PurchaseDate { get; set; }
        public string ProductionDate { get; set; }
        public Int64 Amount { get; set; }
        public Int64 AmountTax { get; set; }
        public string MachinePhoto { get; set; }
        public string NamePlatePhoto { get; set; }
        public string Location { get; set; }
        public string CreatedBy { get; set; }
        public string Currency { get; set; }
    }
    public class Line
    {
        public int LineId { get; set; }
        public string LineName { get; set; }
    }

    public class omsLine
    {
        public int LineId { get; set; }
        public int LineName { get; set; }
    }

    public class Day
    {
        public int DayId { get; set; }
        public string Days { get; set; }
    }
}
