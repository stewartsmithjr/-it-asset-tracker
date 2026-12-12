namespace ItAssetTracker.Api.Models
{
    public class Asset
    {
        private string assetTag;

        private string assetType;

        private string make;

        private string model;

        private string purchaseDate;

        private AssetCondition condition;

        private string assignedTo;
       

        public Asset(string assetTag, string assetType, string make, string model, string purchaseDate, AssetCondition condition, string assignedTo)
        {
            this.assetTag = assetTag;
            this.assetType = assetType;
            this.make = make;
            this.model = model;
            this.purchaseDate = purchaseDate;
            this.condition = condition;
            this.assignedTo = assignedTo;
        }


    }
}
