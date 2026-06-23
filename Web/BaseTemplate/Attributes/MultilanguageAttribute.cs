using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Attributes
{
    public class MultiLanguageAttribute : Attribute
    {
        public int NumericKey { get; }
        public string OptionalKey { get; }

        public MultiLanguageAttribute(int numericKey)
        {
            NumericKey = numericKey;
        }

        public MultiLanguageAttribute(string optionalKey)
        {
            OptionalKey = optionalKey;
        }

        public MultiLanguageAttribute(int numericKey, string optionalKey)
        {
            NumericKey = numericKey;
            OptionalKey = optionalKey;
        }
    }
}