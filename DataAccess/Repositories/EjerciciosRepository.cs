using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    namespace DataAccess
    {
        public static class EjerciciosRepository
        {
            public static List<Ejercicios> GetList()
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.Ejercicios
                                .Include("EjerciciosUsuarios")
                                select p).OrderByDescending(x => x.Ejercicio).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static List<Ejercicios> GetListAbiertos()
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.Ejercicios
                                where p.Ejer_Abierto
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static Ejercicios Get(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.Ejercicios
                                where p.Ejercicio == id
                                select p).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static Ejercicios GetAbierto()
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.Ejercicios
                                select p).OrderByDescending(x => x.Ejercicio).ToList().FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static Ejercicios GetUltimo()
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.Ejercicios
                                select p).OrderByDescending(x => x.Ejercicio).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static void Insert(Ejercicios varia)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        context.Ejercicios.Add(varia);

                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static void Update(Ejercicios varia)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var viejo = context.Ejercicios.FirstOrDefault(x => x.Ejercicio == varia.Ejercicio);

                        context.Entry(viejo).CurrentValues.SetValues(varia);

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
