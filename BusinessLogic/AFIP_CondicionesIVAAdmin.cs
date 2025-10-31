using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class AFIP_CondicionesIVAAdmin
    {
        public static List<AFIP_CondicionesIVA> GetList()
        {
            try
            {
                return AFIP_CondicionesIVARepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson()
        {
            try
            {
                return AFIP_CondicionesIVARepository.GetList().Select(per =>
                    new
                    {
                        cod = per.AFIP_CondIVA_Cod,
                        descripcion = per.AFIP_CondIVA_Desc,
                        claseComp = per.AFIP_CondIVA_ClaseComp,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static AFIP_CondicionesIVA Get(int id)
        {
            try
            {
                return AFIP_CondicionesIVARepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static AFIP_CondicionesIVA Get(string desc)
        {
            try
            {
                return AFIP_CondicionesIVARepository.Get(desc);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static double GetCotizacionAFIP(string moneda, DateTime fecha)
        {
            try
            {
                var data = AFIP_CondicionesIVARepository.obtenerCotizacionAFIP(moneda, fecha);

                return data.cotizacion.MonCotiz;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
