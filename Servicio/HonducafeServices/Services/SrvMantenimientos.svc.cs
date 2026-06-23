using HonducafeServices.Clases.Mantenimientos.EstadoCivil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using HonducafeServices.Db;
using HonducafeServices.Infraestructura7;
using System.Data.Entity;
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
using HonducafeServices.Clases.Mantenimientos.ConfiguracionHorasExtras;
using HonducafeServices.Clases.Mantenimientos.Deducciones;
using HonducafeServices.Clases.Mantenimientos.Ingresos;
using HonducafeServices.Clases.Mantenimientos.TipoMotivoRetiro;
using HonducafeServices.Clases.Base;
using HonducafeServices.Clases.Mantenimientos.Nacionalidad;
//Commit cambio de direccion en bitbucket
namespace HonducafeServices.Services
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "SrvMantenimientos" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select SrvMantenimientos.svc or SrvMantenimientos.svc.cs at the Solution Explorer and start debugging.
    public class SrvMantenimientos : ISrvMantenimientos
    {
        public SrvMantenimientos()
        {
            AutoMapperConfiguration.Configure();
        }
        public void DoWork()
        {
        }
        //Estado civil
        public CrearEstadoCivilResponse CrearEstadoCivil(CrearEstadoCivilWs estadoCivil)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var estadoCivilDb = AutoMapper.Mapper.Map<EstadoCivil>(estadoCivil);
                    if (contextRrhh.EstadoCivil.Any(x => x.Descripcion.Equals(estadoCivil.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearEstadoCivilResponse { Creado = false, Mensaje = "Estado Civil ya existe.", Titulo = "Crear Estado Civil" };
                    }
                    else
                    {
                        contextRrhh.EstadoCivil.Add(estadoCivilDb);
                        contextRrhh.SaveChanges();
                        return new CrearEstadoCivilResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Estado Civil" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearEstadoCivilResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Estado Civil" };
                }
            }
        }
        public List<ListarEstadoCivilWs> GetListaEstadoCivil()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.EstadoCivil.Select(AutoMapper.Mapper.Map<ListarEstadoCivilWs>).ToList();
            }
        }
        public CambiarEstadoEstadoCivilWs CambiarEstadoEstadoCivilByIdEstadoCivil(int idEstadoCivil)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.EstadoCivil.FirstOrDefault(x => x.Pk_IdEstadoCivil == idEstadoCivil);
                    model.EstadoEstadoCivil = !model.EstadoEstadoCivil;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoEstadoCivilWs { Cambiado = true, Mensaje = "Estado Civil ya existe.", Titulo = "Cambio de estado Estado Civil" } :
                         new CambiarEstadoEstadoCivilWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio de estado Estado Civil" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoEstadoCivilWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de estado Estado Civil" };
                }
            }

        }
        public EditarEstadoCivilResponse EditarEstadoCivil(EditarEstadoCivilWs estadoCivil)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var estadoCivilDb = contextRrhh.EstadoCivil.FirstOrDefault(x => x.Pk_IdEstadoCivil == estadoCivil.Id);
                    if (contextRrhh.EstadoCivil.Where(x => x.Pk_IdEstadoCivil != estadoCivil.Id).Any(x => x.Descripcion.Equals(estadoCivil.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarEstadoCivilResponse { Creado = false, Mensaje = "Estado Civil ya existe.", Titulo = "Editar Estado Civil" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(estadoCivil, estadoCivilDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarEstadoCivilResponse { Creado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Estado Civil" };
                    }

                }
                catch (Exception ex)
                {

                    return new EditarEstadoCivilResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Estado Civil" };
                }
            }
        }
        public ListarEstadoCivilWs GetEstadoCivilById(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarEstadoCivilWs>(context.EstadoCivil.FirstOrDefault(x => x.Pk_IdEstadoCivil == id));
            }
        }
        //TipoGenero
        public CrearTipoGeneroResponse CrearTipoGenero(CrearTipoGeneroWs tipoGenero)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoGeneroDb = AutoMapper.Mapper.Map<TipoGenero>(tipoGenero);
                    if (contextRrhh.TipoGenero.Any(x => x.Descripcion.Equals(tipoGenero.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearTipoGeneroResponse { Creado = false, Mensaje = "Tipo de genero ya existe.", Titulo = "Crear Tipo de genero" };
                    }
                    else
                    {
                        contextRrhh.TipoGenero.Add(tipoGeneroDb);
                        contextRrhh.SaveChanges();
                        return new CrearTipoGeneroResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Tipo de genero" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearTipoGeneroResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Tipo de genero" };
                }
            }
        }
        public List<ListTipoGeneroWs> GetListaTipoGenero()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoGenero.Select(AutoMapper.Mapper.Map<ListTipoGeneroWs>).ToList();
            }
        }
        public CambiarEstadoTipoGeneroWs CambiarEstadoTipoGeneroByIdTipoGenero(int idTipoGenero)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.TipoGenero.FirstOrDefault(x => x.Pk_TipoGenero == idTipoGenero);
                    model.EstadoTipoGenero = !model.EstadoTipoGenero;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoTipoGeneroWs { Cambiado = true, Mensaje = "Tipo de genero ya existe.", Titulo = "Cambio de estado Tipo de genero" } :
                         new CambiarEstadoTipoGeneroWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio de estado Tipo de genero" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoTipoGeneroWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de estado Tipo de genero" };
                }
            }

        }
        public EditTipoGeneroResponse EditarTipoGenero(EditTipoGeneroWs tipoGenero)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoGeneroDb = contextRrhh.TipoGenero.FirstOrDefault(x => x.Pk_TipoGenero == tipoGenero.Id);
                    if (contextRrhh.TipoGenero.Where(x => x.Pk_TipoGenero != tipoGenero.Id).Any(x => x.Descripcion.Equals(tipoGenero.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditTipoGeneroResponse { Creado = false, Mensaje = "Tipo de genero ya existe.", Titulo = "Editar Tipo de genero" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoGenero, tipoGeneroDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditTipoGeneroResponse { Creado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Tipo de genero" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditTipoGeneroResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Tipo de genero" };
                }
            }
        }
        public ListTipoGeneroWs GetTipoGeneroById(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListTipoGeneroWs>(context.TipoGenero.FirstOrDefault(x => x.Pk_TipoGenero == id));
            }
        }
        //turnos
        public CrearTurnoResponse CrearTurno(CrearTurnoWs turno)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var turnoDb = AutoMapper.Mapper.Map<Turno>(turno);
                    if (contextRrhh.Turno.Any(x => x.Descripcion.Equals(turno.Descripcion, StringComparison.InvariantCultureIgnoreCase) && x.HoraEntrada == turno.HoraEntrada && x.HoraSalida == turno.HoraSalida))
                    {
                        return new CrearTurnoResponse { Creado = false, Mensaje = "Turno ya existe.", Titulo = "Crear Turno" };
                    }
                    else
                    {
                        contextRrhh.Turno.Add(turnoDb);
                        contextRrhh.SaveChanges();
                        return new CrearTurnoResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Turno" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearTurnoResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Turno" };
                }
            }
        }
        public List<ListarTurnoWs> GetListaTurno()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var model = contextRrhh.Turno.Select(AutoMapper.Mapper.Map<ListarTurnoWs>).ToList();
                return contextRrhh.Turno.Select(AutoMapper.Mapper.Map<ListarTurnoWs>).ToList();
            }
        }
        public CambiarEstadoTurnoWs CambiarEstadoTurnoById(int idTurno)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.Turno.FirstOrDefault(x => x.Pk_IdTurno == idTurno);
                    model.EstadoTurno = !model.EstadoTurno;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoTurnoWs { Cambiado = true, Mensaje = "Turno ya existe.", Titulo = "Cambio de estado Turno" } :
                         new CambiarEstadoTurnoWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio de estado Turno" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoTurnoWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de estado Turno" };
                }
            }

        }
        public EditarTurnoResponse EditarTurno(EditarTurnoWs turno)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var turnoDb = contextRrhh.Turno.FirstOrDefault(x => x.Pk_IdTurno == turno.Pk_IdTurno);
                    var modelDb = contextRrhh.Turno.Where(x => x.Pk_IdTurno != turno.Pk_IdTurno).ToList();
                    if (contextRrhh.Turno.Where(x => x.Pk_IdTurno != turno.Pk_IdTurno).Any(x => x.Descripcion.Equals(turno.Descripcion, StringComparison.InvariantCultureIgnoreCase) && x.HoraEntrada == turno.HoraEntrada && x.HoraSalida == turno.HoraSalida))
                    {
                        return new EditarTurnoResponse { Creado = false, Mensaje = "Turno ya existe.", Titulo = "Editar Turno" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(turno, turnoDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarTurnoResponse { Creado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Turno" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarTurnoResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Turno" };
                }
            }
        }
        public ListarTurnoWs GetTurnoById(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarTurnoWs>(context.Turno.FirstOrDefault(x => x.Pk_IdTurno == id));
            }
        }
        //TipoParentescos
        public CreaTipoParentescoResponse CrearTipoParentesco(CrearTipoParentescoWs tipoParentesco)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoParentescoDb = AutoMapper.Mapper.Map<TipoParentesco>(tipoParentesco);
                    if (contextRrhh.TipoParentesco.Any(x => x.Descripcion.Equals(tipoParentesco.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CreaTipoParentescoResponse { Creado = false, Mensaje = "Turno ya existe.", Titulo = "Crear Turno" };
                    }
                    else
                    {
                        contextRrhh.TipoParentesco.Add(tipoParentescoDb);
                        contextRrhh.SaveChanges();
                        return new CreaTipoParentescoResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Turno" };
                    }
                }
                catch (Exception ex)
                {
                    return new CreaTipoParentescoResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Turno" };
                }
            }
        }
        public List<ListTipoParentescoWs> GetListaTipoParentesco()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoParentesco.Select(AutoMapper.Mapper.Map<ListTipoParentescoWs>).ToList();
            }
        }
        public CambiarEstadoTipoParentescoWs CambiarEstadoTipoParentescoById(int idTipoParentesco)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.TipoParentesco.FirstOrDefault(x => x.Pk_IdTipoParentesco == idTipoParentesco);
                    model.EstadoTipoParentesco = !model.EstadoTipoParentesco;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoTipoParentescoWs { Cambiado = true, Mensaje = "Tipo de parentesco ya existe.", Titulo = "Cambio de estado Tipo de parentesco" } :
                         new CambiarEstadoTipoParentescoWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio de estado Tipo de parentesco" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoTipoParentescoWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de estado Tipo de parentesco" };
                }
            }
        }
        public EditTipoParentescoResponse EditarTipoParentesco(EditTipoParentescoWs tipoParentesco)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoParentescoDd = contextRrhh.TipoParentesco.FirstOrDefault(x => x.Pk_IdTipoParentesco == tipoParentesco.Id);
                    if (contextRrhh.TipoParentesco.Where(x => x.Pk_IdTipoParentesco != tipoParentesco.Id).Any(x => x.Descripcion.Equals(tipoParentesco.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditTipoParentescoResponse { Creado = false, Mensaje = "Tipo de parentesco ya existe.", Titulo = "Editar Tipo de parentesco" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoParentesco, tipoParentescoDd)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditTipoParentescoResponse { Creado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Tipo de parentesco" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditTipoParentescoResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Tipo de parentesco" };
                }
            }
        }
        public ListTipoParentescoWs GetTipoParentescoById(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListTipoParentescoWs>(context.TipoParentesco.FirstOrDefault(x => x.Pk_IdTipoParentesco == id));
            }
        }
        //Tipo persona
        public CrearTipoPersonaResponse CrearTipoPersona(CrearTipoPersonaWs tipoPersona)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoPersonsaDb = AutoMapper.Mapper.Map<TipoPersona>(tipoPersona);
                    if (contextRrhh.TipoPersona.Any(x => x.Descripcion.Equals(tipoPersona.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearTipoPersonaResponse { Creado = false, Mensaje = "Tipo de persona ya existe.", Titulo = "Crear Tipo de persona" };
                    }
                    else
                    {
                        contextRrhh.TipoPersona.Add(tipoPersonsaDb);
                        contextRrhh.SaveChanges();
                        return new CrearTipoPersonaResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Tipo de persona" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearTipoPersonaResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Tipo de persona" };
                }
            }
        }
        public List<ListarTipoPersonaWs> GetListaTipoPersona()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoPersona.Select(AutoMapper.Mapper.Map<ListarTipoPersonaWs>).ToList();
            }
        }
        public CambiarEstadoTipoPersonaWs CambiarEstadoTipoPersonaById(int idTipoPersona)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.TipoPersona.FirstOrDefault(x => x.Pk_IdTipoPersona == idTipoPersona);
                    model.EstadoTipoPersona = !model.EstadoTipoPersona;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoTipoPersonaWs { Cambiado = true, Mensaje = "Tipo de persona ya existe.", Titulo = "Cambio de estado Tipo de persona" } :
                         new CambiarEstadoTipoPersonaWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio de estado Tipo de persona" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoTipoPersonaWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de estado Tipo de persona" };
                }
            }
        }
        public EditarTipoPersonaResponse EditarTipoPersona(EditarTipoPersonaWs tipoPersona)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoPersonaDb = contextRrhh.TipoPersona.FirstOrDefault(x => x.Pk_IdTipoPersona == tipoPersona.Id);
                    if (contextRrhh.TipoPersona.Where(x => x.Pk_IdTipoPersona != tipoPersona.Id).Any(x => x.Descripcion.Equals(tipoPersona.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarTipoPersonaResponse { Editado = false, Mensaje = "Tipo de persona ya existe.", Titulo = "Editar Tipo de persona" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoPersona, tipoPersonaDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarTipoPersonaResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Tipo de persona" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarTipoPersonaResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear Tipo de persona" };
                }
            }
        }
        public ListarTipoPersonaWs GetTipoPersonaById(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarTipoPersonaWs>(context.TipoPersona.FirstOrDefault(x => x.Pk_IdTipoPersona == id));
            }
        }
        //Tipo planilla
        public CrearTipoPlanillaResponse CrearTipoPlanilla(CrearTipoPlanillaWs tipoPlanilla)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoPlanillaDb = AutoMapper.Mapper.Map<TipoPlanilla>(tipoPlanilla);
                    if (contextRrhh.TipoPlanilla.Any(x => x.Descripcion.Equals(tipoPlanilla.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearTipoPlanillaResponse { Creado = false, Mensaje = "Tipo de planilla ya existe.", Titulo = "Crear Tipo de planilla" };
                    }
                    else
                    {
                        contextRrhh.TipoPlanilla.Add(tipoPlanillaDb);
                        contextRrhh.SaveChanges();
                        return new CrearTipoPlanillaResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Tipo de planilla" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearTipoPlanillaResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Tipo de planilla" };
                }
            }

        }
        public List<ListarTipoPlanillaWs> GetListaTipoPlanilla()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoPlanilla.Select(AutoMapper.Mapper.Map<ListarTipoPlanillaWs>).ToList();
            }
        }
        public CambiarEstadoTipoPlanillaWs CambiarEstadoTipoPlanillaById(int idTipoPlanilla)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.TipoPlanilla.FirstOrDefault(x => x.Pk_IdTipoPlanilla == idTipoPlanilla);
                    model.EstadoTipoPlanilla = !model.EstadoTipoPlanilla;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoTipoPlanillaWs { Cambiado = true, Mensaje = "Tipo de planilla ya existe.", Titulo = "Cambio de estado Tipo de planilla" } :
                         new CambiarEstadoTipoPlanillaWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio de estado Tipo de planilla" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoTipoPlanillaWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de estado Tipo de planilla" };
                }
            }
        }
        public EditarTipoPlanillaResponse EditarTipoPlanilla(EditarTipoPlanillaWs tipoPlanilla)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoPlanillaDb = contextRrhh.TipoPlanilla.FirstOrDefault(x => x.Pk_IdTipoPlanilla == tipoPlanilla.idTipoPlanilla);
                    if (contextRrhh.TipoPlanilla.Any(x => x.Pk_IdTipoPlanilla != tipoPlanilla.idTipoPlanilla && x.Descripcion.Equals(tipoPlanilla.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarTipoPlanillaResponse { Editado = false, Mensaje = "Tipo de planilla ya existe.", Titulo = "Editar Tipo de planilla" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoPlanilla, tipoPlanillaDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarTipoPlanillaResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Tipo de persona" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarTipoPlanillaResponse { Editado = false, Mensaje = ex.Message, Titulo = "Editar Tipo de planilla" };
                }
            }
        }
        public ListarTipoPlanillaWs GetTipoPlanillaById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarTipoPlanillaWs>(contextRrhh.TipoPlanilla.FirstOrDefault(x => x.Pk_IdTipoPlanilla == id));
            }
        }
        //tipo contrato
        public CrearTipoContratoResponse CrearTipoContrato(CrearTipoContratoWs tipoContrato)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoContratoDB = AutoMapper.Mapper.Map<TipoContrato>(tipoContrato);
                    if (contextRrhh.TipoContrato.Any(x => x.Descripcion.Equals(tipoContrato.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearTipoContratoResponse { Creado = false, Mensaje = "Tipo de contrato ya existe.", Titulo = "Crear Tipo de contrato" };
                    }
                    else
                    {
                        contextRrhh.TipoContrato.Add(tipoContratoDB);
                        contextRrhh.SaveChanges();
                        return new CrearTipoContratoResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Tipo de contrato" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearTipoContratoResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Tipo de contrato" };
                }
            }
        }
        public List<ListarTipoContratoWs> GetListaTipoContrato()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoContrato.Select(AutoMapper.Mapper.Map<ListarTipoContratoWs>).ToList();
            }
        }
        public CambioEstadoTipoContratoWs CambiarEstadoTipoContratoById(int idTipoContrato)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.TipoContrato.FirstOrDefault(x => x.Pk_IdTipoContrato == idTipoContrato);
                    model.EstadoTipoContrato = !model.EstadoTipoContrato;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambioEstadoTipoContratoWs { Cambiado = true, Mensaje = "Tipo de contrato ya existe.", Titulo = "Cambio de estado Tipo de contrato" } :
                         new CambioEstadoTipoContratoWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio de estado Tipo de contrato" };
                }
                catch (Exception ex)
                {
                    return new CambioEstadoTipoContratoWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de estado Tipo de contrato" };
                }
            }
        }
        public EditarTipoContratoResponse EditarTipoContrato(EditarTipoContratoWs tipoContrato)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoContratoDb = contextRrhh.TipoContrato.FirstOrDefault(x => x.Pk_IdTipoContrato == tipoContrato.Id);
                    if (contextRrhh.TipoContrato.Where(x => x.Pk_IdTipoContrato != tipoContrato.Id).Any(x => x.Descripcion.Equals(tipoContrato.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarTipoContratoResponse { Editado = false, Mensaje = "Tipo de contrato ya existe.", Titulo = "Editar Tipo de contrato" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoContrato, tipoContratoDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarTipoContratoResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Tipo de contrato" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarTipoContratoResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear Tipo de contrato" };
                }
            }
        }
        public ListarTipoContratoWs GetTipoContratoById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarTipoContratoWs>(contextRrhh.TipoContrato.FirstOrDefault(x => x.Pk_IdTipoContrato == id));
            }
        }
        //tipo accion personal
        public CrearTipoAccionPersonalResponse CrearTipoAccionPersonal(CrearTipoAccionPersonalWs tipoAccionPersonal)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoAccionPersonaDb = AutoMapper.Mapper.Map<TipoAccionPersonal>(tipoAccionPersonal);
                    if (contextRrhh.TipoAccionPersonal.Any(x => x.Descripcion.Equals(tipoAccionPersonal.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearTipoAccionPersonalResponse { Creado = false, Mensaje = "Tipo accion de personal ya existe.", Titulo = "Crear Tipo accion de personal" };
                    }
                    else
                    {
                        contextRrhh.TipoAccionPersonal.Add(tipoAccionPersonaDb);
                        contextRrhh.SaveChanges();
                        return new CrearTipoAccionPersonalResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Tipo accion de personal" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearTipoAccionPersonalResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Tipo accion de personal" };
                }
            }
        }
        public List<ListarTipoAccionPersonalWs> GetListaAccionPersonal()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoAccionPersonal.Select(AutoMapper.Mapper.Map<ListarTipoAccionPersonalWs>).ToList();
            }
        }
        public CambioEstadoTipoAccionPersonalWs CambiarEstadoTipoAccionPersonalById(int idTipoAccionPersonal)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.TipoAccionPersonal.FirstOrDefault(x => x.Pk_IdTipoAccionPersonal == idTipoAccionPersonal);
                    model.EstadoTipoAccionPersonal = !model.EstadoTipoAccionPersonal;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambioEstadoTipoAccionPersonalWs { Cambiado = true, Mensaje = "Tipo de Accion de persona ya existe.", Titulo = "Cambio de estado Tipo accion de personal" } :
                         new CambioEstadoTipoAccionPersonalWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio de estado Tipo de Accion de personal" };
                }
                catch (Exception ex)
                {
                    return new CambioEstadoTipoAccionPersonalWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de estado Tipo de accion de personal" };
                }
            }
        }
        public EditarTipoAccionPersonalResponse EditarTipoAccionPersonal(EditarTipoAccionPersonalWs tipoAccionPersonal)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoAccionPersonalDb = contextRrhh.TipoAccionPersonal.FirstOrDefault(x => x.Pk_IdTipoAccionPersonal == tipoAccionPersonal.IdAccionPersonal);
                    if (contextRrhh.TipoAccionPersonal.Where(x => x.Pk_IdTipoAccionPersonal != tipoAccionPersonal.IdAccionPersonal).Any(x => x.Descripcion.Equals(tipoAccionPersonal.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarTipoAccionPersonalResponse { Editado = false, Mensaje = "Tipo de accion de personal ya existe.", Titulo = "Editar Tipo de accion de personal" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoAccionPersonal, tipoAccionPersonalDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarTipoAccionPersonalResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Tipo de accion de personal" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarTipoAccionPersonalResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear Tipo de accion de personal" };
                }
            }
        }
        public ListarTipoAccionPersonalWs GetTipoAccionPersonalById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarTipoAccionPersonalWs>(contextRrhh.TipoAccionPersonal.FirstOrDefault(x => x.Pk_IdTipoAccionPersonal == id));
            }
        }
        //Tipo profesion
        public CrearProfesionResponse CrearProfesion(CrearProfesionWs tipoProfesion)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var profesionDb = AutoMapper.Mapper.Map<Profesiones>(tipoProfesion);
                    if (contextRrhh.Profesiones.Any(x => x.Descripcion.Equals(tipoProfesion.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearProfesionResponse { Creado = false, Mensaje = "Profesion ya existe.", Titulo = "Crear profesion" };
                    }
                    else
                    {
                        contextRrhh.Profesiones.Add(profesionDb);
                        contextRrhh.SaveChanges();
                        return new CrearProfesionResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear profesion" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearProfesionResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear profesion" };
                }
            }
        }
        public List<ListarProfesionWs> GetListaProfesion()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Profesiones.Select(AutoMapper.Mapper.Map<ListarProfesionWs>).ToList();
            }
        }
        public CambiarEstadoProfesionWs CambiarEstadoProfesionById(int idProfesion)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.Profesiones.FirstOrDefault(x => x.Pk_IdProfesiones == idProfesion);
                    model.EstadoProfesiones = !model.EstadoProfesiones;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoProfesionWs { Cambiado = true, Mensaje = "Profesion ya existe.", Titulo = "Cambio de estado de Profesion" } :
                         new CambiarEstadoProfesionWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio de estado Profesion" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoProfesionWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de estado Profesion" };
                }
            }
        }
        public EditarProfesionResponse EditarProfesion(EditarProfesionWs tipoProfesion)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var profesionDb = contextRrhh.Profesiones.FirstOrDefault(x => x.Pk_IdProfesiones == tipoProfesion.Pk_IdProfesiones);
                    if (contextRrhh.Profesiones.Where(x => x.Pk_IdProfesiones != tipoProfesion.Pk_IdProfesiones).Any(x => x.Descripcion.Equals(tipoProfesion.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarProfesionResponse { Editado = false, Mensaje = "Profesion ya existe.", Titulo = "Editar profesion" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoProfesion, profesionDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarProfesionResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar profesion" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarProfesionResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear profesion" };
                }
            }
        }
        public ListarProfesionWs GetTipoProfesionById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarProfesionWs>(contextRrhh.Profesiones.FirstOrDefault(x => x.Pk_IdProfesiones == id));
            }
        }
        //Tipo nivel educativo
        public CrearNivelEducativoResponse CrearNivelEducativo(CrearNivelEducativoWs tipoNivelEducativo)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var nivelEducativoDB = AutoMapper.Mapper.Map<NivelEducativo>(tipoNivelEducativo);
                    if (contextRrhh.NivelEducativo.Any(x => x.Descripcion.Equals(tipoNivelEducativo.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearNivelEducativoResponse { Creado = false, Mensaje = "Nivel educativo ya existe.", Titulo = "Crear Nivel educativo" };
                    }
                    else
                    {
                        contextRrhh.NivelEducativo.Add(nivelEducativoDB);
                        contextRrhh.SaveChanges();
                        return new CrearNivelEducativoResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Nivel educativo" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearNivelEducativoResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Nivel educativo" };
                }
            }
        }
        public List<ListarNivelEducativoWs> GetListaNivelEducativo()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.NivelEducativo.Select(AutoMapper.Mapper.Map<ListarNivelEducativoWs>).ToList();
            }
        }
        public CambiarEstadoNivelEducativoWs CambiarEstadoNivelEducativoById(int idNivelEducativo)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.NivelEducativo.FirstOrDefault(x => x.Pk_IdNivelEducativo == idNivelEducativo);
                    model.EstadoNivelEducativo = !model.EstadoNivelEducativo;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoNivelEducativoWs { Cambiado = true, Mensaje = "Nivel educativo ya existe.", Titulo = "Cambio de estado Nivel educativo" } :
                         new CambiarEstadoNivelEducativoWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio de estado Nivel educativo" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoNivelEducativoWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de estado Nivel educativo" };
                }
            }
        }
        public EditarNivelEducativoResponse EditarNivelEducativo(EditarNivelEducativoWs tipoNivelEducativo)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var nivelEducativoDb = contextRrhh.NivelEducativo.FirstOrDefault(x => x.Pk_IdNivelEducativo == tipoNivelEducativo.Pk_IdNivelEducativo);
                    if (contextRrhh.NivelEducativo.Where(x => x.Pk_IdNivelEducativo != tipoNivelEducativo.Pk_IdNivelEducativo).Any(x => x.Descripcion.Equals(tipoNivelEducativo.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarNivelEducativoResponse { Editado = false, Mensaje = "Nivel educativo ya existe.", Titulo = "Editar Nivel educativo" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoNivelEducativo, nivelEducativoDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarNivelEducativoResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Nivel educativo" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarNivelEducativoResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear Nivel educativo" };
                }
            }
        }
        public ListarNivelEducativoWs GetNivelEducativoById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarNivelEducativoWs>(contextRrhh.NivelEducativo.FirstOrDefault(x => x.Pk_IdNivelEducativo == id));
            }
        }
        //idiomas
        public CrearIdiomaResponse CrearIdioma(CrearIdiomaWs tipoIdioma)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var idiomaDb = AutoMapper.Mapper.Map<Idiomas>(tipoIdioma);
                    if (contextRrhh.Idiomas.Any(x => x.Descripcion.Equals(tipoIdioma.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearIdiomaResponse { Creado = false, Mensaje = "Idioma ya existe.", Titulo = "Crear idioma" };
                    }
                    else
                    {
                        contextRrhh.Idiomas.Add(idiomaDb);
                        contextRrhh.SaveChanges();
                        return new CrearIdiomaResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear idioma" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearIdiomaResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear idioma" };
                }
            }
        }
        public List<ListarIdiomaWs> GetListaIdioma()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Idiomas.Select(AutoMapper.Mapper.Map<ListarIdiomaWs>).ToList();
            }
        }
        public CambiarEstadoIdiomaWs CambiarEstadoIdiomaById(int idIdioma)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.Idiomas.FirstOrDefault(x => x.Pk_IdIdiomas == idIdioma);
                    model.EstadoIdiomas = !model.EstadoIdiomas;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoIdiomaWs { Cambiado = true, Mensaje = "Idioma ya existe.", Titulo = "Cambio de idioma" } :
                         new CambiarEstadoIdiomaWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio idioma" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoIdiomaWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio idioma " };
                }
            }
        }
        public EditarIdiomaResponse EditarIdioma(EditarIdiomaWs tipoIdioma)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var idiomaDb = contextRrhh.Idiomas.FirstOrDefault(x => x.Pk_IdIdiomas == tipoIdioma.Pk_IdIdiomas);
                    if (contextRrhh.Idiomas.Where(x => x.Pk_IdIdiomas != tipoIdioma.Pk_IdIdiomas).Any(x => x.Descripcion.Equals(tipoIdioma.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarIdiomaResponse { Editado = false, Mensaje = "Idioma ya existe.", Titulo = "Editar Idioma" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoIdioma, idiomaDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarIdiomaResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Idioma" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarIdiomaResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear Idioma" };
                }
            }
        }
        public ListarIdiomaWs GetIdiomaById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarIdiomaWs>(contextRrhh.Idiomas.FirstOrDefault(x => x.Pk_IdIdiomas == id));
            }
        }
        //documentos
        public CrearDocumentoResponse CrearDocumento(CrearDocumentoWs document)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var documentDb = AutoMapper.Mapper.Map<Documento>(document);
                    if (contextRrhh.Documento.Any(x => x.Descripcion.Equals(document.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearDocumentoResponse { Creado = false, Mensaje = "Documento ya existe.", Titulo = "Crear Documento" };
                    }
                    else
                    {
                        contextRrhh.Documento.Add(documentDb);
                        contextRrhh.SaveChanges();
                        return new CrearDocumentoResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Documento" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearDocumentoResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Documento" };
                }
            }
        }
        public List<ListarDocumentoWs> GetListaDocumento()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Documento.Select(AutoMapper.Mapper.Map<ListarDocumentoWs>).ToList();
            }
        }
        public CambiarEstadoDocumentoWs CambiarEstadoDocumentoById(int idDocumento)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.Documento.FirstOrDefault(x => x.Pk_IdDocumento == idDocumento);
                    model.EstadoDocumentos = !model.EstadoDocumentos;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoDocumentoWs { Cambiado = true, Mensaje = "Documento ya existe.", Titulo = "Cambio de Documento" } :
                         new CambiarEstadoDocumentoWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio Documento" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoDocumentoWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio Documento " };
                }
            }
        }
        public EditarDocumentoResponse EditarDocumento(EditarDocumentoWs document)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var documentDb = contextRrhh.Documento.FirstOrDefault(x => x.Pk_IdDocumento == document.Pk_IdDocumento);
                    if (contextRrhh.Documento.Where(x => x.Pk_IdDocumento != document.Pk_IdDocumento).Any(x => x.Descripcion.Equals(document.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarDocumentoResponse { Editado = false, Mensaje = "Documento ya existe.", Titulo = "Editar documento" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(document, documentDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarDocumentoResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar documento" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarDocumentoResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear documento" };
                }
            }
        }
        public ListarDocumentoWs GetDocumentoById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarDocumentoWs>(contextRrhh.Documento.FirstOrDefault(x => x.Pk_IdDocumento == id));
            }
        }
        //biometrico
        public CrearBiometricoResponse CrearBiometrico(CrearBiometricoWs biometric)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var biometricoDb = AutoMapper.Mapper.Map<Biometrico>(biometric);
                    if (contextRrhh.Biometrico.Where(x => x.EstadoBiometrico).Any(x => x.Descripcion.Equals(biometric.Descripcion, StringComparison.InvariantCultureIgnoreCase) || x.Ip == biometric.Ip && x.MacAddres == biometric.MacAddres))
                    {
                        return new CrearBiometricoResponse { Creado = false, Mensaje = "Biometrico ya existe.", Titulo = "Crear Biometrico" };
                    }
                    else
                    {
                        contextRrhh.Biometrico.Add(biometricoDb);
                        contextRrhh.SaveChanges();
                        return new CrearBiometricoResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Biometrico" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearBiometricoResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Biometrico" };
                }
            }
        }
        public List<ListarBiometricoWs> GetListaBiometricos()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Biometrico.Select(AutoMapper.Mapper.Map<ListarBiometricoWs>).ToList();
            }
        }
        public CambiarEstadoBiometricoWs CambiarEstadoBiometricoById(int idBiometrico)
        {

            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.Biometrico.FirstOrDefault(x => x.Pk_IdBiometrico == idBiometrico);

                    if (!contextRrhh.Biometrico.Where(x => x.EstadoBiometrico).Any(x => x.Ip == model.Ip && x.Pk_IdBiometrico != model.Pk_IdBiometrico))
                    {
                        model.EstadoBiometrico = !model.EstadoBiometrico;
                        contextRrhh.Entry(model).State = EntityState.Modified;
                        var result = contextRrhh.SaveChanges() > 0;
                        return result ? new CambiarEstadoBiometricoWs { Cambiado = true, Mensaje = "Biometrico ya existe.", Titulo = "Cambio de Biometrico" } :
                             new CambiarEstadoBiometricoWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio Biometrico" };
                    }
                    else
                    {
                        return new CambiarEstadoBiometricoWs { Cambiado = false, Mensaje = "Esta ip ya esta siendo utilizada por otro biometrico", Titulo = "Cambio Biometrico" };
                    }

                }
                catch (Exception ex)
                {
                    return new CambiarEstadoBiometricoWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio Biometrico " };
                }
            }
        }
        public EditarBiometricoResponse EditarBiometrico(EditarBiometricoWs biometric)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var biometricDb = contextRrhh.Biometrico.FirstOrDefault(x => x.Pk_IdBiometrico == biometric.Pk_IdBiometrico);
                    if (contextRrhh.Biometrico.Where(x => x.Pk_IdBiometrico != biometric.Pk_IdBiometrico).Any(x => x.Descripcion.Equals(biometric.Descripcion, StringComparison.InvariantCultureIgnoreCase) || x.Ip == biometric.Ip && x.MacAddres == biometric.MacAddres))
                    {
                        return new EditarBiometricoResponse { Editado = false, Mensaje = "Biometrico ya existe.", Titulo = "Editar Biometrico" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(biometric, biometricDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarBiometricoResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Biometrico" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarBiometricoResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear Biometrico" };
                }
            }
        }
        public ListarBiometricoWs GetBiometricoById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarBiometricoWs>(contextRrhh.Biometrico.FirstOrDefault(x => x.Pk_IdBiometrico == id));
            }
        }
        //Tipo Empresa
        public CrearTipoEmpresaResponse CrearTipoEmpresa(CrearTipoEmpresaWs tipoEmpresa)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tEmpresaDb = AutoMapper.Mapper.Map<TipoEmpresa>(tipoEmpresa);
                    if (contextRrhh.TipoEmpresa.Any(x => x.Descripcion.Equals(tipoEmpresa.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearTipoEmpresaResponse { Creado = false, Mensaje = "Biometrico ya existe.", Titulo = "Tipo Empresa" };
                    }
                    else
                    {
                        contextRrhh.TipoEmpresa.Add(tEmpresaDb);
                        contextRrhh.SaveChanges();
                        return new CrearTipoEmpresaResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Tipo Empresa" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearTipoEmpresaResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Tipo Empresa" };
                }
            }
        }
        public List<ListarTipoEmpresaWs> GetListaTipoEmpresa()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoEmpresa.Select(AutoMapper.Mapper.Map<ListarTipoEmpresaWs>).ToList();
            }
        }
        public CambiarEstadoTipoEmpresaWs CambiarEstadoTipoEmpresaById(int idTipoEmpresa)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.TipoEmpresa.FirstOrDefault(x => x.Pk_IdTipoEmpresa == idTipoEmpresa);
                    model.EstadoTipoEmpresa = !model.EstadoTipoEmpresa;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoTipoEmpresaWs { Cambiado = true, Mensaje = "Tipo empresa ya existe.", Titulo = "Cambio de Tipo empresa" } :
                         new CambiarEstadoTipoEmpresaWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio Tipo empresa" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoTipoEmpresaWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio Tipo empresa " };
                }
            }
        }
        public EditarTipoPersonaResponse EditarTipoEmpresa(EditarTipoEmpresaWs tipoEmpresa)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoEmpresaDb = contextRrhh.TipoEmpresa.FirstOrDefault(x => x.Pk_IdTipoEmpresa == tipoEmpresa.Pk_IdTipoEmpresa);
                    if (contextRrhh.TipoEmpresa.Where(x => x.Pk_IdTipoEmpresa != tipoEmpresa.Pk_IdTipoEmpresa).Any(x => x.Descripcion.Equals(tipoEmpresa.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarTipoPersonaResponse { Editado = false, Mensaje = "Tipo empresa ya existe.", Titulo = "Editar Tipo empresa" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoEmpresa, tipoEmpresaDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarTipoPersonaResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Tipo empresa" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarTipoPersonaResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear Tipo empresa" };
                }
            }
        }
        public ListarTipoEmpresaWs GetTipoEmpresaById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarTipoEmpresaWs>(contextRrhh.TipoEmpresa.FirstOrDefault(x => x.Pk_IdTipoEmpresa == id));
            }
        }
        //Conf horas extras
        public CrearConfiguracionHorasExtrasResponse CrearConfiguracionHorasExtras(CrearConfiguracionHorasExtrasWs confHoraExtra)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var confHorasExtrasDb = AutoMapper.Mapper.Map<ConfiguracionHorasExtras>(confHoraExtra);
                    if (contextRrhh.ConfiguracionHorasExtras.Any(x => x.Descripcion.Equals(confHoraExtra.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearConfiguracionHorasExtrasResponse { Creado = false, Mensaje = "Configuracion de horas extra ya existe.", Titulo = "Configuracion de horas extra" };
                    }
                    else
                    {
                        contextRrhh.ConfiguracionHorasExtras.Add(confHorasExtrasDb);
                        contextRrhh.SaveChanges();
                        return new CrearConfiguracionHorasExtrasResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Configuracion de horas extra" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearConfiguracionHorasExtrasResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Configuracion de horas extra" };
                }
            }
        }
        public List<ListarConfiguracionHorasExtrasWs> GetListConfiguracionHorasExtras()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.ConfiguracionHorasExtras.Select(AutoMapper.Mapper.Map<ListarConfiguracionHorasExtrasWs>).ToList();
            }
        }
        public CambiarEstadoConfiguracionHorasExtrasWs CambiarEstadoConfiguracionHorasExtras(int IdConfHorasExtras)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.ConfiguracionHorasExtras.FirstOrDefault(x => x.Pk_IdConfiguracionHorasExtras == IdConfHorasExtras);
                    model.EstadoConfiguracionHorasExtras = !model.EstadoConfiguracionHorasExtras;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoConfiguracionHorasExtrasWs { Cambiado = true, Mensaje = "Tipo configuracion de horas extra ya existe.", Titulo = "Cambio de configuracion de horas extra" } :
                         new CambiarEstadoConfiguracionHorasExtrasWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio configuracion de horas extra" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoConfiguracionHorasExtrasWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio de configuracion de horas extra " };
                }
            }
        }
        public EditarConfiguracionHorasExtrasResponse EditarConfHorasExtras(EditarConfirguracionHorasExtrasWs confHoraExtra)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var confHorasExtrasDd = contextRrhh.ConfiguracionHorasExtras.FirstOrDefault(x => x.Pk_IdConfiguracionHorasExtras == confHoraExtra.Pk_IdConfiguracionHorasExtras);
                    if (contextRrhh.ConfiguracionHorasExtras.Where(x => x.Pk_IdConfiguracionHorasExtras != confHoraExtra.Pk_IdConfiguracionHorasExtras).Any(x => x.Descripcion.Equals(confHoraExtra.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarConfiguracionHorasExtrasResponse { Editado = false, Mensaje = "Configuracion de horas extra ya existe.", Titulo = "Editar Configuracion de horas extra" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(confHoraExtra, confHorasExtrasDd)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarConfiguracionHorasExtrasResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Configuracion de horas extra" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarConfiguracionHorasExtrasResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear Configuracion de horas extra" };
                }
            }
        }
        public ListarConfiguracionHorasExtrasWs GetConfiguracionHorasExtrasById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarConfiguracionHorasExtrasWs>(contextRrhh.ConfiguracionHorasExtras.FirstOrDefault(x => x.Pk_IdConfiguracionHorasExtras == id));
            }
        }
        //Deducciones
        public CrearDeduccionesResponse CrearDeducciones(CrearDeduccionesWs model)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var deduccionDb = AutoMapper.Mapper.Map<Deducciones>(model);
                    if (contextRrhh.Deducciones.Any(x => x.Descripcion.Equals(model.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearDeduccionesResponse { Creado = false, Mensaje = "Deducción ya existe.", Titulo = "Crear Deducción" };
                    }
                    else
                    {
                        contextRrhh.Deducciones.Add(deduccionDb);
                        //var deduc = contextRrhh.Deducciones.FirstOrDefault(c => c.Pk_IdDeducciones == deduccionDb.Pk_IdDeducciones);
                        contextRrhh.SaveChanges();
                        //model.DetalleDeducciones.ForEach(c =>
                        //{
                        //    var modeloDetalle = AutoMapper.Mapper.Map<DetalleDeducciones>(c);
                        //    modeloDetalle.Fk_IdDeducciones = deduccionDb.Pk_IdDeducciones;
                        //    contextRrhh.DetalleDeducciones.Add(modeloDetalle);
                        //    contextRrhh.SaveChanges();
                        //});
                        return new CrearDeduccionesResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Deducción" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearDeduccionesResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Deducción" };
                }
            }
        }
        public List<ListarDeduccionesWs> GetListDeducciones()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Deducciones.Select(AutoMapper.Mapper.Map<ListarDeduccionesWs>).ToList();
            }
        }

        public List<ListarDetalleDeduccionesWs> GetListDetalleDeduccionesByIdDeduccion(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.DetalleDeducciones.Where(c => c.Fk_IdDeducciones == id).Select(AutoMapper.Mapper.Map<ListarDetalleDeduccionesWs>).ToList();
            }
        }
        public CambiarEstadoDeduccionesWs CambiarEstadoDeducciones(int idDeduccion)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.Deducciones.FirstOrDefault(x => x.Pk_IdDeducciones == idDeduccion);
                    model.EstadoDeduccion = !model.EstadoDeduccion;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    model.DetalleDeducciones.ToList().ForEach(x =>
                    {
                        x.EstadoDetalleDeduccion = !x.EstadoDetalleDeduccion;
                    });
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoDeduccionesWs { Cambiado = true, Mensaje = "Tipo deduccion ya existe.", Titulo = "Cambio de Tipo deduccion" } :
                         new CambiarEstadoDeduccionesWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio Tipo deduccion" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoDeduccionesWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio Tipo deduccion " };
                }
            }
        }

        public CambiarEstadoDeduccionesWs CambiarEstadoDetalleDeducciones(int idDetalleDeduccion)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.DetalleDeducciones.FirstOrDefault(x => x.Pk_IdDetalleDeducciones == idDetalleDeduccion);
                    model.EstadoDetalleDeduccion = !model.EstadoDetalleDeduccion;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoDeduccionesWs { Cambiado = true, Mensaje = "Se ha modificado de manera exitosa.", Titulo = "Cambio de Estado Detalle deducción" } :
                         new CambiarEstadoDeduccionesWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio Tipo deducción" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoDeduccionesWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio Tipo deduccion " };
                }
            }
        }

        public EditarDeduccionesResponse EditarDeducciones(EditarDeduccionesWs model)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var deduccionDb = contextRrhh.Deducciones.FirstOrDefault(x => x.Pk_IdDeducciones == model.IdDeduccion);
                    if (contextRrhh.Deducciones.Where(x => x.Pk_IdDeducciones != model.IdDeduccion).Any(x => x.Descripcion.Equals(model.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarDeduccionesResponse { Editado = false, Mensaje = "Tipo deduccion ya existe.", Titulo = "Editar Tipo deduccion" };
                    }
                    else
                    {
                      //  deduccionDb.Acumulativo = model.EsAcumulativo;
                        deduccionDb.Descripcion = model.Descripcion;
                        deduccionDb.Leyenda = model.Leyenda;
                        deduccionDb.ModificadoPor = model.CreadoPor;
                        deduccionDb.FechaModificacion = DateTime.Now;
                        contextRrhh.SaveChanges();
                        model.DetalleDeduccion.ForEach(x =>
                        {
                            if (x.IdDetalleDeduccion <= 0)
                            {
                                var modelDetalle = AutoMapper.Mapper.Map<DetalleDeducciones>(x);
                                modelDetalle.Fk_IdDeducciones = deduccionDb.Pk_IdDeducciones;
                                contextRrhh.DetalleDeducciones.Add(modelDetalle);
                                contextRrhh.SaveChanges();
                            }
                            else
                            {
                                var modeloDetalleDb = contextRrhh.DetalleDeducciones.FirstOrDefault(c => c.Pk_IdDetalleDeducciones == x.IdDetalleDeduccion);
                              //  modeloDetalleDb.Descripcion = x.Descripcion;
                                modeloDetalleDb.Porcentaje = x.Porcentaje;
                                modeloDetalleDb.Monto = x.Monto;
                                contextRrhh.SaveChanges();
                            }
                        });
                        return new EditarDeduccionesResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar deducción" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarDeduccionesResponse { Editado = false, Mensaje = ex.Message, Titulo = "Editar deducción" };
                }
            }
        }
        public EditarDeduccionesWs GetEditDeduccion(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<EditarDeduccionesWs>(contextRrhh.Deducciones.FirstOrDefault(x => x.Pk_IdDeducciones == id));
            }
        }

        public List<EditarDetalleDeduccionWs> GetDetalleDeduccionById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<List<EditarDetalleDeduccionWs>>(contextRrhh.DetalleDeducciones.Where(x => x.Fk_IdDeducciones == id && x.EstadoDetalleDeduccion));
            }
        }

        //Ingresos
        public CrearIngresosResponse CrearIngresos(CrearIngresosWs model)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var ingresoDb = AutoMapper.Mapper.Map<Ingresos>(model);
                    if (contextRrhh.Ingresos.Any(x => x.Descripcion.Equals(model.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearIngresosResponse { Creado = false, Mensaje = "Ingreso ya existe.", Titulo = "Crear Ingresos" };
                    }
                    else
                    {
                        contextRrhh.Ingresos.Add(ingresoDb);
                        //model.DetalleIngresos.ForEach(c =>
                        //{
                        //    var modeloDetalle = AutoMapper.Mapper.Map<DetalleIngresos>(c);
                        //    modeloDetalle.Fk_IdIngresos = ingresoDb.Pk_IdIngresos;
                        //    contextRrhh.DetalleIngresos.Add(modeloDetalle);
                        //});
                        contextRrhh.SaveChanges();
                        return new CrearIngresosResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Ingresos" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearIngresosResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Ingresos" };
                }
            }
        }
        public List<ListarIngresosWs> GetListIngresos()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Ingresos.Select(AutoMapper.Mapper.Map<ListarIngresosWs>).ToList();
            }
        }

        public List<ListarDetalleIngresosWs> GetListDetalleIngresosByIdIngreso(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.DetalleIngresos.Where(c => c.Fk_IdIngresos == id).Select(AutoMapper.Mapper.Map<ListarDetalleIngresosWs>).ToList();
            }
        }
        public CambiarEstadoIngresosWs CambiarEstadoIngresos(int idIngresos)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.Ingresos.FirstOrDefault(x => x.Pk_IdIngresos == idIngresos);
                    model.EstadoIngreso = !model.EstadoIngreso;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    model.DetalleIngresos.ToList().ForEach(x =>
                    {
                        x.EstadoDetalleIngresos = !x.EstadoDetalleIngresos;
                    });
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoIngresosWs { Cambiado = true, Mensaje = "Tipo ingresos ya existe.", Titulo = "Cambio de Tipo ingresos" } :
                         new CambiarEstadoIngresosWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio Tipo deduccion" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoIngresosWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio Tipo Ingresos " };
                }
            }
        }


        public CambiarEstadoIngresosWs CambiarEstadoDetalleIngresos(int idDetalleIngresos)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.DetalleIngresos.FirstOrDefault(x => x.Pk_IdDetalleIngresos == idDetalleIngresos);
                    model.EstadoDetalleIngresos = !model.EstadoDetalleIngresos;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoIngresosWs { Cambiado = true, Mensaje = "Se ha modificado de manera exitosa.", Titulo = "Cambio de Estado Detalle Ingresos" } :
                         new CambiarEstadoIngresosWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio Tipo Ingresos" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoIngresosWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio Tipo Ingresos." };
                }
            }
        }


        public EditarIngresosResponse EditarIngresos(EditarIngresosWs model)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var ingresoDb = contextRrhh.Ingresos.FirstOrDefault(x => x.Pk_IdIngresos == model.IdIngreso);
                    if (contextRrhh.Ingresos.Where(x => x.Pk_IdIngresos != model.IdIngreso).Any(x => x.Descripcion.Equals(model.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarIngresosResponse { Editado = false, Mensaje = "Tipo ingreso ya existe.", Titulo = "Editar Tipo Ingresos" };
                    }
                    else
                    {
                        ingresoDb.Descripcion = model.Descripcion;
                        ingresoDb.Leyenda = model.Leyenda;
                        ingresoDb.ModificadoPor = model.ModificadoPor;
                        ingresoDb.FechaModificacion = DateTime.Now;
                        contextRrhh.SaveChanges();
                        model.DetalleIngresos.ForEach(x =>
                        {
                            if (x.IdDetalleIngresos <= 0)
                            {
                                var modelDetalle = AutoMapper.Mapper.Map<DetalleIngresos>(x);
                                modelDetalle.Fk_IdIngresos = ingresoDb.Pk_IdIngresos;
                                contextRrhh.DetalleIngresos.Add(modelDetalle);
                                contextRrhh.SaveChanges();
                            }
                            else
                            {
                                var modeloDetalleDb = contextRrhh.DetalleIngresos.FirstOrDefault(c => c.Pk_IdDetalleIngresos == x.IdDetalleIngresos);
                           //     modeloDetalleDb.Descripcion = x.Descripcion;
                                modeloDetalleDb.Porcentaje = x.Porcentaje;
                                modeloDetalleDb.Monto = x.Monto;
                                contextRrhh.SaveChanges();
                            }
                        });
                        return new EditarIngresosResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Ingresos" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarIngresosResponse { Editado = false, Mensaje = ex.Message, Titulo = "Editar Ingresos" };
                }
            }
        }
        public EditarIngresosWs GetEditIngresos(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<EditarIngresosWs>(contextRrhh.Ingresos.FirstOrDefault(x => x.Pk_IdIngresos == id));
            }
        }

        public List<EditarDetalleIngresosWs> GetDetalleIngresosById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<List<EditarDetalleIngresosWs>>(contextRrhh.DetalleIngresos.Where(x => x.Fk_IdIngresos == id && x.EstadoDetalleIngresos));
            }
        }





        //TipoMotivoRetiroWs
        public CrearTipoMotivoRetiroResponse CrearTipoMotivoRetiro(CrearTipoMotivoRetiroWs tipoMotivoRetiro)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoMotivoRetiroDb = AutoMapper.Mapper.Map<TipoMotivoRetiro>(tipoMotivoRetiro);
                    if (contextRrhh.TipoMotivoRetiro.Any(x => x.Descripcion.Equals(tipoMotivoRetiro.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new CrearTipoMotivoRetiroResponse { Creado = false, Mensaje = "Tipo de motivo de retiro ya existe.", Titulo = "Tipo de motivo de retiro" };
                    }
                    else
                    {
                        contextRrhh.TipoMotivoRetiro.Add(tipoMotivoRetiroDb);
                        contextRrhh.SaveChanges();
                        return new CrearTipoMotivoRetiroResponse { Creado = true, Mensaje = "Se ha creado con exito.", Titulo = "Crear Tipo de motivo de retiro" };
                    }
                }
                catch (Exception ex)
                {
                    return new CrearTipoMotivoRetiroResponse { Creado = false, Mensaje = ex.Message, Titulo = "Crear Tipo de motivo de retiro" };
                }
            }
        }
        public List<ListarTipoMotivoRetiroWs> GetListaTipoMotivoRetiro()
        {
            {
                using (var contextRrhh = new CoreRecursosHumanosEntities())
                {
                    return contextRrhh.TipoMotivoRetiro.Select(AutoMapper.Mapper.Map<ListarTipoMotivoRetiroWs>).ToList();
                }
            }
        }
        public CambiarEstadoTipoMotivoRetiroWs CambiarEstadoTipoMotivoRetiro(int iDtipoMotivoRetiro)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var model = contextRrhh.TipoMotivoRetiro.FirstOrDefault(x => x.Pk_IdTipoMotivoRetiro == iDtipoMotivoRetiro);
                    model.EstadoTipoMotivoRetiro = !model.EstadoTipoMotivoRetiro;
                    contextRrhh.Entry(model).State = EntityState.Modified;
                    var result = contextRrhh.SaveChanges() > 0;
                    return result ? new CambiarEstadoTipoMotivoRetiroWs { Cambiado = true, Mensaje = "Tipo de motivo de retiro ya existe.", Titulo = "Cambio de Tipo de motivo de retiro" } :
                         new CambiarEstadoTipoMotivoRetiroWs { Cambiado = false, Mensaje = "No se ha modificado esta", Titulo = "Cambio Tipo de motivo de retiro" };
                }
                catch (Exception ex)
                {
                    return new CambiarEstadoTipoMotivoRetiroWs { Cambiado = false, Mensaje = ex.Message, Titulo = "Cambio Tipo de motivo de retiro " };
                }
            }
        }
        public EditarTipoMotivoRetiroResponse EditarTipoMotivoRetiro(EditarTipoMotivoRetiroWs tipoMotivoRetiro)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var tipoMotivoRetiroDb = contextRrhh.TipoMotivoRetiro.FirstOrDefault(x => x.Pk_IdTipoMotivoRetiro == tipoMotivoRetiro.IdTipoMotivoRetiro);
                    if (contextRrhh.TipoMotivoRetiro.Where(x => x.Pk_IdTipoMotivoRetiro != tipoMotivoRetiro.IdTipoMotivoRetiro).Any(x => x.Descripcion.Equals(tipoMotivoRetiro.Descripcion, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        return new EditarTipoMotivoRetiroResponse { Editado = false, Mensaje = "Tipo deduccion ya existe.", Titulo = "Editar Tipo deduccion" };
                    }
                    else
                    {
                        contextRrhh.Entry(AutoMapper.Mapper.Map(tipoMotivoRetiro, tipoMotivoRetiroDb)).State = EntityState.Modified;
                        contextRrhh.SaveChanges();
                        return new EditarTipoMotivoRetiroResponse { Editado = true, Mensaje = "Se ha editado con exito.", Titulo = "Editar Tipo deduccion" };
                    }
                }
                catch (Exception ex)
                {
                    return new EditarTipoMotivoRetiroResponse { Editado = false, Mensaje = ex.Message, Titulo = "Crear Tipo deduccion" };
                }
            }
        }
        public ListarTipoMotivoRetiroWs GetTipoMotivoRetiroById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<ListarTipoMotivoRetiroWs>(contextRrhh.TipoMotivoRetiro.FirstOrDefault(x => x.Pk_IdTipoMotivoRetiro == id));
            }
        }



        public List<ListarNacionalidadWs> GetNacionalidades()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Nacionalidad.Select(AutoMapper.Mapper.Map<ListarNacionalidadWs>).ToList();
            }
        }
        public ResponseMessageWs CrearNacionalidad(CrearNacionalidadWs model)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var nacionalidad = AutoMapper.Mapper.Map<Nacionalidad>(model);
                    contextRrhh.Nacionalidad.Add(nacionalidad);
                    var resultadoDeCrear = contextRrhh.SaveChanges() > 0;
                    return new ResponseMessageWs { Success = resultadoDeCrear, Title = "Crear Nacionalidad", Message = resultadoDeCrear ? "Se ha creado de manera exitosa." : "No se ha podido crear." };
                }
                catch (Exception ex)
                {
                    return new ResponseMessageWs { Message = ex.Message, Success = false, Title = "Crear Nacionalidad" };
                }
            }
        }
        public EditarNacionalidadWs GetEditNacionalidadById(int idNacionalidad)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return AutoMapper.Mapper.Map<EditarNacionalidadWs>(contextRrhh.Nacionalidad.FirstOrDefault(x => x.Pk_IdNacionalidad == idNacionalidad));
            }
        }

        public ResponseMessageWs EditNacionalidad(EditarNacionalidadWs model)
        {
            try
            {
                using (var contextRrhh = new CoreRecursosHumanosEntities())
                {
                    var nacionalidad = contextRrhh.Nacionalidad.FirstOrDefault(c => c.Pk_IdNacionalidad == model.IdNacionalidad);
                    nacionalidad.Descripcion = model.Descripcion;
                    nacionalidad.FormatoIdentidad = model.FormatoIdentidad;
                    nacionalidad.FormatoTelefonico = model.FormatoTelefonico;
                    var resultadoModificar = contextRrhh.SaveChanges() > 0;
                    return new ResponseMessageWs { Success = resultadoModificar, Title = "Modificar Nacionalidad", Message = resultadoModificar ? "Se ha modificado de manera exitosa." : "No se ha detectado cambios." };
                }
            }
            catch (Exception ex)
            {
                return new ResponseMessageWs { Message = ex.Message, Success = false, Title = "Modificar Nacionalidad" };
            }
        }

        public ResponseMessageWs CambiarEstadoNacionalidadById(int idNacionalidad)
        {
            try
            {
                using (var contextRrhh = new CoreRecursosHumanosEntities())
                {
                    var nacionalidad = contextRrhh.Nacionalidad.FirstOrDefault(c => c.Pk_IdNacionalidad == idNacionalidad);
                    nacionalidad.EstadoNacionalidad = !nacionalidad.EstadoNacionalidad;
                    var resultadoModificar = contextRrhh.SaveChanges() > 0;
                    return new ResponseMessageWs { Success = resultadoModificar, Title = "Cambio de estado Nacionalidad", Message = resultadoModificar ? "Se ha modificado de manera exitosa." : "No se ha detectado cambios." };
                }
            }
            catch (Exception ex)
            {
                return new ResponseMessageWs { Message = ex.Message, Success = false, Title = "Cambio de estado Nacionalidad" };
            }
        }


        public ListarNacionalidadWs GetNacionalidad(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
               return AutoMapper.Mapper.Map<ListarNacionalidadWs>(contextRrhh.Nacionalidad.FirstOrDefault(x => x.Pk_IdNacionalidad == id));
            }
        }

    }
}

