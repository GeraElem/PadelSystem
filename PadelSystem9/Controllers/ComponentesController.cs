using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class ComponentesController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public ComponentesController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        public ActionResult _CondicionVenta(string sufijo)
        {
            if (string.IsNullOrEmpty(sufijo))
                sufijo = "";

            return PartialView("_CondicionVenta", sufijo);
        }
    }
}
