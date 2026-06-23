using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BaseTemplate.Classes.Reflection;

namespace BaseTemplate.Attributes
{
    public class ListActionStatusAttribute : Attribute
    {
        public bool Status { get; }
        public List<HtmlHelper> Actions { get; }

        public ListActionStatusAttribute()
        {
            
        }

        public ListActionStatusAttribute(bool status,List<HtmlHelper> actions)
        {
            Status = status;
            Actions = actions;
        }
    }
}