using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class RubrosRepository
    {
        public static List<Rubros> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Rubros
                            .Include("UnidadesMedidas")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Rubros> GetList_VistaCompleto()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Rubros
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Rubros> GetListByUnidadMedida_NoSub(int unidadMedidaId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Rubros
                            where p.UnidMed_Id == unidadMedidaId && p.Rub_Subrubro == false
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Rubros Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Rubros
                            .Include("RubrosSub")
                            where p.Rub_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Update(Rubros varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.Rubros.FirstOrDefault(x => x.Rub_Id == varia.Rub_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(Rubros varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Rubros.Add(varia);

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
                    var valor = (from p in context.Rubros where p.Rub_Id == id select p).FirstOrDefault();

                    context.Rubros.Remove(valor);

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
