using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataObjectLayer
{
    public class PhysicalStock
    {
        public int Id {get;set;}            
        public int MaterialTypeId {get;set;}
        public int MachineId {get;set;}     
        public int LineId {get;set;}		
        public int ModuleId {get;set;}		
        public int PartId {get;set;}		
        public int CriticalId {get;set;}	
        public int CustomizedId {get;set;}	
        public int CategoryId {get;set;}	
        public int BinId {get;set;}			
        public Int64 Quantity {get;set;}		
        public int StatusId {get;set;}		
    }
}
