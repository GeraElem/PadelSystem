using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class BilletesMovimientosRepository
    {
        public static BilletesMovimientos Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.BilletesMovimientos
                            where p.BilMov_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<BilletesMovimientos> GetListByMonedero(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.BilletesMovimientos
                            .Include("Clasificadores")

                            where p.Mon_Id == id
                            select p).OrderByDescending(x => x.BilMov_Fecha).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<BilletesMovimientos> GetListByMonedero(int id, DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.BilletesMovimientos
                            .Include("Clasificadores")
                            where p.Mon_Id == id
                            && p.BilMov_Fecha >= fechaDesde
                            && p.BilMov_Fecha <= fechaHasta
                            select p).OrderByDescending(x => x.BilMov_Fecha).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static decimal? GetSaldoAnterior(int id, DateTime fechaDesde)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    var total = (from p in context.BilletesMovimientos
                                 where p.Mon_Id == id
                                 && p.BilMov_Fecha < fechaDesde
                                 select p).ToList();

                    return total.Sum(x => x.BilMov_Total);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(BilletesMovimientos varia, CuentasBancariasMovimientos ctaBancariaMov)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.BilletesMovimientos.FirstOrDefault(x => x.BilMov_Id == varia.BilMov_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    if (ctaBancariaMov != null)
                    {
                        var viejoMovimiento = context.CuentasBancariasMovimientos.FirstOrDefault(x => x.CueBanMov_Id == ctaBancariaMov.CueBanMov_Id);

                        context.Entry(viejoMovimiento).CurrentValues.SetValues(ctaBancariaMov);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueBilletesMovimientos"))
                    throw new Exception("Ya existe.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void UpdateComprobantes(List<BilletesMovimientos> varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    foreach (var item in varia)
                    {
                        var viejo = context.BilletesMovimientos.FirstOrDefault(x => x.BilMov_Id == item.BilMov_Id);

                        viejo.BilMov_Detalle = item.BilMov_Detalle;

                        context.Entry(viejo).CurrentValues.SetValues(viejo);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueBilletesMovimientos"))
                    throw new Exception("Ya existe.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
        public static void Insert(BilletesMovimientos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.BilletesMovimientos.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueBilletesMovimientos"))
                    throw new Exception("Ya existe.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id, int? movId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.BilletesMovimientos where p.BilMov_Id == id select p).FirstOrDefault();

                    context.BilletesMovimientos.Remove(valor);

                    if (movId.HasValue)
                    {
                        var movimiento = (from p in context.CuentasBancariasMovimientos where p.CueBanMov_Id == movId select p).FirstOrDefault();

                        context.CuentasBancariasMovimientos.Remove(movimiento);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueBilletesMovimientos"))
                    throw new Exception("Ya existe.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
