using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace AssetManagementSystem.Models
{
    public class PickingViewModal
    {
        public List<Line> Lines { get; set; }
        //public List<Location> FromLocations { get; set; }
        //public List<Location> ToLocations { get; set; }
        //public List<MovementType> MovementTypes { get; set; }
        public string PartNo { get; set; }
        public int PartId { get; set; }
        public int LineId { get; set; }
        public int FromLocId { get; set; }
        public int ToLocId { get; set; }

        public string ToLocation { get; set; }
       
        public string PartDescription { get; set; }
        public string TrackNo { get; set; }

        public DataTable PickingList { get; set; }

        public PickingRequest[] PickingReqList { get; set; }
        public string RequestedDate { get; set; }
        public List<string> ExportTypes { get; set; }
        public string ExportType { get; set; }

        public List<TrackNumber> TrackNumbers { get; set; }
        public string MovementType { get; set; }
    }

    public class PickingRequest
    {
        public long Id { get; set; }
        public int PartId { get; set; }
        public int BinId { get; set; }
        public int RequestQty { get; set; }
        public string PartNo { get; set; }
        public string BinNo { get; set; }
        public string BatchNo { get; set; }
        public decimal PickRequestQty { get; set; }
    }
    //public class TrackNumber
    //{
    //    public int Id { get; set; }
    //    public string TrackNo { get; set; }
    //}
}