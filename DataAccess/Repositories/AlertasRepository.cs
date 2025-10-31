using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class AlertasRepository
    {
        public static List<Alertas> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Alertas
                            .Include("AlertasUsuarios")
                            select p).OrderBy(x => x.Aler_Nombre).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
        public static Alertas Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Alertas
                            where p.Aler_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static AlertasUsuarios GetAlertaUsuario(string alerta, int usuarioId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.AlertasUsuarios.Include("Alertas")
                        where p.Alertas.Aler_Nombre == alerta && p.SegUsu_Id == usuarioId && p.Alertas.Aler_Activo
                        select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Alertas Get(string desc)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Alertas
                        where p.Aler_Nombre == desc
                        select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
        public static void Update(Alertas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    //actualizo el cheque
                    var viejo =
                        context.Alertas.Attach(context.Alertas.Single(i => i.Aler_Id == varia.Aler_Id));

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void InsertUsuario(AlertasUsuarios varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.AlertasUsuarios.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void DeleteUsuario(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.AlertasUsuarios where p.AlerUsu_Id == id select p).FirstOrDefault();

                    context.AlertasUsuarios.Remove(valor);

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
                    throw ex;

                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static List<AlertasUsuarios> GetListUsuarios(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.AlertasUsuarios
                            .Include("SegUsu.Per")
                            where p.Aler_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<sp_AlertasReturnModel> GetAlertas(int id, string alerta)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.sp_Alertas(id,alerta)
                        select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
    }
}
