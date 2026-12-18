using System;

namespace Tumakov14
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string Developer { get; }
        public string Date { get; set; }

        public DeveloperInfoAttribute(string developer)
        {
            Developer = developer;
        }
    }
}