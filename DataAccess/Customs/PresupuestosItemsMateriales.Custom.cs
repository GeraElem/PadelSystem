using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public partial class PresupuestosItemsMateriales
    {
        public decimal TamanioCalculado
        {
            get {
                decimal largo = PreItmMat_Largo > 0 ? PreItmMat_Largo : 1;
                decimal ancho = PreItmMat_Ancho > 0 ? PreItmMat_Ancho : 1;
                decimal espesor = PreItmMat_Espesor > 0 ? PreItmMat_Espesor : 1;
                decimal tamanio = largo * ancho * espesor;

                return tamanio; 
            }
        }

        //public decimal PrecioPorTamanioCalculado
        //{
        //    get
        //    {
        //        decimal precioCalculado = 0;

        //        var materialPrecio_FechaPrecioMasNuevo = Materiales.MaterialesPrecios
        //                .OrderByDescending(x => x.MatPrec_Fecha).ThenByDescending(x => x.MatPrec_Importe)
        //                .FirstOrDefault();

        //        var importe = materialPrecio_FechaPrecioMasNuevo != null
        //                ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Importe
        //                : 0;

        //        if (PreItmMat_Largo > 0)
        //        {
        //            precioCalculado = TamanioCalculado * importe / 1000 * PretmMat_Cantidad;
        //        }
        //        else {
        //            precioCalculado = PretmMat_Cantidad* importe;
        //        }

        //        return precioCalculado;
        //    }
        //}

        public decimal PrecioPorTamanioCalculado()
        {
            if (Materiales?.MaterialesPrecios == null || !Materiales.MaterialesPrecios.Any())
                return 0;

            var materialPrecio_FechaPrecioMasNuevo = Materiales.MaterialesPrecios
                .OrderByDescending(x => x.MatPrec_Fecha)
                .ThenByDescending(x => x.MatPrec_Importe)
                .FirstOrDefault();

            var importe = materialPrecio_FechaPrecioMasNuevo?.MatPrec_Importe ?? 0;

            if (PreItmMat_Largo > 0)
            {
                return TamanioCalculado * importe / 1000 * PretmMat_Cantidad;
            }
            else
            {
                return PretmMat_Cantidad * importe;
            }
        }
    }
}
