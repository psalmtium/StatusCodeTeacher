namespace StatusCodeTeacher.Models
{
    public class AgentCard
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string Version { get; set; }
        public A2ACapabilities Capabilities { get; set; }
        public List<AgentSkill> Skills { get; set; }
    }

    public class A2ACapabilities
    {
        public bool Streaming { get; set; }
        public bool PushNotifications { get; set; }
    }

    public class AgentSkill
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> InputModes { get; set; }
        public List<string> OutputModes { get; set; }
    }
}