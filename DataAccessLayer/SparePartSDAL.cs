using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataObjectLayer;
using System.Data.SqlClient;
using DataAccessLayer;

namespace DataAccessLayer
{
    public class SparePartSDAL
    {
        DBClass _DBClass;
        public SparePartSDAL()
        {
            _DBClass = DBClass.GetInstance();
        }
        public DataTable GetSparePart(int lineId,string partNumber)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@LineId",lineId),
                                         new SqlParameter("@PartNumber",partNumber)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Spare.GetPhysicalStock", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        public SparePart GetSaparePartById(int id)
        {
            SparePart objSpare=new SparePart();
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@id",id),
                                          
                                     };
                DataTable dt = _DBClass.ExecuteProcedureWithParameterForDataTable("",parms);
                if( dt.Rows.Count > 0 )
                {
                    objSpare.SpareId =Convert.ToInt32( dt.Rows[0]["SpareId"]);
                    objSpare.BinId = Convert.ToInt32(dt.Rows[0]["BinId"]);
                    objSpare.CategoryId = Convert.ToInt32(dt.Rows[0]["CategoryId"]);
                    objSpare.CreatedBy = dt.Rows[0]["CategoryId"].ToString();
                    objSpare.CriticalId = Convert.ToInt32(dt.Rows[0]["CriticalId"]);
                    objSpare.CustomizedId = Convert.ToInt32(dt.Rows[0]["CustomizedId"]);
                    objSpare.LineId = Convert.ToInt32(dt.Rows[0]["LineId"]);
                    objSpare.MachineId = Convert.ToInt32(dt.Rows[0]["MachineId"]);
                    objSpare.MaterialTypeId = Convert.ToInt32(dt.Rows[0]["MaterialTypeId"]);
                    objSpare.ModuleId = Convert.ToInt32(dt.Rows[0]["ModuleId"]);
                    objSpare.PartId = Convert.ToInt32(dt.Rows[0]["PartId"]);
                    objSpare.Quantity = Convert.ToInt32(dt.Rows[0]["Quantity"]);
                    objSpare.SpareId = Convert.ToInt32(dt.Rows[0]["SpareId"]);
                    objSpare.StatusId = Convert.ToInt32(dt.Rows[0]["StatusId"]);
                    objSpare.UOMId = Convert.ToInt32(dt.Rows[0]["UOMId"]);
                }

            }
            catch (Exception)
            {
                
                throw;
            }
            return objSpare;

        }
        public int InsertSpare(SparePart objSparePart)
        {
            int result=0;
            try
            {
                SqlParameter[] Parms={
                                         new SqlParameter("@AlterPartNumber",objSparePart.AlterPartNumber),
                                         new SqlParameter("@BinId",objSparePart.BinId),
                                         new SqlParameter("@CategoryId",objSparePart.CategoryId),
                                         new SqlParameter("@CreatedBy",objSparePart.CreatedBy),
                                         new SqlParameter("@CriticalId",objSparePart.CriticalId),
                                         new SqlParameter("@CustomizedId",objSparePart.CustomizedId),
                                         new SqlParameter("@FlkNumberAssign",objSparePart.FlkNumberAssign),
                                         new SqlParameter("@FlkPartNumber",objSparePart.FlkPartNumber),
                                         new SqlParameter("@LineId",objSparePart.LineId),
                                         new SqlParameter("@MachineId",objSparePart.MachineId),
                                         new SqlParameter("@MaterialTypeId",objSparePart.MaterialTypeId),
                                         new SqlParameter("@ModuleId",objSparePart.ModuleId),
                                         new SqlParameter("@PartDescription",objSparePart.PartDescription),
                                         new SqlParameter("@PartNumber",objSparePart.PartNumber),
                                         new SqlParameter("@Quantity",objSparePart.Quantity),
                                         new SqlParameter("@Rate",objSparePart.Rate),                                       
                                         new SqlParameter("@StatusId",objSparePart.StatusId),
                                         new SqlParameter("@UOMId",objSparePart.UOMId)
                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("[Spare].[InsertPhysicalStock]", Parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public int InsertInwardMaterial(Grn objGrn)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@PartId",objGrn.PartId),
                                          new SqlParameter("@BinId",objGrn.BinId),
                                          new SqlParameter("@Quantity",objGrn.Quantity),
                                          new SqlParameter("@PONumber",objGrn.PoNumber),
                                          new SqlParameter("@Invoice",objGrn.Invoice),
                                          new SqlParameter("@Description",objGrn.Description),
                                          new SqlParameter("@Remark",objGrn.Remark),
                                          new SqlParameter("@RecievedBy",objGrn.RecievedBy)
                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("Spare.InsertInward",parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public int UpdateSparePart(SparePart objSparePart)
        {
            int result = 0;
            try
            {

            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public List<Parts> GetParts()
        {
            List<Parts> listPart = new List<Parts>();
            DataTable dt=new DataTable();
            try
            {
                dt=_DBClass.ExecuteProcedureForDataTable("Spare.GetPart");
                foreach(DataRow dr in dt.Rows)
                {
                    listPart.Add(new Parts { PartId = Convert.ToInt32(dr[0]), PartNumber = dr[1].ToString() });
                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listPart;
        }
        public DataTable GetAvailableStock()
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetAvailablility");
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        public string InsertPickRequest(DataTable dtPickReqQty,string CreatedBy)
        {
            string result = string.Empty ;
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@RequestList",dtPickReqQty),
                                          new SqlParameter("@CreatedBy",CreatedBy)
                                     };
                DataTable dt= _DBClass.ExecuteProcedureWithParameterForDataTable("Spare.InsertPickReq", parms);
                result = dt.Rows[0][0].ToString();
                
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public DataTable GetTos()
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetpickRequest");
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        public List<TrackNumber> GetTrackNumber()
        {
            List<TrackNumber> listTrack = new List<TrackNumber>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("GetTracknumber");
                foreach(DataRow dr in dt.Rows)
                {
                    listTrack.Add(new TrackNumber { Id = Convert.ToInt32(dr[1]),TrackNo=dr[0].ToString() });
                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listTrack;
        }
        public DataTable GetPicksheet(string TrackNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@TrackNumber",TrackNo)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Spare.GetPicksheet",parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        public DataTable GetPickSuggesionSheet(string TrackNo,string createdBy)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@TrackNumber",TrackNo),
                                          new SqlParameter("@CreatedBy",createdBy)
                                     };
                int result = _DBClass.ExecuteNonQueryWithParameter("Spare.GetPickSuggitionSheet",parms);
                if(result>0)
                {
                    SqlParameter[] parms1 ={
                                          new SqlParameter("@TrackNumber",TrackNo),
                                          new SqlParameter("@CreatedBy",createdBy)
                                     };
                    dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Spare.GetPicksheet", parms1);
                }
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public int UpdateStockSpare(DataTable dtPickPost, string CreatedBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@PickPost",dtPickPost),
                                          new SqlParameter("@CreatedBy",CreatedBy)
                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("Spare.InsertPickPost", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }

    }
}
