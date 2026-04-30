using DataAccessLayer;
using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLoginLayer
{
    public class SparePartBLL
    {
        SparePartSDAL _objSpare = new SparePartSDAL();
        public DataTable GetSparePart(int lineId,string partNumber)
        {
            try
            {
                return _objSpare.GetSparePart(lineId,partNumber);
            }
            catch (Exception)
            {
                
                throw;
            }
            
        }
        public SparePart GetSaparePartById(int id)
        {
            try
            {
                return _objSpare.GetSaparePartById(id);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public int InsertSpare(SparePart objSparePart)
        {
            try
            {
                return _objSpare.InsertSpare(objSparePart);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public int InsertInwardMaterial(Grn objGrn)
        {
            try
            {
                return _objSpare.InsertInwardMaterial(objGrn);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public int UpdateSparePart(SparePart objSparePart)
        {
            try
            {
                return _objSpare.UpdateSparePart(objSparePart);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public List<Parts> GetPart()
        {
            try
            {
                return _objSpare.GetParts();
            }
            catch (Exception)
            {
                
                throw;
            }
            
        }
        public DataTable GetAvailableStock()
        {
            try
            {
                return _objSpare.GetAvailableStock();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public string InsertPickRequest(DataTable dtPickReqQty, string CreatedBy)
        {
            try
            {
                return _objSpare.InsertPickRequest(dtPickReqQty,CreatedBy);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetTos()
        {
            try
            {
                return _objSpare.GetTos();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public List<TrackNumber> GetTrack()
        {
            try
            {
                return _objSpare.GetTrackNumber();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
         public DataTable GetPicksheet(string TrackNo)
        {
            try
            {
                return _objSpare.GetPicksheet(TrackNo);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
         public DataTable GetPickSuggesionSheet(string TrackNo, string createdBy)
         {
             try
             {
                 return _objSpare.GetPickSuggesionSheet(TrackNo, createdBy);
             }
             catch (Exception)
             {
                 
                 throw;
             }
         }
        public int UpdateStockSpare(DataTable dtPickPost,string CreateBy)
         {
             try
             {
                 return _objSpare.UpdateStockSpare(dtPickPost, CreateBy);
             }
             catch (Exception)
             {
                 
                 throw;
             }
         }

 
    }
}
