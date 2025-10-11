using System;

namespace Sorting.Model
{
    public class Transaction
    {
        public string OrderId { get; set; }
        public string CustomerId { get; set; }
        public string ProductId { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; }
        public int Quantity { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime OrderDate { get; set; }
        public int DeliveryTimeDays { get; set; }
        public string Region { get; set; }
        public string Returned { get; set; }
        public double TotalAmount { get; set; }
        public double ShippingCost { get; set; }
        public double ProfitMargin { get; set; }
        public int CustomerAge { get; set; }
        public string CustomerGender { get; set; }
    }
}
