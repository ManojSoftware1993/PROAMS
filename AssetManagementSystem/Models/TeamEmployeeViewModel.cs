using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Data;
namespace AssetManagementSystem.Models
{
    public class TeamEmployeeViewModel
    {
        public int Id { get; set; }
        [Required]
        public string EmployeeId { get; set; }
        [Required]
        public string EmployeeName { get; set; }
        [Required]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Not a valid phone number")]
        public string MobileNumber { get; set; }
        [Required]
        public string BusPoint { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public string DateofJoin { get; set; }
        [Required]
        public string Qualification { get; set; }
        [Required]
        [RegularExpression(@"^[0-9]{2,2}$", ErrorMessage = "Must be two digits numbers"), StringLength(2)]
        public string Experience { get; set; }
        [Required]
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public int LineId { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public string Machine { get; set; }
        [Required]
        public string Project { get; set; }
        [Required]
        public int ShiftId { get; set; }

        public List<Line> Lines { get; set; }

        public List<Shift> Shifts { get; set; }
        public List<Category> Categories { get; set; }
        public List<ReportingTo> ReportingTos { get; set; }
        public string Query { get; set; }
        public int ReportingId { get; set; }



        
    }



    //Question Paper


    public class ExamViewModel
    {
        
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        public int ChoiceId { get; set; }
        public string ChoiceText { get; set; }
        public string CreatedBy { get; set; }

        public DataTable dt { get; set; }


        public int QuestionId { get; set; }


    }

    public class ImageExamViewModel
    {

        public int ImageExamId { get; set; }
        public string ExamName { get; set; }
        public int CreatedBy { get; set; }

        public DataTable dt { get; set; }
    }

    public class QuestionViewModel
    {
        public int ExamId { get; set; }
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string CreatedBy { get; set; }
        public List<Exam> Exams { get; set; }

        public DataTable dt { get; set; }
    }

    public class AnswerViewModel
    {
        public int Id { get; set; }
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        public int QuestionId { get; set; }
        public int ExamId { get; set; }
        public string CreadtedBy { get; set; }
        public List<Exam> Exams { get; set; }
        public List <Question> Questions { get; set; }

        public List<Answer> Answers { get; set; }
        public List<Choice> Choices { get; set; }

        public DataTable dt { get; set; }

        public string ChoiceText { get; set; }

        public int ChoiceId { get; set; }

    }

  
    public class ChoiceViewModel
    {
        public int ChoiceId { get; set; }
        public string ChoiceText { get; set; }
        public int QuestionId { get; set; }
        public int AnswerId { get; set; }
        public string CreatedBy { get; set; }
        public int ExamId { get; set; }
        
        public List<Exam> Exams { get; set; }
        public List<Question> Questions { get; set; }
        public List<Answer> Answers { get; set; }
        public DataTable dt { get; set; }

    }

    public class CheckListExamResult
    {
        
        public int ExamId { get; set; }
        public int QuestionId { get; set; }
        public int ChoiceId { get; set; }
        
        public int AnswerId { get; set; }

        public string Valuee { get; set; }
        public string CreadtedBy { get; set; }
        public string WrittenBy { get; set; }
        public string EmpName { get; set; }
        public string State { get; set; }
        public string Station { get; set; }

    }

    public class AsseessmentExamResult
    {
        public int SNoId { get; set; }

        //public int MyProperty { get; set; }
        public int ExamId { get; set; }
        public string Defect { get; set; }

        public string SNo { get; set; }
        public string WrittenBy { get; set; }
        public string EmpName { get; set; }
        public int Result { get; set; }

        //public int Result { get; set; }
        public List<Resultt> Results { get; set; }
    }

    public class AsseessmentExamResultModelView
    {
        public int SNoId { get; set; }
        public int ExamId { get; set; }
        
        public string CreadtedBy { get; set; }
        public List<Exam> Exams { get; set; }

        public int Result { get; set; }
        public List<Resultt> Results { get; set; }
        public string WrittenBy { get; set; }
        public string EmpName { get; set; }

        public DataTable dtexam { get; set; }
        public AsseessmentExamResult[] AsseessmentExamResults { get; set; }
    }

    public class CheckListExamResultModelView
    {

        public List<Station> Stations { get; set; }
        public int StationId { get; set; }

        //public List<Station> Stations { get; set; }
        public string Name { get; set; }
        public string FilePath { get; set; }
        public string Format { get; set; }
        public int Size { get; set; }
        
        public int ImageExamId { get; set; }
        public int ExamId { get; set; }
        public int QuestionId { get; set; }
        public int ChoiceId { get; set; }

        public bool HasAttempted { get; set; }
        public int AnswerId { get; set; }

        public string Valuee { get; set; }
        public CheckListExamResult[] CheckListExamResults { get; set; }
        public DataTable dtexam { get; set; }
        public string CreadtedBy { get; set; }
        public List<Exam> Exams { get; set; }
        public string WrittenBy { get; set; }
        public string EmpName { get; set; }
        public string State { get; set; }
        public string Station { get; set; }

        public List<Section> Sections { get; set; }
        public List<Stage> Stages { get; set; }
        public List<Category> Categorys { get; set; }
        public List <Module> Moduless { get; set; }
        public List<Module> Modules { get; set; }
        public int ModuleId { get; set; }
        public String ModuleName { get; set; }

        public int SectionId { get; set; }

        public int StageId { get; set; }

        public int CategoryId { get; set; }

        public List<Category> Categories { get; set; }
    }



    //Image Test

    public class ImageTestViewModel
    {
        public int Idd { get; set; }
        public string Image { get; set; }
        public string Text { get; set; }

        public string Valuee { get; set; }
        public string SNo { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public string WrittenBy { get; set; }
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public int ImageExamId { get; set; }
        public List<ImageExam> ImageExams { get; set; }

    }

    public class ImageTestViewModelModelView
    {
        public int ExamId { get; set; }
        public string Answer { get; set; }
        public string Choices { get; set; }
        public bool HasAttempted { get; set; }
        public bool TheoryExam { get; set; }
        public int Idd { get; set; }
        public string Image { get; set; }
        public string Text { get; set; }

        public string SNo { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public ImageTestViewModel[] ImageTestViewModelResults { get; set; }
        public DataTable dtexam { get; set; }

        public string Valuee { get; set; }
        public string WrittenBy { get; set; }
        public string EmpName { get; set; }
        public string State { get; set; }
        public string Station {  get; set; }
        //public int ExamId { get; set; }
        public string ExamName { get; set; }

        public int ImageExamId { get; set; }

        public int SectionId { get; set; }

        public int CategoryId { get; set; }

        public int StageId { get; set; }
        public List<ImageExam> ImageExams { get; set; }

        public List<Category> Categories { get; set; }

        public List<Section> Sections { get; set; }

        public List<Stage> Stages { get; set; }

        //public int MyProperty { get; set; }
    
        }

    public class MeterialDescriptionModelView
    {

        public decimal OpeningBalance { get; set; }
        public int MaterialId { get; set; }

        public decimal QPA { get; set; }
        public int ProjectId { get; set; }
        public List<Project> Projects { get; set; }

        public List<UsageType> UsageTypes { get; set; }
        public DataTable dt { get; set; }
        public int UsageId { get; set; }

        public string Material { get; set; }

        public string UOM { get; set; }

        public decimal? UnitPrice { get; set; }

        public decimal? GST { get; set; }

        public string Vendor { get; set; }

        public string CreatedDateTime { get; set; }
    }


    public class InwardModelView
    {
        public int MaterialId { get; set; }


        public DataTable dt { get; set; }

        public int InwardId { get; set; }
        //public DataTable dt { get; set; }
        public int ProjecttId { get; set; }

        public List<Project> Projects { get; set; }

        public string Vendor { get; set; }
        public List<MeterialDescription> Meterials { get; set; }
        public string PRNumber { get; set; }

        public string CreatedBy { get; set; }
        public int ProjectId { get; set; }

        public decimal? PRQuantity { get; set; }

        public decimal? ReceivedQuantity { get; set; }

        public string PRStatus { get; set; }

        public DateTime Date { get; set; }

        // public string CreatedDateTime { get; set; }
    }

    public class WipInwardModelView
    {
        public int InwardId { get; set; }


        public List<Project> Projects { get; set; }
        public DataTable dt { get; set; }

        public int RackId { get; set; }

        public List<Rackk> Racks { get; set; }

        public int RackSubId { get; set; }

        public List<SubRackk> SubRacks { get; set; }

        public int StageId { get; set; }

        public List<Stagees> Stages { get; set; }
        public decimal? ReceivedQuantity { get; set; }
        public int LineId { get; set; }

       public List<Line> Lines { get; set; }
       
        public int ShiftId { get; set; }

        public List<Shift> Shifts { get; set; }
        public string CreatedBy { get; set; }

        public DateTime Date { get; set; }

        public string InwardReason { get; set; }

        public int ProjectId { get; set; }

        public string ReceivedPerson { get; set; }

        public string HandoveredPerson { get; set; }
    }

    public class ProductionOutputModelView
    {
        public int OutputId { get; set; }

        public int ProdId { get; set; }
        public List<ProductionTeam> Team { get; set; }
        public DataTable dt { get; set; }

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
       
}