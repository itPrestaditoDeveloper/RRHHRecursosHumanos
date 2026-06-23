using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Planilla;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Web;

namespace BaseTemplate.Classes
{
    public class ArchivoElectronicoBAC
    {
        public int NumeroPlan { get; set; }
        public string Descripcion { get; set; }
        public string NombreArchivo { get; set; }
        public string ConfiguracionNumeroEnvio { get; set; }
        public int NumeroEnvio { get; set; }
        public int IdPlanilla { get; set; }
        public byte[] ArchivoCreado { get; set; }

        public bool DescagarArchivoElectronicoRespuesta(string nombreArchivo)
        {
            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    new SFTPConnection().RecibirArchivoRespuesta(memoryStream, nombreArchivo);
                    ArchivoCreado = memoryStream.ToArray();
                    NombreArchivo = "BANSTA-"+ nombreArchivo;
                    return true;
                }
            }
            catch
            {
                return false;
            }
               
            
        }


        public byte[] CrearArchivoElectronico(int IdPlanilla, bool EsPermanente)
        {
            using (var memoryStream = new MemoryStream())
            {
                using(TextWriter tw = new StreamWriter(memoryStream, Encoding.ASCII))
                {
                    var list = ObtenerListaParaCrearArchivoElectronico(IdPlanilla, EsPermanente);
                    var builder = new StringBuilder();
                    var LastItem = list.Last();
                    list.ForEach(x => {
                        builder.Append(ConcatenarRegistro(x));
                        if(!x.Equals(LastItem)) builder.AppendLine();                   
                    });
                    tw.Write(builder.ToString());
                    tw.Flush();
                    return memoryStream.ToArray();
                }
            };

        }

        public bool EnviarArchivoElectronico(int IdPlanilla, bool EsPermanente)
        {
           
            using (var memoryStream = new MemoryStream())
            {
                using (TextWriter tw = new StreamWriter(memoryStream, Encoding.ASCII))
                {
                    var list = ObtenerListaParaCrearArchivoElectronico(IdPlanilla, EsPermanente);
             
                    var builder = new StringBuilder();
                    var LastItem = list.Last();
                    list.ForEach(x => {
                        builder.Append(ConcatenarRegistro(x));
                        if (!x.Equals(LastItem)) builder.AppendLine();
                    });
                    tw.Write(builder.ToString());
                    tw.Flush();
                    ArchivoCreado = memoryStream.ToArray();
                    return new SFTPConnection().EnviarArchivo(memoryStream, NombreArchivo);
                }
            };

        }


        public List<ArchivoElectronicoModel> ObtenerListaParaCrearArchivoElectronico(int IdPlanilla, bool EsPermanente)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var list = new List<ArchivoElectronicoModel>();
                list.Add(CrearEncabezadoParaArchivoElectronico(IdPlanilla, EsPermanente));
                list.AddRange(ObtenerListaParaArchivoElectronico(list.First(), IdPlanilla, EsPermanente));
                return list;
            }
        }


        public List<ArchivoElectronicoModel> ObtenerListaParaArchivoElectronico(ArchivoElectronicoModel Encabezado, int IdPlanilla, bool EsPermanente)
        {
            var ListaFinal = new List<ArchivoElectronicoModel>();
            var cont = 1;
            foreach (var empleado in ObtenerListaDetallePlanilla(IdPlanilla, EsPermanente))
            {
                ListaFinal.Add(CrearRegistroEmpleadoParaArchivoElectronico(empleado, Encabezado, cont));
                cont++;
            }
            return ListaFinal;
        }

        public List<ListaDetallePlanillaParaArchivoElectronicoModel> ObtenerListaDetallePlanilla(int IdPlanilla, bool EsPermanente)
        {

            using (var context = new CoreRecursosHumanosEntities())
            {
                var planilla = context.Planilla.Find(IdPlanilla);
                var idBancoBac = ConfiguracionesManager.GetConfiguracionId("Banco_IdBAC");
                var listaDetallePlanilla = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla).Select(x => new ListaDetallePlanillaParaArchivoElectronicoModel
                {
                    TotalAPagar = x.TotalAPagar < 0 ? 0 : x.TotalAPagar,
                    NombreEmpleado = x.Personas.Nombre + " " + x.Personas.Apellido,
                    NumeroIdentidad = x.Personas.NumeroIdentidad,
                    NumeroCuenta = x.Personas.CuentaBancaria.FirstOrDefault(z => z.EstadoCuentaBancaria && z.IdBanco == idBancoBac)?.NumeroCuenta ?? "",
                    DescripcionPlanilla = planilla.Descripcion,
                    IdTipoContrato = x.Personas.HistoricoContratoPorPersona.FirstOrDefault(z => z.EstadoHistoricoContratoPorPersona).Fk_IdTipoContrato
                }).ToList();

                if (new UserConfigurationManager().ConAccesoContratoEspecial || planilla.Fk_IdTipoPlanilla == ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal")) { }
                else
                {
                    var idContratoPermanente = ConfiguracionesManager.GetConfiguracionId("TipoContrato_IdPermanente");
                    if (EsPermanente) listaDetallePlanilla = listaDetallePlanilla.Where(x => x.IdTipoContrato == idContratoPermanente).ToList();
                    else listaDetallePlanilla = listaDetallePlanilla.Where(x => x.IdTipoContrato != idContratoPermanente).ToList();
                }

                return listaDetallePlanilla;
            }
        }

        public ArchivoElectronicoModel CrearEncabezadoParaArchivoElectronico(int idPlanilla, bool EsPermanente)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var planilla = context.Planilla.Find(idPlanilla);
                NumeroPlan = ObtenerNumeroPlanSegunPlanilla(planilla.Fk_IdTipoPlanilla, EsPermanente);
                Descripcion = DateTime.Now.ToString("ddMMyyyyhhmmss");
                NombreArchivo= ValidarNombreArchivo( $"HN-COHONDUCAFE-04808-{NumeroPlan}-{Descripcion}.txt");
                ConfiguracionNumeroEnvio = ObtenerConfiguracionNumeroEnvioSegunPlanilla(planilla.Fk_IdTipoPlanilla, EsPermanente);
                NumeroEnvio = ObtenerNumeroEnvioSegunPlanilla(planilla.Fk_IdTipoPlanilla, EsPermanente);
                IdPlanilla = IdPlanilla;
                var ListaDetallePlanilla = ObtenerListaDetallePlanilla(idPlanilla, EsPermanente);
                var Fecha = DateTime.Now;

                var ArchivoElectronico = new ArchivoElectronicoModel();
                ArchivoElectronico.TipoRegistro = "B";
                ArchivoElectronico.NumeroPlan = NumeroPlan.ToString();
                ArchivoElectronico.NumeroEnvio = NumeroEnvio.ToString();
                ArchivoElectronico.NumeroReferencia = "";
                ArchivoElectronico.NumeroRegistro = "0";
                ArchivoElectronico.Anio = Fecha.Year.ToString("0000");
                ArchivoElectronico.Mes = Fecha.Month.ToString("00");
                ArchivoElectronico.Dia = Fecha.Day.ToString("00");
                ArchivoElectronico.Monto = ListaDetallePlanilla.Sum(x => x.TotalAPagar).ToString().Replace(".", "");
                ArchivoElectronico.TotalRegistro = ListaDetallePlanilla.Count().ToString();// "1";
                ArchivoElectronico.Concepto = "";
                ArchivoElectronico.CodigoError = "";
                ArchivoElectronico.NombreBeneficiario = "";
                ArchivoElectronico.NumeroCuenta = "";
                return ArchivoElectronico;

            }
        }

        public ArchivoElectronicoModel CrearRegistroEmpleadoParaArchivoElectronico(ListaDetallePlanillaParaArchivoElectronicoModel empleado, ArchivoElectronicoModel Encabezado, int cont)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var RegistroElectronico = new ArchivoElectronicoModel();
                RegistroElectronico.TipoRegistro = "T";
                RegistroElectronico.NumeroPlan = Encabezado.NumeroPlan;
                RegistroElectronico.NumeroEnvio = Encabezado.NumeroEnvio;
                RegistroElectronico.NumeroReferencia = empleado.NumeroIdentidad.Replace("-", "");
                RegistroElectronico.NumeroRegistro = cont.ToString();
                RegistroElectronico.Anio = Encabezado.Anio;
                RegistroElectronico.Mes = Encabezado.Mes;
                RegistroElectronico.Dia = Encabezado.Dia;
                RegistroElectronico.Monto = empleado.TotalAPagar.ToString().Replace(".", "");
                RegistroElectronico.TotalRegistro = "";
                RegistroElectronico.Concepto = empleado.DescripcionPlanilla;
                RegistroElectronico.CodigoError = "";
                RegistroElectronico.NombreBeneficiario = empleado.NombreEmpleado;
                RegistroElectronico.NumeroCuenta = empleado.NumeroCuenta;
                return RegistroElectronico;
            }
        }

        public string ConcatenarRegistro(ArchivoElectronicoModel model)
        {
            var line = model.TipoRegistro
                + model.NumeroPlan.PadLeft(4)
                + model.NumeroEnvio.PadLeft(5)
                + (model.NumeroReferencia.Length > 20 ? model.NumeroReferencia.Substring(0, 20).PadRight(20) : model.NumeroReferencia.PadRight(20))
                + model.NumeroRegistro.PadLeft(5)
                + model.Anio.PadRight(4)
                + model.Mes.PadRight(2)
                + model.Dia.PadRight(2)
                + model.Monto.PadLeft(13)
                + model.TotalRegistro.PadLeft(5)
                + (model.Concepto.Length > 30 ? model.Concepto.Substring(0, 30).PadRight(30) : model.Concepto.PadRight(30))
                + model.CodigoError.PadRight(1)
                + (model.NombreBeneficiario.Length > 30 ? model.NombreBeneficiario.Substring(0, 30).PadRight(30) : model.NombreBeneficiario.PadRight(30))
                + (model.NumeroCuenta.Length > 9 ? model.NumeroCuenta.Substring(0, 9).PadRight(9) : model.NumeroCuenta.PadRight(9));
            return line;

        }

        public int ObtenerNumeroPlanSegunPlanilla(int idTipoPlanilla, bool EsPermanente)
        {
            if (new UserConfigurationManager().ConAccesoContratoEspecial) return ConfiguracionesManager.GetConfiguracionId("CodigoPlan_ArchivoBac_PlanillaConfidencial");
            if (idTipoPlanilla == ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal")) return ConfiguracionesManager.GetConfiguracionId("CodigoPlan_ArchivoBac_PlanillaQuincenal");
            if (idTipoPlanilla == ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal") && EsPermanente) return ConfiguracionesManager.GetConfiguracionId("CodigoPlan_ArchivoBac_PlanillaSemanalPermanente");
            if (idTipoPlanilla == ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal") && !EsPermanente) return ConfiguracionesManager.GetConfiguracionId("CodigoPlan_ArchivoBac_PlanillaSemanalTemporal");

            return 0;
        }

        public int ObtenerNumeroEnvioSegunPlanilla(int idTipoPlanilla, bool EsPermanente)
        {
            if (new UserConfigurationManager().ConAccesoContratoEspecial) return ConfiguracionesManager.GetCorrelativo("NumeroEnvio_ArchivoBAC_PlanillaConfidencial");
            if (idTipoPlanilla == ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal")) return ConfiguracionesManager.GetCorrelativo("NumeroEnvio_ArchivoBAC_PlanillaQuincenal");
            if (idTipoPlanilla == ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal") && EsPermanente) return ConfiguracionesManager.GetCorrelativo("NumeroEnvio_ArchivoBAC_PlanillaSemanalPermanente");
            if (idTipoPlanilla == ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal") && !EsPermanente) return ConfiguracionesManager.GetCorrelativo("NumeroEnvio_ArchivoBAC_PlanillaSemanalTemporal");
            return 0;
        }

        public string ObtenerConfiguracionNumeroEnvioSegunPlanilla(int idTipoPlanilla, bool EsPermanente)
        {
            if (new UserConfigurationManager().ConAccesoContratoEspecial) return "NumeroEnvio_ArchivoBAC_PlanillaConfidencial";
            if (idTipoPlanilla == ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal")) return "NumeroEnvio_ArchivoBAC_PlanillaQuincenal";
            if (idTipoPlanilla == ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal") && EsPermanente) return "NumeroEnvio_ArchivoBAC_PlanillaSemanalPermanente";
            if (idTipoPlanilla == ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal") && !EsPermanente) return "NumeroEnvio_ArchivoBAC_PlanillaSemanalTemporal";
            return "";
        }

        private String ValidarNombreArchivo(string cadena)
        {
            var CaracteresErroneos = Path.GetInvalidFileNameChars().ToList();
            CaracteresErroneos.ForEach(x => { cadena = cadena.Replace(x, '_'); });
            return cadena;
        }



    }
}