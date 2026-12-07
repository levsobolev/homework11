namespace fortumakov.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DevelopreInfo2Attribute : Attribute
    {
        public string Developer { get; }
        public string Organization { get; }

        public DevelopreInfo2Attribute(string developer, string organization)
        {
            Developer = developer;
            Organization = organization;
        }
    }
}
