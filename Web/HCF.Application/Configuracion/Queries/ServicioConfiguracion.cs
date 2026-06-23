using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Configuracion.Queries
{
    public class ServicioConfiguracion : IServicioConfiguracion
    {

        public T GetConfiguration<T>(string key)
        {
            try
            {
                //return GetType<T>("");
                using (var context = new HCF.Application.ServiceReferenceApplicationAuthenticacion.AuthenticationClient())
                {
                    var IdApplication = Convert.ToInt32(ConfigurationManager.AppSettings["IdAplicacion"]);
                    return GetType<T>(context.GetConfigurationValueOfApplication(IdApplication, key));
                }
            }
            catch (Exception ex)
            {
                return default(T);
            }
        }

        public T GetType<T>(object customObject)
        {

            var converter = TypeDescriptor.GetConverter(typeof(T));

            return (T)converter.ConvertFrom(customObject);

        }
    }
}
