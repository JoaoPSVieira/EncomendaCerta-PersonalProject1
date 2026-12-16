using Order_Manager_API.Enums;

namespace Order_Manager_API.Models
{
    public class Order
    {
        public Client Customer { get; private set; }
        public string Address { get; private set; }
        public string ID { get; private set; }
        public string OrderNumber { get; private set; }
        public Status CurrentStatus { get; private set; }
        public float Total {  get; private set; }
        public DateTime CreatedAt { get; private set; }
        public List<Product> Products { get; private set; } 

        public Order(Client client, string address, List<Product> products) 
        {
            this.Customer = client;
            this.Address = address;
            this.Products = products;
        }

        // Getters
        public List<Product> GetProducts()
        {
            return this.Products;
        }

        // Setters
        public void SetStatus(Status newStatus)
        {
            this.CurrentStatus = newStatus;
        }
}
