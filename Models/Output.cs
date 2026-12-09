using System.Runtime.CompilerServices;

namespace Order_Manager_API.Models
{
    public class Output
    {
        private int Code { get; set; }
        private string? Message { get; set; }
        private string? Body { get; set; }

        public Output (OutputDefinition definition, string? body)
        {
            this.Code = definition.Code;
            this.Message = definition.Message;
            this.Body = body;
        }
    }
}
