using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    namespace DataAccess
    {
        public static class PresupuestosItemsRepository
        {
            public static List<PresupuestosItems> GetListByPresupuesto(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.PresupuestosItems
                                .Include("Segmentos")
                                where p.Pres_Id == id
                                select p).OrderBy(x => x.PresItem_Renglon).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static PresupuestosItems Get(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.PresupuestosItems
                                where p.PresItem_Id == id
                                select p).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static PresupuestosItems GetPersonalizado(int id, string[] joins)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var query = context.PresupuestosItems.AsQueryable();

                        // Aplicar los Includes
                        foreach (var join in joins)
                        {
                            query = query.Include(join);
                        }

                        // Filtrar por el id
                        return query.FirstOrDefault(c => c.PresItem_Id == id);
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
                }
            }

            public static void Insert(PresupuestosItems varia)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        context.PresupuestosItems.Add(varia);
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static void Update(PresupuestosItems varia)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var viejo = context.PresupuestosItems.FirstOrDefault(x => x.PresItem_Id == varia.PresItem_Id);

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
                        var valor = (from p in context.PresupuestosItems where p.PresItem_Id == id select p).FirstOrDefault();
                        
                        var itemsMateriales = (from p in context.PresupuestosItemsMateriales where p.PreItm_Id == id select p).ToList();

                        foreach (var item in itemsMateriales)
                        {
                            var itemsMaterialesCostos = (from p in context.PresupuestosItemsMaterialesCostos where p.PreItmMat_Id == item.PreItmMat_Id select p).ToList();
                         
                            context.PresupuestosItemsMaterialesCostos.RemoveRange(itemsMaterialesCostos);
                        }

                        context.PresupuestosItemsMateriales.RemoveRange(itemsMateriales);

                        context.PresupuestosItems.Remove(valor);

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
