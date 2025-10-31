using System;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Web;
using BusinessLogic;
using BusinessLogic.Utiless;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Utiles = BusinessLogic.Utiles;

namespace Gepeto9.Controllers
{
    public class AccountController : Controller
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        private readonly MyDbContext _context;

        public AccountController(JWT jwt, IConfiguration configuration, MyDbContext context)
        {
            _JWT = jwt;
            _configuration = configuration;
            _context = context;
        }

        public ActionResult Login()
        {
            var jwt = Request.Cookies["JWTToken"];
            if (jwt == null)
            {
                var connStr = _context.Database.GetDbConnection().ConnectionString;
                bool esProduccion = connStr.Contains("_Prod", StringComparison.OrdinalIgnoreCase);
                ViewBag.Produccion = esProduccion;
                return View();
            }
            //si tiene token entonces redirigir a vista Index de HomeController
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public JsonResult Login(int user, string password)
        {
            try
            {
                try
                {
                    //VERIFICO SI EL USUARIO EXISTE
                    var oUser = SeguridadUsuariosAdmin.Login(user);
                    if (oUser != null)
                    {
                        //VERIFICO SI EL USUARIO FUE DADO DE BAJA
                        if (oUser.SegUsu_FecBaja != null && oUser.SegUsu_FecBaja < DateTime.Now)
                        {
                            throw new Exception("Usuario deshabilitado.");
                        }

                        //VERIFICO QUE LA CONTRASEÑA SEA CORRECTA
                        //if (oUser.SegUsu_Pass == Utiles.Sha512(password, oUser.Salt))
                        if (oUser.SegUsu_Pass == Security.GetSHA512WithSalt(password, oUser.Salt))
                        {

                            var roles = new string[] { "SuperAdmin", "Admin" };
                            var jwtSecurityToken = _JWT.GenerateJwtToken(user, roles.ToList());
                            var validUserName = _JWT.ValidateToken(jwtSecurityToken);

                            var expires = DateTime.Now.AddMinutes(Convert.ToDouble(_configuration.GetValue<string>("config:JwtExpireMinutes")));


                            CookieOptions cookie = new CookieOptions();
                            cookie.Expires = expires;
                            cookie.HttpOnly = true;
                            Response.Cookies.Append("JWTToken", jwtSecurityToken, cookie);
                            
                            //var cambioPassword = Utiles.Sha512(oUser.Per.Per_Cuil_Doc.ToString(), oUser.Salt) != oUser.SegUsu_Pass;
                            var cambioPassword = Security.GetSHA512WithSalt(oUser.Per.Per_Cuil_Doc.ToString(), oUser.Salt) != oUser.SegUsu_Pass;

                            return Json(new { success = true, msg = "", cambioPassword = cambioPassword });
                        }
                        throw new Exception("Contraseña o usuario incorrecto.");
                    }
                    throw new Exception("Usuario inexistente.");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public ActionResult CambiarPassword()
        {

            return View();
        }

        [HttpPost]
        public JsonResult CambiarPassword(string pass, string passActual)
        {
            try
            {
                var usuario = SeguridadUsuariosAdmin.Get(_JWT.GetValorToken("SegUsuId"));

                if (usuario.SegUsu_Pass != Security.GetSHA512WithSalt(passActual, usuario.Salt))
                    throw new Exception("La contraseña debe ser distinta.");

                usuario.SegUsu_Pass = pass;
                SeguridadUsuariosAdmin.InsertOrUpdate(usuario);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public ActionResult LogOff()
        {
            if (Request.Cookies["JWTToken"] != null)
            {
                CookieOptions cookie = new CookieOptions(); 
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Append("JWTToken","",cookie);
            }
            return RedirectToAction("Login", "Account");
        }
    }
}
