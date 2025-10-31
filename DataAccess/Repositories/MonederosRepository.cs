using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class MonederosRepository
    {
        public static List<Monederos> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Monederos
                            .Include("Clasificadores")
                            .Include("PlandeCuentas")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<Monederos> GetListSinFechaHasta()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Monederos
                            .Include("Clasificadores")
                            where p.Mon_FechaHasta == null
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<Monederos> GetListByMonedero(int monederoId, int tipoMonedaId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Monederos
                            .Include("Clasificadores")

                            where p.Mon_Id != monederoId && p.Clas_MoneTipo_Id == tipoMonedaId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<Monederos> GetListByMonederoDistinto(int monederoId, int tipoMonedaId, int segUsuId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Monederos
                            .Include("Clasificadores")
                            where p.Mon_Id != monederoId && p.Clas_MoneTipo_Id != tipoMonedaId
                                && p.MonederosUsuarios.Any(x => x.SegUsu_Id == segUsuId)
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
        public static Monederos Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Monederos
                            .Include("BilletesMovimientos")
                            .Include("Clasificadores")
                            .Include("MonederosUsuarios.SegUsu")
                            .Include("MonederosUsuarios.SeguridadUsuarios_AudUser")
                            where p.Mon_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static Monederos Get()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Monederos
                            .Include("BilletesMovimientos")
                            .Include("Clasificadores")
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static Monederos GetByUsuario(int id, int tipoMonedaId, int monederoId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Monederos
                            where p.MonederosUsuarios
                                    .Count(x => x.SegUsu_Id == id) > 0 && p.Clas_MoneTipo_Id == tipoMonedaId
                                  && p.Mon_Id != monederoId
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(Monederos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.Monederos.FirstOrDefault(x => x.Mon_Id == varia.Mon_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueProductosNomGen"))
                    throw new Exception("Ya existe ese nombre genérico asignado a esa marca/modelo.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(Monederos varia, List<MonederosUsuarios> monederosUsuarios)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Monederos.Add(varia);

                    context.MonederosUsuarios.AddRange(monederosUsuarios);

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
                    var valor = (from p in context.Monederos where p.Mon_Id == id select p).FirstOrDefault();

                    context.Monederos.Remove(valor);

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

        public static List<Monederos> GetMonederosDistintos(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Monederos.Include("Clasificadores")
                            where p.Mon_Id != id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        #region Monederos Usuarios

        public static void InsertUsuario(MonederosUsuarios varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.MonederosUsuarios.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueCheque"))
                    throw new Exception("Ya existe uno de los número de cheque generado para la cuenta bancaria");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void DeleteUsuario(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.MonederosUsuarios where p.MonUsu_Id == id select p).FirstOrDefault();

                    context.MonederosUsuarios.Remove(valor);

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

        public static List<MonederosUsuarios> GetListUsuarios(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.MonederosUsuarios
                            .Include("SegUsu.Per")
                            where p.Mon_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<MonederosUsuarios> GetListUsuariosAutorizados(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.MonederosUsuarios
                            .Include("Monederos.Clasificadores")
                            where p.SegUsu_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<MonederosUsuarios> GetListUsuariosAutorizadosTipoMoneda(int id, int tipoMoneda)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.MonederosUsuarios
                            .Include("Monederos.Clasificadores")
                            where p.SegUsu_Id == id
                                  && p.Monederos.Clas_MoneTipo_Id == tipoMoneda
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        #endregion Monederos Usuarios
    }
}
