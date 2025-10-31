using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Xml;
using BusinessLogic;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;

namespace Gepeto9.Models
{
    public abstract class BaseController : Controller
    {
        public IConfiguration _configuration { get; }

        private readonly JWT _JWT;

        public BaseController(JWT jwt, IConfiguration configuration)
        {
            _JWT = jwt;
            _configuration = configuration;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
        
            ViewBag.Produccion = _configuration.GetConnectionString("BasePredeterminada").Contains("_Prod");

            var jwt = Request.Cookies["JWTToken"];
            if (jwt != null)
            {
                var segUsuId = _JWT.GetValorToken("SegUsuId");
                var user = SeguridadUsuariosAdmin.Get(segUsuId);

                ViewBag.Usuario = user != null ? user.Per.NombreCompleto : "";
                ViewBag.EsAdmin = user != null && user.SegRol_Id == 1;

                // Obtengo las iniciales
                if (user != null)
                {
                    string[] palabras = user.Per.NombreCompleto.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string nombre = user.Per.Per_SoloNom;
                    string apellido = user.Per.Per_SoloApe;
                    if (palabras.Length >= 2)
                    {
                        // Tomar los dos primeros nombres y obtener sus iniciales
                        string inicial1 = nombre.Substring(0, 1);
                        string inicial2 = apellido.Substring(0, 1);

                        // Concatenar las iniciales y devolver el resultado
                        ViewBag.Iniciales = inicial1 + inicial2;
                    }
                    else
                        ViewBag.Iniciales = "";
                }
                else
                    ViewBag.Iniciales = "";
            }
            else
            {
                filterContext.HttpContext.Response.Redirect(Url.Action("Login", "Account"));
            }
        }

        protected virtual void getPermisoUsuario(string pagina, int? id = null)
        {
            string habilitaEdicion = "";

            var jwt = Request.Cookies["JWTToken"];
            if (jwt != null)
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtTokenDecodificado = tokenHandler.ReadJwtToken(jwt);

                //SegUsu_Id
                var claimUserId = jwtTokenDecodificado.Claims.Where(x => x.Type == "SegUsuId").FirstOrDefault();

                // Compruebo si estoy entrando una vista de Presupuestos
                if (HttpContext.Request.Path.Value.ToLower().Contains("presupuestos"))
                {
                    // Si el id es distinto de null significa que se está consultando un presupuesto que ya existe
                    if (id != null)
                    {
                        var registro = PresupuestosAdmin.Get((int)id);

                        // ELABORACIÓN: el acceso es para todos los que tengan permiso, según seguridad.
                        if (registro.Clasificadores.Clas_Desc.Contains("ELABORACI"))
                        {
                            habilitaEdicion = "";
                        }
                        // REVISION SUPERVISOR: el rol DISEÑADOR puede entrar, pero solo como consulta. El rol ADMINISTRADOR o SUPERVISOR, tienen libre acceso.
                        else if (registro.Clasificadores.Clas_Desc == "REVISION SUPERVISOR" || registro.Clasificadores.Clas_Desc == "SIN CONFIRMAR")
                        {
                            habilitaEdicion = registro.Clasificadores.Clas_Desc;
                        }

                    }
                }

                if (claimUserId != null)
                {
                    var SegUsuId = int.Parse(claimUserId.Value);
                    
                    // Obtengo las "Paginas" del usuario logeado
                    var listaSeguridadUsuariosPaginas = SeguridadUsuariosPaginasAdmin.GetListByUser(SegUsuId);

                    // De las paginas encontradas, me quedo con la que se usa en la vista
                    var seguridadUsuario = listaSeguridadUsuariosPaginas.Where(x => x.SeguridadPaginas.SegPag_Nom == pagina).FirstOrDefault();

                    var permisoClasificadores = listaSeguridadUsuariosPaginas.Where(x => x.SeguridadPaginas.SegPag_Nom == "Clasificadores").FirstOrDefault();

                    //SegRol_Id
                    var claimRolId = jwtTokenDecodificado.Claims.Where(x => x.Type == "SegRolId").FirstOrDefault();

                    if (claimRolId != null)
                    {

                        var SegRolId = int.Parse(claimRolId.Value);

                        var seguridadRolPERSONA = SeguridadRolesAdmin.Get(SegRolId);

                        // Obtengo los RolesPaginas segun el rol del usuario logeado
                        var listaSeguridadRolesPaginas = SeguridadRolesPaginasAdmin.GetListByRol(SegRolId);

                        // Me quedo con los RolesPaginas que correspondan a la pagina de la vista
                        var seguridadRol = listaSeguridadRolesPaginas.Where(x => x.SeguridadPaginas.SegPag_Nom == pagina).FirstOrDefault();

                        ViewBag.Exportar = seguridadRol.SegRolPag_Expo || seguridadUsuario.SegPagUsu_Expo;

                        if (habilitaEdicion == "")
                            // Tendra permisos de alta si el _Alta del rol o de la pagina es true
                            ViewBag.Alta = seguridadRol.SegRolPag_Alta || seguridadUsuario.SegPagUsu_Alta;
                        else if (habilitaEdicion == "REVISION SUPERVISOR" && seguridadRolPERSONA.SegRol_Descr == "ADMINISTRADOR" || seguridadRolPERSONA.SegRol_Descr == "SUPERVISOR")
                            ViewBag.Alta = seguridadRol.SegRolPag_Alta || seguridadUsuario.SegPagUsu_Alta;
                        else if (habilitaEdicion == "SIN CONFIRMAR")
                            ViewBag.Alta = false;
                        else
                            ViewBag.Alta = false;

                        ViewBag.PaginaId = seguridadRol.SegPag_Id;
                        //ViewBag.EsAdmin = permiso.Where(x => x.SegRol_Id == user.SegRol_Id && x.SeguridadPaginas.SegPag_Nom == "Usuario").FirstOrDefault().SegRolPag_Alta || permiso2.Where(x => x.SeguridadPaginas.SegPag_Nom == "Usuario").FirstOrDefault().SegPagUsu_Alta;

                        var permisoRolClasificadores = listaSeguridadRolesPaginas.Where(x => x.SeguridadPaginas.SegPag_Nom == "Clasificadores").FirstOrDefault();

                        ViewBag.ClasAlta = permisoRolClasificadores.SegRolPag_Alta || permisoClasificadores.SegPagUsu_Alta;
                    }

                    else
                    {
                        ViewBag.Exportar = seguridadUsuario.SegPagUsu_Expo;
                        ViewBag.Alta = seguridadUsuario.SegPagUsu_Alta;
                        ViewBag.PaginaId = seguridadUsuario.SegPag_Id;
                        //ViewBag.EsAdmin = permiso2.Where(x => x.SeguridadPaginas.SegPag_Nom == "Usuario").FirstOrDefault().SegPagUsu_Alta;
                        if (permisoClasificadores != null)
                            ViewBag.ClasAlta = permisoClasificadores.SegPagUsu_Alta;
                    }
                }
            }
            else
            {
                new RedirectResult("~/Account/Login");
            }
        }
    }
}