namespace Order_Manager_API.Models
{
    public class Product
    {
        private string SKU {  get; set; }
        private int Quantity { get; set; }
        private float Price { get; set; }

        public Product(string SKU, int quantity,  float price)
        {
            this.SKU = SKU;
            this.Quantity = quantity;
            this.Price = price;
        }
    }
}
