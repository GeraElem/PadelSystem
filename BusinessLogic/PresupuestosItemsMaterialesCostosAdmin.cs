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
    public static class PresupuestosItemsMaterialesCostosAdmin
    {
        public static object GetListByPresupuestoMaterialFabricadoJson(int id)
        {
            try
            {
                var lista = PresupuestosItemsMaterialesCostosRepository.GetListByPresupuestoAndFabricado(id, true);

                var listaAgrupada = lista.GroupBy(x =>
                {
                    return new
                    {
                        x.PresupuestosItemsMateriales.Materiales.NombreCompleto,
                    };
                });

                var result = listaAgrupada.Select(per =>
                {
                    var materialPrecio = per.FirstOrDefault().MaterialesPrecios;
                    var materialPrecioImporteTotal = materialPrecio.MatPrec_Importe * materialPrecio.MatPrec_Cotizacion;
                    var material = per.FirstOrDefault().PresupuestosItemsMateriales.Materiales;
                    var precio = (materialPrecioImporteTotal + (materialPrecioImporteTotal * materialPrecio.MatPrec_Flete / 100))
                            .ToString("N2", CultureInfo.CreateSpecificCulture("en-US"));
                    return new
                    {
                        material = material.NombreCompleto,
                        unidadMedida = material.UnidadMedidaFromRubro_Descripcion(),
                        rubro = material.Rubros.Rub_Descripcion,
                        subrubro = material.RubrosSub != null ? material.RubrosSub.RubSub_Descripcion : "",
                        proveedor = per.FirstOrDefault().MaterialesPrecios.Prov_Id != null
                                    ? per.FirstOrDefault().MaterialesPrecios.Proveedores.Personas.Per_Ape
                                    : "Precio Manual",
                        fecha = per.FirstOrDefault().MaterialesPrecios.MatPrec_Fecha.ToString("dd/MM/yyyy"),
                        precio,
                        volumenAgrupado = per.Sum(x => x.PresItemMatCos_Cantidad).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        calculoPrecioVentaAgrupado = per.Sum(x => x.PresItemMatCos_CostoTotal).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        desagregado = per.Select(x => new
                        {
                            precio,
                            volumen = x.PresItemMatCos_Cantidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            costoTotal = x.PresItemMatCos_CostoTotal.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            observaciones = x.PresItemMatCos_Obs ?? ""
                        })
                    };
                });

                return result.ToList();

                return PresupuestosItemsMaterialesCostosRepository.GetListByPresupuestoAndFabricado(id, true).Select(per =>
                {
                    var material = per.PresupuestosItemsMateriales.Materiales;

                    return new
                    {
                        material = material.NombreCompleto,
                        unidadMedida = material.UnidadMedidaFromRubro_Descripcion(),
                        rubro = material.Rubros.Rub_Descripcion,
                        subrubro = material.RubrosSub != null ? material.RubrosSub.RubSub_Descripcion : "",
                        proveedor = per.MaterialesPrecios.Prov_Id != null
                                    ? per.MaterialesPrecios.Proveedores.Personas.Per_Ape
                                    : "Precio Manual",
                        fecha = per.MaterialesPrecios.MatPrec_Fecha.ToString("dd/MM/yyyy"),
                        costo = (per.MaterialesPrecios.MatPrec_Importe * per.MaterialesPrecios.MatPrec_Cotizacion).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        calculado = per.PresItemMatCos_Cantidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        calculoPrecioVenta = per.PresItemMatCos_CostoTotal.ToString("N2", CultureInfo.CreateSpecificCulture("en-US"))
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByPresupuestoMaterialNoFabricadoJson(int id)
        {
            try
            {
                var lista = PresupuestosItemsMaterialesCostosRepository.GetListByPresupuestoAndFabricado(id, false);

                var listaAgrupada = lista.GroupBy(x =>
                {
                    return new
                    {
                        x.PresupuestosItemsMateriales.Materiales.NombreCompleto,
                    };
                });

                var result = listaAgrupada.Select(per =>
                {
                    var material = per.FirstOrDefault().PresupuestosItemsMateriales.Materiales;
                    var precio = (per.FirstOrDefault().MaterialesPrecios.MatPrec_Importe * per.FirstOrDefault().MaterialesPrecios.MatPrec_Cotizacion)
                            .ToString("N2", CultureInfo.CreateSpecificCulture("en-US"));
                    return new
                    {
                        material = material.NombreCompleto,
                        unidadMedida = material.UnidadMedidaFromRubro_Descripcion(),
                        rubro = material.Rubros.Rub_Descripcion,
                        subrubro = material.RubrosSub != null ? material.RubrosSub.RubSub_Descripcion : "",
                        proveedor = per.FirstOrDefault().MaterialesPrecios.Prov_Id != null
                                    ? per.FirstOrDefault().MaterialesPrecios.Proveedores.Personas.Per_Ape
                                    : "Precio Manual",
                        fecha = per.FirstOrDefault().MaterialesPrecios.MatPrec_Fecha.ToString("dd/MM/yyyy"),
                        precio,
                        volumenAgrupado = per.Sum(x => x.PresItemMatCos_Cantidad).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        calculoPrecioVentaAgrupado = per.Sum(x => x.PresItemMatCos_CostoTotal).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        desagregado = per.Select(x => new
                        {
                            precio,
                            volumen = x.PresItemMatCos_Cantidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            costoTotal = x.PresItemMatCos_CostoTotal.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            observaciones = x.PresItemMatCos_Obs ?? ""
                        })
                    };
                });

                return result.ToList();

                return PresupuestosItemsMaterialesCostosRepository.GetListByPresupuestoAndFabricado(id, false).Select(per =>
                {
                    var material = per.PresupuestosItemsMateriales.Materiales;

                    return new
                    {
                        material = material.NombreCompleto,
                        unidadMedida = material.UnidadMedidaFromRubro_Descripcion(),
                        rubro = material.Rubros.Rub_Descripcion,
                        subrubro = material.RubrosSub != null ? material.RubrosSub.RubSub_Descripcion : "",
                        proveedor = per.MaterialesPrecios.Prov_Id != null
                                    ? per.MaterialesPrecios.Proveedores.Personas.Per_Ape
                                    : "Precio Manual",
                        fecha = per.MaterialesPrecios.MatPrec_Fecha.ToString("dd/MM/yyyy"),
                        costo = (per.MaterialesPrecios.MatPrec_Importe * per.MaterialesPrecios.MatPrec_Cotizacion).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        calculado = per.PresItemMatCos_Cantidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        calculoPrecioVenta = per.PresItemMatCos_CostoTotal.ToString("N2", CultureInfo.CreateSpecificCulture("en-US"))
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
