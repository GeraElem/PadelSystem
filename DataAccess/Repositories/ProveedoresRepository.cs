using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class ProveedoresRepository
    {
        public static List<Proveedores> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Proveedores
                            .Include("Personas")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Proveedores> GetListByProducto(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Proveedores
                            .Include("Personas")
                            .Include("ProductosProveedores.Productos")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Proveedores GetByPersona(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Proveedores
                            .Include("Personas")
                            .Include("ProductosProveedores")
                            where p.Per_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Proveedores Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Proveedores
                            .Include("Personas")
                            .Include("ProductosProveedores")
                            where p.Prov_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Proveedores GetByPerId(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Proveedores
                            .Include("Personas")
                            .Include("ProveedoresMateriales")
                            where p.Per_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(Proveedores varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.Proveedores.FirstOrDefault(x => x.Prov_Id == varia.Prov_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null 
                    && ex.InnerException.InnerException != null 
                    && ex.InnerException.InnerException.Message.Contains("uniqueProveedores"))
                    throw new Exception("Ya se encuentra esa persona cargada como proveedor.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(Proveedores varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Proveedores.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                        && ex.InnerException.InnerException !=null
                        && ex.InnerException.InnerException.Message.Contains("uniqueProveedores"))
                    throw new Exception("Ya se encuentra esa persona cargada como proveedor.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.Proveedores where p.Prov_Id == id select p).FirstOrDefault();

                    context.Proveedores.Remove(valor);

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
                            throw new Exception(
                                "No puede eliminar el lugar ya que tiene relación con otros registros.");
                    }
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static int GetUltimo()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var algo = (from p in context.Proveedores select p).Where(x=>x.Prov_Codigo != null).OrderByDescending(x=>x.Prov_Codigo).FirstOrDefault();

                    return algo != null ? Convert.ToInt32(algo.Prov_Codigo.Substring(1))+1 : 1;
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
    }
}
