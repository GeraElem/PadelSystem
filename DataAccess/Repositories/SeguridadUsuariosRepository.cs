using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class SeguridadUsuariosRepository
    {
        public static SeguridadUsuarios Login(int pUsername)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return 
                        (from p in context.SeguridadUsuarios.Include("Per")
                         where p.Per.Per_Cuil_Doc == pUsername
                         select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<SeguridadUsuarios> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.SeguridadUsuarios
                            .Include("Per")
                            .Include("SeguridadRoles")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
        public static List<SeguridadUsuarios> GetListActivos()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.SeguridadUsuarios.Include("Per.Empleados")
                            where !p.SegUsu_FecBaja.HasValue
                            orderby p.Per.Per_Ape
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<SeguridadUsuarios> GetListDisponiblesParaExportacion(int exportacionId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.SeguridadUsuarios
                            .Include("Per.Empleados")
                            where !p.SegUsu_FecBaja.HasValue && p.ExportacionesUsuarios_SegUsu_Id.Any(x => x.Exp_Id == exportacionId) == false
                            orderby p.Per.Per_Ape
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static SeguridadUsuarios Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.SeguridadUsuarios
                            .Include("Per.Empleados")
                            .Include("SeguridadRoles")
                            where p.SegUsu_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(SeguridadUsuarios varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.SeguridadUsuarios.Add(varia);

                    var paginas = SeguridadPaginasRepository.GetList();
                    foreach (var item in paginas)
                    {
                        var algo = new SeguridadUsuariosPaginas();
                        algo.SegPagUsu_Alta = false;
                        algo.SegPagUsu_Expo = false;
                        algo.SegPagUsu_Ver = false;
                        algo.SegPag_Id = item.SegPag_Id;
                        algo.SeguridadUsuarios = varia;
                        context.SeguridadUsuariosPaginas.Add(algo);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueUsuario"))
                    throw new Exception("Ya existe un usuario con ese nombre.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(SeguridadUsuarios varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.SeguridadUsuarios.FirstOrDefault(x => x.SegUsu_Id == varia.SegUsu_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueUsuario"))
                    throw new Exception("Ya existe un usuario con ese nombre.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
