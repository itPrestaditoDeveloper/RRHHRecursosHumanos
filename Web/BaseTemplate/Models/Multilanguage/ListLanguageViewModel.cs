using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Multilanguage
{
     public class ListLanguageViewModel
    {
        public bool Selected { get; set; }
        public int IdLanguage { get; set; }
        public string LanguageName { get; set; }
        public string FlagClass { get; set; }
    }
}