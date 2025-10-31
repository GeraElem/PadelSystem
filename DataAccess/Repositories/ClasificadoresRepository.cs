using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public static class ClasificadoresRepository
    {


        public static List<Clasificadores> GetListApp()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores
                            .Include("Clasificadores1")
                            .Include("Clasificadores2")                            
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
        public static List<Clasificadores> GetList(string tabla)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores
                            .Include("Clasificadores1")
                            .Include("Clasificadores2")
                        where p.Clas_Tabla == tabla select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Clasificadores> GetListPrimerNivel(string tabla)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores
                            .Include("Clasificadores1")
                            .Include("Clasificadores2")
                            where ((p.Clas_Tabla == tabla)&(p.Clas_Padre == null))
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Clasificadores> GetListByPalabra(string tabla)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores
                            .Include("Clasificadores1")
                            .Include("Clasificadores2")
                        where p.Clas_Desc.Contains(tabla)
                        select p).OrderByDescending(x=>x.Clas_Desc).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<string> GetTablas()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores select p).Select(i => i.Clas_Tabla).Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Clasificadores Get(string abrev, string tabla)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores
                            where p.Clas_Abrev == abrev &&
                                    p.Clas_Tabla == tabla
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Clasificadores GetByNombre(string nombre, string tabla)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores
                            where p.Clas_Desc == nombre &&
                                    p.Clas_Tabla == tabla
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Clasificadores GetById(int id, string tabla)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores.Include("Clasificadores2")
                            where p.Clas_Id == id &&
                                    p.Clas_Tabla == tabla
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Clasificadores Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores.Include("Clasificadores2") where p.Clas_Id == id select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Clasificadores> GetListByTabla(string tabla, string palabra, int? idPropio)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores
                            where p.Clas_Tabla == tabla &&
                                  (p.Clas_Desc.Contains(palabra) || palabra == null) &&
                                  p.Clas_Padre == null &&
                                  (idPropio == null || p.Clas_Id != idPropio)
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Clasificadores> GetListByTablaAndPreviousId(string tabla, int id, string palabra, int? idPropio)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores
                            where p.Clas_Tabla == tabla &&
                                  p.Clas_Padre == id &&
                                  (p.Clas_Desc.Contains(palabra) || palabra == null) &&
                                  (idPropio == null || p.Clas_Id != idPropio)
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Update(Clasificadores varia, Clasificadores padreNuevo, Clasificadores padreOriginal)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    if (padreOriginal.Clas_Id > 0)
                    {
                        var viejo = context.Clasificadores.FirstOrDefault(x => x.Clas_Id == padreOriginal.Clas_Id);

                        context.Entry(viejo).CurrentValues.SetValues(padreOriginal);
                    }

                    if (padreNuevo.Clas_Id > 0)
                    {
                        var viejo = context.Clasificadores.FirstOrDefault(x => x.Clas_Id == padreNuevo.Clas_Id);

                        context.Entry(viejo).CurrentValues.SetValues(padreNuevo);
                    }

                    var viejoRegistro = context.Clasificadores.FirstOrDefault(x => x.Clas_Id == varia.Clas_Id);

                    context.Entry(viejoRegistro).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Clasificadores> GetListHijos(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Clasificadores
                            .Include("Clasificadores1")
                            .Include("Clasificadores2")
                        where p.Clas_Padre == id
                        select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(Clasificadores varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Clasificadores.Add(varia);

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
                    var valor = (from p in context.Clasificadores where p.Clas_Id == id select p).FirstOrDefault();

                    context.Clasificadores.Remove(valor);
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
