namespace StatusCodeTeacher.Models
{
    public class A2ARequest
    {
        public string Jsonrpc { get; set; } = "2.0";
        public string Method { get; set; }
        public string Id { get; set; }
        public A2AMessage Params { get; set; }
    }

    public class A2AMessage
    {
        public string Role { get; set; }
        public List<A2APart> Parts { get; set; }
        public string MessageId { get; set; }
        public string TaskId { get; set; }
        public string Kind { get; set; } = "message";
    }

    public class A2APart
    {
        public string Kind { get; set; } = "text";
        public string Text { get; set; }
    }

    public class A2AResponse
    {
        public string Jsonrpc { get; set; } = "2.0";
        public string Id { get; set; }
        public A2ATask Result { get; set; }
    }

    public class A2ATask
    {
        public string TaskId { get; set; }
        public string State { get; set; } = "completed";
        public A2AMessage Message { get; set; }
    }
}