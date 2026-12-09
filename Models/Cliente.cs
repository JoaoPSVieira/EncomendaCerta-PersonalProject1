namespace Order_Manager_API.Models
{
    public class Client
    {
        private string Name { get; set; }
        private string Email { get; set; }
        
        public Client(string name, string email)
        {
            this.Name = name;
            this.Email = email;
        }
    }
}
