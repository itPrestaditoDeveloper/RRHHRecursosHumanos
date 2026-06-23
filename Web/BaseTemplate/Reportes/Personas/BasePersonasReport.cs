using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Reportes.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Personas
{
    public class BasePersonasReport : BaseReport
    {
        public List<RptPersonaModel> GetListReportePersonas(int[] List)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var listPersonas = new List<RptPersonaModel>();
                foreach (var idpersona in List)
                {
                    var person = context.Personas.Find(idpersona);
                    var contratoActual = person.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona);
                    listPersonas.Add(
                        new RptPersonaModel
                        {
                            TituloReporte = "Reporte de Personas",
                            FiltrosAplicados = "",
                            Nombre = person.Nombre + " " + person.Apellido,
                            CodigoEmpleado = person.CodigoEmpleado ?? 0,
                            Departamento = person.CargoLaboral?.Departament?.name ?? "",
                            Area = person.CargoLaboral?.Departament?.Area.name ?? "",
                            Puesto = person.CargoLaboral?.DescripcionCargoLaboral ?? "",
                            Estado = person.EstadoContrato ? "Activo" : "Inactivo",
                            EstadoCivil = person.EstadoCivil.Descripcion,
                            Genero = person.TipoGenero.Descripcion,
                            NroIdentidad = person.NumeroIdentidad,
                            TipoPersona = person.TipoPersona.Descripcion,
                            SueldoBase = person.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0,
                            Profesion = person.NivelEducativoPorPersona.Any(m => m.EstadoNivelEducativo) ? person.NivelEducativoPorPersona.Where(p => p.EstadoNivelEducativo).Select(l => l.Profesiones.Descripcion).Aggregate((v, y) => $"{v},{y}") : "",

                            FechaContratacionInicial = contratoActual?.FechaInicio ?? new DateTime(),
                            FechaContratacionFinal = contratoActual?.FechaFinal ?? new DateTime(),
                            ConHijos = person.ParientesPorPersonas.Any(k => k.EstadoParientesPorPersonas && k.Fk_TipoParentesco == ConfiguracionesManager.GetConfiguracionId("TipoParentesco_IdHijo")),
                            EsContratoPermanente = contratoActual?.Fk_IdTipoContrato == GetConfiguracionId("TipoContrato_IdPermanente"),
                            ConContratoFinalizado = !person.EstadoContrato,
                            Direccion = person.Direccion

                        });
                }

                return listPersonas;

            }
        }

        public override void ConfigureDatasource(object parameters)
        {
            var list = parameters as int[];

            var modelList = GetListReportePersonas(list);

            document.SetDataSource(modelList);
            SetHeader();
            document.Refresh();
        }
    }
}