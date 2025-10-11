using System;

namespace Hashing.Model
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string ItemPurchased { get; set; }
        public string Category { get; set; }
        public double PurchaseAmount { get; set; }
        public string Location { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
        public string Season { get; set; }
        public double ReviewRating { get; set; }
        public string SubscriptionStatus { get; set; }
        public string ShippingType { get; set; }
        public string DiscountApplied { get; set; }
        public string PromoCodeUsed { get; set; }
        public int PreviousPurchases { get; set; }
        public string PaymentMethod { get; set; }
        public string FrequencyOfPurchases { get; set; }

        public override string ToString()
        {
            return $"{CustomerId,-3} | {ItemPurchased,-12} | {Category,-12} | ${PurchaseAmount,-6} | {PaymentMethod,-10} | {FrequencyOfPurchases}";
        }
    }
}
