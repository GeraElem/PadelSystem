using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    namespace DataAccess
    {
        public static class AsientosRepository
        {
            public static List<Asientos> GetList()
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.Asientos
                                select p).OrderByDescending(x => x.Asi_Fecha).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información.");
                }
            }

            public static List<Asientos> GetListByEjercicio(int ejercicio)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.Asientos
                                where p.Ejercicio == ejercicio
                                select p).OrderByDescending(x => x.Asi_Fecha).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información.");
                }
            }

            public static Asientos Get(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.Asientos
                                    .Include("AsientosDetalles")
                                where p.Asi_Id == id
                                select p).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información.");
                }
            }

            public static void Insert(Asientos varia, List<AsientosDetalles> detalles)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        context.Asientos.Add(varia);
                        
                        context.AsientosDetalles.AddRange(detalles);

                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static void Update(Asientos varia, List<AsientosDetalles> detalles)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var viejo = context.Asientos.FirstOrDefault(x => x.Asi_Id == varia.Asi_Id);

                        context.Entry(viejo).CurrentValues.SetValues(varia);

                        var detallesOriginales = (from p in context.AsientosDetalles
                                                  where p.Asi_Id == varia.Asi_Id
                                                  select p).ToList();

                        // ACTUALIZO/BORRO LOS ASIENTOS DETALLES
                        foreach (var item in detallesOriginales)
                        {
                            var existe = detalles.Where(x => x.AsiDet_Id == item.AsiDet_Id).FirstOrDefault();

                            //si existe actualizo la informacion
                            if (existe != null)
                            {
                                var viejoDetalle = context.AsientosDetalles.FirstOrDefault(x => x.AsiDet_Id == existe.AsiDet_Id);

                                item.AudUser = varia.AudUser;
                                item.AudFecha = varia.AudFecha;

                                context.Entry(viejoDetalle).CurrentValues.SetValues(existe);
                            }
                            else
                            {
                                //si no existe elimino el registro
                                context.AsientosDetalles.Remove(item);
                            }
                        }

                        //CARGO LOS ASIENTOS DETALLES NUEVOS
                        if (detalles != null)
                            foreach (var item in detalles.Where(x => x.AsiDet_Id == 0).ToList())
                            {
                                context.AsientosDetalles.Add(item);
                            }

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
                        var valor = (from p in context.Asientos where p.Asi_Id == id select p).FirstOrDefault();

                        var detalles = (from p in context.AsientosDetalles where p.Asi_Id == id select p).ToList();
                        
                        context.AsientosDetalles.RemoveRange(detalles);

                        context.Asientos.Remove(valor);
                        
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static int Ultimo()
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var ultimo = (from p in context.Asientos
                                      select p).OrderByDescending(x => x.Asi_Nro).FirstOrDefault();

                        return ultimo != null ? ultimo.Asi_Nro + 1 : 1;
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información.");
                }
            }
        }
    }
}
