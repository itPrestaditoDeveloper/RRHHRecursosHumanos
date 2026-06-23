using HonducafeServices.Infraestructura7;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using HonducafeServices.Clases.Basculas;
using HonducafeServices.Clases.DropDownList;
using HonducafeServices.Db;
using HonducafeServices.Clases.RecursosHumanos.Personas;
using HonducafeServices.Clases.Base;
using HonducafeServices.Clases.Mantenimientos.Deducciones;
using HonducafeServices.Clases.Mantenimientos.Ingresos;
using HonducafeServices.Clases.Mantenimientos.Profesion;
using System.Data.Entity;

namespace HonducafeServices.Services
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "SrvRecursosHumanos" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select SrvRecursosHumanos.svc or SrvRecursosHumanos.svc.cs at the Solution Explorer and start debugging.
    public class SrvRecursosHumanos : ISrvRecursosHumanos
    {
        public SrvRecursosHumanos()
        {
            AutoMapperConfiguration.Configure();
        }
        public string TestService()
        {
            return "Funciona Bien";
        }

        #region Personas

        public List<ListarPersonaWs> GetListaPersona()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var list = contextRrhh.Personas.Where(x => x.EstadoContrato).Select(AutoMapper.Mapper.Map<ListarPersonaWs>).ToList();
                return list;
            }
        }

        public List<ListarPersonaWs> GetListaCandidatos()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                //var cadidatos = new SrvUtilities().GetConfiguracion("keyTipoPersonaCandidato").Split(',');
                try
                {
                    var list = contextRrhh.Personas.Where(x => !x.EstadoContrato && x.EstadoPersona /*&& cadidatos.Any(c => Convert.ToInt32(c) == x.Fk_IdTipoPersona)*/).Select(AutoMapper.Mapper.Map<ListarPersonaWs>).ToList();
                    return list;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return null;
                }
            }
        }

        public ResponseMessageWs CrearPersona(CrearPersonaWs model)
        {
            try
            {
                using (var contextRrhh = new CoreRecursosHumanosEntities())
                {
                    if (contextRrhh.Personas.Any(c => c.NumeroIdentidad == model.NumeroIdentidad))
                    {
                        return new ResponseMessageWs { Message = "Numero de identidad ya esta registrado", Success = false, Title = "Crear Persona" };
                    }
                    var persona = AutoMapper.Mapper.Map<Personas>(model);
                    
                    persona.TipoSangre = model.Enfermedades.TipoSangre;
                    persona.PadeceAlergia = model.Enfermedades.PadeceAlergia;
                    persona.Alergias = model.Enfermedades.Alergia;
                    persona.PadeceEnfermedad = model.Enfermedades.PadeceEnfermedad;
                    persona.Enfermedades = model.Enfermedades.Enfermedad;
                    persona.ContactoEmergencia = model.ContactoEmergencia;
                    persona.ParentezcoEmergencia = model.ParentezcoEmergencia;
                    persona.TelefonoEmergencia = model.TelefonoEmergencia;
                    persona.CorreoElectronicoPersonal = model.CorreoElectronicoPersonal;
                    persona.CorreoElectronicoLaboral = model.CorreoElectronicoLaboral;

                    persona.Fk_IdPuesto = persona.Fk_IdPuesto > 0 ? persona.Fk_IdPuesto : null;

                    var modeldb = contextRrhh.Personas.Add(persona);

                    if (model.NivelesEducativos != null)
                    {
                        if (model.NivelesEducativos.Any())
                        {
                            model.NivelesEducativos.ForEach(x =>
                            {
                                var nivel = AutoMapper.Mapper.Map<NivelEducativoPorPersona>(x);
                                nivel.Fk_IdPersonas = persona.Pk_IdPersonas;
                                contextRrhh.NivelEducativoPorPersona.Add(nivel);
                            });
                        }
                    }
                    if (model.Fotografia != null)
                    {
                        persona.Fotografia = model.Fotografia;
                    }
                    if (model.Familiares != null)
                    {
                        if (model.Familiares.Any())
                        {
                            model.Familiares.ForEach(x =>
                            {
                                var familiar = AutoMapper.Mapper.Map<ParientesPorPersonas>(x);
                                familiar.Fk_IdPersonas = persona.Pk_IdPersonas;
                                contextRrhh.ParientesPorPersonas.Add(familiar);
                            });
                        }
                    }

                    if (model.Parientes != null)
                    {
                        if (model.Parientes.Any())
                        {
                            model.Parientes.ForEach(x =>
                            {
                                var conocido = AutoMapper.Mapper.Map<ConocidosPorPersona>(x);
                                conocido.Fk_IdPersona = persona.Pk_IdPersonas;
                                contextRrhh.ConocidosPorPersona.Add(conocido);
                            });
                        }
                    }
                    if (model.Antecedentes != null)
                    {
                        if (model.Antecedentes.Any())
                        {
                            model.Antecedentes.ForEach(x =>
                            {
                                var antecedente = AutoMapper.Mapper.Map<HistoricoEmpleoPorPersona>(x);
                                antecedente.Fk_IdPersonas = persona.Pk_IdPersonas;
                                contextRrhh.HistoricoEmpleoPorPersona.Add(antecedente);
                            });
                        }
                    }

                    if (model.Referencias != null)
                    {
                        if (model.Referencias.Any())
                        {
                            model.Referencias.ForEach(x =>
                            {
                                var referencia = AutoMapper.Mapper.Map<ReferenciaPorPersona>(x);
                                referencia.Fk_IdPersonas = persona.Pk_IdPersonas;
                                contextRrhh.ReferenciaPorPersona.Add(referencia);
                            });
                        }
                    }

                    var ListaDeduccionesAutomaticas = contextRrhh.Deducciones.Where(z => z.EstadoDeduccion && z.AsignacionAutomaticaAEmpleado).ToList();
                    var ListaIngresoAutomaticas = contextRrhh.Ingresos.Where(z => z.EstadoIngreso && z.AsignacionAutomaticaAEmpleado).ToList();

                    ListaDeduccionesAutomaticas.ForEach(z =>
                    {
                        persona.DeduccionesPorPersona.Add(new DeduccionesPorPersona
                        {
                            Fk_IdDeduccion = z.Pk_IdDeducciones,
                            CreadoPor = model.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = model.CreadoPor,
                            FechaModificacion = DateTime.Now,
                            EstadoDeduccionesPorPersona = true
                        });
                    });

                    ListaIngresoAutomaticas.ForEach(z =>
                    {
                        persona.IngresosPorPersona.Add(new IngresosPorPersona
                        {
                            Fk_IdIngresos = z.Pk_IdIngresos,
                            CreadoPor = model.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = model.CreadoPor,
                            FechaModificacion = DateTime.Now,
                            EstadoIngresosPorPersona = true
                        });
                    });


                    if (model.Documentos != null)
                    {
                        if (model.Documentos.Any())
                        {
                            model.Documentos.ForEach(x =>
                            {
                                var documento = AutoMapper.Mapper.Map<DocumentosPorPersona>(x);
                                documento.Fk_IdPersonas = persona.Pk_IdPersonas;
                                documento.Documento = x.Adjunto ?? new byte[] { };
                                contextRrhh.DocumentosPorPersona.Add(documento);
                            });
                        }
                    }

                    if (model.Idiomas != null)
                    {
                        if (model.Idiomas.Any())
                        {
                            model.Idiomas.ForEach(x =>
                            {
                                var idioma = AutoMapper.Mapper.Map<IdiomasPorPersona>(x);
                                idioma.Fk_IdPersonas = persona.Pk_IdPersonas;
                                contextRrhh.IdiomasPorPersona.Add(idioma);
                            });
                        }
                    }

                    if (model.IdTipoContrato > 0)
                    {
                        contextRrhh.HistoricoContratoPorPersona.Add(new HistoricoContratoPorPersona { Fk_IdPersonas = persona.Pk_IdPersonas, Fk_IdTipoContrato = model.IdTipoContrato, CreadoPor = model.CreadoPor, ModificadoPor = model.CreadoPor, FechaCreacion = DateTime.Now, FechaModificacion = DateTime.Now, EstadoHistoricoContratoPorPersona = true, FechaInicio = model.FechaContratacionInicial, FechaFinal = model.FechaContratacionFinal == new DateTime().Date ? null : model.FechaContratacionFinal });
                    }
                    if (model.IdTurno > 0)
                    {
                        contextRrhh.HistoricoTurnoPorPersona.Add(new HistoricoTurnoPorPersona { Fk_IdPersona = persona.Pk_IdPersonas, Fk_IdTurno = model.IdTurno, CreadoPor = model.CreadoPor, ModificadoPor = model.CreadoPor, FechaCreacion = DateTime.Now, FechaModificacion = DateTime.Now, EstadoHistoricoTurnoPorPersona = true });
                    }
                    if (model.SalarioBase > 0)
                    {
                        contextRrhh.HistoricoSueldoPorPersona.Add(new HistoricoSueldoPorPersona { Fk_IdPersonas = persona.Pk_IdPersonas, Monto = model.SalarioBase, FechaPlanilla = model.FechaContratacionInicial, Fk_IdTipoPlanilla = model.IdTipoPanilla, MontoPorHora = (model.SalarioBase / 30) / 8, CreadoPor = model.CreadoPor, ModificadoPor = model.CreadoPor, FechaCreacion = DateTime.Now, FechaModificacion = DateTime.Now, EstadoHistoricoSueldoPorPesona = true });
                    }
                    if (model.IdPuesto > 0)
                    {
                        contextRrhh.HistoricoPuestoPorPersona.Add(new HistoricoPuestoPorPersona { Fk_IdPersonas = persona.Pk_IdPersonas, FechaInicio = model.FechaContratacionInicial, Fk_IdPuesto = model.IdPuesto, EstadoHistorialPuestoPorPersona = true, CreadoPor = model.CreadoPor, ModificadoPor = model.CreadoPor, FechaCreacion = DateTime.Now, FechaModificacion = DateTime.Now });
                    }

                    if (model.IdCompania > 0)
                    {
                        contextRrhh.HistoricoEmpresaPorPersonas.Add(new HistoricoEmpresaPorPersonas { Fk_IdPersonas = persona.Pk_IdPersonas, Fk_IdCompañia = model.IdCompania, EstadoHistoricoEmpresaPorPersonas = true, CreadoPor = model.CreadoPor, ModificadoPor = model.CreadoPor, FechaCreacion = DateTime.Now, FechaModificacion = DateTime.Now });
                    }

                    var resultado = contextRrhh.SaveChanges() > 0;
                    return new ResponseMessageWs { Success = resultado, Title = "Crear Personal", Message = resultado ? "Se ha guardado con exito" : "No se ha detectado cambios." };
                }
            }
            catch (Exception ex)
            {
                return new ResponseMessageWs { Message = ex.Message, Success = false, Title = "Crear Personal" };
            }
        }

        public List<ListaDeduccionesPorPersonaWs> GetDeduccionByIdPersona(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.DeduccionesPorPersona.Where(c => c.Fk_IdPersonas == id).Select(AutoMapper.Mapper.Map<ListaDeduccionesPorPersonaWs>).ToList();
            }
        }

        public DetallePersonaWs GetDetallePersonaById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var persona = contextRrhh.Personas.FirstOrDefault(c => c.Pk_IdPersonas == id);
                var model = AutoMapper.Mapper.Map<DetallePersonaWs>(persona);
                byte[] p = { byte.MinValue };
                var base64 = Convert.ToBase64String(persona.Fotografia == null ? p : persona.Fotografia);
                model.UrlImagen = String.Format("data:image/gif;base64,{0}", base64);
                return model;
            }

        }



        public DetalleCompuestoWs GetDetalleCompuestoPersonaById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var persona = contextRrhh.Personas.FirstOrDefault(c => c.Pk_IdPersonas == id);
                var pariente = persona.ConocidosPorPersona.Where(c => c.EstadoConocidorPorPersona).Select(c => c.Personas1).ToList();

                var model = AutoMapper.Mapper.Map<DetalleCompuestoWs>(persona);
                model.Deducciones = persona?.DeduccionesPorPersona.Where(c => c.EstadoDeduccionesPorPersona).Select(AutoMapper.Mapper.Map<DeduccionesPorPersonaWs>).ToList() ?? new List<DeduccionesPorPersonaWs>();
                model.Ingresos = persona?.IngresosPorPersona.Where(c => c.EstadoIngresosPorPersona).Select(AutoMapper.Mapper.Map<IngresosPorPersonaWs>).ToList() ?? new List<IngresosPorPersonaWs>();
                model.NivelesEducativos = persona?.NivelEducativoPorPersona.Where(c => c.EstadoNivelEducativo).Select(AutoMapper.Mapper.Map<NivelEducativoPorPersonaWs>).ToList() ?? new List<NivelEducativoPorPersonaWs>();
                model.Familiares = persona?.ParientesPorPersonas.Where(c => c.EstadoParientesPorPersonas).Select(AutoMapper.Mapper.Map<FamiliaresPorPersonaWs>).ToList() ?? new List<FamiliaresPorPersonaWs>();
                model.Antecedentes = persona?.HistoricoEmpleoPorPersona.Where(c => c.EstadoHistoricoEmpleoPorPersona).Select(AutoMapper.Mapper.Map<AntecedentesPorPersonaWs>).ToList() ?? new List<AntecedentesPorPersonaWs>();
                model.Parientes = persona?.ConocidosPorPersona.Where(c => c.EstadoConocidorPorPersona).Select(AutoMapper.Mapper.Map<ParientesPorPersonaWs>).ToList() ?? new List<ParientesPorPersonaWs>();
                model.Referencias = persona?.ReferenciaPorPersona.Where(c => c.EstadoReferenciaPorPersona).Select(AutoMapper.Mapper.Map<ReferenciaPorPersonaWs>).ToList() ?? new List<ReferenciaPorPersonaWs>();
                model.Documentos = persona?.DocumentosPorPersona.Where(c => c.EstadoDocumentosPorPersona).Select(AutoMapper.Mapper.Map<DocumentosPorPersonaWs>).ToList() ?? new List<DocumentosPorPersonaWs>();
                model.Idiomas = persona?.IdiomasPorPersona.Where(c => c.EstadoIdiomasPorPersona).Select(AutoMapper.Mapper.Map<IdiomasPorPersonaWs>).ToList() ?? new List<IdiomasPorPersonaWs>();
                return model;
            }
        }

        public GetInfoPersonasWs GetInfoPersona(int idPersona)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var persona = contextRrhh.Personas.FirstOrDefault(c => c.Pk_IdPersonas == idPersona);
                var model = AutoMapper.Mapper.Map<GetInfoPersonasWs>(persona);
                byte[] p = { byte.MinValue };
                var base64 = Convert.ToBase64String(persona.Fotografia == null ? p : persona.Fotografia);
                model.UrlImagen = String.Format("data:image/gif;base64,{0}", base64);
                return model;
            }
        }

        public ResponseMessageWs DeshabilitarDeduccionAPersonaById(AccionesDeEstadoPersonasWs model)
        {
            try
            {
                using (var contextRrhh = new CoreRecursosHumanosEntities())
                {
                    var deduccion = contextRrhh.DeduccionesPorPersona.FirstOrDefault(x => x.Pk_IdDeduccionesPorPersona == model.Id);
                    deduccion.EstadoDeduccionesPorPersona = false;
                    deduccion.ModificadoPor = model.ModificadoPor;
                    deduccion.FechaModificacion = DateTime.Now;
                    var resultado = contextRrhh.SaveChanges() > 0;
                    return new ResponseMessageWs { Message = resultado ? "Se ha deshabilitado de manera exitosa." : "No se han detectado cambios.", Success = resultado, Title = "Deshabilitar Deducción" };
                }
            }
            catch (Exception ex)
            {
                return new ResponseMessageWs { Message = ex.Message, Success = false, Title = "Deshabilitar Deducción" };
            }
        }

        public ResponseMessageWs AddDeduccionAPersona(int idPersona, DeduccionesPorPersonaWs model)
        {
            try
            {
                using (var contextRrhh = new CoreRecursosHumanosEntities())
                {
                    if (contextRrhh.DeduccionesPorPersona.Any(c => c.Fk_IdPersonas == idPersona && c.Fk_IdDeduccion == model.IdDeduccion && c.EstadoDeduccionesPorPersona))
                    {
                        return new ResponseMessageWs { Message = "Ya existe una deducción de este tipo para esta persona.", Success = false, Title = "Agregar Deducción" };

                    }
                    var deduccion = AutoMapper.Mapper.Map<DeduccionesPorPersona>(model);
                    deduccion.Fk_IdPersonas = idPersona;
                    contextRrhh.DeduccionesPorPersona.Add(deduccion);
                    var resultado = contextRrhh.SaveChanges() > 0;
                    return new ResponseMessageWs { Message = resultado ? "Se ha creado de manera exitosa." : "No se han detectado cambios.", Success = resultado, Title = "Agregar Deducción" };
                }
            }
            catch (Exception ex)
            {
                return new ResponseMessageWs { Message = ex.Message, Success = false, Title = "Agregar Deducción" };
            }
        }

        public EditarPersonaWs GetEditPersona(int idPersona)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var persona = contextRrhh.Personas.FirstOrDefault(c => c.Pk_IdPersonas == idPersona);
                var model = AutoMapper.Mapper.Map<EditarPersonaWs>(persona);
                model.Enfermedades.TipoSangre = persona.TipoSangre;
                model.Enfermedades.PadeceAlergia = Convert.ToBoolean(persona.PadeceAlergia);
                model.Enfermedades.Alergia = persona.Alergias;
                model.Enfermedades.PadeceEnfermedad = Convert.ToBoolean(persona.PadeceEnfermedad);
                model.Enfermedades.Enfermedad = persona.Enfermedades;
                model.ContactoEmergencia = persona.ContactoEmergencia;
                model.ParentezcoEmergencia = persona.ParentezcoEmergencia;
                model.TelefonoEmergencia = persona.TelefonoEmergencia;
                model.CorreoElectronicoLaboral = persona.CorreoElectronicoLaboral;
                model.CorreoElectronicoPersonal = persona.CorreoElectronicoPersonal;

                byte[] p = { byte.MinValue };
                var base64 = Convert.ToBase64String(persona.Fotografia == null ? p : persona.Fotografia);
                model.UrlImagen = String.Format("data:image/gif;base64,{0}", base64);
                return model;
            }
        }
     
        public ResponseMessageWs EditarPersona(EditarPersonaWs model)
        {
            try
            {
                using (var contextRrhh = new CoreRecursosHumanosEntities())
                {
                    if (contextRrhh.Personas.Any(c => c.Pk_IdPersonas != model.IdPersona && c.NumeroIdentidad == model.NumeroIdentidad))
                    {
                        return new ResponseMessageWs { Message = "Numero de identidad ya esta registrado", Success = false, Title = "Editar Persona" };
                    }
                    var persona = contextRrhh.Personas.FirstOrDefault(c => c.Pk_IdPersonas == model.IdPersona);
                    persona.Direccion = model.Direccion;
                    persona.Nombre = model.Nombre;
                    persona.Apellido = model.Apellido;
                    persona.NumeroIdentidad = model.NumeroIdentidad;
                    persona.TelefonoFijo = model.TelefonoFijo;
                    persona.TelefonoMovil = model.TelefonoMovil;
                    persona.Fk_IdEstadoCivil = model.IdEstadoCivil;
                    persona.Fk_IdTipoGenero = model.IdGenero;
                    persona.FechaNacimiento = model.FechaNacimiento;
                    persona.PoseeVehiculo = model.PoseeVehiculo;
                    //persona.FechaContratacion = model.FechaContratacionInicial;
                    //persona.Fk_IdTipoPersona = model.IdTipoPersona;
                    //persona.EstadoContrato = model.EstadoContrato;
                    persona.Fk_IdNacionalidad = model.IdNacionalidad;
                    persona.CodigoEmpleado = persona.CodigoEmpleado;

                   
                    persona.TipoSangre = model.Enfermedades.TipoSangre;
                    persona.PadeceAlergia = model.Enfermedades.PadeceAlergia;
                    persona.Alergias = model.Enfermedades.Alergia;
                    persona.PadeceEnfermedad = model.Enfermedades.PadeceEnfermedad;
                    persona.Enfermedades = model.Enfermedades.Enfermedad;
                    persona.ContactoEmergencia = model.ContactoEmergencia;
                    persona.ParentezcoEmergencia = model.ParentezcoEmergencia;
                    persona.TelefonoEmergencia = model.TelefonoEmergencia;

                    persona.CorreoElectronicoLaboral = model.CorreoElectronicoLaboral;
                    persona.CorreoElectronicoPersonal = model.CorreoElectronicoPersonal;

                    if (model.Fotografia != null)
                    {
                        persona.Fotografia = model.Fotografia;
                    }


                    //////EDITAR NIVELES EDUCATIVOS

                    persona.NivelEducativoPorPersona.Where(x => x.EstadoNivelEducativo).ToList().ForEach(p =>
                    {
                        if (model.NivelesEducativos.Any(y => y.IdNivelEducativo == p.Fk_IdNivelEducativo))
                        {
                            var modelNivelEducativo = model.NivelesEducativos.FirstOrDefault(y => y.IdNivelEducativoPorPersona == p.Pk_IdNivelEducativoPorPersona);
                            p.Fk_IdPersonas = model.IdPersona;
                            p.Fk_IdNivelEducativo = modelNivelEducativo.IdNivelEducativo;
                            p.Fk_IdProfesiones = modelNivelEducativo.IdProfesion;
                            p.Fk_IdCentroEducativo = modelNivelEducativo.IdCentroEducativo;
                            p.FechaModificacion = DateTime.Now;
                            p.ModificadoPor = model.CreadoPor;
                            modelNivelEducativo.EstadoNivelEducativoPorPersonaWs = true;
                        }
                        else
                        {
                            p.EstadoNivelEducativo = false;
                            p.FechaModificacion = DateTime.Now;
                            p.ModificadoPor = model.CreadoPor;
                        }
                    });

                    model.NivelesEducativos.Where(x => !x.EstadoNivelEducativoPorPersonaWs).ToList().ForEach(
                        x =>
                        {
                            persona.NivelEducativoPorPersona.Add(new NivelEducativoPorPersona
                            {
                                Fk_IdPersonas = model.IdPersona,
                                Fk_IdNivelEducativo = x.IdNivelEducativo,
                                Fk_IdProfesiones = x.IdProfesion,
                                Fk_IdCentroEducativo = x.IdCentroEducativo,
                                ModificadoPor = model.CreadoPor,
                                FechaModificacion = DateTime.Now,
                                CreadoPor = model.CreadoPor,
                                FechaCreacion = DateTime.Now,
                                EstadoNivelEducativo = true
                            });
                        });

                    persona.ParientesPorPersonas.Where(x => x.EstadoParientesPorPersonas).ToList().ForEach(p =>
                    {
                        if (model.Familiares.Any(y => y.IdFamiliaresPorPersona == p.Pk_IdParientesPorPersonas))
                        {
                            var modelFamiliares = model.Familiares.FirstOrDefault(x => x.IdFamiliaresPorPersona == p.Pk_IdParientesPorPersonas);
                            p.Fk_IdPersonas = model.IdPersona;
                            p.Nombre = modelFamiliares.Nombre;
                            p.Apellido = modelFamiliares.Apellido;
                            p.Direccion = modelFamiliares.Direccion;
                            p.Telefono = modelFamiliares.Telefono;
                            p.Fk_TipoParentesco = modelFamiliares.IdParentesco;
                            p.ModificadoPor = model.CreadoPor;
                            p.FechaModificacion = DateTime.Now;
                            modelFamiliares.EstadoFamiliaresPorPersonaWs = true;
                        }
                        else
                        {
                            p.EstadoParientesPorPersonas = false;
                            p.ModificadoPor = model.CreadoPor;
                            p.FechaModificacion = DateTime.Now;
                        }
                    });

                    model.Familiares.Where(x => !x.EstadoFamiliaresPorPersonaWs).ToList().ForEach(
                        x =>
                        {
                            persona.ParientesPorPersonas.Add(new ParientesPorPersonas
                            {
                                Fk_IdPersonas = model.IdPersona,
                                Nombre = x.Nombre,
                                Apellido = x.Apellido,
                                Direccion = x.Direccion,
                                Telefono = x.Telefono,
                                Fk_TipoParentesco = x.IdParentesco,
                                CreadoPor = model.CreadoPor,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = model.CreadoPor,
                                FechaModificacion = DateTime.Now,
                                EstadoParientesPorPersonas = true
                            });
                        });

                    persona.HistoricoEmpleoPorPersona.Where(x => x.EstadoHistoricoEmpleoPorPersona).ToList().ForEach(
                        p =>
                        {
                            if (model.Antecedentes.Any(x => x.IdAntecedentesPorPersona == p.Pk_IdHistoricoEmpleoPorPersona))
                            {
                                var modelHistoricoEmpleadoPorPersona = model.Antecedentes.FirstOrDefault(x => x.IdAntecedentesPorPersona == p.Pk_IdHistoricoEmpleoPorPersona);
                                p.Fk_IdPersonas = model.IdPersona;
                                p.Fk_IdCargo = modelHistoricoEmpleadoPorPersona.IdPuesto;
                                p.Fk_IdTipoEmpresa = modelHistoricoEmpleadoPorPersona.IdTipoEmpresa;
                                p.Fk_IdTipoMotivoRetiro = modelHistoricoEmpleadoPorPersona.IdMotivo;
                                p.NombreEmpresa = modelHistoricoEmpleadoPorPersona.Empresa;
                                p.DireccionEmpresa = modelHistoricoEmpleadoPorPersona.Direccion;
                                p.NombreJefe = modelHistoricoEmpleadoPorPersona.NombreJefe;
                                p.FechaIngreso = modelHistoricoEmpleadoPorPersona.FechaIngreso;
                                p.FechaEgreso = modelHistoricoEmpleadoPorPersona.FechaEgreso;
                                p.DescripcionActividades = modelHistoricoEmpleadoPorPersona.DescripcionDeActividades;
                                p.Telefono = modelHistoricoEmpleadoPorPersona.Telefono;
                                p.ModificadoPor = model.CreadoPor;
                                p.FechaModificacion = DateTime.Now;
                                modelHistoricoEmpleadoPorPersona.EstadoAntecedentesPorPersonaWs = true;
                            }
                            else
                            {
                                p.FechaModificacion = DateTime.Now;
                                p.ModificadoPor = model.CreadoPor;
                                p.EstadoHistoricoEmpleoPorPersona = false;
                            }
                        });

                    model.Antecedentes.Where(x => !x.EstadoAntecedentesPorPersonaWs).ToList().ForEach(x =>
                    {
                        persona.HistoricoEmpleoPorPersona.Add(new HistoricoEmpleoPorPersona
                        {
                            Fk_IdPersonas = model.IdPersona,
                            Fk_IdCargo = x.IdPuesto,
                            Fk_IdTipoEmpresa = x.IdTipoEmpresa,
                            Fk_IdTipoMotivoRetiro = x.IdMotivo,
                            NombreEmpresa = x.Empresa,
                            DireccionEmpresa = x.Direccion,
                            NombreJefe = x.NombreJefe,
                            FechaIngreso = x.FechaIngreso,
                            FechaEgreso = x.FechaEgreso,
                            DescripcionActividades = x.DescripcionDeActividades,
                            Telefono = x.Telefono,
                            FechaCreacion = DateTime.Now,
                            CreadoPor = model.CreadoPor,
                            FechaModificacion = DateTime.Now,
                            ModificadoPor = model.CreadoPor,
                            EstadoHistoricoEmpleoPorPersona = true
                        });
                    });

                    persona.ConocidosPorPersona.Where(x => x.EstadoConocidorPorPersona).ToList().ForEach(
                        p =>
                        {
                            if (model.Parientes.Any(x => x.IdParientesPorPersona == p.Pk_ConocidosPorPersona))
                            {
                                var modelParientes = model.Parientes.FirstOrDefault(x => x.IdParientesPorPersona == p.Pk_ConocidosPorPersona);
                                p.Fk_IdPersona = model.IdPersona;
                                p.Fk_IdConocido = modelParientes.IdPariente;
                                p.Fk_IdParentesco = modelParientes.IdParentesco;
                                p.ModificadoPor = model.CreadoPor;
                                p.FechaModificacion = DateTime.Now;
                                modelParientes.EstadoParientesPorPersonaWs = true;
                            }
                            else
                            {
                                p.FechaModificacion = DateTime.Now;
                                p.ModificadoPor = model.CreadoPor;
                                p.EstadoConocidorPorPersona = false;
                            }
                        });

                    model.Parientes.Where(x => !x.EstadoParientesPorPersonaWs).ToList().ForEach(x =>
                    {
                        persona.ConocidosPorPersona.Add(new ConocidosPorPersona
                        {
                            Fk_IdPersona = model.IdPersona,
                            Fk_IdConocido = x.IdPariente,
                            Fk_IdParentesco = x.IdParentesco,
                            CreadoPor = model.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = model.CreadoPor,
                            FechaModificacion = DateTime.Now,
                            EstadoConocidorPorPersona = true
                        });
                    });

                    model.Idiomas.Where(x => !x.EstadoIdiomaPorPersonaWs).ToList().ForEach(x =>
                    {
                        persona.IdiomasPorPersona.Add(new IdiomasPorPersona
                        {
                            Fk_IdPersonas = model.IdPersona,
                            Fk_IdIdiomas = x.IdIdioma,
                            CreadoPor = model.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = model.CreadoPor,
                            FechaModificacion = DateTime.Now,
                            EstadoIdiomasPorPersona = true
                        });
                    });

                    persona.ReferenciaPorPersona.Where(x => x.EstadoReferenciaPorPersona).ToList().ForEach(
                        p =>
                        {
                            if (model.Referencias.Any(x => x.IdReferenciasLaboralesPorPersona == p.Pk_IdReferenciaPorPersona))
                            {
                                var modelReferencia = model.Referencias.FirstOrDefault(x => x.IdReferenciasLaboralesPorPersona == p.Pk_IdReferenciaPorPersona);
                                p.Fk_IdPersonas = model.IdPersona;
                                p.Nombre = modelReferencia.Nombre;
                                p.Apellido = modelReferencia.Apellido;
                                p.Direccion = modelReferencia.Direccion;
                                p.Telefono = modelReferencia.Telefono;
                                p.ModificadoPor = model.CreadoPor;
                                p.FechaModificacion = DateTime.Now;
                                modelReferencia.EstadoReferenciaPorPersonaWs = true;
                            }
                            else
                            {
                                p.ModificadoPor = model.CreadoPor;
                                p.FechaModificacion = DateTime.Now;
                                p.EstadoReferenciaPorPersona = false;
                            }
                        });

                    model.Referencias.Where(x => !x.EstadoReferenciaPorPersonaWs).ToList().ForEach(x =>
                    {
                        persona.ReferenciaPorPersona.Add(new ReferenciaPorPersona
                        {
                            Fk_IdPersonas = model.IdPersona,
                            Nombre = x.Nombre,
                            Apellido = x.Apellido,
                            Direccion = x.Direccion,
                            Telefono = x.Telefono,
                            CreadoPor = model.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = model.CreadoPor,
                            FechaModificacion = DateTime.Now,
                            EstadoReferenciaPorPersona = true
                        });
                    });
                    contextRrhh.SaveChanges();
                    return new ResponseMessageWs { Message = "Se ha editado de manera exitosa.", Success = true, Title = "Editar Persona" };
                }
            }
            catch (Exception ex)
            {

                return new ResponseMessageWs { Message = ex.Message, Success = false, Title = "Editar Persona" };

            }
        }

        public ResponseMessageWs EditarPersonaContratada(EditarPersonaWs model)
        {
            try
            {
                using (var contextRrhh = new CoreRecursosHumanosEntities())
                {
                    if (contextRrhh.Personas.Any(c => c.Pk_IdPersonas != model.IdPersona && c.NumeroIdentidad == model.NumeroIdentidad))
                    {
                        return new ResponseMessageWs { Message = "Numero de identidad ya esta registrado", Success = false, Title = "Editar Persona" };
                    }
                    var persona = contextRrhh.Personas.FirstOrDefault(c => c.Pk_IdPersonas == model.IdPersona);
                    persona.Direccion = model.Direccion;
                    persona.Nombre = model.Nombre;
                    persona.Apellido = model.Apellido;
                    persona.NumeroIdentidad = model.NumeroIdentidad;
                    persona.TelefonoFijo = model.TelefonoFijo;
                    persona.TelefonoMovil = model.TelefonoMovil;
                    persona.Fk_IdEstadoCivil = model.IdEstadoCivil;
                    persona.Fk_IdTipoGenero = model.IdGenero;
                    persona.FechaNacimiento = model.FechaNacimiento;
                    persona.FechaContratacion = model.FechaContratacionInicial;
                    persona.PoseeVehiculo = model.PoseeVehiculo;
                    persona.CodigoEmpleado = model.CodigoEmpleado;

                    persona.CorreoElectronicoLaboral = model.CorreoElectronicoLaboral;
                    persona.CorreoElectronicoPersonal = model.CorreoElectronicoPersonal;

                    //persona.TipoSangre = model.Enfermedades.TipoSangre;
                    //persona.PadeceAlergia = model.Enfermedades.PadeceAlergia;
                    //persona.Alergias = model.Enfermedades.Alergia;
                    //persona.PadeceEnfermedad = model.Enfermedades.PadeceEnfermedad;
                    //persona.Enfermedades = model.Enfermedades.Enfermedad;

                    //  persona.Fk_IdTipoPersona = model.IdTipoPersona;

                    if (model.Fotografia != null)
                    {
                        persona.Fotografia = model.Fotografia;
                    }



                    if (persona.HistoricoEmpresaPorPersonas.FirstOrDefault(x => x.EstadoHistoricoEmpresaPorPersonas) != null)
                    {
                        if (persona.HistoricoEmpresaPorPersonas.FirstOrDefault(x => x.EstadoHistoricoEmpresaPorPersonas)?.Fk_IdCompañia != model.IdCompania)
                        {
                            persona.HistoricoEmpresaPorPersonas.FirstOrDefault(x => x.EstadoHistoricoEmpresaPorPersonas).EstadoHistoricoEmpresaPorPersonas = false;
                            contextRrhh.HistoricoEmpresaPorPersonas.Add(new HistoricoEmpresaPorPersonas { Fk_IdPersonas = persona.Pk_IdPersonas, Fk_IdCompañia = model.IdCompania, EstadoHistoricoEmpresaPorPersonas = true, CreadoPor = model.CreadoPor, ModificadoPor = model.CreadoPor, FechaCreacion = DateTime.Now, FechaModificacion = DateTime.Now });
                        }
                    }
                    else
                    {
                        contextRrhh.HistoricoEmpresaPorPersonas.Add(new HistoricoEmpresaPorPersonas { Fk_IdPersonas = persona.Pk_IdPersonas, Fk_IdCompañia = model.IdCompania, EstadoHistoricoEmpresaPorPersonas = true, CreadoPor = model.CreadoPor, ModificadoPor = model.CreadoPor, FechaCreacion = DateTime.Now, FechaModificacion = DateTime.Now });
                    }


                    if (model.IdPuesto > 0)
                    {
                        if (persona.Fk_IdPuesto != model.IdPuesto)
                        {
                            var puestoAnterior = contextRrhh.HistoricoPuestoPorPersona.FirstOrDefault(c => c.Fk_IdPersonas == persona.Pk_IdPersonas && c.EstadoHistorialPuestoPorPersona);
                            if (puestoAnterior != null)
                            {
                                puestoAnterior.EstadoHistorialPuestoPorPersona = false;
                            }
                            if (model.IdPuesto > 0)
                                contextRrhh.HistoricoPuestoPorPersona.Add(new HistoricoPuestoPorPersona
                                {
                                    Fk_IdPuesto = model.IdPuesto,
                                    Fk_IdPersonas = persona.Pk_IdPersonas,
                                    CreadoPor = model.CreadoPor,
                                    FechaCreacion = DateTime.Now,
                                    EstadoHistorialPuestoPorPersona = true,
                                    ModificadoPor = model.CreadoPor,
                                    FechaModificacion = DateTime.Now,
                                    FechaInicio = DateTime.Now,
                                    Observacion = model.ObservacionHistoricoPuesto
                                });
                        }
                    }

                    persona.Fk_IdPuesto = model.IdPuesto;
                    persona.Fk_IdPuesto = persona.Fk_IdPuesto > 0 ? persona.Fk_IdPuesto : null;

                    var ContratoAnterior = persona.HistoricoContratoPorPersona.FirstOrDefault(c => c.EstadoHistoricoContratoPorPersona);
                    if (model.IdTipoContrato > 0 && (ContratoAnterior?.Fk_IdTipoContrato != model.IdTipoContrato || ContratoAnterior?.FechaInicio != model.FechaContratacionInicial || ContratoAnterior?.FechaFinal != model.FechaContratacionFinal))
                    {

                        if (ContratoAnterior != null)
                        {
                            ContratoAnterior.EstadoHistoricoContratoPorPersona = false;
                        }
                        contextRrhh.HistoricoContratoPorPersona.Add(new HistoricoContratoPorPersona
                        {
                            Fk_IdPersonas = persona.Pk_IdPersonas,
                            Fk_IdTipoContrato = model.IdTipoContrato,
                            CreadoPor = model.CreadoPor,
                            ModificadoPor = model.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            FechaModificacion = DateTime.Now,
                            EstadoHistoricoContratoPorPersona = true,
                            FechaInicio = model.FechaContratacionInicial,
                            FechaFinal = model.FechaContratacionFinal == new DateTime().Date ? null : model.FechaContratacionFinal
                        });
                    }

                    var turnoAnterior1 = contextRrhh.HistoricoTurnoPorPersona.FirstOrDefault(c => c.Fk_IdPersona == persona.Pk_IdPersonas && c.EstadoHistoricoTurnoPorPersona);
                    if (model.IdTurno > 0 && turnoAnterior1?.Fk_IdTurno != model.IdTurno)
                    {
                        if (turnoAnterior1 != null)
                        {
                            turnoAnterior1.EstadoHistoricoTurnoPorPersona = false;
                        }
                        contextRrhh.HistoricoTurnoPorPersona.Add(new HistoricoTurnoPorPersona
                        {
                            Fk_IdPersona = persona.Pk_IdPersonas,
                            Fk_IdTurno = model.IdTurno,
                            CreadoPor = model.CreadoPor,
                            ModificadoPor = model.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            FechaModificacion = DateTime.Now,
                            EstadoHistoricoTurnoPorPersona = true
                        });
                    }

                    var historico = contextRrhh.HistoricoSueldoPorPersona.FirstOrDefault(c => c.Fk_IdPersonas == persona.Pk_IdPersonas && c.EstadoHistoricoSueldoPorPesona);
                    if (model.SalarioBase > 0 && (historico?.Fk_IdTipoPlanilla != model.IdTipoPanilla || historico.Monto != model.SalarioBase))
                    {
                        if (historico != null)
                        {
                            historico.EstadoHistoricoSueldoPorPesona = false;
                        }
                        contextRrhh.HistoricoSueldoPorPersona.Add(new HistoricoSueldoPorPersona
                        {
                            Fk_IdPersonas = persona.Pk_IdPersonas,
                            Monto = model.SalarioBase,
                            FechaPlanilla = model.FechaContratacionInicial,
                            Fk_IdTipoPlanilla = model.IdTipoPanilla,
                            MontoPorHora = (model.SalarioBase / 30) / 8,
                            CreadoPor = model.CreadoPor,
                            ModificadoPor = model.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            FechaModificacion = DateTime.Now,
                            EstadoHistoricoSueldoPorPesona = true,
                            Observacion = model.ObservacionHistoricoSueldo
                        });
                    }

                    var resultado = contextRrhh.SaveChanges() > 0;
                    return new ResponseMessageWs { Message = resultado ? "Se ha editado de manera exitosa." : "No se han detectado cambios.", Success = resultado, Title = "Editar" };
                }
            }
            catch (Exception ex)
            {
                return new ResponseMessageWs { Message = ex.Message, Success = false, Title = "Editar Persona" };

            }
        }
        
        
        #endregion



        #region DropDownList

        public List<DropDownListTipoPersonaWs> GetDropDownListBiometrico()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Biometrico.Where(x => x.EstadoBiometrico).ToList().Select(x => new DropDownListTipoPersonaWs { IdValue = x.Pk_IdBiometrico, Text =x.CodigoBiometrico+" | "+ x.Descripcion }).ToList();
            }
        }

        public List<DropDownListTipoPersonaWs> GetDropDownListTipoPersona()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoPersona.Where(x => x.EstadoTipoPersona).ToList().Select(x => new DropDownListTipoPersonaWs { IdValue = x.Pk_IdTipoPersona, Text = x.Descripcion }).ToList();
            }
        }

        public List<DropDownListEstadoCivilWs> GetDropDownListEstadoCivil()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.EstadoCivil.Where(x => x.EstadoEstadoCivil).Select(x => new DropDownListEstadoCivilWs { IdValue = x.Pk_IdEstadoCivil, Text = x.Descripcion }).ToList();
            }
        }

        public List<DropDownListNivelEducativoWs> GetDropDownListNivelEducativo()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.NivelEducativo.ToList().Where(x => Convert.ToBoolean(x.EstadoNivelEducativo)).Select(x => new DropDownListNivelEducativoWs { IdValue = x.Pk_IdNivelEducativo, Text = x.Descripcion }).ToList();
            }
        }
        public List<DropDownListParentescoWs> GetDropDownListParentesco()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoParentesco.Where(x => x.EstadoTipoParentesco).Select(x => new DropDownListParentescoWs { IdValue = x.Pk_IdTipoParentesco, Text = x.Descripcion }).ToList();
            }
        }
        public List<DropDownListPersonasWs> GetDropDownListPersonas()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Personas.Where(x => x.EstadoPersona).ToList().Select(x => new DropDownListPersonasWs { IdValue = x.Pk_IdPersonas, Text = $"{x.Nombre} {x.Apellido}" }).ToList();
            }
        }
        public List<DropDownListProfesionesWs> GetDropDownListProfesiones()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Profesiones.ToList().Where(x => Convert.ToBoolean(x.EstadoProfesiones)).Select(x => new DropDownListProfesionesWs { IdValue = x.Pk_IdProfesiones, Text = x.Descripcion }).ToList();
            }
        }
        public List<DropDownListPuestoWs> GetDropDownListPuestos()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.CargoLaboral.ToList().Where(x => Convert.ToBoolean(x.Estado)).Select(x => new DropDownListPuestoWs { IdValue = x.IdCargoLaboral, Text = x.DescripcionCargoLaboral + " - " + x.Departament.name }).ToList();
            }
        }
        public List<DropDownListTipoEmpresa> GetDropDownListTipoEmpresa()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoEmpresa.Where(x => x.EstadoTipoEmpresa).Select(x => new DropDownListTipoEmpresa { IdValue = x.Pk_IdTipoEmpresa, Text = x.Descripcion }).ToList();
            }
        }

        public List<DropDownListMotivosRetiroWs> GetDropDownListTipoMotivoRetiro()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoMotivoRetiro.Where(x => x.EstadoTipoMotivoRetiro).Select(x => new DropDownListMotivosRetiroWs { IdValue = x.Pk_IdTipoMotivoRetiro, Text = x.Descripcion }).ToList();
            }
        }

        public List<DropDownListTipoGeneroWs> GetDropDownListTipoGenero()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoGenero.Where(x => x.EstadoTipoGenero).Select(x => new DropDownListTipoGeneroWs { IdValue = x.Pk_TipoGenero, Text = x.Descripcion }).ToList();
            }
        }

        public List<DropDownListNacionalidadWs> GetDropDownListNacionalidad()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Nacionalidad.Where(x => x.EstadoNacionalidad).Select(x => new DropDownListNacionalidadWs { IdValue = x.Pk_IdNacionalidad, Text = x.Descripcion }).ToList();
            }
        }

        public List<DropDownListTurnosWs> GetDropDownListTurnos()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Turno.Where(x => x.EstadoTurno).ToList().Select(x => new DropDownListTurnosWs { IdValue = x.Pk_IdTurno, Text = $"{x.Descripcion} {x.HoraEntrada.ToString()}-{x.HoraSalida.ToString()}" }).ToList();
            }
        }

        public List<DropDownListTipoContratosWs> GetDropDownListTipoContrato()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoContrato.Where(x => x.EstadoTipoContrato).Select(x => new DropDownListTipoContratosWs { IdValue = x.Pk_IdTipoContrato, Text = x.Descripcion }).ToList();
            }
        }
        public List<DropDownListTipoPlanillaWs> GetDropDownListTipoPlanilla()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.TipoPlanilla.Where(x => x.EstadoTipoPlanilla).Select(x => new DropDownListTipoPlanillaWs { IdValue = x.Pk_IdTipoPlanilla, Text = x.Descripcion }).ToList();
            }
        }

        public List<DropDownListTipoPlanillaWs> GetDropDownListCentroEducativo()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.CentroEducativo.Where(x => x.EstadoCentroEducativo).Select(x => new DropDownListTipoPlanillaWs { IdValue = x.Pk_IdCentroEducativo, Text = x.Nombre }).ToList();
            }
        }

        public List<DropDownListAreaPuestoWs> GetDropDownListAreaPuesto()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Area.Where(x => x.status == true).Select(x => new DropDownListAreaPuestoWs { IdValue = x.idArea, Text = x.name}).ToList();
            }
        }

        public List<DropDownListEmpresasWs> GetDropDownListEmpresas()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.CompaniaRRHH.Where(x => x.Estado == true).Select(x => new DropDownListEmpresasWs { IdValue = x.IdCompaniaRRHH, Text = x.NombreCompania }).ToList();
            }
        }

        #endregion


        #region Deducciones
        public List<ListarDeduccionesWs> GetDeducciones()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Deducciones.Where(c => c.EstadoDeduccion).Select(AutoMapper.Mapper.Map<ListarDeduccionesWs>).ToList();
            }
        }
        #endregion

        #region Ingresos

        public List<ListarIngresosWs> GetIngresos()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Ingresos.Where(c => c.EstadoIngreso).Select(AutoMapper.Mapper.Map<ListarIngresosWs>).ToList();
            }
        }
        #endregion

        #region Referencias

        public List<ReferenciaPorPersonaWs> GetReferenciasByIdPersona(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var lista = contextRrhh.ReferenciaPorPersona.Where(c => c.Fk_IdPersonas == id && c.EstadoReferenciaPorPersona).ToList();
                return lista.Select(AutoMapper.Mapper.Map<ReferenciaPorPersonaWs>).ToList();
            }
        }

        public ResponseMessageWs CambiarEstadoReferenciasById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var referencia = contextRrhh.ReferenciaPorPersona.FirstOrDefault(c => c.Pk_IdReferenciaPorPersona == id);
                referencia.EstadoReferenciaPorPersona = false;
                var resultado = contextRrhh.SaveChanges() > 0;
                return new ResponseMessageWs { Message = resultado ? "Se ha ejecutado transacción con exito." : "No se ha detectado cambios.", Success = resultado, Title = "Cambio de estado referencias" };
            }
        }

        #endregion


        #region Conocidos

        public List<ParientesPorPersonaWs> GetParientesByIdPersona(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var lista = contextRrhh.ConocidosPorPersona.Where(c => c.Fk_IdPersona == id && c.EstadoConocidorPorPersona).ToList();
                return lista.Select(AutoMapper.Mapper.Map<ParientesPorPersonaWs>).ToList();
            }
        }


        public ResponseMessageWs CambiarEstadoParientesById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var referencia = contextRrhh.ConocidosPorPersona.FirstOrDefault(c => c.Pk_ConocidosPorPersona == id);
                referencia.EstadoConocidorPorPersona = false;
                var resultado = contextRrhh.SaveChanges() > 0;
                return new ResponseMessageWs { Message = resultado ? "Se ha ejecutado transacción con exito." : "No se ha detectado cambios.", Success = resultado, Title = "Cambio de estado Conocidos" };
            }
        }


        #endregion


        #region Antecedentes

        public List<AntecedentesPorPersonaWs> GetAntecedentesByIdPersona(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var lista = contextRrhh.HistoricoEmpleoPorPersona.Where(c => c.Fk_IdPersonas == id && c.EstadoHistoricoEmpleoPorPersona).ToList();
                return lista.Select(AutoMapper.Mapper.Map<AntecedentesPorPersonaWs>).ToList();
            }
        }


        public ResponseMessageWs CambiarEstadoAntecedentesById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var referencia = contextRrhh.HistoricoEmpleoPorPersona.FirstOrDefault(c => c.Pk_IdHistoricoEmpleoPorPersona == id);
                referencia.EstadoHistoricoEmpleoPorPersona = false;
                var resultado = contextRrhh.SaveChanges() > 0;
                return new ResponseMessageWs { Message = resultado ? "Se ha ejecutado transacción con exito." : "No se ha detectado cambios.", Success = resultado, Title = "Cambio de estado Antecedentes" };
            }
        }


        #endregion

        #region Familiares

        public List<FamiliaresPorPersonaWs> GetFamiliaresByIdPersona(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var lista = contextRrhh.ParientesPorPersonas.Where(c => c.Fk_IdPersonas == id && c.EstadoParientesPorPersonas).ToList();
                return lista.Select(AutoMapper.Mapper.Map<FamiliaresPorPersonaWs>).ToList();
            }
        }

        public ResponseMessageWs CambiarEstadoFamiliaresById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var referencia = contextRrhh.ParientesPorPersonas.FirstOrDefault(c => c.Pk_IdParientesPorPersonas == id);
                referencia.EstadoParientesPorPersonas = false;
                var resultado = contextRrhh.SaveChanges() > 0;
                return new ResponseMessageWs { Message = resultado ? "Se ha ejecutado transacción con exito." : "No se ha detectado cambios.", Success = resultado, Title = "Cambio de estado Familiares" };
            }
        }

        #endregion


        #region Niveles Educativo

        public List<NivelEducativoPorPersonaWs> GetNivelesEducativosByIdPersona(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var lista = contextRrhh.NivelEducativoPorPersona.Where(c => c.Fk_IdPersonas == id && c.EstadoNivelEducativo).ToList();
                return lista.Select(AutoMapper.Mapper.Map<NivelEducativoPorPersonaWs>).ToList();
            }
        }

        public ResponseMessageWs CambiarEstadoNivelEducativoById(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var referencia = contextRrhh.NivelEducativoPorPersona.FirstOrDefault(c => c.Pk_IdNivelEducativoPorPersona == id);
                referencia.EstadoNivelEducativo = false;
                var resultado = contextRrhh.SaveChanges() > 0;
                return new ResponseMessageWs { Message = resultado ? "Se ha ejecutado transacción con exito." : "No se ha detectado cambios.", Success = resultado, Title = "Cambio de estado Niveles Educativo" };
            }
        }



        #endregion


        #region Documentos
        public List<DocumentosPorPersonaWs> GetDocumentos()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Documento.Where(c => c.EstadoDocumentos).Select(AutoMapper.Mapper.Map<DocumentosPorPersonaWs>).ToList();
            }
        }
        #endregion

        #region Profesiones

        public List<ListarProfesionWs> GetProfesionesByIdNivelEducativo(int idNivelEducativo)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                return contextRrhh.Profesiones.Where(x => x.Fk_IdNivelEducativo == idNivelEducativo && x.EstadoProfesiones).Select(AutoMapper.Mapper.Map<ListarProfesionWs>).ToList();
            }
        }

        #endregion
   


        #region CambiarEstatusCandidato
        public ResponseMessageWs CambiarEstatusCandidato(CambiarEstatusRecursoWs modelo)
        {
            try
            {
                using (var contextRrhh = new CoreRecursosHumanosEntities())
                {
                    var persona = contextRrhh.Personas.FirstOrDefault(c => c.Pk_IdPersonas == modelo.Fk_IdPersona);
                    persona.EstadoContrato = modelo.EstadoContrato;
                    persona.Fk_IdPuesto = modelo.Fk_IdPuesto;
                    persona.Fk_IdTipoPersona = modelo.Fk_IdTipoPersona;
                    persona.FechaContratacion = modelo.FechaInicio;
                    persona.CodigoEmpleado = modelo.CodigoEmpleado;

                    var sueldo = new HistoricoSueldoPorPersona
                    {
                        Fk_IdPersonas = modelo.Fk_IdPersona,
                        Fk_IdTipoPlanilla = modelo.Fk_IdTipoPlanilla,
                        Monto = modelo.Monto,
                        MontoPorHora = modelo.MontoPorHora,
                        CreadoPor = modelo.CreadoPor,
                        FechaCreacion = DateTime.Now,
                        ModificadoPor = modelo.ModificadoPor,
                        FechaModificacion = DateTime.Now,
                        EstadoHistoricoSueldoPorPesona = true,
                        FechaPlanilla = DateTime.Now,
                    };
                    persona.HistoricoSueldoPorPersona.Add(sueldo);

                    var turno = new HistoricoTurnoPorPersona
                    {
                        Fk_IdTurno = modelo.Fk_IdTurno,
                        Fk_IdPersona = modelo.Fk_IdPersona,
                        CreadoPor = modelo.CreadoPor,
                        FechaCreacion = DateTime.Now,
                        ModificadoPor = modelo.ModificadoPor,
                        FechaModificacion = DateTime.Now,
                        EstadoHistoricoTurnoPorPersona = true,
                    };
                    persona.HistoricoTurnoPorPersona.Add(turno);


                    var puesto = new HistoricoPuestoPorPersona
                    {
                        Fk_IdPersonas = modelo.Fk_IdPersona,
                        Fk_IdPuesto = modelo.Fk_IdPuesto,
                        FechaInicio = modelo.FechaInicio,
                        CreadoPor = modelo.CreadoPor,
                        FechaCreacion = DateTime.Now,
                        ModificadoPor = modelo.ModificadoPor,
                        FechaModificacion = DateTime.Now,
                        EstadoHistorialPuestoPorPersona = true,

                    };
                    persona.HistoricoPuestoPorPersona.Add(puesto);


                    var compania = new HistoricoEmpresaPorPersonas
                    {
                        Fk_IdPersonas = modelo.Fk_IdPersona,
                        Fk_IdCompañia = modelo.Fk_IdCompania,
                        CreadoPor = modelo.CreadoPor,
                        FechaCreacion = DateTime.Now,
                        ModificadoPor = modelo.ModificadoPor,
                        FechaModificacion = DateTime.Now,
                        EstadoHistoricoEmpresaPorPersonas = true,

                    };
                    persona.HistoricoEmpresaPorPersonas.Add(compania);


                    var contrato = new HistoricoContratoPorPersona
                    {
                        Fk_IdPersonas = modelo.Fk_IdPersona,
                        Fk_IdTipoContrato = modelo.Fk_IdTipoContrato,
                        CreadoPor = modelo.CreadoPor,
                        FechaCreacion = DateTime.Now,
                        ModificadoPor = modelo.ModificadoPor,
                        FechaModificacion = DateTime.Now,
                        EstadoHistoricoContratoPorPersona = true,
                        FechaInicio = modelo.FechaInicio,
                        FechaFinal = modelo.FechaSalida

                    };
                    persona.HistoricoContratoPorPersona.Add(contrato);

                    var ListaDeduccionesAutomaticas = contextRrhh.Deducciones.Where(z => z.EstadoDeduccion && z.AsignacionAutomaticaAEmpleado).ToList();
                    var ListaIngresoAutomaticas = contextRrhh.Ingresos.Where(z => z.EstadoIngreso && z.AsignacionAutomaticaAEmpleado).ToList();

                    ListaDeduccionesAutomaticas.ForEach(z =>
                    {
                        persona.DeduccionesPorPersona.Add(new DeduccionesPorPersona
                        {
                            Fk_IdDeduccion = z.Pk_IdDeducciones,
                            CreadoPor = modelo.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = modelo.CreadoPor,
                            FechaModificacion = DateTime.Now,
                            EstadoDeduccionesPorPersona = true
                        });
                    });

                    ListaIngresoAutomaticas.ForEach(z =>
                    {
                        persona.IngresosPorPersona.Add(new IngresosPorPersona
                        {
                            Fk_IdIngresos = z.Pk_IdIngresos,
                            CreadoPor = modelo.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = modelo.CreadoPor,
                            FechaModificacion = DateTime.Now,
                            EstadoIngresosPorPersona = true
                        });
                    });


                    var resultado = contextRrhh.SaveChanges() > 0;

                    return new ResponseMessageWs { Message = resultado ? "Se ha editado de manera exitosa." : "No se han detectado cambios.", Success = resultado, Title = "Editar Persona" };

                }


            }
            catch (Exception ex)
            {

                return new ResponseMessageWs { Message = ex.Message, Success = false, Title = "Editar Persona" };
            }
        }

        #endregion

        #region NivelEducativo
        public ResponseMessageWs EditarNivelEducativoById(NivelEducativoPorPersonaWs model)
        {
            try
            {
                using (var contextRrhh = new CoreRecursosHumanosEntities())
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return new ResponseMessageWs { Message = ex.Message, Success = false, Title = "Editar Persona" };
            }
        }
        #endregion
    }
}
