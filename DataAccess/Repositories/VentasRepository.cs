using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class VentasRepository
    {
        public static List<Ventas> GetList(DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.Ventas
                            .Include("Clientes.Personas")
                            where p.Ven_Fec.Date >= fechaDesde && p.Ven_Fec.Date <= fechaHasta
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<Ventas> GetListByCliente(int cliId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.Ventas
                            .Include("Clasificadores")
                            where p.Cli_Id == cliId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static Ventas Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.Ventas
                            where p.Ven_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static Ventas GetPersonalizado(int id, string[] joins)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    // Iniciar la consulta con la entidad Reservas
                    var query = context.Ventas.AsQueryable();

                    // Aplicar los Includes dinámicamente
                    foreach (var join in joins)
                    {
                        query = query.Include(join);
                    }

                    // Filtrar por el ID y obtener el primer resultado
                    return query.FirstOrDefault(c => c.Ven_Id == id);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<Ventas> GetNotasCreditoCompensar(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Ventas.Include("VentasFormasPagos")
                            where p.ForPunVen_Nom.Contains("NOTA DE CRÉDITO")
                                && p.Ven_Anulada == false
                                && (p.Ven_Total + p.VentasFormasPagos.Sum(x => x.VenForPag_Imp) != 0 || p.VentasFormasPagos.Count == 0)
                                && p.Cli_Id == id
                            select p).OrderByDescending(x => x.Ven_Fec).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(Ventas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.Ventas.FirstOrDefault(x => x.Ven_Id == varia.Ven_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(Ventas varia, List<VentasDetalles> detalles, List<VentasFormasPagos> pagos)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.Ventas.FirstOrDefault(x => x.Ven_Id == varia.Ven_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    var detallesOriginales = (from p in context.VentasDetalles
                                              where p.Ven_Id == varia.Ven_Id
                                              select p).ToList();

                    // ACTUALIZO/BORRO LOS COBROS DETALLES
                    foreach (var item in detallesOriginales)
                    {
                        var existe = detalles.FirstOrDefault(x => x.VenDet_Id == item.VenDet_Id);

                        //si existe actualizo la informacion
                        if (existe != null)
                        {
                            var viejoDetalle = context.VentasDetalles.FirstOrDefault(x => x.VenDet_Id == existe.VenDet_Id);

                            context.Entry(viejoDetalle).CurrentValues.SetValues(existe);
                        }
                        else
                        {
                            //si no existe elimino el registro
                            context.VentasDetalles.Remove(item);
                        }
                    }

                    //CARGO LOS COBROS DETALLES NUEVOS
                    foreach (var item in detalles.Where(x => x.VenDet_Id == 0).ToList())
                    {
                        VentasDetallesRepository.CorregirCotizacion(new List<VentasDetalles> { item }, varia);

                        context.VentasDetalles.Add(item);
                    }

                    var formasPagosOriginales = (from p in context.VentasFormasPagos
                                                 where p.Ven_Id == varia.Ven_Id
                                                 select p).ToList();

                    VentasFormasPagos existePago = null;
                    // ACTUALIZO/BORRO LAS FORMAS DE PAGO
                    foreach (var item in formasPagosOriginales)
                    {
                        if (pagos != null)
                            existePago = pagos.Where(x => x.VenForPag_Id == item.VenForPag_Id).FirstOrDefault();
                        else
                            existePago = null;

                        if (existePago == null)
                        {
                            //si no existe elimino el registro
                            context.VentasFormasPagos.Remove(item);
                        }
                    }

                    //CARGO LAS FORMAS DE PAGO NUEVO
                    if (pagos != null)
                        foreach (var item in pagos.Where(x => x.VenForPag_Id == 0).ToList())
                        {
                            item.AudFecha = DateTime.Now;
                            item.AudUser = varia.AudUser;
                            context.VentasFormasPagos.Add(item);
                        }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                    if (ex.InnerException.InnerException != null)
                        if (ex.InnerException.InnerException.Message.Contains("uniqueColaborarNomGen"))
                            throw new Exception("Ya existe ese nombre genérico asignado a esa marca/modelo.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        /// <summary>
        /// SE UTILIZA EN LA VENTA MANUAL Y TAMBIEN EN LA FACTURACION DE LA RENDICION DE COMISIONISTA
        /// </summary>
        /// <param name="varia"></param>
        /// <param name="detalles"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string InsertFacturaManual(Ventas varia, List<VentasDetalles> detalles)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var eventosAFIP = "";

                    //SELECCIONO EL PUNTO DE VENTA
                    var viejo = context.PuntosVentas.FirstOrDefault(x => x.PtoVta_Id == varia.ForPunVen_Punto);

                    #region Venta = Factura

                    ActualizarVenta(varia);

                    var ventaFacturaDetalles = detalles.Select(item => new VentasDetalles
                    {
                        VenDet_Cant = item.VenDet_Cant,
                        VenDet_Desc = item.VenDet_Desc,
                        Ventas = varia,
                        VenDet_Bonif = item.VenDet_Bonif,
                        VenDet_ImpInterno = item.VenDet_ImpInterno,
                        VenDet_NetoIVA = item.VenDet_NetoIVA,
                        VenDet_ValorIVA = item.VenDet_ValorIVA,
                        VenDet_PrecioVenta = item.VenDet_PrecioVenta,
                    }).ToList();

                    #endregion

                    if (viejo.PtoVta_AFIP)
                    {
                        //FACTURA ELECTRONICA
                        eventosAFIP = FacturaElectronica.CrearFacturaArmada(varia.ForPunVen_Nom, viejo, varia, ventaFacturaDetalles, context);
                    }
                    else
                    {
                        //FACTURA MANUAL
                        if (!viejo.PtoVta_ImpFis)
                        {
                            if (varia.ForPunVen_Nro == 0)
                            {
                                varia.ForPunVen_Nro = PuntosVentasRepository.ObtenerUltimoNumero(varia.ForPunVen_Nom, viejo) + 1;
                                PuntosVentasRepository.SetearUltimoNumero(varia.ForPunVen_Nom, viejo, varia.ForPunVen_Nro, context);
                            }
                        }
                        else
                        {
                            varia.ForPunVen_Nro = 0;
                        }
                    }
                    context.Ventas.Add(varia);

                    VentasDetallesRepository.CorregirCotizacion(ventaFacturaDetalles, varia);
                    context.VentasDetalles.AddRange(ventaFacturaDetalles);

                    context.Entry(viejo).CurrentValues.SetValues(viejo);

                    context.SaveChanges();

                    varia.Ven_Id = varia.Ven_Id;

                    return eventosAFIP;
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                    if (ex.InnerException.InnerException != null)
                        if (ex.InnerException.InnerException.Message.Contains("uniqueVentas"))
                            throw new Exception("N° de comprobante existente.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        private static void ActualizarVenta(Ventas varia)
        {
            varia.Clas_Moneda_Id = varia.Clas_Moneda_Id == null ? ClasificadoresRepository.Get("PES", "Monedas Tipos").Clas_Id : varia.Clas_Moneda_Id.Value;
            varia.Ven_Cotizacion = varia.Ven_Cotizacion < 1 ? 1 : varia.Ven_Cotizacion;
            varia.Ven_TotalPesos = Math.Round(varia.Ven_Cotizacion * varia.Ven_Total, 2);
        }
    }
}
