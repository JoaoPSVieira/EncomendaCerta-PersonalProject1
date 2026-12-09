using Order_Manager_API.Enums;

namespace Order_Manager_API.Models
{
    public class Order
    {
        private Client Customer { get; set; }
        private string Address { get; set; }
        private string ID { get; set; }
        private string OrderNumber { get; set; }
        private Status CurrentStatus { get; set; }
        private float Total {  get; set; }
        private DateTime CreatedAt { get; set; }
        private List<Product> Products { get; set; } 

        public Order(Client client, string address, List<Product> products) 
        {
            this.Customer = client;
            this.Address = address;
            this.Products = products;
        }
    }
}
