using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;
using Utiles = BusinessLogic.Utiles;

namespace Gepeto9.Controllers
{
    public class SeguridadController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public SeguridadController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        [Autorizacion(Page = "Rol")]
        public ActionResult Roles()
        {
            getPermisoUsuario("Rol");
            return View();
        }

        [Autorizacion(Page = "Rol")]
        public ActionResult PermisosRolesComparar()
        {
            getPermisoUsuario("Rol");

            var lista = SeguridadRolesAdmin.GetListOrdenado();
            
            return View(lista);
        }

        [HttpGet]
        [Autorizacion(Page = "Rol")]
        public JsonResult RolesGrilla()
        {
            try
            {
                var list = SeguridadRolesAdmin.GetJsonList();

                return Json(list);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Rol")]
        public JsonResult Roles(SeguridadRoles model)
        {
            try
            {
                SeguridadRolesAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Usuario")]
        public ActionResult Usuarios()
        {
            getPermisoUsuario("Usuario");
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Usuario")]
        public JsonResult UsuariosGrilla()
        {
            try
            {
                var list = SeguridadUsuariosAdmin.GetJsonList();

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }


        [HttpPost]
        [Autorizacion(Page = "Usuario")]
        public JsonResult Usuarios(SeguridadUsuarios model)
        {
            try
            {
                SeguridadUsuariosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public ActionResult PermisosUsuario(int id)
        {
            var model = SeguridadUsuariosAdmin.Get(id);
            //MvcSiteMapProvider.SiteMaps.Current.CurrentNode.Title = "Permisos del Usuario: " + model.Personas1.NombreCompleto;
            return View(model);
        }

        public ActionResult PermisosRoles(int id)
        {
            var model = SeguridadRolesAdmin.Get(id);
            //MvcSiteMapProvider.SiteMaps.Current.CurrentNode.Title = "Permisos del Rol: " + model.SegRol_Descr;
            return View(model);
        }

        public ActionResult AccesoDenegado(string permiso)
        {
            ViewBag.Permiso = permiso;
            
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Rol")]
        public JsonResult GetPaginasRoles(int id)
        {
            try
            {
                var list = SeguridadRolesPaginasAdmin.GetJsonListByRol(id);

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Usuario")]
        public JsonResult GetPaginasUsuarios(int id)
        {
            try
            {
                var list = SeguridadUsuariosPaginasAdmin.GetJsonListByUser(id);

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Rol")]
        public JsonResult AsignarPermisos(int id, string campo, string mod)
        {
            try
            {
                SeguridadRolesPaginasAdmin.AsignarPermisos(id, campo, mod);

                return Json(new { success = true, msg = mod });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Usuario")]
        public JsonResult AsignarPermisosUsuario(int id, string campo, string mod)
        {
            try
            {
                SeguridadUsuariosPaginasAdmin.AsignarPermisos(id, campo, mod);

                return Json(new { success = true, msg = mod });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Usuario")]
        public JsonResult ResetearContraseña(int id)
        {
            try
            {
                var usuario = SeguridadUsuariosAdmin.Get(id);
                usuario.Salt = Utiles.RandomNumbers(20);
                usuario.SegUsu_Pass = Utiles.Sha512(usuario.Per.Per_Cuil_Doc.ToString(), usuario.Salt);

                SeguridadUsuariosAdmin.ResetearContraseña(usuario);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }


        [HttpGet]
        public JsonResult GetUsuariosActivos()
        {
            try
            {
                var usuariosActivos = SeguridadUsuariosAdmin.GetListActivos();

                var listaFinal = usuariosActivos.Select(per =>
                    new
                    {
                        id = per.SegUsu_Id,
                        text = per.Per.NombreCompleto,
                    }).ToList();

                return Json(new { success = true, msg = listaFinal });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Usuario")]
        public JsonResult GetUsuariosDisponiblesParaExportacion(int id)
        {
            try
            {
                var list = SeguridadUsuariosAdmin.GetListDisponiblesParaExportacion(id);

                var listaFinal = list.Select(per =>
                    new
                    {
                        id = per.SegUsu_Id,
                        text = per.Per.NombreCompleto,
                    }).ToList();

                return Json(listaFinal);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        // #region Favoritos


        public ActionResult _Favoritos()
        {
            return PartialView();
        }

        public JsonResult FavoritosGrilla()
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                var lista = SeguridadUsuariosFavoritosAdmin.GetListPorUsuarioJson(usuarioId);

                return Json(lista);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        public JsonResult Favoritos(SeguridadUsuariosFavoritos model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.SegUsu_Id = usuarioId;

                SeguridadUsuariosFavoritosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "", segUsuFavId = model.SegUsuFav_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        public JsonResult FavoritosEliminar(int id)
        {
            try
            {
                SeguridadUsuariosFavoritosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        // #endregion Favoritos
    }
}
