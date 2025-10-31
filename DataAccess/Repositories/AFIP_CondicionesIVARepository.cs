using FacturaElectronicaProd.ConsumirWSFE.ClasesRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class AFIP_CondicionesIVARepository
    {
        public static List<AFIP_CondicionesIVA> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.AFIP_CondicionesIVA
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
        public static AFIP_CondicionesIVA Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.AFIP_CondicionesIVA
                            where p.AFIP_CondIVA_Cod == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
        public static AFIP_CondicionesIVA Get(string desc)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.AFIP_CondicionesIVA
                            where p.AFIP_CondIVA_Desc == desc
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void AFIP_RG5616(DetRequest detReq, Ventas venta)
        {
            //o Ley 27743
            detReq.monId = venta.Clas_Moneda_Id == null ? "PES" : ClasificadoresRepository.Get(venta.Clas_Moneda_Id.Value).Clas_Abrev;
            detReq.monCotiz = (venta.Ven_Cotizacion == 0 || venta.Clas_Moneda_Id == 77) ? 1 : obtenerCotizacionAFIP(detReq.monId, venta.Ven_Fec).cotizacion.MonCotiz;
            detReq.monCotizSpecified = true;
            detReq.canMisMonExt = detReq.monId == "PES" ? "N" : "S";
            detReq.condicionIVAReceptorId = (int)venta.AFIP_CondicionIVA_Id;
        }

        public static FacturaElectronicaProd.ConsumirWSFE.ClasesResponse.FECotizacionResponse obtenerCotizacionAFIP(string moneda, DateTime fecha)
        {
            try
            {
                var fechaSolicitud = fecha.AddDays(-1).ToString("yyyyMMdd");

                var facturaElectronica = new FacturaElectronicaProd.ConsumirWSFE.FEParamGetCotizacion();
                var cotizacionData = facturaElectronica.obenerCotizacion(moneda, fechaSolicitud);

                if (cotizacionData.errores != null)
                {
                    throw new Exception("No se encontró cotización para la fecha en los registros de AFIP");
                }

                return cotizacionData;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
    }
}
