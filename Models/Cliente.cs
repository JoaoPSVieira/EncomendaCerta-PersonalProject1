namespace Order_Manager_API.Models
{
    public class Client
    {
        public string Name { get; private set; }
        public string Email { get; private set; }
        
        public Client(string name, string email)
        {
            this.Name = name;
            this.Email = email;
        }
    }
}
