using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TDSGScrapManagement.Model.Common
{
    public class Enums
    {
        public enum StoreProcedureNamesEnum
        {
            [Display(Name = "[dbo].[SPP_GetUserRole]")]
            SPP_GetUserRole,

            [Display(Name = "[dbo].[SPP_GetRoles]")]
            SPP_GetRoles,

            [Display(Name = "[dbo].[SPP_GetVendors]")]
            SPP_GetVendors,
            [Display(Name = "[dbo].[SPP_CreateVendor]")]
            SPP_CreateVendor,

            [Display(Name = "[dbo].[SPP_GetModels]")]
            SPP_GetModels,
            [Display(Name = "[dbo].[SPP_CreateModel]")]
            SPP_CreateModel,

            [Display(Name = "[dbo].[SPP_GetExtranets]")]
            SPP_GetExtranets,
            [Display(Name = "[dbo].[SPP_CreateExtranet]")]
            SPP_CreateExtranet,
            [Display(Name = "[dbo].[SPP_UpdateExtranet]")]
            SPP_UpdateExtranet,
            [Display(Name = "[dbo].[SPP_DeleteExtranet]")]
            SPP_DeleteExtranet,
            [Display(Name = "[dbo].[SPP_DeleteMultipleExtranet]")]
            SPP_DeleteMultipleExtranet,
            [Display(Name = "[dbo].[SPP_ImportExtranet]")]
            SPP_ImportExtranet,
            [Display(Name = "[dbo].[SPP_ExportExtranet]")]
            SPP_ExportExtranet,
            [Display(Name = "[dbo].[SPP_CheckChassisExists]")]
            SPP_CheckChassisExists,

            [Display(Name = "[dbo].[SPP_GetAttributions]")]
            SPP_GetAttributions,
            [Display(Name = "[dbo].[SPP_GetAttribution]")]
            SPP_GetAttribution,
            [Display(Name = "[dbo].[SPP_CreateAttribution]")]
            SPP_CreateAttribution,
            [Display(Name = "[dbo].[SPP_UpdateAttribution]")]
            SPP_UpdateAttribution,

            [Display(Name = "[dbo].[SPP_GetPartAttributions]")]
            SPP_GetPartAttributions,
            [Display(Name = "[dbo].[SPP_GetPartAttribution]")]
            SPP_GetPartAttribution,
            [Display(Name = "[dbo].[SPP_CreatePartAttribution]")]
            SPP_CreatePartAttribution,
            [Display(Name = "[dbo].[SPP_UpdatePartAttribution]")]
            SPP_UpdatePartAttribution,
            [Display(Name = "[dbo].[SPP_UpdateFullPartAttribution]")]
            SPP_UpdateFullPartAttribution,
            [Display(Name = "[dbo].[SPP_DeletePartAttribution]")]
            SPP_DeletePartAttribution,
            [Display(Name = "[dbo].[SPP_ClosePartAttribution]")]
            SPP_ClosePartAttribution,
            [Display(Name = "[dbo].[SPP_GetPartAttributionAttachments]")]
            SPP_GetPartAttributionAttachments,

            [Display(Name = "[dbo].[SPP_CreatePartAttributionReport]")]
            SPP_CreatePartAttributionReport,
            [Display(Name = "[dbo].[SPP_GetPartAttributionReports]")]
            SPP_GetPartAttributionReports,

            [Display(Name = "[dbo].[SPP_GetOnePagerReport]")]
            SPP_GetOnePagerReport,

            [Display(Name = "[dbo].[SPP_ReportSentToCustomer]")]
            SPP_ReportSentToCustomer,
            [Display(Name = "[dbo].[SPP_ReportSentToManagement]")]
            SPP_ReportSentToManagement,

            [Display(Name = "[dbo].[SPP_ApprovePartAttribution]")]
            SPP_ApprovePartAttribution,
            [Display(Name = "[dbo].[SPP_RevertPartAttribution]")]
            SPP_RevertPartAttribution,

            [Display(Name = "[dbo].[SPP_GetOngoingClaims]")]
            SPP_GetOngoingClaims,
            [Display(Name = "[dbo].[SPP_GetClaims]")]
            SPP_GetClaims,
            [Display(Name = "[dbo].[SPP_UpdateClaim]")]
            SPP_UpdateClaim,
            [Display(Name = "[dbo].[SPP_ExportClaim]")]
            SPP_ExportClaim,

            [Display(Name = "[dbo].[SPP_GetDealers]")]
            SPP_GetDealers,
            [Display(Name = "[dbo].[SPP_CreateDealer]")]
            SPP_CreateDealer,

            [Display(Name = "[dbo].[SPP_GetDiagnoses]")]
            SPP_GetDiagnoses,

            [Display(Name = "[dbo].[SPP_GetVehicleModels]")]
            SPP_GetVehicleModels,

            [Display(Name = "[dbo].[SPP_GetWarrantyParts]")]
            SPP_GetWarrantyParts,

            [Display(Name = "[dbo].[SPP_GetPreliminaryAnalyses]")]
            SPP_GetPreliminaryAnalyses,
        }

        public enum Message
        {
            [Description("{0} created successfully")]
            Create,
            [Description("{0} updated successfully")]
            Update,
            [Description("{0} deleted successfully")]
            Delete,
            [Description("Unable to create {0} record")]
            CreateError,
        }

        public static string GetEnumDescription(Enum value)
        {
            var fi = value.GetType().GetField(value.ToString());
            var attributes = fi.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];

            if (attributes != null && attributes.Length > 0)
                return attributes[0].Description;

            return value.ToString();
        }
    }
}
