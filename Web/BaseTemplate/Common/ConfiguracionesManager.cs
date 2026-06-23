using BaseTemplate.DB;
using BaseTemplate.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Common
{
    public static class ConfiguracionesManager
    {

        public static T GetType<T>(object customObject)
        {
            var converter = TypeDescriptor.GetConverter(typeof(T));
            return (T)converter.ConvertFrom(customObject);
        }


        public static  T GetConfiguration<T>(string llave)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    return GetType<T>(context.Configuraciones.FirstOrDefault(x => x.Llave == llave).ValorLlave);
                }
            }
            catch (Exception ex)
            {

                return default(T);

            }
        }

        public static string GetConfiguracion(string llave)
        {
            return GetConfiguration<string>(llave);
        }


        public static int GetConfiguracionId(string llave)
        {
            return GetConfiguration<int>(llave);
        }

        public static decimal GetConfiguracionDecimal(string llave)
        {
            try
            {
                return GetConfiguration<decimal>(llave);
            }
            catch (Exception e)
            {
                return 0m;
            }
           
        }

        public static void SetConfiguracion(string llave, string valorLlave)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Configuraciones.FirstOrDefault(x => x.Llave == llave);
                model.ValorLlave = valorLlave;
                context.SaveChanges();
                //context.SetConfigurationValueOfApplication(MemoryLoaderManager.CurrentIdAplicacion, llave, valorLlave);
            }
        }

        public static void SetConfiguracion(string llave, int valorLlave)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Configuraciones.FirstOrDefault(x => x.Llave == llave);
                model.ValorLlave = valorLlave.ToString();
                context.SaveChanges();
            }
        }


        public static int GetCorrelativo(string llave)
        {
            return GetConfiguracionId(llave);

        }


        public static void SumarCorrelativo(string llave)
        {
            SetConfiguracion(llave, GetConfiguracionId(llave) + 1);
        }

        //public static List<string> ObtenerUsuariosConPrivilegio(string privilegio)
        //{
        //    using (var CentralWS = new AuthenticationClient())
        //    {
        //        return CentralWS.GetListUserNamesByAspRole(privilegio).ToList();
               
        //    }
        //}


    }

    
}