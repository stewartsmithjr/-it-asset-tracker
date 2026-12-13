namespace ItAssetTracker.Api.Models
{
    public class PatchEmployeeDTO
    {
        public int? employeeId { get; set; }
        public string? name { get; set; }
        public string? email { get; set; }

        public string? department { get; set; }

        public Role? role { get; set; }
    }
}
