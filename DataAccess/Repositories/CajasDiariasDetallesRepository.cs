using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class CajasDiariasDetallesRepository
    {
        public static List<sp_CajaDiariaReturnModel> GetListSinCerrar(DateTime fecha, int usuarioId, bool cierre)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return context.sp_CajaDiaria(fecha, usuarioId, cierre).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<CajasDiariasDetalles> GetList(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CajasDiariasDetalles
                            .Include("CajasDiarias.VentasFormasPagos.Clas_ForPag")
                            .Include("CajasDiarias.VentasFormasPagos.Clas_MonedasTipos")
                            where p.CD_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<sp_CajaDiariaDetalleReturnModel> GetListFormasPago(DateTime fecha, string forma, string moneda, int usuarioId, bool cierre)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return context.sp_CajaDiariaDetalle(fecha, forma, moneda, usuarioId, cierre).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
    }
}
