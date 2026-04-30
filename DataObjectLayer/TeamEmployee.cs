using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataObjectLayer
{

    public class MultiSkill
    {
        public string CreatedBy { get; set; }
        public int Station { get; set; }
        public List<DLEmpDetails> DLEmpDetailss { get; set; }
        public string Image { get; set; }
        public string Project { get; set; }
        public int DLEmpId { get; set; }
        public int LineId { get; set; }

        public int PageId { get; set; }
        public List<Line> Lines { get; set; }

        public int DayId { get; set; }
        public List<Day> Dayss { get; set; }
        public string EmpName { get; set; }
        public string IdNo { get; set; }
        public DateTime DateofJoining { get; set; }
        public string DateofJoiningg { get; set; }
        public int Basic { get; set; }

        //public int ShopfloorTraining { get; set; }

        //public int CustomerMILTraining { get; set; }

        //public int QualityAlertTraining { get; set; }

        public int Shopfloor { get; set; }

        public int FivesMarks { get; set; }

        public int ESDMarks { get; set; }

        public int SafetyMarks { get; set; }

        public int CustomerMILMarks { get; set; }

        public int QualityAlert { get; set; }
        public int FiveSTraining { get; set; }
        public int SopTheory { get; set; }
        public int SopTheoryMarks { get; set; }

        public int SOPAssessmentMarks { get; set; }

        public int WorkAssessmentMarks { get; set; }

        public int CycleAssessment { get; set; }
        public int SOPExamMarks { get; set; }
        public string SopTheoryResult { get; set; }
        public int OnJobTraining2 { get; set; }
        public int ESDTraining { get; set; }

        public int SafetyTraining { get; set; }
        public int SopVideos { get; set; }
        public int SecondOnJobTraining { get; set; }
        public int ARRTestResult { get; set; }
        public int Line { get; set; }
        public int Stage { get; set; }

        public string stagee { get; set; }
        public int SecondStation { get; set; }
        public bool OjtDistribution { get; set; }
        public int SecondModuleId { get; set; }
        public bool IsActive { get; set; }
        public int SecondStageId { get; set; }
        public int TrainingId { get; set; }
        public int WeekoffId { get; set; }

        public int ShopfloorTraining { get; set; }

        public int CustomerMILTraining { get; set; }

        public int QualityAlertTraining { get; set; }

        //public int ZoneId { get; set; }
        public string WeekoffName { get; set; }
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }

        public int ProjectId { get; set; }
        public List<TrainingDays> TrainingDays { get; set; }
        public List<Module> Modules { get; set; }

        public List<Basic> Basics { get; set; }
        public List<Station> Stations { get; set; }

        public int SecondZoneId { get; set; }

        public List<Zone> Zones { get; set; }

        public List<Project> Projects { get; set; }
        public List<Stage> Stages { get; set; }
        public List<Status> Statuss { get; set; }
        public List<Shift> Shifts { get; set; }
        public List<Weekoff> Weekoffs { get; set; }
    }
    public class DLEmpDetails
    {
        public int DLEmpId { get; set; }

        public string IdNo { get; set; }
        public string EmpName { get; set; }
    }
    public class TeamEmployee
    {
        public int PEBagAssembly { get; set; }

        public int PEBagAssemblyMIL { get; set; }

        public int PEBagAssemblyQuality { get; set; }

        public int ARRSOPProcessMarks { get; set; }
        public int ARRWorkQualityMarks { get; set; }
        public int ARRCycleTimeMarks { get; set; }
        public int CommonAssessmentMarks { get; set; }
        public int Shopfloor { get; set; }

        public int FivesMarks { get; set; }

        public int ESDMarks { get; set; }

        public int SafetyMarks { get; set; }

        public int CustomerMILMarks { get; set; }

        public int QualityAlert { get; set; }
        public int Id { get; set; }
        public string EmployeeId { get; set; }
        public string  EmployeeName { get; set; }
        public string MobileNumber { get; set; }
        public string BusPoint { get; set; }
        public string DateofJoin { get; set; }
        public string Qualification { get; set; }
        public string Experience { get; set; }
        public int CategoryId { get; set; }
        public string Machine { get; set; }
        public string Project { get; set; }
        public int ShiftId { get; set; }
        public int LineId { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public int ReportToId { get; set; }
        public int ProjectId { get; set; }
        public string EmpName { get; set; }
        public string IdNo { get; set; }
        public DateTime DateofJoining { get; set; }

        public string DateofJoiningg { get; set; }
        public int Basic { get; set; }

        public int FiveSTraining { get; set; }

        public int ESDTraining { get; set; }

        public int SafetyTraining { get; set; }
        public int SopVideos { get; set; }
        public int OnJobTraining { get; set; }
        public int ARRTestResult { get; set; }
        public int Line { get; set; }
        public int Stage { get; set; }
        public int Station { get; set; }
        public bool OjtDistribution { get; set; }
        public int ModuleId { get; set; }
        public int StageId { get; set; }
        public int TrainingId { get; set; }
        public int TrainingIdd { get; set; }
        public string DirectPath { get; set; }

        public int StationId { get; set; }
        public int SectionId { get; set; }

        public int SopTraining { get; set; }

        public int SopTraining2 { get; set; }
        public int DayId { get; set; }

        public int SOPExamMarks { get; set; }

        public int SOPAssessmentMarks { get; set; }

        public int WorkAssessmentMarks { get; set; }

        public int CycleAssessment { get; set; }

        public string SopTheoryResult { get; set; }

        public int MyProperty { get; set; }
        public int SopTheory { get; set; }
        public string OnJobTraining2 { get; set; }
        public string Image { get; set; }
        public int WeekoffId { get; set; }

        public int ShopfloorTraining { get; set; }

        public int CustomerMILTraining { get; set; }

        public int QualityAlertTraining { get; set; }

        public int ZoneId { get; set; }
        public string WeekoffName { get; set; }

        //Multi Skill
        public string SectionName { get; set; }
        public string StationName { get; set; }
       
        public string MultiSkillEligibility { get; set; }
        public string TeritorySkillEligibility { get; set; }
        public int SecondSopTraining { get; set; }
        public int SecondSopTraining2 { get; set; }
        public int SecondSectionId { get; set; }
        public int SecondModuleId { get; set; }
        public int SecondStationId { get; set; }
        public int SecondCategoryId { get; set; }
        public int SecondTrainingDaysId { get; set; }
        public bool SecondOjtDistribution { get; set; }
        public int SecondCableCuttingMarks { get; set; }
        public int SecondSOPAssessmentMarks { get; set; }
        public int SecondWorkAssessmentMarks { get; set; }
        public int SecondCycleAssessment { get; set; }

        public int ThirdSopTraining { get; set; }
        public int ThirdSopTraining2 { get; set; }
        public int ThirdSectionId { get; set; }
        public int ThirdModuleId { get; set; }
        public int ThirdStationId { get; set; }
        public int ThirdCategoryId { get; set; }
        public int ThirdTrainingDaysId { get; set; }
        public bool ThirdOjtDistribution { get; set; }
        public int ThirdCableCuttingMarks { get; set; }
        public int ThirdSOPAssessmentMarks { get; set; }
        public int ThirdWorkAssessmentMarks { get; set; }
        public int ThirdCycleAssessment { get; set; }
        
    }
    public class Shift
    {
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }
    }
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string SecondCategoryName { get; set; }
        public string ThirdCategoryName { get; set; }

        
    }

    
    public class  Basic
    {
        public int BasicId { get; set; }
        public string BasicName {get;set;}
    }
    public class Station
    {
        public int StationId { get; set; }
        public string StationName { get; set; }
        public string SecondstationName { get; set; }
        public string ThirdstationName { get; set; }
    }

    public class Zone
    {
        public int ZoneId { get; set; }
        public string ZoneName { get; set; }
    }

    public class SkillGroup
    {
        public int SkillGroupId { get; set; }
        public string SkillGroupName { get; set; }
        public string CreatedBy { get; set; }
        public int PriorityId { get; set; }
        public int WorkStageId { get; set; }
        public string WorkStageName { get; set; }
        public List<Building> Buildings { get; set; }
        public List<Model> Models { get; set; }
        public List<Shift> Shifts { get; set; }
        public List<Project> Projects { get; set; }
        public List<Line> Lines { get; set; }
        public List<Weekoff> WeekOffs { get; set; }
        public string DateOfJoining { get; set; }
    }

    public class Building
    {
        public int BuildingId { get; set; }
        public string BuildingName { get; set; }
    }

    public class Model
    {
        public int ModelId { get; set; }
        public string ModelName { get; set; }
    }

    public class ProjectModel
    {
        public int ProjectModelId { get; set; }
        public string ProjectModelName { get; set; }
        public string CreatedBy { get; set; }

    }

    public class WorkStage
    {
        public int WorkStageId { get; set; }
        public string WorkStageName { get; set; }
        public int SkillGroupId { get; set; }
        public int PriotityId { get; set; }
        public string CreatedBy { get; set; }
    }

    public class Priority
    {
        public int PriorityId { get; set; }
        public string PriorityName { get; set; }
    }
    public class Stage
    {
        public int StageId { get; set; }
        public string StageName { get; set; }
    }
  
    public class SopVideos
    {
        public int SopVideosId { get; set; }
        public string SopVideosName { get; set; }
    }
    public class OnJobTraining
    {
        public int OnJobTrainingId { get; set; }
        public string OnJobTrainingName { get; set; }
    }
    public class Modules
    {
        public int ModuleId { get; set; }
        public String ModuleName { get; set; }
    }

    public class ReportingTo
    {
        public int id { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Category { get; set; }
    }
    public class TrainingDays
    {
        public int TrainingId { get; set; }
        public string TrainingDay { get; set; }
    }

    public class Weekoff
    {
        public int WeekoffId { get; set; }
        public string WeekoffName { get; set; }
    }


    //Question Paper

    public class Exam
    {
        
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        public int ChoiceId { get; set; }
        public string ChoiceText { get; set; }
        public string CreatedBy { get; set; }


    }
    public class Resultt
    {
        public int ResultId { get; set; }

        public string Result { get; set; }
    }

    //public class Line
    //{

    //    public int LineId { get; set; }
    //    public string LineName { get; set; }

    //}

    //public class UsageType
    //{

    //    public int UsageId { get; set; }
    //    public string Type { get; set; }

    //}

    public class ModelNo
    {

        public int ModelId { get; set; }
        public string Model { get; set; }

    }



    public class Question
    {
        public int ExamId { get; set; }
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string CreatedBy { get; set; }
        
    }

    public class Answer
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        public int ExamId { get; set; }
        public int QuestionId { get; set; }
        public string CreatedBy { get; set; }

        public string ChoiceText { get; set; }
    }

    public class Choice
    {
        public int ChoiceId { get; set; }
        public string  ChoiceText { get; set; }
        public int QuestionId { get; set; }
        public string CreatedBy { get; set; }
        public int AnswerId { get; set; }
        public int ExamId { get; set; }
    }

    public class ExamResults
    {
        public int ResultId { get; set; }
        public int ExamId { get; set; }
        public int QuestionId { get; set; }
        public int ChoiceId { get; set; }
        public string ExamName { get; set; }
        public string QuestionText { get; set; }
        public string AnswerText { get; set; }
        public string ChoiceText { get; set; }
        public int AnswerId { get; set; }
        public string CreatedBy { get; set; }


    }
    public class RptExamsViewModel
    {
        public int ExamId { get; set; }
        public int MyProperty { get; set; }
    }



    //Image 

    public class ImageTest
    {
        public string Answer { get; set; }
        public int Idd { get; set; }
        public string Image { get; set; }
        public string Text { get; set; }
        
        public string SNo { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public int ExamId { get; set; }
        public string  ExamName { get; set; }
        public int ImageExamId { get; set; }

        public string Choices { get; set; }
    }

    public class ImageExam
    {
        public int ImageExamId { get; set; }
        public string  ExamName { get; set; }
        public string CreatedBy { get; set; }
    }

    public class Section
    {
        public int SectionId { get; set; }
        public int SecondSectionId { get; set; }
        public string SectionName { get; set; }
        public string SecondSectionName { get; set; }
        public string ThirdSectionName { get; set; }
        
        
    }

    

    public class MeterialDescription
    {
        public int MaterialId { get; set; }


        //public DataTable dt { get; set; }
        public int UsageId { get; set; }

        public string Material { get; set; }

        public string CreatedBy { get; set; }
        public int ProjectId { get; set; }
        public string UOM { get; set; }

        public decimal? UnitPrice { get; set; }

        public decimal? GST { get; set; }

        public string Vendor { get; set; }

        public string CreatedDateTime { get; set; }
    }

    public class Inward
    {
        public int MaterialId { get; set; }


        public int InwardId { get; set; }
        //public DataTable dt { get; set; }
        public int ProjecttId { get; set; }

        public string PRNumber { get; set; }

        public string CreatedBy { get; set; }
        public int ProjectId { get; set; }

        public decimal? PRQuantity { get; set; }

        public decimal? ReceivedQuantity { get; set; }

        public string PRStatus { get; set; }

        public DateTime Date { get; set; }
    }

    public class WipInward
    {
        public int InwardId { get; set; }


        public int RackId { get; set; }

        public List<Rackk> Racks { get; set; }

        public int RackSubId { get; set; }

        public List<SubRackk> SubRacks { get; set; }

        public int StageId { get; set; }

        public List<Stagees> Stages { get; set; }
        public decimal? ReceivedQuantity { get; set; }
        public int LineId { get; set; }

        public int ShiftId { get; set; }
        public string CreatedBy { get; set; }

        public DateTime Date { get; set; }

        public string InwardReason { get; set; }

        public int ProjectId { get; set; }

        public string ReceivedPerson { get; set; }

        public string HandoveredPerson { get; set; }
    }

    public class Project
    {
        public int ProjectId { get; set; }

        public string ProjectName { get; set; }
    }

    public class ProductionTeam
    {
        public int ProdId { get; set; }

        public string ProdName { get; set; }
    }

    public class ProductionOutput
    {
        public int OutputId { get; set; }

        public int ProdId { get; set; }
        public List<ProductionTeam> Team { get; set; }
        //public DataTable dt { get; set; }

        public int ModuleId { get; set; }

        public List<Module> Modules { get; set; }
        public int StageId { get; set; }

        public List<ProdStages> Stages { get; set; }
        public decimal? OutputQuantity { get; set; }
        public int LineId { get; set; }

        public List<Line> Lines { get; set; }

        public string CreatedBy { get; set; }

        public DateTime Date { get; set; }
        public int ProjectId { get; set; }
        public List<Project> Projects { get; set; }


    }

    public class Rackk
    {
        public int RackId { get; set; }

        public string Rack { get; set; }
    }

    public class SubRackk
    {
        public int RackSubId { get; set; }

        public string SubRack { get; set; }
    }

    public class Stagees
    {
        public int StageId { get; set; }

        public string Stage { get; set; }
    }

    public class ProdStages
    {
        public int StageId { get; set; }

        public string StageName { get; set; }
    }

    public class Approval
    {
        public int ApprovalId { get; set; }

        public string ShiftLeader { get; set; }
    }

    public class UsageType
    {
        public int UsageId { get; set; }

        public string Type { get; set; }
    }




}
