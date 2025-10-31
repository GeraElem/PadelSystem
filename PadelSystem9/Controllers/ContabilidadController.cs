using BusinessLogic;
using BusinessLogic.Models;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Gepeto9.Controllers
{
    public class ContabilidadController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;

        public ContabilidadController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Plan de Cuentas

        [Autorizacion(Page = "Plan de Cuentas")]
        public ActionResult PlanCuentas()
        {
            getPermisoUsuario("Plan de Cuentas");

            ViewBag.Ultimo = PlandeCuentasAdmin.Ultimo();

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Plan de Cuentas")]
        public JsonResult PlanCuentasGrilla()
        {
            try
            {
                var list = PlandeCuentasAdmin.GenerarMenuPadre();

                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Plan de Cuentas")]
        public JsonResult PlanCuentas(PlandeCuentas model, List<DesagregadosModel> desagregados)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                model.AudUser = usuarioId;

                PlandeCuentasAdmin.InsertOrUpdate(model, desagregados);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [Autorizacion(Page = "Plan de Cuentas")]
        [HttpPost]
        public JsonResult PlanCuentasDelete(int id)
        {
            try
            {
                PlandeCuentasAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }

        }

        [HttpGet]
        [Autorizacion(Page = "Plan de Cuentas")]
        public JsonResult AsientosMovimientosGrilla(int id)
        {
            try
            {
                var list = AsientosDetallesAdmin.GetListByCuentaJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public JsonResult ValidateSelect2Multi(int id)
        {
            try
            {
                var item = PlandeCuentasAdmin.Get(id);

                return Json(new { success = true, msg = item.PC_UltNivel });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public JsonResult GetPlanCuenta(String q, int? id, int? idPropio)
        {
            try
            {
                var list = PlandeCuentasAdmin.GetPlanCuenta(id, q, idPropio);

                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public JsonResult GetPlanCuentaSelect()
        {
            try
            {
                var list = PlandeCuentasAdmin.GetPlanCuenta();

                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public JsonResult GetPlanCuentaSelectAsientos()
        {
            try
            {
                var list = PlandeCuentasAdmin.GetPlanCuentaAsientos();

                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public JsonResult GetPlanCuentaSelectAsientosAuto()
        {
            try
            {
                var list = PlandeCuentasAdmin.GetPlanCuentaAsientosAutomaticos();

                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public JsonResult GetPlanCuentaById(int id)
        {
            try
            {
                var list = PlandeCuentasAdmin.GetListCascade(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        #endregion Plan de Cuentas

        #region Asientos

        [Autorizacion(Page = "Asientos")]
        public ActionResult AsientosBuscador()
        {
            getPermisoUsuario("Asientos");

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Asientos")]
        public JsonResult AsientosGrilla(int ejercicio)
        {
            try
            {
                var list = AsientosAdmin.GetListByEjercicioJson(ejercicio);

                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [Autorizacion(Page = "Asientos")]
        public ActionResult Asientos(int? id)
        {
            getPermisoUsuario("Asientos");

            if (id == null)
            {
                ViewBag.Ultimo = AsientosAdmin.Ultimo();
                ViewBag.PuedeEditar = true;
            }
            else
            {
                var model = AsientosAdmin.Get((int)id);
                ViewBag.TotalDebe = 
                    model.AsientosDetalles.Where(x => x.AsiDet_DebeHaber.Trim() == "D").Sum(x => x.AsiDet_Imp);
                ViewBag.TotalHaber =
                    model.AsientosDetalles.Where(x => x.AsiDet_DebeHaber.Trim() == "H").Sum(x => x.AsiDet_Imp);
                ViewBag.Ultimo = model.Asi_Nro;
                ViewBag.PuedeEditar = model.Asi_ManualAuto;
                return View(model);
            }

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Asientos")]
        public JsonResult AsientosDetallesGrilla(int id)
        {
            try
            {
                var list = AsientosDetallesAdmin.GetListJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Asientos")]
        public JsonResult Asientos(Asientos model, List<AsientosDetalles> detalles)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                model.AudUser = usuarioId;
                model.Asi_ManualAuto = true;
                AsientosAdmin.InsertOrUpdate(model, detalles);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [Autorizacion(Page = "Asientos")]
        [HttpPost]
        public JsonResult AsientosDelete(int id)
        {
            try
            {
                AsientosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }

        }

        #endregion Asientos
    }
}
