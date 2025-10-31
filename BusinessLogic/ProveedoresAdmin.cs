using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class ProveedoresAdmin
    {
        public static List<Proveedores> GetList()
        {
            try
            {
                return ProveedoresRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson()
        {
            try
            {
                return ProveedoresRepository.GetList().Select(prop =>
                    new
                    {
                        id = prop.Prov_Id,
                        idPersona = prop.Per_Id,
                        nombre = prop.Personas.Per_Ape,
                        codigo = prop.Prov_Codigo ?? "",
                        fechaDesde = prop.Prov_FechaDesde.ToString("dd/MM/yyyy"),
                        fechaHasta = prop.Prov_FechaHasta != null ? prop.Prov_FechaHasta.Value.ToString("dd/MM/yyyy") : "",
                        observaciones = prop.Prov_Obs ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Proveedores Get(int id)
        {
            try
            {
                return ProveedoresRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Proveedores GetByPerId(int id)
        {
            try
            {
                return ProveedoresRepository.GetByPerId(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Proveedores Proveedor)
        {
            try
            {
                Proveedor.AudFecha = DateTime.Now;
                var Persona = PersonasAdmin.Get(Proveedor.Per_Id);

                if (Proveedor.Prov_Id > 0)
                {
                    var nuevo = true;

                    ProveedoresRepository.Update(Proveedor);
                }
                else
                {
                    ProveedoresRepository.Insert(Proveedor);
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
                ProveedoresRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
