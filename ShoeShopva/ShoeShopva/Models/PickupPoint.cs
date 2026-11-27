
namespace ShoeShopva.models
{
    public class PickupPoint
    {
        public int Id { get; set; }

        public string Address { get; set; } = string.Empty;

        public City City { get; set; }
    }
}
