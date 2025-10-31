using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using DataAccess;
using DataAccess.Repositories;
using DataAccess.Repositories.DataAccess;

namespace BusinessLogic
{
    public static class PresupuestosItemsAdmin
    {
        public static List<PresupuestosItems> GetListByPresupuesto(int id)
        {
            try
            {
                return PresupuestosItemsRepository.GetListByPresupuesto(id);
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
                return PresupuestosItemsRepository.GetListByPresupuesto(id).Select(per =>
                {
                    // Separar por saltos de línea (Windows o Unix)
                    var partes = per.PresItem_Descripcion
                        .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

                    var descripcionPrimerRenglon = partes.Length > 0 ? partes[0] : string.Empty;

                    return new
                    {
                        id = per.PresItem_Id,
                        presupuesto = per.Pres_Id,
                        renglon = per.PresItem_Renglon,
                        descripcion = per.PresItem_Descripcion,
                        descripcionPrimerRenglon,
                        cantidad = per.PresItem_Cantidad,
                        segmento = per.Segmentos.Segm_Codigo + " - " + per.Segmentos.Segm_Descripcion,
                        segmentoId = per.Segm_Id,
                        observaciones = per.PresItem_Obs ?? "",
                    };
                }
                    ).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static PresupuestosItems Get(int id)
        {
            try
            {
                return PresupuestosItemsRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(PresupuestosItems varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;
                if (varia.PresItem_Id > 0)
                {
                    PresupuestosItemsRepository.Update(varia);
                }
                else
                {
                    PresupuestosItemsRepository.Insert(varia);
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
                PresupuestosItemsRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Duplicar(int id, int usuarioId)
        {
            try
            {
                var audFecha = DateTime.Now;

                string[] joins = {
                    "PresupuestosItemsMateriales.PresupuestosItemsMaterialesCostos"
                };

                var item = PresupuestosItemsRepository.GetPersonalizado(id, joins);

                var listaItems = PresupuestosItemsRepository.GetListByPresupuesto(item.Pres_Id);

                var ultimoRenglon = listaItems.OrderByDescending(x => x.PresItem_Renglon).FirstOrDefault().PresItem_Renglon;

                var nuevoItem = new PresupuestosItems
                {
                    PresItem_Cantidad = item.PresItem_Cantidad,
                    PresItem_Descripcion = item.PresItem_Descripcion,
                    PresItem_Obs = "Item duplicado",
                    PresItem_PorcentajeDescuento = item.PresItem_PorcentajeDescuento,
                    PresItem_Renglon = ultimoRenglon + 1,
                    Pres_Id = item.Pres_Id,
                    Segm_Id = item.Segm_Id,
                    AudFecha = audFecha,
                    AudUser = usuarioId,
                    PresupuestosItemsMateriales = item.PresupuestosItemsMateriales.Select(m => new PresupuestosItemsMateriales
                    {
                        Mat_Id = m.Mat_Id,
                        PretmMat_Cantidad = m.PretmMat_Cantidad,
                        PreItmMat_Largo = m.PreItmMat_Largo,
                        PreItmMat_Ancho = m.PreItmMat_Ancho,
                        PreItmMat_Espesor = m.PreItmMat_Espesor,
                        PreItmMat_CargaManual = m.PreItmMat_CargaManual,
                        PreItmMat_FechaDesde = m.PreItmMat_FechaDesde,
                        PreItmMat_FechaHasta = m.PreItmMat_FechaHasta,
                        PreItmMat_Obs = m.PreItmMat_Obs,
                        AudFecha = audFecha,
                        AudUser = usuarioId,
                        PresupuestosItemsMaterialesCostos = m.PresupuestosItemsMaterialesCostos.Select(c => new PresupuestosItemsMaterialesCostos
                        {
                            MatPrec_Id = c.MatPrec_Id,
                            PresItemMatCos_Cantidad = c.PresItemMatCos_Cantidad,
                            PresItemMatCos_CostoTotal = c.PresItemMatCos_CostoTotal,
                            PresItemMatCos_Adicional = c.PresItemMatCos_Adicional,
                            PresItemMatCos_Utilidad = c.PresItemMatCos_Utilidad,
                            PresItemMatCos_Obs = c.PresItemMatCos_Obs,
                            AudFecha = audFecha,
                            AudUser = usuarioId
                        }).ToList()
                    }).ToList()
                };

                PresupuestosItemsRepository.Insert(nuevoItem);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}