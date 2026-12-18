using System;

namespace Tumakov14
{
    [AttributeUsage(AttributeTargets.Class)]
    public class AuthorInfoAttribute : Attribute
    {
        public string Developer { get; }
        public string Organization { get; }

        public AuthorInfoAttribute(string developer, string organization)
        {
            Developer = developer;
            Organization = organization;
        }
    }
}