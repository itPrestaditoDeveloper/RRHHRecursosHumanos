using System;
using BaseTemplate.Common;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BaseTemplate.SrvMantenimientos;
using BaseTemplate.Models.EstadoCivil;
using BaseTemplate.Models.TipoGenero;

using BaseTemplate.Classes.Reflection;
using BaseTemplate.Models.Turno;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.TipoParentesco;
using BaseTemplate.Models.TipoPersona;
using BaseTemplate.Models.TipoContrato;
using BaseTemplate.Models.TipoPermisos;
using BaseTemplate.Models.TipoPlanilla;
using BaseTemplate.Models.TipoAccionPersonal;
using BaseTemplate.Models.Profesiones;
using BaseTemplate.Models.NivelEducativo;
using BaseTemplate.Models.Idiomas;
using BaseTemplate.Models.Documentos;
using BaseTemplate.Models.TipoEmpresa;
using BaseTemplate.Models.Biometrico;
using BaseTemplate.Models.ConfiguracionHorasExtras;
using BaseTemplate.Models.Deducciones;
using BaseTemplate.Models.Ingresos;
using BaseTemplate.Models.TipoMotivoRetiro;
using BaseTemplate.Models.Nacionalidad;
using BaseTemplate.SrvRRHH;
using BaseTemplate.Models.Persona;
using BaseTemplate.DB;
using BaseTemplate.Models.Historicos;
using BaseTemplate.Models.Area;
using BaseTemplate.Models.Departamento;
using BaseTemplate.Models.CargoLaboral;
using BaseTemplate.Models.BancoRRHH;
using BaseTemplate.Models.TipoIndice;
using BaseTemplate.Models.Dias;
using BaseTemplate.Models.ResumenPagoHorasExtra;
using BaseTemplate.Models.HoraEntradaPorTurno;
using BaseTemplate.Models.TipoCalculo;
using BaseTemplate.Models.Variable;
using BaseTemplate.Models.Planilla;
using BaseTemplate.Planilla;
using BaseTemplate.Planilla.Modelos;
using BaseTemplate.Models.EstadoGeneral;
using BaseTemplate.Models.Feriados;
using BaseTemplate.Models.TiposDeLlamadosDeAtencion;
using BaseTemplate.Models.RegistroEntradaSalidaEmpleado;
using BaseTemplate.Models.Prestamo;
using BaseTemplate.Models.TipoNotificacion;

using BaseTemplate.Models.TipoPresuncionDeRiesgos;
using BaseTemplate.Models.TipoInstitucionMedica;
using BaseTemplate.Models.Prestaciones;
using BaseTemplate.Models.TipoPrestamo;
using BaseTemplate.Reportes.Prestaciones;
using BaseTemplate.Models.NivelDeGravedad;
using BaseTemplate.Models.AumentoSalarial;
using BaseTemplate.Models.Demanda;
using BaseTemplate.Models.TipoDemanda;
using BaseTemplate.Models.CuentaContablePorPlanilla;


namespace BaseTemplate.Infraestructura
{
    public static class AutoMapperConfiguration
    {

