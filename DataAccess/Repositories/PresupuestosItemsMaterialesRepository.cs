using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class PresupuestosItemsMaterialesRepository
    {
        public static List<PresupuestosItemsMateriales> GetListByPresupuestoMaterialAndFabricado(int id, bool fabricado)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PresupuestosItemsMateriales
                            .Include("Materiales.Rubros.UnidadesMedidas")
                            .Include("Materiales.RubrosSub.UnidadesMedidas")
                            where p.PreItm_Id == id
                                && p.Materiales.Rubros.Rub_Fabricado == fabricado
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<PresupuestosItemsMateriales> GetListByPresupuestoAndFabricado(int id, bool fabricado)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PresupuestosItemsMateriales
                            .Include("Materiales.MaterialesPrecios.Proveedores.Personas")
                            .Include("Materiales.Rubros.UnidadesMedidas")
                            .Include("Materiales.RubrosSub.UnidadesMedidas")
                            .Include("PresupuestosItemsMaterialesCostos")
                            where p.PresupuestosItems.Pres_Id == id
                                && p.Materiales.Rubros.Rub_Fabricado == fabricado
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<PresupuestosItemsMateriales> GetListByMaterial(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PresupuestosItemsMateriales
                            .Include("PresupuestosItems.Presupuestos.Clientes.Personas")
                            where p.Mat_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(PresupuestosItemsMateriales varia, List<PresupuestosItemsMateriales> listaItemsCantos,
            List<PresupuestosItemsMaterialesCostos> presupuestosCostos)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.PresupuestosItemsMateriales.Add(varia);

                    if (listaItemsCantos != null)
                        context.PresupuestosItemsMateriales.AddRange(listaItemsCantos);

                    if (presupuestosCostos != null)
                        context.PresupuestosItemsMaterialesCostos.AddRange(presupuestosCostos);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.PresupuestosItemsMateriales where p.PreItmMat_Id == id select p).FirstOrDefault();

                    context.PresupuestosItemsMateriales.Remove(valor);

                    var presupuestoItemMaterialCosto = (from p in context.PresupuestosItemsMaterialesCostos where p.PreItmMat_Id == id select p).ToList();

                    if (presupuestoItemMaterialCosto != null && presupuestoItemMaterialCosto.Any())
                        context.PresupuestosItemsMaterialesCostos.RemoveRange(presupuestoItemMaterialCosto);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete_List(List<int> ids)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    foreach (var id in ids)
                    {
                        var valor = (from p in context.PresupuestosItemsMateriales where p.PreItmMat_Id == id select p).FirstOrDefault();

                        context.PresupuestosItemsMateriales.Remove(valor);

                        var presupuestoItemMaterialCosto = (from p in context.PresupuestosItemsMaterialesCostos where p.PreItmMat_Id == id select p).ToList();

                        if (presupuestoItemMaterialCosto != null && presupuestoItemMaterialCosto.Any())
                            context.PresupuestosItemsMaterialesCostos.RemoveRange(presupuestoItemMaterialCosto);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
