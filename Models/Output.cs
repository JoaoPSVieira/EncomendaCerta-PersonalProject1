namespace Order_Manager_API.Models
{
    public class Output
    {
        public int Code { get; private set; }
        public string? Message { get; private set; }
        public string? Body { get; private set; }

        public Output (OutputDefinition definition, string? body)
        {
            this.Code = definition.Code;
            this.Message = definition.Message;
            this.Body = body;
        }
    }
}
