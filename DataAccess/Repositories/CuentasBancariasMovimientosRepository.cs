using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class CuentasBancariasMovimientosRepository
    {
        public static List<CuentasBancariasMovimientos> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.CuentasBancariasMovimientos
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<CuentasBancariasMovimientos> GetListByCuenta(int id, DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.CuentasBancariasMovimientos
                            .Include("Clasificadores")
                            .Include("Clasificadores1")
                            .Include("ChequesEmitidos")
                            .Include("ChequesRecibidos")
                            .Include("Empleados.Personas")
                            where p.CueBan_Id == id
                                  && (p.CueBanMov_FecEmi >= fechaDesde && p.CueBanMov_FecEmi <= fechaHasta)
                            select p).OrderByDescending(x => x.CueBanMov_FecEmi).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<sp_CuentasBancariasMovimientos_GrillaReturnModel> GetListCuentasBancariasMovimientosSP(int id, DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.sp_CuentasBancariasMovimientos_Grilla(id, fechaDesde, fechaHasta)
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<CuentasBancariasMovimientos> GetListConciliacionByCuenta(int id, DateTime fechaLimite)
        {
            using (var context = Utiles.ContextoLocal())
            {

                return (from p in context.CuentasBancariasMovimientos
                        .Include("Clasificadores")
                        .Include("ChequesEmitidos")
                        .Include("ChequesRecibidos")
                        .Include("Clasificadores1")
                        .Include("Empleados.Personas")
                        where p.CueBan_Id == id
                              && p.CueBanMov_FecEmi <= fechaLimite
                              && p.CueBanMov_FecReg == null
                        select p).OrderByDescending(x => x.CueBanMov_FecEmi).ToList();
            }
        }

        public static CuentasBancariasMovimientos Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancariasMovimientos
                            where p.CueBanMov_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Insert(CuentasBancariasMovimientos varia, CuentasBancariasMovimientos cuentaDestino)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.CuentasBancariasMovimientos.Add(varia);

                    if (cuentaDestino != null)
                        context.CuentasBancariasMovimientos.Add(cuentaDestino);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniqueCuentasBancariasMovimientos"))
                    throw new Exception("El empleado seleccionado ya se encuentra como firmante activo en la cuenta.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(CuentasBancariasMovimientos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.CuentasBancariasMovimientos.FirstOrDefault(x => x.CueBanMov_Id == varia.CueBanMov_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniqueCuentasBancariasMovimientos"))
                    throw new Exception("El empleado seleccionado ya se encuentra como firmante activo en la cuenta.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.CuentasBancariasMovimientos where p.CueBanMov_Id == id select p).FirstOrDefault();

                    context.CuentasBancariasMovimientos.Remove(valor);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static CuentasBancariasMovimientos GetByChequeEmitido(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancariasMovimientos
                            where p.CheqEmi_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static CuentasBancariasMovimientos GetMismaFechaCtaComprobante(DateTime fecha, int cuentaId, string comprobante)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancariasMovimientos
                            where p.CueBanMov_FecEmi == fecha && p.CueBan_Id == cuentaId && p.CueBanMov_Comprobante == comprobante
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<CuentasBancariasMovimientos> GetListSaldo(int cueId, DateTime fechaDesde)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancariasMovimientos
                            where p.CueBan_Id == cueId
                                  && p.CueBanMov_FecEmi < fechaDesde
                            select p).OrderByDescending(x => x.CueBanMov_FecEmi).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        ///<summary>
        ///Controla que la fecha del movimiento no sea previa a la última conciliación bancaria
        ///</summary>
        /// <param name="movimiento">Objeto que se esta queriendo insertar o eliminar</param>
        public static void ControlConciliaciones(CuentasBancariasMovimientos movimiento)
        {
            //Esto contorla que si se quiere insertar un movimiento menor o igual a la ultima fecha de conciliacion, no lo haga.
            var conciliaciones = CuentasBancariasConciliacionesRepository.GetList(movimiento.CueBan_Id);

            if (conciliaciones.Count > 0)
            {
                if (movimiento.CueBanMov_FecEmi <= conciliaciones.FirstOrDefault().CueBanConc_Fecha)
                    throw new Exception("Cuenta conciliada a " + conciliaciones.FirstOrDefault().CueBanConc_Fecha.ToString("dd/MM/yyyy") + ". No se puede realizar el movimiento.");
            }
        }
    }
}
