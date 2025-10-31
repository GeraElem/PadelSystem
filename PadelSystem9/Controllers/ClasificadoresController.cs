using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web;
using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Gepeto9.Controllers
{
    public class ClasificadoresController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public ClasificadoresController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }
        
        [Autorizacion(Page = "Clasificadores")]
        public ActionResult Index()
        {
            getPermisoUsuario("Clasificadores");

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Clasificadores")]
        public JsonResult Grilla(string tabla)
        {
            try
            {
                var list = ClasificadoresAdmin.GenerarMenuPadre(tabla);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Clasificadores")]
        public JsonResult Index(Clasificadores model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");
                ClasificadoresAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Clasificadores")]
        public JsonResult Delete(int id)
        {
            try
            {
                ClasificadoresAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult ValidateSelect2Multi(int id)
        {
            try
            {
                var item = ClasificadoresAdmin.Get(id);

                return Json(new { success = true, msg = item.Clas_DatoOblig });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetClasificador(string term, int? id, string tabla, int? idPropio)
        {
            try
            {
                var list = ClasificadoresAdmin.GetClasificador(tabla, id, term, idPropio);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }
        public JsonResult GetListPrimerNivel(string tabla)
        {
            try
            {
                var list = ClasificadoresAdmin.GetListPrimerNivel(tabla);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetClasificadorById(int id)
        {
            try
            {
                var list = ClasificadoresAdmin.GetListCascade(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetClasificadorByCBU(string abrev, string tabla)
        {
            try
            {
                var lista = ClasificadoresAdmin.GetClasificadorByCBU(abrev, tabla);
                
                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }
    }
}
