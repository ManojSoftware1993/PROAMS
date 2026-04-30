using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class WorkFlowDAL
    {
        DBClass _DBClass;
        public WorkFlowDAL()
        {
            _DBClass = DBClass.GetInstance();
        }
        public DataTable GetTodo(string User)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@ApplicantId",User)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetToTask", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        public DataTable GetFinish(string User)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@ApplicantId",User)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetFinishTask", parms);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public DataTable UpdateTaskStatus(int pid, string createdBy, string query, string Action)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms={
                                          new SqlParameter("@PID",pid),
                                          new SqlParameter("@Query",query),
                                          new SqlParameter("@CreatedBy",createdBy),
                                          new SqlParameter("@Action",Action)
                                     };
                dt=_DBClass.ExecuteProcedureWithParameterForDataTable("UpdateTask",parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        #region--> Task Flow
        public DataTable GetTaskFlow(int leaveId, int empid)
        {
            DataTable dataTable = new DataTable();
            try
            {
                SqlParameter[] sqlParameters =
                {
                    new SqlParameter("@RequestId",leaveId),
                    new SqlParameter("@EmpId",empid)
                };
                dataTable = _DBClass.ExecuteProcedureWithParameterForDataTable("TaskFlow", sqlParameters);
            }
            catch (Exception)
            {

                throw;
            }
            return dataTable;
        }
        #endregion
       
    }
}
