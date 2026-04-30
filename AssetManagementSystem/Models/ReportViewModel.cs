using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace AssetManagementSystem.Models
{
    public class ReportViewModel
    {
        public int ModuleId { get; set; }
        public int SOPAssessmentMarks { get; set; }

        public int WorkAssessmentMarks { get; set; }

        public int CycleAssessment { get; set; }
        public string AssetNo { get; set; }
        public int LineId { get; set; }
        public string EmployeeId { get; set; }
        public int CategoryId { get; set; }
        public int ShiftId { get; set; }
        public string PartNumber { get; set; }
        public string BinNumber { get; set; }
        public string Date { get; set; }
        public bool IsActive { get; set; }
        public HttpPostedFileBase UploadFile { get; set; }
        public DataTable dtReports { get; set; }
        public List<Line> Lines { get; set; }
        public List<Shift> Shifts { get; set; }
        public List<Category> Categories { get; set; }

        public List<string> ExportTypes { get; set; }
        public string ExportType { get; set; }
     


       // public int LineId { get; set; }
      //  public List<Line> Lines { get; set; }
        public string EmpName { get; set; }
        public string IdNo { get; set; }
        public string DateofJoining { get; set; }
        public int Basic { get; set; }
        public int SopVideos { get; set; }
        public int OnJobTraining { get; set; }
        public int ARRTestResult { get; set; }
       // public int Line { get; set; }
        public int Stage { get; set; }
        public int Station { get; set; }
        public bool OjtDistribution { get; set; }
        public List<Basic> Basics { get; set; }
        public List<Station> Stations { get; set; }
        public List<Stage> Stages { get; set; }
        public List<Status> Statuss { get; set; }

        public int SectionId { get; set; }

        public List<Section> Sections { get; set; }
        public string Name { get; set; }
        public string Format { get; set; }
        public string Video { get; set; }
        public int Size { get; set; }
        public string CreatedBy { get; set; }
        public HttpPostedFileBase UploadVideo { get; set; }
        public string FilePath { get; set; }

        public DataTable dtReport { get; set; }

        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        public int QuestionId { get; set; }
        public int ChoiceId { get; set; }
        public string ChoiceText { get; set; }
        public int ExamId { get; set; }

        public string ExamName { get; set; }
        public string QuestionText { get; set; }
        public string Project { get; set; }
        public int DLEmpId { get; set; }

    }
    public class LiveOPManagementModelView
    {
        public int Line { get; set; }
        public string  FromDate { get; set; }

        public string ToDate { get; set; }
        public string EmpId { get; set; }

        public string EmpName { get; set; }

        public int Total_NG { get; set; }

        public int Total_OK { get; set; }

        public int GrandTotal { get; set; }

        public DataTable dtReports { get; set; }

        public int LineId { get; set; }
        public List<omsLine> Lines { get; set; }
    }

    public class ImageTestChecklistModelView
    {
        public int Idd { get; set; }
        public int ImageExamId { get; set; }
        public int StageId { get; set; }

        public int CategoryId { get; set; }

        public int Line { get; set; }

        public string CreatedBy { get; set; }

        public string Valuee { get; set; }

        public string WrittenBy { get; set; }

        public string EmpName { get; set; }

        public decimal TotalMarks { get; set; }

        public decimal OverallMarks { get; set; }

        public decimal Average { get; set; }

        public int MyProperty { get; set; }

        public int count1 { get; set; }

        public HttpPostedFileBase UploadFile { get; set; }
        public DataTable dtReports { get; set; }
        public List<Line> Lines { get; set; }
        public List<Shift> Shifts { get; set; }
        public List<Category> Categories { get; set; }
    }

    public class RptExamResultModelView
    {
        public string ExamName { get; set; }

        public string QuestionText { get; set; }

       // public string AnswerText { get; set; }

        public List<Exam> Exams { get; set; }
        public DataTable dtReport { get; set; }
        public int ChoiceText { get; set; }

        public int ExamId { get; set; }
        public string Valuee { get; set; }


        public int TotalCount { get; set; } // Add this property to hold the total score

        public string WrittenBy { get; set; }

        public string EmpName { get; set; }
        public string State { get; set; }
        public string Station { get; set; }
        
    }

    public class RptOutwardModelView
    {


        public int ApprovalId { get; set; }
        public List<Approval> ShiftLeaders { get; set; }

        public string ShiftLeader { get; set; }
        public string ToDate { get; set; }
        public string Date { get; set; }

        public int ProjectId { get; set; }

        public List<Project> Projects { get; set; }

        public int LineId { get; set; }
        public List<Line> Lines { get; set; }
        public int ShiftId { get; set; }
        public List<Shift> Shifts { get; set; }
        public DataTable dtReports { get; set; }
        public List<string> ExportType { get; set; }
       
        public string Value { get; set; }
        public string Remarks { get; set; }

        public string Material { get; set; }

        public string Type { get; set; }

    }

    public class RptFinalExamSummaryModelVew
    {
        public string ExamName { get; set; }

        public string QuestionText { get; set; }

        // public string AnswerText { get; set; }

        public List<Exam> Exams { get; set; }
        public DataTable dtReport { get; set; }
        public int ChoiceText { get; set; }

        public int ExamId { get; set; }
        public string Valuee { get; set; }


        public int TotalCount { get; set; } // Add this property to hold the total score

        public string WrittenBy { get; set; }

        public string EmpName { get; set; }
        public string State { get; set; }
        public string Station { get; set; }

        public int SNo { get; set; }

        public decimal TheoryExamAverage { get; set; }
        public decimal ImageExamAverage { get; set; }
        public decimal FinalAverage { get; set; }

        public string FinalStatus { get; set; }
        public int Idd { get; set; }
        public int ImageExamId { get; set; }
        public int StageId { get; set; }

        public int CategoryId { get; set; }

        public int Line { get; set; }

        public string CreatedBy { get; set; }

        //public string Valuee { get; set; }

        //public string WrittenBy { get; set; }

       // public string EmpName { get; set; }

        public decimal TotalMarks { get; set; }

        public decimal OverallMarks { get; set; }

        public decimal Average { get; set; }

        public int MyProperty { get; set; }

        public int count1 { get; set; }

        public HttpPostedFileBase UploadFile { get; set; }
        public DataTable dtReports { get; set; }
        public List<Line> Lines { get; set; }
        public List<Shift> Shifts { get; set; }
        public List<Category> Categories { get; set; }
    }

    public class RptWipOutwardModelView
    {
        public string ToDate { get; set; }
        public string Date { get; set; }

        public int ProjectId { get; set; }


        public List<Project> Projects { get; set; }
        public int RackId { get; set; }
        public List<Rackk> Racks { get; set; }
        public int LineId { get; set; }
        public List<Line> Lines { get; set; }
        public int ShiftId { get; set; }
        public List<Shift> Shifts { get; set; }
        public DataTable dtReports { get; set; }
        public List<string> ExportType { get; set; }

        public string Value { get; set; }
        public string Remarks { get; set; }

    }

    public class GetPhysicalStockHistoryModelView
    {

        public int SNO { get; set; }
        public string ShiftLeader { get; set; }
        
        public string Date { get; set; }

        public int ProjectId { get; set; }

        public List<Project> Projects { get; set; }


        public string ProjectName { get; set; }

        public decimal QPA { get; set; }
        public string UOM { get; set; }

        public string Vendor { get; set; }

        public string Type { get; set; } 
        public int MaterialId { get; set; }
        
        public DataTable dtReports { get; set; }
        public List<string> ExportType { get; set; }

        public string PRNumber { get; set; }
        public string PRQuantity { get; set; }

        public string ReceivedQuantity { get; set; }

        public string PRStatus { get; set; }

        public string ReceivedType { get; set; }

    }

    public class GetWipPhysicalStockHistoryModelView
    {

        public DateTime InwardDateTime { get; set; }

        public DateTime OutWardDateTime { get; set; }
        public List<string> ExportType { get; set; }
        public string Rack { get; set; }

        public string SubRack { get; set; }

        public string Stage { get; set; }

        public string LineName { get; set; }

        //public string ShiftName { get; set; }

        public decimal ReceivedQuantity { get; set; }

        public DataTable dtReports { get; set; }
    }

    public class CheckListOutward
    {
        public int MaterialId { get; set; }

        public int ProjectId { get; set; }


        public int InwardId { get; set; }
        public int LineId { get; set; }

        public int ShiftId { get; set; }

        public int ModelId { get; set; }

        public int ApprovalId { get; set; }
        public int UsageId { get; set; }
        public decimal Value { get; set; }
        public string Remarks { get; set; }

        public string CreatedBy { get; set; }

        public DateTime Date { get; set; }
    }

    public class CheckListOutwardModelView
    {
        public int LineId { get; set; }

        public List<Line> Lines { get; set; }

        public int ProjectId { get; set; }

        public int ModelId { get; set; }

        //public int PartId { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }
        public int ShiftId { get; set; }

        public List<Shift> Shifts { get; set; }
        public List<Project> Projects { get; set; }

        public List<ModelNo> ModelNos { get; set; }
        //public List<PartNo> PartNos { get; set; }
        public DataTable dtChecklist { get; set; }

        public CheckListOutward[] CheckListOutwards { get; set; }

        public string ShiftLeader { get; set; }

        public string MaterialLeader { get; set; }

        public string ReceivedBy { get; set; }

        //public string ProdShiftLeader { get; set; }

        //public string QualityShiftLeader { get; set; }

        //public string DocumentId { get; set; }

        //public string CheckedBy { get; set; }

        public string ApprovedBy { get; set; }

        public string CreatedBy { get; set; }

        public string ModelNo { get; set; }
    }


    public class CheckListWipOutward
    {
        public int RackId { get; set; }

        public List<Rackk> Racks { get; set; }

        public int RackSubId { get; set; }

        public List<SubRackk> SubRacks { get; set; }

        public int StageId { get; set; }

        public List<Stagees> Stages { get; set; }
        public int InwardId { get; set; }
        public int LineId { get; set; }

        public int ShiftId { get; set; }

       
        public decimal Value { get; set; }
        public string Remarks { get; set; }

        public string CreatedBy { get; set; }

        public DateTime Date { get; set; }
    }


    public class CheckListWipOutwardModelView
    {
        public int RackId { get; set; }


        public string ReceivedPerson { get; set; }

        public string HandoveredPerson { get; set; }
        public int LineId { get; set; }

        public List<Line> Lines { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }

        public int ShiftId { get; set; }

        public List<Shift> Shifts { get; set; }
        public List<Project> Projects { get; set; }

        public int ProjectId { get; set; }

        //public List<ModelNo> ModelNos { get; set; }
        //public List<PartNo> PartNos { get; set; }
        public DataTable dtChecklist { get; set; }

        public List<Rackk> Racks { get; set; }

        public int RackSubId { get; set; }

        public List<SubRackk> SubRacks { get; set; }

        public int StageId { get; set; }

        public List<Stagees> Stages { get; set; }

        public CheckListWipOutward[] CheckListWipOutwards { get; set; }

        //public string ShiftLeader { get; set; }

        //public string MaterialLeader { get; set; }

        //public string ReceivedBy { get; set; }

        //public string ProdShiftLeader { get; set; }

        //public string QualityShiftLeader { get; set; }

        //public string DocumentId { get; set; }

        //public string CheckedBy { get; set; }

       // public string ApprovedBy { get; set; }

        public string CreatedBy { get; set; }

       // public string ModelNo { get; set; }
    }

    public class RptImageModelView
    {
        public int StageId { get; set; }
        public int LineId { get; set; }
        public int ImageExamId { get; set; }
        public List<Line> Lines { get; set; }

        public List<Stage> Stages { get; set; }
        public List<ImageExam> ImageExams { get; set; }
        public int ExamId { get; set; }

        public int Idd { get; set; }
        public string Image { get; set; }
        public string Text { get; set; }

        public int SNo { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public ImageTestViewModel[] ImageTestViewModelResults { get; set; }
        public DataTable dtexam { get; set; }

        public string Valuee { get; set; }

        public DataTable dtReport { get; set; }
        public string WrittenBy { get; set; }

        public string  EmpName { get; set; }
        public string State { get; set; }
        public string Station { get; set; }
       

       

    }




   


    

   
}