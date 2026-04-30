using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using DataObjectLayer;

namespace AssetManagementSystem.Models
{
    public class WorkFlowViewModel      
    {
        public int Pid { get; set; }
        public int TaskId { get; set; }
        public string CreateBy { get; set; }
        public string Query { get; set; }
        public int LeaveId { get; set; }
        public int LeaveTypeId { get; set; }
        public int ApproveId { get; set; }
        public int EmployeeId { get; set; }
        public DataTable dtWork {get;set;}
        public DataTable WorkFlowList { get; set; }
    }

    public class QualityWorkFlowViewModel
    {
        //public string Applicant { get; set; }

        //public int MenuId { get; set; }

        public int LaserId { get; set; }
        public int ParameterId { get; set; }

        public int SectionId { get; set; }
        public int AdhesiveId { get; set; }
        public string ApproveId { get; set; }
        public List<MasterMenuss> Menuss { get; set; }
        public int FACAId { get; set; }

        public string Applicant { get; set; }

        public string ApprovedId { get; set; }

        public string ApproveId1 { get; set; }
        public int ResultId { get; set; }

        public int MenuId { get; set; }
        public int TaskId { get; set; }

        public string Reason { get; set; }
        public int Pid { get; set; }
        public string Status { get; set; }

        public string Remark { get; set; }
        public string Query { get; set; }

        public string EmployeeId { get; set; }

        public DataTable WorkFlowList { get; set; }

    }

    public class ProdCheckListQualityAuditModelView
    {
        public string IdName { get; set; }
      

        public int ShiftLeaderId { get; set; }


        
        public string ShiftLeader { get; set; }

        public int VerifiedId { get; set; }

        public string Verified { get; set; }

        public int ApprovedId { get; set; }

        public string Approved { get; set; }

        public int AuditId { get; set; }

        public string Auditor { get; set; }

        
        public ProdCheckListQualityAuditResult[] ProdCheckListQualityAuditResults { get; set; }

       
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }

        public int ProjectId { get; set; }


        public int LineId { get; set; }

        public List<Line> Lines { get; set; }

        public int ResultId { get; set; }


        public int FACAId { get; set; }

        public string RootCause { get; set; }

        public string CorrectiveAction { get; set; }

        public string PreventiveAction { get; set; }

        public string Descrription { get; set; }

        public string Image { get; set; }
        public int ShiftId { get; set; }

        //public List<Shift> Shifts { get; set; }
        public DataTable dtChecklist { get; set; }
        //public List<Project> Projects { get; set; }
        public int ModuleId { get; set; }


        public int StatusId { get; set; }

        //Status
        //public List<Result> Statuses { get; set; }
        //public List<ProdModule> ProdModules { get; set; }

        public int BatchId { get; set; }

        //public string ShiftLeader { get; set; }

        public string VerifiedBy { get; set; }

        public string CheckedBy { get; set; }

        public string ApprovedBy { get; set; }


        public int ModelId { get; set; }
        public string AuditedBy { get; set; }
        public string ProdLineLeader { get; set; }
       

        
        //public List<ProdModule> Modules { get; set; }

       

        //public int ProdId { get; set; }

        //public List<ProductionLineLeader> ProductionLineLeaders { get; set; }

    }

    public class ProdCheckListQualityAuditResult
    {

        public string IdName { get; set; }
        // public string Image { get; set; }
        public int LineId { get; set; }

        public int ShiftId { get; set; }

        public string Namee { get; set; }

        public int ProjectId { get; set; }

        public int RiskId { get; set; }

        public int StatusId { get; set; }

        public int ModelId { get; set; }

        public int ModuleId { get; set; }

        public int PartId { get; set; }

        public int ApprovalId { get; set; }

        public string Image { get; set; }

        public int CreatedBy { get; set; }

        public int BatchId { get; set; }

        public int ZoneId { get; set; }

        public int ProdId { get; set; }

        public bool OneS { get; set; }

        public bool TwoS { get; set; }

        public bool ThreeS { get; set; }
        public bool FourS { get; set; }

        public bool FiveS { get; set; }

        public int ResultId { get; set; }


        public int FACAId { get; set; }

        public string RootCause { get; set; }

        public string CorrectiveAction { get; set; }

        public string PreventiveAction { get; set; }

        public string Descrription { get; set; }

        //public string Image { get; set; }

    }
}


       
       