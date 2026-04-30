//using System;
//using System.Collections.Generic;
//using System.Configuration;
//using System.IO;
//using System.Linq;
using System.Net.Mail;
//using System.Web;

using AssetManagementSystem.Filters;
using AssetManagementSystem.Models;
using AssetManagementSystem.Utils;
using BusinessLoginLayer;
using DataObjectLayer;
using System;
using System.Collections.Generic;
using System.Data;
//using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;

namespace AssetManagementSystem.Models
{
    public class MailForExams
    {
        TeamEmployeeBLL _objTemEmp = new TeamEmployeeBLL();
        public void NotificationEmail(String WrittenBy, string EmpName, string OverAllMarks, string Average, string Status, string Email)
        {
            string name = string.Empty;
            string Body = string.Empty;
            string Subject = string.Empty;
            string MailTo = string.Empty;
            string WarehouseType = string.Empty;
            //Employee empBAL = new Employee();
            //DataTable emp = empBAL.GetMail(Managerid);// empDAL.GetEmployee(Managerid);
            name = WrittenBy;
            MailTo = Email;
            //  WarehouseType = emp.Rows[0]["WareHouseType"].ToString();

            if (Status == "PASS")
            {
                Body = GetPassMailContent(WrittenBy, EmpName, OverAllMarks, Average, Status, Email);
                Subject = "Result For Theoretical ARR Exam";
            }

            else if (Status == "FAIL")
            {
                //Body = GetEmailContent(name, Status);
                //Subject = "Approval required for a New Asset";
                Body = GetFailEmailContent(WrittenBy, EmpName, OverAllMarks, Average, Status, Email);
                Subject = "Result For Theoretical ARR Exam";
            }
            else if (Status == "QUALIFIED")
            {
                //Body = GetEmailContent(name, Status);
                //Subject = "Approval required for a New Asset";
                Body = GetQualifyMailContent(WrittenBy, EmpName, OverAllMarks, Average, Status, Email);
                Subject = "Result For  ARR Practical Exam";
            }
            else if (Status == "NOT QUALIFIED")
            {
                //Body = GetEmailContent(name, Status);
                //Subject = "Approval required for a New Asset";
                Body = GetNotQualifyMailContent(WrittenBy, EmpName, OverAllMarks, Average, Status, Email);
                Subject = "Result For ARR Practical Exam";
            }



            SendEmailByService(MailTo, name, Body, Subject);
        }
        private string GetPassMailContent(string WrittenBy, string EmpName, string OverAllMarks, string Average, string Status, string Email)
        {
            string Url = ConfigurationManager.AppSettings["ParentUrl"].ToString();

            String Body1 = String.Empty;

            DataTable dt = _objTemEmp.RptExamResultsForEmployee(WrittenBy);
            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath("~/EmailServiceTeamplates/Pass.html")))
            {

                Body1 = reader.ReadToEnd();

            }
            //Body1 = Body1.Replace("{WrittenBy}", WrittenBy);
            //Body1 = Body1.Replace("{EmpName}", EmpName);
            //Body1 = Body1.Replace("{OverAllMarks}", OverAllMarks);
            //Body1 = Body1.Replace("{Average}", Average);
            //Body1 = Body1.Replace("{Status}", Status);
            //Body1 = Body1.Replace("{Email}", Email);
            //return ("<html><head><meta http-equiv='Content-Type' content='text/html'; charset='big5'><title> Document Control Center</title></head><body><font face='Arial'><table width='600px' border=0 align=center cellpadding=1 cellspacing=3><tr><td align='center' width='100%'><table><tr><td width='20%'>&nbsp;</td><td width='80%'><font size=4><a target='_blank' href='{%paramWebUr%}'>RSMIPL-DOCUMENT CONTROL CENTER APPROVAL REQUEST DOCUMENT</a></font></td></tr></table></td></tr><tr><td width='100%'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td height='20'>Dear " + name + ":</td></tr><tr><td height='20'>&nbsp;</td></tr><tr><td height='30'>DOCUMENT CONTROL CENTER Document iS Waiting for Approval PID NO:" + ParentId + "Please Click this link to approve the request mentioned in subject matter : <a target='_blank' href='" + Url + "'>Click here </a>. Please use your AD Account for login</td></tr></table></td></tr><tr><td>&nbsp;</td></tr><tr><td>With Best Regards!</td></tr>  <tr><td width='100%'><hr size=1 width='100%'></td></tr><tr><td height='20'>To get support,contact:INDIT-SOFTWARE@MAIL.FOXCONN.COM</td></tr></table></font></body></html>");
            Body1 = Body1.Replace("{WrittenBy}", WrittenBy);
            Body1 = Body1.Replace("{EmpName}", EmpName);
            Body1 = Body1.Replace("{OverAllMarks}", OverAllMarks);
            Body1 = Body1.Replace("{Average}", Average);
            Body1 = Body1.Replace("{Status}", Status);
            Body1 = Body1.Replace("{Email}", Email);
            string htmlString = " <table style='border-collapse: collapse,width: 100%;'width='100%' border=1 align=center cellpadding=0 cellspacing=3><tr style='background-color:lightgreen' ><th>Employee Id</th><th>Employee Name</th><th>OverAll Marks</th><th>Average</th><th>Status</th></tr>";
            // string htmlString = " <table style='border-collapse: collapse,width: 100%;'width='100%' border=0 align=center cellpadding=0 cellspacing=0><tr  ><th>IssueType</th><th>Project</th><th>Line</th><th>Adhesive Specification</th><th>Status</th><th>Submitted time</th><th>FeedBack</th></tr>";
            for (int loopCount = 0; loopCount < dt.Rows.Count; loopCount++)
            {
                htmlString += "<tr align=center><td>" + dt.Rows[loopCount]["WrittenBy"] + "</td><td>"
                                         + dt.Rows[loopCount]["EmpName"] + "</td><td>"
                                         + dt.Rows[loopCount]["OverAllMarks"] + "</td><td>"
                                         + dt.Rows[loopCount]["Average"] + "</td><td>"
                                         + dt.Rows[loopCount]["Status"] + "</td><td>"
                                         //+ dt.Rows[loopCount]["Email"] + "</td><td>"
                    //+ dt.Rows[loopCount]["FeedBack"] + "</td><td>"
                                         + "</td></tr>";
            }
            htmlString += "</table>";
            Body1 = Body1.Replace("{RequestTable}", htmlString);

