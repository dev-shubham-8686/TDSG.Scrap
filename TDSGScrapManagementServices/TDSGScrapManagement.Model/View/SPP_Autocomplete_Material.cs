using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.View
{
    public class SPP_Autocomplete_Material
    {
        public int MaterialId { get; set; }

        public string? MaterialCode { get; set; }

        public string? MaterialDescription { get; set; }

        public string? UOM { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
