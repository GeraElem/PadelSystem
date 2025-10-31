using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class MaterialesPreciosRepository
    {
        public static List<MaterialesPrecios> GetListByProveedorAndMaterial(int proveedorId, int materialId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.MaterialesPrecios
                            .Include("Materiales")
                            where p.Prov_Id == proveedorId && p.Mat_Id == materialId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<MaterialesPrecios> GetListByMaterial(int materialId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.MaterialesPrecios
                            .Include("PresupuestosItemsMaterialesCostos")
                            .Include("Proveedores.Personas")
                            where p.Mat_Id == materialId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(MaterialesPrecios varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.MaterialesPrecios.Add(varia);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(MaterialesPrecios varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.MaterialesPrecios.FirstOrDefault(x => x.MatPrec_Id == varia.MatPrec_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);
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
                    var valor = (from p in context.MaterialesPrecios where p.MatPrec_Id == id select p).FirstOrDefault();

                    context.MaterialesPrecios.Remove(valor);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    if (ex.InnerException.InnerException != null)
                    {
                        if (ex.InnerException.InnerException.Message.Contains("REFERENCE") &&
                            ex.InnerException.InnerException.Message.Contains("DELETE"))
                            throw Catcher.Catchear(ex,
                                "No puede eliminar el lugar ya que tiene relación con otros registros.");
                    }
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
