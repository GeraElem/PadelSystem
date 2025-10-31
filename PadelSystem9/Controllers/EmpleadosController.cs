using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class EmpleadosController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public EmpleadosController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Empleados

        [Autorizacion(Page = "Empleados")]
        public ActionResult Buscador(string tipo)
        {
            ViewBag.Tipo = tipo;
            getPermisoUsuario("Empleados");
            return View();
        }

        [Autorizacion(Page = "Empleados")]
        public JsonResult BuscadorGrilla(string perfil, bool activo)
        {
            try
            {
                var lista = EmpleadosAdmin.GetListJson(perfil, activo);

                return Json(lista);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [Autorizacion(Page = "Empleados")]
        public ActionResult Index(int id, string tab)
        {
            getPermisoUsuario("Empleados");
            ViewBag.Tab = tab;
            ViewBag.perId = id;
            var persona = PersonasAdmin.Get(id);
            ViewBag.Cuit = persona.Cuit;
            ViewBag.NombreCompleto = persona.NombreCompleto;
            var objeto = EmpleadosAdmin.GetByPerId(id);
            if (objeto != null)
                return View(objeto);
            else
                return View();
        }

        [Autorizacion(Page = "Empleados")]
        public ActionResult Empleados(int? id)
        {
            getPermisoUsuario("Empleados");
            if (id != null)
            {
                var P = EmpleadosAdmin.Get((int)id);
                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Empleados")]
        public ActionResult Empleados(Empleados model, SeguridadUsuarios usuario)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                if (usuario.SegUsu_FecAlta == DateTime.MinValue)
                    usuario = null;

                model.AudUser = usuarioId;

                EmpleadosAdmin.InsertOrUpdate(model, usuario);

                return Json(new { success = true, msg = model.Emp_Id });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }

        }
        #endregion Empleados

    }
}
