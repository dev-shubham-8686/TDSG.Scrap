namespace TDSGScrapManagement.Model.View
{
    public class UserModel
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public string Email { get; set; }

        public string RoleCode { get; set; }

        public string Token { get; set; }

        public string? EmployeeDepartment { get; set; }

        public string? EmployeeDivision { get; set; }

        public int? DepartmentId { get; set; }

        public int? DivisionId { get; set; }

        public bool? IsAdmin { get; set; }

        public bool? IsFromIGTeam { get; set; }


    }
}
