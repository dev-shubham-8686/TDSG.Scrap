using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TDSGScrapManagement.Model.Models;

[Table("RoleMaster")]
public partial class RoleMaster
{
    [Key]
    public int? RoleId { get; set; }

    public string? RoleName { get; set; }

    public string? RoleCode { get; set; }
}
