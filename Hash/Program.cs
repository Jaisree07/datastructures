using System;
using System.Collections.Generic;
using System.IO;
using Hashing.Model;
using Hashing.Controller;
using Hashing.View;

namespace Hashing
{
    class Program
    {
        static void Main(string[] args)
        {
            var controller = new HashController();
            var view = new HashView();

            string[] lines = File.ReadAllLines("sample.csv");
            for (int i = 1; i < lines.Length; i++)
            {
                string[] data = lines[i].Split(',');

                Customer c = new Customer
                {
                    CustomerId = int.Parse(data[0]),
                    Age = int.Parse(data[1]),
                    Gender = data[2],
                    ItemPurchased = data[3],
                    Category = data[4],
                    PurchaseAmount = double.Parse(data[5]),
                    Location = data[6],
                    Size = data[7],
                    Color = data[8],
                    Season = data[9],
                    ReviewRating = double.Parse(data[10]),
                    SubscriptionStatus = data[11],
                    ShippingType = data[12],
                    DiscountApplied = data[13],
                    PromoCodeUsed = data[14],
                    PreviousPurchases = int.Parse(data[15]),
                    PaymentMethod = data[16],
                    FrequencyOfPurchases = data[17]
                };

                controller.InsertChaining(c);
                controller.InsertOpenAddressing(c);
            }
            while (true)
            {
                Console.Write("\nEnter Customer ID to see history or press 0 to exit: ");
                int searchId = int.Parse(Console.ReadLine());
                if (searchId == 0) break;

                var chainResult = controller.SearchChaining(searchId);
                view.ShowChainingResults(chainResult);

                var openResult = controller.SearchOpenAddressing(searchId);
                view.ShowOpenAddressingResult(openResult);
            }
        }
    }
}
