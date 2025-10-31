using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Gepeto9.Controllers
{
    public class DolaresCotizacionesController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public DolaresCotizacionesController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region DolaresCotizaciones
        [HttpGet]
        [Autorizacion(Page = "Cotizaciones")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Cotizaciones");
            var dolarcot = DolaresCotizacionesAdmin.GetUltimo();
            if (dolarcot != null)
                ViewBag.UltimoRegistro = dolarcot.DolCot_Id;
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = DolaresCotizacionesAdmin.GetListJson();

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public ActionResult DolaresCotizaciones(DolaresCotizaciones model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;
                DolaresCotizacionesAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = model.DolCot_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public ActionResult DolaresCotizaciones_CrearAutomaticamente(DolaresCotizaciones model)
        {
            try
            {
                DolaresCotizacionesAdmin.CrearAutomaticamente(model);

                return Json(new { success = true, cotizacion = model.DolCot_CotizacionCompra });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Cotizaciones")]
        [HttpPost]
        public JsonResult DolaresCotizacionesDelete(int id)
        {
            try
            {
                DolaresCotizacionesAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        //[HttpGet]
        //[Autorizacion(Page = "DolaresCotizaciones")]
        //public JsonResult MovimientosGrilla(int id)
        //{
        //    try
        //    {
        //        var lista = CuentasBancariasMovimientosAdmin.GetListByDolCotJson(id);

        //        return Json(lista);

        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, msg = ex.Message });
        //    }
        //}

        //public ActionResult UploadArchivoDolarCotizacion(int id)
        //{
        //    try
        //    {
        //        var bannerImage = Request.Files[0] as HttpPostedFileBase;
        //        if (bannerImage != null && bannerImage.ContentLength > 0)
        //        {
        //            var dolarCotizacion = DolaresCotizacionesAdmin.Get(id);

        //            if (!Directory.Exists(Server.MapPath("~/Uploads/DolaresCotizaciones/"))) //If not exists directory add
        //                Directory.CreateDirectory(Server.MapPath("~/Uploads/DolaresCotizaciones/"));

        //            if (!String.IsNullOrEmpty(dolarCotizacion.DolCot_Adjunto) && System.IO.File.Exists(Server.MapPath("~/Uploads/DolaresCotizaciones/" + dolarCotizacion.DolCot_Adjunto)))
        //            {
        //                System.IO.File.Delete(Server.MapPath("~/Uploads/DolaresCotizaciones/" + dolarCotizacion.DolCot_Adjunto));
        //            }

        //            var fileName = Path.GetFileName(bannerImage.FileName);
        //            fileName = Regex.Replace(fileName, @"\s|\$|\#\%", "");
        //            var path = Server.MapPath("~/Uploads/DolaresCotizaciones/" + dolarCotizacion.DolCot_Id + " " + bannerImage.FileName);
        //            bannerImage.SaveAs(path);

        //            dolarCotizacion.DolCot_Adjunto = dolarCotizacion.DolCot_Id + " " + bannerImage.FileName;
        //            dolarCotizacion.AudFecha = DateTime.Now;
        //            DolaresCotizacionesAdmin.InsertOrUpdate(dolarCotizacion);

        //            return Json(new { success = true, msg = "" });
        //        }
        //        return Json(new { success = true, msg = "" });
        //    }
        //    catch (Exception ex)
        //    {
        //        var mensajeError = Catcher.CatchearDesdeController(ex, "");
        //        return Json(new { success = false, msg = mensajeError });
        //    }
        //}

        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult GetDolarByFechaHastaPeriodo(DateTime fecha)
        {
            try
            {
                var modelo = DolaresCotizacionesAdmin.GetDolarByFechaHastaPeriodo(fecha);
                if (modelo != null)
                {
                    return Json(new { success = true, msg = "" });
                }
                return Json(new { success = false, msg = "No hay cotización cargada para el día " + fecha.ToString("dd/MM/yyyy") });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult GetDolarByFechaExacta(DateTime fecha)
        {
            try
            {
                var modelo = DolaresCotizacionesAdmin.GetDolarByFechaExacta(fecha);
                var dias = 0;
                if (modelo != null)
                {
                    var fecha2 = modelo.DolCot_Fecha;
                    dias = (fecha - fecha2).Days;
                }
                return Json(new
                {
                    success = modelo != null,
                    msg = modelo != null ? modelo.DolCot_Fecha.ToString("dd/MM/yyyy") : "",
                    cotizacion = modelo != null ? modelo.DolCot_CotizacionCompra : 0,
                    cotizacionAux = modelo != null ? modelo.DolCot_CotizacionCompra.ToString("N", CultureInfo.CreateSpecificCulture("en-US")) : "",
                    cotizacionVenta = modelo != null ? modelo.DolCot_CotizacionVenta.ToString("N", CultureInfo.CreateSpecificCulture("en-US")) : "",
                    dias = dias,
                    id = modelo != null ? modelo.DolCot_Id : (int?)null,
                });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult GetDolarByFechaExactayMoneda(DateTime fecha, int clasMonedaId)
        {
            try
            {
                var modelo = DolaresCotizacionesAdmin.GetDolarByFechaExactaYMoneda(fecha, clasMonedaId);
                return Json(new
                {
                    success = true,
                    msg = "",
                    id = modelo != null ? modelo.DolCot_Id : 0,
                    cotizacionAux = modelo != null ? modelo.DolCot_CotizacionCompra.ToString("N", CultureInfo.CreateSpecificCulture("en-US")) : "",
                });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult GetDolarByMoneda_UltimaFecha(int clasMonedaId)
        {
            try
            {
                var modelo = DolaresCotizacionesAdmin.GetDolarByMoneda_UltimaFecha(clasMonedaId);
                return Json(new
                {
                    success = true,
                    msg = "",
                    fecha = modelo != null ? modelo.DolCot_Fecha.ToString("dd/MM/yyyy") : "",
                    id = modelo != null ? modelo.DolCot_Id : 0,
                    cotizacionAux = modelo != null ? modelo.DolCot_CotizacionCompra.ToString("N", CultureInfo.CreateSpecificCulture("en-US")) : "",
                });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        /// <summary>
        /// Busca la cotizacion de dolar cargada en la base de datos segun la fecha. Si no existe, obtiene la cotizacion desde el webservice afip
        /// </summary>
        /// <param name="fecha"></param>
        /// <returns></returns>
        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult GetDolarByFechaExacta_CargadaOAFIP(DateTime fecha)
        {
            try
            {
                var modelo = DolaresCotizacionesAdmin.GetDolarByFechaExacta(fecha);

                var crearaCotizacion = false;
                double cotizacionValor = 0;

                if (modelo == null)
                {
                    crearaCotizacion = true;
                    var fechaAnterior = fecha.AddDays(-1);
                    cotizacionValor = Math.Round(DolaresCotizacionesAdmin.GetCotizacionFromFacturacion(fechaAnterior), 2);
                }
                else
                {
                    cotizacionValor = decimal.ToDouble(modelo.DolCot_CotizacionCompra);
                }

                return Json(new
                {
                    success = true,
                    msg = "",
                    cotizacionValor,
                    crearaCotizacion
                });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult GetDolarByFechaExacta_ParaFacturar(DateTime fechaFactura)
        {
            try
            {
                fechaFactura = fechaFactura.AddDays(-1);
                var modelo = DolaresCotizacionesAdmin.GetDolarByFechaExacta(fechaFactura);

                var crearaCotizacion = false;
                double cotizacionValor = 0;

                if (modelo == null)
                {
                    crearaCotizacion = true;
                    cotizacionValor = Math.Round(DolaresCotizacionesAdmin.GetCotizacionFromFacturacion(fechaFactura), 2);
                }
                else
                {
                    cotizacionValor = decimal.ToDouble(modelo.DolCot_CotizacionCompra);
                }

                return Json(new
                {
                    success = modelo != null,
                    msg = "",
                    cotizacionValor,
                    crearaCotizacion,
                    id = modelo != null ? modelo.DolCot_Id : (int?)null,
                });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult GetDolarByFecha(DateTime fecha)
        {
            try
            {
                var modelo = DolaresCotizacionesAdmin.GetDolarByFecha(fecha);
                var dias = 0;
                if (modelo != null)
                {
                    var fecha2 = modelo.DolCot_Fecha;
                    dias = (fecha - fecha2).Days;
                }
                return Json(new
                {
                    success = modelo != null,
                    msg = modelo != null ? modelo.DolCot_Fecha.ToString("dd/MM/yyyy") : "",
                    cotizacion = modelo != null ? modelo.DolCot_CotizacionCompra : 0,
                    cotizacionAux = modelo != null ? modelo.DolCot_CotizacionCompra.ToString("N", CultureInfo.CreateSpecificCulture("en-US")) : "",
                    cotizacionVenta = modelo != null ? modelo.DolCot_CotizacionVenta.ToString("N", CultureInfo.CreateSpecificCulture("en-US")) : "",
                    dias = dias,
                    id = modelo != null ? modelo.DolCot_Id : (int?)null,
                });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult GetDolarByFechaExactaODiaAnterior(DateTime fecha)
        {
            try
            {
                var dolarCotizacion = DolaresCotizacionesAdmin.GetDolarByFechaExacta(fecha);
                var fechaExacta = true;
                // Si no se encontro la cotizacion para la fecha solicitada, busco la cotizacion anterior
                if (dolarCotizacion == null)
                {
                    dolarCotizacion = DolaresCotizacionesAdmin.GetDolarByFecha(fecha);
                    fechaExacta = false;
                }
                return Json(new
                {
                    success = true,
                    msg = "",
                    cotizacion = dolarCotizacion != null ? dolarCotizacion.DolCot_CotizacionCompra : 0,
                    cotizacionAux = dolarCotizacion != null ? dolarCotizacion.DolCot_CotizacionCompra.ToString("N", CultureInfo.CreateSpecificCulture("en-US")) : "",
                    cotizacionVenta = dolarCotizacion != null ? dolarCotizacion.DolCot_CotizacionVenta.ToString("N", CultureInfo.CreateSpecificCulture("en-US")) : "",
                    id = dolarCotizacion != null ? dolarCotizacion.DolCot_Id : (int?)null,
                    fechaExacta = fechaExacta,
                    fechaCotizacionAnterior = fechaExacta ? "" : dolarCotizacion.DolCot_Fecha.ToString("dd/MM/yyyy")
                });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        //este metodo lo utiliza gastos bancarios
        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult GetDolarByFechaGastosBancarios(DateTime fecha)
        {
            try
            {
                var modelo = DolaresCotizacionesAdmin.GetDolarByFecha(fecha);
                var dias = 0;
                if (modelo != null)
                {
                    var fecha2 = modelo.DolCot_Fecha;
                    dias = (fecha - fecha2).Days;
                }
                return Json(new
                {
                    dolCot_Id = modelo != null ? modelo.DolCot_Id : 0,
                    success = modelo != null ? true : false,
                    msg = modelo != null ? modelo.DolCot_Fecha.ToString("dd/MM/yyyy") : "",
                    cotizacion = modelo != null ? modelo.DolCot_CotizacionCompra : 0,
                    cotizacionAux = modelo != null ? modelo.DolCot_CotizacionVenta.ToString("N", CultureInfo.CreateSpecificCulture("en-US")) : "",
                    cotizacionVenta = modelo != null ? modelo.DolCot_CotizacionVenta : 0,
                    dias = dias,
                });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cotizaciones")]
        public JsonResult GetCotizacionDolarByFechaAFIP(DateTime fecha)
        {
            try
            {
                var cotizacion = Math.Round(DolaresCotizacionesAdmin.GetCotizacionFromFacturacion(fecha), 2);

                return Json(new
                {
                    success = true,
                    msg = "",
                    cotizacion = cotizacion
                });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion
    }
}
