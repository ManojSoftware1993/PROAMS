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
    public class Mail
    {
        TeamEmployeeBLL _objTemEmp = new TeamEmployeeBLL();
        public void NotificationEmail(String Managerid,string ApproveName,string Mail,int PID, string type)
        {
            string name = string.Empty;
            string Body = string.Empty;
            string Subject = string.Empty;
            string MailTo = string.Empty;
            string WarehouseType = string.Empty;
            //Employee empBAL = new Employee();
            //DataTable emp = empBAL.GetMail(Managerid);// empDAL.GetEmployee(Managerid);
            name = ApproveName;
            MailTo = Mail;
          //  WarehouseType = emp.Rows[0]["WareHouseType"].ToString();

            if (type == "Reject")
            {
                Body = GetRejectEmailContent(name);
                Subject = "Reject required for a New Asset ";
            }
              if(type=="FACA")
              {
                   Body = GetEmailContent(Mail);
                Subject = "SOP/PQR FACA NG MAIL ALERT";

               // SendEmailByService(Mail, name, Body, Subject);
              }
            else
            {
                Body = GetEmailContent(name,Convert.ToString(PID));
                Subject = "Approval required for a New Asset";
            }
            SendEmailByService(MailTo, name, Body, Subject);
        }

        private string GetEmailContent(string Mail)
        {
            string Url = ConfigurationManager.AppSettings["ParentUrl"].ToString();

            String Body1 = String.Empty;
            DataTable dt = _objTemEmp.GetParameterFACACheckListQualityAudit();

            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath("~/EmailServiceTeamplates/FACAAlert.html")))
            {

                Body1 = reader.ReadToEnd();

            }
            //Body1 = Body1.Replace("{Adhesive}", name);
            //Body1 = Body1.Replace("{ProjectName}", PID);
            //Body1 = Body1.Replace("{LineName}", Subject);
            //Body1 = Body1.Replace("{Email}", Mail);
            Body1 = Body1.Replace("{URL}", Url);
            string htmlString = " <table style='border-collapse: collapse;width: 100%;font-size:20px' border=2 cellpadding=1 cellspacing=3><tr style='text-align:center;background-color:#B2FFFC;'><th>CreatedDate</th><th>Project</th><th>Line</th><th>Station</th><th>Activity Description</th><th>IdNo & Name</th><th>Root Cause</th><th>Corrective Action</th></tr>";
            // string htmlString = " <table style='border-collapse: collapse,width: 100%;'width='100%' border=0 align=center cellpadding=0 cellspacing=0><tr  ><th>IssueType</th><th>Project</th><th>Line</th><th>Adhesive Specification</th><th>Status</th><th>Submitted time</th><th>FeedBack</th></tr>";
            for (int loopCount = 0; loopCount < dt.Rows.Count; loopCount++)
            {
                htmlString += "<tr><td>" + Convert.ToDateTime(dt.Rows[loopCount]["CreateDate"]).ToString("yyyy-MM-dd") + "</td><td>"
                                         + dt.Rows[loopCount]["ProjectName"] + "</td><td>"
                                         + dt.Rows[loopCount]["LineName"] + "</td><td>"
                    //+ dt.Rows[loopCount]["ZoneName"] + "</td><td>"
                                         + dt.Rows[loopCount]["Module"] + "</td><td>"
                                         + dt.Rows[loopCount]["Points"] + "</td><td>"
                                         + dt.Rows[loopCount]["Namee"] + "</td><td>"
                                         + dt.Rows[loopCount]["RootCause"] + "</td><td>"
                                         + dt.Rows[loopCount]["CorrectiveAction"] 
                                         //+ dt.Rows[loopCount]["PreventiveAction"]
                                         
                                         + "</td></tr>";
            }
            htmlString += "</table>";
            Body1 = Body1.Replace("{RequestTable}", htmlString);
            //return ("<html><head><meta http-equiv='Content-Type' content='text/html'; charset='big5'><title> Document Control Center</title></head><body><font face='Arial'><table width='600px' border=0 align=center cellpadding=1 cellspacing=3><tr><td align='center' width='100%'><table><tr><td width='20%'>&nbsp;</td><td width='80%'><font size=4><a target='_blank' href='{%paramWebUr%}'>RSMIPL-DOCUMENT CONTROL CENTER APPROVAL REQUEST DOCUMENT</a></font></td></tr></table></td></tr><tr><td width='100%'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td height='20'>Dear " + name + ":</td></tr><tr><td height='20'>&nbsp;</td></tr><tr><td height='30'>DOCUMENT CONTROL CENTER Document iS Waiting for Approval PID NO:" + ParentId + "Please Click this link to approve the request mentioned in subject matter : <a target='_blank' href='" + Url + "'>Click here </a>. Please use your AD Account for login</td></tr></table></td></tr><tr><td>&nbsp;</td></tr><tr><td>With Best Regards!</td></tr>  <tr><td width='100%'><hr size=1 width='100%'></td></tr><tr><td height='20'>To get support,contact:INDIT-SOFTWARE@MAIL.FOXCONN.COM</td></tr></table></font></body></html>");
            return Body1;
        }
        private string GetEmailContent(string name,string PID)
        {
            string Url = ConfigurationManager.AppSettings["ParentUrl"].ToString();

            String Body1 = String.Empty;


            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath("~/EmailServiceTeamplates/Approve.html")))
            {

                Body1 = reader.ReadToEnd();

            }
            Body1 = Body1.Replace("{Name}", name);
             Body1 = Body1.Replace( "{PID}", PID );
            Body1 = Body1.Replace("{URL}", Url);
            //return ("<html><head><meta http-equiv='Content-Type' content='text/html'; charset='big5'><title> Document Control Center</title></head><body><font face='Arial'><table width='600px' border=0 align=center cellpadding=1 cellspacing=3><tr><td align='center' width='100%'><table><tr><td width='20%'>&nbsp;</td><td width='80%'><font size=4><a target='_blank' href='{%paramWebUr%}'>RSMIPL-DOCUMENT CONTROL CENTER APPROVAL REQUEST DOCUMENT</a></font></td></tr></table></td></tr><tr><td width='100%'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td height='20'>Dear " + name + ":</td></tr><tr><td height='20'>&nbsp;</td></tr><tr><td height='30'>DOCUMENT CONTROL CENTER Document iS Waiting for Approval PID NO:" + ParentId + "Please Click this link to approve the request mentioned in subject matter : <a target='_blank' href='" + Url + "'>Click here </a>. Please use your AD Account for login</td></tr></table></td></tr><tr><td>&nbsp;</td></tr><tr><td>With Best Regards!</td></tr>  <tr><td width='100%'><hr size=1 width='100%'></td></tr><tr><td height='20'>To get support,contact:INDIT-SOFTWARE@MAIL.FOXCONN.COM</td></tr></table></font></body></html>");
            return Body1;
        }
        private string GetRejectEmailContent(string name)
        {
            string Url = ConfigurationManager.AppSettings["ParentUrl"].ToString();
            String Body1 = String.Empty;


            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath("~/EmailServiceTeamplates/Reject.html")))
            {

                Body1 = reader.ReadToEnd();
            }
            Body1 = Body1.Replace("{Name}", name);
            // Body1 = Body1.Replace( "{DocumentId}", docId );
            // Body1 = Body1.Replace( "{Query}", QUERY );
            Body1 = Body1.Replace("{URL}", Url);
            return Body1;
            //return ("<html><head><meta http-equiv='Content-Type' content='text/html'; charset='big5'><title>Document Control Center Rejected Document Request Pid No:" + docId + "</title></head><body><font face='Arial'><table width='600px' border=0 align=center cellpadding=1 cellspacing=3><tr><td align='center' width='100%'><table><tr><td width='20%'>&nbsp;</td><td width='80%'><font size=4><a target='_blank' href='{%paramWebUr%}'>RSMIPL-DOCUMENT CONTROL CENTER</a></font></td></tr></table></td></tr><tr><td width='100%'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td height='20'>Dear " + name + ":</td></tr><tr><td height='20'>&nbsp;</td></tr><tr><td height='30'>DOCUMENT CONTROL CENTER Rejected Document Request PID NO:" + docId + " and Reason for Rejecting:" + QUERY + " To Know..Please Click this link to Check the Rejected Document: <a target='_blank' href='" + Url + "'>Click here </a>. Please use your AD Account for login</td></tr></table></td></tr><tr><td>&nbsp;</td></tr><tr><td>With Best Regards!</td></tr>  <tr><td width='100%'><hr size=1 width='100%'></td></tr><tr><td height='20'>To get support,contact:INDIT-SOFTWARE@MAIL.FOXCONN.COM</td></tr></table></font></body></html>");
        }

        //private void SendEmailByService(string mailto, string name, string body, string Subject)
        //{
        //  //  MailServiceClient ms = new MailServiceClient();
        // //   string[] toMAilAdds = new string[1];
        //       List<string> toMAilAdds=new List<string>();
        //    toMAilAdds.Add(mailto);
        //    string[] ccMAilAdds = new string[1];
        //    string[] bccMAilAdds = new string[1];
        //    try
        //    {
        //       // string str = ms.SendEmail(toMAilAdds, ccMAilAdds, bccMAilAdds, Subject, body);
        //          SendHtmlFormattedEmail( Subject, body, toMAilAdds );

        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}
        private void SendEmailByService(string mailto, string name, string body, string Subject)
        {
            //  MailServiceClient ms = new MailServiceClient();
            try
            {
                List<string> toMailAdds = new List<string>();

                if (!string.IsNullOrWhiteSpace(mailto))
                {
                    // Support multiple email addresses separated by commas
                    string[] mailArray = mailto.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string mail in mailArray)
                    {
                        toMailAdds.Add(mail.Trim());
                    }
                }

                string[] ccMailAdds = new string[1];
                string[] bccMailAdds = new string[1];

                // string str = ms.SendEmail(toMailAdds, ccMailAdds, bccMailAdds, Subject, body);
                SendHtmlFormattedEmail(Subject, body, toMailAdds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region Send Mail POST Method
        private void SendHtmlFormattedEmail( string subject, string body, List<string> toMAilAdds)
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
        #endregion
    }
}