using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public partial class VentasFormasPagos
    {
        [NotMapped]
        public int? MonederoId { set; get; }

        [NotMapped]
        public int? NotaCreditoId { set; get; }

        [NotMapped]
        public VentasFormasPagos VentaFormaPago { set; get; }

        [NotMapped]
        public ChequesRecibidos ChequeNuevo { set; get; }

        [NotMapped]
        public int? CuentaBancariaId { set; get; }

        [NotMapped]
        public string NroComprobante { set; get; }
    }
}
