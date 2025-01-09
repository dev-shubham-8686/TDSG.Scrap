namespace TDSGScrapManagement.Model.Common
{
    public class GridPaginationModel
    {
        public int? Skip { get; set; }

        public int? Take { get; set; }

        public string? Order { get; set; }

        public string? OrderBy { get; set; }

        public string? SearchColumn { get; set; }

        public string? SearchValue { get; set; }
    }
}
