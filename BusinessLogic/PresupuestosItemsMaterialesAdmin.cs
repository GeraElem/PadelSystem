using DataAccess.Repositories.DataAccess;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Repositories;
using System.Runtime.ConstrainedExecution;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BusinessLogic
{
    public static class PresupuestosItemsMaterialesAdmin
    {
        public static List<PresupuestosItemsMateriales> GetListByPresupuestoMaterialFabricado_SolapaCostos(int id)
        {
            try
            {
                return PresupuestosItemsMaterialesRepository.GetListByPresupuestoAndFabricado(id, true);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<PresupuestosItemsMateriales> GetListByPresupuestoMaterialNoFabricado_SolapaCostos(int id)
        {
            try
            {
                return PresupuestosItemsMaterialesRepository.GetListByPresupuestoAndFabricado(id, false);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByPresupuestoMaterialFabricadoJson(int id)
        {
            try
            {
                var lista = PresupuestosItemsMaterialesRepository.GetListByPresupuestoMaterialAndFabricado(id, true);

                var listaAgrupada = lista.GroupBy(x =>
                {
                    return new
                    {
                        x.Materiales.NombreCompleto,
                    };
                });

                var result = listaAgrupada.Select(per =>
                {

                    return new
                    {
                        id = per.FirstOrDefault().PreItmMat_Id,
                        material = per.FirstOrDefault().Materiales.NombreCompleto,
                        rubro = per.FirstOrDefault().Materiales.Rubros.Rub_Descripcion,
                        subrubro = per.FirstOrDefault().Materiales.RubrosSub != null 
                            ? per.FirstOrDefault().Materiales.RubrosSub.RubSub_Descripcion 
                            : "",
                        fechaDesde = per.FirstOrDefault().PreItmMat_FechaDesde.ToString("dd/MM/yyyy"),
                        fechaHasta = per.FirstOrDefault().PreItmMat_FechaHasta != null 
                            ? per.FirstOrDefault().PreItmMat_FechaHasta.Value.ToString("dd/MM/yyyy") 
                            : "",
                        tamanioAgrupado = per.Sum(x => CalcularTamanio(x)).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        desagregado = per.Select(x => new
                        {
                            cantidad = x.PretmMat_Cantidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            tamanio = CalcularTamanio(x).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            largo = x.PreItmMat_Largo.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            ancho = x.PreItmMat_Ancho.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            cantos = "NO",
                            espesor = x.PreItmMat_Espesor.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            observaciones = x.PreItmMat_Obs ?? ""
                        })
                        
                    };
                });

                return result;

                return PresupuestosItemsMaterialesRepository.GetListByPresupuestoMaterialAndFabricado(id, true).Select(per =>
                {
                    decimal largo = per.PreItmMat_Largo > 0 ? per.PreItmMat_Largo : 1;
                    decimal ancho = per.PreItmMat_Ancho > 0 ? per.PreItmMat_Ancho : 1;
                    decimal espesor = per.PreItmMat_Espesor > 0 ? per.PreItmMat_Espesor : 1;
                    decimal cargaManual = per.PreItmMat_CargaManual > 0 ? per.PreItmMat_CargaManual : 0;
                    decimal tamanio = 0;

                    var unidadMedidaDivisor = per.Materiales.RubrosSub != null
                        ? per.Materiales.RubrosSub.UnidadesMedidas.UnidMed_Divisor
                        : per.Materiales.Rubros.UnidadesMedidas != null
                            ? per.Materiales.Rubros.UnidadesMedidas.UnidMed_Divisor
                            : 1;

                    if (cargaManual > 0)
                        tamanio = cargaManual;
                    else
                    {
                        // Si es pie cuadrado (tiene largo, ancho y espesor) se hace un calculo especial
                        if (largo > 1 && ancho > 1 && espesor > 1)
                            tamanio = largo * ancho * espesor / unidadMedidaDivisor;
                        else if (largo > 1 && ancho > 1)
                            tamanio = largo / unidadMedidaDivisor * ancho / unidadMedidaDivisor;
                        else if (ancho > 1)
                            tamanio = ancho / unidadMedidaDivisor;
                        else
                            tamanio = largo / unidadMedidaDivisor;
                    }

                    tamanio = tamanio * per.PretmMat_Cantidad;

                    return new
                    {
                        id = per.PreItmMat_Id,
                        material = per.Materiales.NombreCompleto,
                        rubro = per.Materiales.Rubros.Rub_Descripcion,
                        subrubro = per.Materiales.RubrosSub != null ? per.Materiales.RubrosSub.RubSub_Descripcion : "",
                        fechaDesde = per.PreItmMat_FechaDesde.ToString("dd/MM/yyyy"),
                        fechaHasta = per.PreItmMat_FechaHasta != null ? per.PreItmMat_FechaHasta.Value.ToString("dd/MM/yyyy") : "",
                        cantidad = per.PretmMat_Cantidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        tamanio = tamanio.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        largo = per.PreItmMat_Largo.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        ancho = per.PreItmMat_Ancho.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        cantos = "NO",
                        espesor = per.PreItmMat_Espesor.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        observaciones = per.PreItmMat_Obs ?? ""
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static decimal CalcularTamanio(PresupuestosItemsMateriales per)
        {
            decimal largo = per.PreItmMat_Largo > 0 ? per.PreItmMat_Largo : 1;
            decimal ancho = per.PreItmMat_Ancho > 0 ? per.PreItmMat_Ancho : 1;
            decimal espesor = per.PreItmMat_Espesor > 0 ? per.PreItmMat_Espesor : 1;
            decimal cargaManual = per.PreItmMat_CargaManual > 0 ? per.PreItmMat_CargaManual : 0;
            decimal tamanio = 0;

            var unidadMedidaDivisor = per.Materiales.RubrosSub != null
                ? per.Materiales.RubrosSub.UnidadesMedidas.UnidMed_Divisor
                : per.Materiales.Rubros.UnidadesMedidas != null
                    ? per.Materiales.Rubros.UnidadesMedidas.UnidMed_Divisor
                    : 1;

            if (cargaManual > 0)
                tamanio = cargaManual;
            else
            {
                // Si es pie cuadrado (tiene largo, ancho y espesor) se hace un calculo especial
                if (largo > 1 && ancho > 1 && espesor > 1)
                    tamanio = largo * ancho * espesor / unidadMedidaDivisor;
                else if (largo > 1 && ancho > 1)
                    tamanio = largo / unidadMedidaDivisor * ancho / unidadMedidaDivisor;
                else if (ancho > 1)
                    tamanio = ancho / unidadMedidaDivisor;
                else
                    tamanio = largo / unidadMedidaDivisor;
            }

            tamanio = tamanio * per.PretmMat_Cantidad;

            return tamanio;
        }

        public static object GetListByPresupuestoMaterialNoFabricadoJson(int id)
        {
            try
            {
                var lista = PresupuestosItemsMaterialesRepository.GetListByPresupuestoMaterialAndFabricado(id, false);

                var listaAgrupada = lista.GroupBy(x =>
                {
                    return new
                    {
                        x.Materiales.NombreCompleto,
                    };
                });

                var result = listaAgrupada.Select(per =>
                {

                    return new
                    {
                        id = per.FirstOrDefault().PreItmMat_Id,
                        material = per.FirstOrDefault().Materiales.NombreCompleto,
                        rubro = per.FirstOrDefault().Materiales.Rubros.Rub_Descripcion,
                        subrubro = per.FirstOrDefault().Materiales.RubrosSub != null
                            ? per.FirstOrDefault().Materiales.RubrosSub.RubSub_Descripcion
                            : "",
                        fechaDesde = per.FirstOrDefault().PreItmMat_FechaDesde.ToString("dd/MM/yyyy"),
                        fechaHasta = per.FirstOrDefault().PreItmMat_FechaHasta != null
                            ? per.FirstOrDefault().PreItmMat_FechaHasta.Value.ToString("dd/MM/yyyy")
                            : "",
                        tamanioAgrupado = per.Sum(x => CalcularTamanio(x)).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        desagregado = per.Select(x => new
                        {
                            cantidad = x.PretmMat_Cantidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            tamanio = CalcularTamanio(x).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            largo = x.PreItmMat_Largo.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            ancho = x.PreItmMat_Ancho.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            cantos = "NO",
                            espesor = x.PreItmMat_Espesor.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            observaciones = x.PreItmMat_Obs ?? ""
                        })

                    };
                });

                return result;

                return PresupuestosItemsMaterialesRepository.GetListByPresupuestoMaterialAndFabricado(id, false).Select(per =>
                {
                    decimal largo = per.PreItmMat_Largo > 0 ? per.PreItmMat_Largo : 1;
                    decimal ancho = per.PreItmMat_Ancho > 0 ? per.PreItmMat_Ancho : 1;
                    decimal espesor = per.PreItmMat_Espesor > 0 ? per.PreItmMat_Espesor : 1;
                    decimal cargaManual = per.PreItmMat_CargaManual > 0 ? per.PreItmMat_CargaManual : 0;
                    decimal tamanio = 0;

                    var unidadMedidaDivisor = per.Materiales.RubrosSub != null
                        ? per.Materiales.RubrosSub.UnidadesMedidas.UnidMed_Divisor
                        : per.Materiales.Rubros.UnidadesMedidas != null
                            ? per.Materiales.Rubros.UnidadesMedidas.UnidMed_Divisor
                            : 1;

                    if (cargaManual > 0)
                        tamanio = cargaManual;
                    else
                    {
                        // Si es pie cuadrado (tiene largo, ancho y espesor) se hace un calculo especial
                        if (largo > 1 && ancho > 1 && espesor > 1)
                            tamanio = largo * ancho * espesor / unidadMedidaDivisor;
                        else if (largo > 1 && ancho > 1)
                            tamanio = largo / unidadMedidaDivisor * ancho / unidadMedidaDivisor;
                        else if (ancho > 1)
                            tamanio = ancho / unidadMedidaDivisor;
                        else
                            tamanio = largo / unidadMedidaDivisor;
                    }

                    tamanio = tamanio * per.PretmMat_Cantidad;

                    return new
                    {
                        id = per.PreItmMat_Id,
                        material = per.Materiales.NombreCompleto,
                        rubro = per.Materiales.Rubros.Rub_Descripcion,
                        subrubro = per.Materiales.RubrosSub != null ? per.Materiales.RubrosSub.RubSub_Descripcion : "",
                        fechaDesde = per.PreItmMat_FechaDesde.ToString("dd/MM/yyyy"),
                        fechaHasta = per.PreItmMat_FechaHasta != null ? per.PreItmMat_FechaHasta.Value.ToString("dd/MM/yyyy") : "",
                        cantidad = per.PretmMat_Cantidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        tamanio = tamanio.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        largo = per.PreItmMat_Largo.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        ancho = per.PreItmMat_Ancho.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        cantos = "NO",
                        espesor = per.PreItmMat_Espesor.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        observaciones = per.PreItmMat_Obs ?? ""
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByMaterialJson(int id)
        {
            try
            {
                var lista = PresupuestosItemsMaterialesRepository.GetListByMaterial(id);

                var listaAgrupada = lista.GroupBy(x => x.PresupuestosItems.Pres_Id).ToList();

                return listaAgrupada.Select(per =>
                new
                {
                    presupuesto = per.FirstOrDefault().PresupuestosItems.Presupuestos.Pres_Numero,
                    cliente = per.FirstOrDefault().PresupuestosItems.Presupuestos.Clientes.Personas.NombreCompleto,
                    referencia = per.FirstOrDefault().PresupuestosItems.Presupuestos.Pres_Descripcion,
                    fecha = per.FirstOrDefault().PresupuestosItems.Presupuestos.Pres_FechaPresupuesto.ToString("dd/MM/yyyy"),
                }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByPresupuestoMaterialFabricadoJson_SolapaCostos(int id)
        {
            try
            {
                var lista = PresupuestosItemsMaterialesRepository.GetListByPresupuestoAndFabricado(id, true);

                var listaAgrupada = lista.GroupBy(x =>
                {
                    return new
                    {
                        x.Mat_Id,
                    };
                });

                var listaResult = listaAgrupada.Select(per => {
                    // Obtengo el MaterialPrecio con fecha más nueva e importe más alto
                    var materialPrecio_FechaPrecioMasNuevo = per.FirstOrDefault()?.Materiales.MaterialesPrecios
                        .OrderByDescending(x => x.MatPrec_Fecha).ThenByDescending(x => x.MatPrec_Importe)
                        .FirstOrDefault();

                    decimal calculado = 0;

                    foreach (var item in per)
                    {
                        if (item.PreItmMat_Largo > 0)
                        {
                            var importe = materialPrecio_FechaPrecioMasNuevo != null
                                ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Importe
                                : 0;

                            calculado += item.TamanioCalculado * importe / 1000 * item.PretmMat_Cantidad;
                        }
                        else
                        {
                            var importeMasAlto = materialPrecio_FechaPrecioMasNuevo != null
                                ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Importe
                                : 0;

                            calculado += item.PretmMat_Cantidad * importeMasAlto;
                        }
                    }

                    return new
                    {
                        material = per.FirstOrDefault().Materiales.NombreCompleto,
                        unidadMedida = per.FirstOrDefault().Materiales.UnidadMedidaFromRubro_Descripcion(),
                        rubro = per.FirstOrDefault().Materiales.Rubros.Rub_Descripcion,
                        subrubro = per.FirstOrDefault().Materiales.RubrosSub != null ? per.FirstOrDefault().Materiales.RubrosSub.RubSub_Descripcion : "",
                        proveedor = materialPrecio_FechaPrecioMasNuevo != null
                                ? materialPrecio_FechaPrecioMasNuevo.Prov_Id != null
                                    ? materialPrecio_FechaPrecioMasNuevo.Proveedores.Personas.Per_Ape
                                    : "Precio Manual"
                                : "",
                        fecha = materialPrecio_FechaPrecioMasNuevo != null
                                ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Fecha.ToString("dd/MM/yyyy")
                                : "",
                        costo = materialPrecio_FechaPrecioMasNuevo != null
                                ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Importe.ToString("N2", CultureInfo.CreateSpecificCulture("en-US"))
                                : "",
                        calculado = calculado.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        calculoPrecioVenta = per.Sum(x => x.Materiales.MaterialesPrecios.Sum(y => y.CalcularPrecioVenta)).ToString("N2", CultureInfo.CreateSpecificCulture("en-US"))
                    };
                }).ToList();

                return listaResult;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByPresupuestoMaterialNoFabricadoJson_SolapaCostos(int id)
        {
            try
            {
                var lista = PresupuestosItemsMaterialesRepository.GetListByPresupuestoAndFabricado(id, false);

                var listaAgrupada = lista.GroupBy(x =>
                {
                    return new
                    {
                        x.Mat_Id,
                    };
                });

                var listaResult = listaAgrupada.Select(per => {
                    // Obtengo el MaterialPrecio con fecha más nueva e importe más alto
                    var materialPrecio_FechaPrecioMasNuevo = per.FirstOrDefault()?.Materiales.MaterialesPrecios
                        .OrderByDescending(x => x.MatPrec_Fecha).ThenByDescending(x => x.MatPrec_Importe)
                        .FirstOrDefault();

                    decimal calculado = 0;

                    foreach (var item in per)
                    {
                        if (item.PreItmMat_Largo > 0)
                        {
                            var importe = materialPrecio_FechaPrecioMasNuevo != null
                                ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Importe
                                : 0;

                            calculado += item.TamanioCalculado * importe / 1000 * item.PretmMat_Cantidad; ;
                        }
                        else
                        {
                            var importeMasAlto = materialPrecio_FechaPrecioMasNuevo != null
                                ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Importe
                                : 0;

                            calculado += item.PretmMat_Cantidad * importeMasAlto;
                        }
                    }

                    return new
                    {
                        material = per.FirstOrDefault().Materiales.NombreCompleto,
                        unidadMedida = per.FirstOrDefault().Materiales.UnidadMedidaFromRubro_Descripcion(),
                        rubro = per.FirstOrDefault().Materiales.Rubros.Rub_Descripcion,
                        subrubro = per.FirstOrDefault().Materiales.RubrosSub != null ? per.FirstOrDefault().Materiales.RubrosSub.RubSub_Descripcion : "",
                        proveedor = materialPrecio_FechaPrecioMasNuevo != null
                                ? materialPrecio_FechaPrecioMasNuevo.Prov_Id != null
                                    ? materialPrecio_FechaPrecioMasNuevo.Proveedores.Personas.Per_Ape
                                    : "Precio Manual"
                                : "",
                        fecha = materialPrecio_FechaPrecioMasNuevo != null
                                ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Fecha.ToString("dd/MM/yyyy")
                                : "",
                        costo = materialPrecio_FechaPrecioMasNuevo != null
                                ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Importe.ToString("N2", CultureInfo.CreateSpecificCulture("en-US"))
                                : "",
                        calculado = calculado.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        calculoPrecioVenta = per.Sum(x => x.Materiales.MaterialesPrecios.Sum(y => y.CalcularPrecioVenta)).ToString("N2", CultureInfo.CreateSpecificCulture("en-US"))
                    };
                }).ToList();

                return listaResult;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertConCantos(PresupuestosItemsMateriales varia, List<PresupuestosItemsMateriales> listaItemsCantos)
        {
            try
            {
                varia.AudFecha = DateTime.Now;

                if (listaItemsCantos != null)
                    foreach (var item in listaItemsCantos)
                    {
                        item.AudFecha = varia.AudFecha;
                    }

                // Creo la lista con los items
                List<PresupuestosItemsMaterialesCostos> presupuestosCostos = new List<PresupuestosItemsMaterialesCostos>();

                // Busco el material 
                var material = MaterialesRepository.Get(varia.Mat_Id);

                //decimal calculado = CalcularCalculado(varia, material);

                #region Volumen (tamaño)

                decimal largo = varia.PreItmMat_Largo > 0 ? varia.PreItmMat_Largo : 1;
                decimal ancho = varia.PreItmMat_Ancho > 0 ? varia.PreItmMat_Ancho : 1;
                decimal espesor = varia.PreItmMat_Espesor > 0 ? varia.PreItmMat_Espesor : 1;
                decimal cargaManual = varia.PreItmMat_CargaManual > 0 ? varia.PreItmMat_CargaManual : 0;

                decimal tamanio = 0;

                var unidadMedidaDivisor = material.RubrosSub != null
                        ? material.RubrosSub.UnidadesMedidas.UnidMed_Divisor
                        : material.Rubros.UnidadesMedidas != null
                            ? material.Rubros.UnidadesMedidas.UnidMed_Divisor
                            : 1;

                if (cargaManual > 0)
                    tamanio = cargaManual;
                else
                {
                    // Si es pie cuadrado (tiene largo, ancho y espesor) se hace un calculo especial
                    if (largo > 1 && ancho > 1 && espesor > 1)
                        tamanio = largo * ancho * espesor / unidadMedidaDivisor;
                    else if (largo > 1 && ancho > 1)
                        tamanio = (largo / unidadMedidaDivisor) * (ancho / unidadMedidaDivisor);
                    else if (ancho > 1)
                        tamanio = ancho / unidadMedidaDivisor;
                    else
                        tamanio = largo / unidadMedidaDivisor;
                }

                // Le multiplico el tamanio por cantidad
                tamanio = tamanio * varia.PretmMat_Cantidad;

                #endregion Volumen (tamaño)

                // Creo un registro Costo según el ultimo MaterialPrecio del material

                var ultimoPrecio = material.MaterialesPrecios
                    .OrderByDescending(x => x.MatPrec_Fecha)
                    .ThenByDescending(x => x.AudFecha).FirstOrDefault();

                presupuestosCostos.Add(new PresupuestosItemsMaterialesCostos
                {
                    PresupuestosItemsMateriales = varia,
                    MatPrec_Id = ultimoPrecio.MatPrec_Id,
                    //PresItemMatCos_CostoTotal = item.CalcularPrecioVenta,
                    PresItemMatCos_CostoTotal = tamanio * ultimoPrecio.CalcularPrecioVenta,
                    PresItemMatCos_Cantidad = tamanio,
                    AudFecha = varia.AudFecha,
                    AudUser = varia.AudUser
                });

                // Si tiene cantos, los agrego
                if (listaItemsCantos != null && listaItemsCantos.Any())
                {
                    // Busco el material de los cantos (deberia ser el mismo para todos los cantos)
                    var materialCanto = MaterialesRepository.Get(listaItemsCantos.FirstOrDefault().Mat_Id);

                    // Por cada canto creo un item
                    foreach (var itemCanto in listaItemsCantos)
                    {
                        //decimal calculadoCanto = CalcularCalculado(varia, material);

                        #region Volumen (tamaño) - Canto

                        decimal largoCanto = itemCanto.PreItmMat_Largo > 0 ? itemCanto.PreItmMat_Largo : 1;
                        decimal anchoCanto = itemCanto.PreItmMat_Ancho > 0 ? itemCanto.PreItmMat_Ancho : 1;
                        decimal espesorCanto = itemCanto.PreItmMat_Espesor > 0 ? itemCanto.PreItmMat_Espesor : 1;
                        decimal tamanioCanto = 0;

                        var unidadMedidaDivisorCanto = materialCanto.RubrosSub != null
                        ? materialCanto.RubrosSub.UnidadesMedidas.UnidMed_Divisor
                        : materialCanto.Rubros.UnidadesMedidas != null
                            ? materialCanto.Rubros.UnidadesMedidas.UnidMed_Divisor
                            : 1;

                        if (cargaManual > 0)
                            tamanioCanto = cargaManual;
                        else
                        {
                            // Si es pie cuadrado (tiene largo, anchoCanto y espesor) se hace un calculo especial
                            if (largoCanto > 1 && anchoCanto > 1 && espesorCanto > 1)
                                tamanioCanto = largoCanto * anchoCanto * espesorCanto / unidadMedidaDivisorCanto;// * varia.PretmMat_Cantidad;
                            else if (largoCanto > 1 && anchoCanto > 1)
                                tamanioCanto = (largoCanto / unidadMedidaDivisorCanto) * (anchoCanto / unidadMedidaDivisorCanto);
                            else if (anchoCanto > 1)
                                tamanioCanto = anchoCanto / unidadMedidaDivisorCanto;
                            else
                                tamanioCanto = largoCanto / unidadMedidaDivisorCanto;
                        }

                        tamanioCanto = tamanioCanto * varia.PretmMat_Cantidad;

                        //// Si es pie cuadrado (tiene largo, ancho y espesor) se hace un calculo especial
                        //if (largoCanto > 1 && anchoCanto > 1 && espesorCanto > 1)
                        //    tamanioCanto = largoCanto * anchoCanto * espesorCanto / 12 * varia.PretmMat_Cantidad;
                        //else
                        //    tamanioCanto = largoCanto * anchoCanto * espesorCanto;

                        #endregion Volumen (tamaño) - Canto

                        var ultimoPrecioCantos = materialCanto.MaterialesPrecios
                            .OrderByDescending(x => x.MatPrec_Fecha)
                            .ThenByDescending(x => x.AudFecha).FirstOrDefault();

                        presupuestosCostos.Add(new PresupuestosItemsMaterialesCostos
                        {
                            PresupuestosItemsMateriales = itemCanto,
                            MatPrec_Id = ultimoPrecioCantos.MatPrec_Id,
                            //PresItemMatCos_CostoTotal = ultimoPrecioCantos.CalcularPrecioVenta,
                            PresItemMatCos_CostoTotal = tamanioCanto * ultimoPrecioCantos.CalcularPrecioVenta,
                            PresItemMatCos_Cantidad = tamanioCanto,
                            AudFecha = varia.AudFecha,
                            AudUser = varia.AudUser
                        });

                        //foreach (var itemPrecio in materialCanto.MaterialesPrecios)
                        //{
                        //    presupuestosCostos.Add(new PresupuestosItemsMaterialesCostos
                        //    {
                        //        PresupuestosItemsMateriales = item,
                        //        MatPrec_Id = itemPrecio.MatPrec_Id,
                        //        //PresItemMatCos_CostoTotal = itemPrecio.CalcularPrecioVenta,
                        //        PresItemMatCos_CostoTotal = tamanioCanto * itemPrecio.CalcularPrecioVenta,
                        //        PresItemMatCos_Cantidad = tamanioCanto,
                        //        AudFecha = varia.AudFecha,
                        //        AudUser = varia.AudUser
                        //    });
                        //}
                    }
                }

                PresupuestosItemsMaterialesRepository.Insert(varia, listaItemsCantos,
                    presupuestosCostos);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        private static decimal CalcularCalculado(PresupuestosItemsMateriales varia, Materiales material)
        {
            decimal calculado = 0;

            var materialPrecio_FechaPrecioMasNuevo = material.MaterialesPrecios
                        .OrderByDescending(x => x.MatPrec_Fecha).ThenByDescending(x => x.MatPrec_Importe)
                        .FirstOrDefault();

            if (varia.PreItmMat_Largo > 0)
            {
                var importe = materialPrecio_FechaPrecioMasNuevo != null
                    ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Importe
                    : 0;

                calculado += varia.TamanioCalculado * importe / 1000 * varia.PretmMat_Cantidad; ;
            }
            else
            {
                var importeMasAlto = materialPrecio_FechaPrecioMasNuevo != null
                    ? materialPrecio_FechaPrecioMasNuevo.MatPrec_Importe
                    : 0;

                calculado += varia.PretmMat_Cantidad * importeMasAlto;
            }

            return calculado;
        }

        public static void Delete(int id)
        {
            try
            {
                PresupuestosItemsMaterialesRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Delete_Lista(List<int> ids)
        {
            try
            {
                PresupuestosItemsMaterialesRepository.Delete_List(ids);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
