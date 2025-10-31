using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class SegmentosController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public SegmentosController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Segmentos

        [Autorizacion(Page = "Segmentos")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Segmentos");

            var lista = SegmentosAdmin.GetList();

            ViewBag.ProximoCodigoAGuardar = lista.Any()
                ? lista.LastOrDefault().Segm_Codigo + 1
                : 1;

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Segmentos")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = SegmentosAdmin.GetListJson();

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Segmentos")]
        public ActionResult Index(int id)
        {
            getPermisoUsuario("Segmentos");

            var objeto = SegmentosAdmin.Get(id);

            var listaSegmentos = SegmentosAdmin.GetList();

            if (listaSegmentos.Any() && listaSegmentos.LastOrDefault().Segm_Codigo == objeto.Segm_Codigo)
                ViewBag.PuedeEliminar = true;
            else
                ViewBag.PuedeEliminar = false;

            if (objeto != null)
            {
                return View(objeto);
            }
            else
                return View();
        }

        [Autorizacion(Page = "Segmentos")]
        public ActionResult Segmentos(int? id)
        {
            getPermisoUsuario("Segmentos");
            if (id != null)
            {
                var P = SegmentosAdmin.Get((int)id);
                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Segmentos")]
        public ActionResult Segmentos(Segmentos model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                SegmentosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "", segmentoId = model.Segm_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }

        }

        [Autorizacion(Page = "Segmentos")]
        [HttpPost]
        public JsonResult SegmentosDelete(int id)
        {
            try
            {
                SegmentosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Segmentos
    }
}
