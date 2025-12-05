namespace AssetTracking
{
    public class MobilePhone : Asset
    {
        public MobilePhone(
            string modelName,
            DateTime purchaseDate,
            double price,
            string currency,
            double priceSEK
        ) : base(modelName, purchaseDate, price, currency, priceSEK)
        { }
    }
}
