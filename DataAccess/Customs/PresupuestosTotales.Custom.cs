using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public partial class PresupuestosTotales
    {
        public decimal CalculoSubtotal
        {
            get
            {
                var resultado = PresTot_ImporteFabricado;

                if (PresTot_Adicional != 0)
                    resultado = resultado + resultado * PresTot_Adicional / 100;

                return resultado;
            }
        }

        public decimal CalculoPrecioFabricado
        {
            get
            {
                var resultado = CalculoSubtotal;

                if (PresTot_Utilidad != 0)
                    resultado = resultado * PresTot_Utilidad;

                return resultado;
            }
        }

        public decimal CalculoPrecioVentaFinal
        {
            get
            {
                return CalculoPrecioFabricado + PresTot_ImporteNoFabricado;
            }
        }
    }
}
