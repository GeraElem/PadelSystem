using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class AFIP_FormulariosCodigosRepository
    {
        public static AFIP_FormulariosCodigos Get(string nombre)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.AFIP_FormulariosCodigos
                            where p.AFIP_FormCod_Form == nombre
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<AFIP_FormulariosCodigos> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.AFIP_FormulariosCodigos
                            where p.AFIP_FormCod_Visible
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<AFIP_FormulariosCodigos> GetListByCondicionIVA(string condicionIva, bool impFiscal)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var letra = condicionIva == "RI" ? " A" : " B";

                    return (from p in context.AFIP_FormulariosCodigos
                            where p.AFIP_FormCod_Visible
                                  && (p.AFIP_FormCod_Form.Contains(letra) || p.AFIP_FormCod_Form.Contains("REMITO"))
                                  && p.AFIP_FormCod_ImpFis == impFiscal
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<AFIP_FormulariosCodigos> GetListByNombre(string nombre, bool impFiscal)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.AFIP_FormulariosCodigos
                            where p.AFIP_FormCod_Visible
                                  && (p.AFIP_FormCod_Form.Contains(nombre))
                                  && p.AFIP_FormCod_ImpFis == impFiscal
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
    }
}
