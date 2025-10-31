using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Web;
using Azure.Core;
using BusinessLogic;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Gepeto9.Models
{

    public class Autorizacion : Attribute, IAuthorizationFilter
    {
        //Property to allow array instead of single string.
        private string[] _authorizedRoles;
        public string[] AuthorizedRoles
        {
            get { return _authorizedRoles ?? new string[0]; }
            set { _authorizedRoles = value; }
        }


        private string _page;
        public string Page
        {
            get { return _page; }
            set { _page = value; }
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var _JWT = context.HttpContext.RequestServices.GetService<JWT>();
            
            ////If its an unauthorized/timed out ajax request go to top window and redirect to logon.
            //if (filterContext.Result is HttpUnauthorizedResult && filterContext.HttpContext.Request.IsAjaxRequest())
            //            filterContext.Result = new JavaScriptResult() { Script = top.location = '/Account/LogOn?Expired=1'; };

            //If authorization results in HttpUnauthorizedResult, redirect to error page instead of Logon page.
            if (context.Result is UnauthorizedResult)
                context.Result = new RedirectResult("~/Account/Login");

            var user = new SeguridadUsuarios();
            //obtener el token
            var jwt = context.HttpContext.Request.Cookies["JWTToken"];
            if (jwt != null)
            {
                var segUsuId = _JWT.GetValorToken("SegUsuId");
                user = SeguridadUsuariosAdmin.Get(segUsuId);
                
                var paginas = Page.Split(',').ToList();
                if (user.SegRol_Id != null)
                {
                    //si tiene alguno de los permisos en la lista, permite ingresar
                    if (paginas.Any(pag => SeguridadRolesPaginasAdmin.GetPermisoVerByRol((int)user.SegRol_Id, pag) || SeguridadUsuariosPaginasAdmin.GetPermisoVerByUsuario(segUsuId, pag)))
                    {
                        _JWT.RefrescarToken(jwt);
                    }
                    else
                    {
                        context.Result = new RedirectToRouteResult(
                            new RouteValueDictionary(
                                new
                                {
                                    controller = "Seguridad",
                                    action = "AccesoDenegado",
                                    permiso = Page
                                })
                        );
                    }
                }
            }
            //si esta vencido mando al login
            else
            {
                var esAjax = context.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
                if (esAjax)
                {
                    context.HttpContext.Response.StatusCode = 403;
                }
                else
                {
                    context.HttpContext.Response.Redirect("~/Account/Login", true);
                }
            }

        }
    }
}