namespace ItAssetTracker.Api.Models
{
    public class Asset
    {
        public int assetId { get; set; }
        public string assetTag { get; set; }
        //form ASSET-001

        public string assetType { get; set; }

        public string make { get; set; }

        public string model { get; set; }

        public DateTime purchaseDate { get; set; }

        public AssetCondition condition { get; set; }

        public Employee? assignedTo { get; set; }
       
        

        public Asset(string assetTag, string assetType, string make, string model, DateTime purchaseDate, AssetCondition condition, Employee assignedTo)
        {
            this.assetTag = assetTag;
            this.assetType = assetType;
            this.make = make;
            this.model = model;
            this.purchaseDate = purchaseDate;
            this.condition = condition;
            this.assignedTo = assignedTo;
        }
        public Asset()
        {
            // Parameterless constructor for EF Core
        }



    }
}
