using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class UnidadesMedidasController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public UnidadesMedidasController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region UnidadesMedidas

        [Autorizacion(Page = "Unidades Medidas")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Unidades Medidas");
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Unidades Medidas")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = UnidadesMedidasAdmin.GetListJson();

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Unidades Medidas")]
        public ActionResult Index(int? id)
        {
            getPermisoUsuario("Unidades Medidas");
            if (id != null)
            {
                var objeto = UnidadesMedidasAdmin.Get((int)id);
                ViewBag.PuedeEliminar = objeto.Rubros.Any() == false && objeto.RubrosSub.Any() == false;

                return View(objeto);
            }
            else

                return View();
        }

        [Autorizacion(Page = "Unidades Medidas")]
        public ActionResult UnidadesMedidas(int? id)
        {
            getPermisoUsuario("Unidades Medidas");
            if (id != null)
            {
                var P = UnidadesMedidasAdmin.Get((int)id);

                ViewBag.PuedeEliminar = P.Rubros.Any() == false && P.RubrosSub.Any() == false;

                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Unidades Medidas")]
        public ActionResult UnidadesMedidas(UnidadesMedidas model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                UnidadesMedidasAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "", id = model.UnidMed_Id});
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        [Autorizacion(Page = "Unidades Medidas")]
        [HttpPost]
        public JsonResult UnidadesMedidasDelete(int id)
        {
            try
            {
                UnidadesMedidasAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Unidades Medidas

        #region Aplicado

        [Autorizacion(Page = "Unidades Medidas")]
        public ActionResult Aplicado(int? id)
        {
            getPermisoUsuario("Unidades Medidas");

            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Unidades Medidas")]
        public JsonResult AplicadoGrilla(int id)
        {
            try
            {
                var lista = UnidadesMedidasAdmin.GetListAplicadoJson(id);

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Aplicado
    }
}
