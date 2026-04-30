using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLoginLayer
{
    public class WorkflowBLL
    {
        WorkFlowDAL _objWorkFlow = new WorkFlowDAL();

        public DataTable GetTodo(string user)
        {
            return _objWorkFlow.GetTodo(user);
        }
        public DataTable GetFinish(string user)
        {
            return _objWorkFlow.GetFinish(user);
        }
        public DataTable UpdateStatusTask(int pid,string createdBy,string query,string action)
        {
            return _objWorkFlow.UpdateTaskStatus(pid, createdBy, query,action);
        }
        public DataTable GetFlowTask(int leaveId, int employeeId)
        {
            return _objWorkFlow.GetTaskFlow(leaveId, employeeId);
        }
    }
}
