namespace FoodDeliveryAPI
{
    public class Order
    {
        public int Id { get; set; }               // Primary Key
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? FoodName { get; set; }      // Must match GalleryItem.Title
        public string? Address { get; set; }
        public DateTime? OrderDate { get; set; } = DateTime.Now;
    }
}
