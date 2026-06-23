using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes.Reflection
{
    public class KeyConfigurationSupport
    {
        public string Key { get; set; }

        public KeyConfigurationSupport()
        {
            
        }  

        public KeyConfigurationSupport(string key)
        {
            Key = key;
        }
    }
}