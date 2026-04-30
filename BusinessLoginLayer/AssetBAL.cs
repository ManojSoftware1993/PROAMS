using DataAccessLayer;
using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
//using DataAccessLayer;

namespace BusinessLoginLayer
{

    public class AssetBAL
    {
        AssetDAL _objAsset = new AssetDAL();
        DBClass _DBClass;
        public AssetBAL()
        {
            _DBClass = DBClass.GetInstance();
        }
        public List<ProjectModel> GetProjectModel()
        {
            List<ProjectModel> ListProjectModel = new List<ProjectModel>();
            try
            {
                DataTable dt = _DBClass.ExecuteQueryForDataTable("Skill.GetProjectModel");
                foreach (DataRow dr in dt.Rows)
                {
                    ListProjectModel.Add(new ProjectModel { ProjectModelId = Convert.ToInt32(dr[0]), ProjectModelName = dr[1].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return ListProjectModel;
        }
        public DataTable GetAsset()
        {
            return _objAsset.GetAsset();
        }
        public DataTable InsertAsset( Asset asset )
        {
            return _objAsset.InsertAsset( asset );
        }
        public int InsertBulkAssets( DataTable dtAsset,string CreatedBy )
        {
            return _objAsset.InsertBulkAssets( dtAsset,CreatedBy );
        }
        public int InsertBulkImageTestChecklist(DataTable dtListAsset, string CreatedBy)
        {
            try
            {
                return _objAsset.InsertBulkImageTestChecklist( dtListAsset,CreatedBy );
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public int InsertVideo(string Name, string Format, string FilePath, int Size, string CreatedBy)
        {
            return _objAsset.InsertVideo(Name, Format, FilePath, Size, CreatedBy);
        }
       
        public DataTable UpdateAsset( Asset objAsset,string Query )
        {
            return _objAsset.UpdateAssets( objAsset,Query );
        }
        public List<Line> GetLine()
        {
            return _objAsset.GetLine();
        }
        public List<Line> GetIPQCLine()
        {
            try
            {
                return _objAsset.GetIPQCLine();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
       
        public List<omsLine> GetOmsLine()
        {
            return _objAsset.GetOmsLine();

        }
        public List<DLEmpDetails> GetDLEmpDetails()
        {
            try
            {
                return _objAsset.GetDLEmpDetails();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public List<ProductionTeam> GetTeam()
        {
            try
            {
                return _objAsset.GetTeam();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public List<Project> GetTeamProject()
        {
            try
            {
                return _objAsset.GetTeamProject();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataSet DashBoard()
        {
            return _objAsset.DashBoard();
        }
        public DataTable GetExam()
        {
            return _objAsset.GetExam();
        }
        public List<Project> GetProject()
        {
            try
            {
                return _objAsset.GetProject();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public List<Rackk> GetRack()
        {
            try
            {
                return _objAsset.GetRack();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public List<Approval> GetApproval()
        {
            try
            {
                return _objAsset.GetApproval();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public List<UsageType> GetUsageType()
        {
            try
            {
                return _objAsset.GetUsageType();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public int InsertMaterial(MeterialDescription Pro)
        {
            try
            {
                return _objAsset.InsertMaterial(Pro);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public int InsertInward(Inward Pro)
        {
            try
            {
                return _objAsset.InsertInward(Pro);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public int InsertWipInward(WipInward Pro)
        {
            try
            {
                return _objAsset.InsertWipInward(Pro);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public int InsertProductionOutputInward(ProductionOutput Pro)
        {
            try
            {
                return _objAsset.InsertProductionOutputInward(Pro);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetFromByOutWardCheckList(int lineId, int ProjectId)
        {
            try
            {
                return _objAsset.GetFromByOutWardCheckList(lineId,ProjectId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetFromByWipOutWardCheckList(int RackId)
        {
            try
            {
                return _objAsset.GetFromByWipOutWardCheckList(RackId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public List<Shift> GetShift()
        {
            try
            {
                return _objAsset.GetShift();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public int InsertOutWardCheckList(DataTable dtChecklist, string userId, int linId,int ProjectId,int ShiftId ,string ShiftLeader, string MaterialLeader, string ReceivedBy, int ModelId,DateTime Date)
        {
            try
            {
                return _objAsset.InsertOutWardCheckList(dtChecklist, userId, linId, ProjectId, ShiftId, ShiftLeader, MaterialLeader, ReceivedBy, ModelId, Date);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public int InsertWipOutWardCheckList(DataTable dtChecklist, string userId, int linId, int ProjectId, int ShiftId, DateTime Date, string ReceivedPerson, string HandoveredPerson)
        {
            try
            {
                return _objAsset.InsertWipOutWardCheckList(dtChecklist, userId, linId, ProjectId, ShiftId, Date, ReceivedPerson, HandoveredPerson);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public DataTable GetParameterOutWardCheckList(string FromDate, string ToDate, int LineId, int shiftId, int ProjectId)
        {
            try
            {
                return _objAsset.GetParameterOutWardCheckList(FromDate,ToDate, LineId, shiftId,ProjectId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetParameterOutWardCheckList2(string FromDate, string ToDate)
        {
            try
            {
                return _objAsset.GetParameterOutWardCheckList2(FromDate,ToDate);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetParameterWipOutWardCheckList(string FromDate, string ToDate, int LineId,int ProjectId, int shiftId, int RackId)
        {
            try
            {
                return _objAsset.GetParameterWipOutWardCheckList(FromDate,ToDate, LineId,ProjectId, shiftId,RackId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public DataTable GetSkillMappingData(int ProjectModelId)
        {
            try
            {
                return _objAsset.GetSkillMappingData(ProjectModelId);
            }
            catch (Exception)
            {

                throw;
            }
        }


        //public DataTable GetSkillMappingData(int ProjectModelId)
        //{
        //    try
        //    {
        //        return _objAsset.GetSkillMappingData(ProjectModelId);
        //    }
        //    catch (Exception)
        //    {
                
        //        throw;
        //    }
        //}
        public DataTable GetPhysicalStockHistory()
        {
            try
            {
                return _objAsset.GetPhysicalStockHistory();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetWipPhysicalStockHistory()
        {
            try
            {
                return _objAsset.GetWipPhysicalStockHistory();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetPhysicalStockHistoryForInWard()
        {
            try
            {
                return _objAsset.GetPhysicalStockHistoryForInWard();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetRptFinalExamSummary()
        {
            try
            {
                return _objAsset.GetRptFinalExamSummary();
            }
            catch (Exception)
            {
                
                throw;
            }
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

        //public DataTable GetMeterailByProject(int ProjectId)
        //{
        //    DataTable dt = new DataTable();

        //    try
        //    {
        //        SqlParameter[] sqlparams = {
        //                                  new SqlParameter("@ProjectId",ProjectId)
        //                               };
        //        dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Consume.GetMeterailByProject", sqlparams);

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    return dt;

        //}

        public DataTable GetMeterailByProject(int ProjectId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@ProjectId",ProjectId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Consume].[GetMeterailByProject]", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }

        
        

       
    }
}
