namespace StoreApi.Models
{
    public class Product
    {
        public int id { get; set; }
        public string name { get; set; }
        public int price { get; set; }
        public bool isDeleted { get; set; } = false;

        public Category category { get; set; }
        public int categoryId { get; set; }

    }
}
