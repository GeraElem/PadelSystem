using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class VentasFormasPagosRepository
    {
        public static List<VentasFormasPagos> GetListCajaDiaria(DateTime fecha)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.VentasFormasPagos
                            .Include("BilletesMovimientos.Monederos")
                            where p.VenForPag_Fec == fecha
                                  && p.Ventas.Cli_Id == null
                                  && (p.BilletesMovimientos.Monederos.Mon_Nom.Contains("VENTAS")
                                  || !p.BilMov_Id.HasValue)
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
        public static List<VentasFormasPagos> GetListCajaDiariaByEmpleado(DateTime fecha, int empleadoId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.VentasFormasPagos
                            .Include("Clasificadores")
                            where p.Emp_Cobro_Id == empleadoId
                              && p.VenForPag_Fec == fecha
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
        public static List<VentasFormasPagos> GetListByPreciosRelacionados(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.VentasFormasPagos
                            .Include("Ventas.Ventas_Ven_Rel_Id")
                            where p.CD_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<VentasFormasPagos> GetListByCheque(int chequeId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.VentasFormasPagos
                            .Include("Ventas")
                            where p.CheqRec_Id == chequeId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<VentasFormasPagos> GetListByVenta(int ventaId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.VentasFormasPagos
                                .Include("BilletesMovimientos")
                                .Include("ChequesRecibidos.CuentasBancariasMovimientos")
                                .Include("Clasificadores")
                                .Include("Clasificadores1")
                                .Include("CuentasBancariasMovimientos")
                                .Include("CuentasBancariasMovimientos.CuentasBancarias")
                                .Include("Empleados.Personas")
                                .Include("Recibos")
                                .Include("Tarjetas.Clasificadores")
                                .Include("Tarjetas.Clasificadores")
                                .Include("Tarjetas.TarjetasCuotas")
                                .Include("TarjetasCuotas")
                                .Include("Ventas.Clasificadores1")
                            where p.Ven_Id == ventaId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static VentasFormasPagos GetPersonalizado(int id, string[] joins)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    // Iniciar la consulta con la entidad Reservas
                    var query = context.VentasFormasPagos.AsQueryable();

                    // Aplicar los Includes dinámicamente
                    foreach (var join in joins)
                    {
                        query = query.Include(join);
                    }

                    // Filtrar por el ID y obtener el primer resultado
                    return query.FirstOrDefault(c => c.VenForPag_Id == id);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<VentasFormasPagos> GetListByVentaPersonalizado(int id, string[] joins)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    // Iniciar la consulta con la entidad Reservas
                    var query = context.VentasFormasPagos.AsQueryable();

                    // Aplicar los Includes dinámicamente
                    foreach (var join in joins)
                    {
                        query = query.Include(join);
                    }

                    // Filtrar por el ID y obtener el primer resultado
                    return query.Where(c => c.Ven_Id == id).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        private static void ActualizarVenta(Ventas varia)
        {
            varia.Clas_Moneda_Id = varia.Clas_Moneda_Id == null ? ClasificadoresRepository.Get("PES", "Monedas Tipos").Clas_Id : varia.Clas_Moneda_Id.Value;
            varia.Ven_Cotizacion = varia.Ven_Cotizacion < 1 ? 1 : varia.Ven_Cotizacion;
            varia.Ven_TotalPesos = Math.Round(varia.Ven_Cotizacion * varia.Ven_Total, 2);
        }

        public static void Insert(
            VentasFormasPagos varia,
            ChequesRecibidos chequeNuevo,
            CuentasBancariasMovimientos movimiento,
            BilletesMovimientos billetesMovimientos,
            VentasFormasPagos formaPagoCompensacion,
            Ventas ventaRedondeo, VentasDetalles ventaDetalleRedondeo)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    using (var dbcxtransaction = context.Database.BeginTransaction())
                    {
                        try
                        {
                            context.VentasFormasPagos.Add(varia);

                            //Cheque - 18/02/2019
                            if (varia.CheqRec_Id == 0)
                            {
                                context.ChequesRecibidos.Add(chequeNuevo);
                            }

                            //Transferencia - 20/03/2019
                            if (movimiento != null)
                            {
                                //es un movimiento ya existen lo edito
                                if (movimiento.CueBanMov_Id > 0)
                                {
                                    var viejo =
                                        context.CuentasBancariasMovimientos.Attach(
                                            context.CuentasBancariasMovimientos.Single(i => i.CueBanMov_Id == movimiento.CueBanMov_Id));

                                    context.Entry(viejo).CurrentValues.SetValues(movimiento);
                                }
                                else
                                {
                                    context.CuentasBancariasMovimientos.Add(movimiento);
                                }
                                //CuentasBancariasMovimientosRepository.ControlConciliaciones(movimiento);
                            }

                            if (billetesMovimientos != null)
                            {
                                context.BilletesMovimientos.Add(billetesMovimientos);
                            }

                            if (formaPagoCompensacion != null)
                            {
                                context.VentasFormasPagos.Add(formaPagoCompensacion);
                            }

                            // Redondeo

                            if (ventaRedondeo != null)
                            {
                                ActualizarVenta(ventaRedondeo);
                                context.Ventas.Add(ventaRedondeo);

                                VentasDetallesRepository.CorregirCotizacion(new List<VentasDetalles> { ventaDetalleRedondeo }, ventaRedondeo);
                                context.VentasDetalles.Add(ventaDetalleRedondeo);
                            }

                            context.SaveChanges();
                            dbcxtransaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            dbcxtransaction.Rollback();
                            throw Catcher.Catchear(ex, "No se pudo realizar la operación");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("Cuenta conciliada"))
                    throw ex;
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(VentasFormasPagos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.VentasFormasPagos.FirstOrDefault(x => x.VenForPag_Id == varia.VenForPag_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id,
            string cambioMovimiento,
            CuentasBancariasMovimientos movimiento)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.VentasFormasPagos where p.VenForPag_Id == id select p).FirstOrDefault();

                    if (movimiento != null)
                    {
                        if (cambioMovimiento == "D")
                        {
                            var mov = (from p in context.CuentasBancariasMovimientos
                                       where p.CueBanMov_Id == movimiento.CueBanMov_Id
                                       select p).FirstOrDefault();
                            context.CuentasBancariasMovimientos.Remove(mov);
                        }
                        else
                        {
                            var viejo = context.CuentasBancariasMovimientos.FirstOrDefault(x => x.CueBanMov_Id == movimiento.CueBanMov_Id);

                            context.Entry(viejo).CurrentValues.SetValues(movimiento);
                        }
                        CuentasBancariasMovimientosRepository.ControlConciliaciones(movimiento);
                    }

                    if (valor.BilMov_Id.HasValue)
                    {
                        var billetesMovimiento = (from p in context.BilletesMovimientos where p.BilMov_Id == valor.BilMov_Id select p).FirstOrDefault();
                        context.BilletesMovimientos.Remove(billetesMovimiento);
                    }

                    context.VentasFormasPagos.Remove(valor);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Cuenta conciliada"))
                    throw Catcher.Catchear(ex, "");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la eliminación.");
            }
        }
    }
}