        public static void Configure()
        {
            AutoMapper.Mapper.Initialize(x =>
            {
                x.CreateMap<DB.Personas, ListarPersonaViewModel>()
                   .ForMember(d => d.IdPersona, o => o.MapFrom(z => z.Pk_IdPersonas))
                   //.ForMember(d => d.NroCuenta, o => o.MapFrom(z => z.NumeroCuenta))
                   .ForMember(d => d.NroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                   .ForMember(d => d.Nombre, o => o.MapFrom(z => $"{z.Nombre} {z.Apellido}"))
                   .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                   .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                   .ForMember(d => d.Genero, o => o.MapFrom(z => z.TipoGenero.Descripcion))
                   .ForMember(d => d.EstadoCivil, o => o.MapFrom(z => z.EstadoCivil.Descripcion))
                   .ForMember(d => d.Puesto, o => o.MapFrom(z => z.HistoricoPuestoPorPersona.FirstOrDefault(k => k.EstadoHistorialPuestoPorPersona).CargoLaboral.DescripcionCargoLaboral))
                   .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                   .ForMember(d => d.SueldoBase, o => o.MapFrom(z => z.HistoricoSueldoPorPersona.FirstOrDefault(k => k.EstadoHistoricoSueldoPorPesona).Monto))
                   .ForMember(d => d.NombreTipoPlanilla, o => o.MapFrom(z => z.HistoricoSueldoPorPersona.FirstOrDefault(k => k.EstadoHistoricoSueldoPorPesona).TipoPlanilla.Descripcion))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoPersona))
                   .ForMember(d => d.TipoContrato, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(k=>k.EstadoHistoricoContratoPorPersona).TipoContrato.Descripcion))
                    .ForMember(d => d.IdTipoContrato, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(k => k.EstadoHistoricoContratoPorPersona).Fk_IdTipoContrato))
                   .ForMember(d => d.FechaContratacionInicial, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(k => k.EstadoHistoricoContratoPorPersona).FechaInicio))
                   .ForMember(d => d.FechaContratacionFinal, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(k => k.EstadoHistoricoContratoPorPersona).FechaFinal))
                   //.ForMember(d => d.ConHijos, o => o.MapFrom(z => z.ParientesPorPersonas.Any(k => k.EstadoParientesPorPersonas && k.Fk_TipoParentesco == ConfiguracionesManager.GetConfiguracionId("TipoParentesco_IdHijo"))))
                   .ForMember(d => d.TipoPersona, o => o.MapFrom(z => z.TipoPersona.Descripcion))
                   .ForMember(d => d.Fk_IdTipoPersona, o => o.MapFrom(z => z.Fk_IdTipoPersona))
                   .ForMember(d => d.Profesiones, o => o.MapFrom(z => z.NivelEducativoPorPersona.Any(m => m.EstadoNivelEducativo) ? z.NivelEducativoPorPersona.Where(p => p.EstadoNivelEducativo).Select(l => l.Profesiones.Descripcion).Aggregate((v, y) => $"{v},{y}") : ""))
                   //.ForMember(d => d.HistorialEmpresas, o => o.MapFrom(z => z.HistoricoEmpleoPorPersona.Any(m => m.EstadoHistoricoEmpleoPorPersona) ? z.HistoricoEmpleoPorPersona.Where(p => p.EstadoHistoricoEmpleoPorPersona).Select(l => l.NombreEmpresa).Aggregate((v, y) => $"{v},{y}") : ""))
                   .ForMember(d => d.EstadoContratado, o => o.MapFrom(z => z.EstadoContrato))
                   .ForMember(d => d.ConRegistroHuella, o => o.MapFrom(z => z.HuellaDigitalPorPersona.Any(m => m.Estado)))
                   .ForMember(d => d.CodigoEmpleado, o => o.MapFrom(z => z.CodigoEmpleado ?? 0))
                   .ForMember(d => d.Departamento, o => o.MapFrom(z => z.HistoricoPuestoPorPersona.FirstOrDefault(k => k.EstadoHistorialPuestoPorPersona).CargoLaboral.Departament.name))
                   .ForMember(d => d.Area, o => o.MapFrom(z => z.HistoricoPuestoPorPersona.FirstOrDefault(k => k.EstadoHistorialPuestoPorPersona).CargoLaboral.Departament.Area.name))
                   ////.ForMember(d => d.UrlImagen, o => o.MapFrom(z => string.Format("data:image/gif;base64,{0}", Convert.ToBase64String(z.Fotografia ?? new byte[byte.MinValue]))))
                   .ForMember(d => d.UrlImagen, o => o.MapFrom(z => string.Format("/Base/GetImagenEmpleado?id={0}",z.Pk_IdPersonas)))

                   ;







                x.CreateMap<HistoricoContratoPorPersona, HistoricoContratoPorPersonaViewModel>()
                .ForMember(d => d.TipoContrato, o => o.MapFrom(z => z.TipoContrato.Descripcion));

                x.CreateMap<HistoricoEmpleoPorPersona, HistoricoEmpleoPorPersonaViewModel>()
                .ForMember(d => d.Cargo, o => o.MapFrom(z => z.CargoLaboral.DescripcionCargoLaboral))
                .ForMember(d => d.TipoEmpresa, o => o.MapFrom(z => z.TipoEmpresa.Descripcion))
                .ForMember(d => d.MotivoRetiro, o => o.MapFrom(z => z.TipoMotivoRetiro.Descripcion))
                .ForMember(d => d.Cargo, o => o.MapFrom(z => z.CargoLaboral.DescripcionCargoLaboral));

                x.CreateMap<HistoricoPuestoPorPersona, HistoricoPuestoPorPersonaViewModel>()
                .ForMember(d => d.Puesto, o => o.MapFrom(z => z.CargoLaboral.DescripcionCargoLaboral));

                x.CreateMap<HistoricoSueldoPorPersona, HistoricoSueldoPorPersonaViewModel>()
                .ForMember(d => d.TipoPlanilla, o => o.MapFrom(z => z.TipoPlanilla.Descripcion));

                x.CreateMap<HistoricoTurnoPorPersona, HistoricoTurnoPorPersonaViewModel>()
                .ForMember(d => d.Turno, o => o.MapFrom(z => z.Turno.Descripcion));
                //Map EstadoCivil
                x.CreateMap<CrearEstadoCivilViewModel, CrearEstadoCivilWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarEstadoCivilViewModel, EditarEstadoCivilWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoEstadoCivil, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<BaseTemplate.Models.CentrosEducativos.CentroEducativo, CentroEducativo>()
                    .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre));
                x.CreateMap<ListarEstadoCivilWs, EditarEstadoCivilViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListarEstadoCivilWs, ListarEstadoCivilViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.IdEstadoCivil))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));
                //Map Tipo Genero
                x.CreateMap<CrearTipoGeneroViewModel, CrearTipoGeneroWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarTipoGeneroViewModel, EditTipoGeneroWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoTipoGenero, o => o.MapFrom(z => true));
                x.CreateMap<ListTipoGeneroWs, EditarTipoGeneroViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListTipoGeneroWs, ListarTipoGeneroViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_TipoGenero))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTipoGenero)));

                //Tipo Permiso
                x.CreateMap<TipoPermiso, ListarTipoPermisoViewModel>()
                 .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                 .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoPermiso))
                 .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                //Map Turno
                x.CreateMap<CrearTurnoViewModel, Turno>()
                .ForMember(d => d.HoraEntrada, o => o.MapFrom(z => new TimeSpan(z.HoraEntrada.Hours, 0, 0)))
                 .ForMember(d => d.HoraSalida, o => o.MapFrom(z => new TimeSpan(z.HoraSalida.Hours, 0, 0)))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.EstadoTurno, o => o.MapFrom(z => true))
                 ;

                x.CreateMap<CrearDetalleTurnoViewModel, DetalleTurno>()
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                 ;



                x.CreateMap<EditarTurnoViewModel, EditarTurnoWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Pk_IdTurno, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoTurno, o => o.MapFrom(z => true));
                x.CreateMap<ListarTurnoWs, EditarTurnoViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListarTurnoWs, ListarTurnoViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTurno))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTurno)));
                //Map Tipo de parentesco      
                x.CreateMap<CrearTipoParentescoViewModel, CrearTipoParentescoWs>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarTipoParentescoViewModel, EditTipoParentescoWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoTipoParentesco, o => o.MapFrom(z => true));
                x.CreateMap<ListTipoParentescoWs, EditarTipoParentescoViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListTipoParentescoWs, ListarTipoParentescoViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.IdTipoParentesco))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTipoParentesco)));
                //Map EstadoCivil
                x.CreateMap<CrearTipoPersonaViewModel, CrearTipoPersonaWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarTipoPersonaViewModel, EditarTipoPersonaWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoTipoPersona, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarTipoPersonaWs, EditarTipoPersonaViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListarTipoPersonaWs, ListTipoPersonaViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.IdTipoPersona))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTipoPersona)));
                //Map Tipo de contrato
                x.CreateMap<CrearTipoContratoViewModel, CrearTipoContratoWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarTipoContratoViewModel, EditarTipoContratoWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoTipoContrato, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarTipoContratoWs, EditarTipoContratoViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListarTipoContratoWs, ListarTipoContratoViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.idTipoContrato))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTipoContrato)));




                //Map Tipo de planilla
                x.CreateMap<CrearTipoPlanillaViewModel, CrearTipoPlanillaWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarTipoPlanillaViewModel, EditarTipoPlanillaWs>()
                 .ForMember(d => d.idTipoPlanilla, o => o.MapFrom(z => z.Id))
                .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoTipoPlanilla, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarTipoPlanillaWs, EditarTipoPlanillaViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListarTipoPlanillaWs, ListarTipoPlanillaViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.IdTipoPlanilla))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTipoPlanilla)));
                //Map Tipo de accion personal
                x.CreateMap<CrearTipoAccionPersonalViewModel, CrearTipoAccionPersonalWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarTipoAccionPersonalViewModel, EditarTipoAccionPersonalWs>()
                  .ForMember(d => d.IdAccionPersonal, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoTipoAccionPersonal, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarTipoAccionPersonalWs, EditarTipoAccionPersonalViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListarTipoAccionPersonalWs, ListarTipoAccionPersonalViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoAccionPersonal))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTipoAccionPersonal)));
                //Map Profesiones
                x.CreateMap<CrearProfesionesViewModel, CrearProfesionWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.IdNivelEducativo, o => o.MapFrom(z => z.NivelEducativo.IdDropdown))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarProfesionesViewModel, EditarProfesionWs>()
                    .ForMember(d => d.Pk_IdProfesiones, o => o.MapFrom(z => z.Id))
                    .ForMember(d => d.IdNivelEducativo, o => o.MapFrom(z => z.NivelEducativo.IdDropdown))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoProfesiones, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<SrvMantenimientos.ListarProfesionWs, EditarProfesionesViewModel>()
                   .ForMember(d => d.NivelEducativo, o => o.MapFrom(z => new DropdownListSupport()))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<SrvMantenimientos.ListarProfesionWs, ListarProfesionesViewModel>()
                  .ForMember(d => d.NivelEducativo, o => o.MapFrom(z => z.NivelEducativo))
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdProfesiones))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoProfesiones)));

                //Map NivelEducativo
                x.CreateMap<CrearNivelEducativoViewModel, CrearNivelEducativoWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarNivelEducativoViewModel, EditarNivelEducativoWs>()
                    .ForMember(d => d.Pk_IdNivelEducativo, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoNivelEducativo, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarNivelEducativoWs, EditarNivelEducativoViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListarNivelEducativoWs, ListarNivelEducativoViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdNivelEducativo))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoNivelEducativo)));
                //Map Idioma
                x.CreateMap<CrearIdiomaViewModel, CrearIdiomaWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarIdiomaViewModel, EditarIdiomaWs>()
                    .ForMember(d => d.Pk_IdIdiomas, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoIdiomas, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarIdiomaWs, EditarIdiomaViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));



                x.CreateMap<ListarIdiomaWs, ListarIdiomaViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdIdiomas))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoIdiomas)));



                //Map documentos
                x.CreateMap<CrearDocumentosViewModel, CrearDocumentoWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarDocumentosViewModel, EditarDocumentoWs>()
                    .ForMember(d => d.Pk_IdDocumento, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoDocumentos, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarDocumentoWs, EditarDocumentosViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListarDocumentoWs, ListarDocumentosViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdDocumento))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoDocumentos)));
                //Map Tipo de empresa
                x.CreateMap<CrearTipoEmpresaViewModel, CrearTipoEmpresaWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarTipoEmpresaViewModel, EditarTipoEmpresaWs>()
                    .ForMember(d => d.Pk_IdTipoEmpresa, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoTipoEmpresa, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarTipoEmpresaWs, EditarTipoEmpresaViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListarTipoEmpresaWs, ListarTipoEmpresaViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoEmpresa))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTipoEmpresa)));
                //Map biometrico
                x.CreateMap<CrearBiometricoViewModel, CrearBiometricoWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Ip, o => o.MapFrom(z => z.Ip))
                   .ForMember(d => d.MacAddres, o => o.MapFrom(z => AutoMapper.Mapper.Map<MaskedImputSupport>(z.MacAddres).Valor))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarBiometricoViewModel, EditarBiometricoWs>()
                    .ForMember(d => d.Pk_IdBiometrico, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.Ip, o => o.MapFrom(z => z.Ip))
                   .ForMember(d => d.MacAddres, o => o.MapFrom(z => AutoMapper.Mapper.Map<MaskedImputSupport>(z.MacAddres).Valor))
                  .ForMember(d => d.EstadoBiometrico, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarBiometricoWs, EditarBiometricoViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Ip, o => o.MapFrom(z => z.Ip))
                   .ForMember(d => d.MacAddres, o => o.MapFrom(z => new MaskedImputSupport(z.MacAddres, "**-**-**-**-**-**")));
                x.CreateMap<ListarBiometricoWs, ListarBiometricoViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Ip, o => o.MapFrom(z => z.Ip))
                  .ForMember(d => d.MacAddres, o => o.MapFrom(z => z.MacAddres))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdBiometrico))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoBiometrico)));
                //Map Conf horas extras
                x.CreateMap<CrearConfiguracionHorasExtrasViewModel, CrearConfiguracionHorasExtrasWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   //    .ForMember(d => d.PorcentajeAplicar, o => o.MapFrom(z => z.PorcentajeAplicar))
                   //   .ForMember(d => d.MaxHoras, o => o.MapFrom(z => z.MaxHoras))
                   //  .ForMember(d => d.IdTurno, o => o.MapFrom(z => AutoMapper.Mapper.Map<DropdownListSupport>(z.Fk_IdTurno).IdDropdown))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarConfiguracionHorasExtrasViewModel, EditarConfirguracionHorasExtrasWs>()
                   .ForMember(d => d.Pk_IdConfiguracionHorasExtras, o => o.MapFrom(z => z.Id))
                //   .ForMember(d => d.IdTurno, o => o.MapFrom(z => AutoMapper.Mapper.Map<DropdownListSupport>(z.Fk_IdTurno).IdDropdown))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                //   .ForMember(d => d.MaxHoras, o => o.MapFrom(z => z.MaxHoras))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoConfiguracionHorasExtras, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarConfiguracionHorasExtrasWs, EditarConfiguracionHorasExtrasViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                //   .ForMember(d => d.PorcentajeAplicar, o => o.MapFrom(z => z.PorcentajeAplicar))
                //  .ForMember(d => d.MaxHoras, o => o.MapFrom(z => z.MaxHoras));

                x.CreateMap<ConfiguracionHorasExtras, ListarConfiguracionHorasExtrasViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                     .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdConfiguracionHorasExtras))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoConfiguracionHorasExtras)));

                //Map Deducciones
                x.CreateMap<CrearDeduccionesViewModel, CrearDeduccionesWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                   .ForMember(d => d.EsAcumulativo, o => o.MapFrom(z => z.EsAcumulativo))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));

                x.CreateMap<CrearDetalleDeduccionesViewModel, CrearDetalleDeduccionWs>()
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));


                x.CreateMap<ListarDetalleDeduccionesWs, ListarDetalleDeduccionesViewModel>()
                   .ForMember(d => d.IdDetalleDeduccion, o => o.MapFrom(z => z.IdDetalleDeducciones))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => z.Estado))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto));

                x.CreateMap<EditarDetalleDeduccionWs, EditarDetalleDeduccionViewModel>()
                   .ForMember(d => d.IdDetalleDeduccion, o => o.MapFrom(z => z.IdDetalleDeduccion))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.EsPorcentaje, o => o.MapFrom(z => z.Porcentaje > 0))
                   .ForMember(d => d.EsMonto, o => o.MapFrom(z => z.Monto > 0))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto));

                x.CreateMap<EditarDetalleDeduccionViewModel, EditarDetalleDeduccionWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));


                x.CreateMap<EditarDeduccionViewModel, EditarDeduccionesWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.EsAcumulativo, o => o.MapFrom(z => z.EsAcumulativo))
                   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));

                x.CreateMap<EditarDeduccionesWs, EditarDeduccionViewModel>()
                   .ForMember(d => d.IdDeduccion, o => o.MapFrom(z => z.IdDeduccion))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.EsAcumulativo, o => o.MapFrom(z => z.EsAcumulativo))
                   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda));

                x.CreateMap<Deducciones, ListarDeduccionesViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.EsAcumulativo, o => o.MapFrom(z => true))
                   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdDeducciones))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoDeduccion))
                  .ForMember(d => d.TipoCalculo, o => o.MapFrom(z => z.TipoCalculo.Descripcion))
                  .ForMember(d => d.AfectaPlanilla, o => o.MapFrom(z => z.AfectaPlanilla))
                  .ForMember(d => d.AsignacionAutomatica, o => o.MapFrom(z => z.AsignacionAutomaticaAEmpleado));

                x.CreateMap<SrvRRHH.ListarDeduccionesWs, DeduccionesPorPersonaViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                  .ForMember(d => d.IdDeduccion, o => o.MapFrom(z => z.Pk_IdDeducciones))
                  .ForMember(d => d.EsAcumulativo, o => o.MapFrom(z => z.Acumulativo));

                //Map ingresos
                x.CreateMap<CrearIngresosViewModel, Ingresos>()
                 .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                 .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.EstadoIngreso, o => o.MapFrom(z => true))
                 .ForMember(d => d.AfectaPlanilla, o => o.MapFrom(z => z.AfectaPlanilla))
                 .ForMember(d => d.Fk_IdTipoCalculo, o => o.MapFrom(z => z.IdTipoCalculo))
                 .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                 .ForMember(d => d.FormulaResultado, o => o.MapFrom(z => z.FormulaResultado))
                 .ForMember(d => d.FormulaValorAComparar, o => o.MapFrom(z => z.FormulaValorComparar))
                 .ForMember(d => d.AplicaSoloUnaVez, o => o.MapFrom(z => z.AplicaSoloUnaVez))
                 .ForMember(d => d.DetalleIngresos, o => o.MapFrom(z => z.DetalleIngresos))
                 .ForMember(d => d.AsignacionAutomaticaAEmpleado, o => o.MapFrom(z => z.AsignacionAutomaticaAEmpleado))
                 .ReverseMap()
                 .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdIngresos))
                 .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                 .ForMember(d => d.IdTipoCalculo, o => o.MapFrom(z => z.Fk_IdTipoCalculo))
                 .ForMember(d => d.AfectaPlanilla, o => o.MapFrom(z => z.AfectaPlanilla))
                 .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                 .ForMember(d => d.FormulaValorComparar, o => o.MapFrom(z => z.FormulaValorAComparar))
                 .ForMember(d => d.FormulaResultado, o => o.MapFrom(z => z.FormulaResultado))
                 .ForMember(d => d.AplicaSoloUnaVez, o => o.MapFrom(z => z.AplicaSoloUnaVez))
                 .ForMember(d => d.DetalleIngresos, o => o.MapFrom(z => z.DetalleIngresos.Where(i => i.EstadoDetalleIngresos).ToList()))
                 //.ForMember(d => d.IngresosPorTipoPlanilla, o => o.MapFrom(z => z.IngresosPorTipoPlanilla.Where(i => i.Estado).ToList()))
                 .ForMember(d => d.IngresosPorTipoPlanilla, o => o.Ignore())
                 .ForMember(d => d.AsignacionAutomaticaAEmpleado, o => o.MapFrom(z => z.AsignacionAutomaticaAEmpleado))
                 .ForMember(d => d.AsignacionAutomaticaAEmpleado, o => o.MapFrom(z => z.AsignacionAutomaticaAEmpleado));




                x.CreateMap<CrearDetalleIngresosViewModel, DetalleIngresos>()
                    .ForMember(d => d.Porcentaje, o => o.MapFrom(z => (z.EsPorcentaje ? z.Porcentaje : (decimal?)null)))
                    .ForMember(d => d.Monto, o => o.MapFrom(z => (!z.EsPorcentaje ? z.Monto : (decimal?)null)))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.EstadoDetalleIngresos, o => o.MapFrom(z => true))
                    .ForMember(d => d.MontoInicial, o => o.MapFrom(z => z.MontoInicial))
                    .ForMember(d => d.MontoFinal, o => o.MapFrom(z => z.MontoFinal))
                    .ReverseMap()
                    .ForMember(d => d.IdDetalleIngreso, o => o.MapFrom(z => z.Pk_IdDetalleIngresos))
                    .ForMember(d => d.MontoInicial, o => o.MapFrom(z => z.MontoInicial))
                    .ForMember(d => d.MontoFinal, o => o.MapFrom(z => z.MontoFinal))
                    .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                    .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                    .ForMember(d => d.EsPorcentaje, o => o.MapFrom(z => z.Porcentaje != 0));

                //x.CreateMap<IngresoPorTipoPlanillaViewModel, IngresosPorTipoPlanilla>()
                //    .ForMember(d => d.Fk_IdTipoPlanilla, o => o.MapFrom(z => z.IdTipoPlanilla))
                //    .ForMember(d => d.Recurrencia, o => o.MapFrom(z => z.Recurrencia))
                //    .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                //    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                //    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                //    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                //    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                //    .ReverseMap()
                //    .ForMember(d => d.IdIngresoPorTipoPlanilla, o => o.MapFrom(z => z.Pk_IngresosPorTipoPlanilla))
                //    .ForMember(d => d.IdTipoPlanilla, o => o.MapFrom(z => z.Fk_IdTipoPlanilla))
                //    .ForMember(d => d.Recurrencia, o => o.MapFrom(z => z.Recurrencia));





                //Map Deduccion

                x.CreateMap<CrearIngresosViewModel, Deducciones>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoDeduccion, o => o.MapFrom(z => true))
                  .ForMember(d => d.AfectaPlanilla, o => o.MapFrom(z => z.AfectaPlanilla))
                  .ForMember(d => d.Fk_IdTipoCalculo, o => o.MapFrom(z => z.IdTipoCalculo))
                  .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                  .ForMember(d => d.FormulaResultado, o => o.MapFrom(z => z.FormulaResultado))
                  .ForMember(d => d.FormulaValorAComparar, o => o.MapFrom(z => z.FormulaValorComparar))
                  .ForMember(d => d.AplicaSoloUnaVez, o => o.MapFrom(z => z.AplicaSoloUnaVez))
                  .ForMember(d => d.DetalleDeducciones, o => o.MapFrom(z => z.DetalleIngresos))
                  //.ForMember(d => d.DeduccionesPorTipoPlanilla, o => o.Ignore())
                  //.ForMember(d => d.DeduccionesPorTipoPlanilla, o => o.MapFrom(z => z.IngresosPorTipoPlanilla))
                  .ReverseMap()
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdDeducciones))
                  .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                  .ForMember(d => d.IdTipoCalculo, o => o.MapFrom(z => z.Fk_IdTipoCalculo))
                  .ForMember(d => d.AfectaPlanilla, o => o.MapFrom(z => z.AfectaPlanilla))
                  .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                  .ForMember(d => d.FormulaValorComparar, o => o.MapFrom(z => z.FormulaValorAComparar))
                  .ForMember(d => d.FormulaResultado, o => o.MapFrom(z => z.FormulaResultado))
                  .ForMember(d => d.AplicaSoloUnaVez, o => o.MapFrom(z => z.AplicaSoloUnaVez))
                  .ForMember(d => d.DetalleIngresos, o => o.MapFrom(z => z.DetalleDeducciones.Where(i => i.EstadoDetalleDeduccion).ToList()))
                  //.ForMember(d => d.IngresosPorTipoPlanilla, o => o.MapFrom(z => z.DeduccionesPorTipoPlanilla.Where(i => i.Estado).ToList()))
                  .ForMember(d => d.IngresosPorTipoPlanilla, o => o.Ignore())
                  .ForMember(d => d.AsignacionAutomaticaAEmpleado, o => o.MapFrom(z => z.AsignacionAutomaticaAEmpleado));


                x.CreateMap<CrearDetalleIngresosViewModel, DetalleDeducciones>()
                    .ForMember(d => d.Porcentaje, o => o.MapFrom(z => (z.EsPorcentaje ? z.Porcentaje : (decimal?)null)))
                    .ForMember(d => d.Monto, o => o.MapFrom(z => (!z.EsPorcentaje ? z.Monto : (decimal?)null)))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.EstadoDetalleDeduccion, o => o.MapFrom(z => true))
                    .ForMember(d => d.MontoInicial, o => o.MapFrom(z => z.MontoInicial))
                    .ForMember(d => d.MontoFinal, o => o.MapFrom(z => z.MontoFinal))
                    .ReverseMap()
                    .ForMember(d => d.IdDetalleIngreso, o => o.MapFrom(z => z.Pk_IdDetalleDeducciones))
                    .ForMember(d => d.MontoInicial, o => o.MapFrom(z => z.MontoInicial))
                    .ForMember(d => d.MontoFinal, o => o.MapFrom(z => z.MontoFinal))
                    .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                    .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                    .ForMember(d => d.EsPorcentaje, o => o.MapFrom(z => z.Porcentaje != 0));

                //x.CreateMap<IngresoPorTipoPlanillaViewModel, DeduccionesPorTipoPlanilla>()
                //    .ForMember(d => d.Fk_IdTipoPlanilla, o => o.MapFrom(z => z.IdTipoPlanilla))
                //    .ForMember(d => d.Recurrencia, o => o.MapFrom(z => z.Recurrencia))
                //    .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                //    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                //    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                //    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                //    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                //    .ReverseMap()
                //    .ForMember(d => d.IdIngresoPorTipoPlanilla, o => o.MapFrom(z => z.Pk_IdDeduccionesPorTipoPlanilla))
                //    .ForMember(d => d.IdTipoPlanilla, o => o.MapFrom(z => z.Fk_IdTipoPlanilla))
                //    .ForMember(d => d.Recurrencia, o => o.MapFrom(z => z.Recurrencia));
                ///////
                x.CreateMap<ListarDetalleIngresosWs, ListarDetalleIngresosViewModel>()
                   .ForMember(d => d.IdDetalleIngresos, o => o.MapFrom(z => z.IdDetalleIngresos))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => z.Estado))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto));

                x.CreateMap<EditarDetalleIngresosWs, EditarDetalleIngresosViewModel>()
                   .ForMember(d => d.IdDetalleIngresos, o => o.MapFrom(z => z.IdDetalleIngresos))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.EsMonto, o => o.MapFrom(z => z.Monto > 0))
                   .ForMember(d => d.EsPorcentaje, o => o.MapFrom(z => z.Porcentaje > 0))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto));

                x.CreateMap<EditarDetalleIngresosViewModel, EditarDetalleIngresosWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));


                x.CreateMap<EditarIngresosViewModel, EditarIngresosWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.IdIngreso, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));

                x.CreateMap<EditarIngresosWs, EditarIngresosViewModel>()
                   .ForMember(d => d.Id, o => o.MapFrom(z => z.IdIngreso))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda));

                x.CreateMap<Ingresos, ListarIngresosViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdIngresos))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoIngreso))
                  .ForMember(d => d.TipoCalculo, o => o.MapFrom(z => z.TipoCalculo.Descripcion))
                  .ForMember(d => d.AfectaPlanilla, o => o.MapFrom(z => z.AfectaPlanilla))
                  .ForMember(d => d.AsignacionAutomatica, o => o.MapFrom(z => z.AsignacionAutomaticaAEmpleado));

                x.CreateMap<Deducciones, ListarIngresosViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdDeducciones))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoDeduccion))
                  .ForMember(d => d.TipoCalculo, o => o.MapFrom(z => z.TipoCalculo.Descripcion))
                  .ForMember(d => d.AfectaPlanilla, o => o.MapFrom(z => z.AfectaPlanilla))
                  .ForMember(d => d.AsignacionAutomatica, o => o.MapFrom(z => z.AsignacionAutomaticaAEmpleado));

                x.CreateMap<SrvRRHH.ListarIngresosWs, IngresosPorPersonaViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                  .ForMember(d => d.IdIngreso, o => o.MapFrom(z => z.Pk_IdIngresos));


                //Map Tipo motivo retiro
                x.CreateMap<CrearTipoMotivoRetiroViewModel, CrearTipoMotivoRetiroWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<EditarTipoMotivoRetiroViewModel, EditarTipoMotivoRetiroWs>()
                    .ForMember(d => d.IdTipoMotivoRetiro, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.EstadoTipoMotivoRetiro, o => o.MapFrom(z => true))
                   .ForMember(d => d.Usuario, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));
                x.CreateMap<ListarTipoMotivoRetiroWs, EditarTipoMotivoRetiroViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                x.CreateMap<ListarTipoMotivoRetiroWs, ListarTipoMotivoRetiroViewModel>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoMotivoRetiro))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTipoMotivoRetiro)));



                x.CreateMap<CrearNacionalidadViewModel, CrearNacionalidadWs>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.FormatoTelefonico, o => o.MapFrom(z => z.FormatoTelefono))
                  .ForMember(d => d.FormatoIdentidad, o => o.MapFrom(z => z.FormatoIdentidad))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));

                x.CreateMap<ListarNacionalidadWs, ListarNacionalidadViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FormatoTelefono, o => o.MapFrom(z => z.FormatoTelefonico))
                   .ForMember(d => d.FormatoIdentidad, o => o.MapFrom(z => z.FormatoIdentidad))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)))
                   .ForMember(d => d.Id, o => o.MapFrom(z => z.IdNacionalidad));

                x.CreateMap<EditarNacionalidadWs, EditarNacionalidadViewModel>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FormatoTelefono, o => o.MapFrom(z => z.FormatoTelefonico))
                   .ForMember(d => d.FormatoIdentidad, o => o.MapFrom(z => z.FormatoIdentidad))
                   .ForMember(d => d.Id, o => o.MapFrom(z => z.IdNacionalidad));

                x.CreateMap<EditarNacionalidadViewModel, EditarNacionalidadWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FormatoTelefonico, o => o.MapFrom(z => z.FormatoTelefono))
                   .ForMember(d => d.FormatoIdentidad, o => o.MapFrom(z => z.FormatoIdentidad))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.Id));



                x.CreateMap<CrearCandidatoViewModel, CrearPersonaWs>()
                  .ForMember(d => d.IdTipoPersona, o => o.MapFrom(z => z.IdTipoPersona))
                  .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                  .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                  .ForMember(d => d.NumeroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                  .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                  .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                  .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                  .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
                  .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo))
                  .ForMember(d => d.IdGenero, o => o.MapFrom(z => z.IdGenero))
                  .ForMember(d => d.IdEstadoCivil, o => o.MapFrom(z => z.IdEstadoCivil))
                  .ForMember(d => d.Fotografia, o => o.Ignore())
                  .ForMember(d => d.Documentos, o => o.Ignore())
                  .ForMember(d => d.Enfermedades, o => o.MapFrom(z => new EnfermedadesPorPersonaWs()))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));


                x.CreateMap<CreatePersonaViewModel, CrearPersonaWs>()

                  .ForMember(d => d.IdTipoPersona, o => o.MapFrom(z => z.IdTipoPersona))
                  .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                  .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                  .ForMember(d => d.NumeroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                  .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                  .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                  .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                  .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
                  .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo))
                  .ForMember(d => d.IdGenero, o => o.MapFrom(z => z.IdGenero))
                  .ForMember(d => d.IdEstadoCivil, o => o.MapFrom(z => z.IdEstadoCivil))
                  .ForMember(d => d.EstadoContrato, o => o.MapFrom(z => z.EstadoContrato))
                  .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.IdNacionalidad))
                  .ForMember(d => d.IdPuesto, o => o.MapFrom(z => z.IdPuesto))
                  .ForMember(d => d.SalarioBase, o => o.MapFrom(z => z.SalarioBase))
                  .ForMember(d => d.IdTipoContrato, o => o.MapFrom(z => z.IdTipoContrato))
                  .ForMember(d => d.IdTurno, o => o.MapFrom(z => z.IdTurno))
                  .ForMember(d => d.IdTipoPanilla, o => o.MapFrom(z => z.IdTipoPanilla))
                  .ForMember(d => d.FechaContratacionInicial, o => o.MapFrom(z => z.FechaContratacionInicial))
                  .ForMember(d => d.FechaContratacionFinal, o => o.MapFrom(z => z.FechaContratacionFinal))
                  .ForMember(d => d.CodigoEmpleado, o => o.MapFrom(z => z.CodigoEmpleado))
                  .ForMember(d => d.Fotografia, o => o.Ignore())
                  .ForMember(d => d.Documentos, o => o.Ignore())
                  .ForMember(d => d.Enfermedades, o => o.MapFrom(z => new EnfermedadesPorPersonaWs()))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));


                x.CreateMap<NivelEducativoPorPersonaViewModel, NivelEducativoPorPersonaWs>()
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ReverseMap();

                x.CreateMap<FamiliaresPorPersonaViewModel, FamiliaresPorPersonaWs>()
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ReverseMap();


                x.CreateMap<ParientesPorPersonaViewModel, ParientesPorPersonaWs>()
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ForMember(d => d.IdPariente, o => o.MapFrom(z => z.IdPariente))
                  .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                  .ForMember(d => d.IdParentesco, o => o.MapFrom(z => z.IdParentesco))
                  .ForMember(d => d.Parentesco, o => o.MapFrom(z => z.Parentesco))
                  .ForMember(d => d.IdParientesPorPersona, o => o.MapFrom(z => z.IdParientesPorPersona))
                  .ReverseMap();


                x.CreateMap<IdiomasPorPersonaViewModel, IdiomasPorPersonaWs>()
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ForMember(d => d.IdIdioma, o => o.MapFrom(z => z.IdIdioma))
                  .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                  .ForMember(d => d.IdIdiomaPorPersona, o => o.MapFrom(z => z.IdIdiomaPorPersona))
                  .ForMember(d => d.EstadoIdiomaPorPersonaWs, o => o.MapFrom(z => z.Estado))
                  .ReverseMap();


                x.CreateMap<AntecedentesPorPersonaViewModel, AntecedentesPorPersonaWs>()
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ReverseMap()
                  .ForMember(d => d.Empresa, o => o.MapFrom(z => z.Empresa))
                  .ForMember(d => d.Telefono, o => o.MapFrom(z => z.Telefono))
                  .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                  .ForMember(d => d.FechaIngreso, o => o.MapFrom(Z => Z.FechaIngreso))
                  .ForMember(d => d.FechaEgreso, o => o.MapFrom(Z => Z.FechaEgreso));


                x.CreateMap<ReferenciasLaboralesPorPersonaViewModel, ReferenciaPorPersonaWs>()
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ReverseMap();


                x.CreateMap<IngresosPorPersonaViewModel, IngresosPorPersonaWs>()
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ReverseMap();


                x.CreateMap<DeduccionesPorPersonaViewModel, DeduccionesPorPersonaWs>()
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ReverseMap();


                x.CreateMap<DocumentosPorPersonaWs, DocumentosPorPersonaViewModel>()
                  .ForMember(d => d.IdDocumento, o => o.MapFrom(z => z.IdDocumento))
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ReverseMap();




                x.CreateMap<EditarPersonaWs, EditCandidatoViewModel>()
                   .ForMember(d => d.IdPersona, o => o.MapFrom(z => z.IdPersona))
                   .ForMember(d => d.IdTipoPersona, o => o.MapFrom(z => z.IdTipoPersona))
                   .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                   .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                   .ForMember(d => d.NumeroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                   .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                   .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                   .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                   .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
                   .ForMember(d => d.Fotografia, o => o.Ignore())
                   .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo))
                   .ForMember(d => d.IdGenero, o => o.MapFrom(z => z.IdGenero))
                   .ForMember(d => d.IdEstadoCivil, o => o.MapFrom(z => z.IdEstadoCivil))
                   .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.IdNacionalidad))
                   .ForMember(d => d.Enfermedades, o => o.MapFrom(d => d.Enfermedades));

                x.CreateMap<EnfermedadesPorPersonaWs, EnfermedadesPorPersonaViewModel>()
                   .ReverseMap();


                x.CreateMap<GetInfoPersonasWs, GetInfoPersonasViewModel>()
                   .ForMember(d => d.IdPersona, o => o.MapFrom(z => z.IdPersona))
                   .ForMember(d => d.IdTipoPersona, o => o.MapFrom(z => z.IdTipoPersona))
                   .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                   .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                   .ForMember(d => d.NumeroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                   .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                   .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                   .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                   .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
                   .ForMember(d => d.FechaInicio, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.FechaSalida, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.Fotografia, o => o.Ignore())
                   .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo))
                   .ForMember(d => d.IdGenero, o => o.MapFrom(z => z.IdGenero))
                   .ForMember(d => d.IdEstadoCivil, o => o.MapFrom(z => z.IdEstadoCivil))
                   .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.IdNacionalidad))
                   .ForMember(d => d.Enfermedades, o => o.MapFrom(z => z.Enfermedades));

                x.CreateMap<EditarPersonaWs, EditPersonasViewModel>()
                   .ForMember(d => d.IdPersona, o => o.MapFrom(z => z.IdPersona))
                   .ForMember(d => d.IdTipoPersona, o => o.MapFrom(z => z.IdTipoPersona))
                   .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                   .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                   .ForMember(d => d.NumeroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                   .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                   .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                   .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                   .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
                   .ForMember(d => d.FechaContratacionInicial, o => o.MapFrom(z => z.FechaContratacionInicial))
                   .ForMember(d => d.FechaContratacionFinal, o => o.MapFrom(z => z.FechaContratacionFinal ?? DateTime.Now))
                   .ForMember(d => d.Fotografia, o => o.Ignore())
                   .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo))
                   .ForMember(d => d.IdGenero, o => o.MapFrom(z => z.IdGenero))
                   .ForMember(d => d.IdEstadoCivil, o => o.MapFrom(z => z.IdEstadoCivil))
                   .ForMember(d => d.EstadoContrato, o => o.MapFrom(z => z.EstadoContrato))
                   .ForMember(d => d.IdPuesto, o => o.MapFrom(z => z.IdPuesto))
                   .ForMember(d => d.SalarioBase, o => o.MapFrom(z => z.SalarioBase))
                   .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.IdNacionalidad))
                   .ForMember(d => d.IdTurno, o => o.MapFrom(z => z.IdTurno))
                   .ForMember(d => d.IdTipoContrato, o => o.MapFrom(z => z.IdTipoContrato))
                   .ForMember(d => d.IdTipoPanilla, o => o.MapFrom(z => z.IdTipoPanilla))
                   .ForMember(d => d.IdCompania, o => o.MapFrom(z => z.IdCompania))
                   .ForMember(d => d.UrlImagen, o => o.MapFrom(z => z.UrlImagen))
                   .ForMember(d => d.Enfermedades, o => o.MapFrom(z => z.Enfermedades));



                x.CreateMap<EditPersonasViewModel, EditarPersonaWs>()
                   .ForMember(d => d.IdPersona, o => o.MapFrom(z => z.IdPersona))
                   .ForMember(d => d.IdTipoPersona, o => o.MapFrom(z => z.IdTipoPersona))
                   .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                   .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                   .ForMember(d => d.NumeroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                   .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                   .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                   .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                   .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
                   .ForMember(d => d.FechaContratacionInicial, o => o.MapFrom(z => z.FechaContratacionInicial))
                     .ForMember(d => d.FechaContratacionFinal, o => o.MapFrom(z => z.FechaContratacionFinal))
                   .ForMember(d => d.Fotografia, o => o.Ignore())
                   .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo))
                   .ForMember(d => d.IdGenero, o => o.MapFrom(z => z.IdGenero))
                   .ForMember(d => d.IdEstadoCivil, o => o.MapFrom(z => z.IdEstadoCivil))
                   .ForMember(d => d.EstadoContrato, o => o.MapFrom(z => z.EstadoContrato))
                   .ForMember(d => d.IdPuesto, o => o.MapFrom(z => z.IdPuesto))
                   .ForMember(d => d.SalarioBase, o => o.MapFrom(z => z.SalarioBase))
                   .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.IdNacionalidad))
                   .ForMember(d => d.IdTurno, o => o.MapFrom(z => z.IdTurno))
                   .ForMember(d => d.IdTipoContrato, o => o.MapFrom(z => z.IdTipoContrato))
                   .ForMember(d => d.IdTipoPanilla, o => o.MapFrom(z => z.IdTipoPanilla))
                   .ForMember(d => d.IdCompania, o => o.MapFrom(z => z.IdCompania))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.Enfermedades, o => o.MapFrom(z => new EnfermedadesPorPersonaWs()));


                x.CreateMap<EditCandidatoViewModel, EditarPersonaWs>()
                   .ForMember(d => d.IdPersona, o => o.MapFrom(z => z.IdPersona))
                   .ForMember(d => d.IdTipoPersona, o => o.MapFrom(z => z.IdTipoPersona))
                   .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                   .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                   .ForMember(d => d.NumeroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                   .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                   .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                   .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                   .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
                   .ForMember(d => d.Fotografia, o => o.Ignore())
                   .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo))
                   .ForMember(d => d.IdGenero, o => o.MapFrom(z => z.IdGenero))
                   .ForMember(d => d.IdEstadoCivil, o => o.MapFrom(z => z.IdEstadoCivil))
                   .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.IdNacionalidad))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.Enfermedades, o => o.MapFrom(z => new EnfermedadesPorPersonaWs()));

                x.CreateMap<CambiarEstatusRecursoViewModel, CambiarEstatusRecursoWs>()
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ReverseMap();

                //Areas
                x.CreateMap<CreateAreaViewModel, Area>()
                   .ForMember(d => d.name, o => o.MapFrom(z => z.name))
                   // .ForMember(d => d.IdCompaniaRRHH, o => o.MapFrom(z => AutoMapper.Mapper.Map<DropdownListSupport>(z.Compania).IdDropdown))
                   .ForMember(d => d.creationDate, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.modificationDate, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.createdBy, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.modifiedBy, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.status, o => o.MapFrom(z => true));
                x.CreateMap<Area, EditAreaViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.idArea))
                    .ForMember(d => d.name, o => o.MapFrom(z => z.name))
                    //  .ForMember(d => d.Compania, o => new DropdownListSupport())
                    .ReverseMap()
                    .ForMember(d => d.idArea, o => o.MapFrom(z => z.Id))
                    //  .ForMember(d => d.IdCompaniaRRHH, o => o.MapFrom(z => AutoMapper.Mapper.Map<DropdownListSupport>(z.Compania).IdDropdown))
                    .ForMember(d => d.modifiedBy, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.modificationDate, o => o.MapFrom(z => DateTime.Now));
                x.CreateMap<Area, ListAreaViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.idArea))
                   //  .ForMember(d => d.NombreCompania, o => o.MapFrom(z => z.CompaniaRRHH.NombreCompania))
                   .ForMember(d => d.name, o => o.MapFrom(z => z.name))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.status)));
                //x.CreateMap<ListAreaViewModel, EditAreaViewModel>();

                //Tipo Permiso


                //Cargo laboral.
                x.CreateMap<CreateCargoLaboralViewModel, CargoLaboral>()
                   .ForMember(d => d.DescripcionCargoLaboral, o => o.MapFrom(z => z.DescripcionCargoLaboral))
                   .ForMember(d => d.IdDepartamento, o => o.MapFrom(z => AutoMapper.Mapper.Map<DropdownListSupport>(z.Departamento).IdDropdown))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => true));
                x.CreateMap<CargoLaboral, EditCargoLaboralViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.IdCargoLaboral))
                    .ForMember(d => d.DescripcionCargoLaboral, o => o.MapFrom(z => z.DescripcionCargoLaboral))
                    .ForMember(d => d.Departamento, o => new DropdownListSupport())
                    .ReverseMap()
                    .ForMember(d => d.IdCargoLaboral, o => o.MapFrom(z => z.Id))
                    .ForMember(d => d.IdDepartamento, o => o.MapFrom(z => AutoMapper.Mapper.Map<DropdownListSupport>(z.Departamento).IdDropdown))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));
                x.CreateMap<CargoLaboral, ListCargoLaboralViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.IdCargoLaboral))
                   .ForMember(d => d.DescripcionDepartamento, o => o.MapFrom(z => z.Departament.name))
                    .ForMember(d => d.DescripcionArea, o => o.MapFrom(z => z.Departament.Area.name))
                   .ForMember(d => d.DescripcionCargoLaboral, o => o.MapFrom(z => z.DescripcionCargoLaboral))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));
                //Departamento
                x.CreateMap<CreateDepartamentoViewModel, Departament>()
                   .ForMember(d => d.name, o => o.MapFrom(z => z.name))
                  .ForMember(d => d.IdArea, o => o.Ignore())
                   .ForMember(d => d.creationDate, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.modificationDate, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.createdBy, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.modifiedBy, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.status, o => o.MapFrom(z => true));
                x.CreateMap<Departament, EditDepartamentoViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.idDepartament))
                    .ForMember(d => d.name, o => o.MapFrom(z => z.name))
                    .ForMember(d => d.Area, o => new DropdownListSupport())
                    .ReverseMap()
                    .ForMember(d => d.idDepartament, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.IdArea, o => o.Ignore())
                    .ForMember(d => d.modifiedBy, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.modificationDate, o => o.MapFrom(z => DateTime.Now));
                x.CreateMap<Departament, ListDepartamentoViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.idDepartament))
                   .ForMember(d => d.nameArea, o => o.MapFrom(z => z.Area.name))
                   .ForMember(d => d.name, o => o.MapFrom(z => z.name))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.status)));

                //Listas generales
                x.CreateMap<CompaniaRRHH, ListCompaniaViewModel>()
                   .ForMember(d => d.NombreCompania, o => o.MapFrom(z => z.NombreCompania))
                   .ForMember(d => d.IdCompaniaRRHH, o => o.MapFrom(z => z.IdCompaniaRRHH));
                x.CreateMap<Area, ListAreaGeneralViewModel>()
                   .ForMember(d => d.name, o => o.MapFrom(z => z.name))
                    .ForMember(d => d.idArea, o => o.MapFrom(z => z.idArea))
                   ;
                x.CreateMap<Departament, ListDeptoGeneralViewModel>()
                   .ForMember(d => d.name, o => o.MapFrom(z => z.name + " - " + z.Area.name));

                x.CreateMap<HoraEntradaPorTurno, ListarHoraEntradaPorTurnoViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdHoraEntradaPorTurno))
                    .ForMember(d => d.Turno, o => o.MapFrom(z => z.Turno.Descripcion))
                    .ForMember(d => d.TipoPlanilla, o => o.MapFrom(z => z.TipoPlanilla.Descripcion))
                    .ForMember(d => d.HoraEntrada, o => o.MapFrom(z => z.HoraEntrada))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));


                x.CreateMap<BancoRRHH, ListarBancoRRHHViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.IdBanco))
                    .ForMember(d => d.Nombre, o => o.MapFrom(z => z.NombreBanco))
                    .ForMember(d => d.Telefono, o => o.MapFrom(z => z.TelefonoBanco))
                    .ForMember(d => d.Fax, o => o.MapFrom(z => z.FaxBanco))
                    .ForMember(d => d.Correo, o => o.MapFrom(z => z.CorreoBanco))
                    .ForMember(d => d.Direccion, o => o.MapFrom(z => z.DireccionBanco))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoBanco)));

                x.CreateMap<CrearBancoRRHHViewModel, BancoRRHH>()
                    .ForMember(d => d.NombreBanco, o => o.MapFrom(z => z.Nombre))
                    .ForMember(d => d.TelefonoBanco, o => o.MapFrom(z => AutoMapper.Mapper.Map<MaskedImputSupport>(z.Telefono).Valor))
                    .ForMember(d => d.FaxBanco, o => o.MapFrom(z => z.Fax))
                    .ForMember(d => d.CorreoBanco, o => o.MapFrom(z => z.Correo))
                    .ForMember(d => d.DireccionBanco, o => o.MapFrom(z => z.Direccion))
                    .ForMember(d => d.EstadoBanco, o => o.MapFrom(z => true))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));


                x.CreateMap<BancoRRHH, EditarBancoRRHHViewModel>()
                    .ForMember(d => d.Nombre, o => o.MapFrom(z => z.NombreBanco))
                    .ForMember(d => d.Telefono, o => o.MapFrom(z => new MaskedImputSupport((z.TelefonoBanco ?? "").Replace("-", ""), "9999-9999")))

                    .ForMember(d => d.Fax, o => o.MapFrom(z => z.FaxBanco))
                    .ForMember(d => d.Correo, o => o.MapFrom(z => z.CorreoBanco))
                    .ForMember(d => d.Direccion, o => o.MapFrom(z => z.DireccionBanco))
                    .ReverseMap()
                    .ForMember(d => d.NombreBanco, o => o.MapFrom(z => z.Nombre))
                    .ForMember(d => d.TelefonoBanco, o => o.MapFrom(z => AutoMapper.Mapper.Map<MaskedImputSupport>(z.Telefono).Valor))
                    .ForMember(d => d.FaxBanco, o => o.MapFrom(z => z.Fax))
                    .ForMember(d => d.CorreoBanco, o => o.MapFrom(z => z.Correo))
                    .ForMember(d => d.DireccionBanco, o => o.MapFrom(z => z.Direccion))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name));

                x.CreateMap<TipoIndice, ListarTipoIndiceViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.IdTipoIndice))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Indice, o => o.MapFrom(z => z.Indice))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                x.CreateMap<CrearTipoIndiceViewModel, TipoIndice>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Indice, o => o.MapFrom(z => AutoMapper.Mapper.Map<DropdownListSupport>(z.Indice).IdDropdown))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => true));

                x.CreateMap<TipoIndice, EditarTipoIndiceViewModel>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Indice, o => o.MapFrom(z => new DropdownListSupport()))
                    .ReverseMap()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Indice, o => o.MapFrom(z => AutoMapper.Mapper.Map<DropdownListSupport>(z.Indice).IdDropdown))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));

                x.CreateMap<Dia, ListarDiasViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdDia))
                    .ForMember(d => d.Dia, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Indice, o => o.MapFrom(z => z.Indice))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                x.CreateMap<CrearDiasViewModel, Dia>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Indice, o => o.MapFrom(z => AutoMapper.Mapper.Map<DropdownListSupport>(z.Indice).IdDropdown))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => true));

                x.CreateMap<Dia, EditarDiasViewModel>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Indice, o => o.MapFrom(z => new DropdownListSupport()))
                    .ReverseMap()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Indice, o => o.MapFrom(z => AutoMapper.Mapper.Map<DropdownListSupport>(z.Indice).IdDropdown))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));

                x.CreateMap<ListaResumenHorasTrabajadasViewModel, ResumenHorasTrabajadasPorPlanilla>()
                   .ForMember(d => d.Fk_IdResumenHorasTrabajadas, o => o.MapFrom(z => z.Id))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => true));

                x.CreateMap<ResumenPagoHorasExtra, ListarPagoHorasExtraViewModel>()
                 .ForMember(d => d.NombreEmpleado, o => o.MapFrom(z => z.ResumenHorasTrabajadas.Personas.Nombre + " " + z.ResumenHorasTrabajadas.Personas.Apellido))
                 .ForMember(d => d.NombreTurno, o => o.MapFrom(z => z.DetalleTurnoPorDia.DetalleTurno.Turno.Descripcion))
                  .ForMember(d => d.Observacion, o => o.MapFrom(z => z.Observaciones))
                  .ForMember(d => d.FechaIngreso, o => o.MapFrom(z => z.ResumenHorasTrabajadas.FechaHoraEntradaRedondeada))
                   .ForMember(d => d.FechaSalida, o => o.MapFrom(z => z.ResumenHorasTrabajadas.FechaHoraSalidaRedondeada))
                    .ForMember(d => d.TipoContrato, o => o.MapFrom(z => z.ResumenHorasTrabajadas.Personas.HistoricoContratoPorPersona.FirstOrDefault(a => a.EstadoHistoricoContratoPorPersona).TipoContrato.Descripcion))
                     .ForMember(d => d.TipoPlanilla, o => o.MapFrom(z => z.ResumenHorasTrabajadas.Personas.HistoricoSueldoPorPersona.FirstOrDefault(a => a.EstadoHistoricoSueldoPorPesona).TipoPlanilla.Descripcion))
                      .ForMember(d => d.CodEmpleado, o => o.MapFrom(z => z.ResumenHorasTrabajadas.Personas.CodigoEmpleado))
                      .ForMember(d => d.ConPagoExtraNormal, o => o.MapFrom(z => z.ResumenHorasTrabajadas.Personas.PagoHoraExtraNormal))
                      ;

                x.CreateMap<ListarPagoHorasExtraViewModel, ResumenPagoHorasExtraPorPlanilla>()
                   .ForMember(d => d.Fk_IdResumenPagoHorasExtra, o => o.MapFrom(z => z.Pk_IdResumenPagoHorasExtra))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => true));

                x.CreateMap<TipoCalculo, ListarTipoCalculoViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoCalculo))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                x.CreateMap<CrearTipoCalculoViewModel, TipoCalculo>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));

                x.CreateMap<EditarTipoCalculoViewModel, TipoCalculo>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ReverseMap()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoCalculo))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));

                x.CreateMap<Variable, ListarVariableViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdVariable))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Observacion, o => o.MapFrom(z => z.Observaciones))
                    .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                x.CreateMap<CrearVariableViewModel, Variable>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Observaciones, o => o.MapFrom(z => z.Observacion))
                    .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));
                x.CreateMap<EditarVariableViewModel, Variable>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Observaciones, o => o.MapFrom(z => z.Observacion))
                    .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ReverseMap()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdVariable))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Observacion, o => o.MapFrom(z => z.Observaciones))
                    .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto));



                x.CreateMap<CrearPlanillaViewModel, DB.Planilla>()
                  .ForMember(d => d.EstadoPlanilla, o => o.MapFrom(z => true))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                  .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));




                x.CreateMap<CrearDetallePlanillaViewModel, DetallePlanilla>()
                   .ForMember(d => d.EstadoDetallePlanilla, o => o.MapFrom(z => true))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));

                x.CreateMap<DB.Planilla, ListarPlanillaViewModel>();

                x.CreateMap<DetallePlanilla, CrearDetallePlanillaViewModel>()
                   .ForMember(d => d.IdTipoPlanilla, o => o.MapFrom(z => z.Planilla.Fk_IdTipoPlanilla))
                   .ForMember(d => d.OtrosIngresos, o => o.MapFrom(z => z.IngresosPorDetallePlanilla.Where(a => a.Estado).ToList().Sum(a => a.Monto)))

                   .ForMember(d => d.TotalAjusteHorasExtra, o => o.MapFrom(z => z.TotalAjusteHorasExtra ?? 0))
                   .ForMember(d => d.OtrosIngresos, o => o.MapFrom(z => z.IngresosPorDetallePlanilla.Where(a => a.Estado).ToList().Sum(a => a.Monto)))
                   .ForMember(d => d.ListaDetalleIngresos, o => o.MapFrom(z => z.IngresosPorDetallePlanilla.Where(a => a.Estado).Select(AutoMapper.Mapper.Map<ListaIngresoDeduccionesPorPersonaViewModel>).ToList()))
                   .ForMember(d => d.ListaDetalleDeducciones, o => o.MapFrom(z => z.DeduccionesPorDetallePlanilla.Where(a => a.Estado).Select(AutoMapper.Mapper.Map<ListaIngresoDeduccionesPorPersonaViewModel>).ToList()))

                   .ForMember(d => d.CodEmpleado, o => o.MapFrom(z => z.Personas.CodigoEmpleado))
                   .ForMember(d => d.NombrePersona, o => o.MapFrom(z => z.Personas.Nombre + " " + z.Personas.Apellido))
                   .ForMember(d => d.Identidad, o => o.MapFrom(z => z.Personas.NumeroIdentidad))
                   .ForMember(d => d.NombreArea, o => o.MapFrom(z => z.Personas.HistoricoPuestoPorPersona.FirstOrDefault(a => a.EstadoHistorialPuestoPorPersona).CargoLaboral.Departament.name))
                   .ForMember(d => d.NombrePuesto, o => o.MapFrom(z => z.Personas.HistoricoPuestoPorPersona.FirstOrDefault(a => a.EstadoHistorialPuestoPorPersona).CargoLaboral.DescripcionCargoLaboral))
                   .ForMember(d => d.NombreTipoContrato, o => o.MapFrom(z => z.Personas.HistoricoContratoPorPersona.FirstOrDefault(a => a.EstadoHistoricoContratoPorPersona).TipoContrato.Descripcion))
                   .ForMember(d => d.FechaIngreso, o => o.MapFrom(z => z.Personas.HistoricoContratoPorPersona.FirstOrDefault(a => a.EstadoHistoricoContratoPorPersona).FechaInicio))
                   .ForMember(d => d.CentroCosto, o => o.MapFrom(z => z.Personas.HistoricoEmpresaPorPersonas.FirstOrDefault(a => a.EstadoHistoricoEmpresaPorPersonas).CompaniaRRHH.CodCentroCosto))
                 
                   ;

                x.CreateMap<Deducciones, IngresoDeduccionModel>()
                   .ForMember(d => d.ListaDetalle, o => o.MapFrom(z => z.DetalleDeducciones.Where(a => a.EstadoDetalleDeduccion).Select(AutoMapper.Mapper.Map<DetalleIngresoDeduccionModel>)))
                   .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdDeducciones))
                  ;

                x.CreateMap<DB.DetalleDeducciones, DetalleIngresoDeduccionModel>()
                 .ForMember(d => d.Pk_IdDetalleIngresos, o => o.MapFrom(z => z.Pk_IdDetalleDeducciones))
                ;

                x.CreateMap<Ingresos, IngresoDeduccionModel>()
                 .ForMember(d => d.ListaDetalle, o => o.MapFrom(z => z.DetalleIngresos.Where(a => a.EstadoDetalleIngresos).Select(AutoMapper.Mapper.Map<DetalleIngresoDeduccionModel>)))
                 .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdIngresos))
                ;

                x.CreateMap<DB.DetalleIngresos, DetalleIngresoDeduccionModel>()
                 .ForMember(d => d.Pk_IdDetalleIngresos, o => o.MapFrom(z => z.Pk_IdDetalleIngresos))
                ;

                x.CreateMap<ListaIngresoDeduccionesPorPersonaViewModel, IngresosPorDetallePlanilla>()
                   .ForMember(d => d.Fk_IdIngresos, o => o.MapFrom(z => z.IdIngresoDeduccion))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModifcadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));

                x.CreateMap<ListaIngresoDeduccionesPorPersonaViewModel, DeduccionesPorDetallePlanilla>()
                   .ForMember(d => d.Fk_IdDeducciones, o => o.MapFrom(z => z.IdIngresoDeduccion))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModifcadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));

                x.CreateMap<EstadoGeneral, ListarEstadoGeneralViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdEstadoGeneral))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                x.CreateMap<CrearEstadoGeneralViewModel, EstadoGeneral>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));
                x.CreateMap<EditarEstadoGeneralViewModel, EstadoGeneral>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ReverseMap()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdEstadoGeneral))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));


                x.CreateMap<Feriado, ListarFeriadosViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdFeriado))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.EsRecurrente, o => o.MapFrom(z => z.EsRecurrente))
                    .ForMember(d => d.Fecha, o => o.MapFrom(z => z.Fecha))
                    .ForMember(d => d.EsTodoElDia, o => o.MapFrom(z => z.EsTodoElDia))
                    .ForMember(d => d.HoraInicio, o => o.MapFrom(z => z.HoraInicio))
                    .ForMember(d => d.HoraFinal, o => o.MapFrom(z => z.HoraFinal))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                x.CreateMap<CrearFeriadosViewModel, Feriado>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.EsRecurrente, o => o.MapFrom(z => z.EsRecurrente))
                    .ForMember(d => d.Fecha, o => o.MapFrom(z => z.Fecha))
                    .ForMember(d => d.EsTodoElDia, o => o.MapFrom(z => z.EsTodoElDia))
                    .ForMember(d => d.HoraInicio, o => o.MapFrom(z => !z.EsTodoElDia ? (TimeSpan?)z.HoraInicio : null))
                    .ForMember(d => d.HoraFinal, o => o.MapFrom(z => !z.EsTodoElDia ? (TimeSpan?)z.HoraFinal : null))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModifcadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => true));

                x.CreateMap<EditarFeriadosViewModel, Feriado>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.EsRecurrente, o => o.MapFrom(z => z.EsRecurrente))
                    .ForMember(d => d.Fecha, o => o.MapFrom(z => z.Fecha))
                    .ForMember(d => d.EsTodoElDia, o => o.MapFrom(z => z.EsTodoElDia))
                    .ForMember(d => d.HoraInicio, o => o.MapFrom(z => !z.EsTodoElDia ? (TimeSpan?)z.HoraInicio : null))
                    .ForMember(d => d.HoraFinal, o => o.MapFrom(z => !z.EsTodoElDia ? (TimeSpan?)z.HoraFinal : null))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModifcadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                    .ReverseMap()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdFeriado))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.EsRecurrente, o => o.MapFrom(z => z.EsRecurrente))
                    .ForMember(d => d.Fecha, o => o.MapFrom(z => z.Fecha))
                    .ForMember(d => d.EsTodoElDia, o => o.MapFrom(z => z.EsTodoElDia))
                    .ForMember(d => d.HoraInicio, o => o.MapFrom(z => z.HoraInicio))
                    .ForMember(d => d.HoraFinal, o => o.MapFrom(z => z.HoraFinal));

                x.CreateMap<DeduccionesPorDetallePlanilla, ListaIngresoDeduccionesPorPersonaViewModel>()
                 .ForMember(d => d.IdIngresoDeduccion, o => o.MapFrom(z => z.Fk_IdDeducciones));

                x.CreateMap<IngresosPorDetallePlanilla, ListaIngresoDeduccionesPorPersonaViewModel>()
                .ForMember(d => d.IdIngresoDeduccion, o => o.MapFrom(z => z.Fk_IdIngresos));

                x.CreateMap<Prestamo, ListarPrestamoViewModel>()
                .ForMember(d => d.CodEmpleado, o => o.MapFrom(z => z.Personas.CodigoEmpleado))
                .ForMember(d => d.NombrePersona, o => o.MapFrom(z => z.Personas.Nombre + " " + z.Personas.Apellido))
                .ForMember(d => d.NumeroDeCuotas, o => o.MapFrom(z => z.NumeroDeCuotas))
                .ForMember(d => d.MontoDeCuota, o => o.MapFrom(z => z.MontoDeCuota))
                .ForMember(d => d.Razon, o => o.MapFrom(z => z.Razon))
                .ForMember(d => d.AprobadoPor, o => o.MapFrom(z => z.AprobadoPor))
                //.ForMember(d => d.CuotasPendientes, o => o.MapFrom(z => z.Saldo / z.Cuota))
                .ForMember(d => d.Saldo, o => o.MapFrom(z => z.MontoTotalAPagar - z.DetallePrestamo.Where(a => a.Estado).ToList().Sum(a => a.Monto)))
                .ForMember(d => d.EstadoGeneral, o => o.MapFrom(z => z.EstadoGeneral.Descripcion));

                x.CreateMap<DetallePrestamo, ListarDetallePrestamoViewModel>()
                .ForMember(d => d.DescripcionTipoCuota, o => o.MapFrom(z => z.TipoCuota.Descripcion));

                x.CreateMap<DeduccionPrestamoModel, DeduccionCuotaDePrestamoPorPlanilla>()
                .ForMember(d => d.Fk_IdPrestamo, o => o.MapFrom(z => z.IdPrestamo))
                .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));
                ;

                x.CreateMap<DeduccionCuotaDePrestamoPorPlanilla, DetallePrestamo>()
               .ForMember(d => d.Fk_IdDetallePlanilla, o => o.MapFrom(z => z.Fk_IdDetallePlanilla))
               .ForMember(d => d.Fk_IdTipoCuota, o => o.MapFrom(z => ConfiguracionesManager.GetConfiguracionId("TipoCuota_IdPlanilla")))
               .ForMember(d => d.NumeroDeCuota, o => o.MapFrom(z => z.Prestamo.DetallePrestamo.Where(a => a.Estado).Count() + 1))
               .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
               .ForMember(d => d.Estado, o => o.MapFrom(z => true))
               .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
               .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
               .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
               .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));
                ;

                ////Tipo Notificacion
                x.CreateMap<TipoNotificacionRRHH, ListarTipoNotificacionViewModel>()
                 .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoNotificacion))
                 .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTipoNotificacion)))
                    ;

                x.CreateMap<CrearTipoNotificacionViewModel, TipoNotificacionRRHH>()
                    .ForMember(d => d.EstadoTipoNotificacion, o => o.MapFrom(z => true))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));


                x.CreateMap<TipoInstitucionMedica, ListarTipoInstitucionMedicaViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoInstitucionMedica))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                x.CreateMap<CrearTipoInstitucionMedicaViewModel, TipoInstitucionMedica>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));
                x.CreateMap<EditarTipoInstitucionMedicaViewModel, TipoInstitucionMedica>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ReverseMap()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoInstitucionMedica))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));


                //////////Prestaciones
                x.CreateMap<DB.Prestaciones, ListaPrestacionesViewModel>()
                   .ForMember(d => d.NombreEmpleado, o => o.MapFrom(z => z.Personas.Nombre + " " + z.Personas.Apellido))
                   .ForMember(d => d.CodigoEmpleado, o => o.MapFrom(z => z.Personas.CodigoEmpleado))
                   .ForMember(d => d.MotivoRetiro, o => o.MapFrom(z => z.TipoMotivoRetiro.Descripcion))
                  ;

                x.CreateMap<DB.Prestaciones, VerInformacionPrestacionExistenteViewModel>()
                 .ForMember(d => d.NombreEmpleado, o => o.MapFrom(z => z.Personas.Nombre + " " + z.Personas.Apellido))
                 .ForMember(d => d.CodigoEmpleado, o => o.MapFrom(z => z.Personas.CodigoEmpleado))
                 .ForMember(d => d.MotivoRetiro, o => o.MapFrom(z => z.TipoMotivoRetiro.Descripcion))
                ;

                x.CreateMap<DB.Prestaciones, RptCalculoPrestacionesModel>()
                .ForMember(d => d.NombreEmpleado, o => o.MapFrom(z => z.Personas.Nombre + " " + z.Personas.Apellido))
                .ForMember(d => d.CodigoEmpleado, o => o.MapFrom(z => z.Personas.CodigoEmpleado))
                .ForMember(d => d.FechaContratacion, o => o.MapFrom(z => z.Personas.FechaContratacion))
                 .ForMember(d => d.NumIdentidad, o => o.MapFrom(z => z.Personas.NumeroIdentidad))
                .ForMember(d => d.MotivoRetiro, o => o.MapFrom(z => z.TipoMotivoRetiro.Descripcion))
               ;


                x.CreateMap<TiposLlamadosDeAtencion, ListarTiposDeLlamadosDeAtencionViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTiposLlamadosDeAtencion))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoTipoLlamadosDeAtencion)));

                x.CreateMap<CrearTiposDeLlamadosDeAtencionViewModel, TiposLlamadosDeAtencion>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.EstadoTipoLlamadosDeAtencion, o => o.MapFrom(z => true))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));

                x.CreateMap<EditarTiposDeLlamadosDeAtencionViewModel, TiposLlamadosDeAtencion>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ReverseMap()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTiposLlamadosDeAtencion))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion));
                
                  x.CreateMap<TipoDemanda, ListarTipoDemandaViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoDemanda))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                x.CreateMap<CrearTipoDemandaViewModel, TipoDemanda>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                    ;

                x.CreateMap<CrearTipoPresuncionDeRiesgosViewModel, TipoPresuncionDeRiesgo>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                ;

                x.CreateMap<TipoPresuncionDeRiesgo, ListarTipoPresuncionDeRiesgosViewModel>()
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoPresuncionDeRiesgo))
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                x.CreateMap<TipoPresuncionDeRiesgo, EditarTipoPresuncionDeRiesgosViewModel>()
                  .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdTipoPresuncionDeRiesgo))
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  ;

                x.CreateMap<TipoPrestamo, ListarTipoPrestamoViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_TipoPrestamo))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.DescripcionTipoPrestamo))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));

                x.CreateMap<CrearTipoDePrestamoViewModel, TipoPrestamo>()
                    .ForMember(d => d.DescripcionTipoPrestamo, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => true))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));

                x.CreateMap<EditarTipoDePrestamoViewModel, TipoPrestamo>()
                    .ForMember(d => d.DescripcionTipoPrestamo, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ReverseMap()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_TipoPrestamo))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.DescripcionTipoPrestamo));

                x.CreateMap<NivelDeGravedad, ListarNivelDeGravedadViewModel>()
                   .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdNivelDeGravedad))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Suspencion, o => o.MapFrom(z => z.ConSuspension))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.EstadoNivelDeGravedad)));

                x.CreateMap<CrearNivelDeGravedadViewModel, NivelDeGravedad>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.EstadoNivelDeGravedad, o => o.MapFrom(z => true))
                    .ForMember(d => d.ConSuspension, o => o.MapFrom(z => z.Suspension))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now));

                x.CreateMap<EditarNivelDeGravedadViewModel, NivelDeGravedad>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.ConSuspension, o => o.MapFrom(z => z.Suspension))
                    .ReverseMap()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.Pk_IdNivelDeGravedad))
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.Suspension, o => o.MapFrom(z => z.ConSuspension));

                x.CreateMap<Demanda, ListaDemandaViewModel>()
                    .ForMember(d => d.CodEmpleado, o => o.MapFrom(z => z.Personas.CodigoEmpleado))
                    .ForMember(d => d.NombreEmpleado, o => o.MapFrom(z => z.Personas.Nombre + " " + z.Personas.Apellido))
                    .ForMember(d => d.DescripcionTipoDemanda, o => o.MapFrom(z => z.TipoDemanda.Descripcion))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoDemanda))
                   ;

                x.CreateMap<AumentoSalarialPorPersona, ListaAumentoSalarialViewModel>()
                   .ForMember(d => d.CodEmpleado, o => o.MapFrom(z => z.Personas.CodigoEmpleado))
                   .ForMember(d => d.NombreEmpleado, o => o.MapFrom(z => z.Personas.Nombre + " " + z.Personas.Apellido))
                   .ForMember(d => d.EstadoSolicitud, o => o.MapFrom(z => z.EstadoGeneral.Descripcion))
                   .ForMember(d => d.DocumentoAumento, o => o.Ignore())
                  ;



                //Cuenta Contable
                x.CreateMap<CrearCuentaContablePorPlanillaViewModel, CuentaContablePorPlanilla>()
                   .ForMember(d => d.DescripcionCuentaContable, o => o.MapFrom(z => z.DescripcionCuentaContable))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.FechaModificado, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => true));

                x.CreateMap<CuentaContablePorPlanilla, EditarCuentaContablePorPlanillaViewModel>()
                    .ForMember(d => d.Id, o => o.MapFrom(z => z.IdCuentasContablePorPlanilla))
                    .ReverseMap()
                    .ForMember(d => d.IdCuentasContablePorPlanilla, o => o.MapFrom(z => z.Id))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => HttpContext.Current.User.Identity.Name))
                    .ForMember(d => d.FechaModificado, o => o.MapFrom(z => DateTime.Now));

                x.CreateMap<CuentaContablePorPlanilla, ListaCuentaContablePorPlanillaViewModel>()
                   .ForMember(d => d.Id, o => o.MapFrom(z => z.IdCuentasContablePorPlanilla))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => new StatusSupport(z.Estado)));


            });


        }
    }
}