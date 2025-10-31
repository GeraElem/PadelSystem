using DataAccess;
using DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class PresupuestosTotalesAdmin
    {
        public static List<PresupuestosTotales> GetListByPresupuesto(int id)
        {
            try
            {
                return PresupuestosTotalesRepository.GetListByPresupuesto(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByPresupuestoJson(int id)
        {
            try
            {
                return PresupuestosTotalesRepository.GetListByPresupuesto(id).Select(per =>
                    new
                    {
                        fecha = per.PresTot_Fecha.ToString("dd/MM/yyyy"),
                        importeFabricado = per.PresTot_ImporteFabricado.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        adicional = per.PresTot_Adicional.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        subtotal = per.CalculoSubtotal.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        utilidad = per.PresTot_Utilidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        precioFabricado = per.CalculoPrecioFabricado.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        importeNoFabricado = per.PresTot_ImporteNoFabricado.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        precioVenta = per.PresTot_Venta.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        descuentoPorcentaje = per.PresTot_Descuento.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        descuentoImporte = (per.CalculoPrecioFabricado * per.PresTot_Descuento / 100).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        ajuste = per.PresTot_Ajuste.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        precioVentaFinal = per.PresTot_VentaFinal.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        observaciones = per.PresTot_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(PresupuestosTotales model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.PresTot_Id > 0)
                {
                    //PresupuestosTotalesRepository.Update(model);
                }
                else
                {
                    // Obtengo todos los PresupuestosItemsMaterialesCostos que sean FABRICADOS
                    var costos = PresupuestosItemsMaterialesCostosRepository.GetListByPresupuestoAndFabricado(model.Pres_Id, true);

                    // Actualizo la utilidad y el adicional de todos los registros
                    foreach (var item in costos)
                    {
                        item.PresItemMatCos_Adicional = model.PresTot_Adicional;
                        item.PresItemMatCos_Utilidad = model.PresTot_Utilidad;
                        item.AudUser = model.AudUser;
                        item.AudFecha = model.AudFecha;
                    }

                    PresupuestosTotalesRepository.Insert(model, costos);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
