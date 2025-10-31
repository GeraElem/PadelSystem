using DataAccess;

namespace BusinessLogic
{
    public static class SeguridadUsuariosFavoritosAdmin
    {
        public static object GetListPorUsuarioJson(int userId)
        {
            try
            {
                return SeguridadUsuariosFavoritosRepository.GetListPorUsuario(userId).Select(per =>
                new
                {
                    id = per.SegUsuFav_Id,
                    url = per.SegUsuFav_URL,
                    nombre = per.SegUsuFav_Nombre,
                }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(SeguridadUsuariosFavoritos model)
        {
            try
            {
                SeguridadUsuariosFavoritosRepository.Insert(model);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                SeguridadUsuariosFavoritosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
