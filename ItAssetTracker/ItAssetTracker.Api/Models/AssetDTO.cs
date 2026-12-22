namespace ItAssetTracker.Api.Models
{
    public class AssetDTO
    {
        public int assetId { get; set; }
        public string assetTag { get; set; }
        //form ASSET-001

        public string assetType { get; set; }

        public string make { get; set; }

        public string model { get; set; }

        public DateTime purchaseDate { get; set; }

        public AssetCondition condition { get; set; }

        public int? assignedToEmployeeId { get; set; }

        public string? assignedToEmployeeName {get;set;}

    }
}
