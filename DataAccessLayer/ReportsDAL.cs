using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace DataAccessLayer
{
    public class ReportsDAL
    {
        DBClass _DBClass;
        public ReportsDAL()
        {
            _DBClass = DBClass.GetInstance();
        }
        public DataTable GetAsset(int lineId,string assetNo,bool isActive)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@LineId",lineId),
                                          new SqlParameter("@AssetNo",assetNo),
                                          new SqlParameter("@isActive",isActive)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetAssets", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        public DataTable ShowAssetImage(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@Id",Id)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("ShowAssetImage", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        public DataTable GetAllParts()
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetPart");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public DataTable GetVideo()
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("GetVideo");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public DataTable GetInwordMaterial(string date)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@Date",date),
                                         
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Spare.GetInwordMaterial",parms);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public DataTable History(string partId,string BinId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@PartId",partId),
                                          new SqlParameter("@BinId",BinId)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Spare.History", parms);

            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }


        //Question Paper


        public DataTable RptExamResults(string WrittenBy, string EmpName)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@WrittenBy",WrittenBy),
                                          new SqlParameter("@EmpName",EmpName)
                                          
                                          
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.RptOverAllExamResults", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable RptExamResultsByExam(int ExamId, string WrittenBy)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@ExamId",ExamId),
                                          new SqlParameter("@WrittenBy",WrittenBy)
                                          
                                          
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.RptExamResults", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable RptOverAllExamResults(string WrittenBy)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                         
                                          new SqlParameter("@WrittenBy",WrittenBy)
                                          
                                          
                                      };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[RptOverAllExamResultsSummary2]", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable RptOverAllImageTestResults(string WrittenBy, int LineId, int StageId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                         
                                          new SqlParameter("@WrittenBy",WrittenBy),
                                          new SqlParameter("@LineId",LineId),
                                          new SqlParameter("@StageId",StageId)
                                          
                                      };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[RptOverAllImageTestResults]", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }


        public DataTable RptImageTestResults(string WrittenBy, int ImageExamId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@WrittenBy",WrittenBy),
                                          new SqlParameter("@ImageExamId",ImageExamId)

                                          
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.RptImageTestResults", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }


        


       

    

        

        
    }
}
