namespace fortumakov.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DevelopreInfoAttribute : Attribute
    {
        public string Developer { get; }
        public string DevelopmentDate { get; }

        public DevelopreInfoAttribute(string developer, string developmentDate)
        {
            Developer = developer;
            DevelopmentDate = developmentDate;
        }
    }
}
