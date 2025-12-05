namespace AssetTracking
{
    public class Laptop : Asset
    {
        public Laptop(
            string modelName,
            DateTime purchaseDate,
            double price,
            string currency,
            double priceSEK
        ) : base(modelName, purchaseDate, price, currency, priceSEK)
        { }
    }
}
