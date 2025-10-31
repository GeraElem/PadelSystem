using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class SeguridadUsuariosFavoritosRepository
    {
        public static List<SeguridadUsuariosFavoritos> GetListPorUsuario(int segUsuId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.SeguridadUsuariosFavoritos
                            where p.SegUsu_Id == segUsuId
                            select p).OrderByDescending(x => x.SegUsuFav_Nombre).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Insert(SeguridadUsuariosFavoritos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.SeguridadUsuariosFavoritos.Add(varia);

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
                    var valor = (from p in context.SeguridadUsuariosFavoritos where p.SegUsuFav_Id == id select p).FirstOrDefault();

                    context.SeguridadUsuariosFavoritos.Remove(valor);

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
