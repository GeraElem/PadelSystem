using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    namespace DataAccess
    {
        public static class EjerciciosUsuariosRepository
        {
            public static List<EjerciciosUsuarios> GetListByEjercicio(int ejercicio)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.EjerciciosUsuarios
                            .Include("Ejercicios")
                            .Include("SegUsu.Per")
                                where p.Ejercicio == ejercicio
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static EjerciciosUsuarios Get(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.EjerciciosUsuarios
                                .Include("Ejercicios")
                                .Include("SegUsu")
                                where p.EjerUsu_Id == id
                                select p).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static void Insert(EjerciciosUsuarios varia)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        context.EjerciciosUsuarios.Add(varia);

                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static void Update(EjerciciosUsuarios varia)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var viejo = context.EjerciciosUsuarios.FirstOrDefault(x => x.Ejercicio == varia.Ejercicio);

                        context.Entry(viejo).CurrentValues.SetValues(varia);

                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static void Delete(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var valor = (from p in context.EjerciciosUsuarios where p.EjerUsu_Id == id select p).FirstOrDefault();

                        context.EjerciciosUsuarios.Remove(valor);

                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }
        }
    }
}
