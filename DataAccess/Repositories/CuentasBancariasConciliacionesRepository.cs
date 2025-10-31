using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class CuentasBancariasConciliacionesRepository
    {
        public static List<CuentasBancariasConciliaciones> GetList(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancariasConciliaciones
                            where p.CueBan_Id == id
                            select p).OrderByDescending(x => x.CueBanConc_Fecha).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static CuentasBancariasConciliaciones Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancariasConciliaciones
                            where p.CueBanConc_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Conciliar(List<CuentasBancariasMovimientos> movimientos, CuentasBancariasConciliaciones conciliacion)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    foreach (var item in movimientos)
                    {
                        var viejo = context.CuentasBancariasMovimientos.FirstOrDefault(x => x.CueBanMov_Id == item.CueBanMov_Id);

                        context.Entry(viejo).CurrentValues.SetValues(item);
                    }

                    context.CuentasBancariasConciliaciones.Add(conciliacion);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueProveedoresDoc"))
                    throw new Exception("Ya existe ese Prestamo");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
