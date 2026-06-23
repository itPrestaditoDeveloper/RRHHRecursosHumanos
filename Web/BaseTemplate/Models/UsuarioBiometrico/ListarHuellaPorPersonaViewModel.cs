using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.UsuarioBiometrico
{
    public class ListarHuellaPorPersonaViewModel
    {
        public int Id { get; set; }
        public int IdPersona { get; set; }
        public string Descripcion { get; set; }
        public int Indice { get; set; }
        public byte[] Imagen { get; set; }
        public string UrlImagen { get; set; }

    }
}