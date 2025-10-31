using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Gepeto9.Controllers
{
    public class EjerciciosController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public EjerciciosController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Ejercicios

        [Autorizacion(Page = "Ejercicios")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Ejercicios");

            var ultimoEjercicio = EjerciciosAdmin.GetUltimo();

            ViewBag.NumeroEjercicioProximo = ultimoEjercicio != null
                ? ultimoEjercicio.Ejercicio + 1
                : DateTime.Now.Year;

            ViewBag.FechaDesdeProxima = ultimoEjercicio != null
                ? ultimoEjercicio.Ejer_FechaHasta.AddDays(1).ToString("dd/MM/yyyy")
                : "01/01/" + DateTime.Now.Year;

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Ejercicios")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = EjerciciosAdmin.GetListJson();

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Ejercicios")]
        public ActionResult Ejercicios(Ejercicios model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                EjerciciosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "", });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Ejercicios

        #region Usuarios

        [HttpPost]
        [Autorizacion(Page = "Ejercicios")]
        public ActionResult Usuarios(EjerciciosUsuarios model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                EjerciciosUsuariosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "", });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Ejercicios")]
        public JsonResult UsuariosGrilla(int ejercicio)
        {
            try
            {
                var lista = EjerciciosUsuariosAdmin.GetListByEjercicioJson(ejercicio);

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
        public JsonResult UsuariosDelete(int id)
        {
            try
            {
                EjerciciosUsuariosAdmin.Delete(id);

                return Json(new { success = true, msg = "", });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Usuarios
    }
}
