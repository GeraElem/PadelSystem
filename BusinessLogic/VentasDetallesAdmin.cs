using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class VentasDetallesAdmin
    {
        public static object GetListByVenJsonFacturaManual(int id)
        {
            try
            {
                return VentasDetallesRepository.GetListByVen(id).Select(per =>
                    new
                    {
                        id = per.VenDet_Id,
                        articulo = per.VenDet_Desc,
                        cantidad = per.VenDet_Cant,
                        importe = (per.VenDet_PrecioVenta + per.VenDet_Bonif).ToString("0.00"),
                        boniPorc = (per.VenDet_Bonif / per.VenDet_PrecioVenta * 100).ToString("0.00"),
                        boniImpo = per.VenDet_Bonif.ToString("0.00"),
                        subtotal = per.VenDet_PrecioVenta.ToString("0.00"),
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
