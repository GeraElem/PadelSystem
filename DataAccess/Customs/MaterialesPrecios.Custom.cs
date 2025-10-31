using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public partial class MaterialesPrecios
    {
        public decimal CalcularPrecioVenta
        {
            get
            {
                decimal total = 0;

                decimal importe = MatPrec_Importe * MatPrec_Cotizacion;

                decimal importe_Flete = MatPrec_Flete != 0 ? importe * MatPrec_Flete / 100 : 0;

                decimal importe_Utilidad = MatPrec_Utilidad != 0 ? importe * MatPrec_Utilidad / 100 : 0;

                total = importe_Flete + importe_Utilidad + importe;

                return total;
            }
        }
    }
}
