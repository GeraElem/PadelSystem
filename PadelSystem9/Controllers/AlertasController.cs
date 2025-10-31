using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionProcesos.Controllers
{
    public class AlertasController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public AlertasController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        [Autorizacion(Page = "Alertas")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Alertas");
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Alertas")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = AlertasAdmin.GetListJson();

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Alertas")]
        public ActionResult Alertas(Alertas model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");
                AlertasAdmin.Update(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }


        [HttpGet]
        [Autorizacion(Page = "Alertas")]
        public JsonResult AlertasUsuariosGrilla(int id)
        {
            try
            {
                var lista = AlertasAdmin.GetListUsuariosJson(id);

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Alertas")]
        [HttpPost]
        public JsonResult AlertasUsuarioInsert(AlertasUsuarios model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;
                AlertasAdmin.InsertUsuario(model);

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
        [Autorizacion(Page = "Alertas")]
        [HttpPost]
        public JsonResult AlertasUsuarioDelete(int id)
        {
            try
            {
                AlertasAdmin.DeleteUsuario(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }
    }
}
