using BusinessLogic;
using DataAccess;
using DataAccess.Repositories;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Gepeto9.Controllers
{
    public class VentasController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public VentasController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        [Autorizacion(Page = "Ventas")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Ventas");

            return View();
        }

        [HttpPost]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult BuscadorGrilla(DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                var lista = VentasAdmin.GetListJson(fechaDesde, fechaHasta);

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #region Factura Manual

        [Autorizacion(Page = "Ventas")]
        public ActionResult FacturaManual(int? id)
        {
            getPermisoUsuario("Ventas");

            if (id != null)
            {
                string[] joins = {
                    "Clasificadores",
                    "Clientes",
                    "Ventas1",
                    "VentasFormasPagos.TarjetasCuotas",
                };
                var model = VentasAdmin.GetPersonalizado(id.Value, joins);

                var formulario = PuntosVentasAdmin.Get(model.ForPunVen_Punto);

                if (formulario != null)
                {
                    ViewBag.EsAFIP = formulario.PtoVta_AFIP;
                    ViewBag.FormId = formulario.PtoVta_Id;
                }
                else
                {
                    ViewBag.EsAFIP = false;
                }



                ViewBag.SaldoPagado = 0.00;

                return View(model);
            }

            ViewBag.EsAFIP = false;

            return View();
        }

        [HttpPost]
        [Autorizacion(Page = "Ventas")]
        public JsonResult FacturaManual(Ventas model, List<VentasDetalles> detalles, List<VentasFormasPagos> pagos)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");

                Ventas venta = VentasAdmin.InsertOrUpdateFacturaManual(model, detalles, pagos);

                return Json(new { success = true, msg = model.Ven_Id, obs = "", tieneMail = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        //public JsonResult GetFacturasManuales(int cliId)
        //{
        //    try
        //    {
        //        var list = VentasAdmin.GetListFacturasManualesByProveedor(cliId);

        //        var facturasManuales = list.Select(per =>
        //            new
        //            {
        //                id = per.Ven_Id,
        //                text = per.Ven_Fec.ToString("dd/MM/yyyy") + " - " + per.ReciboCompleto + " - " + per.Ven_TotalPesos.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
        //                importe = per.Ven_TotalPesos.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
        //            }).ToList();

        //        return Json(facturasManuales);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, msg = ex.Message });
        //    }
        //}

        [HttpGet]
        [Autorizacion(Page = "Ventas")]
        public JsonResult FacturaManualGrilla(int id)
        {
            try
            {
                var lista = VentasDetallesAdmin.GetListByVenJsonFacturaManual(id);

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        //[Autorizacion(Page = "Ventas")]
        //public ActionResult FacturaManualNotasCredito(int venId)
        //{
        //    getPermisoUsuario("Ventas");

        //    var model = VentasAdmin.Get(venId);
        //    if (model.Ventas1.Count > 0)
        //    {
        //        ViewBag.ImporteCobrado = 0;// model.Ventas.Sum(i => i.VentasFormasPagos.Sum(x => x.Tar_Id != null ? 100 * x.VenForPag_Imp / (100 + x.Tarjetas.TarjetasCuotas.FirstOrDefault(m=>m.TarCuo_Cant == x.VenForPag_Cant).TarCuo_Interes) : x.VenForPag_Imp));
        //    }
        //    else
        //    {
        //        ViewBag.ImporteCobrado = 0;
        //    }

        //    ViewBag.Saldo = (model.Ven_Total - model.Ventas1.Sum(x => x.Ven_Total)).ToString("N", CultureInfo.CreateSpecificCulture("en-US"));

        //    return View(model);
        //}

        //[HttpGet]
        //[Autorizacion(Page = "Ventas")]
        //public JsonResult FacturaManualNotasCreditoGrilla(int venId)
        //{
        //    try
        //    {
        //        object lista = VentasDetallesAdmin.GetList_FacturaManualNotaCreditoByVenJson(venId);

        //        var jsonResult = Json(lista);
        //        jsonResult.MaxJsonLength = int.MaxValue;
        //        return jsonResult;

        //    }
        //    catch (Exception ex)
        //    {
        //        var mensajeError = Catcher.CatchearDesdeController(ex, "");
        //        return Json(new { success = false, msg = mensajeError });
        //    }
        //}

        //[HttpPost]
        //[Autorizacion(Page = "Ventas")]
        //public JsonResult FacturaManualNotasCredito(int ventaId, List<VentasDetalles> detalles, string p)
        //{
        //    try
        //    {
        //        VentasAdmin.InsertNotasCredito_FacturaManual(ventaId, detalles, p);

        //        return Json(new { success = true, msg = "" });
        //    }
        //    catch (Exception ex)
        //    {
        //        var mensajeError = Catcher.CatchearDesdeController(ex, "");
        //        return Json(new { success = false, msg = mensajeError });
        //    }
        //}

        #endregion Factura Manual

        #region Formas de Pago

        [Autorizacion(Page = "Ventas")]
        public ActionResult _FormasPago(int? id)
        {
            getPermisoUsuario("Ventas");

            ViewBag.Id = id;

            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Ventas")]
        public ActionResult _FormasPago(VentasFormasPagos model,
            ChequesRecibidos chequeNuevo,
            int? cuentaBancariaId,
            string nroComprobante)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");

                VentasFormasPagosAdmin.InsertOrUpdate(model, chequeNuevo, cuentaBancariaId, nroComprobante, null);

                return Json(new { success = true, msg = model.VenForPag_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Ventas")]
        public ActionResult _FormasPagoDelete(int id)
        {
            try
            {
                var observacion = VentasFormasPagosAdmin.Delete(id);

                return Json(new { success = true, msg = observacion });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Formas de Pago

        #region Formas de Pago Cargada

        [Autorizacion(Page = "Ventas")]
        public ActionResult _FormasPagoCargada(int id)
        {
            getPermisoUsuario("Ventas");
            var clasificadorPesos = ClasificadoresRepository.Get("PES", "Monedas Tipos");
            var clasificadorCobroAnticipado = ClasificadoresRepository.Get("CANT", "Formas de Pago");
            string[] joins = {
                "Clasificadores",
                "Ventas1",
                "VentasFormasPagos.TarjetasCuotas",
            };

            var venta = VentasAdmin.GetPersonalizado(id, joins);

            ViewBag.Moneda = venta.Clasificadores.Clas_Desc;
            ViewBag.Formulario = venta.ForPunVen_Nom;
            ViewBag.EsFactura = venta.ForPunVen_Nom.Contains("FACTURA");
            //ViewBag.ComprobanteObligatorio = System.Configuration.ConfigurationManager.AppSettings["FormasPagos_ComprobanteObligatorio"] == "S" ? true : false;
            ViewBag.ComprobanteObligatorio = false;
            ViewBag.Importe = venta.Ven_Total;
            ViewBag.TipoMoneda = clasificadorPesos.Clas_Desc;
            ViewBag.CobroAnticipadoId = 0;

            ViewBag.EsAdmin = _JWT.GetValorToken("SegRolId") == 1;
            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Ventas")]
        public JsonResult _FormasPagoGrilla(int id)
        {
            try
            {
                var list = VentasFormasPagosAdmin.GetListByVenJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Formas de Pago Cargada

        #region Ver Facturas

        //[HttpPost]
        //[Autorizacion(Page = "Ventas")]
        //public ActionResult _ReciboXDelete(int id)
        //{
        //    try
        //    {
        //        VentasAdmin.Delete(id);

        //        return Json(new { success = true, msg = "" });
        //    }
        //    catch (Exception ex)
        //    {
        //        var mensajeError = Catcher.CatchearDesdeController(ex, "");
        //        return Json(new { success = false, msg = mensajeError });
        //    }
        //}

        //[HttpPost]
        //[Autorizacion(Page = "Ventas")]
        //public JsonResult VentasDetallesEditarDescripcion(List<VentasDetalles> detalles, int venId, string observacionFactura)
        //{
        //    try
        //    {
        //        VentasDetallesAdmin.VentasDetallesActualizarDescipcion(detalles, venId, observacionFactura);

        //        return Json(new { success = true, msg = "" });
        //    }
        //    catch (Exception ex)
        //    {
        //        var mensajeError = Catcher.CatchearDesdeController(ex, "");
        //        return Json(new { success = false, msg = mensajeError });
        //    }
        //}

        #endregion Ver Facturas

        public JsonResult GetNotasCreditoCompensar(int id)
        {
            try
            {
                return Json(VentasAdmin.GetNotasCreditoCompensarJson(id));
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        public IActionResult UploadArchivo_Adjunto(int id, IFormFile archivo, [FromServices] IWebHostEnvironment env)
        {
            try
            {
                if (archivo != null && archivo.Length > 0)
                {
                    var doc = VentasAdmin.GetPersonalizado(id, []);

                    var uploadsDir = Path.Combine(env.WebRootPath, "Uploads", "Ventas");
                    if (!Directory.Exists(uploadsDir))
                        Directory.CreateDirectory(uploadsDir);

                    // Borra el archivo anterior si existe
                    var archivoAnteriorPath = Path.Combine(env.WebRootPath, "Uploads", "Ventas", doc.Ven_Adjunto ?? "");
                    if (!string.IsNullOrEmpty(doc.Ven_Adjunto) && System.IO.File.Exists(archivoAnteriorPath))
                    {
                        System.IO.File.Delete(archivoAnteriorPath);
                    }

                    var fileName = Path.GetFileName(archivo.FileName);
                    fileName = Regex.Replace(fileName, @"\s|\$|\#\%", "");
                    var newFileName = $"{doc.Ven_Id} {fileName}";

                    var savePath = Path.Combine(uploadsDir, newFileName);
                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        archivo.CopyTo(stream);
                    }

                    doc.Ven_Adjunto = newFileName;
                    VentasAdmin.UpdateVentasArchivos(doc);

                    return Json(new { success = true, msg = "" });
                }

                return Json(new { success = false, msg = "Archivo vacío" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }
    }
}
