using HCF.Application.Helpers.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Helpers.Notificaciones
{
    public class ConvertirPlantillaNotificacion
    {
        public static string ReemplazarVariables(string contenido, PlantillaNotificacionModel model)
        {
            return contenido
                .Replace("{nombre}", model.nombre)
                .Replace("{fecha}", model.fecha.ToString("dd/MM/yyyy"))
                .Replace("{anio}", model.anio.ToString());
        }

       


    }
}
