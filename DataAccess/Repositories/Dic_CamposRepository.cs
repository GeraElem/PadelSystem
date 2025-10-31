using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public static class Dic_CamposRepository
    {
        public static List<Dic_Campos> GetListByTablaActivo(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.Dic_Campos
                            where p.Tab_Id == id && p.Cam_Visible
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static Dic_Campos GetCampoByNombre(string nombreCampo)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.Dic_Campos
                            where p.Cam_Nom == nombreCampo
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
    }
}
