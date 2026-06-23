using BaseTemplate.DB;
using BaseTemplate.Helpers;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.Permisos.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Permisos
{
    public class PermisoReport : BaseReport
    {
        public override void ConfigureDatasource(object parameters)
        {
            var id = (int)parameters;
            using (var context = new CoreRecursosHumanosEntities())
            {
                var permiso = context.Permisos.Find(id);
                var EsTipoPermisoDia = permiso.Fk_IdTipoPermiso == GetConfiguracionId("TipoPermiso_IdPermisoDia");

                var CargoLaboral = permiso.Personas.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona).CargoLaboral;
                var list = new List<RptPermisoModel>();
                var model = new RptPermisoModel
                {
                    NombreEmpleado = permiso.Personas.Nombre + " " + permiso.Personas.Apellido,
                    CodEmpleado = permiso.Personas.CodigoEmpleado ?? 0,
                    FechaSolicitud = permiso.FechaSolicitud,

                    Puesto = CargoLaboral.DescripcionCargoLaboral,
                    Departamento = CargoLaboral.Departament.name,
                    Area = CargoLaboral.Departament.Area.name,
                    Motivo = permiso.Motivo,
                    TiempoSolicitado = permiso.TiempoSolicitado + (EsTipoPermisoDia ? " Dia(s)" : " Hora(s)"),
                    FechaHoraSalida = permiso.FechaHoraSalida,
                    FechaHoraRegreso = permiso.FechaHoraRegreso,
                    EsTipoPermisoDia = EsTipoPermisoDia
                };
                list.Add(model);

                document = new RptPermiso();
                document.SetDataSource(list);
                SetHeader();
                document.Refresh();
            }
        }
    }
}