using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Gepeto9.Controllers
{
    public class MaterialesController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public MaterialesController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Materiales

        [Autorizacion(Page = "Materiales")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Materiales");

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Materiales")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = MaterialesAdmin.GetListJson();

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Materiales")]
        public ActionResult Index(int id)
        {
            getPermisoUsuario("Materiales");

            var objeto = MaterialesAdmin.Get(id);

            if (objeto != null)
            {
                return View(objeto);
            }
            else
                return View();
        }

        [Autorizacion(Page = "Materiales")]
        public ActionResult Materiales(int? id)
        {
            getPermisoUsuario("Materiales");
            if (id != null)
            {
                var P = MaterialesAdmin.Get((int)id);
                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Materiales")]
        public ActionResult Materiales(Materiales model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                MaterialesAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Materiales")]
        [HttpPost]
        public JsonResult MaterialesDelete(int id)
        {
            try
            {
                MaterialesAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetMaterialesSinAsociarAlProveedor(int id, int? materialId)
        {
            try
            {
                var list = MaterialesAdmin.GetListSinAsociarProveedor(id, materialId);

                var result = list.Select(x => new
                {
                    id = x.Mat_Id,
                    text = x.NombreCompleto
                });

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public JsonResult GetListByRubroOrSubrubro(int? rubroId, int? subrubroId)
        {
            try
            {
                var list = MaterialesAdmin.GetListByRubroOrSubrubro(rubroId, subrubroId);

                var result = list.Select(x => new
                {
                    id = x.Mat_Id,
                    text = x.NombreCompleto
                });

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public JsonResult GetListByMaterialRelacionado(int materialRelacionadoId)
        {
            try
            {
                var list = MaterialesAdmin.GetListByMaterialRelacionado(materialRelacionadoId);

                var result = list.Select(x => new
                {
                    id = x.Mat_Id,
                    text = x.NombreCompleto
                });

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public JsonResult GetList_Select2()
        {
            try
            {
                var list = MaterialesAdmin.GetList();

                var result = list.Select(x =>
                {
                    var unidadMedida = x.RubSub_Id != null ? x.RubrosSub.UnidadesMedidas : x.Rubros.UnidadesMedidas;

                    return new
                    {
                        id = x.Mat_Id,
                        text = x.NombreCompleto,
                        cantidad = unidadMedida != null ? unidadMedida.UnidMed_Cantidad : false,
                        largo = unidadMedida != null ? unidadMedida.UnidMed_Largo : false,
                        ancho = unidadMedida != null ? unidadMedida.UnidMed_Ancho : false,
                        espesor = unidadMedida != null ? unidadMedida.UnidMed_Espesor : false,
                        cantos = unidadMedida != null ? unidadMedida.UnidMed_Cantos : false,
                        tieneprecios = x.MaterialesPrecios.Any(),
                    };
                });

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        #endregion Materiales

        #region Costos

        [Autorizacion(Page = "Materiales")]
        public ActionResult Costos(int id)
        {
            getPermisoUsuario("Materiales");

            return PartialView();
        }

        [Autorizacion(Page = "Materiales")]
        public ActionResult _Costos_CargaRapida(int id)
        {
            getPermisoUsuario("Materiales");

            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Materiales")]
        public JsonResult MaterialesPreciosGrilla(int materialId)
        {
            try
            {
                var list = MaterialesPreciosAdmin.GetListByMaterialJson(materialId);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Cotizaciones")]
        [HttpPost]
        public JsonResult MaterialesPreciosDelete(int id)
        {
            try
            {
                MaterialesPreciosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Costos

        #region Medidas

        [Autorizacion(Page = "Materiales")]
        public ActionResult Medidas(int id)
        {
            getPermisoUsuario("Materiales");

            var objeto = MaterialesMedidasAdmin.GetLastByMaterial(id);

            if (objeto != null)
            {
                return PartialView(objeto);
            }
            else
                return PartialView();

        }

        [HttpGet]
        [Autorizacion(Page = "Materiales")]
        public JsonResult MaterialesMedidasGrilla(int materialId)
        {
            try
            {
                var list = MaterialesMedidasAdmin.GetListByMaterialJson(materialId);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Materiales")]
        public ActionResult MaterialesMedidas(MaterialesMedidas model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                MaterialesMedidasAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Medidas

        #region Relacionados

        [Autorizacion(Page = "Materiales")]
        public ActionResult Relacionados(int id)
        {
            getPermisoUsuario("Materiales");

            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Materiales")]
        public JsonResult RelacionadosGrilla(int id)
        {
            try
            {
                var list = MaterialesRelacionadosAdmin.GetListByMaterialJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Materiales")]
        public ActionResult Relacionados(MaterialesRelacionados model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                MaterialesRelacionadosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Relacionados

        #region Presupuestos

        [Autorizacion(Page = "Materiales")]
        public ActionResult Presupuestos(int id)
        {
            getPermisoUsuario("Materiales");

            return PartialView();
        }

        [HttpGet]
        [Autorizacion(Page = "Materiales")]
        public JsonResult PresupuestosGrilla(int id)
        {
            try
            {
                var list = PresupuestosItemsMaterialesAdmin.GetListByMaterialJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Presupuestos
    }
}
