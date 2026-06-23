using HonducafeServices.Clases.Basculas;
using HonducafeServices.Clases.Basculas.EstadoTransaccion;
using HonducafeServices.Clases.Basculas.Ubicaciones;
using HonducafeServices.Clases.Basculas.TipoTransaccion;
using HonducafeServices.Clases.Basculas.Vehiculos;
using HonducafeServices.Clases.Com.Descuentos;
using HonducafeServices.Clases.Com.TipoCafe;
using HonducafeServices.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using HonducafeServices.Clases.Mantenimientos.EstadoCivil;
using HonducafeServices.Clases.Mantenimientos.TipoGenero;
using HonducafeServices.Clases.Mantenimientos.Turno;
using HonducafeServices.Clases.Mantenimientos.TipoParentesco;
using HonducafeServices.Clases.Mantenimientos.TipoPersona;
using HonducafeServices.Clases.Mantenimientos.TipoPlanilla;
using HonducafeServices.Clases.Mantenimientos.TipoContrato;
using HonducafeServices.Clases.Mantenimientos.TipoAccionPersonal;
using HonducafeServices.Clases.Mantenimientos.Profesion;
using HonducafeServices.Clases.Mantenimientos.NivelEducativo;
using HonducafeServices.Clases.Mantenimientos.Idiomas;
using HonducafeServices.Clases.Mantenimientos.Documento;
using HonducafeServices.Clases.Mantenimientos.Biometrico;
using HonducafeServices.Clases.Mantenimientos.TipoEmpresa;
using HonducafeServices.Clases.RecursosHumanos.Personas;
using HonducafeServices.Clases.Mantenimientos.ConfiguracionHorasExtras;
using HonducafeServices.Clases.Mantenimientos.Deducciones;
using HonducafeServices.Clases.Mantenimientos.Ingresos;
using HonducafeServices.Clases.Mantenimientos.TipoMotivoRetiro;
using HonducafeServices.Clases.Mantenimientos.Nacionalidad;

