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
    public class EmployeeDAL
    {
        DBClass _DBClass;
        public EmployeeDAL()
        {
            _DBClass = DBClass.GetInstance();
        }
        public DataSet GetEmployeeDetails(string employeeId)
        {

            List<Employee> listEmp = new List<Employee>();
            DataSet ds = new DataSet();
            try
            {

                SqlParameter[] sqlParams =  {
                                    new SqlParameter( "@Employeeid", employeeId ),


                                };

                ds = _DBClass.ExecuteProcedureWithParameterForDataSet("Login", sqlParams);

                if (ds.Tables.Count > 0)
                {
                    ds.Tables[0].TableName = "Employees";
                    ds.Tables[1].TableName = "Roles";
                    ds.Tables[2].TableName = "Menus";

                }
            }
            catch (Exception e)
            {
                ds = null;
                throw new Exception(e.Message);
            }

            return ds;

        }
        public int UpsertEmployee(Employee emp, string type)
        {


            //try
            //{
            SqlParameter[] sqlParams = {
                                        new SqlParameter("@EmpNumber", emp.EmployeeId),
                                        new SqlParameter("@Name", emp.EmployeeName),
                                        new SqlParameter("@Password", emp.Password),
                                        new SqlParameter("@isActive", 1),
                                        new SqlParameter("@CreatedBy", emp.CreatedBy),
                                        new SqlParameter("@RoleName", emp.RoleName),
                                        new SqlParameter("@Action", type),
                                        new SqlParameter("@ProfilePicture", emp.FilePath),
                                        new SqlParameter("@Designation", emp.Designation),

                                     };
            int result = _DBClass.ExecuteNonQueryWithParameter("UpsertEmployees", sqlParams);



            //}catch(Exception ex)
            //{
            //    throw new Exception( ex.Message );
            //}

            return result;
        }
        public DataTable GetWareHouseType()
        {
            DataTable dt = new DataTable();

            //try
            //{

            dt = _DBClass.ExecuteProcedureForDataTable("GetWH");



            //}catch(Exception ex)
            //{
            //    throw new Exception( ex.Message );
            //}

            return dt;
        }
        public List<Menus> GetMenus()
        {
            DataSet ds = new DataSet();

            ds = _DBClass.ExecuteProcedureForDataSet("GetMenus");
            Menus objEmp = new Menus();
            List<Menus> MenuList = new List<Menus>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                MenuList.Add(new Menus { Menu = Convert.ToString(dr["Menu"]), MenuId = Convert.ToInt32(dr["MenuId"]), ParentMenuId = Convert.ToInt32(dr["ParentMenuId"]) });
            }

            return MenuList;


        }
        public DataTable GetMenusbyname(string EmplyeeId,string name)
        {
            DataTable dt=new DataTable();
            try
            {
                SqlParameter[] parms ={
                                         new SqlParameter("@Employeeid",EmplyeeId),
                                         new SqlParameter("@temp",name)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetMenusbyName", parms);
            }
            catch (Exception)
            {
                
                throw;
            }
            return dt;
        }
        public bool AssignMenus(Menus menus, string empNumber)
        {
            bool ret = false;



            if (menus.SelectedGroups.Length > 0)
            {
                DataTable dtMenus = new DataTable("Menus");
                dtMenus.Columns.Add("Id");
                dtMenus.Columns.Add("MenuId");
                int Uid = 1;
                foreach (int mId in menus.SelectedGroups)
                {
                    dtMenus.Rows.Add(Uid, mId);
                    Uid++;
                }
                SqlParameter[] sqlParams =  {
                                    new SqlParameter( "@EmpNumber", empNumber ),
                                    new SqlParameter( "@MenuIdList", dtMenus ),


                                };
                _DBClass.ExecuteNonQueryWithParameter("AssignMenusToEmployee", sqlParams);


                ret = true;
            }


            return ret;
        }
        public Employee SearchForEmpMenu(string username)
        {
            DataSet ds = new DataSet();
            Employee objempsearch;

            SqlParameter[] sqlParams =  {
                                    new SqlParameter( "@EmployeeNumber", username ),

                                };
            ds = _DBClass.ExecuteProcedureWithParameterForDataSet("SearchEmployeeMenus", sqlParams);
            if (ds.Tables[0].Rows.Count > 0)
            {
                objempsearch = new Employee { EmployeeId = Convert.ToString(ds.Tables[0].Rows[0]["EmpNumber"]), EmployeeName = Convert.ToString(ds.Tables[0].Rows[0]["Name"]), RoleName = Convert.ToString(ds.Tables[0].Rows[0]["RoleName"]) };
                objempsearch.Menuss = new List<Menus>();
                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        Menus menus = new Menus();
                        menus.MenuId = Convert.ToInt32(dr["MenuId"]);
                        menus.Menu = Convert.ToString(dr["Menu"]);
                        objempsearch.Menuss.Add(menus);
                    }
                }

                return objempsearch;
            }

            else
            {
                return null;
            }

        }
        public DataTable SearchForEmployee(string empNum, string empName)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlParams = {
                                        new SqlParameter("@EmployeeNumber", empNum),
                                        new SqlParameter("@EmpName", empName)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetEmployees", sqlParams);

            }
            catch (Exception ex)
            {

            }

            return dt;
        }
        public DataTable GetMail(string Employeeid)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlParams = {

                                        new SqlParameter("@EmployeeId", Convert.ToInt32(Employeeid))
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetMail", sqlParams);

            }
            catch (Exception ex)
            {

            }

            return dt;
        }
        public DataTable GetAbnormal(int EmpId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlParams = {

                                        new SqlParameter("@EmpId", EmpId)
                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetEmployeeAbsent", sqlParams);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public DataTable GetInchare(int empId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlParameters =
                                     {
                                         new SqlParameter("@EmpId",empId)

                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetInchare", sqlParameters);
            }
            catch (Exception)
            {

                throw;
            }

            return dt;
        }
        public DataTable GetDeptHead(int empId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlParameters =
                                     {
                                         new SqlParameter("@EmpId",empId)

                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetDeptHead", sqlParameters);
            }
            catch (Exception)
            {

                throw;
            }

            return dt;
        }
        public DataTable GetHRHead(int empId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlParameters =
                                     {
                                         new SqlParameter("@EmpId",empId)

                                     };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("GetHRHead", sqlParameters);
            }
            catch (Exception)
            {

                throw;
            }

            return dt;
        }
        public int InsertBulkuploadApplyLeave(DataTable empleyeeLeavelist, string CreatedBy)
        {
            int result = 0;
            try
            {
                SqlParameter[] parms =
         {
             new SqlParameter("@TaskList",empleyeeLeavelist),
             new SqlParameter("@CreatedBy",CreatedBy)


         };
                DataTable dt = _DBClass.ExecuteProcedureWithParameterForDataTable("InsertBulkuploadApplyLeave", parms);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }
    }
}

