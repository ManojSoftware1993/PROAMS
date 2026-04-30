using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataObjectLayer
{
    public class Grn
    {
        public int PartId { get; set; }
        public int BinId { get; set; }
        public int Quantity { get; set; }
        public string PoNumber { get; set; }
        public string Invoice { get; set; }
        public string Description { get; set; }
        public string Remark { get; set; }
        public string RecievedBy { get; set; }
    }
    public class Parts
    {
        public int PartId { get; set; }
        public string PartNumber { get; set; }
    }
    public class TrackNumber
    {
        public int Id { get; set; }
        public string TrackNo { get; set; }
    }
    //public class Section
    //{
    //    public int SectionId { get; set; }
    //    public string SectionName { get; set; }
    //}
}
