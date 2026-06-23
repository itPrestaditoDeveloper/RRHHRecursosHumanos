using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.CuentaContablePorPlanilla
{
    public class CrearCuentaContablePorPlanillaViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Cuenta Contable")]
        public string DescripcionCuentaContable { get; set; }
        public string CuentaContableAdmin { get; set; }
        public string CuentaContableVenta { get; set; }
        public bool EsDeduccion { get; set; }
    }
}