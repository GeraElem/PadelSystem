using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class AFIP_CondicionesIvaController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public AFIP_CondicionesIvaController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        public ActionResult _CotizacionAfip(string sufijo)
        {
            if (string.IsNullOrEmpty(sufijo))
                sufijo = "";


            var parametros = new Dictionary<string, object>
            {
                { "Sufijo", sufijo },
            };

            return PartialView(parametros);

        }
    }
}
