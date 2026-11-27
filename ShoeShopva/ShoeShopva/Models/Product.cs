
namespace ShoeShopva.models
{
    public class Product
    {
        public int Id { get; set; }

        public string Article { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public int MeasurementId { get; set; }

        public Measurement Measurement { get; set; }

        public decimal Price { get; set; }

        public int SupplierId { get; set; }

        public Supplier Supplier { get; set; }

        public int ManufacturerId { get; set; }

        public Manufacturer Manufacturer { get; set; }

        public int ProductTypeId { get; set; }

        public ProductType ProductType { get; set; }

        public int Discount { get; set; }

        public int StockQuantity { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Photo { get; set; } = string.Empty;
    }
}
