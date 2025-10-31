using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class ParametrosGeneralesController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public ParametrosGeneralesController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        [Autorizacion(Page = "Parametros Generales")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Parametros Generales");
            return View();
        }

        [Autorizacion(Page = "Parametros Generales")]
        public ActionResult BuscadorGrilla()
        {
            try
            {
                var list = 1;//ParametrosGeneralesAdmin.GetListJson();

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Parametros Generales")]
        public ActionResult ParametrosGenerales(/*ParametrosGenerales model*/)
        {
            try
            {
                //ParametrosGeneralesAdmin.Update(model);

                return Json(new { success = true/*, msg = model.ParGer_Id*/ });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #region Condiciones Contratacion

        [Autorizacion(Page = "Parametros Generales")]
        public ActionResult CondicionesContratacion()
        {
            getPermisoUsuario("Parametros Generales");

            var obj = ParametrosGeneralesAdmin.Get("CondicionesContratacion");
            if (obj != null)
                return View(obj);
            else
                return View();
        }

        [HttpPost]
        [Autorizacion(Page = "Parametros Generales")]
        public ActionResult CondicionesContratacion(ParametrosGenerales model)
        {
            try
            {
                ParametrosGeneralesAdmin.Update(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Condiciones Contratacion
    }
}
