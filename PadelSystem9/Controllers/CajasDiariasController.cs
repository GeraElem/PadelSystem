using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class CajasDiariasController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public CajasDiariasController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Cajas Diarias

        [Autorizacion(Page = "Ventas")]
        public ActionResult CajaDiaria()
        {
            getPermisoUsuario("Ventas");

            return View();
        }

        [HttpPost]
        [Autorizacion(Page = "Ventas")]
        public JsonResult CajaDiariaGrilla(int anio)
        {
            try
            {
                var lista = CajasDiariasAdmin.GetListJson(anio);

                var jsonResult = Json(lista);
                //jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Ventas")]
        public JsonResult CajaDiariaDetallesGrilla(int id)
        {
            try
            {
                var lista = CajasDiariasDetallesAdmin.GetListJson(id);

                var jsonResult = Json(lista);
                //jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Ventas")]
        public JsonResult FormasPagoXDetalleGrilla(DateTime fecha, string forma, string moneda, int seguridadUsuarioId, bool cierre)
        {
            try
            {
                var lista = CajasDiariasDetallesAdmin.GetListFormasPagoJson(fecha, forma, moneda, seguridadUsuarioId, cierre);

                var jsonResult = Json(lista);
                //jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Ventas")]
        public JsonResult CajaDiariaPagosRelacionados(int id)
        {
            try
            {
                var lista = VentasFormasPagosAdmin.GetListJsonByPagosRelacionados(id);

                var jsonResult = Json(lista);
                //jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }



        [HttpPost]
        [Autorizacion(Page = "Ventas")]
        public JsonResult CajaDiariaDetallesNuevoGrilla(DateTime fecha, bool cierre)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                var lista = CajasDiariasDetallesAdmin.GetListJson(fecha, cierre, usuarioId);

                var jsonResult = Json(lista);
                //jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Ventas")]
        public JsonResult CajaDiariaCierreDiario(string observacion, string clave, DateTime fecha)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                CajasDiariasAdmin.CierreDiario(observacion, clave, fecha, usuarioId);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult CajaDiariaCierreParcial(string observacion, string clave, DateTime fecha/*,int usuarioReceptor, string claveReceptor*/)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                CajasDiariasAdmin.CierreParcial(observacion, clave, fecha, usuarioId);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Ventas")]
        public JsonResult CajaDiariaConfirmacionAdministracion(string observacion, string clave, int id,
            int? tipoMonedaId, decimal? diferenciaImporte)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                CajasDiariasAdmin.ConfirmarAdministracion(observacion, clave, id, tipoMonedaId, diferenciaImporte, usuarioId);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Ventas")]
        public JsonResult CajaDiariaConfirmacionParcial(string observacion, string clave, int id)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                CajasDiariasAdmin.ConfirmarParcial(observacion, clave, id, usuarioId);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Ventas")]
        public ActionResult CajaDiariaDelete(int id)
        {
            try
            {
                CajasDiariasAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Cajas Diarias
    }
}
