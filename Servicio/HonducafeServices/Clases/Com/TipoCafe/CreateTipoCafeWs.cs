using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Com.TipoCafe
{
    public class CreateTipoCafeWs
    {
        public int IdTipoCafe { get; set; }
        public string DescripcionTipoCafe { get; set; }
        public string Observaciones { get; set; }
        public bool  EstadoTipoCafe { get; set; }
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}