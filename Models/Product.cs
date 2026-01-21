namespace PolyDemo.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        // Quan trọng cho LAB 2
        public string CreatedBy { get; set; }
    }
}
