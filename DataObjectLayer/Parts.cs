using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataObjectLayer
{
    public class Parts
    {
        public int PartId { get; set; }
        public string PartNumber { get; set; }
        public decimal Price { get; set; }
        public Int64 MaxQuantity { get; set; }
    }
}
