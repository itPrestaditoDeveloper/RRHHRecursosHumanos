using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.CuentaContablePorPlanilla
{
    [DisplayName("Lista Cuentas Contables")]
    public class ListaCuentaContablePorPlanillaViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Descripcion")]
        public string DescripcionCuentaContable { get; set; }
        public string CuentaContableAdmin { get; set; }
        public string CuentaContableVenta { get; set; }
        public bool EsDeduccion { get; set; }

        [Display(Name = "Estado")]
        public StatusSupport Estado { get; set; }
    }
}