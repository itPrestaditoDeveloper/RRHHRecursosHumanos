using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes.Reflection
{
    public class TextAreaSupport
    {
        public string Informacion { get; set; }

        public TextAreaSupport()
        {
            
        }

        public TextAreaSupport(string informacion)
        {
            try
            {
                Informacion = informacion.ToUpper();
            }
            catch (Exception ex)
            {
                
            }
            
        }
    }
}