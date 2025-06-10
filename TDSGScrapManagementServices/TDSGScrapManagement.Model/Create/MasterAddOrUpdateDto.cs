namespace TDSGScrapManagement.Model.Create
{
    public enum EMasterName
    {
        CategoryMaster,
        SubCategoryMaster,
        MaterialTypeMaster,
        PlantCodeMaster,
        MovementType,
        ProductLineMaster,
        SAPMaster,
        UOMMaster,
        IgMemberMaster,
        QcMemberMaster
    }

    public class MasterAddOrUpdateDto
    {
        public string? MasterName { get; set; }
        public int? UserId { get; set; }
        public bool? IsDeleted { get; set; }

        public bool? IsActive { get; set; }

        public CategoryMasterAddDto? CategoryMasterAddDto { get; set; } = null;

        public SubCategoryMasterAddDto? SubCategoryMasterAddDto { get; set; } = null;

        public MaterialTypeMasterAddDto? MaterialTypeMasterAddDto { get; set; } = null;

        public PlantCodeMasterAddDto? PlantCodeMasterAddDto { get; set; } = null;

        public SAPMasterAddDto? SAPMasterAddDto { get; set; } = null;

        public UOMMasterAddDto? UOMMasterAddDto { get; set; } = null;
        public MovementTypeMasterAddDto? MovementTypeMasterAddDto { get; set; } = null;

        public ProductLineMasterAddDto? ProductLineMasterAddDto { get; set; } = null;

        public IgMemberMasterAddDto? IgMemberMasterAddDto { get; set; } = null;

        public QcMemberMasterAddDto? QcMemberMasterAddDto { get; set; } = null;
    }

    public class CategoryMasterAddDto
    {
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }
    }

    public class SubCategoryMasterAddDto
    {
        public int SubCategoryId { get; set; }

        public int? CategoryId { get; set; }

        public string? SubCategoryName { get; set; }
    }

    public class MaterialTypeMasterAddDto
    {
        public int MaterialTypeId { get; set; }

        public string? MaterialTypeName { get; set; }

        public int PlantCodeId { get; set; }
    }

    public class PlantCodeMasterAddDto
    {
        public int PlantCodeId { get; set; }

        public string? PlantCodeName { get; set; }

        public string? PlantCode { get; set; }
    }

    public class ProductLineMasterAddDto
    {
        public int ProductLineId { get; set; }

        public string? ProductLineName { get; set; }

        public string? ProductLineCode { get; set; }

        public int PlantCodeId { get; set; }
    }

    public class SAPMasterAddDto
    {
        public int SAPId { get; set; }

        public string? SAPName { get; set; }

        public int PlantCodeId { get; set; }
    }

    public class UOMMasterAddDto
    {
        public int UOMId { get; set; }

        public string? UOMName { get; set; }
    }

    public class MovementTypeMasterAddDto
    {
        public int MovementTypeId { get; set; }

        public string? MovementTypeName { get; set; }
    }

    public class IgMemberMasterAddDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
    }

    public class QcMemberMasterAddDto
    {
        public int Id { get; set; }

        public int PlantCodeId { get; set; }

        public int UserId { get; set; }
    }
}