namespace HonducafeServices.Infraestructura7
{
    public class AutoMapperConfiguration
    {
        public static void Configure()
        {
            AutoMapper.Mapper.Initialize(x =>
            {
                ///RRHH
                //Estado civil
                x.CreateMap<CrearEstadoCivilWs, EstadoCivil>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                   .ForMember(d => d.EstadoEstadoCivil, o => o.MapFrom(z => true));
                x.CreateMap<EditarEstadoCivilWs, EstadoCivil>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                x.CreateMap<EstadoCivil, ListarEstadoCivilWs>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.IdEstadoCivil, o => o.MapFrom(z => z.Pk_IdEstadoCivil))
                  .ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoEstadoCivil));
                //Map Tipo Genero
                x.CreateMap<CrearTipoGeneroWs, TipoGenero>()
                 .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.ModificadorPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.EstadoTipoGenero, o => o.MapFrom(z => true));
                x.CreateMap<EditTipoGeneroWs, TipoGenero>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.EstadoTipoGenero, o => o.MapFrom(z => true))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadorPor, o => o.MapFrom(z => z.Usuario));

                x.CreateMap<TipoGenero, ListTipoGeneroWs>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.Pk_TipoGenero, o => o.MapFrom(z => z.Pk_TipoGenero))
                  .ForMember(d => d.EstadoTipoGenero, o => o.MapFrom(z => z.EstadoTipoGenero));
                //Map Turnos
                x.CreateMap<Turno, ListarTurnoWs>();
                x.CreateMap<CrearTurnoWs, Turno>()
                 .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.HoraEntrada, o => o.MapFrom(z => z.HoraEntrada))
                 .ForMember(d => d.HoraSalida, o => o.MapFrom(z => z.HoraSalida))
                 .ForMember(d => d.EstadoTurno, o => o.MapFrom(z => true));
                x.CreateMap<EditarTurnoWs, Turno>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.HoraEntrada, o => o.MapFrom(z => z.HoraEntrada))
                   .ForMember(d => d.HoraSalida, o => o.MapFrom(z => z.HoraSalida))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                //Map TipoParentesco
                x.CreateMap<CrearTipoParentescoWs, TipoParentesco>()
                 .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.EstadoTipoParentesco, o => o.MapFrom(z => true));
                x.CreateMap<EditTipoParentescoWs, TipoParentesco>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                x.CreateMap<TipoParentesco, ListTipoParentescoWs>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.IdTipoParentesco, o => o.MapFrom(z => z.Pk_IdTipoParentesco))
                  .ForMember(d => d.EstadoTipoParentesco, o => o.MapFrom(z => z.EstadoTipoParentesco));
                //Map TipoPersona
                x.CreateMap<CrearTipoPersonaWs, TipoPersona>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                   .ForMember(d => d.EstadoTipoPersona, o => o.MapFrom(z => true));
                x.CreateMap<EditarTipoPersonaWs, TipoPersona>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                x.CreateMap<TipoPersona, ListarTipoPersonaWs>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.IdTipoPersona, o => o.MapFrom(z => z.Pk_IdTipoPersona))
                  .ForMember(d => d.EstadoTipoPersona, o => o.MapFrom(z => z.EstadoTipoPersona));
                //Map TipoPlanilla
                x.CreateMap<CrearTipoPlanillaWs, TipoPlanilla>()
                 .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.EstadoTipoPlanilla, o => o.MapFrom(z => true));
                x.CreateMap<EditarTipoPlanillaWs, TipoPlanilla>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                x.CreateMap<TipoPlanilla, ListarTipoPlanillaWs>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.IdTipoPlanilla, o => o.MapFrom(z => z.Pk_IdTipoPlanilla))
                  .ForMember(d => d.EstadoTipoPlanilla, o => o.MapFrom(z => z.EstadoTipoPlanilla));
                //Map TipoContrato
                x.CreateMap<CrearTipoContratoWs, TipoContrato>()
                 .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.EstadoTipoContrato, o => o.MapFrom(z => true));
                x.CreateMap<EditarTipoContratoWs, TipoContrato>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                x.CreateMap<TipoContrato, ListarTipoContratoWs>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.idTipoContrato, o => o.MapFrom(z => z.Pk_IdTipoContrato))
                  .ForMember(d => d.EstadoTipoContrato, o => o.MapFrom(z => z.EstadoTipoContrato));
                //Map Tipo Accion de personal
                x.CreateMap<CrearTipoAccionPersonalWs, TipoAccionPersonal>()
                 .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                 .ForMember(d => d.EstadoTipoAccionPersonal, o => o.MapFrom(z => true));
                x.CreateMap<EditarTipoAccionPersonalWs, TipoAccionPersonal>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                x.CreateMap<TipoAccionPersonal, ListarTipoAccionPersonalWs>();
                //Map Profesiones
                x.CreateMap<CrearProfesionWs, Profesiones>()
            .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
            .ForMember(d => d.Fk_IdNivelEducativo, o => o.MapFrom(z => z.IdNivelEducativo))
            .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
            .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
            .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
            .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
            .ForMember(d => d.EstadoProfesiones, o => o.MapFrom(z => true));
                x.CreateMap<EditarProfesionWs, Profesiones>()
                   .ForMember(d => d.Fk_IdNivelEducativo, o => o.MapFrom(z => z.IdNivelEducativo))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));

                x.CreateMap<Profesiones, ListarProfesionWs>()
                   .ForMember(d => d.IdNivelEducativo, o => o.MapFrom(z => z.Fk_IdNivelEducativo))
                   .ForMember(d => d.NivelEducativo, o => o.MapFrom(z => z.NivelEducativo.Descripcion));

                //Map NivelEducativo
                x.CreateMap<CrearNivelEducativoWs, NivelEducativo>()
                .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                .ForMember(d => d.EstadoNivelEducativo, o => o.MapFrom(z => true));
                x.CreateMap<EditarNivelEducativoWs, NivelEducativo>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                x.CreateMap<NivelEducativo, ListarNivelEducativoWs>();
                //Map Idiomas
                x.CreateMap<CrearIdiomaWs, Idiomas>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                    .ForMember(d => d.EstadoIdiomas, o => o.MapFrom(z => true));
                x.CreateMap<EditarIdiomaWs, Idiomas>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                x.CreateMap<Idiomas, ListarIdiomaWs>();
                //Map Documento
                x.CreateMap<CrearDocumentoWs, Documento>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                    .ForMember(d => d.EstadoDocumentos, o => o.MapFrom(z => true));

                x.CreateMap<EditarDocumentoWs, Documento>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));

                x.CreateMap<Documento, DocumentosPorPersonaWs>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.IdDocumento, o => o.MapFrom(z => z.Pk_IdDocumento));

                x.CreateMap<Documento, ListarDocumentoWs>();
                //Map Biometrico
                x.CreateMap<CrearBiometricoWs, Biometrico>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.MacAddres, o => o.MapFrom(z => z.MacAddres))
                    .ForMember(d => d.Ip, o => o.MapFrom(z => z.Ip))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                    .ForMember(d => d.EstadoBiometrico, o => o.MapFrom(z => true))
                     .ForMember(d => d.CodigoBiometrico, o => o.MapFrom(z => z.CodigoBiometrico));
                x.CreateMap<EditarBiometricoWs, Biometrico>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                   .ForMember(d => d.CodigoBiometrico, o => o.MapFrom(z => z.CodigoBiometrico));
                x.CreateMap<Biometrico, ListarBiometricoWs>();
                //Map Tipo empresa
                x.CreateMap<CrearTipoEmpresaWs, TipoEmpresa>()
                    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                    .ForMember(d => d.EstadoTipoEmpresa, o => o.MapFrom(z => true));
                x.CreateMap<EditarTipoEmpresaWs, TipoEmpresa>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                x.CreateMap<TipoEmpresa, ListarTipoEmpresaWs>();
                //Map Tipo empresa
                //x.CreateMap<CrearConfiguracionHorasExtrasWs, ConfiguracionHorasExtras>()
                //    .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                //    .ForMember(d => d.PorcentajeAplicar, o => o.MapFrom(z => z.PorcentajeAplicar))
                //    .ForMember(d => d.Fk_IdTurno, o => o.MapFrom(z => z.IdTurno))
                //    .ForMember(d => d.MaxHoras, o => o.MapFrom(z => z.MaxHoras))
                //    .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                //    .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                //    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                //    .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                //    .ForMember(d => d.EstadoConfiguracionHorasExtras, o => o.MapFrom(z => true));
                //x.CreateMap<EditarConfirguracionHorasExtrasWs, ConfiguracionHorasExtras>()
                //   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                //   .ForMember(d => d.PorcentajeAplicar, o => o.MapFrom(z => z.PorcentajeAplicar))
                //    .ForMember(d => d.Fk_IdTurno, o => o.MapFrom(z => z.IdTurno))
                //    .ForMember(d => d.MaxHoras, o => o.MapFrom(z => z.MaxHoras))
                //   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                //   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                //x.CreateMap<ConfiguracionHorasExtras, ListarConfiguracionHorasExtrasWs>()
                //.ForMember(d => d.Turno, o => o.MapFrom(z => z.Turno.Descripcion))
                //.ForMember(d => d.IdTurno, o => o.MapFrom(z => z.Fk_IdTurno));
                ////Deducciones
                //x.CreateMap<CrearDeduccionesWs, Deducciones>()
                //   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                //   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                //   .ForMember(d => d.Acumulativo, o => o.MapFrom(z => z.EsAcumulativo))
                //   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                //   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                //   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                //   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                //   .ForMember(d => d.EstadoDeduccion, o => o.MapFrom(z => true));

                //x.CreateMap<CrearDetalleDeduccionWs, DetalleDeducciones>()
                //   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                //   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                //   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                //   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                //   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                //   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                //   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                //   .ForMember(d => d.EstadoDetalleDeduccion, o => o.MapFrom(z => true));


                x.CreateMap<EditarDetalleDeduccionWs, DetalleDeducciones>()
                 //  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.ModificadoPor))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.ModificadoPor))
                   .ForMember(d => d.EstadoDetalleDeduccion, o => o.MapFrom(z => true));

                x.CreateMap<EditarDeduccionesWs, Deducciones>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor));


                x.CreateMap<Deducciones, EditarDeduccionesWs>()
                   .ForMember(d => d.IdDeduccion, o => o.MapFrom(z => z.Pk_IdDeducciones))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                  // .ForMember(d => d.EsAcumulativo, o => o.MapFrom(z => z.Acumulativo))
                   ;


                x.CreateMap<DetalleDeducciones, EditarDetalleDeduccionWs>()
                   .ForMember(d => d.IdDetalleDeduccion, o => o.MapFrom(z => z.Pk_IdDetalleDeducciones))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto));

                x.CreateMap<DetalleDeducciones, ListarDetalleDeduccionesWs>()
                   .ForMember(d => d.IdDetalleDeducciones, o => o.MapFrom(z => z.Pk_IdDetalleDeducciones))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Deducciones.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoDetalleDeduccion))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto));


                x.CreateMap<Deducciones, ListarDeduccionesWs>();

                //Ingresos

                //x.CreateMap<CrearIngresosWs, Ingresos>()
                //   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                //   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda))
                //   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                //   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                //   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                //   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                //   .ForMember(d => d.EstadoIngreso, o => o.MapFrom(z => true));

                //x.CreateMap<CrearDetalleIngresosWs, DetalleIngresos>()
                //   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                //   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                //   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                //   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                //   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                //   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                //   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                //   .ForMember(d => d.EstadoDetalleIngresos, o => o.MapFrom(z => true));


                x.CreateMap<EditarDetalleIngresosWs, DetalleIngresos>()
                   //.ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.ModificadoPor))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.ModificadoPor))
                   .ForMember(d => d.EstadoDetalleIngresos, o => o.MapFrom(z => true));

                x.CreateMap<EditarIngresosWs, Ingresos>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.ModificadoPor));


                x.CreateMap<Ingresos, EditarIngresosWs>()
                   .ForMember(d => d.IdIngreso, o => o.MapFrom(z => z.Pk_IdIngresos))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Leyenda));


                x.CreateMap<DetalleIngresos, EditarDetalleIngresosWs>()
                   .ForMember(d => d.IdDetalleIngresos, o => o.MapFrom(z => z.Pk_IdDetalleIngresos))
                   //.ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto));

                x.CreateMap<DetalleIngresos, ListarDetalleIngresosWs>()
                   .ForMember(d => d.IdDetalleIngresos, o => o.MapFrom(z => z.Pk_IdDetalleIngresos))
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Ingresos.Descripcion))
                   .ForMember(d => d.Porcentaje, o => o.MapFrom(z => z.Porcentaje))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoDetalleIngresos))
                   .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto));

                x.CreateMap<Ingresos, ListarIngresosWs>();

                //TipoMotivoRetiro
                x.CreateMap<CrearTipoMotivoRetiroWs, TipoMotivoRetiro>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.Usuario))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario))
                   .ForMember(d => d.EstadoTipoMotivoRetiro, o => o.MapFrom(z => true));
                x.CreateMap<EditarTipoMotivoRetiroWs, TipoMotivoRetiro>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                   .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.Usuario));
                x.CreateMap<TipoMotivoRetiro, ListarTipoMotivoRetiroWs>();



                x.CreateMap<Nacionalidad, ListarNacionalidadWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FormatoTelefonico, o => o.MapFrom(z => z.FormatoTelefonico))
                   .ForMember(d => d.FormatoIdentidad, o => o.MapFrom(z => z.FormatoIdentidad))
                   .ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoNacionalidad))
                   .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.Pk_IdNacionalidad));

                x.CreateMap<CrearNacionalidadWs, Nacionalidad>()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                  .ForMember(d => d.FormatoTelefonico, o => o.MapFrom(z => z.FormatoTelefonico))
                  .ForMember(d => d.FormatoIdentidad, o => o.MapFrom(z => z.FormatoIdentidad))
                  .ForMember(d => d.EstadoNacionalidad, o => o.MapFrom(z => true))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor));

                x.CreateMap<Nacionalidad, EditarNacionalidadWs>()
                   .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Descripcion))
                   .ForMember(d => d.FormatoTelefonico, o => o.MapFrom(z => z.FormatoTelefonico))
                   .ForMember(d => d.FormatoIdentidad, o => o.MapFrom(z => z.FormatoIdentidad))
                   .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.Pk_IdNacionalidad));

                #region Personas
                x.CreateMap<Personas, ListarPersonaWs>()
                    .ForMember(d => d.IdPersona, o => o.MapFrom(z => z.Pk_IdPersonas))
                   
                    // .ForMember(d => d.NroCuenta, o => o.MapFrom(z => z.NumeroCuenta))
                    .ForMember(d => d.NroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                    .ForMember(d => d.Nombre, o => o.MapFrom(z => $"{z.Nombre} {z.Apellido}"))
                    .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                    .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                    .ForMember(d => d.Genero, o => o.MapFrom(z => z.TipoGenero.Descripcion))
                    .ForMember(d => d.EstadoCivil, o => o.MapFrom(z => z.EstadoCivil.Descripcion))
                    .ForMember(d => d.Puesto, o => o.MapFrom(z => z.CargoLaboral.DescripcionCargoLaboral +" / " + z.CargoLaboral.Departament.name))
                    .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                    .ForMember(d => d.SueldoBase, o => o.MapFrom(z => z.HistoricoSueldoPorPersona.FirstOrDefault(k => k.EstadoHistoricoSueldoPorPesona).Monto))
                    .ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoPersona))
                    .ForMember(d => d.TipoPersona, o => o.MapFrom(z => z.TipoPersona.Descripcion))
                    .ForMember(d => d.Profesiones, o => o.MapFrom(z => z.NivelEducativoPorPersona.Any(m => m.EstadoNivelEducativo) ? z.NivelEducativoPorPersona.Where(p => p.EstadoNivelEducativo).Select(l => l.Profesiones.Descripcion).Aggregate((v, y) => $"{v},{y}") : ""))
                    .ForMember(d => d.HistorialEmpresas, o => o.MapFrom(z => z.HistoricoEmpleoPorPersona.Any(m => m.EstadoHistoricoEmpleoPorPersona) ? z.HistoricoEmpleoPorPersona.Where(p => p.EstadoHistoricoEmpleoPorPersona).Select(l => l.NombreEmpresa).Aggregate((v, y) => $"{v},{y}") : ""))
                    .ForMember(d => d.EstadoContratado, o => o.MapFrom(z => z.EstadoContrato))
                     .ForMember(d => d.CodigoEmpleado, o => o.MapFrom(z => z.CodigoEmpleado??0))
                    .ForMember(d => d.UrlImagen, o => o.MapFrom(z => string.Format("data:image/gif;base64,{0}", Convert.ToBase64String(z.Fotografia??new byte[byte.MinValue]))));

                x.CreateMap<CrearPersonaWs, Personas>()
                  .ForMember(d => d.FechaContratacion, o => o.MapFrom(z => z.FechaContratacionInicial==new DateTime()? (DateTime?)null: z.FechaContratacionInicial))
                  .ForMember(d => d.Fk_IdTipoPersona, o => o.MapFrom(z => z.IdTipoPersona))
                  .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))                 
                  .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                  .ForMember(d => d.NumeroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                  .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                  .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                  .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                  .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
                  .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo))
                  .ForMember(d => d.Fk_IdTipoGenero, o => o.MapFrom(z => z.IdGenero))
                  .ForMember(d => d.Fk_IdEstadoCivil, o => o.MapFrom(z => z.IdEstadoCivil))
                  .ForMember(d => d.EstadoContrato, o => o.MapFrom(z => z.EstadoContrato))
                  .ForMember(d => d.Fk_IdNacionalidad, o => o.MapFrom(z => z.IdNacionalidad))
                  .ForMember(d => d.Fk_IdPuesto, o => o.MapFrom(z => z.IdPuesto))
                   .ForMember(d => d.CodigoEmpleado, o => o.MapFrom(z => z.CodigoEmpleado))
                  .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.EstadoPersona, o => o.MapFrom(z => true));


                x.CreateMap<NivelEducativoPorPersonaWs, NivelEducativoPorPersona>()
                  .ForMember(d => d.Fk_IdProfesiones, o => o.MapFrom(z => z.IdProfesion))
                  .ForMember(d => d.Fk_IdNivelEducativo, o => o.MapFrom(z => z.IdNivelEducativo))
                  .ForMember(d => d.Fk_IdCentroEducativo, o => o.MapFrom(z => z.IdCentroEducativo))
                  .ForMember(d => d.NivelEducativo, o => o.Ignore())
                  .ForMember(d => d.CentroEducativo, o => o.Ignore())
                  .ForMember(d => d.Profesiones, o => o.Ignore())
                  .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.EstadoNivelEducativo, o => o.MapFrom(z => true));

                x.CreateMap<NivelEducativoPorPersona, NivelEducativoPorPersonaWs>()
             .ForMember(d => d.IdProfesion, o => o.MapFrom(z => z.Fk_IdProfesiones))
             .ForMember(d => d.IdNivelEducativo, o => o.MapFrom(z => z.Fk_IdNivelEducativo))
             .ForMember(d => d.IdCentroEducativo, o => o.MapFrom(z => z.Fk_IdCentroEducativo))
             .ForMember(d => d.IdNivelEducativoPorPersona, o => o.MapFrom(z => z.Pk_IdNivelEducativoPorPersona))
             .ForMember(d => d.Profesion, o => o.MapFrom(z => z.Profesiones.Descripcion))
             .ForMember(d => d.NivelEducativo, o => o.MapFrom(z => z.NivelEducativo.Descripcion))
             .ForMember(d => d.CentroEducativo, o => o.MapFrom(z => z.CentroEducativo.Nombre));


                x.CreateMap<FamiliaresPorPersonaWs, ParientesPorPersonas>()
                  .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                  .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                  .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                  .ForMember(d => d.Fk_TipoParentesco, o => o.MapFrom(z => z.IdParentesco))
                  .ForMember(d => d.Telefono, o => o.MapFrom(z => z.Telefono))
                  .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.EstadoParientesPorPersonas, o => o.MapFrom(z => true));

                x.CreateMap<ParientesPorPersonas, FamiliaresPorPersonaWs>()
                  .ForMember(d => d.IdFamiliaresPorPersona, o => o.MapFrom(z => z.Pk_IdParientesPorPersonas))
                  .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                  .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                  .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                  .ForMember(d => d.IdParentesco, o => o.MapFrom(z => z.Fk_TipoParentesco))
                  .ForMember(d => d.Telefono, o => o.MapFrom(z => z.Telefono))
                 .ForMember(d => d.Parentesco, o => o.MapFrom(z => z.TipoParentesco.Descripcion));

                x.CreateMap<ParientesPorPersonaWs, ConocidosPorPersona>()
                  .ForMember(d => d.Fk_IdConocido, o => o.MapFrom(z => z.IdPariente))
                  .ForMember(d => d.Fk_IdParentesco, o => o.MapFrom(z => z.IdParentesco))
                  .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.EstadoConocidorPorPersona, o => o.MapFrom(z => true))
                  .ReverseMap()
                  .ForMember(d => d.Nombre, o => o.MapFrom(z => $"{z.Personas1.Nombre} {z.Personas1.Apellido}"))
                  .ForMember(d => d.IdParientesPorPersona, o => o.MapFrom(z => z.Pk_ConocidosPorPersona))
                  .ForMember(d => d.Parentesco, o => o.MapFrom(z => z.TipoParentesco.Descripcion));



                x.CreateMap<ConocidosPorPersona, ParientesPorPersonaWs>()
                    .ForMember(d => d.IdPariente, o => o.MapFrom(z => z.Fk_IdConocido))
                    .ForMember(d => d.Nombre, o => o.MapFrom(z => $"{z.Personas1.Nombre} {z.Personas1.Apellido}"))
                    .ForMember(d => d.IdParentesco, o => o.MapFrom(z => z.Fk_IdParentesco))
                    .ForMember(d => d.Parentesco, o => o.MapFrom(z => z.TipoParentesco.Descripcion))
                    .ForMember(d => d.IdParientesPorPersona, o => o.MapFrom(z => z.Pk_ConocidosPorPersona));

        
                x.CreateMap<AntecedentesPorPersonaWs, HistoricoEmpleoPorPersona>()
                 .ForMember(d => d.NombreEmpresa, o => o.MapFrom(z => z.Empresa))
                 .ForMember(d => d.NombreJefe, o => o.MapFrom(z => z.NombreJefe))
                 .ForMember(d => d.Fk_IdCargo, o => o.MapFrom(z => z.IdPuesto))
                 .ForMember(d => d.Fk_IdTipoEmpresa, o => o.MapFrom(z => z.IdTipoEmpresa))
                 .ForMember(d => d.Fk_IdTipoMotivoRetiro, o => o.MapFrom(z => z.IdMotivo))
                 .ForMember(d => d.TipoEmpresa, o => o.Ignore())
                 .ForMember(d => d.FechaEgreso, o => o.MapFrom(z => z.FechaEgreso))
                 .ForMember(d => d.FechaIngreso, o => o.MapFrom(z => z.FechaIngreso))
                 .ForMember(d => d.Telefono, o => o.MapFrom(z => z.Telefono))
                 .ForMember(d => d.DireccionEmpresa, o => o.MapFrom(z => z.Direccion))
                 .ForMember(d => d.DescripcionActividades, o => o.MapFrom(z => z.DescripcionDeActividades))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                 .ForMember(d => d.EstadoHistoricoEmpleoPorPersona, o => o.MapFrom(z => true))
                 .ReverseMap()
                 .ForMember(d => d.IdAntecedentesPorPersona, o => o.MapFrom(z => z.Pk_IdHistoricoEmpleoPorPersona))
                 .ForMember(d => d.IdPuesto, o => o.MapFrom(z => z.Fk_IdCargo))
                 .ForMember(d => d.IdTipoEmpresa, o => o.MapFrom(z => z.Fk_IdTipoEmpresa))
                 .ForMember(d => d.IdMotivo, o => o.MapFrom(z => z.Fk_IdTipoMotivoRetiro))
                 .ForMember(d => d.TipoEmpresa, o => o.MapFrom(z => z.TipoEmpresa.Descripcion))

                 .ForMember(d => d.Empresa, o => o.MapFrom(z => z.NombreEmpresa))
                 .ForMember(d => d.Direccion, o => o.MapFrom(z => z.DireccionEmpresa))
                 .ForMember(d => d.DescripcionDeActividades, o => o.MapFrom(z => z.DescripcionActividades))
                 .ForMember(d => d.Telefono, o => o.MapFrom(z => z.Telefono))
                 .ForMember(d => d.Puesto, o => o.MapFrom(z => z.CargoLaboral.DescripcionCargoLaboral))
                 .ForMember(d => d.Motivo, o => o.MapFrom(z => z.TipoMotivoRetiro.Descripcion));



                x.CreateMap<ReferenciaPorPersonaWs, ReferenciaPorPersona>()
                 .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                 .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                 .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                 .ForMember(d => d.Telefono, o => o.MapFrom(z => z.Telefono))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                 .ForMember(d => d.EstadoReferenciaPorPersona, o => o.MapFrom(z => true))
                 .ReverseMap()
                 .ForMember(d => d.IdReferenciasLaboralesPorPersona, o => o.MapFrom(z => z.Pk_IdReferenciaPorPersona));


                x.CreateMap<DeduccionesPorPersonaWs, DeduccionesPorPersona>()
                 .ForMember(d => d.Fk_IdDeduccion, o => o.MapFrom(z => z.IdDeduccion))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                 .ForMember(d => d.EstadoDeduccionesPorPersona, o => o.MapFrom(z => true))
                 .ReverseMap()
                 .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Deducciones.Descripcion))
                 .ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Deducciones.Leyenda))
                 ;

                x.CreateMap<IngresosPorPersonaWs, IngresosPorPersona>()
                  .ForMember(d => d.Fk_IdIngresos, o => o.MapFrom(z => z.IdIngreso))
                  .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                  .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                  .ForMember(d => d.EstadoIngresosPorPersona, o => o.MapFrom(z => true))
                  .ReverseMap()
                  .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Ingresos.Descripcion));


                x.CreateMap<DocumentosPorPersonaWs, DocumentosPorPersona>()
                .ForMember(d => d.Fk_IdDocumento, o => o.MapFrom(z => z.IdDocumento))
                .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                .ForMember(d => d.EstadoDocumentosPorPersona, o => o.MapFrom(z => true))
                .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                .ReverseMap()
                .ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Documento1.Descripcion));

                //x.CreateMap<DeduccionesPorPersona, ListaDeduccionesPorPersonaWs>()
                //.ForMember(d => d.IdDeduccionesPorPersona, o => o.MapFrom(z => z.Pk_IdDeduccionesPorPersona))
                //.ForMember(d => d.IdDeduccion, o => o.MapFrom(z => z.Fk_IdDeduccion))
                //.ForMember(d => d.IdPersona, o => o.MapFrom(z => z.Fk_IdPersonas))
                //.ForMember(d => d.Estado, o => o.MapFrom(z => z.EstadoDeduccionesPorPersona))
                //.ForMember(d => d.EsAcumulativo, o => o.MapFrom(z => z.Deducciones.Acumulativo))
                //.ForMember(d => d.Descripcion, o => o.MapFrom(z => z.Deducciones.Descripcion))
                //.ForMember(d => d.Leyenda, o => o.MapFrom(z => z.Deducciones.Leyenda));

                x.CreateMap<IdiomasPorPersonaWs, IdiomasPorPersona>()
                 .ForMember(d => d.Pk_IdIdiomasPorPersona, o => o.MapFrom(z => z.IdIdiomaPorPersona))
                 .ForMember(d => d.Fk_IdIdiomas, o => o.MapFrom(z => z.IdIdioma))
                
                 .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                 .ForMember(d => d.FechaCreacion, o => o.MapFrom(z => DateTime.Now))
                 .ForMember(d => d.ModificadoPor, o => o.MapFrom(z => z.CreadoPor))
                 .ForMember(d => d.EstadoIdiomasPorPersona, o => o.MapFrom(z => true))
                 .ForMember(d => d.FechaModificacion, o => o.MapFrom(z => DateTime.Now))
                 .ReverseMap()
                 .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Idiomas.Descripcion));



                x.CreateMap<Personas, DetallePersonaWs>()
               .ForMember(d => d.CodigoEmpleado, o => o.MapFrom(z => z.CodigoEmpleado))
               .ForMember(d => d.IdPersona, o => o.MapFrom(z => z.Pk_IdPersonas))
               .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
               .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
               .ForMember(d => d.Identidad, o => o.MapFrom(z => z.NumeroIdentidad))
               .ForMember(d => d.Genero, o => o.MapFrom(z => z.TipoGenero.Descripcion))
               .ForMember(d => d.EstadoCivil, o => o.MapFrom(z => z.EstadoCivil.Descripcion))
               .ForMember(d => d.Puesto, o => o.MapFrom(z => z.CargoLaboral.DescripcionCargoLaboral))
               .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
               .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
               .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
               .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
               .ForMember(d => d.Nacionalidad, o => o.MapFrom(z => z.Nacionalidad.Descripcion))
               .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo));

                x.CreateMap<Personas, DetalleCompuestoWs>()
               
               .ForMember(d => d.Puesto, o => o.MapFrom(z => z.CargoLaboral.DescripcionCargoLaboral))
               .ForMember(d => d.Turno, o => o.MapFrom(z => z.HistoricoTurnoPorPersona.FirstOrDefault(c => c.EstadoHistoricoTurnoPorPersona).Turno.Descripcion))
               .ForMember(d => d.TipoContrato, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(c => c.EstadoHistoricoContratoPorPersona).TipoContrato.Descripcion))
               .ForMember(d => d.TipoPlanilla, o => o.MapFrom(z => z.HistoricoSueldoPorPersona.FirstOrDefault(c => c.EstadoHistoricoSueldoPorPesona).TipoPlanilla.Descripcion))
               .ForMember(d => d.SueldoBase, o => o.MapFrom(z => z.HistoricoSueldoPorPersona.FirstOrDefault(c => c.EstadoHistoricoSueldoPorPesona).Monto))
               .ForMember(d => d.FechaContratacion, o => o.MapFrom(z => z.FechaContratacion))
               .ForMember(d => d.FechaFinalContratacion, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(c => c.EstadoHistoricoContratoPorPersona).FechaFinal))
               .ForMember(d => d.Contratado, o => o.MapFrom(z => z.EstadoContrato));

                x.CreateMap<Personas, EditarPersonaWs>()
                    .ForMember(d => d.IdPersona, o => o.MapFrom(z => z.Pk_IdPersonas))
                    //  .ForMember(d => d.FechaContratacionInicial, o => o.MapFrom(z => z.FechaContratacion))
                    .ForMember(d => d.IdTipoPersona, o => o.MapFrom(z => z.Fk_IdTipoPersona))
                    .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                    .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                    .ForMember(d => d.NumeroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                    .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                    .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                    .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                    .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
                    .ForMember(d => d.Fotografia, o => o.MapFrom(z => z.Fotografia))
                    .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo))
                    .ForMember(d => d.IdGenero, o => o.MapFrom(z => z.Fk_IdTipoGenero))
                    .ForMember(d => d.IdEstadoCivil, o => o.MapFrom(z => z.Fk_IdEstadoCivil))
                    .ForMember(d => d.EstadoContrato, o => o.MapFrom(z => z.EstadoContrato))
                    .ForMember(d => d.IdPuesto, o => o.MapFrom(z => z.Fk_IdPuesto))
                    .ForMember(d => d.SalarioBase, o => o.MapFrom(z => z.HistoricoSueldoPorPersona.FirstOrDefault(c => c.EstadoHistoricoSueldoPorPesona).Monto))
                    .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.Fk_IdNacionalidad))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                    .ForMember(d => d.IdTurno, o => o.MapFrom(z => z.HistoricoTurnoPorPersona.FirstOrDefault(c => c.EstadoHistoricoTurnoPorPersona).Fk_IdTurno))
                     .ForMember(d => d.IdCompania, o => o.MapFrom(z => z.HistoricoEmpresaPorPersonas.FirstOrDefault(c => c.EstadoHistoricoEmpresaPorPersonas).Fk_IdCompañia))
                    .ForMember(d => d.IdTipoContrato, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(c => c.EstadoHistoricoContratoPorPersona).Fk_IdTipoContrato))
                    .ForMember(d => d.IdTipoPanilla, o => o.MapFrom(z => z.HistoricoSueldoPorPersona.FirstOrDefault(c => c.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla))
                    .ForMember(d => d.FechaContratacionInicial, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(c => c.EstadoHistoricoContratoPorPersona).FechaInicio))
                    .ForMember(d => d.FechaContratacionFinal, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(c => c.EstadoHistoricoContratoPorPersona).FechaFinal))
                    //.ForMember(d => d.FechaPanilla, o => o.MapFrom(z => z.HistoricoSueldoPorPersona.FirstOrDefault(c => c.EstadoHistoricoSueldoPorPesona).FechaPlanilla))
                    .ForMember(d => d.CodigoEmpleado, o => o.MapFrom(z => z.CodigoEmpleado))
                    .ForMember(d => d.EstadoContrato, o => o.MapFrom(z => z.EstadoContrato))
                    .ForMember(d => d.Enfermedades, o => o.MapFrom(z => new EnfermedadesPorPersonaWs()));

                x.CreateMap<Personas, GetInfoPersonasWs>()
                    .ForMember(d => d.IdPersona, o => o.MapFrom(z => z.Pk_IdPersonas))
                    .ForMember(d => d.CodigoEmpleado, o => o.MapFrom(z => z.CodigoEmpleado))
                    .ForMember(d => d.IdTipoPersona, o => o.MapFrom(z => z.Fk_IdTipoPersona))
                    .ForMember(d => d.Nombre, o => o.MapFrom(z => z.Nombre))
                    .ForMember(d => d.Apellido, o => o.MapFrom(z => z.Apellido))
                    .ForMember(d => d.NumeroIdentidad, o => o.MapFrom(z => z.NumeroIdentidad))
                    .ForMember(d => d.Direccion, o => o.MapFrom(z => z.Direccion))
                    .ForMember(d => d.TelefonoMovil, o => o.MapFrom(z => z.TelefonoMovil))
                    .ForMember(d => d.TelefonoFijo, o => o.MapFrom(z => z.TelefonoFijo))
                    .ForMember(d => d.FechaNacimiento, o => o.MapFrom(z => z.FechaNacimiento))
                    .ForMember(d => d.Fotografia, o => o.MapFrom(z => z.Fotografia))
                    .ForMember(d => d.PoseeVehiculo, o => o.MapFrom(z => z.PoseeVehiculo))
                    .ForMember(d => d.IdGenero, o => o.MapFrom(z => z.Fk_IdTipoGenero))
                    .ForMember(d => d.IdEstadoCivil, o => o.MapFrom(z => z.Fk_IdEstadoCivil))
                    .ForMember(d => d.EstadoContrato, o => o.MapFrom(z => z.EstadoContrato))
                    .ForMember(d => d.IdPuesto, o => o.MapFrom(z => z.Fk_IdPuesto))
                    .ForMember(d => d.SalarioBase, o => o.MapFrom(z => z.HistoricoSueldoPorPersona.FirstOrDefault(c => c.EstadoHistoricoSueldoPorPesona).Monto))
                    .ForMember(d => d.IdNacionalidad, o => o.MapFrom(z => z.Fk_IdNacionalidad))
                    .ForMember(d => d.CreadoPor, o => o.MapFrom(z => z.CreadoPor))
                    .ForMember(d => d.IdCompania, o => o.MapFrom(z => z.HistoricoEmpresaPorPersonas.FirstOrDefault(c => c.EstadoHistoricoEmpresaPorPersonas).Fk_IdCompañia))
                    .ForMember(d => d.IdTurno, o => o.MapFrom(z => z.HistoricoTurnoPorPersona.FirstOrDefault(c => c.EstadoHistoricoTurnoPorPersona).Fk_IdTurno))
                    .ForMember(d => d.IdTipoContrato, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(c => c.EstadoHistoricoContratoPorPersona).Fk_IdTipoContrato))
                    .ForMember(d => d.IdTipoPanilla, o => o.MapFrom(z => z.HistoricoSueldoPorPersona.FirstOrDefault(c => c.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla))
                    .ForMember(d => d.FechaContratacionFinal, o => o.MapFrom(z => z.HistoricoContratoPorPersona.FirstOrDefault(c => c.EstadoHistoricoContratoPorPersona).FechaFinal))
                    .ForMember(d => d.FechaContratacionInicial, o => o.MapFrom(z => z.FechaContratacion))
                    .ForMember(d => d.Enfermedades, o => o.MapFrom(z => z));
                    

                x.CreateMap<Personas, EnfermedadesPorPersonaWs>()
                    .ForMember(d => d.TipoSangre, o => o.MapFrom(z => z.TipoSangre))
                    .ForMember(d => d.Alergia, o => o.MapFrom(z => z.Alergias))
                    .ForMember(d => d.PadeceAlergia, o => o.MapFrom(z => z.PadeceAlergia))
                    .ForMember(d => d.PadeceEnfermedad, o => o.MapFrom(z => z.PadeceEnfermedad))
                    .ForMember(d => d.Enfermedad, o => o.MapFrom(z => z.Enfermedades));
                #endregion

                #region HistoricoMuestra
                x.CreateMap<HistoricoSueldoPorPersona, CambiarEstatusRecursoWs>()
                    .ForMember(d => d.Fk_IdPersona, o => o.MapFrom(z => z.Fk_IdPersonas))
                    .ForMember(d => d.Fk_IdTipoPlanilla, o => o.MapFrom(z => z.Fk_IdTipoPlanilla))
                    .ForMember(d => d.MontoPorHora, o => o.MapFrom(z => z.MontoPorHora))
                    .ForMember(d => d.Monto, o => o.MapFrom(z => z.Monto))
                    ;
                #endregion
            });
        }
    }
}