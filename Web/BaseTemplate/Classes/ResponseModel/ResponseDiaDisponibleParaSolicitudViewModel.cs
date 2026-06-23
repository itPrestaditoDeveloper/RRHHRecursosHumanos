using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes.ResponseModel
{
    public class ResponseDiaDisponibleParaSolicitudViewModel
    {
        public ResponseDiaDisponibleParaSolicitudViewModel() { }
        public ResponseDiaDisponibleParaSolicitudViewModel(bool resultado, string mensaje) {
            Resultado = resultado;
            Mensaje = mensaje;
        }


        public bool Resultado { get; set; }
        public string Mensaje { get; set; }
    }
}