using Order_Manager_API.Models;

namespace Order_Manager_API.Services
{
    public class OrderService
    {
        public float CalculateTotalPrice(Order order)
        {
            List<Product> product = order.GetProducts();
            float total = 0;

            foreach (Product productItem in product)
            {
                total += productItem.Price * productItem.Quantity;
            }

            return total;
        }
    }
}
