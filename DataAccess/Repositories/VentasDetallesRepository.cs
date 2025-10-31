using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class VentasDetallesRepository
    {
        public static List<VentasDetalles> GetListByVen(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.VentasDetalles
                            .Include("AFIP_TiposIVA")
                            .Include(x => x.Ventas)
                            where p.Ven_Id == id
                            && !p.VenDet_Desc.Contains("INTERESES")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        /// <summary>
        /// verifica si la lista o el ventadetalle individual y si el campo VenDet_Cotizacion = 0 poner un 1.
        /// </summary>
        /// <param name="ventaDetalle"></param>
        /// <param name="venta"></param>
        public static void CorregirCotizacion(List<VentasDetalles> listaVentasDetalles, Ventas venta)
        {
            var monedaPesos = ClasificadoresRepository.Get("PES", "Monedas Tipos").Clas_Id;
            foreach (var ventaDetalle in listaVentasDetalles)
            {

                if (venta.Clas_Moneda_Id != monedaPesos)
                    ventaDetalle.VenDet_Cotizacion = venta.Ven_Cotizacion;

                if (ventaDetalle.VenDet_Cotizacion == 0)
                    ventaDetalle.VenDet_Cotizacion = 1;
            }
        }
    }
}
