using BusinessLogic;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class CorreosEnviadosController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;

        public CorreosEnviadosController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        [Autorizacion(Page = "Correos Enviados")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Correos Enviados");

            return View();
        }

        [HttpPost]
        [Autorizacion(Page = "Correos Enviados")]
        public JsonResult BuscadorGrilla(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            try
            {
                var list = CorreosEnviadosAdmin.GetListJson(fechaDesde, fechaHasta);

                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }
    }
}
