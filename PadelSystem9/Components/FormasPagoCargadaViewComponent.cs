using BusinessLogic;
using DataAccess.Repositories;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;

namespace TuProyecto.Components
{
    public class FormasPagoCargadaViewComponent : ViewComponent
    {
        private readonly JWT _jwt; // este sí se puede inyectar si no es estático

        public FormasPagoCargadaViewComponent(JWT jwt)
        {
            _jwt = jwt;
        }

        public IViewComponentResult Invoke(int id)
        {
            // 🔐 Si querés validar permisos, podés hacerlo acá
            // (el atributo [Autorizacion] no se aplica a ViewComponents)

            var clasificadorPesos = ClasificadoresRepository.Get("PES", "Monedas Tipos");
            var clasificadorCobroAnticipado = ClasificadoresRepository.Get("CANT", "Formas de Pago");

            string[] joins = {
                "Clasificadores",
                "Ventas1",
                "VentasFormasPagos.TarjetasCuotas",
            };

            var venta = VentasAdmin.GetPersonalizado(id, joins);

            // ViewBags equivalentes al controller
            ViewBag.Moneda = venta.Clasificadores.Clas_Desc;
            ViewBag.Formulario = venta.ForPunVen_Nom;
            ViewBag.EsFactura = venta.ForPunVen_Nom.Contains("FACTURA");
            ViewBag.ComprobanteObligatorio = false;
            ViewBag.Importe = venta.Ven_Total;
            ViewBag.TipoMoneda = clasificadorPesos.Clas_Desc;
            ViewBag.CobroAnticipadoId = 0;
            //ViewBag.EsAdmin = _jwt.GetValorToken("SegRolId") == 1;

            return View(venta); // usa la vista /Views/Shared/Components/FormasPagoCargada/Default.cshtml
        }
    }
}
