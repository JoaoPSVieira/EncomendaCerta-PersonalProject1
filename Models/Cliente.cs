namespace Order_Manager_API.Models
{
    public class Cliente
    {
        private string Nome { get; set; }
        private string Email { get; set; }
        
        public Cliente(string nome, string email)
        {
            this.Nome = nome;
            this.Email = email;
        }
    }
}
