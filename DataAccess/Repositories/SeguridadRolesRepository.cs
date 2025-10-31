using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataAccess
{
    public static class SeguridadRolesRepository
    {
        public static List<SeguridadRoles> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.SeguridadRoles
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static SeguridadRoles Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.SeguridadRoles
                            where p.SegRol_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(SeguridadRoles varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.SeguridadRoles.Add(varia);

                    var paginas = SeguridadPaginasRepository.GetList();
                    foreach (var item in paginas)
                    {
                        var algo = new SeguridadRolesPaginas
                        {
                            SegRolPag_Alta = false,
                            SegRolPag_Expo = false,
                            SegRolPag_Ver = false,
                            SegPag_Id = item.SegPag_Id,
                            SeguridadRoles = varia
                        };
                        context.SeguridadRolesPaginas.Add(algo);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueRoles"))
                    throw new Exception("Ya existe un rol con ese nombre.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(SeguridadRoles varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.SeguridadRoles.FirstOrDefault(x => x.SegRol_Id == varia.SegRol_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueRoles"))
                    throw new Exception("Ya existe un rol con ese nombre.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static List<SeguridadRoles> GetListOrdenado()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.SeguridadRoles
                            select p).OrderBy(x => x.SegRol_Descr).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
    }
}
