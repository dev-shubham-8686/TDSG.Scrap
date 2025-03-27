using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.View
{
    public class MasterViewModel
    {
        public string? MasterName { get; set; }

        public List<CategoryMasterViewDto> CategoryMasterView { get; set; } = new();

        public List<SubCategoryMasterViewDto> SubCategoryMasterView { get; set; } = new();

        public List<MaterialTypeMasterViewDto> MaterialTypeMasterView { get; set; } = new();

        public List<PlantCodeMasterViewDto> PlantCodeMasterView { get; set; } = new();

        public List<ProductLineMasteViewDto> ProductLineMasteView { get; set; } = new();

        public List<SAPMasterViewDto> SAPMasterView { get; set; } = new();

        public List<UOMMasterViewDto> UOMMasterView { get; set; } = new();

        public List<MovementTypeMasterViewDto> MovementTypeMasterView { get; set; } = new();

       
    }

    public class CategoryMasterViewDto
    {
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class SubCategoryMasterViewDto
    {
        public int SubCategoryId { get; set; }

        public int? CategoryId { get; set; }

        public string? SubCategoryName { get; set; }

        public string? CategoryName { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class MaterialTypeMasterViewDto
    {
        public int MaterialTypeId { get; set; }

        public string? MaterialTypeName { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class PlantCodeMasterViewDto
    {
        public int PlantCodeId { get; set; }

        public string? PlantCodeName { get; set; }

        public string? PlantCode { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class ProductLineMasteViewDto
    {
        public int ProductLineId { get; set; }

        public string? ProductLineName { get; set; }

        public string? ProductLineCode { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class SAPMasterViewDto
    {
        public int SAPId { get; set; }

        public string? SAPName { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class UOMMasterViewDto
    {
        public int UOMId { get; set; }

        public string? UOMName { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class MovementTypeMasterViewDto
    {
        public int MovementTypeId { get; set; }

        public string? MovementTypeName { get; set; }

        public bool? IsDeleted { get; set; }
    }


    public class DivisionViewDto
    {
        public int? DivisionID { get; set; }

        public string? Name { get; set; }
    }

    public class DepartmentViewDto
    {
        public int? DepartmentID { get; set; }

        public string? Name { get; set; }

        public int? DivisionID { get; set; }
    }

}
