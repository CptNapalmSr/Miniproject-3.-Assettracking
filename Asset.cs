using System;

namespace AssetTracking
{
    public abstract class Asset
    {
        public string ModelName { get; set; }
        public DateTime PurchaseDate { get; set; }
        public double Price { get; set; }
        public string Currency { get; set; }
        public double PriceSEK { get; set; }

        public DateTime EndOfLife => PurchaseDate.AddYears(3);

        public Asset(string modelName, DateTime purchaseDate, double price, string currency, double priceSEK)
        {
            ModelName = modelName;
            PurchaseDate = purchaseDate;
            Price = price;
            Currency = currency;
            PriceSEK = priceSEK;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Model: {ModelName}");
            Console.WriteLine($"Purchase Date: {PurchaseDate.ToShortDateString()}");
            Console.WriteLine($"Price: {Price} {Currency}");
            Console.WriteLine($"Price (SEK): {PriceSEK}");
            Console.WriteLine($"End of Life: {EndOfLife.ToShortDateString()}");
        }
    }
}
