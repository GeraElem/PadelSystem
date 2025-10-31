using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class Dic_CamposAdmin
    {
        public static List<Dic_Campos> GetListByTablaActivo(int id)
        {
            try
            {
                return Dic_CamposRepository.GetListByTablaActivo(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Dic_Campos GetCampoByNombre(string nombreCampo)
        {
            try
            {
                return Dic_CamposRepository.GetCampoByNombre(nombreCampo);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
