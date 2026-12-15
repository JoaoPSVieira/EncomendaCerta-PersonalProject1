using Order_Manager_API.Models;

namespace Order_Manager_API.Services
{
    public class OrderService
    {
        public float CalculateTotalPrice(Order order)
        {
            List<Product> product = GetProducts(order);
            float total = 0;

            foreach (Product productItem in product)
            {
                total += productItem.Price * productItem.Quantity;
            }

            return total;
        }

        // Auxiliary Methods
        
        private List<Product> GetProducts(Order order)
        {
            return order.Products;
        }

        // Gerar Número encomenda
    }
}
