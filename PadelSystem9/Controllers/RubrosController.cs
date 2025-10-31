using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class RubrosController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public RubrosController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Rubros

        [Autorizacion(Page = "Rubros")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Rubros");

            var lista = RubrosAdmin.GetList();

            ViewBag.ProximoCodigoAGuardar = lista.Any()
                ? Int32.Parse(lista.LastOrDefault().Rub_Codigo) + 1
                : 1;

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Rubros")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = RubrosAdmin.GetListJson();

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Rubros")]
        public ActionResult Index(int id)
        {
            getPermisoUsuario("Rubros");

            var objeto = RubrosAdmin.Get(id);

            if (objeto != null)
            {
                return View(objeto);
            }
            else
                return View();
        }

        [Autorizacion(Page = "Rubros")]
        public ActionResult Rubros(int? id)
        {
            getPermisoUsuario("Rubros");
            if (id != null)
            {
                var P = RubrosAdmin.Get((int)id);
                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Rubros")]
        public ActionResult Rubros(Rubros model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                RubrosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "", rubId = model.Rub_Id});
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }

        }

        [Autorizacion(Page = "Rubros")]
        [HttpPost]
        public JsonResult RubrosDelete(int id)
        {
            try
            {
                RubrosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetRubros()
        {
            try
            {
                var list = RubrosAdmin.GetList();

                var result = list.Select(x => new
                {
                    id = x.Rub_Id,
                    text = x.Rub_Descripcion
                });

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        #endregion Rubros

        #region SubRubros

        [Autorizacion(Page = "Rubros")]
        public ActionResult Subrubros(int id)
        {
            getPermisoUsuario("Rubros");

            var lista = RubrosSubAdmin.GetListByRubro(id);

            ViewBag.ProximoCodigoAGuardar = lista.Any()
                ? Int32.Parse(lista.LastOrDefault().RubSub_Codigo) + 1
                : 1;

            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Rubros")]
        public ActionResult Subrubros(RubrosSub model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");
                RubrosSubAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        [HttpGet]
        [Autorizacion(Page = "Rubros")]
        public JsonResult SubrubrosGrilla(int id)
        {
            try
            {
                var list = RubrosSubAdmin.GetListByRubroJson(id);

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetSubRubrosByRubro(int rubroId)
        {
            try
            {
                var list = RubrosSubAdmin.GetListByRubro(rubroId);

                var result = list.Select(x => new
                {
                    id = x.RubSub_Id,
                    text = x.RubSub_Descripcion
                });

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        #endregion SubRubros

        #region Completo

        [Autorizacion(Page = "Rubros")]
        public ActionResult BuscadorCompleto()
        {
            getPermisoUsuario("Rubros");

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Rubros")]
        public JsonResult RubrosGrilla_Completo()
        {
            try
            {
                var lista = RubrosAdmin.GetListJson_Completo();

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Rubros")]
        public JsonResult SubrubrosGrilla_Completo(int id)
        {
            try
            {
                var lista = RubrosSubAdmin.GetListByRubroJson_Completo(id);

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Rubros")]
        public JsonResult MaterialesGrilla_Completo(int id)
        {
            try
            {
                var lista = MaterialesAdmin.GetListBySubrubroJson_Completo(id);

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Completo
    }
}
