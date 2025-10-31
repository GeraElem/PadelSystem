using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public static class ProveedoresMaterialesRepository
    {
        public static ProveedoresMateriales Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ProveedoresMateriales
                            .Include("Materiales.MaterialesPrecios")
                            .Include("Proveedores.Personas")
                            where p.ProvMat_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<ProveedoresMateriales> GetListByProveedor(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ProveedoresMateriales
                            .Include("Materiales.Rubros.UnidadesMedidas")
                            .Include("Materiales.RubrosSub.UnidadesMedidas")
                            where p.Prov_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Update(ProveedoresMateriales varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.ProveedoresMateriales.FirstOrDefault(x => x.ProvMat_Id == varia.ProvMat_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
        public static void Insert(ProveedoresMateriales varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.ProveedoresMateriales.Add(varia);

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
