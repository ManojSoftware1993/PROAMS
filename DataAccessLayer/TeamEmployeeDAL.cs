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
    public class TeamEmployeeDAL
    {
        DBClass _DBClass;
        public TeamEmployeeDAL()
        {
            _DBClass = DBClass.GetInstance();
        }
        public DataTable GetIdByTeamEmp(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@id",id),
                                         
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].GetIdbyEmpDetails", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public DataTable GetTeamEmployee(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@LineId",line),
                                         new SqlParameter("@EmployeeId",EmployeeId),
                                         new SqlParameter("@CategoryId",categoryId),
                                         new SqlParameter("@ShiftId",shiftId),
                                         new SqlParameter("@IsActive",isActive)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetMasterEmployee]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public DataTable GetDLMasterEmpDetails(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@LineId",line),
                                         new SqlParameter("@EmployeeId",EmployeeId),
                                         new SqlParameter("@CategoryId",categoryId),
                                         new SqlParameter("@ShiftId",shiftId),
                                         new SqlParameter("@IsActive",isActive)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLMasterEmpDetails]", pamar);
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


        public DataTable GetDLMasterEmpDetailsForpending(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@LineId",line),
                                         new SqlParameter("@EmployeeId",EmployeeId),
                                         new SqlParameter("@CategoryId",categoryId),
                                         new SqlParameter("@ShiftId",shiftId),
                                         new SqlParameter("@IsActive",isActive)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLMasterEmpDetailsForpending]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetDLMasterEmpDetailsForFinishMail(int line, string EmployeeId, int categoryId, int shiftId, bool isActive)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@LineId",line),
                                         new SqlParameter("@EmployeeId",EmployeeId),
                                         new SqlParameter("@CategoryId",categoryId),
                                         new SqlParameter("@ShiftId",shiftId),
                                         new SqlParameter("@IsActive",isActive)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLMasterEmpDetailsForFinishMail]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable OPManagementPerformanceDashBoardReport(string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@FromDate",FromDate),
                                         new SqlParameter("@ToDate",ToDate)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[OPManagementPerformanceDashBoardReport]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetomsAttedanceDashboardReport(int line, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                          new SqlParameter("@Line",line),
                                         new SqlParameter("@FromDate",FromDate),
                                         new SqlParameter("@ToDate",ToDate)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetomsAttedanceDashboardReport]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetomsAttedanceDashboardReportShiftB(int line, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                          new SqlParameter("@Line",line),
                                         new SqlParameter("@FromDate",FromDate),
                                         new SqlParameter("@ToDate",ToDate)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetomsAttedanceDashboardReportShiftB]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetomsAttendanceDailyReportPerEmployeeForDownloadShiftB(int line, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                          new SqlParameter("@Line",line),
                                         new SqlParameter("@FromDate",FromDate),
                                         new SqlParameter("@ToDate",ToDate)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetomsAttendanceDailyReportPerEmployeeForDownloadShiftB]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetomsAttedanceDashboardReportForDownload(int line, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                          new SqlParameter("@Line",line),
                                         new SqlParameter("@FromDate",FromDate),
                                         new SqlParameter("@ToDate",ToDate)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetomsAttendanceDailyReportPerEmployeeForDownload]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetomsAttedanceDashboardReportPerEmployee(string EmpId, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                          new SqlParameter("@EmpId",EmpId),
                                         new SqlParameter("@FromDate",FromDate),
                                         new SqlParameter("@ToDate",ToDate)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetomsAttendanceDailyReportPerEmployee]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetomsAttedanceDashboardReportPerEmployeeShiftB(string EmpId, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                          new SqlParameter("@EmpId",EmpId),
                                         new SqlParameter("@FromDate",FromDate),
                                         new SqlParameter("@ToDate",ToDate)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetomsAttendanceDailyReportPerEmployeeShiftB]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetDLMasterEmpDetailsForFinish(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@LineId",line),
                                         new SqlParameter("@EmployeeId",EmployeeId),
                                         new SqlParameter("@CategoryId",categoryId),
                                         new SqlParameter("@ShiftId",shiftId),
                                         new SqlParameter("@IsActive",isActive)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLMasterEmpDetailsForFinish]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetDLMasterEmpDetailsMultiskillForPending(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@LineId",line),
                                         new SqlParameter("@EmployeeId",EmployeeId),
                                         new SqlParameter("@CategoryId",categoryId),
                                         new SqlParameter("@ShiftId",shiftId),
                                         new SqlParameter("@IsActive",isActive)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLMasterEmpDetailsMultiskillForPending]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetDLMasterEmpDetailsMultiSkillForFinish(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@LineId",line),
                                         new SqlParameter("@EmployeeId",EmployeeId),
                                         new SqlParameter("@CategoryId",categoryId),
                                         new SqlParameter("@ShiftId",shiftId),
                                         new SqlParameter("@IsActive",isActive)
                                     };

                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLMasterEmpDetailsMultiSkillForFinish]", pamar);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetDLMasterEmpDetailsForFail()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("Tem.GetDLMasterEmpDetailsForFail");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public int UpdateDLRetraining(TeamEmployee dtTeamEmployee, string CreatedBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@Id",dtTeamEmployee.Id),
                                         //new SqlParameter("@EmpName",dtTeamEmployee.EmpName),
                                         //new SqlParameter("@IdNo",dtTeamEmployee.IdNo),
                                         //new SqlParameter("@DateofJoining",dtTeamEmployee.DateofJoiningg),
                                         //new SqlParameter("@Basic",dtTeamEmployee.Basic),
                                         //new SqlParameter("@SopVideos",dtTeamEmployee.SopVideos),
                                         new SqlParameter("@OnJobTraining",dtTeamEmployee.OnJobTraining),
                                         //new SqlParameter("@ARRTestResult",dtTeamEmployee.ARRTestResult),
                                         //new SqlParameter("@Line",dtTeamEmployee.LineId),
                                         new SqlParameter("@Stage",dtTeamEmployee.StageId),
                                          new SqlParameter("@ModuleId",dtTeamEmployee.ModuleId),
                                          new SqlParameter("@StationId",dtTeamEmployee.StationId),
                                          new SqlParameter("@SectionId",dtTeamEmployee.SectionId),
                                          new SqlParameter("@CategoryId",dtTeamEmployee.CategoryId),
                                         new SqlParameter("@TrainingDaysId",dtTeamEmployee.TrainingId),
                                         new SqlParameter("@TrainingDaysIdd",dtTeamEmployee.TrainingIdd),
                                         new SqlParameter("@OjtDistribution",dtTeamEmployee.OjtDistribution),
                                          //new SqlParameter("@SectionId",dtTeamEmployee.SectionId),
                                          
                                          //new SqlParameter("@SectionId",dtTeamEmployee.SectionId),
                                          //new SqlParameter("@IsActive",dtTeamEmployee.IsActive),
                                          //new SqlParameter("@VideoFilePath",dtTeamEmployee.DirectPath),
                                          //new SqlParameter ("@ImagePath",dtTeamEmployee.Image),
                                         new SqlParameter("@CreatedBy",CreatedBy),
                                         new SqlParameter("@ShiftId",dtTeamEmployee.ShiftId),
                                         new SqlParameter("@WeekoffId",dtTeamEmployee.WeekoffId),
                                         new SqlParameter("@ShopfloorTraining",dtTeamEmployee.ShopfloorTraining),
                                         new SqlParameter("@FiveSTraining",dtTeamEmployee.FiveSTraining),
                                         new SqlParameter("@ESDTraining",dtTeamEmployee.ESDTraining),
                                         new SqlParameter("@SafetyTraining",dtTeamEmployee.SafetyTraining),
                                         new SqlParameter("@CustomerMILTraining",dtTeamEmployee.CustomerMILTraining),
                                         new SqlParameter("@QualityAlertTraining",dtTeamEmployee.QualityAlertTraining),
                                         new SqlParameter("@ZoneId",dtTeamEmployee.ZoneId),
                                          //new SqlParameter("@OnJobTraining2",dtTeamEmployee.OnJobTraining2),
                                          new SqlParameter("@SopTheory",dtTeamEmployee.SopTheory),
                                          new SqlParameter("@DayId",dtTeamEmployee.DayId),
                                           new SqlParameter("@SopTraining",dtTeamEmployee.SopTraining),
                                           new SqlParameter("@SopTraining2",dtTeamEmployee.SopTraining2)
                                            //new SqlParameter("@SOPAssessmentMarks",dtTeamEmployee.SOPAssessmentMarks),
                                            //new SqlParameter("@WorkAssessmentMarks",dtTeamEmployee.WorkAssessmentMarks),
                                            //new SqlParameter("@CycleAssessment",dtTeamEmployee.CycleAssessment)

                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("[Tem].[UpdateDLRetraining]", parms);


            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public int InsertTeamEmployee(TeamEmployee objTemEmp)
        {
            int result = 0;
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@EmployeeId",objTemEmp.EmployeeId),
                                          new SqlParameter("@EmployeeName",objTemEmp.EmployeeName),
                                          new SqlParameter("@MobileNumber",objTemEmp.MobileNumber),
                                          new SqlParameter("@BusPoint",objTemEmp.BusPoint),
                                          new SqlParameter("@DateofJoin",objTemEmp.DateofJoin),
                                          new SqlParameter("@Qualification",objTemEmp.Qualification),
                                          new SqlParameter("@Experience",objTemEmp.Experience),
                                          new SqlParameter("@LineId",objTemEmp.LineId),
                                          new SqlParameter("@Category",objTemEmp.CategoryId),
                                          new SqlParameter("@Machine",objTemEmp.Machine),
                                          new SqlParameter("@Project",objTemEmp.Project),
                                          new SqlParameter("@Shift",objTemEmp.ShiftId),
                                          new SqlParameter("@ReportId",objTemEmp.ReportToId),
                                          new SqlParameter("@CreatedBy",objTemEmp.CreatedBy),
                                       

                                    };
                result = _DBClass.ExecuteNonQueryWithParameter("[Tem].[InsetTeamEmployee]", param);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }
        public int UpdateTeamEmployee(TeamEmployee objTeamEmp, string Query)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@id",objTeamEmp.Id),
                                         new SqlParameter("@EmployeeId",objTeamEmp.EmployeeId),
                                          new SqlParameter("@EmployeeName",objTeamEmp.EmployeeName),
                                         new SqlParameter("@MobileNumber",objTeamEmp.MobileNumber),
                                         new SqlParameter("@BusPoint",objTeamEmp.BusPoint),
                                         new SqlParameter("@DateofJoin",objTeamEmp.DateofJoin),
                                         new SqlParameter("@Qualification",objTeamEmp.Qualification),
                                         new SqlParameter("@Experience",objTeamEmp.Experience),
                                         new SqlParameter("@ModidfiedBy",objTeamEmp.CreatedBy),
                                         new SqlParameter("@IsActive",objTeamEmp.IsActive),
                                         new SqlParameter("@LineId",objTeamEmp.LineId),
                                         new SqlParameter("@Category",objTeamEmp.CategoryId),
                                         new SqlParameter("@Machine",objTeamEmp.Machine),
                                         new SqlParameter("@Project",objTeamEmp.Project),
                                         new SqlParameter("@ShiftId",objTeamEmp.ShiftId),
                                         new SqlParameter("@ReportId",objTeamEmp.ReportToId),
                                         new SqlParameter("@Query",Query)

                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("[Tem].[UpdateTeamEmployee]", parms);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }
        public int InsertBultTeamEmployee(DataTable dtTeamEmployee, string createdBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@MasterEmployeelist",dtTeamEmployee),
                                         new SqlParameter("@CreatedBy",createdBy),

                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("[Tem].[InsetBulkTeamEmployee]", parms);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }
        public int InsertBultDLTeamEmployee(DataTable dtTeamEmployee, string createdBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@MasterDLEmployeelist",dtTeamEmployee),
                                         new SqlParameter("@CreatedBy",createdBy),

                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("[Tem].[InsetBulkDLTeamEmployee]", parms);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }
        public List<Shift> GetShift()
        {
            List<Shift> listShift = new List<Shift>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("Tem.GetShift");
                foreach (DataRow dr in dt.Rows)
                {
                    listShift.Add(new Shift { ShiftId = Convert.ToInt16(dr[0].ToString()), ShiftName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listShift;
        }

        public List<Weekoff> GetWeekoff()
        {
            List<Weekoff> listWeekoff = new List<Weekoff>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("Tem.GetWeekoff");
                foreach (DataRow dr in dt.Rows)
                {
                    listWeekoff.Add(new Weekoff { WeekoffId = Convert.ToInt16(dr[0].ToString()), WeekoffName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listWeekoff;
        }

        public List<Category> GetCategory()
        {
            List<Category> listCategory = new List<Category>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetCategory]");
                foreach (DataRow dr in dt.Rows)
                {
                    listCategory.Add(new Category { CategoryId = Convert.ToInt16(dr[0].ToString()), CategoryName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listCategory;
        }
        public DataTable GetChoiceByQuestionId(int QuestionId)
        {
            List<Choice> listChoices = new List<Choice>();

            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlParams = {
                                               new SqlParameter("@QuestionId", QuestionId)
                                            };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetChoiceByQuestionId]", sqlParams);
                foreach (DataRow dr in dt.Rows)
                {
                    listChoices.Add(new Choice { ChoiceId = Convert.ToInt32(dr["ChoiceId"]), ChoiceText = dr["ChoiceText"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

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

        public DataTable GetModelByProject(int ProjectId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@ProjectId",ProjectId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Consume].[GetModelNoByProject]", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }

        public DataTable GetStagesByRack(int RackId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@RackId",RackId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Wip].[GetStagesByRack]", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }

        public DataTable GetSubRackByRack(int RackId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@RackId",RackId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Wip].[GetSubRackByRack]", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }

        public DataTable GetRackByLine(int LineId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@LineId",LineId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Wip].[RackByLine]", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }

        public DataTable GetModuleBySection(int SectionId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@SectionId",SectionId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Team].[GetModulesBySection]", sqlparams);
            }
            catch (Exception)
            {
                throw;
            }
            return dt;
        }

        public DataTable GetStationByModule(int ModuleId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@ModuleId",ModuleId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Team].[GetStationByModule]", sqlparams);
            }
            catch (Exception)
            {
                throw;
            }
            return dt;
        }

        public DataTable GetCategoryByStation(int StationId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@StationId",StationId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Team].[GetCategoryByStation]", sqlparams);
            }
            catch (Exception)
            {
                throw;
            }
            return dt;
        }

        public DataTable GetPdfByModule(int ModuleId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@ModuleId",ModuleId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Team].[GetMasterPPT]", sqlparams);
            }
            catch (Exception)
            {
                throw;
            }
            return dt;
        }

        public DataTable GetStageByModule(int ModuleId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@ModuleId",ModuleId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetStageByModule]", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }

        public DataTable GetModuleByLine(int LineId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@LineId",LineId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("prd.GetModuleByLine", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }

        public DataTable GetAnswerByQuestion(int QuestionId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@QuestionId",QuestionId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetAnswerByQuestion]", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }
        public List<Status> GetStatus()
        {
            List<Status> listStatus = new List<Status>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetStatus]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStatus.Add(new Status { StatusId = Convert.ToInt16(dr[0].ToString()), StatusName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listStatus;
        }
        public List<Stage> GetStages()
        {
            List<Stage> listStage = new List<Stage>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetStages]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStage.Add(new Stage { StageId = Convert.ToInt16(dr[0].ToString()), StageName = dr[1].ToString() });
                    //listStage.Add(new Stage {Sta)
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listStage;
        }

        public List<Stage> GetStages2()
        {
            List<Stage> listStage = new List<Stage>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetStages]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStage.Add(new Stage { StageId = Convert.ToInt16(dr[0].ToString()), StageName = dr[1].ToString() });
                    //listStage.Add(new Stage {Sta)
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listStage;
        }

        public List<Category> GetExamCategory()
        {
            List<Category> listStage = new List<Category>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetExamCategory]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStage.Add(new Category { CategoryId = Convert.ToInt16(dr[0].ToString()), CategoryName = dr[1].ToString() });
                    //listStage.Add(new Stage {Sta)
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listStage;
        }

        public DataTable GetChoicesForDisplay()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("dbo.GetChoicesForDisplay");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetImageExamsForDisplay()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("dbo.DisplayForImageExams");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetImageTestForDisplay()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("dbo.DisplayForImageTest");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }


        public DataTable GetExamForDisplay()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("dbo.GetExamForDisplay");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetQuestionsFordisplay()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("dbo.GetQuestionsFordisplay");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetAnswerForDisplay()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("dbo.GetAnswerForDisplay");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public List<Section> GetExamSectionName()
        {
            List<Section> listStage = new List<Section>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetExamSectionName]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStage.Add(new Section { SectionId = Convert.ToInt16(dr[0].ToString()), SectionName = dr[1].ToString() });
                    //listStage.Add(new Stage {Sta)
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listStage;
        }

        public List<Stage> GetExamStageName()
        {
            List<Stage> listStage = new List<Stage>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetExamStageName]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStage.Add(new Stage { StageId = Convert.ToInt16(dr[0].ToString()), StageName = dr[1].ToString() });
                    //listStage.Add(new Stage {Sta)
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listStage;
        }
        public List<Modules> GetExamModuleName()
        {
            List<Modules> listModules = new List<Modules>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetExamModuleName]");
                foreach (DataRow dr in dt.Rows)
                {
                    listModules.Add(new Modules { ModuleId = Convert.ToInt16(dr[0].ToString()), ModuleName = dr[1].ToString() });

                }
            }
            catch (Exception)
            {

                throw;
            }
            return listModules;
        }

        public List<TrainingDays> GetTrainingDays()
        {
            List<TrainingDays> listTrainingDays = new List<TrainingDays>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetTrainingDays]");
                foreach (DataRow dr in dt.Rows)
                {
                    listTrainingDays.Add(new TrainingDays { TrainingId = Convert.ToInt16(dr[0].ToString()), TrainingDay = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listTrainingDays;
        }
        public List<Station> GetStations()
        {
            List<Station> listStation = new List<Station>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetStations]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Station { StationId = Convert.ToInt16(dr[0].ToString()), StationName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }

        public List<Station> GetTeamStations()
        {
            List<Station> listStation = new List<Station>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Team].[GetStations]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Station { StationId = Convert.ToInt16(dr[0].ToString()), StationName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }

        public List<Day> GetDays()
        {
            List<Day> listStation = new List<Day>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetDays]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Day { DayId = Convert.ToInt16(dr[0].ToString()), Days = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }

        public List<Zone> GetZones()
        {
            List<Zone> listStation = new List<Zone>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetZone]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Zone { ZoneId = Convert.ToInt16(dr[0].ToString()), ZoneName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }
        public List<Module> GetModules()
        {
            List<Module> listModule = new List<Module>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetModules]");
                foreach (DataRow dr in dt.Rows)
                {
                    listModule.Add(new Module { ModuleId = Convert.ToInt16(dr[0].ToString()), ModuleName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listModule;
        }

        public List<Module> GetTeamModules()
        {
            List<Module> listModule = new List<Module>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Team].[GetModules]");
                foreach (DataRow dr in dt.Rows)
                {
                    listModule.Add(new Module { ModuleId = Convert.ToInt16(dr[0].ToString()), ModuleName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listModule;
        }

        public List<Category> GetTeamCategory()
        {
            List<Category> listModule = new List<Category>();
            try
            {
                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Team].[GetCategorys]");
                foreach (DataRow dr in dt.Rows)
                {
                    listModule.Add(new Category { CategoryId = Convert.ToInt16(dr[0].ToString()), CategoryName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listModule;
        }

        public DataTable ReportingTo(int categoryId, string ShiftId)
        {

            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@CategoryId",categoryId),
                                          new SqlParameter("@ShiftId",ShiftId)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Tem.GetReportingTo", parms);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public int InsertDLEmployees(TeamEmployee dtTeamEmployee, string CreatedBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@ProjectId",dtTeamEmployee.ProjectId),
                                         new SqlParameter("@EmpName",dtTeamEmployee.EmpName),
                                         new SqlParameter("@IdNo",dtTeamEmployee.IdNo),
                                         new SqlParameter("@DateofJoining",dtTeamEmployee.DateofJoining),
                                         //new SqlParameter("@FiveSTraining",dtTeamEmployee.FiveSTraining),
                                         //new SqlParameter("@ESDTraining",dtTeamEmployee.ESDTraining),
                                         //new SqlParameter("@SafetyTraining",dtTeamEmployee.SafetyTraining),
                                         //new SqlParameter("@SopVideos",dtTeamEmployee.SopVideos),
                                         //new SqlParameter("@OnJobTraining",dtTeamEmployee.OnJobTraining),
                                         //new SqlParameter("@ARRTestResult",dtTeamEmployee.ARRTestResult),
                                         new SqlParameter("@Line",dtTeamEmployee.LineId),
                                         //new SqlParameter("@Station",dtTeamEmployee.Station),
                                         //new SqlParameter("@Stage",dtTeamEmployee.Stage),
                                         //new SqlParameter("@ModuleId",dtTeamEmployee.Module),
                                          //new SqlParameter("@TrainingDaysId",dtTeamEmployee.TrainingId),
                                         //new SqlParameter("@OjtDistribution",dtTeamEmployee.OjtDistribution),
                                       // new SqlParameter("@VideoFilePath",dtTeamEmployee.DirectPath),
                                         new SqlParameter("@CreatedBy",CreatedBy),
                                         new SqlParameter("@Image",dtTeamEmployee.Image)
                                         //new SqlParameter("@Project",dtTeamEmployee.Project.ToUpper()),
                                         //new SqlParameter("@ShiftId",dtTeamEmployee.ShiftId),
                                         //new SqlParameter("@WeekoffId",dtTeamEmployee.WeekoffId)

                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("[Tem].[InsertDLEmployees]", parms);


            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public int InsertDLEmployeesMultiskills(MultiSkill dtTeamEmployee, string CreatedBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@DLEmpId",dtTeamEmployee.DLEmpId),
                                         //new SqlParameter("@SecondOnJobTraining",dtTeamEmployee.SecondOnJobTraining),
                                         //new SqlParameter("@ShopfloorTraining",dtTeamEmployee.ShopfloorTraining),
                                         //new SqlParameter("@FiveSTraining",dtTeamEmployee.FiveSTraining),
                                         //new SqlParameter("@DateofJoining",dtTeamEmployee.DateofJoining),
                                         //new SqlParameter("@FiveSTraining",dtTeamEmployee.FiveSTraining),
                                         //new SqlParameter("@ESDTraining",dtTeamEmployee.ESDTraining),
                                         //new SqlParameter("@SafetyTraining",dtTeamEmployee.SafetyTraining),
                                         //new SqlParameter("@SopVideos",dtTeamEmployee.SopVideos),
                                         //new SqlParameter("@OnJobTraining",dtTeamEmployee.OnJobTraining),
                                         //new SqlParameter("@ARRTestResult",dtTeamEmployee.ARRTestResult),
                                         //new SqlParameter("@Line",dtTeamEmployee.LineId),
                                         //new SqlParameter("@Station",dtTeamEmployee.Station),
                                         //new SqlParameter("@Stage",dtTeamEmployee.Stage),
                                         //new SqlParameter("@ModuleId",dtTeamEmployee.Module),
                                         // new SqlParameter("@TrainingDaysId",dtTeamEmployee.TrainingId),
                                         //new SqlParameter("@OjtDistribution",dtTeamEmployee.OjtDistribution),
                                       // new SqlParameter("@VideoFilePath",dtTeamEmployee.DirectPath),
                                         new SqlParameter("@CreatedBy",CreatedBy),
                                         //new SqlParameter("@Image",dtTeamEmployee.Image),
                                         //new SqlParameter("@Project",dtTeamEmployee.Project.ToUpper()),
                                         //new SqlParameter("@ShiftId",dtTeamEmployee.ShiftId),
                                         //new SqlParameter("@WeekoffId",dtTeamEmployee.WeekoffId)

                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("[Tem].[InsertDLEmployeesMultiskills]", parms);


            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }
        //public DataTable GetDLEmpDetailsByIdForPending(int id)
        //{
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        SqlParameter[] pamar ={
        //                                 new SqlParameter("@id",id),

        //                             };
        //        dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLEmpDetailsByIdForPending]", pamar);
        //    }
        //    catch (Exception)
        //    {

        //        throw;

        //    }
        //    return dt;
        //}

        //public DataTable GetDLEmpDetailsByIdForFinish(int id)
        //{
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        SqlParameter[] pamar ={
        //                                 new SqlParameter("@id",id),

        //                             };
        //        dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLEmpDetailsByIdForFinish]", pamar);
        //    }
        //    catch (Exception)
        //    {

        //        throw;

        //    }
        //    return dt;
        //}

        public DataTable GetDLEmpById(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@id",id),
                                         
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLEmpDetailsById]", pamar);
            }
            catch (Exception)
            {

                throw;

            }
            return dt;
        }

        public DataTable GetDLEmpDetailsByIdForPending(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@id",id),
                                         
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLEmpDetailsByIdForPending]", pamar);
            }
            catch (Exception)
            {

                throw;

            }
            return dt;
        }

        public DataTable GetDLEmpDetailsByIdForFinish(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@id",id),
                                         
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLEmpDetailsByIdForFinish]", pamar);
            }
            catch (Exception)
            {

                throw;

            }
            return dt;
        }

        public DataTable GetDLEmpDetailsByIdForFinishMail(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@id",id),
                                         
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLEmpDetailsByIdForFinishMail]", pamar);
            }
            catch (Exception)
            {

                throw;

            }
            return dt;
        }

        public DataTable GetDLEmpDetailsForMultiSkill(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@id",id),
                                         
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLEmpDetailsForMultiSkill]", pamar);
            }
            catch (Exception)
            {

                throw;

            }
            return dt;
        }

        public DataTable GetDLEmpDetailsByIdNo(string IdNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@IdNo",IdNo),
                                         
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLEmpDetailsByIdNo]", pamar);
            }
            catch (Exception)
            {

                throw;

            }
            return dt;
        }

        public DataTable GetDLEmpMultiskillDetailsByIdNo(string IdNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] pamar ={
                                         new SqlParameter("@IdNo",IdNo),
                                         
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetDLEmpMultiskillDetailsByIdNo]", pamar);
            }
            catch (Exception)
            {

                throw;

            }
            return dt;
        }

        public int UpdateDLEmployees(TeamEmployee dtTeamEmployee, string CreatedBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@Id",dtTeamEmployee.Id),
                                         //new SqlParameter("@EmpName",dtTeamEmployee.EmpName),
                                         //new SqlParameter("@IdNo",dtTeamEmployee.IdNo),
                                         //new SqlParameter("@DateofJoining",dtTeamEmployee.DateofJoiningg),
                                         //new SqlParameter("@Basic",dtTeamEmployee.Basic),
                                         //new SqlParameter("@SopVideos",dtTeamEmployee.SopVideos),
                                         new SqlParameter("@OnJobTraining",dtTeamEmployee.OnJobTraining),
                                         //new SqlParameter("@ARRTestResult",dtTeamEmployee.ARRTestResult),
                                         //new SqlParameter("@Line",dtTeamEmployee.LineId),
                                         new SqlParameter("@Stage",dtTeamEmployee.StageId),
                                          new SqlParameter("@ModuleId",dtTeamEmployee.ModuleId),
                                          new SqlParameter("@StationId",dtTeamEmployee.StationId),
                                          new SqlParameter("@SectionId",dtTeamEmployee.SectionId),
                                          new SqlParameter("@CategoryId",dtTeamEmployee.CategoryId),
                                         new SqlParameter("@TrainingDaysId",dtTeamEmployee.TrainingId),
                                         new SqlParameter("@TrainingDaysIdd",dtTeamEmployee.TrainingIdd),
                                         new SqlParameter("@OjtDistribution",dtTeamEmployee.OjtDistribution),
                                          //new SqlParameter("@SectionId",dtTeamEmployee.SectionId),
                                          
                                          //new SqlParameter("@SectionId",dtTeamEmployee.SectionId),
                                          //new SqlParameter("@IsActive",dtTeamEmployee.IsActive),
                                          //new SqlParameter("@VideoFilePath",dtTeamEmployee.DirectPath),
                                          //new SqlParameter ("@ImagePath",dtTeamEmployee.Image),
                                         new SqlParameter("@CreatedBy",CreatedBy),
                                         new SqlParameter("@ShiftId",dtTeamEmployee.ShiftId),
                                         new SqlParameter("@WeekoffId",dtTeamEmployee.WeekoffId),
                                         new SqlParameter("@ShopfloorTraining",dtTeamEmployee.ShopfloorTraining),
                                         new SqlParameter("@FiveSTraining",dtTeamEmployee.FiveSTraining),
                                         new SqlParameter("@ESDTraining",dtTeamEmployee.ESDTraining),
                                         new SqlParameter("@SafetyTraining",dtTeamEmployee.SafetyTraining),
                                         new SqlParameter("@CustomerMILTraining",dtTeamEmployee.CustomerMILTraining),
                                         new SqlParameter("@QualityAlertTraining",dtTeamEmployee.QualityAlertTraining),
                                         new SqlParameter("@ZoneId",dtTeamEmployee.ZoneId),
                                          //new SqlParameter("@OnJobTraining2",dtTeamEmployee.OnJobTraining2),
                                          new SqlParameter("@SopTheory",dtTeamEmployee.SopTheory),
                                          new SqlParameter("@DayId",dtTeamEmployee.DayId),
                                           new SqlParameter("@SopTraining",dtTeamEmployee.SopTraining),
                                           new SqlParameter("@SopTraining2",dtTeamEmployee.SopTraining2)
                                            //new SqlParameter("@SOPAssessmentMarks",dtTeamEmployee.SOPAssessmentMarks),
                                            //new SqlParameter("@WorkAssessmentMarks",dtTeamEmployee.WorkAssessmentMarks),
                                            //new SqlParameter("@CycleAssessment",dtTeamEmployee.CycleAssessment)

                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("[Tem].[UpdateDLEmpDetails]", parms);


            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }
        public DataTable GetStageById(int ModuleId)
        {
            List<Stage> listStage = new List<Stage>();
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@ModuleId",ModuleId),
                                         
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetStageById]", parms);
                foreach (DataRow dr in dt.Rows)
                {
                    listStage.Add(new Stage { StageId = Convert.ToInt16(dr[0].ToString()), StageName = dr[1].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }



        //QuestionPaper


        public int Exam(DataObjectLayer.Exam ex)
        {
            int result = 0;
            try
            {
                SqlParameter[] sqlParams = {

                                       new SqlParameter("@ExamName", ex.ExamName),
                
                                      new SqlParameter("@CreatedBy",ex.CreatedBy)
                                    };


                result = _DBClass.ExecuteNonQueryWithParameter("[dbo].[InsertExams]", sqlParams);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }

        public int InsertImageExams(DataObjectLayer.Exam ex)
        {
            int result = 0;
            try
            {
                SqlParameter[] sqlParams = {

                                       new SqlParameter("@ExamName", ex.ExamName),
                
                                      new SqlParameter("@CreatedBy",ex.CreatedBy)
                                    };


                result = _DBClass.ExecuteNonQueryWithParameter("[dbo].[InsertImageExams]", sqlParams);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }



        public int InsertQuestion(DataObjectLayer.Question ex)
        {
            int result = 0;
            try
            {
                SqlParameter[] sqlParams = {
                                               new SqlParameter("@ExamId", ex.ExamId),
                                       new SqlParameter("@QuestionText", ex.QuestionText),
                
                                      new SqlParameter("@CreatedBy",ex.CreatedBy)
                                    };


                result = _DBClass.ExecuteNonQueryWithParameter("[dbo].[InsertQuestions]", sqlParams);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }



        public List<Exam> GetExam()
        {
            List<Exam> listStation = new List<Exam>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetExams]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Exam { ExamId = Convert.ToInt32(dr["ExamId"]), ExamName = dr["ExamName"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }

        public List<Exam> GetExamsForBasic()
        {
            List<Exam> listStation = new List<Exam>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetExamsForBasic]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Exam { ExamId = Convert.ToInt32(dr["ExamId"]), ExamName = dr["ExamName"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }


        public List<Exam> GetAssessmentExams()
        {
            List<Exam> listStation = new List<Exam>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetAssessmentExams]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Exam { ExamId = Convert.ToInt32(dr["ExamId"]), ExamName = dr["ExamName"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }

        public List<Exam> GetMultiSkillAssessmentExams()
        {
            List<Exam> listStation = new List<Exam>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetMultiSkillAssessmentExams]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Exam { ExamId = Convert.ToInt32(dr["ExamId"]), ExamName = dr["ExamName"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }

        public List<Exam> GetARRExams()
        {
            List<Exam> listStation = new List<Exam>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[Tem].[GetARRExams]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Exam { ExamId = Convert.ToInt32(dr["ExamId"]), ExamName = dr["ExamName"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }


        public List<Resultt> GetAssessmentResult()
        {
            List<Resultt> listStation = new List<Resultt>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("Tem.GetAssessmentResult");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Resultt { ResultId = Convert.ToInt32(dr["ResultId"]), Result = dr["Result"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }
        //new add
        public List<Section> GetSectionName()
        {
            List<Section> listStation = new List<Section>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetSectionName]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Section { SectionId = Convert.ToInt32(dr["SectionId"]), SectionName = dr["SectionName"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }



        //public List<Exam> GetExam()
        //{
        //    List<Exam> listStation = new List<Exam>();


        //    try
        //    {

        //        DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetExams]");
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            listStation.Add(new Exam { ExamId = Convert.ToInt32(dr["ExamId"]), ExamName = dr["ExamName"].ToString() });
        //        }

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    return listStation;
        //}

        public int InsertAnswer(DataObjectLayer.Answer ex)
        {
            int result = 0;
            try
            {
                SqlParameter[] sqlParams = {
                                               new SqlParameter("@AnswerId", ex.AnswerId),
                                      // new SqlParameter("@AnswerText", ex.AnswerText),
                                       new SqlParameter("@ExamId", ex.ExamId),
                                       new SqlParameter("@QuestionId", ex.QuestionId),
                
                                      new SqlParameter("@CreatedBy",ex.CreatedBy)
                                    };


                result = _DBClass.ExecuteNonQueryWithParameter("[dbo].[InsertAnswer]", sqlParams);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }


        public List<Answer> GetAnswers()
        {
            List<Answer> listStation = new List<Answer>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetAnswers]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Answer { AnswerId = Convert.ToInt32(dr["AnswerId"]), ChoiceText = dr["ChoiceText"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }

        //public List<Choice> GetChoices()
        //{
        //    List<Choice> listStation = new List<Choice>();


        //    try
        //    {

        //        DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetChoices]");
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            listStation.Add(new Choice { ChoiceId = Convert.ToInt32(dr["ChoiceId"]), ChoiceText = dr["ChoiceText"].ToString() });
        //        }

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    return listStation;
        //}

        public List<Question> GetQuestions()
        {
            List<Question> listStation = new List<Question>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetQuestions]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Question { QuestionId = Convert.ToInt32(dr["QuestionId"]), QuestionText = dr["QuestionText"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }



        public int InsertChoices(DataObjectLayer.Choice ex)
        {
            int result = 0;
            try
            {
                SqlParameter[] sqlParams = {
                                               
                                       new SqlParameter("@ChoiceText", ex.ChoiceText),                                      
                                       new SqlParameter("@QuestionId", ex.QuestionId),
                                       new SqlParameter("@ExamId",ex.ExamId),
                                      //new SqlParameter("@AnswerId",ex.AnswerId),
                                      new SqlParameter("@CreatedBy",ex.CreatedBy)
                                      
                                    };


                result = _DBClass.ExecuteNonQueryWithParameter("[dbo].[InsertChoices]", sqlParams);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }


        public List<Choice> GetChoices()
        {
            List<Choice> listStation = new List<Choice>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetChoices]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new Choice { ChoiceId = Convert.ToInt32(dr["ChoiceId"]), ChoiceText = dr["ChoiceText"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }



        public DataTable GetQuestionByExam(int ExamId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@ExamId",ExamId)
                                       };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetQuestionByExam]", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }

        //public DataTable GetStageByModule(int ModuleId)
        //{
        //    DataTable dt = new DataTable();

        //    try
        //    {
        //        SqlParameter[] sqlparams = {
        //                                  new SqlParameter("@ModuleId",ModuleId)
        //                               };
        //        dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetStageByModule]", sqlparams);

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    return dt;

        //}






        public int InsertExamResults(DataObjectLayer.ExamResults ex, string userId, string WrittenBy, string EmpName, string State, string Station)       //
        {
            int result = 0;
            try
            {
                SqlParameter[] sqlParams =
        {
            new SqlParameter("@ExamId", ex.ExamId),
            new SqlParameter("@QuestionId", ex.QuestionId),
            new SqlParameter("@AnswerId", ex.AnswerId),
            new SqlParameter("@ChoiceId", ex.ChoiceId),
            new SqlParameter("@CreatedBy", ex.CreatedBy),
            new SqlParameter("@WrittenBy",WrittenBy),
            new SqlParameter("@EmpName",EmpName),
            new SqlParameter("@State",WrittenBy),
            new SqlParameter("@Station",Station)
        };
                result = _DBClass.ExecuteNonQueryWithParameter("[dbo].[InsertExamResults]", sqlParams);
            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }



        public DataTable RptExamResults(int ExamId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlparams =
        {
            new SqlParameter("@ExamId", ExamId)
        };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[RptExamResults]", sqlparams);
            }
            catch (Exception)
            {
                throw;
            }
            return dt;
        }



        public int InsertBulkExamCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName, int SectionId, int ModuleId, int StationId, int CategoryId)
        {
            int i = 0;
            try
            {
                SqlParameter[] parmeters ={
                                            new SqlParameter("@Checklist",dtChecklist),
                                         
                                        
                                         new SqlParameter("@CreatedBy",userId),
                                         new SqlParameter("@WrittenBy",WrittenBy),
                                          new SqlParameter("@EmpName",EmpName),
                                          new SqlParameter("@SectionId",SectionId),
                                           new SqlParameter("@ModuleId",ModuleId),
                                          new SqlParameter("@StationId",StationId),

                                          new SqlParameter("@CategoryId",CategoryId)
                                         
                                     };
                i = _DBClass.ExecuteNonQueryWithParameter("dbo.InsertBulkExamCheckList", parmeters);

            }
            catch (Exception)
            {

                throw;
            }

            return i;
        }

        public int InsertBulkFACAProdQualityAuditCheckList(DataTable dtChecklist, string userId)
        {
            int i = 0;
            try
            {
                SqlParameter[] sqlparams = {
                                               new SqlParameter("@LaserChecklist",dtChecklist),
                                               new SqlParameter("@CreatedBy",userId)
                                           };
                i = _DBClass.ExecuteNonQueryWithParameter("ipqc.InsertBulkFACAQualityAuditCheckList", sqlparams);
            }
            catch (Exception)
            {

                throw;
            }
            return i;
        }

        public int InsertBulkMultiSkillExamCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName, int SectionId, int ModuleId, int StationId, int CategoryId)
        {
            int i = 0;
            try
            {
                SqlParameter[] parmeters ={
                                            new SqlParameter("@Checklist",dtChecklist),
                                         
                                        
                                         new SqlParameter("@CreatedBy",userId),
                                         new SqlParameter("@WrittenBy",WrittenBy),
                                          new SqlParameter("@EmpName",EmpName),
                                          new SqlParameter("@SectionId",SectionId),
                                           new SqlParameter("@ModuleId",ModuleId),
                                          new SqlParameter("@StationId",StationId),

                                          new SqlParameter("@CategoryId",CategoryId)
                                         
                                     };
                i = _DBClass.ExecuteNonQueryWithParameter("dbo.InsertBulkMultiSkillExamCheckList", parmeters);

            }
            catch (Exception)
            {

                throw;
            }

            return i;
        }

        //public int InsertBulkAssessmentExamCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName)
        //{
        //    int i = 0;
        //    try
        //    {
        //        SqlParameter[] parmeters ={
        //                                    new SqlParameter("@Checklist",dtChecklist),


        //                                 new SqlParameter("@CreatedBy",userId),
        //                                 new SqlParameter("@WrittenBy",WrittenBy),
        //                                  new SqlParameter("@EmpName",EmpName)

        //                             };
        //        i = _DBClass.ExecuteNonQueryWithParameter("[dbo].[InsertBulkAssessmentExamCheckList]", parmeters);

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }

        //    return i;
        //}

        public int InsertBulkAssessmentExamCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName)
        {
            int i = 0;
            try
            {
                SqlParameter[] parmeters ={
                                            new SqlParameter("@Checklist",dtChecklist),
                                         
                                        
                                         new SqlParameter("@CreatedBy",userId),
                                         new SqlParameter("@WrittenBy",WrittenBy),
                                          new SqlParameter("@EmpName",EmpName)
                                         
                                     };
                i = _DBClass.ExecuteNonQueryWithParameter("[dbo].[InsertBulkAssessmentExamCheckList]", parmeters);

            }
            catch (Exception)
            {

                throw;
            }

            return i;
        }

        public int InsertBulkMultiSkillAssessmentExamCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName)
        {
            int i = 0;
            try
            {
                SqlParameter[] parmeters ={
                                            new SqlParameter("@Checklist",dtChecklist),
                                         
                                        
                                         new SqlParameter("@CreatedBy",userId),
                                         new SqlParameter("@WrittenBy",WrittenBy),
                                          new SqlParameter("@EmpName",EmpName)
                                         
                                     };
                i = _DBClass.ExecuteNonQueryWithParameter("[dbo].[InsertBulkMultiSkillAssessmentExamCheckList]", parmeters);

            }
            catch (Exception)
            {

                throw;
            }

            return i;
        }

        public int InsertBulkARRExamsCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName)
        {
            int i = 0;
            try
            {
                SqlParameter[] parmeters ={
                                            new SqlParameter("@Checklist",dtChecklist),
                                         
                                        
                                         new SqlParameter("@CreatedBy",userId),
                                         new SqlParameter("@WrittenBy",WrittenBy),
                                          new SqlParameter("@EmpName",EmpName)
                                         
                                     };
                i = _DBClass.ExecuteNonQueryWithParameter("[dbo].[InsertBulkARRExamsCheckList]", parmeters);

            }
            catch (Exception)
            {

                throw;
            }

            return i;
        }

        public int InsertBulkIMageExamCheckList(DataTable dtChecklist, int ImageExamId, int CategoryId, int SectionId, int StageId, string WrittenBy, string EmpName, string UserId)
        {
            int i = 0;
            try
            {
                SqlParameter[] parmeters ={
                                            new SqlParameter("@Checklist",dtChecklist),
                                         
                                        
                                         new SqlParameter("@ImageExamId",ImageExamId),
                                         new SqlParameter("@CategoryId",CategoryId),
                                          new SqlParameter("@SectionId",SectionId),
                                          new SqlParameter("@StageId",StageId),
                                          new SqlParameter("@WrittenBy",WrittenBy),
                                          new SqlParameter("@EmpName",EmpName),
                                          new SqlParameter("@CreatedBy",UserId)        
                                     };
                i = _DBClass.ExecuteNonQueryWithParameter("dbo.InsertBulkIMageExamCheckList", parmeters);

            }
            catch (Exception)
            {

                throw;
            }

            return i;
        }


        public DataTable GetExamAndQuestionAndAnswer(int ExamId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@ExamId",ExamId)
                                          
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.GetResultsOfExam", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable MailParameterProdQualityAudit(int LineId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlParams = {
                                
                                new SqlParameter("@LineId", LineId)

                             };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.getQualityAuditForFACA", sqlParams);
            }
            catch (Exception)
            {

                throw;
            }

            return dt;
        }

        public DataTable GetParameterFACACheckListQualityAudit()
        {
            DataTable dt = new DataTable();

            try
            {
                //SqlParameter[] sqlParams = {
                                
                //                new SqlParameter("@LineId", LineId)

                //             };
                dt = _DBClass.ExecuteProcedureForDataTable("ipqc.GetParameterFACACheckListQualityAudit");
            }
            catch (Exception)
            {

                throw;
            }

            return dt;
        }

        public DataTable GetTodo(string EmployeeId)
        {

            SqlParameter[] sqlParams = {
                                
                                new SqlParameter("@ApproveId", EmployeeId)

                             };
            DataTable result = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetQualityAuditToTask]", sqlParams);

            return result;
        }

        public DataTable GetQualityAuditOverallFinishTaskByApprovedId(string EmployeeId)
        {

            SqlParameter[] sqlParams = {
                                
                                new SqlParameter("@ApproveId", EmployeeId)

                             };
            DataTable result = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetQualityAuditOverallFinishTaskByApprovedId]", sqlParams);

            return result;
        }

        public DataTable GetFinish(string EmployeeId)
        {

            SqlParameter[] sqlParams = {
                                
                                new SqlParameter("@ApproveId", EmployeeId)

                             };
            DataTable result = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[GetQualityAuditFinishTask]", sqlParams);

            return result;
        }

        public DataTable GetQualityAuditOverallFinishTask()
        {

            //SqlParameter[] sqlParams = {
                                
            //                    new SqlParameter("@ApproveId", EmployeeId)

            //                 };
            DataTable result = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetQualityAuditOverallFinishTask]");

            return result;
        }

        public DataTable ApproveTask(DataTable dtTaskListItem)
        {

            SqlParameter[] sqlParams = {
                                new SqlParameter("@ApproveList",dtTaskListItem)

                             };
            DataTable result = _DBClass.ExecuteProcedureWithParameterForDataTable("[dbo].[QualityAuditApproveTask]", sqlParams);

            return result;
        }

        public int RejectApproval(DataTable dtTaskListItem)
        {
            SqlParameter[] sqlParams = {
                                new SqlParameter("@ApproveList",dtTaskListItem)

                             };
            int result = _DBClass.ExecuteNonQueryWithParameter("[dbo].[QualityRejectTask]", sqlParams);

            return result;
        }

        public int RejectApproval2(DataTable dtTaskListItem)
        {
            SqlParameter[] sqlParams = {
                                new SqlParameter("@ApproveList",dtTaskListItem)

                             };
            int result = _DBClass.ExecuteNonQueryWithParameter("[dbo].[QualityRejectTask2]", sqlParams);

            return result;
        }




        // Image Test


        public int InsertImageTest(DataObjectLayer.ImageTest ex)
        {

            int result = 0;
            try
            {
                SqlParameter[] sqlParams = {
                                       new SqlParameter("@ImageExamId", ex.ImageExamId),       
                                       new SqlParameter("@SNo", ex.SNo),                                      
                                       new SqlParameter("@Description", ex.Description),
                                       new SqlParameter("@Image",ex.Image),
                                       new SqlParameter("@Choices", ex.Choices),
                                      new SqlParameter("@Answer", ex.Answer),
                                      new SqlParameter("@CreatedBy",ex.CreatedBy)
                                      
                                    };


                result = _DBClass.ExecuteNonQueryWithParameter("[dbo].[GetImageTest]", sqlParams);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }


        public DataTable GetBulkIMageExamCheckList(int ImageExamId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@ImageExamId",ImageExamId)
                                          
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.GetResultsOfImageTest", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        //public DataTable GetBulkIMageExamCheckList(int ImageExamId)
        //{
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        SqlParameter[] param ={
        //                                  new SqlParameter("@ImageExamId",ImageExamId)

        //                              };
        //        dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.GetResultsOfImageTest", param);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    return dt;
        //}

        public DataTable HasEmployeeAttemptedTheoryExam(int ExamId, string WrittenBy)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@ExamId",ExamId),
                                          new SqlParameter("@WrittenBy",WrittenBy)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.sp_HasEmployeeAttemptedTheoryExam", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetAssessmentSNo(int ExamId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@ExamId",ExamId)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetAssessmentSNo]", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetMultiSkillAssessmentSNo(int ExamId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@ExamId",ExamId)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[Tem].[GetMultiSkillAssessmentSNo]", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetARRAssessmentSNo(int ExamId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@ExamId",ExamId)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetARRAssessmentSNo", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataSet HasEmployeeAttemptedExams(int TheoryExamId, int ImageExamId, string WrittenBy)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@TheoryExamId",TheoryExamId),
                                          new SqlParameter("@ImageExamId",ImageExamId),
                                          new SqlParameter("@WrittenBy",WrittenBy)
                                      };
                ds = _DBClass.ExecuteProcedureWithParameterForDataSet("dbo.sp_HasEmployeeAttemptedExams", param);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet HasEmployeeAttemptedAssessmentARRExams(int TheoryExamId, int ImageExamId, string WrittenBy)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@AssessmentExamId",TheoryExamId),
                                          new SqlParameter("@ARRExamId",ImageExamId),
                                          new SqlParameter("@WrittenBy",WrittenBy)
                                      };
                ds = _DBClass.ExecuteProcedureWithParameterForDataSet("dbo.sp_HasEmployeeAttemptedAssessmentARRExams", param);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataTable RptExamResultsForEmployee(string WrittenBy)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          
                                          new SqlParameter("@WrittenBy",WrittenBy)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.RptExamResultsForEmployee", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable RptimageExamResultsForEmployee(string WrittenBy)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          
                                          new SqlParameter("@WrittenBy",WrittenBy)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.RptimageExamResultsForEmployee", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable HasEmployeeAttemptedImageExam(int ImageExamId, string WrittenBy)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@ImageExamId",ImageExamId),
                                          new SqlParameter("@WrittenBy",WrittenBy)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.sp_HasEmployeeAttemptedImageExam", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable DisplayForImageTestById(int Idd)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@Idd",Idd)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("dbo.DisplayForImageTestById", param);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }


        public List<ImageExam> GetExamName()
        {
            List<ImageExam> listStation = new List<ImageExam>();


            try
            {

                DataTable dt = _DBClass.ExecuteProcedureForDataTable("[dbo].[GetExamName]");
                foreach (DataRow dr in dt.Rows)
                {
                    listStation.Add(new ImageExam { ImageExamId = Convert.ToInt32(dr["ImageExamId"]), ExamName = dr["ExamName"].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return listStation;
        }

        public DataTable GetMeterialForDisplay()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("Consume.GetMeterialForDisplay");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetInWardForDisplay()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("Consume.GetInward");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetproductionOutputForDisplay()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("prd.GetOutput");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetWipInWardForDisplay()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("Wip.GetInward");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        // Multi Skill Hemanth
        public DataTable GetMultiSkillReport()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _DBClass.ExecuteProcedureForDataTable("Tem.GetMultiSkillReport");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }


        public DataTable GetDLEmpMultiskillDetailsById(int DLEmpId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@Id",DLEmpId)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Tem.GetDLEmpMultiskillDetailsById", param);
                if (dt.Rows.Count > 0)
                {
                    byte[] imageData = dt.Rows[0]["Image"] as byte[];
                    if (imageData != null)
                    {
                        // use imageData (e.g., convert to base64 string)
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetDLEmpMultiskillDetailsByIdForPending(int DLEmpId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@Id",DLEmpId)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Tem.GetDLEmpMultiskillDetailsByIdForPending", param);
                if (dt.Rows.Count > 0)
                {
                    byte[] imageData = dt.Rows[0]["Image"] as byte[];
                    if (imageData != null)
                    {
                        // use imageData (e.g., convert to base64 string)
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public DataTable GetDLEmpMultiskillDetailsByIdForFinish(int DLEmpId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param ={
                                          new SqlParameter("@Id",DLEmpId)
                                      };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("Tem.GetDLEmpMultiskillDetailsByIdForFinish", param);
                if (dt.Rows.Count > 0)
                {
                    byte[] imageData = dt.Rows[0]["Image"] as byte[];
                    if (imageData != null)
                    {
                        // use imageData (e.g., convert to base64 string)
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        //Multi Skill

        public int InsertDLEmployeesMultiskills(TeamEmployee dtTeamEmployee, string CreatedBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms ={
                                         
                                        new SqlParameter("@DLEmpId", dtTeamEmployee.Id),
                                        new SqlParameter("@SecondSopTraining", dtTeamEmployee.SecondSopTraining),
                                        new SqlParameter("@SecondSopTraining2", dtTeamEmployee.SecondSopTraining2),
                                        new SqlParameter("@SecondSectionId", dtTeamEmployee.SecondSectionId),
                                        new SqlParameter("@SecondModuleId", dtTeamEmployee.SecondModuleId),
                                        new SqlParameter("@SecondStationId", dtTeamEmployee.SecondStationId),
                                        new SqlParameter("@SecondCategoryId", dtTeamEmployee.SecondCategoryId),
                                        new SqlParameter("@SecondTrainingDaysId", dtTeamEmployee.SecondTrainingDaysId),
                                        new SqlParameter("@SecondCableCuttingMarks", dtTeamEmployee.SecondCableCuttingMarks),
                                        new SqlParameter("@SecondSOPAssessmentMarks", dtTeamEmployee.SecondSOPAssessmentMarks),
                                        new SqlParameter("@SecondWorkAssessmentMarks", dtTeamEmployee.SecondWorkAssessmentMarks),
                                        new SqlParameter("@SecondCycleAssessment", dtTeamEmployee.SecondCycleAssessment),
                                        new SqlParameter("@ThirdSopTraining", dtTeamEmployee.ThirdSopTraining),
                                        new SqlParameter("@ThirdSopTraining2", dtTeamEmployee.ThirdSopTraining2),
                                        new SqlParameter("@ThirdSectionId", dtTeamEmployee.ThirdSectionId),
                                        new SqlParameter("@ThirdModuleId", dtTeamEmployee.ThirdModuleId),
                                        new SqlParameter("@ThirdStationId", dtTeamEmployee.ThirdStationId),
                                        new SqlParameter("@ThirdCategoryId", dtTeamEmployee.ThirdCategoryId),
                                        new SqlParameter("@ThirdTrainingDaysId", dtTeamEmployee.ThirdTrainingDaysId),
                                        new SqlParameter("@ThirdCableCuttingMarks", dtTeamEmployee.ThirdCableCuttingMarks),
                                        new SqlParameter("@ThirdSOPAssessmentMarks", dtTeamEmployee.ThirdSOPAssessmentMarks),
                                        new SqlParameter("@ThirdWorkAssessmentMarks", dtTeamEmployee.ThirdWorkAssessmentMarks),
                                        new SqlParameter("@ThirdCycleAssessment", dtTeamEmployee.ThirdCycleAssessment),
                                        new SqlParameter("@CreatedBy", dtTeamEmployee.CreatedBy),


                                         

                                     };
                result = _DBClass.ExecuteNonQueryWithParameter("[Tem].[InsertDLEmployeesMultiskills]", parms);


            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }






    }
}
