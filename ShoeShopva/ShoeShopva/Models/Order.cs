
using System;
using System.Collections.Generic;

namespace ShoeShopva.models
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime DeliveryDate { get; set; }

        public int PickupPointId { get; set; }

        public PickupPoint PickupPoint { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }

        public string PickupCode { get; set; } = string.Empty;

        public int StatusId { get; set; }

        public Status Status { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
