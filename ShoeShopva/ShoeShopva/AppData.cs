
using System.Collections.Generic;
using ShoeShopva.models;

namespace ShoeShopva
{
    public class AppData
    {
        public List<City> Cities { get; set; }
        public List<Manufacturer> Manufacturers { get; set; }
        public List<Measurement> Measurements { get; set; }
        public List<Order> Orders { get; set; }
        public List<OrderItem> OrderItems { get; set; }
        public List<PickupPoint> PickupPoints { get; set; }
        public List<Product> Products { get; set; }
        public List<ProductType> ProductTypes { get; set; }
        public List<Role> Roles { get; set; }
        public List<Status> Statuses { get; set; }
        public List<Supplier> Suppliers { get; set; }
        public List<User> Users { get; set; }

        public AppData()
        {
            Cities = new List<City>();
            Manufacturers = new List<Manufacturer>();
            Measurements = new List<Measurement>();
            Orders = new List<Order>();
            OrderItems = new List<OrderItem>();
            PickupPoints = new List<PickupPoint>();
            Products = new List<Product>();
            ProductTypes = new List<ProductType>();
            Roles = new List<Role>();
            Statuses = new List<Status>();
            Suppliers = new List<Supplier>();
            Users = new List<User>();
        }
    }
}
