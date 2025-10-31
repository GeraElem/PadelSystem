using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.ViewComponents
{
    public class CotizacionAfipViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(string sufijo)
        {
            if (string.IsNullOrEmpty(sufijo))
                sufijo = "";


            var parametros = new Dictionary<string, object>
            {
                { "Sufijo", sufijo },
            };

            return View("~/Views/Componentes/_CotizacionAfip.cshtml", parametros);
        }
    }
}