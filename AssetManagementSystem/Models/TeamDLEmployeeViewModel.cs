using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Web;

namespace AssetManagementSystem.Models
{
    public class TeamDLEmployeeViewModel
    {

        public string Shop_Floor { get; set; }
        public string FiveS_exam { get; set; }
        public string ESD_exam { get; set; }
        public string Safety_exam { get; set; }
        public string Cable_Cutting_Machine_Exam { get; set; }
        public string Cable_Cutting_Machine_Exam_secondary { get; set; }
        public string Cable_Cutting_Machine_Exam_Teritory { get; set; }
        public decimal PrimarySkill { get; set; }

        public decimal SecondarySkill { get; set; }

        public decimal TeritorySkill { get; set; }
        
        public int PEBagAssembly { get; set; }

        public int PEBagAssemblyMIL { get; set; }

        public int PEBagAssemblyQuality { get; set; }

        public int ARRSOPProcessMarks { get; set; }
        public int ARRWorkQualityMarks { get; set; }
        public int ARRCycleTimeMarks { get; set; }
        public string Image { get; set; }
        public string Project { get; set; }

        //public int ProjectId { get; set; }
        public int Id { get; set; }
        public int LineId { get; set; }

        public int PageId { get; set; }
        public List<Line> Lines { get; set; }

        public int DayId { get; set; }
        public List<Day> Dayss { get; set; }
        //public string EmpName { get; set; }
        //public string IdNo { get; set; }

        [Required(ErrorMessage = "Employee Name is required.")]
        [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Employee Name must contain only letters and spaces.")]
        public string EmpName { get; set; }

        [Required(ErrorMessage = "Employee ID is required.")]
        [RegularExpression(@"^C?\d+$", ErrorMessage = "Employee ID must be numeric or start with 'C' followed by numbers.")]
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

        public int CableCuttingMarks { get; set; }

        public int CHIMarks { get; set; }

        public int FourSideMarks { get; set; }

        public int WireCombMarks { get; set; }

        public int HBMarks { get; set; }

        public int OSMarks { get; set; }

        public int ShellCrimpMarks { get; set; }

        public int InnerMoldMarks { get; set; }

        public int KeptonMarks { get; set; }

        public int FacePlateMarks { get; set; }

        //261125
        public int ATEMarks { get; set; }
        public int AOIMarks { get; set; }

        public int MeasurementMarks { get; set; }

        public int HankingMarks { get; set; }

        public int APPTestMarks { get; set; }

        public int Cosmetic01Marks { get; set; }

        public int PCAMarks { get; set; }

        public int Cosmetic02Marks { get; set; }

        public int PackingMarks { get; set; }

        //261125
        public int CustomerMILMarks { get; set; }

        public int QualityAlert { get; set; }
        public int FiveSTraining { get; set; }
        public int SopTheory { get; set; }
        public int SopTheoryMarks { get; set; }

        public int SOPAssessmentMarks { get; set; }

        public int WorkAssessmentMarks { get; set; }

        public int CycleAssessment { get; set; }

        public int CommonAssessmentMarks { get; set; }
        public int SOPExamMarks { get; set; }
        public string SopTheoryResult { get; set; }
        public int OnJobTraining2 { get; set; }
        public int ESDTraining { get; set; }

        public int SafetyTraining { get; set; }

        public int SopTraining { get; set; }

        public int SopTraining2 { get; set; }

        //public int Sop { get; set; }
        public int SopVideos { get; set; }
        public int OnJobTraining { get; set; }
        public int ARRTestResult { get; set; }
        public int Line { get; set; }
        public int Stage { get; set; }

        public string stagee { get; set; }
        public int Station { get; set; }
        public bool OjtDistribution { get; set; }
        public int ModuleId { get; set; }
        public bool IsActive { get; set; }
        public int StageId { get; set; }
        public int TrainingId { get; set; }

        public int TrainingIdd { get; set; }
        public int WeekoffId { get; set; }
        //public List<Project> Projects { get; set; }
        public int ShopfloorTraining { get; set; }

        public int CustomerMILTraining { get; set; }

        public int QualityAlertTraining { get; set; }

        //public int ZoneId { get; set; }
        public string WeekoffName { get; set; }
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }

        public int ProjectId { get; set; }
        public List<TrainingDays> TrainingDays { get; set; }
        public List<TrainingDays> TrainingDayss { get; set; }
        public List<Module> Modules { get; set; }

        public List<Module> Moduless { get; set; }
        public List<Basic> Basics { get; set; }
        public List<Station> Stations { get; set; }

        public List<Station> Stationss { get; set; }

        public int ZoneId { get; set; }

        public List<Zone> Zones { get; set; }

        public List<Project> Projects { get; set; }
        public List<Stage> Stages { get; set; }
        public List<Status> Statuss { get; set; }
        public List<Shift> Shifts { get; set; }
        public List<Weekoff> Weekoffs { get; set; }

        //Hemanth
        public List<Section> Sections { get; set; }
        public List<Section> Sectionss { get; set; }
        //public List<Module> Modules { get; set; }
        //public List<Station> Stations { get; set; }
        public List<Category> Categories{ get; set; }

        public List<Category> Categoriess { get; set; }
        public int SectionId { get; set; }
        
        //public int ModuleId { get; set; }
        public int StationId { get; set; }
        public int CategoryId { get; set; }
        public string LineName { get; set; }

        //Multi Skill
        public string SectionName { get; set; }
        public string SecondSectionName { get; set; }
        public string ThirdSectionName { get; set; }
        public string StationName { get; set; }
        public string SecondStationName { get; set; }
        public string ThirdStationName { get; set; }
        public string Experience { get; set; }
        public string MultiSkillEligibility { get; set; }

        public string SecondSkillEligibility { get; set; }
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

    public class TrainingPdfViewModel
    {
        public string FilePath { get; set; }     // e.g., "/PDFs/SafetyProtocols.pdf"
        public string FileName { get; set; }     // e.g., "SafetyProtocols.pdf"
        public string ModuleName { get; set; }   // e.g., "Safety Protocols"
    }

    public class MasterViewModel
    {

        public string SkillGroupName { get; set; }
        public string CreatedBy { get; set; }

        public string WorkStageName { get; set; }
        public int SkillGroupId { get; set; }
        public int PriorityId { get; set; }
        public string ProjectModelName { get; set; }
        public int WorkStageId { get; set; }
        public int ProjectModelId { get; set; }

        public DataTable dtReports { get; set; }
        public List<string> ExportTypes { get; set; }
        public string ExportType { get; set; }


        //public List<SkillGroup> SkillGroups { get; set; }   
        public List<DataObjectLayer.SkillGroup> SkillGroups { get; set; }
        public List<DataObjectLayer.WorkStage> WorkStages { get; set; }
        public List<DataObjectLayer.Priority> priorities { get; set; }

        public List<DataObjectLayer.ProjectModel> ProjectModels { get; set; }





    }
    
    public class MultiSkillModelView
    {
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
}