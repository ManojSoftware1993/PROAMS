using DataAccessLayer;
using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class SparePartMasterDAL
    {
        DBClass _DBClass;
        public SparePartMasterDAL()
        {
            _DBClass = DBClass.GetInstance();
        }
        public List<MaterialType> GetMaterialType()
        {
            DataTable dt = new DataTable();
            List<MaterialType> listMaterial = new List<MaterialType>();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetMaterialType");
                foreach(DataRow dr in dt.Rows)
                {
                    listMaterial.Add(new MaterialType { MaterialTypeId = Convert.ToInt32(dr[0]), MaterialTypeName = dr[1].ToString() });

                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listMaterial;
        }
        public int InsertMaterialType(string MaterialType,string createdBy)
        {
            int result = 0;
            try
            {
                 SqlParameter[] parms ={
                                          new SqlParameter("@MaterialType",MaterialType),
                                          new SqlParameter("@CreatedBy",createdBy)
                                     };
               result = _DBClass.ExecuteNonQueryWithParameter("Spare.InsertMaterialType", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public List<Machine> GetMachine()
        {
            DataTable dt = new DataTable();
            List<Machine> listMachine = new List<Machine>();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetMachine");
                foreach (DataRow dr in dt.Rows)
                {
                    listMachine.Add(new Machine { MachineId = Convert.ToInt32(dr[0]), MachineName = dr[1].ToString() });

                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listMachine;
        }
        public int InsertMachine(string MachineName,string createdBy)
        {
            int result = 0;
            try
            {
                 SqlParameter[] parms ={
                                          new SqlParameter("@Machine",MachineName),
                                           new SqlParameter("@CreatedBy",createdBy)
                                     };
                 result = _DBClass.ExecuteNonQueryWithParameter("Spare.InsertMachine", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public List<Module> GetModule()
        {
            DataTable dt = new DataTable();
            List<Module> listModle = new List<Module>();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetModule");
                foreach (DataRow dr in dt.Rows)
                {
                    listModle.Add(new Module {  ModuleId= Convert.ToInt32(dr[0]), ModuleName = dr[1].ToString() });

                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listModle;
        }
        public int InsertModule(string module,string createdBy)
        {
            int result = 0;
            try
            {
                 SqlParameter[] parms ={
                                          new SqlParameter("@Module",module),
                                           new SqlParameter("@CreatedBy",createdBy)
                                     };
                 result = _DBClass.ExecuteNonQueryWithParameter("Spare.InsertModule", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public List<Critical> GetCritical()
        {
            DataTable dt = new DataTable();
            List<Critical> listCritical = new List<Critical>();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetCritical");
                foreach (DataRow dr in dt.Rows)
                {
                    listCritical.Add(new Critical { CriticalId = Convert.ToInt32(dr[0]), CriticalName = dr[1].ToString() });

                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listCritical;
        }
        public int InsertCritical(string critical,string createdBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@CriticalType",critical),
                                           new SqlParameter("@CreatedBy",createdBy)
                                     };
                 result = _DBClass.ExecuteNonQueryWithParameter("[Spare].[InsertCritical]", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public List<Customized> GetCustomize()
        {
            DataTable dt = new DataTable();
            List<Customized> listCust = new List<Customized>();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetCustomize");
                foreach (DataRow dr in dt.Rows)
                {
                    listCust.Add(new Customized { CustomizedId = Convert.ToInt32(dr[0]), CustomizedName = dr[1].ToString() });

                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listCust;
        }
        public int InsertCumstomize(string cumstomize,string createdBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@CustomizeType",cumstomize),
                                           new SqlParameter("@CreatedBy",createdBy)
                                     };
                 result = _DBClass.ExecuteNonQueryWithParameter("[Spare].[InsertCustomize]", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public List<SpareCategory> GetCategory()
        {
            DataTable dt = new DataTable();
            List<SpareCategory> listCat = new List<SpareCategory>();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetCategory");
                foreach (DataRow dr in dt.Rows)
                {
                    listCat.Add(new SpareCategory { CategoryId = Convert.ToInt32(dr[0]), Category = dr[1].ToString() });

                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listCat;
        }
        public int InsertCategory(string category,string createdBy)
        {
            int result = 0;
            try
            {
                 SqlParameter[] parms ={
                                          new SqlParameter("@CategoryType",category),
                                           new SqlParameter("@CreatedBy",createdBy)
                                     };
                 result = _DBClass.ExecuteNonQueryWithParameter("[Spare].[InsertCategory]", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public List<Bin> GetBins()
        {
            DataTable dt = new DataTable();
            List<Bin> listBins = new List<Bin>();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetBins");
                foreach (DataRow dr in dt.Rows)
                {
                    listBins.Add(new Bin { BinId = Convert.ToInt32(dr[0]), BinName = dr[1].ToString() });

                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listBins;
        }
        public int InsertBin(string bin,string createdBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@Bin",bin),
                                           new SqlParameter("@CreatedBy",createdBy)
                                     };
                 result = _DBClass.ExecuteNonQueryWithParameter("[Spare].[InsertBins]", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public List<UOM> GetUom()
        {
            DataTable dt = new DataTable();
            List<UOM> listuom = new List<UOM>();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetUom");
                foreach (DataRow dr in dt.Rows)
                {
                    listuom.Add(new UOM { UomId = Convert.ToInt32(dr[0]), UOMName = dr[1].ToString() });

                }
            } 
            catch (Exception)
            {
                
                throw;
            }
            return listuom;
        }
        public int InsertUom(string uom,string createdBy)
        {
            int result = 0;
            try
            {
                 SqlParameter[] parms ={
                                          new SqlParameter("@UOM",uom),
                                           new SqlParameter("@CreatedBy",createdBy)
                                     };
                 result = _DBClass.ExecuteNonQueryWithParameter("[Spare].[InsertUOM]", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
        public List<Status> SpareStatus()
        {
            DataTable dt = new DataTable();
            List<Status> listStatus = new List<Status>();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Spare.GetStatus");
                foreach (DataRow dr in dt.Rows)
                {
                    listStatus.Add(new Status { StatusId = Convert.ToInt32(dr[0]), StatusName = dr[1].ToString() });

                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listStatus;
        }
        public int InsertSpareStatus(string Status,string createdBy)
        {
            int result = 0;
            try
            {
                 SqlParameter[] parms ={
                                          new SqlParameter("@Status",Status),
                                           new SqlParameter("@CreatedBy",createdBy)
                                     };
                 result = _DBClass.ExecuteNonQueryWithParameter("[Spare].[InsertStatus]", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
    }
}
