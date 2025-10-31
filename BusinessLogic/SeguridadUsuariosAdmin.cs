using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using BusinessLogic.Utiless;
using DataAccess;
using Microsoft.IdentityModel.Tokens;
namespace BusinessLogic
{
    public static class SeguridadUsuariosAdmin
    {
        public static SeguridadUsuarios Login(int pUsername)
        {
            try
            {
                return SeguridadUsuariosRepository.Login(pUsername);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(SeguridadUsuarios model)
        {
            try
            {
                if (model.SegUsu_Id > 0)
                {
                    var usuMod = SeguridadUsuariosRepository.Get(model.SegUsu_Id);
                    if (!string.IsNullOrEmpty(model.SegUsu_Pass))
                    {
                        usuMod.Salt = Utiles.RandomNumbers(20);
                        //usuMod.SegUsu_Pass = Utiles.Sha512(model.SegUsu_Pass.Trim(), usuMod.Salt);
                        usuMod.SegUsu_Pass = Security.GetSHA512WithSalt(model.SegUsu_Pass.Trim(), usuMod.Salt);
                    }

                    usuMod.SegRol_Id = model.SegRol_Id;
                    usuMod.SegUsu_FecBaja = model.SegUsu_FecBaja;

                    SeguridadUsuariosRepository.Update(usuMod);
                }
                else
                {
                    var persona = PersonasRepository.Get((int)model.Per_Id);
                    model.SegUsu_FecAlta = DateTime.Now;
                    model.Salt = Utiles.RandomNumbers(20);

                    model.SegUsu_Pass = Utiles.Sha512(persona.Per_Cuil_Doc.ToString().Trim(), model.Salt);
                    SeguridadUsuariosRepository.Insert(model);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<SeguridadUsuarios> GetList()
        {
            try
            {
                return SeguridadUsuariosRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<SeguridadUsuarios> GetListActivos()
        {
            try
            {
                var lista = SeguridadUsuariosRepository.GetListActivos();
                return lista;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<SeguridadUsuarios> GetListDisponiblesParaExportacion(int exportacionId)
        {
            try
            {
                var lista = SeguridadUsuariosRepository.GetListDisponiblesParaExportacion(exportacionId);
                return lista;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetJsonList()
        {
            try
            {
                return SeguridadUsuariosRepository.GetList().Select(per =>
                    new
                    {
                        id = per.SegUsu_Id,
                        persona = per.Per.NombreCompleto,
                        usuario = per.Per.Per_Cuil_Doc + " - " + per.Per.NombreCompleto,
                        rol = per.SeguridadRoles != null ? per.SeguridadRoles.SegRol_Descr : "",
                        rolId = per.SeguridadRoles != null ? per.SegRol_Id.ToString() : "",
                        fechaAlta = per.SegUsu_FecAlta.ToString("dd/MM/yyyy"),
                        fechaBaja = per.SegUsu_FecBaja.HasValue ? per.SegUsu_FecBaja.Value.ToString("dd/MM/yyyy") : "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static SeguridadUsuarios Get(int id)
        {
            try
            {
                return SeguridadUsuariosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static SeguridadUsuarios GetByDoc(int id)
        {
            try
            {
                return SeguridadUsuariosRepository.Login(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void ResetearContraseña(SeguridadUsuarios usuario)
        {
            try
            {
                SeguridadUsuariosRepository.Update(usuario);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
