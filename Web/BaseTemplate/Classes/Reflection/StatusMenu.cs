using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes.Reflection
{
    public class StatusMenu
    {
        public string Name { get; set; }
        public string Action { get; set; }
        public bool Ajax { get; set; }
        public bool Display { get; set; }
        

        public StatusMenu()
        {
            
        }

        public StatusMenu(string name, string action, bool ajax, bool display)
        {
            Name = name;
            Action = action;
            Ajax = ajax;
            Display = display;
        }
    }
}