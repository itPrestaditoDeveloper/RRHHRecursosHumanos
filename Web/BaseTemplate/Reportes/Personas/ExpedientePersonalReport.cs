using BaseTemplate.DB;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.Personas.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Personas
{
    public class ExpedientePersonalReport : BaseReport
    {
        public override void ConfigureDatasource(object parameters)
        {
            var idPersona = (int)parameters;

            using (var context = new CoreRecursosHumanosEntities())
            {
                var Persona = context.Personas.Find(idPersona);
                var list = new List<RptExpedientePersonaModel>();
                var historicoSueldo = Persona.HistoricoSueldoPorPersona.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona);
                var Puesto = Persona.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona);
                var Compania = Persona.HistoricoEmpresaPorPersonas.FirstOrDefault(x => x.EstadoHistoricoEmpresaPorPersonas);
                var Contrato = Persona.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona);

                var ListaNivelEducativo = Persona.NivelEducativoPorPersona.Where(x => x.EstadoNivelEducativo).Select(x => new RptNivelEducativoModel
                {
                    NivelEducativo = x.NivelEducativo.Descripcion,
                    CentroEducativo = x.CentroEducativo.Nombre,
                    Titulo = x.Profesiones.Descripcion
                }).ToList();

                var ListaAntecedentes = Persona.HistoricoEmpleoPorPersona.Where(x => x.EstadoHistoricoEmpleoPorPersona).Select(x => new RptAntecedentesLaboralesModel
                {
                    NombreEmpresa = x.NombreEmpresa,
                    TipoEmpresa = x.TipoEmpresa.Descripcion,
                    FechaIngreso = x.FechaIngreso,
                    FechaEgreso = x.FechaEgreso,
                    Puesto = x.CargoLaboral.DescripcionCargoLaboral
                }).ToList();

                var model = new RptExpedientePersonaModel
                {
                    EsEmpleadoContratado = Persona.Fk_IdTipoPersona == GetConfiguracionId("keyTipoPersonaContratada"),
                    Foto = Persona.Fotografia,
                    NombreEmpleado = Persona.Nombre + " " + Persona.Apellido,
                    Direccion = Persona.Direccion,
                    Telefono = Persona.TelefonoFijo,
                    Celular = Persona.TelefonoMovil,
                    FechaNacimiento = Persona.FechaNacimiento,
                    Nacionalidad = Persona.Nacionalidad.Descripcion,
                    EstadoCivil = Persona.EstadoCivil.Descripcion,
                    NumeroIdentidad = Persona.NumeroIdentidad,
                    Genero = Persona.TipoGenero.Descripcion,
                    Edad = (DateTime.Now - Persona.FechaNacimiento).Days / 365,
                    PoseeVehiculo = Persona.PoseeVehiculo,

                    Estado = Persona.EstadoPersona,
                    EstadoContratado = Persona.EstadoContrato,
                    CodigoEmpleado = Persona.CodigoEmpleado ?? 0,
                    Puesto = Puesto?.CargoLaboral?.DescripcionCargoLaboral ?? "",
                    Area = Puesto?.CargoLaboral?.Departament?.Area?.name ?? "",
                    Departamento = Puesto?.CargoLaboral?.Departament?.name ?? "",
                    Compania = Compania?.CompaniaRRHH?.NombreCompania ?? "",
                    TipoPlanilla = historicoSueldo?.TipoPlanilla?.Descripcion ?? "",
                    TipoContrato = Contrato?.TipoContrato?.Descripcion ?? "",
                    FechaContratacionInicial = Contrato?.FechaInicio ?? new DateTime(),
                    FechaContratacionFinal = Contrato?.FechaFinal ?? new DateTime(),

                    SueldoBase = historicoSueldo?.Monto ?? 0,
                    ContactoEmergencia = Persona.ContactoEmergencia,
                    CEParentesco = Persona.ParentezcoEmergencia,
                    CETelefono = Persona.TelefonoEmergencia
                };

                list.Add(model);
                document = new RptExpedientePersona();
                document.SetDataSource(list);
                document.Subreports[1].SetDataSource(ListaAntecedentes);
                document.Subreports[2].SetDataSource(ListaNivelEducativo);
                SetHeader();
                document.Refresh();

            }
        }
    }
}