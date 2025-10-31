using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class AFIP_FormulariosCodigosAdmin
    {
        public static AFIP_FormulariosCodigos Get(string nombre)
        {
            try
            {
                return AFIP_FormulariosCodigosRepository.Get(nombre);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static List<AFIP_FormulariosCodigos> GetList()
        {
            try
            {
                return AFIP_FormulariosCodigosRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<AFIP_FormulariosCodigos> GetListByCondicionIVA(string condicionIva, bool impFiscal)
        {
            try
            {
                return AFIP_FormulariosCodigosRepository.GetListByCondicionIVA(condicionIva, impFiscal);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<AFIP_FormulariosCodigos> GetListByNombre(string nombre, bool impFiscal)
        {
            try
            {
                return AFIP_FormulariosCodigosRepository.GetListByNombre(nombre, impFiscal);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
