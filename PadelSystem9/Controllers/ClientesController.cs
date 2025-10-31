using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class ClientesController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public ClientesController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Clientes

        [Autorizacion(Page = "Clientes")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Clientes");
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Clientes")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = ClientesAdmin.GetListJson();

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }
        [Autorizacion(Page = "Clientes")]
        public ActionResult Index(int id, int? perId)
        {
            getPermisoUsuario("Clientes");

            var objeto = ClientesAdmin.Get(id);
            var personaId = perId != null ? perId.Value : objeto.Per_Id;

            ViewBag.perId = personaId;
            var persona = PersonasAdmin.Get(personaId);
            ViewBag.Cuit = persona.Cuit;
            ViewBag.Telefono = persona.Per_Telefono;

            if (objeto != null)
            {
                ViewBag.NombreCompleto = objeto.NombreCompleto;
                ViewBag.CorreosEnviados = CorreosEnviadosAdmin.GetListByCliente(objeto.Cli_Id).Count();
                ViewBag.TieneBaja = objeto.Cli_FechaHasta.HasValue ? "block" : "none";
                return View(objeto);
            }
            else
                return View();
        }

        [Autorizacion(Page = "Clientes")]
        public ActionResult Clientes(int? id)
        {
            getPermisoUsuario("Clientes");
            if (id != null)
            {
                var P = ClientesAdmin.Get((int)id);
                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Clientes")]
        public ActionResult Clientes(Clientes model, string email)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                ClientesAdmin.InsertOrUpdate(model, email);

                return Json(new { success = true, msg = model.Cli_Id, perId = model.Per_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");;
                return Json(new { success = false, msg = mensajeError });
            }

        }

        #endregion Clientes

        #region Facturacion

        [Autorizacion(Page = "Clientes")]
        public ActionResult Facturacion(int? id)
        {
            getPermisoUsuario("Clientes");
            
            return PartialView();
        }

        [Autorizacion(Page = "Correos Enviados")]
        public ActionResult FacturacionGrilla(int id)
        {
            try
            {
                var list = VentasAdmin.GetListByClienteJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Facturacion

        #region CorreosEnviados

        [Autorizacion(Page = "Correos Enviados")]
        public ActionResult CorreosEnviados(int? id)
        {
            getPermisoUsuario("Correos Enviados");
            if (id != null)
            {
                var P = CorreosEnviadosAdmin.Get((int)id);
                return PartialView(P);
            }
            return PartialView();
        }


        [Autorizacion(Page = "Correos Enviados")]
        public ActionResult CorreosEnviadosGrilla(int id)
        {
            try
            {
                var list = CorreosEnviadosAdmin.GetListByClienteJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion CorreosEnviados
    }
}
