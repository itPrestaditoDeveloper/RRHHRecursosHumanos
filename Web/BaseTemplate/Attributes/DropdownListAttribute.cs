using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Attributes
{
    public class DropdownListAttribute : Attribute
    {
        public string NombreCampo { get; set; }
    }
}