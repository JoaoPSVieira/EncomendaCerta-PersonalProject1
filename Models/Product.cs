namespace Order_Manager_API.Models
{
    public class Product
    {
        public string SKU {  get; private set; }
        public int Quantity { get; private set; }
        public float Price { get; private set; }

        public Product(string SKU, int quantity,  float price)
        {
            this.SKU = SKU;
            this.Quantity = quantity;
            this.Price = price;
        }
    }
}
