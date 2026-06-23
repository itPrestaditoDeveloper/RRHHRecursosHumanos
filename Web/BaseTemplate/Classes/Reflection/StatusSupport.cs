using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace BaseTemplate.Classes.Reflection
{
    public class StatusSupport
    {
        public bool Status { get; set; }
        public string[] Message { get; set; }
        public List<StatusMenu> Accions { get; set; }

        public StatusSupport()
        {
            Message = new[] { "Inactivo", "Activo"};
            Accions = new List<StatusMenu>();
        }

        public StatusSupport(bool status)
        {
            Message = new[] { "Inactivo", "Activo" };
            Status = status;
            Accions = new List<StatusMenu>();
            if (status)
            {
                Accions.Add(new StatusMenu { Name = "Editar",Action = "Edit",Ajax = false, Display = true});
                Accions.Add(new StatusMenu { Name = "Deshabilitar", Action = "Delete",Ajax = true, Display = true});
            }
            else
            {
                Accions.Add(new StatusMenu { Name = "Editar", Action = "Edit", Ajax = false, Display = false });
                Accions.Add(new StatusMenu("Habilitar", "Delete", true,true));
            }
        }

        public StatusSupport(bool status,string valueFalse, string valueTrue)
        {
            Message = new[] {valueFalse, valueTrue};
            Status = status;
            Accions = new List<StatusMenu>();
            if (status)
            {
                Accions.Add(new StatusMenu { Name = "Editar", Action = "Edit", Ajax = false });
                Accions.Add(new StatusMenu { Name = "Deshabilitar", Action = "Delete", Ajax = true });
            }
            else
            {
                Accions.Add(new StatusMenu { Name = "Editar", Action = "Edit", Ajax = false, Display = false });
                Accions.Add(new StatusMenu("Habilitar", "Delete", true, true));
            }
        }
    }
}