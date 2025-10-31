using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GestionProcesos.Controllers
{
    public class ErroresController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public ErroresController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        [Autorizacion(Page = "Errores")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Errores");
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Errores")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var listaUsuarios = SeguridadUsuariosAdmin.GetList();
                var lista = ErroresAdmin.GetList();

                object listaJson = lista.Select(per =>
                    new
                    {
                        id = per.Err_Id,
                        url = per.URL ?? "",
                        fecha = per.Fecha.ToString("dd/MM/yyyy HH:mm"),
                        mensaje = per.Mensaje ?? "",
                        dataPost = per.DataPOST ?? "",
                        source = per.Source ?? "",
                        stackTraceLast = per.StackTrace_Last ?? "",
                        usuario = listaUsuarios.FirstOrDefault(x => x.SegUsu_Id == per.AudUser) != null
                            ? listaUsuarios.FirstOrDefault(x => x.SegUsu_Id == per.AudUser).Per.Per_Ape
                            : per.AudUser.ToString(),
                    });

                var jsonResult = Json(listaJson, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = null, // Mantiene los nombres originales de las propiedades
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Evita escape innecesario de caracteres
                    WriteIndented = false // Mantiene el JSON sin formato innecesario
                });

                return jsonResult;
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetUltimoError()
        {
            var ultimoError = ErroresAdmin.GetList().OrderByDescending(x => x.Err_Id).FirstOrDefault();

            var mensajeError = ultimoError != null ? ("No se pudo realizar la operación. Err. " + ultimoError.Err_Id) : "\"No se pudo realizar la operación.";

            return Json(new { msg = true, mensajeError });
        }
    }
}