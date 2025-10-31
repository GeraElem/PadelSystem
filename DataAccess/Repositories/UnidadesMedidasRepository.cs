using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class UnidadesMedidasRepository
    {
        public static List<UnidadesMedidas> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.UnidadesMedidas
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static UnidadesMedidas Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.UnidadesMedidas
                            .Include("Rubros")
                            .Include("RubrosSub")
                            where p.UnidMed_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(UnidadesMedidas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.UnidadesMedidas.FirstOrDefault(x => x.UnidMed_Id == varia.UnidMed_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(UnidadesMedidas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.UnidadesMedidas.Add(varia);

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
                    var valor = (from p in context.UnidadesMedidas where p.UnidMed_Id == id select p).FirstOrDefault();

                    context.UnidadesMedidas.Remove(valor);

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
