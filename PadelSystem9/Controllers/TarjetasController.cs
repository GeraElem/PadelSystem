using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class TarjetasController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public TarjetasController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Tarjetas

        [Autorizacion(Page = "Tarjetas")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Tarjetas");
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Tarjetas")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = TarjetasAdmin.GetListJson();

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Tarjetas")]
        public ActionResult Index(int? id, string tab)
        {
            getPermisoUsuario("Tarjetas");
            ViewBag.Tab = tab;
            if (id != null)
            {

                var objeto = TarjetasAdmin.Get((int)id);
                //var list =
                //ViewBag.Movimientos = ReservasFormasPagosAdmin.GetListByTarjeta(objeto.Tar_Id).Count();
                return View(objeto);
            }
            else

                return View();
        }

        [Autorizacion(Page = "Tarjetas")]
        public ActionResult Tarjetas(int? id)
        {
            getPermisoUsuario("Tarjetas");
            if (id != null)
            {
                var P = TarjetasAdmin.Get((int)id);
                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Tarjetas")]
        public ActionResult Tarjetas(Tarjetas model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                TarjetasAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = model.Tar_Id });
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
        [Autorizacion(Page = "Tarjetas")]
        [HttpPost]
        public JsonResult TarjetasDelete(int id)
        {
            try
            {
                TarjetasAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Tarjetas

        #region Tarjeta Cuotas

        [Autorizacion(Page = "Tarjetas")]
        public ActionResult Cuotas(int id)
        {
            getPermisoUsuario("Tarjetas");
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Tarjetas")]
        public JsonResult BuscadorCuotasGrilla(int id, bool activo)
        {
            try
            {
                var lista = TarjetasCuotasAdmin.GetListJson(id, activo);

                return Json(lista);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Tarjetas")]
        public ActionResult TarjetasCuotas(TarjetasCuotas model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                TarjetasCuotasAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        /// <summary>
        /// Eliminar
        /// </summary>
        [Autorizacion(Page = "Tarjetas")]
        [HttpPost]
        public JsonResult TarjetasCuotasDelete(int id)
        {
            try
            {
                TarjetasCuotasAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }


        [HttpGet]
        public JsonResult GetListTarjetasJson(bool propia)
        {
            try
            {
                var list = TarjetasAdmin.GetListCobrosGastos(propia);

                var auxList = list.Select(per => new
                {
                    id = per.Tar_Id,
                    text = per.Clasificadores.Clas_Desc + " - " + (per.Tar_Debito ? "Débito" : "Crédito") + " - " + per.CuentasBancarias.CueBan_Den,
                }).ToList();

                return Json(new { success = true, msg = auxList });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetCuotasByTarjeta(int id)
        {
            try
            {
                //obtengo todas las cuotas y filtro para obtener las activas
                var list = TarjetasCuotasAdmin.GetList(id).Where(x => x.TarCuo_Activo).ToList();

                //agrupo por numero y pongo como otro campo el ultimo registro cargado en interes
                //var algo = list.GroupBy(x => new
                //{
                //    cuotas = x.TarCuo_Cant,
                //    id = list.LastOrDefault(y => y.TarCuo_Cant == x.TarCuo_Cant).TarCuo_Id,
                //    interes = list.LastOrDefault(y => y.TarCuo_Cant == x.TarCuo_Cant).TarCuo_Interes
                //});
                var auxList = list.Select(per => new
                {
                    id = per.TarCuo_Id,
                    text = per.TarCuo_Cant + " - Interes: " + per.TarCuo_Interes.ToString("00.00"),
                    interes = per.TarCuo_Interes,
                    cantidad = per.TarCuo_Cant
                }).ToList();

                return Json(new { success = true, msg = auxList });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }
        #endregion Tarjeta Cuotas
    }
}
