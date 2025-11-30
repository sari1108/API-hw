namespace StoreApi.Models
{
    public class Category
    {
        public int id { get; set; }
        public string name { get; set; }

        ICollection<Product> products { get; set; }=new List<Product>();//קשר יחיד לרבים
    }
}
