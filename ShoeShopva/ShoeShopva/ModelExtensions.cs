
using ShoeShopva.models;

namespace ShoeShopva
{
    public static class ModelExtensions
    {
        public static decimal GetDiscountedPrice(this Product product)
        {
            return product.Price * (100 - product.Discount) / 100;
        }

        public static string GetStockText(this Product product)
        {
            if (product.StockQuantity == 0)
                return "Нет в наличии";

            if (product.StockQuantity < 10)
                return "Мало на складе";

            return "В наличии";
        }
    }
}
