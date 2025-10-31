using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BusinessLogic;

namespace Gepeto9.Controllers
{
    public class MonederoController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public MonederoController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        public JsonResult GetMonederosAutorizadoTipoMoneda(int tipoMoneda)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                return Json(MonederosAdmin.GetMonederosAutorizadosTipoMonedaJson(usuarioId, tipoMoneda));
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #region Monederos

        [Autorizacion(Page = "Billetes/Monedas")]
        public ActionResult Monederos()
        {
            getPermisoUsuario("Billetes/Monedas");
            return View();
        }

        [HttpPost]
        [Autorizacion(Page = "Billetes/Monedas")]
        public JsonResult Monederos(Monederos model, List<MonederosUsuarios> monederosUsuarios)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                MonederosAdmin.InsertOrUpdate(model, monederosUsuarios);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Billetes/Monedas")]
        public JsonResult MonederosGrilla()
        {
            try
            {
                var list = MonederosAdmin.GetListJson();

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Billetes/Monedas")]
        public JsonResult MonederosSinFechaHastaGrilla()
        {
            try
            {
                var list = MonederosAdmin.GetListSinFechaHastaJson();

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Billetes/Monedas")]
        public ActionResult MonederosDelete(int id)
        {
            try
            {
                MonederosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Monederos

        #region Monedero Usuarios

        [HttpGet]
        [Autorizacion(Page = "Billetes/Monedas")]
        public JsonResult MonederosUsuariosGrilla(int id)
        {
            try
            {
                var lista = MonederosAdmin.GetListUsuariosJson(id);

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Billetes/Monedas")]
        [HttpPost]
        public JsonResult MonederosUsuarioInsert(MonederosUsuarios model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                MonederosAdmin.InsertUsuario(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        /// <summary>
        /// Eliminar
        /// </summary>
        [Autorizacion(Page = "Billetes/Monedas")]
        [HttpPost]
        public JsonResult MonederosUsuarioDelete(int id)
        {
            try
            {
                MonederosAdmin.DeleteUsuario(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        public JsonResult GetUsuariosByMonedero(int monederoId)
        {
            try
            {
                var monedero = MonederosAdmin.Get(monederoId);
                var usuariosSeleccionados = monedero.MonederosUsuarios.ToList();
                var listaIds = usuariosSeleccionados.Select(x => x.SegUsu_Id).ToList();
                var usuariosActivos = SeguridadUsuariosAdmin.GetListActivos();


                var listaFiltrada = usuariosActivos.Where(x => !listaIds.Contains(x.SegUsu_Id)).ToList();

                var listaFinal = listaFiltrada.Select(per =>
                    new
                    {
                        id = per.SegUsu_Id,
                        text = per.Per.NombreCompleto,
                    }).ToList();

                return Json(new { success = true, msg = listaFinal });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Monedero Usuarios

        #region Movimientos

        [Autorizacion(Page = "Billetes/Monedas")]
        public ActionResult Movimientos(int id)
        {
            getPermisoUsuario("Billetes/Monedas");

            var usuarioId = _JWT.GetValorToken("SegUsuId");
            ViewBag.UsuarioId = usuarioId;

            var model = MonederosAdmin.Get(id);
            return View(model);
        }

        [HttpPost]
        [Autorizacion(Page = "Billetes/Monedas")]
        public JsonResult Movimientos(BilletesMovimientos model,
                                      int? cuentaBancariaId, string nroComprobante,
                                      int? personaId, string obsEmpEfe,
                                      int? monederoDestinoId,
                                      decimal? cotizacion)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                BilletesMovimientosAdmin.Insert(model, cuentaBancariaId, nroComprobante, personaId, obsEmpEfe, monederoDestinoId, cotizacion);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Billetes/Monedas")]
        public JsonResult MovimientosUpdate(BilletesMovimientos model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                BilletesMovimientosAdmin.Update(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Billetes/Monedas")]
        public JsonResult MovimientosDelete(int id)
        {
            try
            {
                BilletesMovimientosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Billetes/Monedas")]
        public JsonResult MovimientosGrilla(int id, string fechaDesde, string fechaHasta)
        {
            try
            {
                if (fechaDesde == "")
                    fechaDesde = DateTime.Now.ToString("dd/MM/yyyy");

                if (fechaHasta == "")
                    fechaHasta = DateTime.Now.ToString("dd/MM/yyyy");

                DateTime fechaDesdeNueva = Convert.ToDateTime(fechaDesde);
                DateTime fechaHastaNueva = Convert.ToDateTime(fechaHasta);

                var list = BilletesMovimientosAdmin.GetListJson(id, fechaDesdeNueva, fechaHastaNueva);

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        /*[HttpGet]
        [Autorizacion(Page = "Billetes/Monedas")]
        public JsonResult MovimientosGrilla(int id, DateTime fecha)
        {
            try
            {
                //if (fechaLimite == "")
                //{
                //    fechaLimite = DateTime.Now.ToString("dd/MM/yyyy");
                //}
                //DateTime fecha = Convert.ToDateTime(fechaLimite);
                //agregar fechaLimite
                var list = BilletesMovimientosAdmin.GetListJson(id, fecha);

                return Json(list);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }*/

        #endregion Movimientos
    }
}
