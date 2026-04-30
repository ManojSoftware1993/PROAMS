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
    public class TeamEmployeeBLL
    {
        TeamEmployeeDAL _objTeamEmpDAL = new TeamEmployeeDAL();

        public DataTable GetIdByTeamEmployee(int id)
        {
            return _objTeamEmpDAL.GetIdByTeamEmp(id);
        }

        public DataTable GetTeamEmployee(int line,string EmployeeId,bool isActive,int shiftId,int categoryId)
        {
            return _objTeamEmpDAL.GetTeamEmployee(line,EmployeeId,isActive,shiftId,categoryId);
        }
        public DataTable GetDLMasterEmpDetails(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            return _objTeamEmpDAL.GetDLMasterEmpDetails(line, EmployeeId, isActive, shiftId, categoryId);
        }
        public DataTable GetDLMasterEmpDetailsForpending(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            try
            {
                return _objTeamEmpDAL.GetDLMasterEmpDetailsForpending(line, EmployeeId, isActive, shiftId, categoryId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetDLMasterEmpDetailsForFinishMail(int line, string EmployeeId,  int categoryId, int shiftId,bool isActive)
        {
            try
            {
                return _objTeamEmpDAL.GetDLMasterEmpDetailsForFinishMail(line, EmployeeId,  shiftId, categoryId,isActive);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable OPManagementPerformanceDashBoardReport(string FromDate, string ToDate)
        {
            try
            {
                return _objTeamEmpDAL.OPManagementPerformanceDashBoardReport(FromDate,ToDate);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetomsAttedanceDashboardReport(int line,string FromDate, string ToDate)
        {
            try
            {
                return _objTeamEmpDAL.GetomsAttedanceDashboardReport(line, FromDate, ToDate);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetomsAttedanceDashboardReportShiftB(int line, string FromDate, string ToDate)
        {
            try
            {
                return _objTeamEmpDAL.GetomsAttedanceDashboardReportShiftB(line, FromDate, ToDate);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetomsAttendanceDailyReportPerEmployeeForDownloadShiftB(int line, string FromDate, string ToDate)
        {
            try
            {
                return _objTeamEmpDAL.GetomsAttendanceDailyReportPerEmployeeForDownloadShiftB(line, FromDate, ToDate);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetomsAttedanceDashboardReportForDownload(int line, string FromDate, string ToDate)
        {
            try
            {
                return _objTeamEmpDAL.GetomsAttedanceDashboardReportForDownload(line, FromDate, ToDate);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetomsAttedanceDashboardReportPerEmployee(string EmpId, string FromDate, string ToDate)
        {
            try
            {
                return _objTeamEmpDAL.GetomsAttedanceDashboardReportPerEmployee(EmpId, FromDate, ToDate);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public DataTable GetomsAttedanceDashboardReportPerEmployeeShiftB(string EmpId, string FromDate, string ToDate)
        {
            try
            {
                 return _objTeamEmpDAL.GetomsAttedanceDashboardReportPerEmployeeShiftB(EmpId, FromDate, ToDate);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public DataTable GetDLMasterEmpDetailsForFinish(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            try
            {
                return _objTeamEmpDAL.GetDLMasterEmpDetailsForFinish(line, EmployeeId, isActive, shiftId, categoryId);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable GetDLMasterEmpDetailsMultiskillForPending(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            try
            {
                return _objTeamEmpDAL.GetDLMasterEmpDetailsMultiskillForPending(line, EmployeeId, isActive, shiftId, categoryId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetDLMasterEmpDetailsMultiSkillForFinish(int line, string EmployeeId, bool isActive, int categoryId, int shiftId)
        {
            try
            {
                return _objTeamEmpDAL.GetDLMasterEmpDetailsMultiSkillForFinish(line, EmployeeId, isActive, shiftId, categoryId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public DataTable GetDLMasterEmpDetailsForFail()
        {
            try
            {
                return _objTeamEmpDAL.GetDLMasterEmpDetailsForFail();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public int UpdateDLRetraining(TeamEmployee dtTeamEmployee, string CreatedBy)
        {
            try
            {
                return _objTeamEmpDAL.UpdateDLRetraining(dtTeamEmployee, CreatedBy);
            }
            catch (Exception)
            {
                
                throw;
            }
            

        }

        public int InsertTeamEmployee(TeamEmployee teamEmp)
        {
            return _objTeamEmpDAL.InsertTeamEmployee(teamEmp);
        }
        public int UpdateTeamEmployee(TeamEmployee teamEmp,string query)
        {
            return _objTeamEmpDAL.UpdateTeamEmployee(teamEmp,query);
        }
        public int InsertBulkTeamEmployee(DataTable dtTeamEmp,string createdBy)
        {
            return _objTeamEmpDAL.InsertBultTeamEmployee(dtTeamEmp,createdBy);
        }
        public int InsertBulkDLTeamEmployee(DataTable dtTeamEmp, string createdBy)
        {
            return _objTeamEmpDAL.InsertBultDLTeamEmployee(dtTeamEmp, createdBy);
        }
        
        public List<Shift> GetShift()
        {
            return _objTeamEmpDAL.GetShift();
        }

        public List<Weekoff> GetWeekoff()
        {
            return _objTeamEmpDAL.GetWeekoff();
        }
        public List<Category> GetCategoty()
        {
            return _objTeamEmpDAL.GetCategory();
        }
        public List<Status>GetStatus()
        {
            return _objTeamEmpDAL.GetStatus();
        }
        public List<Stage> GetStages()
        {
            return _objTeamEmpDAL.GetStages();
        }
        public List<Stage> GetStages2()
        {
            try
            {
                return _objTeamEmpDAL.GetStages2();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public List<Category> GetExamCategory()
        {
            try
            {
                return _objTeamEmpDAL.GetExamCategory();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable GetChoicesForDisplay()
        {
            try
            {
                return _objTeamEmpDAL.GetChoicesForDisplay();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetImageTestForDisplay()
        {
            try
            {
                return _objTeamEmpDAL.GetImageTestForDisplay();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetImageExamsForDisplay()
        {
            try
            {
                return _objTeamEmpDAL.GetImageExamsForDisplay();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable GetExamForDisplay()
        {
            try
            {
                return _objTeamEmpDAL.GetExamForDisplay();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetQuestionsFordisplay()
        {
            try
            {
                return _objTeamEmpDAL.GetQuestionsFordisplay();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetAnswerForDisplay()
        {
            try
            {
                return _objTeamEmpDAL.GetAnswerForDisplay();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public List<Section> GetExamSectionName()
        {
            try
            {
                return _objTeamEmpDAL.GetExamSectionName();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public List<Stage> GetExamStageName()
        {
            try
            {
                return _objTeamEmpDAL.GetExamStageName();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<Modules> GetExamModuleName()
        {
            try
            {
                return _objTeamEmpDAL.GetExamModuleName();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public List<Station> GetStations()
        {
            return _objTeamEmpDAL.GetStations();
        }
        public List<Station> GetTeamStations()
        {
            try
            {
             return _objTeamEmpDAL.GetTeamStations();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public List<Day> GetDays()
        {
            try
            {
                return _objTeamEmpDAL.GetDays();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public List<Zone> GetZones()
        {
            try
            {
                return _objTeamEmpDAL.GetZones();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public List<TrainingDays> GetTrainingDays()
        {
            return _objTeamEmpDAL.GetTrainingDays();
        }

        public List<Module> GetModules()
        {
            return _objTeamEmpDAL.GetModules();
        }
        public List<Module> GetTeamModules()
        {
            try
            {
                return _objTeamEmpDAL.GetTeamModules();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public List<Category> GetTeamCategory()
        {
            try
            {
                return _objTeamEmpDAL.GetTeamCategory();
            }
            catch (Exception)
            {
                
                throw;
            }
        }


        public DataTable ReportingTo(int category,string shiftId)
        {
            return _objTeamEmpDAL.ReportingTo(category,shiftId);
        }
        public DataTable GetDLEmpDetailsForMultiSkill(int id)
        {
            try
            {
                return _objTeamEmpDAL.GetDLEmpDetailsForMultiSkill(id);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
       
        public int InsertDLEmployees(TeamEmployee dtTeamEmployee, string CreatedBy)
        {
            return _objTeamEmpDAL.InsertDLEmployees(dtTeamEmployee, CreatedBy);
        }
        public int InsertDLEmployeesMultiskills(MultiSkill dtTeamEmployee, string CreatedBy)
        {
            try
            {
                return _objTeamEmpDAL.InsertDLEmployeesMultiskills(dtTeamEmployee, CreatedBy);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public int UpdateDLEmployees(TeamEmployee dtTeamEmployee, string CreatedBy)
        {
            return _objTeamEmpDAL.UpdateDLEmployees(dtTeamEmployee, CreatedBy);

        }
        public DataTable GetDLEmpById(int id)
        {
            return _objTeamEmpDAL.GetDLEmpById(id);
        }

         public DataTable GetDLEmpDetailsByIdForPending(int id)
        {
            try
            {
              return _objTeamEmpDAL.GetDLEmpDetailsByIdForPending(id);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

         public DataTable GetDLEmpDetailsByIdForFinish(int id)
         {
             try
             {
                 return _objTeamEmpDAL.GetDLEmpDetailsByIdForFinish(id);
             }
             catch (Exception)
             {

                 throw;
             }
         }
        public DataTable GetDLEmpDetailsByIdForFinishMail(int id)
         {
             try
             {
                 return _objTeamEmpDAL.GetDLEmpDetailsByIdForFinishMail(id);
             }
             catch (Exception)
             {
                 
                 throw;
             }
         }
        public DataTable GetDLEmpDetailsByIdNo(string IdNo)
        {
            try
            {
                return _objTeamEmpDAL.GetDLEmpDetailsByIdNo(IdNo);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetDLEmpMultiskillDetailsByIdNo(string IdNo)
        {
            try
            {
                return _objTeamEmpDAL.GetDLEmpMultiskillDetailsByIdNo(IdNo);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetStageById(int ModuleId)
        {
            return _objTeamEmpDAL.GetStageById(ModuleId);
        }


        //Question Paper
        public int Exam(DataObjectLayer.Exam ex)
        {
            return _objTeamEmpDAL.Exam(ex);
        }
        public int InsertImageExams(DataObjectLayer.Exam ex)
        {
            try
            {
                return _objTeamEmpDAL.InsertImageExams(ex);
            }
            catch (Exception)
            {
                
                throw;
            }
        }


        public int InsertQuestion(DataObjectLayer.Question ex)
        {
            return _objTeamEmpDAL.InsertQuestion(ex);
        }

        public List<DataObjectLayer.Exam> GetExam()
        {
            return _objTeamEmpDAL.GetExam();
        }
        public List<Exam> GetExamsForBasic()
        {
            try
            {
                return _objTeamEmpDAL.GetExamsForBasic();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public List<Exam> GetAssessmentExams()
        {
            try
            {
                return _objTeamEmpDAL.GetAssessmentExams();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public List<Exam> GetMultiSkillAssessmentExams()
        {
            try
            {
                return _objTeamEmpDAL.GetMultiSkillAssessmentExams();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public List<Exam> GetARRExams()
        {
            try
            {
                return _objTeamEmpDAL.GetARRExams();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public List<Resultt> GetAssessmentResult()
        {
            try
            {
                return _objTeamEmpDAL.GetAssessmentResult();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        
        public List<DataObjectLayer.Category> GetCategory()
        {
            return _objTeamEmpDAL.GetCategory();
        }


        public DataTable GetChoiceByQuestionId(int QuestionId)
        {
            return _objTeamEmpDAL.GetChoiceByQuestionId(QuestionId);
        }


        public DataTable GetMeterailByProject(int ProjectId)
        {
            try
            {
                return _objTeamEmpDAL.GetMeterailByProject(ProjectId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetModelByProject(int ProjectId)
        {
            try
            {
                return _objTeamEmpDAL.GetModelByProject(ProjectId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetStagesByRack(int RackId)
        {
            try
            {
                return _objTeamEmpDAL.GetStagesByRack(RackId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetSubRackByRack(int RackId)
        {
            try
            {
                 return _objTeamEmpDAL.GetSubRackByRack(RackId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public DataTable GetRackByLine(int LineId)
        {
            try
            {
                return _objTeamEmpDAL.GetRackByLine(LineId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetStageByModule(int ModuleId)
        {
            try
            {
                return _objTeamEmpDAL.GetStageByModule(ModuleId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        //public DataTable GetProdModuleByLine(int LineId)
        //{
        //    try
        //    {
        //        return _objTeamEmpDAL.GetProdModuleByLine(LineId);
        //    }
        //    catch (Exception)
        //    {
                
        //        throw;
        //    }
        //}

        public DataTable GetModuleByLine(int ModuleId)
        {
            try
            {
                return _objTeamEmpDAL.GetModuleByLine(ModuleId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }


        public int InsertAnswer(DataObjectLayer.Answer ex)
        {
            return _objTeamEmpDAL.InsertAnswer(ex);
        }

        public List<DataObjectLayer.Question> GetQuestions()
        {
            return _objTeamEmpDAL.GetQuestions();
        }

        public List<DataObjectLayer.Answer> GetAnswers()
        {
            return _objTeamEmpDAL.GetAnswers();
        }

        public int InsertChoices(DataObjectLayer.Choice ex)
        {
            return _objTeamEmpDAL.InsertChoices(ex);
        }

        public List<DataObjectLayer.Choice> GetChoices()
        {
            return _objTeamEmpDAL.GetChoices();
        }

        public DataTable GetQuestionByExam(int ExamId)
        {
            return _objTeamEmpDAL.GetQuestionByExam(ExamId);
        }
        //public DataTable GetStageByModule(int ModuleId)
        //{
        //    return _objTeamEmpDAL.GetStageByModule(ModuleId);
        //}

        public DataTable GetAnswerByQuestion(int QuestionId)
        {
            return _objTeamEmpDAL.GetAnswerByQuestion(QuestionId);
        }

        public int InsertExamResults(DataObjectLayer.ExamResults ex, string userId, string WrittenBy, string EmpName, string State, string Station)
        {
            return _objTeamEmpDAL.InsertExamResults(ex, userId, WrittenBy, EmpName, State, Station);
        }

        public int InsertBulkExamCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName, int SectionId, int ModuleId, int StationId, int CategoryId)
        {
            try
            {
                return _objTeamEmpDAL.InsertBulkExamCheckList(dtChecklist, userId, WrittenBy, EmpName, SectionId, ModuleId, StationId, CategoryId);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public int InsertBulkFACAProdQualityAuditCheckList(DataTable dtChecklist, string userId)
        {
            try
            {
                return _objTeamEmpDAL.InsertBulkFACAProdQualityAuditCheckList(dtChecklist, userId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public int InsertBulkMultiSkillExamCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName, int SectionId, int ModuleId, int StationId, int CategoryId)
        {
            try
            {
                return _objTeamEmpDAL.InsertBulkMultiSkillExamCheckList(dtChecklist, userId, WrittenBy, EmpName, SectionId, ModuleId, StationId, CategoryId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public int InsertBulkAssessmentExamCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName)
        {
            try
            {
                return _objTeamEmpDAL.InsertBulkAssessmentExamCheckList(dtChecklist, userId, WrittenBy, EmpName);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public int InsertBulkMultiSkillAssessmentExamCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName)
        {
            try
            {
                return _objTeamEmpDAL.InsertBulkMultiSkillAssessmentExamCheckList(dtChecklist, userId, WrittenBy, EmpName);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public int InsertBulkARRExamsCheckList(DataTable dtChecklist, string userId, string WrittenBy, string EmpName)
        {
            try
            {
                return _objTeamEmpDAL.InsertBulkARRExamsCheckList(dtChecklist, userId, WrittenBy, EmpName);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public int InsertBulkIMageExamCheckList(DataTable dtChecklist, int ImageExamId, int CategoryId, int SectionId, int StageId, string WrittenBy, string EmpName, string UsertId)
        {
            try
            {
                return _objTeamEmpDAL.InsertBulkIMageExamCheckList(dtChecklist, ImageExamId, CategoryId, SectionId, StageId, WrittenBy, EmpName, UsertId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public DataTable GetExamAndQuestionAndAnswer(int ExamId  )
        {
            try
            {
                return _objTeamEmpDAL.GetExamAndQuestionAndAnswer(ExamId);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable MailParameterProdQualityAudit(int LineId)
        {
            try
            {
                return _objTeamEmpDAL.MailParameterProdQualityAudit(LineId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetParameterFACACheckListQualityAudit()
        {
            try
            {
                 return _objTeamEmpDAL.GetParameterFACACheckListQualityAudit();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public DataTable GetTodo(string EmployeeId)
        {
            try
            {
                return _objTeamEmpDAL.GetTodo(EmployeeId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
         public DataTable GetQualityAuditOverallFinishTaskByApprovedId(string EmployeeId)
        {
            try
            {
                 return _objTeamEmpDAL.GetQualityAuditOverallFinishTaskByApprovedId(EmployeeId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetFinish(string EmployeeId)
        {
            try
            {
                return _objTeamEmpDAL.GetFinish(EmployeeId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetQualityAuditOverallFinishTask()
        {
            try
            {
                return _objTeamEmpDAL.GetQualityAuditOverallFinishTask();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable ApproveTask(DataTable dtTaskListItem)
        {
            try
            {
                return _objTeamEmpDAL.ApproveTask(dtTaskListItem);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public int RejectApproval(DataTable dtTaskListItem)
        {
            try
            {
                return _objTeamEmpDAL.RejectApproval(dtTaskListItem);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public int RejectApproval2(DataTable dtTaskListItem)
        {
            try
            {
                return _objTeamEmpDAL.RejectApproval2(dtTaskListItem);
            }
            catch (Exception)
            {

                throw;
            }
        }


        //Image Test
        public int InsertImageTest(DataObjectLayer.ImageTest ex)
        {
            return _objTeamEmpDAL.InsertImageTest(ex);
        }

        public DataTable GetBulkIMageExamCheckList(int ImageExamId)
        {
            return _objTeamEmpDAL.GetBulkIMageExamCheckList(ImageExamId);
        }

        //public DataTable GetExamAndQuestionAndAnswer(int ExamId)
        //{
        //    try
        //    {
        //        return _objTeamEmpDAL.GetExamAndQuestionAndAnswer(ExamId);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        public DataTable HasEmployeeAttemptedTheoryExam(int ExamId, string WrittenBy)
        {
            try
            {
                return _objTeamEmpDAL.HasEmployeeAttemptedTheoryExam(ExamId,WrittenBy);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataSet HasEmployeeAttemptedExams(int TheoryExamId,int ImageExamId, string WrittenBy)
        {
            try
            {
                return _objTeamEmpDAL.HasEmployeeAttemptedExams(TheoryExamId,ImageExamId,WrittenBy);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataSet HasEmployeeAttemptedAssessmentARRExams(int TheoryExamId, int ImageExamId, string WrittenBy)
        {
            try
            {
                return _objTeamEmpDAL.HasEmployeeAttemptedAssessmentARRExams(TheoryExamId,ImageExamId,WrittenBy);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetAssessmentSNo(int ExamId)
        {
            try
            {
                return _objTeamEmpDAL.GetAssessmentSNo(ExamId);
            }
            
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetMultiSkillAssessmentSNo(int ExamId)
        {
            try
            {
                return _objTeamEmpDAL.GetMultiSkillAssessmentSNo(ExamId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetARRAssessmentSNo(int ExamId)
        {
            try
            {
             return _objTeamEmpDAL.GetARRAssessmentSNo(ExamId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable RptExamResultsForEmployee( string WrittenBy)
        {
            try
            {
                return _objTeamEmpDAL.RptExamResultsForEmployee(WrittenBy);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable RptimageExamResultsForEmployee(string WrittenBy)
        {
            try
            {
                return _objTeamEmpDAL.RptimageExamResultsForEmployee(WrittenBy);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable HasEmployeeAttemptedImageExam(int ImageExamId, string WrittenBy)
        {
            try
            {
                return _objTeamEmpDAL.HasEmployeeAttemptedImageExam(ImageExamId,WrittenBy);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable DisplayForImageTestById(int Idd)
        {
            try
            {
                return _objTeamEmpDAL.DisplayForImageTestById(Idd);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public List<DataObjectLayer.ImageExam> GetExamName()
        {
            return _objTeamEmpDAL.GetExamName();
        }

        public DataTable GetMeterialForDisplay()
        {
            try
            {
                return _objTeamEmpDAL.GetMeterialForDisplay();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable GetInWardForDisplay()
        {
            try
            {
                return _objTeamEmpDAL.GetInWardForDisplay();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetproductionOutputForDisplay()
        {
            try
            {
                return _objTeamEmpDAL.GetproductionOutputForDisplay();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public DataTable GetWipInWardForDisplay()
        {
            try
            {
                return _objTeamEmpDAL.GetWipInWardForDisplay();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        //Multi Skill Hemanth

        public DataTable GetMultiSkillReport()
        {
            try
            {
                return _objTeamEmpDAL.GetMultiSkillReport();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable GetDLEmpMultiskillDetailsById(int DLEmpId)
        {
            try
            {
                return _objTeamEmpDAL.GetDLEmpMultiskillDetailsById(DLEmpId);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public DataTable GetDLEmpMultiskillDetailsByIdForPending(int DLEmpId)
        {
            try
            {
                return _objTeamEmpDAL.GetDLEmpMultiskillDetailsByIdForPending(DLEmpId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public DataTable GetDLEmpMultiskillDetailsByIdForFinish(int DLEmpId)
        {
            try
            {
                return _objTeamEmpDAL.GetDLEmpMultiskillDetailsByIdForFinish(DLEmpId);
            }
            catch (Exception)
            {
                
                throw;
            }
        }


        //Multi Skill
        public int InsertDLEmployeesMultiskills(TeamEmployee dtTeamEmployee, string CreatedBy)
        {
            return _objTeamEmpDAL.InsertDLEmployeesMultiskills(dtTeamEmployee, CreatedBy);

        }

        

    }

        
}
