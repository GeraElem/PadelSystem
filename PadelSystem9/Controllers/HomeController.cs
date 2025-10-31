using System.Diagnostics;
using BusinessLogic;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileSystemGlobbing;

namespace Gepeto9.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(JWT miClase, IConfiguration config,ILogger<HomeController> logger) : base(miClase, config)
        {
            _logger = logger;
        }

        [Autorizacion(Page = "Personas")]
        public ActionResult Index()
        {
            getPermisoUsuario("Personas");

            //var jwt = Request.Cookies["JWTToken"];
            //if (jwt != null)
            //{

            //var tokenHandler = new JwtSecurityTokenHandler();
            //var jwtTokenDecodificado = tokenHandler.ReadJwtToken(jwt.Value);


            ////var user = SeguridadUsuariosAdmin.GetByUsername(jwtTokenDecodificado.Subject);

            ////SegUsu_Id
            //var SegUsuId = SeguridadUsuariosAdmin.GetValorToken("SegUsuId");

            //var permisoClasificadores = SeguridadUsuariosPaginasAdmin.GetListByUser(SegUsuId).Where(x => x.SeguridadPaginas.SegPag_Nom == "Clasificadores").FirstOrDefault();

            ////SegRol_Id
            //var claimRolId = jwtTokenDecodificado.Claims.Where(x => x.Type == "SegRolId").FirstOrDefault();

            //if (claimRolId != null)
            //{
            //    var SegRolId = int.Parse(claimRolId.Value);
            //    var permisoRolClasificadores =
            //        SeguridadRolesPaginasAdmin.GetListByRol(SegRolId).Where(
            //            x => x.SegRol_Id == SegRolId && x.SeguridadPaginas.SegPag_Nom == "Clasificadores")
            //            .FirstOrDefault();

            //    SeguridadUsuariosAdmin.RefrescarToken(jwt.Value);

            //    ViewBag.ClasAlta = permisoRolClasificadores.SegRolPag_Alta || permisoClasificadores.SegPagUsu_Alta;
            //    ViewBag.FechaExpiracionToken = jwtTokenDecodificado.ValidTo;
            //}
            //else
            //{
            //    ViewBag.ClasAlta = permisoClasificadores.SegPagUsu_Alta;
            //    ViewBag.FechaExpiracionToken = jwtTokenDecodificado.ValidTo;

            //}

            ////ViewBag.HayAlertas = AlertasAdmin.HayAlertas();

            return View();
            //}
            //else
            //{
            //    return View("Login", "Account");

            //}
        }

        #region Emergente de Alertas

        public ActionResult Alertas()
        {
            ViewBag.HayAlertas = AlertasAdmin.HayAlertas();

            return PartialView();
        }

        [HttpGet]
        public JsonResult AlertasGrilla()
        {
            try
            {
                var list = AlertasAdmin.GetListAlertasJson();

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = ex.Message;// Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        public JsonResult AlertasDetallesGrilla(string area)
        {
            try
            {
                var list = AlertasAdmin.GetListAlertasDetallesJson(area);

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = ex.Message;// Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        public JsonResult DesestimarAlerta(int id, string origen)
        {
            try
            {
                AlertasAdmin.DesestimarAlerta(id, origen);

                return Json(new { success = true, msg = "" });

            }
            catch (Exception ex)
            {
                var mensajeError = ex.Message;// Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
