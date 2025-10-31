using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public partial class Ventas
    {
        public string ReciboCompleto
        {
            get { return ForPunVen_Nom + " " + ForPunVen_Punto.ToString().PadLeft(4, '0') + "-" + ForPunVen_Nro.ToString().PadLeft(8, '0'); }
        }

        public decimal ImporteTotal
        {
            get
            {
                //parseCurrency(data[i].importe) - (100 * parseCurrency(data[i].importe) / (100 + parseCurrency(data[i].interes)))
                return ForPunVen_Nom != null ? (ForPunVen_Nom.Contains("FACTURA") ? Ven_Total : Ven_Total + VentasFormasPagos.Sum(x =>
                        x.TarjetasCuotas != null && x.TarjetasCuotas.TarCuo_Interes > 0
                            ? x.VenForPag_Imp - (100 * x.VenForPag_Imp) / (100 + x.TarjetasCuotas.TarCuo_Interes)
                            : 0))
                        : 0;
            }
        }

        public decimal SaldoTotal
        {
            get
            {
                //parseCurrency(data[i].importe) - (100 * parseCurrency(data[i].importe) / (100 + parseCurrency(data[i].interes)))
                return ForPunVen_Nom != null ? (ForPunVen_Nom.Contains("FACTURA") ? Ven_Total - VentasFormasPagos.Sum(x => x.VenForPag_Imp) : Ven_Total + VentasFormasPagos.Sum(x =>
                           x.TarjetasCuotas != null && x.TarjetasCuotas.TarCuo_Interes > 0
                               ? x.VenForPag_Imp - (100 * x.VenForPag_Imp) / (100 + x.TarjetasCuotas.TarCuo_Interes)
                               : 0) + VentasFormasPagos.Sum(x => x.VenForPag_Imp))
                        : 0;
            }
        }
    }
}
