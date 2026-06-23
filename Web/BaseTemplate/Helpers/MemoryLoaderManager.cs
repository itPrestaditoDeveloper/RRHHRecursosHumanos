using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace BaseTemplate.Helpers
{
    public class MemoryLoaderManager
    {
        public static readonly int CurrentIdAplicacion = Convert.ToInt32(ConfigurationManager.AppSettings["IdAplicacion"]);

        static MemoryLoaderManager()
        {

        }

    }
}