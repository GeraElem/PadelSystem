using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class CajasDiariasRepository
    {
        public static List<CajasDiarias> GetList(int anio)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CajasDiarias
                            .Include("CajasDiariasDetalles")
                            .Include("SeguridadUsuarios_AudUser_ConfirmaVenta.Per")
                            .Include("SeguridadUsuarios_AudUser_ConfirmaAdministracion.Per")
                            .Include("VentasFormasPagos.Ventas")
                            where p.CD_Fecha.Year == anio
                            select p).OrderByDescending(x => x.CD_Fecha).ThenByDescending(x => x.CD_Diario).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static CajasDiarias Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CajasDiarias
                            .Include("CajasDiariasDetalles")
                            where p.CD_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static CajasDiarias GetByFecha(DateTime fecha, bool diaria)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CajasDiarias
                            where p.CD_Fecha == fecha
                                && p.CD_Diario == diaria
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Insert(CajasDiarias varia,
            List<CajasDiariasDetalles> detalles,
            List<VentasFormasPagos> ventasFormasPagos)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.CajasDiarias.Add(varia);

                    context.CajasDiariasDetalles.AddRange(detalles);

                    foreach (var item in ventasFormasPagos)
                    {
                        var viejo = context.VentasFormasPagos.FirstOrDefault(x => x.VenForPag_Id == item.VenForPag_Id);

                        context.Entry(viejo).CurrentValues.SetValues(item);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniqueCajasDiarias"))
                    throw new Exception("Ya existe una caja de cierre DIARIO para la fecha seleccionada.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(CajasDiarias varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.CajasDiarias.FirstOrDefault(x => x.CD_Id == varia.CD_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null 
                    && ex.InnerException.InnerException != null 
                    && ex.InnerException.InnerException.Message.Contains("uniqueProductosNomGen"))
                    throw new Exception("Ya existe ese nombre genérico asignado a esa marca/modelo.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void ConfirmacionAdministracion(CajasDiarias varia,
            List<BilletesMovimientos> movimientosEntrega,
            List<BilletesMovimientos> movimientosRecibe,
            BilletesMovimientos movimientoAjuste)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.CajasDiarias.FirstOrDefault(x => x.CD_Id == varia.CD_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    var cajasParciales = (from p in context.CajasDiarias where p.CD_Fecha == varia.CD_Fecha && !p.CD_Diario select p).ToList();

                    foreach (var item in cajasParciales)
                    {
                        var cajasParcialesDetalles = (from p in context.CajasDiariasDetalles where p.CD_Id == item.CD_Id select p).ToList();

                        context.CajasDiariasDetalles.RemoveRange(cajasParcialesDetalles);
                    }

                    context.CajasDiarias.RemoveRange(cajasParciales);

                    if (movimientosEntrega != null && movimientosEntrega.Count > 0)
                    {
                        //agrego el movimiento
                        context.BilletesMovimientos.AddRange(movimientosEntrega);
                    }

                    if (movimientosRecibe != null && movimientosRecibe.Count > 0)
                    {
                        //agrego el movimiento
                        context.BilletesMovimientos.AddRange(movimientosRecibe);
                    }

                    if (movimientoAjuste != null)
                    {
                        //agrego el movimiento
                        context.BilletesMovimientos.Add(movimientoAjuste);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null 
                    && ex.InnerException.InnerException != null 
                    && ex.InnerException.InnerException.Message.Contains("uniqueProductosNomGen"))
                    throw new Exception("Ya existe ese nombre genérico asignado a esa marca/modelo.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void ConfirmacionParcial(CajasDiarias varia, List<VentasFormasPagos> lista)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.CajasDiarias.FirstOrDefault(x => x.CD_Id == varia.CD_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    foreach (var item in lista)
                    {
                        var viejoVenta = context.VentasFormasPagos.FirstOrDefault(x => x.VenForPag_Id == item.VenForPag_Id);

                        context.Entry(viejoVenta).CurrentValues.SetValues(item);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null 
                    && ex.InnerException.InnerException != null 
                    && ex.InnerException.InnerException.Message.Contains("uniqueProductosNomGen"))
                    throw new Exception("Ya existe ese nombre genérico asignado a esa marca/modelo.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.CajasDiarias where p.CD_Id == id select p).FirstOrDefault();

                    var detalles = (from p in context.CajasDiariasDetalles where p.CD_Id == id select p).ToList();

                    context.CajasDiariasDetalles.RemoveRange(detalles);

                    var ventasFormasPagos = (from p in context.VentasFormasPagos where p.CD_Id == id select p).ToList();

                    foreach (var item in ventasFormasPagos)
                    {
                        var viejo = context.VentasFormasPagos.FirstOrDefault(x => x.VenForPag_Id == item.VenForPag_Id);

                        viejo.CD_Id = null;

                        context.Entry(viejo).CurrentValues.SetValues(viejo);
                    }

                    context.CajasDiarias.Remove(valor);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
