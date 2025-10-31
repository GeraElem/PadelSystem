using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Controllers
{
    public class PuntosVentasController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public PuntosVentasController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        [Autorizacion(Page = "Puntos de Ventas")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Puntos de Ventas");

            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Puntos de Ventas")]
        public JsonResult BuscadorGrilla(string tipo)
        {
            try
            {
                var list = PuntosVentasAdmin.GetListJson(tipo);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Puntos de Ventas")]
        public JsonResult PuntosVentas(PuntosVentas model)
        {
            try
            {
                PuntosVentasAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Puntos de Ventas")]
        public JsonResult ActualizarPuntosVentasPorDefecto(int id, bool defecto, string telefono, string email)
        {
            try
            {
                PuntosVentasAdmin.ActualizarPorDefecto(id, defecto, telefono, email);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Puntos de Ventas")]
        public JsonResult GetPuntosVentas(string tipo)
        {
            try
            {
                var list = PuntosVentasAdmin.GetList();

                var auxList =
                    list.Select(
                        per =>
                            new
                            {
                                id = per.PtoVta_Id,
                                text = per.PtoVta_Id.ToString("0000"),
                                afip = per.PtoVta_AFIP,
                                impresora = per.PtoVta_ImpFis,
                            })
                        .ToList();

                return Json(auxList);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Puntos de Ventas")]
        public ActionResult PuntosVentasDelete(int id)
        {
            try
            {
                PuntosVentasAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetFormulariosTODOS(int ptoVtaId)
        {
            try
            {
                var objeto = new List<object>();

                var puntoVenta = PuntosVentasAdmin.Get(ptoVtaId);

                var list = AFIP_FormulariosCodigosAdmin.GetList();

                foreach (var formulario in list)
                {
                    objeto.Add(new
                    {
                        id = formulario.AFIP_FormCod_Cod,
                        text = formulario.AFIP_FormCod_Form,
                        nroSig = (PuntosVentasAdmin.ObtenerUltimoNumero(formulario.AFIP_FormCod_Form, puntoVenta) + 1).ToString("00000000")
                    });
                }

                return Json(objeto.ToList());
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }
    }
}
