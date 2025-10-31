using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Gepeto9.Controllers
{
    public class CuentasBancariasController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public CuentasBancariasController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Cuentas Bancarias");
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = CuentasBancariasAdmin.GetListJson();

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult Index(int? id)
        {
            getPermisoUsuario("Cuentas Bancarias");
            if (id != null)
            {
                var objeto = CuentasBancariasAdmin.Get((int)id);
                return View(objeto);
            }
            else
                return View();
        }

        #region Cuenta
        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult Cuenta(int? id)
        {
            getPermisoUsuario("Cuentas Bancarias");
            if (id != null)
            {
                var P = CuentasBancariasAdmin.Get((int)id);
                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult Cuentas(CuentasBancarias model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                model.AudUser = usuarioId;

                if (model.CueBan_PorDefecto)
                {
                    List<CuentasBancarias> lista = CuentasBancariasAdmin.GetListByMoneda(model.Clas_TipoMoneda_Id);
                    foreach (var item in lista)
                    {
                        item.CueBan_PorDefecto = false;
                        CuentasBancariasAdmin.InsertOrUpdate(item);
                    }
                }
                CuentasBancariasAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = model.CueBan_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        [HttpGet]
        public JsonResult GetCuentasBancarias(int tipoMonedaId)
        {
            try
            {
                var porDefecto = CuentasBancariasAdmin.GetPorDefecto(tipoMonedaId)?.CueBan_Id;
                var list = CuentasBancariasAdmin.GetListDesplegableJson(tipoMonedaId);
                return Json(new { success = true, msg = list, porDefecto });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });

            }
        }

        #endregion Cuenta

        #region Cheques Emitidos

        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult ChequesEmitidos(int id)
        {
            getPermisoUsuario("Cuentas Bancarias");

            ViewBag.InicioMinimo = ChequesEmitidosAdmin.GetUltimoCreado(id);

            var model = CuentasBancariasAdmin.Get(id);

            return View(model);
        }

        [HttpGet]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public JsonResult ChequesEmitidosGrilla(int id)
        {
            try
            {
                var lista = ChequesEmitidosAdmin.GetListJson(id);

                return Json(lista);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult ChequesEmitidos(ChequesEmitidos model, int? cueBanId, int? inicio, int? cantidad, bool diferido)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;
                ChequesEmitidosAdmin.InsertOrUpdate(model, cueBanId, inicio, cantidad, diferido);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        //[HttpGet]
        //[Autorizacion(Page = "Cuentas Bancarias")]
        //public JsonResult ChequesComprobantesGrilla(int id)
        //{
        //    try
        //    {
        //        var lista = ComprasFormasPagosAdmin.GetListByChequeJson(id);

        //        return Json(lista);

        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, msg = ex.Message });
        //    }
        //}

        [HttpPost]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult ChequesAnular(int id)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                ChequesEmitidosAdmin.Anular(id, usuarioId);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        #endregion Cheques Emitidos

        #region Movimientos

        /// <summary>
        /// Solapa Firmantes
        /// </summary>
        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult Movimientos(int id)
        {
            getPermisoUsuario("Cuentas Bancarias");

            ViewBag.tieneFechaHasta = CuentasBancariasAdmin.Get(id).CueBan_FecHas.HasValue;

            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public JsonResult GetSaldoByFecha(DateTime fecha, int id)
        {
            try
            {
                var model = CuentasBancariasAdmin.Get(id);
                var saldo = (model.CuentasBancariasMovimientos.Where(x => !x.CueBanMov_Egreso && x.CueBanMov_FecEmi <= fecha).Sum(x => x.CueBanMov_Imp) - model.CuentasBancariasMovimientos.Where(x => x.CueBanMov_Egreso && x.CueBanMov_FecEmi <= fecha).Sum(x => x.CueBanMov_Imp)).ToString("N", CultureInfo.CreateSpecificCulture("en-US"));
                return Json(saldo);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        /// <summary>
        /// Listado de Firmantes : Grilla
        /// </summary>
        [HttpPost]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public JsonResult MovimientosGrilla(int id, DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                object list = CuentasBancariasMovimientosAdmin.GetListByCuentaJson(id, fechaDesde, fechaHasta);

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        /// <summary>
        /// Insert / Edit
        /// </summary>
        [HttpPost]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult Movimientos(CuentasBancariasMovimientos model, int? cuentaPropiaId)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                CuentasBancariasMovimientosAdmin.InsertOrUpdate(model, cuentaPropiaId);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = ex.Message });
            }
        }

        /// <summary>
        /// Eliminar
        /// </summary>
        [Autorizacion(Page = "Cuentas Bancarias")]
        [HttpPost]
        public JsonResult MovimientosDelete(int id)
        {
            try
            {
                CuentasBancariasMovimientosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult MovimientosDetalle(CuentasBancariasMovimientos model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");

                CuentasBancariasMovimientosAdmin.UpdateDetalle(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        #endregion Movimientos

        #region Cheques Recibidos

        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult ChequesRecibidos()
        {
            getPermisoUsuario("Cuentas Bancarias");

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public JsonResult ChequesRecibidosGrilla()
        {
            try
            {
                var lista = ChequesRecibidosAdmin.GetListJson();

                return Json(lista);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult ChequesRecibidos(ChequesRecibidos model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                ChequesRecibidosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");

                return Json(new { success = false, msg = mensajeError });
            }

        }

        [HttpGet]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public JsonResult ChequesRecibidosComprobantesGrilla(int id)
        {
            try
            {
                var lista = VentasFormasPagosAdmin.GetListByChequeJson(id);

                return Json(lista);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        //[HttpGet]
        //[Autorizacion(Page = "Cuentas Bancarias")]
        //public JsonResult ChequesRecibidosPagosGrilla(int id)
        //{
        //    try
        //    {
        //        var lista = ComprasFormasPagosAdmin.GetListByChequeRecibidoJson(id);

        //        return Json(lista);

        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, msg = ex.Message });
        //    }
        //}

        [HttpPost]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult ChequesCancelar(int id, int? cueBanId, int? monederoId, DateTime fechaDeposito)
        {
            try
            {
                ChequesRecibidosAdmin.Cancelar(id, cueBanId, monederoId, fechaDeposito);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Cuentas Bancarias")]
        public ActionResult ChequesDelete(int id)
        {
            try
            {
                ChequesRecibidosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Cheques Recibidos

        [HttpGet]
        public JsonResult GetCuentasBancariasDistintasByMoneda(int cuebanId, int tipoMonedaId)
        {
            try
            {
                return Json(new { success = true, msg = CuentasBancariasAdmin.GetCuentasBancariasDistintasByMoneda(cuebanId, tipoMonedaId) });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });

            }
        }
    }
}
