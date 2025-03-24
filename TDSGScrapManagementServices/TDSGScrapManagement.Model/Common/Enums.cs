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
