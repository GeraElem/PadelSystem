using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class ExportacionesUsuariosRepository
    {
        public static List<ExportacionesUsuarios> GetListByExportacion(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ExportacionesUsuarios
                            .Include("SegUsu.Per")
                            where p.Exp_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
        public static void Insert(ExportacionesUsuarios varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.ExportacionesUsuarios.Add(varia);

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
                    var valor = (from p in context.ExportacionesUsuarios where p.ExpUsu_Id == id select p).FirstOrDefault();

                    context.ExportacionesUsuarios.Remove(valor);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null)
                {
                    if (ex.InnerException.InnerException.Message.Contains("REFERENCE") &&
                        ex.InnerException.InnerException.Message.Contains("DELETE"))
                        throw Catcher.Catchear(ex, "No puede eliminar el lugar ya que tiene relación con otros registros..");

                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la eliminación.");
                }
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la eliminación.");

            }
        }
    }
}
