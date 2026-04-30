using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using System.Data;
using DataObjectLayer;

namespace BusinessLoginLayer
{
    public class SparePartMasterBLL
    {
        SparePartMasterDAL _objSpareMaster = new SparePartMasterDAL();

        public List<MaterialType> GetMaterialType()
        {
            return _objSpareMaster.GetMaterialType();
        }
        public int InsertMaterialType(string matetialType, string createdBy)
        {
            return _objSpareMaster.InsertMaterialType(matetialType,createdBy);
        }
        public List<Machine> GetMachine()
        {
            return _objSpareMaster.GetMachine();
        }
        public int InsertMachine(string machine, string createdBy)
        {
            return _objSpareMaster.InsertMachine(machine,createdBy);
        }
        public List<Module> GetModule()
        {
            return _objSpareMaster.GetModule();
        }
        public int InsertModule(string module, string createdBy)
        {
            return _objSpareMaster.InsertModule(module,createdBy);
        }
        public List<Critical> GetCritical()
        {
            return _objSpareMaster.GetCritical();
        }
        public int InsertCritical(string critical, string createdBy)
        {
            return _objSpareMaster.InsertCritical(critical,createdBy);
        }
        public List<Customized> GetCustomize()
        {
            return _objSpareMaster.GetCustomize();
        }
        public int InsertCustomize(string critical, string createdBy)
        {
            return _objSpareMaster.InsertCumstomize(critical,createdBy);
        }
        public List<SpareCategory> GetCategory()
        {
            return _objSpareMaster.GetCategory();
        }
        public int InsertCategory(string category, string createdBy)
        {
            return _objSpareMaster.InsertCategory(category,createdBy);
        }
        public List<Bin> GetBins()
        {
            return _objSpareMaster.GetBins();
        }
        public int InsertBin(string bins, string createdBy)
        {
            return _objSpareMaster.InsertBin(bins,createdBy);
        }
        public List<UOM> GetUom()
        {
            return _objSpareMaster.GetUom();
        }
        public int InsertUom(string uom, string createdBy)
        {
            return _objSpareMaster.InsertUom(uom,createdBy);
        }
        public List<Status> SpareStatus()
        {
            return _objSpareMaster.SpareStatus();
        }
        public int InsertSpareStatus(string status, string createdBy)
        {
            return _objSpareMaster.InsertSpareStatus(status,createdBy);
        }

    }
}
