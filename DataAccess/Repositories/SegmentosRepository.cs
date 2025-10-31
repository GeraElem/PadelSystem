using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class SegmentosRepository
    {
        public static List<Segmentos> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Segmentos
                            select p).OrderBy(x => x.Segm_Codigo).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Segmentos Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Segmentos
                            where p.Segm_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Update(Segmentos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.Segmentos.FirstOrDefault(x => x.Segm_Id == varia.Segm_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(Segmentos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Segmentos.Add(varia);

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
                    var valor = (from p in context.Segmentos where p.Segm_Id == id select p).FirstOrDefault();

                    context.Segmentos.Remove(valor);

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
