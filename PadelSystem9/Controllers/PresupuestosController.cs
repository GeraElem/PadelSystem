using BusinessLogic;
using DataAccess;
using DataAccess.Repositories.DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Gepeto9.Controllers
{
    public class PresupuestosController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public PresupuestosController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Presupuestos

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Presupuestos");

            // Obtengo el ultimo numero del año actual
            //ViewBag.NumeroParaAñoActual = PresupuestosAdmin.GetNumeroParaAnio(DateTime.Now.Year);

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult BuscadorGrilla(int clasEstadoId)
        {
            try
            {
                var lista = PresupuestosAdmin.GetListByEstadoJson(clasEstadoId);

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Index(int id)
        {
            getPermisoUsuario("Presupuestos", id);

            var objeto = PresupuestosAdmin.Get(id);

            ViewBag.ExistenRegistrosTotales = false;

            if (objeto != null)
            {
                ViewBag.HayModificacionesPosteriores = false;

                #region Informar Modificacion Posterior

                if (objeto.PresupuestosTotales.Any())
                {
                    // Tomo el ultimo Total cargado
                    var ultimoTotal = objeto.PresupuestosTotales.OrderByDescending(x => x.PresTot_Fecha).FirstOrDefault();

                    // Si hay algun Item que se haya editado o cargado posterior a la fecha del ultimo total, lo informo en la vista
                    if (objeto.PresupuestosItems.Any(x => x.AudFecha > ultimoTotal.PresTot_Fecha))
                        ViewBag.HayModificacionesPosteriores = true;
                    // Si hay algun ItemMaterial que se haya editado o cargado posterior a la fecha del ultimo total, lo informo en la vista
                    else if (objeto.PresupuestosItems.Any(x => x.PresupuestosItemsMateriales.Any(y => y.AudFecha > ultimoTotal.PresTot_Fecha)))
                        ViewBag.HayModificacionesPosteriores = true;
                }

                #endregion Informar Modificacion Posterior

                var totales = PresupuestosTotalesAdmin.GetListByPresupuesto(id);

                ViewBag.ExistenRegistrosTotales = totales.Any();

                return View(objeto);
            }
            else
                return View();
        }

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Presupuestos(int? id)
        {
            getPermisoUsuario("Presupuestos", id);
            if (id != null)
            {
                var P = PresupuestosAdmin.Get((int)id);
                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Presupuestos(Presupuestos model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                PresupuestosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "", presupuestoId = model.Pres_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Materiales")]
        [HttpPost]
        public JsonResult PresupuestosDelete(int id)
        {
            try
            {
                PresupuestosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public ActionResult ObtenerNumeroParaAnio(int anio)
        {
            try
            {
                var numero = PresupuestosAdmin.GetNumeroParaAnio(anio);

                return Json(new { success = true, msg = "", numero});
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Presupuestos

        #region Items

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Items(int id)
        {
            getPermisoUsuario("Presupuestos", id);

           var lista = PresupuestosItemsAdmin.GetListByPresupuesto(id);

            ViewBag.ProximoRenglonAGuardar = lista.Any()
                ? lista.LastOrDefault().PresItem_Renglon + 1
                : 1;

            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Items(PresupuestosItems model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");
                PresupuestosItemsAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult ItemsGrilla(int id)
        {
            try
            {
                var list = PresupuestosItemsAdmin.GetListByPresupuestoJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Presupuestos")]
        public ActionResult ItemsDuplicar(int id)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                PresupuestosItemsAdmin.Duplicar(id, usuarioId);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Presupuestos")]
        [HttpPost]
        public JsonResult ItemsDelete(int id)
        {
            try
            {
                PresupuestosItemsAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Items

        #region Items Materiales

        [HttpPost]
        [Autorizacion(Page = "Presupuestos")]
        public ActionResult PresupuestosItemsMateriales_ConCantos(PresupuestosItemsMateriales model, List<PresupuestosItemsMateriales> listaItemsCantos)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");

                if (listaItemsCantos != null)
                    foreach (var item in listaItemsCantos)
                    {
                        item.AudUser = model.AudUser;
                    }

                PresupuestosItemsMaterialesAdmin.InsertConCantos(model, listaItemsCantos);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult PresupuestosItemsMaterialesFabricadoGrilla(int id)
        {
            try
            {
                var listFabricado = PresupuestosItemsMaterialesAdmin.GetListByPresupuestoMaterialFabricadoJson(id);

                var listNoFabricado = PresupuestosItemsMaterialesAdmin.GetListByPresupuestoMaterialNoFabricadoJson(id);

                return Json(new
                {
                    success = true,
                    listFabricado,
                    listNoFabricado,
                });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Materiales")]
        [HttpPost]
        public JsonResult PresupuestosItemsMaterialesDelete(int id)
        {
            try
            {
                PresupuestosItemsMaterialesAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Materiales")]
        [HttpPost]
        public JsonResult PresupuestosItemsMaterialesDelete_Lista(List<int> ids)
        {
            try
            {
                PresupuestosItemsMaterialesAdmin.Delete_Lista(ids);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Items Materiales

        #region Costos

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Costos(int id)
        {
            getPermisoUsuario("Presupuestos", id);

            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult CostosGrilla(int id)
        {
            try
            {
                //var listFabricado = PresupuestosItemsMaterialesAdmin.GetListByPresupuestoMaterialFabricadoJson_SolapaCostos(id);

                //var listNoFabricado = PresupuestosItemsMaterialesAdmin.GetListByPresupuestoMaterialNoFabricadoJson_SolapaCostos(id);

                var listFabricado = PresupuestosItemsMaterialesCostosAdmin.GetListByPresupuestoMaterialFabricadoJson(id);

                var listNoFabricado = PresupuestosItemsMaterialesCostosAdmin.GetListByPresupuestoMaterialNoFabricadoJson(id);

                return Json(new
                {
                    success = true,
                    listFabricado,
                    listNoFabricado,
                });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Costos

        #region Totales

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Totales(int id)
        {
            getPermisoUsuario("Presupuestos", id);

            var listFabricado = PresupuestosItemsMaterialesAdmin.GetListByPresupuestoMaterialFabricado_SolapaCostos(id);

            var listNoFabricado = PresupuestosItemsMaterialesAdmin.GetListByPresupuestoMaterialNoFabricado_SolapaCostos(id);

            ViewBag.TotalCalculadoFabricado = listFabricado.Sum(x => x.PresupuestosItemsMaterialesCostos.Sum(y => y.PresItemMatCos_CostoTotal)).ToString("N2", CultureInfo.CreateSpecificCulture("en-US"));

            ViewBag.TotalCalculadoNoFabricado = listNoFabricado.Sum(x => x.PresupuestosItemsMaterialesCostos.Sum(y => y.PresItemMatCos_CostoTotal)).ToString("N2", CultureInfo.CreateSpecificCulture("en-US"));

            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult TotalesGrilla(int id)
        {
            try
            {
                var list = PresupuestosTotalesAdmin.GetListByPresupuestoJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Totales(PresupuestosTotales model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");
                PresupuestosTotalesAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Totales

        #region Estados

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Estados(int id)
        {
            getPermisoUsuario("Presupuestos", id);

            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult EstadosGrilla(int id)
        {
            try
            {
                var list = PresupuestosEstadosAdmin.GetListByPresupuestoJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Estados

        #region Adjuntos

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Adjuntos(int id)
        {
            getPermisoUsuario("Presupuestos", id);

            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult AdjuntosGrilla(int id)
        {
            try
            {
                var list = PresupuestosAdjuntosAdmin.GetListByPresupuestoJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Adjuntos(PresupuestosAdjuntos model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");
                PresupuestosAdjuntosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "", id = model.PresAdj_Id });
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
                    var doc = PresupuestosAdjuntosAdmin.Get(id);

                    var uploadsDir = Path.Combine(env.WebRootPath, "Uploads", "PresupuestosAdjuntos");
                    if (!Directory.Exists(uploadsDir))
                        Directory.CreateDirectory(uploadsDir);

                    // Borra el archivo anterior si existe
                    var archivoAnteriorPath = Path.Combine(env.WebRootPath, "Uploads", "PresupuestosAdjuntos", doc.PresAdj_Adjunto ?? "");
                    if (!string.IsNullOrEmpty(doc.PresAdj_Adjunto) && System.IO.File.Exists(archivoAnteriorPath))
                    {
                        System.IO.File.Delete(archivoAnteriorPath);
                    }

                    var fileName = Path.GetFileName(archivo.FileName);
                    fileName = Regex.Replace(fileName, @"\s|\$|\#\%", "");
                    var newFileName = $"{doc.PresAdj_Id} {fileName}";

                    var savePath = Path.Combine(uploadsDir, newFileName);
                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        archivo.CopyTo(stream);
                    }

                    doc.PresAdj_Adjunto = newFileName;
                    PresupuestosAdjuntosAdmin.UpdateArchivos(doc);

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

        [Autorizacion(Page = "Cotizaciones")]
        [HttpPost]
        public JsonResult AdjuntosDelete(int id)
        {
            try
            {
                PresupuestosAdjuntosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Adjuntos

        #region Textos

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult Textos(int id)
        {
            getPermisoUsuario("Presupuestos", id);

            var lista = PresupuestosTextosAdmin.GetListByPresupuesto(id);

            if (lista.Any(x => x.PresTexto_Permanente == true))
                ViewBag.PermitePasarPermanente = false;
            else
                ViewBag.PermitePasarPermanente = true;

            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult TextosGrilla(int id)
        {
            try
            {
                var lista = PresupuestosTextosAdmin.GetListByPresupuestoJson(id);

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult BuscadorTextos()
        {
            getPermisoUsuario("Presupuestos");

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult BuscadorTextosGrilla()
        {
            try
            {
                var lista = PresupuestosTextosAdmin.GetListSinPresupuestoJson();

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Presupuestos")]
        public ActionResult BuscadorTextos(PresupuestosTextos model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                PresupuestosTextosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = ""});
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Presupuestos")]
        [HttpPost]
        public JsonResult TextosDelete(int id)
        {
            try
            {
                PresupuestosTextosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Presupuestos")]
        [HttpPost]
        public JsonResult TextosPasarAPermanente(int id)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                PresupuestosTextosAdmin.PasarAPermanentes(id, usuarioId);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Textos

        #region PlanesPagos

        [Autorizacion(Page = "Presupuestos")]
        public ActionResult _PlanesPagos(int id)
        {
            getPermisoUsuario("Presupuestos", id);

            var lista = PlanesPagosAdmin.GetListByPresupuesto(id);

            var nroCuota = 1;

            if (lista.Any())
                nroCuota = lista.OrderByDescending(x => x.PlanPago_CuotaNro).FirstOrDefault().PlanPago_CuotaNro + 1;

            ViewBag.ProximaCuota = nroCuota;

            string[] joins = {
                "PresupuestosTotales",
            };
            var objeto = PresupuestosAdmin.GetPersonalizado(id, joins);

            if (objeto.PresupuestosTotales.Any())
                ViewBag.TotalFinal = objeto.PresupuestosTotales
                    .OrderByDescending(x => x.PresTot_Fecha)
                    .FirstOrDefault().PresTot_VentaFinal.ToString("N2", CultureInfo.CreateSpecificCulture("en-US"));
            else
                ViewBag.TotalFinal = (0).ToString("N2", CultureInfo.CreateSpecificCulture("en-US"));

            ViewBag.FechaPresupuesto = objeto.Pres_FechaPresupuesto.ToString("dd/MM/yyyy");

            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult PlanesPagosGrilla(int id)
        {
            try
            {
                var lista = PlanesPagosAdmin.GetListByPresupuestoJson(id);

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Presupuestos")]
        public ActionResult PlanesPagos(PlanesPagos model, int repite)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                PlanesPagosAdmin.InsertOrUpdate(model, repite);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Presupuestos")]
        [HttpPost]
        public JsonResult PlanesPagosDelete(int id)
        {
            try
            {
                PlanesPagosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Presupuestos")]
        [HttpPost]
        public JsonResult PlanesPagosDeleteTodas(int id)
        {
            try
            {
                PlanesPagosAdmin.DeleteTodas(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion PlanesPagos
    }
}
