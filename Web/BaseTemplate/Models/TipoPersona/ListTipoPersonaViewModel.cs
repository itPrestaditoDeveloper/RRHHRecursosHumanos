using System.ComponentModel;
using BaseTemplate.Classes.Reflection;

namespace BaseTemplate.Models.TipoPersona
{
    [DisplayName("Tipo de persona")]
    public class ListTipoPersonaViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}