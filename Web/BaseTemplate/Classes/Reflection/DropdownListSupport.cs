using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Classes.Reflection
{
    public class DropdownListSupport
    {
        public int IdDropdown { get; set; }
        public IEnumerable ListOfInformation { get; set; }
        public SelectList ListToShowOnComboBox { get; set; }

        public DropdownListSupport()
        {
            
        }

        public DropdownListSupport(IEnumerable listInformation, string id, string value)
        {
            ListToShowOnComboBox = new SelectList(listInformation, id, value);
        }
        public DropdownListSupport(IEnumerable listInformation)
        {
            ListToShowOnComboBox = new SelectList(listInformation, "name", "value");
        }
    }
}