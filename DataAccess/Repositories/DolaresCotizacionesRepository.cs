using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class DolaresCotizacionesRepository
    {
        public static List<DolaresCotizaciones> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.DolaresCotizaciones
                            .Include("Clasificadores")
                            select p).OrderByDescending(x => x.DolCot_Fecha).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static DolaresCotizaciones Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.DolaresCotizaciones
                            where p.DolCot_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static DolaresCotizaciones GetUltimo()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.DolaresCotizaciones
                            select p).OrderByDescending(x => x.DolCot_Fecha).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(DolaresCotizaciones varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.DolaresCotizaciones.FirstOrDefault(x => x.DolCot_Id == varia.DolCot_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación");
            }
        }

        public static void Insert(DolaresCotizaciones varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.DolaresCotizaciones.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.DolaresCotizaciones where p.DolCot_Id == id select p).FirstOrDefault();

                    context.DolaresCotizaciones.Remove(valor);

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

        public static DolaresCotizaciones GetDolarByFechaExacta(DateTime fecha)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.DolaresCotizaciones
                            where p.DolCot_Fecha == fecha
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static DolaresCotizaciones GetDolarByFechaExactaYMoneda(DateTime fecha, int clasMonedaId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.DolaresCotizaciones
                            where p.DolCot_Fecha == fecha && p.Clas_TipoMoneda_Id == clasMonedaId
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static DolaresCotizaciones GetDolarByMoneda_UltimaFecha(int clasMonedaId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.DolaresCotizaciones
                            where p.Clas_TipoMoneda_Id == clasMonedaId
                            select p).OrderByDescending(x => x.DolCot_Fecha).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static DolaresCotizaciones GetDolarByFecha(DateTime fecha)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.DolaresCotizaciones
                            where p.DolCot_Fecha <= fecha
                            select p).OrderByDescending(x => x.DolCot_Fecha).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static DolaresCotizaciones GetDolarByFechaHastaPeriodo(DateTime fecha)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.DolaresCotizaciones
                            where p.DolCot_Fecha == fecha
                            select p).OrderByDescending(x => x.DolCot_Fecha).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<DolaresCotizaciones> GetDolarByFechaList(DateTime fecha)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.DolaresCotizaciones
                            where p.DolCot_Fecha <= fecha
                            select p).OrderByDescending(x => x.DolCot_Fecha).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
    }
}