            return Body1;
        }
        private string GetFailEmailContent(string WrittenBy, string EmpName, string OverAllMarks, string Average, string Status, string Email)
        {
            string Url = ConfigurationManager.AppSettings["ParentUrl"].ToString();
            String Body1 = String.Empty;

            DataTable dt = _objTemEmp.RptExamResultsForEmployee(WrittenBy);

            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath("~/EmailServiceTeamplates/Fail.html")))
            {

                Body1 = reader.ReadToEnd();
            }
            //Body1 = Body1.Replace("{WrittenBy}", WrittenBy);
            //Body1 = Body1.Replace("{EmpName}", EmpName);
            //Body1 = Body1.Replace("{OverAllMarks}", OverAllMarks);
            //Body1 = Body1.Replace("{Average}", Average);
            //Body1 = Body1.Replace("{Status}", Status);
            //Body1 = Body1.Replace("{Email}", Email);

            Body1 = Body1.Replace("{WrittenBy}", WrittenBy);
            Body1 = Body1.Replace("{EmpName}", EmpName);
            Body1 = Body1.Replace("{OverAllMarks}", OverAllMarks);
            Body1 = Body1.Replace("{Average}", Average);
            Body1 = Body1.Replace("{Status}", Status);
            Body1 = Body1.Replace("{Email}", Email);
            string htmlString = " <table style='border-collapse: collapse,width: 100%;'width='100%' border=1 align=center cellpadding=0 cellspacing=3><tr style='background-color:lightgreen' ><th>Employee Id</th><th>Employee Name</th><th>OverAll Marks</th><th>Average</th><th>Status</th></tr>";
            // string htmlString = " <table style='border-collapse: collapse,width: 100%;'width='100%' border=0 align=center cellpadding=0 cellspacing=0><tr  ><th>IssueType</th><th>Project</th><th>Line</th><th>Adhesive Specification</th><th>Status</th><th>Submitted time</th><th>FeedBack</th></tr>";
            for (int loopCount = 0; loopCount < dt.Rows.Count; loopCount++)
            {
                htmlString += "<tr align=center><td>" + dt.Rows[loopCount]["WrittenBy"] + "</td><td>"
                                         + dt.Rows[loopCount]["EmpName"] + "</td><td>"
                                         + dt.Rows[loopCount]["OverAllMarks"] + "</td><td>"
                                         + dt.Rows[loopCount]["Average"] + "</td><td>"
                                         + dt.Rows[loopCount]["Status"] + "</td><td>"
                    //+ dt.Rows[loopCount]["Email"] + "</td><td>"
                    //+ dt.Rows[loopCount]["FeedBack"] + "</td><td>"
                                         + "</td></tr>";
            }
            htmlString += "</table>";
            Body1 = Body1.Replace("{RequestTable}", htmlString);
            return Body1;
            //return ("<html><head><meta http-equiv='Content-Type' content='text/html'; charset='big5'><title>Document Control Center Rejected Document Request Pid No:" + docId + "</title></head><body><font face='Arial'><table width='600px' border=0 align=center cellpadding=1 cellspacing=3><tr><td align='center' width='100%'><table><tr><td width='20%'>&nbsp;</td><td width='80%'><font size=4><a target='_blank' href='{%paramWebUr%}'>RSMIPL-DOCUMENT CONTROL CENTER</a></font></td></tr></table></td></tr><tr><td width='100%'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td height='20'>Dear " + name + ":</td></tr><tr><td height='20'>&nbsp;</td></tr><tr><td height='30'>DOCUMENT CONTROL CENTER Rejected Document Request PID NO:" + docId + " and Reason for Rejecting:" + QUERY + " To Know..Please Click this link to Check the Rejected Document: <a target='_blank' href='" + Url + "'>Click here </a>. Please use your AD Account for login</td></tr></table></td></tr><tr><td>&nbsp;</td></tr><tr><td>With Best Regards!</td></tr>  <tr><td width='100%'><hr size=1 width='100%'></td></tr><tr><td height='20'>To get support,contact:INDIT-SOFTWARE@MAIL.FOXCONN.COM</td></tr></table></font></body></html>");
        }

        private string GetQualifyMailContent(string WrittenBy, string EmpName, string OverAllMarks, string Average, string Status, string Email)
        {
            string Url = ConfigurationManager.AppSettings["ParentUrl"].ToString();

            String Body1 = String.Empty;

            DataTable dt = _objTemEmp.RptimageExamResultsForEmployee(WrittenBy);
            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath("~/EmailServiceTeamplates/Qualify.html")))
            {

                Body1 = reader.ReadToEnd();

            }
            //Body1 = Body1.Replace("{WrittenBy}", WrittenBy);
            //Body1 = Body1.Replace("{EmpName}", EmpName);
            //Body1 = Body1.Replace("{OverAllMarks}", OverAllMarks);
            //Body1 = Body1.Replace("{Average}", Average);
            //Body1 = Body1.Replace("{Status}", Status);
            //Body1 = Body1.Replace("{Email}", Email);
            //return ("<html><head><meta http-equiv='Content-Type' content='text/html'; charset='big5'><title> Document Control Center</title></head><body><font face='Arial'><table width='600px' border=0 align=center cellpadding=1 cellspacing=3><tr><td align='center' width='100%'><table><tr><td width='20%'>&nbsp;</td><td width='80%'><font size=4><a target='_blank' href='{%paramWebUr%}'>RSMIPL-DOCUMENT CONTROL CENTER APPROVAL REQUEST DOCUMENT</a></font></td></tr></table></td></tr><tr><td width='100%'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td height='20'>Dear " + name + ":</td></tr><tr><td height='20'>&nbsp;</td></tr><tr><td height='30'>DOCUMENT CONTROL CENTER Document iS Waiting for Approval PID NO:" + ParentId + "Please Click this link to approve the request mentioned in subject matter : <a target='_blank' href='" + Url + "'>Click here </a>. Please use your AD Account for login</td></tr></table></td></tr><tr><td>&nbsp;</td></tr><tr><td>With Best Regards!</td></tr>  <tr><td width='100%'><hr size=1 width='100%'></td></tr><tr><td height='20'>To get support,contact:INDIT-SOFTWARE@MAIL.FOXCONN.COM</td></tr></table></font></body></html>");
            Body1 = Body1.Replace("{WrittenBy}", WrittenBy);
            Body1 = Body1.Replace("{EmpName}", EmpName);
            Body1 = Body1.Replace("{OverAllMarks}", OverAllMarks);
            Body1 = Body1.Replace("{Average}", Average);
            Body1 = Body1.Replace("{Status}", Status);
            Body1 = Body1.Replace("{Email}", Email);
            string htmlString = " <table style='border-collapse: collapse,width: 100%;'width='100%' border=1 align=center cellpadding=0 cellspacing=3><tr style='background-color:lightgreen' ><th>Employee Id</th><th>Employee Name</th><th>OverAll Marks</th><th>Average</th><th>Status</th></tr>";
            // string htmlString = " <table style='border-collapse: collapse,width: 100%;'width='100%' border=0 align=center cellpadding=0 cellspacing=0><tr  ><th>IssueType</th><th>Project</th><th>Line</th><th>Adhesive Specification</th><th>Status</th><th>Submitted time</th><th>FeedBack</th></tr>";
            for (int loopCount = 0; loopCount < dt.Rows.Count; loopCount++)
            {
                htmlString += "<tr align=center><td>" + dt.Rows[loopCount]["WrittenBy"] + "</td><td>"
                                         + dt.Rows[loopCount]["EmpName"] + "</td><td>"
                                         + dt.Rows[loopCount]["OverAllMarks"] + "</td><td>"
                                         + dt.Rows[loopCount]["Average"] + "</td><td>"
                                         + dt.Rows[loopCount]["Status"] + "</td><td>"
                    //+ dt.Rows[loopCount]["Email"] + "</td><td>"
                    //+ dt.Rows[loopCount]["FeedBack"] + "</td><td>"
                                         + "</td></tr>";
            }
            htmlString += "</table>";
            Body1 = Body1.Replace("{RequestTable}", htmlString);

            return Body1;
        }

        private string GetNotQualifyMailContent(string WrittenBy, string EmpName, string OverAllMarks, string Average, string Status, string Email)
        {
            string Url = ConfigurationManager.AppSettings["ParentUrl"].ToString();

            String Body1 = String.Empty;

            DataTable dt = _objTemEmp.RptimageExamResultsForEmployee(WrittenBy);
            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath("~/EmailServiceTeamplates/NotQualify.html")))
            {

                Body1 = reader.ReadToEnd();

            }
            //Body1 = Body1.Replace("{WrittenBy}", WrittenBy);
            //Body1 = Body1.Replace("{EmpName}", EmpName);
            //Body1 = Body1.Replace("{OverAllMarks}", OverAllMarks);
            //Body1 = Body1.Replace("{Average}", Average);
            //Body1 = Body1.Replace("{Status}", Status);
            //Body1 = Body1.Replace("{Email}", Email);
            //return ("<html><head><meta http-equiv='Content-Type' content='text/html'; charset='big5'><title> Document Control Center</title></head><body><font face='Arial'><table width='600px' border=0 align=center cellpadding=1 cellspacing=3><tr><td align='center' width='100%'><table><tr><td width='20%'>&nbsp;</td><td width='80%'><font size=4><a target='_blank' href='{%paramWebUr%}'>RSMIPL-DOCUMENT CONTROL CENTER APPROVAL REQUEST DOCUMENT</a></font></td></tr></table></td></tr><tr><td width='100%'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td height='20'>Dear " + name + ":</td></tr><tr><td height='20'>&nbsp;</td></tr><tr><td height='30'>DOCUMENT CONTROL CENTER Document iS Waiting for Approval PID NO:" + ParentId + "Please Click this link to approve the request mentioned in subject matter : <a target='_blank' href='" + Url + "'>Click here </a>. Please use your AD Account for login</td></tr></table></td></tr><tr><td>&nbsp;</td></tr><tr><td>With Best Regards!</td></tr>  <tr><td width='100%'><hr size=1 width='100%'></td></tr><tr><td height='20'>To get support,contact:INDIT-SOFTWARE@MAIL.FOXCONN.COM</td></tr></table></font></body></html>");
            Body1 = Body1.Replace("{WrittenBy}", WrittenBy);
            Body1 = Body1.Replace("{EmpName}", EmpName);
            Body1 = Body1.Replace("{OverAllMarks}", OverAllMarks);
            Body1 = Body1.Replace("{Average}", Average);
            Body1 = Body1.Replace("{Status}", Status);
            Body1 = Body1.Replace("{Email}", Email);
            string htmlString = " <table style='border-collapse: collapse,width: 100%;'width='100%' border=1 align=center cellpadding=0 cellspacing=3><tr style='background-color:lightgreen' ><th>Employee Id</th><th>Employee Name</th><th>OverAll Marks</th><th>Average</th><th>Status</th></tr>";
            // string htmlString = " <table style='border-collapse: collapse,width: 100%;'width='100%' border=0 align=center cellpadding=0 cellspacing=0><tr  ><th>IssueType</th><th>Project</th><th>Line</th><th>Adhesive Specification</th><th>Status</th><th>Submitted time</th><th>FeedBack</th></tr>";
            for (int loopCount = 0; loopCount < dt.Rows.Count; loopCount++)
            {
                htmlString += "<tr align=center><td>" + dt.Rows[loopCount]["WrittenBy"] + "</td><td>"
                                         + dt.Rows[loopCount]["EmpName"] + "</td><td>"
                                         + dt.Rows[loopCount]["OverAllMarks"] + "</td><td>"
                                         + dt.Rows[loopCount]["Average"] + "</td><td>"
                                         + dt.Rows[loopCount]["Status"] + "</td><td>"
                    //+ dt.Rows[loopCount]["Email"] + "</td><td>"
                    //+ dt.Rows[loopCount]["FeedBack"] + "</td><td>"
                                         + "</td></tr>";
            }
            htmlString += "</table>";
            Body1 = Body1.Replace("{RequestTable}", htmlString);

            return Body1;
        }

        private void SendEmailByService(string mailto, string name, string body, string Subject)
        {
            //  MailServiceClient ms = new MailServiceClient();
            //   string[] toMAilAdds = new string[1];
            List<string> toMAilAdds = new List<string>();
            toMAilAdds.Add(mailto);
            //string[] ccMAilAdds = new string[1];
            //string[] bccMAilAdds = new string[1];
            try
            {
                // string str = ms.SendEmail(toMAilAdds, ccMAilAdds, bccMAilAdds, Subject, body);
                SendHtmlFormattedEmail(Subject, body, toMAilAdds);

            }
            catch (Exception ex)
            {

            }
        }
        #region Send Mail POST Method
        private void SendHtmlFormattedEmail(string subject, string body, List<string> toMAilAdds)
        {
            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["FromAddress"]);
                mailMessage.Subject = subject;
                mailMessage.Body = body;
                mailMessage.IsBodyHtml = true;
                //  mailMessage.To.Add(new MailAddress(recepientEmail));
                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["HostName"];
                smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                NetworkCred.UserName = ConfigurationManager.AppSettings["UserId"];
                NetworkCred.Password = ConfigurationManager.AppSettings["Password"];
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = NetworkCred;
                smtp.Port = int.Parse(ConfigurationManager.AppSettings["PortNumber"]);

                MailFactory.Mail ml = new MailFactory.Mail(NetworkCred.UserName, NetworkCred.Password, smtp.Host, smtp.Port);
                ml.Subject = subject;
                ml.Body = body;
                // ml.Attachment.Add(Attachment);
                ml.From = ConfigurationManager.AppSettings["FromAddress"];
                ml.To = toMAilAdds;
                ml.Send2();

            }
        }
    }
    #endregion 

}