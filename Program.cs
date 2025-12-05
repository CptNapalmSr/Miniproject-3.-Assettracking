// Miniproject 3. Assettracking

using System;
using System.Collections.Generic;

#nullable disable



namespace AssetTracking
{
    class Program
    {
        static List<Asset> assets = new List<Asset>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== ASSET TRACKING MENU ===");
                Console.WriteLine("1. Add Laptop");
                Console.WriteLine("2. Add Mobile Phone");
                Console.WriteLine("3. Show All Assets");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddLaptop();
                        break;
                    case "2":
                        AddMobilePhone();
                        break;
                    case "3":
                        PrintAssets();
                        break;
                    case "4":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid input!");
                        break;
                }
            }
        }

        static void AddLaptop()
        {
            Console.WriteLine("\nEnter laptop model (MacBook / Asus / Lenovo):");
            string model = Console.ReadLine();

            AddAsset(model, isLaptop: true);
        }

        static void AddMobilePhone()
        {
            Console.WriteLine("\nEnter phone model (iPhone / Samsung / Nokia):");
            string model = Console.ReadLine();

            AddAsset(model, isLaptop: false);
        }

        static void AddAsset(string model, bool isLaptop)
        {
            Console.Write("Purchase date (yyyy-mm-dd): ");
            DateTime purchaseDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Currency (USD/EUR): ");
            string currency = Console.ReadLine().ToUpper();

            Console.Write("Price in SEK: ");
            double priceSEK = double.Parse(Console.ReadLine());

            Asset asset;

            if (isLaptop)
                asset = new Laptop(model, purchaseDate, price, currency, priceSEK);
            else
                asset = new MobilePhone(model, purchaseDate, price, currency, priceSEK);

            assets.Add(asset);

            Console.WriteLine("Asset added successfully!");
        }

        static void PrintAssets()
        {
            Console.WriteLine("\n=== ALL ASSETS ===");

            foreach (var asset in assets)
            {
                Console.WriteLine("--------------------------");
                asset.PrintInfo();
            }

            if (assets.Count == 0)
                Console.WriteLine("No assets registered.");
        }
    }
}
