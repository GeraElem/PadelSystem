using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class MaterialesPreciosAdmin
    {
        public static object GetListByProveedorAndMaterialJson(int proveedorId, int materialId)
        {
            try
            {
                return MaterialesPreciosRepository.GetListByProveedorAndMaterial(proveedorId, materialId).Select(per =>
                    new
                    {
                        id = per.MatPrec_Id,
                        material = per.Materiales.NombreCompleto,
                        materialId = per.Mat_Id,
                        fecha = per.MatPrec_Fecha.ToString("dd/MM/yyyy"),
                        importe = per.MatPrec_Importe.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        observaciones = per.MatPrec_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByMaterialJson(int materialId)
        {
            try
            {
                return MaterialesPreciosRepository.GetListByMaterial(materialId).Select(per =>
                    new
                    {
                        id = per.MatPrec_Id,
                        proveedor = per.Prov_Id != null
                            ? per.Proveedores.Personas.Per_Ape
                            : "",
                        proveedorId = per.Prov_Id,
                        fecha = per.MatPrec_Fecha.ToString("dd/MM/yyyy"),
                        importe = per.MatPrec_Importe.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        cotizacion = per.MatPrec_Cotizacion.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        flete = per.MatPrec_Flete.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        costoConFlete = (per.MatPrec_Importe + (per.MatPrec_Importe * per.MatPrec_Flete / 100)).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        utilidad = per.MatPrec_Utilidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        precioVenta = per.CalcularPrecioVenta.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        observaciones = per.MatPrec_Obs ?? "",
                        monedaId = per.Clas_Moneda_Id,
                        puedeEliminar = per.PresupuestosItemsMaterialesCostos.Any() ? false : true
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(MaterialesPrecios varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;
                if (varia.MatPrec_Id > 0)
                {
                    MaterialesPreciosRepository.Update(varia);
                }
                else
                {
                    MaterialesPreciosRepository.Insert(varia);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                MaterialesPreciosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
