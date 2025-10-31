using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class PresupuestosTotalesRepository
    {
        public static List<PresupuestosTotales> GetListByPresupuesto(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PresupuestosTotales
                            where p.Pres_Id == id
                            select p).OrderByDescending(x => x.PresTot_Fecha).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(PresupuestosTotales varia, List<PresupuestosItemsMaterialesCostos> costos)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.PresupuestosTotales.Add(varia);

                    foreach (var item in costos)
                    {
                        var viejo = context.PresupuestosItemsMaterialesCostos.FirstOrDefault(x => x.PresItemMatCos_Id == item.PresItemMatCos_Id);

                        context.Entry(viejo).CurrentValues.SetValues(item);
                    }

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
