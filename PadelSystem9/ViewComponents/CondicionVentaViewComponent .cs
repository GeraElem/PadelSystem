using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.ViewComponents
{
    public class CondicionVentaViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(string sufijo)
        {
            // Lógica que antes estaba en ComponentesController._CondicionVenta
            if (string.IsNullOrEmpty(sufijo))
                sufijo = "";

            var model = sufijo; // o algún objeto más complejo
            return View("~/Views/Componentes/_CondicionVenta.cshtml", model);
        }
    }
}
