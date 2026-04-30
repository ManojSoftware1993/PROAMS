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
    public class AssetDAL
    {
        DBClass _DBClass;
        public AssetDAL()
        {
            _DBClass = DBClass.GetInstance();
        }
        public DataTable GetAsset()
        {
            DataTable dt = new DataTable();
            try
            {

            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        public DataTable InsertAsset(Asset asset)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms={
                                         new SqlParameter("@AssetNo",asset.AssetNo),
                                         new SqlParameter("@Description",asset.Description),
                                         new SqlParameter("@Origin",asset.Origin),
                                         new SqlParameter("@Quantity",asset.Quantity),
                                         new SqlParameter("@Weight",asset.Weight),
                                         new SqlParameter("@Brand",asset.Brand),
                                         new SqlParameter("@Unit",asset.Unit),
                                         new SqlParameter("@Size",asset.Size),
                                         new SqlParameter("@DurableYear",asset.DurableYear),
                                         new SqlParameter("@HSCode",asset.HSCode),
                                         new SqlParameter("@SerialNo",asset.SerialNo),
                                         new SqlParameter("@PurchaseDate",asset.PurchaseDate),
                                         new SqlParameter("@ProductionDate",asset.PurchaseDate),
                                         new SqlParameter("@Amount",asset.Amount),
                                         new SqlParameter("@AmountTax",asset.AmountTax),
                                         new SqlParameter("@MachinePhoto",asset.MachinePhoto),
                                         new SqlParameter("@NamePlantPhoto",asset.NamePlatePhoto),
                                         new SqlParameter("@LineId",asset.LineId),
                                         new SqlParameter("@Location",asset.Location),
                                         new SqlParameter("@Currency",asset.Currency),
                                         new SqlParameter("@CreatedBy",asset.CreatedBy)
                                        
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("InsertAsset",parms);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public List<Section> GetSections()
        {
            List<Section> listLine = new List<Section>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Team].[GetSections]");
                foreach (DataRow dr in dt.Rows)
                {
                    listLine.Add(new Section { SectionId = Convert.ToInt16(dr[0].ToString()), SectionName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listLine;
        }

        public int InsertPPT(int SectionId, int ModuleId, int StationId, int CategoryId, string Name, string Format, string FilePath, int Size, string CreatedBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] sp ={
                                      
                                     new SqlParameter("@SectionId",SectionId) ,
                                     new SqlParameter("@ModuleId" ,ModuleId),
                                     new SqlParameter("@StationId" ,StationId),
                                     new SqlParameter("@CategoryId ",CategoryId),
                                     new SqlParameter("@Name",Name),
                                     new SqlParameter("@Format" ,Format),
                                     new SqlParameter("@FilePath" ,FilePath),
                                     new SqlParameter("@Size",Size),
                                     new SqlParameter("@CreatedBy",CreatedBy)
                                  };
                result = _DBClass.ExecuteNonQueryWithParameter("[Team].[InsertPPT]", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }



        public int InsertBulkAssets(DataTable dtListAsset,string CreatedBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] paras={
                                         new SqlParameter("@MasterAssetslist",dtListAsset),
                                         new SqlParameter("@CreatedBy",CreatedBy)
                                       };
                result = _DBClass.ExecuteNonQueryWithParameter("InsertBulkAssets", paras);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }

        public int InsertBulkImageTestChecklist(DataTable dtListAsset, string CreatedBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] paras ={
                                         new SqlParameter("@TempTable",dtListAsset),
                                         new SqlParameter("@CreatedBy",CreatedBy)
                                       };
                result = _DBClass.ExecuteNonQueryWithParameter("InsertBulkImageTestChecklist", paras);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public int InsertVideo(string Name,string Format,string FilePath,int Size,string CreatedBy )
        {
            int result = 0;
            try
            {
                SqlParameter[] sp ={
                                      //new SqlParameter("@MasterVideolist",dt),
                                      //new SqlParameter("@CreatedBy",EmpNumber),
                                     new SqlParameter("@Name",Name) ,
                                     new SqlParameter("@Format" ,Format),
                                     new SqlParameter("@FilePath" ,FilePath),
                                     new SqlParameter("@Size ",Size),
                                     new SqlParameter("@CreatedBy",CreatedBy)
                                  };
                result = _DBClass.ExecuteNonQueryWithParameter("InsertVideo", sp);
            }
            catch (Exception)
            {
                
                throw;
            }
            return result;
        }
       
        public DataTable UpdateAssets(Asset objAsset,string Query)
        {
           
            DataTable dt=new DataTable();
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@Id",objAsset.id),
                                         new SqlParameter("@AssetNo",objAsset.AssetNo),
                                         new SqlParameter("@Description",objAsset.Description),
                                         new SqlParameter("@Origin",objAsset.Origin),
                                         new SqlParameter("@Quantity",objAsset.Quantity),
                                         new SqlParameter("@Weight",objAsset.Weight),
                                         new SqlParameter("@Brand",objAsset.Brand),
                                         new SqlParameter("@Unit",objAsset.Unit),
                                         new SqlParameter("@Size",objAsset.Size),
                                         new SqlParameter("@DurableYear",objAsset.DurableYear),
                                         new SqlParameter("@HSCode",objAsset.HSCode),
                                         new SqlParameter("@SerialNo",objAsset.SerialNo),
                                         new SqlParameter("@PurchaseDate",objAsset.PurchaseDate),
                                         new SqlParameter("@ProductionDate",objAsset.ProductionDate),
                                         new SqlParameter("@Amount",objAsset.Amount),
                                         new SqlParameter("@AmountTax",objAsset.AmountTax),
                                         new SqlParameter("@MachinePhoto",objAsset.MachinePhoto),
                                         new SqlParameter("@NamePlantPhoto",objAsset.NamePlatePhoto),
                                         new SqlParameter("@LineId",objAsset.LineId),
                                         new SqlParameter("@Location",objAsset.Location),
                                         new SqlParameter("@Currency",objAsset.Currency),
                                          new SqlParameter("@Query",Query),
                                          new SqlParameter("@CreatedBy",objAsset.CreatedBy)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("UpdateAsset", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        public List<Line> GetLine()
        {
            List<Line> listLine = new List<Line>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("GetLine");
                foreach(DataRow dr in dt.Rows)
                {
                    listLine.Add(new Line { LineId = Convert.ToInt16(dr[0].ToString()),LineName=dr[1].ToString() });
                }
            }
            catch (Exception)
            {
                
                throw;
            }
            return listLine;
        }

        public List<Line> GetIPQCLine()
        {
            List<Line> listLine = new List<Line>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("GetIPQCLine");
                foreach (DataRow dr in dt.Rows)
                {
                    listLine.Add(new Line { LineId = Convert.ToInt16(dr[0].ToString()), LineName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listLine;
        }

        public List<omsLine> GetOmsLine()
        {
            List<omsLine> listLine = new List<omsLine>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("getomsline");
                foreach (DataRow dr in dt.Rows)
                {
                    listLine.Add(new omsLine { LineId = Convert.ToInt16(dr[0].ToString()), LineName = Convert.ToInt16(dr[0].ToString()) });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listLine;
        }

        public List<DLEmpDetails> GetDLEmpDetails()
        {
           
            List<DLEmpDetails> listLine = new List<DLEmpDetails>();

            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("Tem.GetDLEmpDetails");

                if (dt.Rows.Count == 0)
                {
                    Console.WriteLine("No data returned from stored procedure.");
                }

                foreach (DataRow dr in dt.Rows)
                {
                    string empName = dr[1].ToString(); // EmpName at index 1
                    string idNo = dr[2].ToString();    // IdNo at index 2

                    listLine.Add(new DLEmpDetails
                    {
                        DLEmpId = Convert.ToInt16(dr[0]),     // DLEmpId at index 0
                        IdNo = empName + " - " + idNo         // Combine EmpName and IdNo
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading employee details: " + ex.Message);
                throw;
            }

    return listLine;
            

        }

        public List<ProductionTeam> GetTeam()
        {
            List<ProductionTeam> listLine = new List<ProductionTeam>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[prd].[GetProdTeam]");
                foreach (DataRow dr in dt.Rows)
                {
                    listLine.Add(new ProductionTeam { ProdId = Convert.ToInt16(dr[0].ToString()), ProdName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listLine;
        }

        public List<Project> GetTeamProject()
        {
            List<Project> listLine = new List<Project>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetProject]");
                foreach (DataRow dr in dt.Rows)
                {
                    listLine.Add(new Project { ProjectId = Convert.ToInt16(dr[0].ToString()), ProjectName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listLine;
        }
        public DataSet DashBoard()
        {
            DataSet ds = new DataSet();
            try
            {
                ds = _DBClass.ExecuteProcedureForDataSet("DHB_GetAsset");
            }
            catch (Exception)
            {
                
                throw;
            }
            return ds;
        }
        public DataTable GetExam()
        {
            DataTable dt = new DataTable();

            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("GetExam");
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
            

       }

        public List<Project> GetProject()
        {
            List<Project> listLine = new List<Project>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetProject]");
                foreach (DataRow dr in dt.Rows)
                {
                    listLine.Add(new Project { ProjectId = Convert.ToInt16(dr[0].ToString()), ProjectName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listLine;
        }

        public List<Rackk> GetRack()
        {
            List<Rackk> listLine = new List<Rackk>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Wip].[GetRack]");
                foreach (DataRow dr in dt.Rows)
                {
                    listLine.Add(new Rackk { RackId = Convert.ToInt16(dr[0].ToString()), Rack = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listLine;
        }

        public List<Approval> GetApproval()
        {
            List<Approval> listLine = new List<Approval>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Consume].[GetApproval]");
                foreach (DataRow dr in dt.Rows)
                {
                    listLine.Add(new Approval { ApprovalId = Convert.ToInt16(dr[0].ToString()), ShiftLeader = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listLine;
        }

        public List<UsageType> GetUsageType()
        {
            List<UsageType> listLine = new List<UsageType>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Consume].[GetUsageType]");
                foreach (DataRow dr in dt.Rows)
                {
                    listLine.Add(new UsageType { UsageId = Convert.ToInt16(dr[0].ToString()), Type = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listLine;
        }

        public int InsertMaterial(MeterialDescription Pro)
        {
            int result = 0;
            try
            {
                SqlParameter[] sp ={
                                      //new SqlParameter("@MasterVideolist",dt),
                                      new SqlParameter("@action","Insert"),
                                     new SqlParameter("@Material",Pro.Material) ,
                                     new SqlParameter("@UOM" ,Pro.UOM),
                                     new SqlParameter("@Vendor ",Pro.Vendor),
                                     new SqlParameter("@CreatedBy",Pro.CreatedBy),
                                      new SqlParameter("@UnitPrice" ,Pro.UnitPrice),
                                     new SqlParameter("@GST" ,Pro.GST),
                                     //new SqlParameter("@GST",Pro.GST),
                                     new SqlParameter("@UsageId",Pro.UsageId),
                                     new SqlParameter("@ProjectId",Pro.ProjectId)
                                  };
                result = _DBClass.ExecuteNonQueryWithParameter("[Consume].[GetMaterial]", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public int InsertInward(Inward Pro)
        {
            int result = 0;
            try
            {
                SqlParameter[] sp ={
                                      //new SqlParameter("@MasterVideolist",dt),
                                      new SqlParameter("@action","Insert"),
                                     new SqlParameter("@MaterialId",Pro.MaterialId) ,
                                     new SqlParameter("@ProjectId" ,Pro.ProjectId),
                                     new SqlParameter("@ProjecttId" ,Pro.ProjecttId),
                                     new SqlParameter("@PRNumber" ,Pro.PRNumber),
                                     new SqlParameter("@PRQuantity ",Pro.PRQuantity),
                                    // new SqlParameter("@CreatedBy",Pro.CreatedBy),
                                     new SqlParameter("@ReceivedQuantity",Pro.ReceivedQuantity),
                                     new SqlParameter("@PRStatus",Pro.PRStatus),
                                     new SqlParameter("@CreatedBy",Pro.CreatedBy),
                                     new SqlParameter("@Date",Pro.Date)
                                  };
                result = _DBClass.ExecuteNonQueryWithParameter("[Consume].[GetInward]", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public int InsertWipInward(WipInward Pro)
        {
            int result = 0;
            try
            {
                SqlParameter[] sp ={
                                      //new SqlParameter("@MasterVideolist",dt),
                                      new SqlParameter("@action","Insert"),
                                     new SqlParameter("@RackId",Pro.RackId) ,
                                     new SqlParameter("@RackSubId" ,Pro.RackSubId),
                                     new SqlParameter("@StageId" ,Pro.StageId),
                                     new SqlParameter("@LineId" ,Pro.LineId),
                                     new SqlParameter("@ShiftId ",Pro.ShiftId),
                                    // new SqlParameter("@CreatedBy",Pro.CreatedBy),
                                     new SqlParameter("@ReceivedQuantity",Pro.ReceivedQuantity),
                                     //new SqlParameter("@PRStatus",Pro.PRStatus),
                                     new SqlParameter("@CreatedBy",Pro.CreatedBy),
                                     new SqlParameter("@Date",Pro.Date),
                                     new SqlParameter("@ProjectId",Pro.ProjectId),
                                     new SqlParameter("@InwardReason",Pro.InwardReason),
                                     new SqlParameter("@ReceivedPerson",Pro.ReceivedPerson),
                                     new SqlParameter("@HandoveredPerson",Pro.HandoveredPerson)
                                  };
                result = _DBClass.ExecuteNonQueryWithParameter("[Wip].[GetInward]", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public int InsertProductionOutputInward(ProductionOutput Pro)
        {
            int result = 0;
            try
            {
                SqlParameter[] sp ={
                                      //new SqlParameter("@MasterVideolist",dt),
                                      new SqlParameter("@action","Insert"),
                                     new SqlParameter("@ProjectId",Pro.ProjectId) ,
                                     new SqlParameter("@ProdId" ,Pro.ProdId),
                                     new SqlParameter("@LineId" ,Pro.LineId),
                                     new SqlParameter("@ModuleId" ,Pro.ModuleId),
                                     new SqlParameter("@StageId ",Pro.StageId),
                                    // new SqlParameter("@CreatedBy",Pro.CreatedBy),
                                     new SqlParameter("@OutputQuantity",Pro.OutputQuantity),
                                     //new SqlParameter("@PRStatus",Pro.PRStatus),
                                     new SqlParameter("@CreatedBy",Pro.CreatedBy),
                                     new SqlParameter("@Date",Pro.Date),
                                     //new SqlParameter("@ProjectId",Pro.ProjectId),
                                     //new SqlParameter("@InwardReason",Pro.InwardReason),
                                     //new SqlParameter("@ReceivedPerson",Pro.ReceivedPerson),
                                     //new SqlParameter("@HandoveredPerson",Pro.HandoveredPerson)
                                  };
                result = _DBClass.ExecuteNonQueryWithParameter("[prd].[GetOutput]", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public DataTable GetUsageTypeByProject(int ProjectId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@ProjectId",ProjectId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Consume].[GetUsageTypeByProject]", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }

        public DataTable GetFromByOutWardCheckList(int lineId, int ProjectId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@LineId",lineId),
                                          new SqlParameter("@ProjectId",ProjectId)
                                          //new SqlParameter("@MachineId",MachineId)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Consume.GetFormByOutWard", parms);
            }
            catch (Exception)
            {

                throw;
            }



            return dt;
        }

        public DataTable GetFromByWipOutWardCheckList(int RackId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] parms ={
                                          //new SqlParameter("@LineId",lineId),
                                          new SqlParameter("@RackId",RackId)
                                          //new SqlParameter("@RackSubId",RackSubId),
                                          //new SqlParameter("@StageId",StageId)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Wip].[GetFormByOutWard]", parms);
            }
            catch (Exception)
            {

                throw;
            }



            return dt;
        }

        public List<Shift> GetShift()
        {
            List<Shift> listShift = new List<Shift>();
            DataTable dt = new DataTable();
            try
            {
                dt = _DBClass.ExecuteProcedureForDataTable("Consume.GetShift");
                foreach (DataRow dr in dt.Rows)
                {
                    listShift.Add(new Shift { ShiftId = Convert.ToInt16(dr[0]), ShiftName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listShift;
        }

        public int InsertOutWardCheckList(DataTable dtChecklist, string userId, int linId,int ProjectId,int ShiftId, string ShiftLeader, string MaterialLeader, string ReceivedBy, int ModelId,DateTime Date)
        {
            int i = 0;

            try
            {
                SqlParameter[] parmeters ={
                                         new SqlParameter("@Checklist",dtChecklist),
                                         new SqlParameter("@Createdby",userId),
                                         new SqlParameter("@LineId",linId),
                                         new SqlParameter("@ProjectId",ProjectId),
                                         new SqlParameter("@ShiftId",ShiftId),
                                         new SqlParameter("@ShiftLeader",ShiftLeader),
                                         new SqlParameter("@MaterialLeader",MaterialLeader),
                                         new SqlParameter("@ReceivedBy",ReceivedBy),
                                         new SqlParameter("@ModelId",ModelId),
                                         new SqlParameter("@Date",Date)
                                     };

                i = _DBClass.ExecuteNonQueryWithParameter("Consume.InsertBulkOutWardCheckList", parmeters);
            }
            catch (Exception)
            {

                throw;
            }


            return i;
        }

        public int InsertWipOutWardCheckList(DataTable dtChecklist, string userId, int linId, int ProjectId, int ShiftId, DateTime Date, string ReceivedPerson, string HandoveredPerson)
        {
            int i = 0;

            try
            {
                SqlParameter[] parmeters ={
                                         new SqlParameter("@Checklist",dtChecklist),
                                         new SqlParameter("@Createdby",userId),
                                         new SqlParameter("@LineId",linId),
                                         new SqlParameter("@ProjectId",ProjectId),
                                         new SqlParameter("@ShiftId",ShiftId),
                                         //new SqlParameter("@ShiftLeader",ShiftLeader),
                                         
                                         //new SqlParameter("@ModelId",ModelId),
                                         new SqlParameter("@Date",Date), 
                                         new SqlParameter("@ReceivedPerson",ReceivedPerson),
                                         new SqlParameter("@HandoveredPerson",HandoveredPerson),
                                     };

                i = _DBClass.ExecuteNonQueryWithParameter("[Wip].[InsertBulkOutWardCheckList]", parmeters);
            }
            catch (Exception)
            {

                throw;
            }


            return i;
        }



        public DataTable GetParameterOutWardCheckList(string FromDate, string ToDate, int LineId, int shiftId, int ProjectId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparam ={

                           new SqlParameter( "@Date", FromDate),
                           new SqlParameter( "@ToDate", ToDate),
                                               new SqlParameter("@LineId",LineId),
                                               new SqlParameter("@ShiftId",shiftId),
                                               new SqlParameter("@ProjectId",ProjectId)
               };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Consume.Rpt_getParameterOutWardCheckList", sqlparam);

            }
            catch (Exception)
            {

                throw;
            }

            return dt;

        }

        public DataTable GetParameterOutWardCheckList2(string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparam ={

                           new SqlParameter( "@Date", FromDate),
                           new SqlParameter( "@ToDate", ToDate)
               };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Consume.Rpt_getParameterOutWardCheckList2", sqlparam);

            }
            catch (Exception)
            {

                throw;
            }

            return dt;

        }

        public DataTable GetParameterWipOutWardCheckList(string FromDate, string ToDate, int LineId,int ProjectId, int shiftId, int RackId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparam ={

                           new SqlParameter( "@Date", FromDate),
                           new SqlParameter( "@ToDate", ToDate),
                                               new SqlParameter("@LineId",LineId),
                                                new SqlParameter("@ProjectId",ProjectId),
                                               new SqlParameter("@ShiftId",shiftId),
                                               new SqlParameter("@RackId",RackId),
                                               //new SqlParameter("@RackSubId",RackSubId),
                                               //new SqlParameter("@StageId",StageId)
               };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Wip].[Rpt_getParameterOutWardCheckList]", sqlparam);

            }
            catch (Exception)
            {

                throw;
            }

            return dt;

        }

        public DataTable GetSkillMappingData(int ProjectModelId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] SP =
            {
                new SqlParameter("@ProjectModelId",ProjectModelId),

            };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Skill].[GetSkillMappingData]", SP);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetPhysicalStockHistory()
        {
            DataTable dt = new DataTable();

            try
            {
               

                dt = _DBClass.ExecuteProcedureForDataTable("Consume.GetPhysicalStockHistory");

            }
            catch (Exception)
            {

                throw;
            }

            return dt;

        }

        public DataTable GetWipPhysicalStockHistory()
        {
            DataTable dt = new DataTable();

            try
            {


                dt = _DBClass.ExecuteProcedureForDataTable("[Wip].[GetPhysicalStockHistory]");

            }
            catch (Exception)
            {

                throw;
            }

            return dt;

        }

        public DataTable GetPhysicalStockHistoryForInWard()
        {
            DataTable dt = new DataTable();

            try
            {


                dt = _DBClass.ExecuteProcedureForDataTable("[Wip].[GetPhysicalStockHistoryForInWard]");

            }
            catch (Exception)
            {

                throw;
            }

            return dt;

        }

        public DataTable GetRptFinalExamSummary()
        {
            DataTable dt = new DataTable();

            try
            {


                dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[RptFinalExamSummary]");

            }
            catch (Exception)
            {

                throw;
            }

            return dt;

        }

    }
}
