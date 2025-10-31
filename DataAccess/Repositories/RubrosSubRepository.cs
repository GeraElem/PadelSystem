using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class RubrosSubRepository
    {
        public static List<RubrosSub> GetListByRubro(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.RubrosSub
                            .Include("UnidadesMedidas")
                            where p.Rub_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<RubrosSub> GetListByUnidadMedida(int unidadMedidaId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.RubrosSub
                            .Include("Rubros")
                            where p.UnidMed_Id == unidadMedidaId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<RubrosSub> GetListByRubro_VistaCompleto(int rubroId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.RubrosSub
                            where p.Rub_Id == rubroId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static RubrosSub Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.RubrosSub
                            where p.RubSub_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Update(RubrosSub varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.RubrosSub.FirstOrDefault(x => x.RubSub_Id == varia.RubSub_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(RubrosSub varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.RubrosSub.Add(varia);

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
                    var valor = (from p in context.RubrosSub where p.RubSub_Id == id select p).FirstOrDefault();

                    context.RubrosSub.Remove(valor);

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
