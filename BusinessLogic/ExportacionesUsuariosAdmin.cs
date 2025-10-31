using DataAccess;

namespace BusinessLogic
{
    public static class ExportacionesUsuariosAdmin
    {
        public static object GetListByExportacionJson(int id)
        {
            try
            {
                return ExportacionesUsuariosRepository.GetListByExportacion(id).Select(
                        per =>
                            new
                            {
                                id = per.ExpUsu_Id,
                                usuario = per.SegUsu.Per.NombreCompleto
                            }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Insert(ExportacionesUsuarios model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                ExportacionesUsuariosRepository.Insert(model);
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
                ExportacionesUsuariosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
