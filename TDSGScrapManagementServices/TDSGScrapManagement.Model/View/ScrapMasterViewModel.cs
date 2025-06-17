using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Model.Create;

namespace TDSGScrapManagement.Model.View
{
    public class ScrapMasterViewModel
    {
        public int ScrapId { get; set; }

        public string? ScrapTicketNo { get; set; }

        public string? RequestBy { get; set; }

        public int? DivisionId { get; set; }

        public int? DepartmentId { get; set; }

        public int? MovementTypeId { get; set; }

        public int? CategoryId { get; set; }

        public int? SubCategoryId { get; set; }

        public int? PlantCodeId { get; set; }

        public int? PlantNameId { get; set; }

        public int? ProductionLineId { get; set; }

        public int? MaterialTypeId { get; set; }

        public string? GlCode { get; set; }

        public string? CostCenter { get; set; }

        public string? Comments { get; set; }

        public bool? IsReUseMaterial { get; set; }

        public bool? IsReadAttachedDoc { get; set; }

        public string? Status { get; set; }

        public bool? IsSubmit { get; set; }

        public int? UserId { get; set; }

        public List<ScrapMasterAttachmentView> ScrapMasterAttachmentView { get; set; } = new();

        public List<ScrapMasterDetailsView> ScrapMasterDetailsView { get; set; } = new();

        public List<ReUseScrapMasterDetailsView> ReUseScrapMasterDetailsView { get; set; } = new();

        public string? DivisionName { get; set; }

        public string? DepartmentName { get; set; }

        public string? UserName { get; set; }

        public int? SeqNumber { get; set; }

        public int? ActiveUserId { get; set; }

        public string? DocNumOne { get; set; }

        public string? DocNumTwo { get; set; }

        public bool? IsQcApproval { get; set; }

        public string? MovementTypeMaster_Other { get; set; }

        public bool? IsSapReversal { get; set; }

        public string? CivicCode { get; set; }

        public string? Category_Other { get; set; }

        public string? SubCategory_Other { get; set; }

        public bool? IsFullyValidated { get; set; }
    }

    public class ScrapMasterAttachmentView
    {
        public int ScrapAttachmentId { get; set; }

        public int? ScrapId { get; set; }

        public string? DocumentName { get; set; }

        public string? DocumentFilePath { get; set; }
    }

    public class ScrapMasterDetailsView
    {
        public int ScrapDetailsId { get; set; }

        public int? MaterialId { get; set; }

        public int? ScrapId { get; set; }

        public string? Description { get; set; }

        public string? MaterialCode { get; set; }

        public double? Quantity { get; set; }

        public int? UOMId { get; set; }

        public int? SAPAreaId { get; set; }

        public string? GlCode { get; set; }
        public string? Memo { get; set; }

        public bool? IsFileUpload { get; set; }

        public bool? IsSerialAdd { get; set; }

        public List<ScrapMasterDetailsAttachmentView> ScrapMasterDetailsAttachmentView { get; set; } = new();

        public List<SerialNumMasterView> SerialNumMasterView { get; set; } = new();

        public string? ValidationStatus { get; set; }

        public string? ValidationErrors { get; set; }

        public bool? IsSerialValidated { get; set; }
    }

    public class SerialNumMasterView
    {
        public int SerialNumId { get; set; }

        public int? ScrapDetailsId { get; set; }

        public string? SerialNumText { get; set; }
    }

    public class ScrapMasterDetailsAttachmentView
    {
        public int ScrapDetailsAttachmentId { get; set; }

        public int? ScrapDetailsId { get; set; }

        public string? DocumentName { get; set; }

        public string? DocumentFilePath { get; set; }
    }

    public class ReUseScrapMasterDetailsView
    {
        public int ReUseScrapDetailsId { get; set; }

        public int? ScrapId { get; set; }

        public int? MaterialId { get; set; }

        public string? Description { get; set; }

        public string? MaterialCode { get; set; }

        public double? Quantity { get; set; }

        public int? UOMId { get; set; }

        public int? SAPAreaId { get; set; }

        public string? GlCode { get; set; }
        public string? Memo { get; set; }
    }

    public class GetScrapMasterSelectionViewModel
    {
        public List<CategoryMasterSelView> CategoryMasterSelView { get; set; } = new();

        public List<SubCategoryMasterSelView> SubCategoryMasterSelView { get; set; } = new();

        public List<MaterialTypeMasterSelView> MaterialTypeMasterSelView { get; set; } = new();

        public List<PlantCodeMasterSelView> PlantCodeMasterSelView { get; set; } = new();

        public List<ProductLineMasterSelView> ProductLineMasterSelView { get; set; } = new();

        public List<MovementTypeMasterSelView> MovementTypeMasterSelView { get; set; } = new();

        public List<SAPMasterSelView> SAPMasterSelView { get; set; } = new();

        public List<UOMMasterSelView> UOMMasterSelView { get; set; } = new();

    }

    public class CategoryMasterSelView
    {
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public bool? IsDeleted { get; set; }

    }

    public class SubCategoryMasterSelView
    {
        public int SubCategoryId { get; set; }

        public int? CategoryId { get; set; }

        public string? SubCategoryName { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class MaterialTypeMasterSelView
    {

        public int MaterialTypeId { get; set; }

        public string? MaterialTypeName { get; set; }

        public bool? IsDeleted { get; set; }

    }

    public class MovementTypeMasterSelView
    {

        public int MovementTypeId { get; set; }

        public string? MovementTypeName { get; set; }

        public bool? IsDeleted { get; set; }

    }

    public class PlantCodeMasterSelView
    {

        public int PlantCodeId { get; set; }

        public string? PlantCodeName { get; set; }

        public string? PlantCode { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class ProductLineMasterSelView
    {
        public int ProductLineId { get; set; }

        public string? ProductLineName { get; set; }

        public string? ProductLineCode { get; set; }

        public int? PlantCodeId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class SAPMasterSelView
    {
        public int SAPId { get; set; }

        public string? SAPName { get; set; }

        public bool? IsDeleted { get; set; }

        public int? PlantCodeId { get; set; }
    }

    public class UOMMasterSelView
    {
        public int UOMId { get; set; }

        public string? UOMName { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class SerialNumByScrapDetailsIdView
    {
        public int SerialNumId { get; set; }

        public int? ScrapDetailsId { get; set; }

        public string? SerialNumText { get; set; }
    }

    public class DepartmentScrapData
    {
        public string? Department { get; set; }

        public string? ScrapTicketNo { get; set; }

        public string? Category { get; set; }

        public double? SumQty { get; set; }

        public double? SumAmount { get; set; }

        public double? SumAmountMn { get; set; }

        public string? Category2 { get; set; }

        public double? MinusQty { get; set; }

        public double? MinusAmount { get; set; }

        public double? MinusAmountMn { get; set; }
    }
}
