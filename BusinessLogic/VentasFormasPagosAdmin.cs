using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class VentasFormasPagosAdmin
    {
        public static object GetListJsonByPagosRelacionados(int id)
        {
            try
            {
                return VentasFormasPagosRepository.GetListByPreciosRelacionados(id).Select(per =>
                    new
                    {
                        id = per.CD_Id,
                        comprobante = per.Ventas.ReciboCompleto,
                        fecha = per.VenForPag_Fec.ToString("dd/MM/yyyy"),
                        importe = per.VenForPag_Imp.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        voucherNro = "",
                        venId = per.Ventas.Ven_Id,
                        ventaRelacionadoId = per.Ventas.Ventas_Ven_Rel_Id != null ? per.Ventas.Ventas_Ven_Rel_Id.Ven_Id : 0,
                        esNota = per.Ventas.ForPunVen_Nom.Contains("NOTA")
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByChequeJson(int id)
        {
            try
            {
                return VentasFormasPagosRepository.GetListByCheque(id).Select(per =>
                    new
                    {
                        id = per.VenForPag_Id,
                        ventaId = per.Ven_Id,
                        cliente = per.Ventas.Ven_Apellido,
                        importe = per.VenForPag_Imp.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        fecha = per.VenForPag_Fec.ToString("dd/MM/yyyy"),
                        desc = per.Ventas != null ? per.Ventas.Ven_Detalle ?? "" : "",
                        fechaVenta = per.Ventas != null ? per.Ventas.Ven_Fec.ToString("dd/MM/yyyy") : "",
                        comprobante = per.Ventas.ReciboCompleto,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByVenJson(int id)
        {
            try
            {
                decimal salida;

                string[] joins = {
                    "BilletesMovimientos",
                    "Clas_ForPag",
                    "ChequesRecibidos",
                    "CuentasBancariasMovimientos.CuentasBancarias",
                    "Tarjetas.Clasificadores",
                    "TarjetasCuotas",
                    "Ventas.Clasificadores",
                };
                var lista = VentasFormasPagosRepository.GetListByVentaPersonalizado(id, joins);
                return lista.Select(per =>
                    new
                    {
                        id = per.VenForPag_Id,
                        cobroId = per.Ven_Id,
                        formaPago = per.Clas_ForPag.Clas_Desc,
                        formaPagoId = per.Clas_ForPag_Id,
                        detalle = Detalle(per),
                        chequeId = per.CheqRec_Id,
                        chequeRendido = per.ChequesRecibidos != null && per.ChequesRecibidos.CuentasBancariasMovimientos.Count > 0,
                        importe = (per.Ventas.Clasificadores.Clas_Desc != "PESOS" 
                            ? per.Clas_MonedasTipos.Clas_Desc == "PESOS"
                                ? per.VenForPag_Imp
                                : per.VenForPag_ImporteRecibido 
                            : per.VenForPag_Imp).ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        moneda = per.Clas_MonedasTipos.Clas_Desc,
                        cotizacion = per.VenForPag_Cotizacion.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        importePesos = (per.Clas_MonedasTipos.Clas_Desc == "PESOS"
                            ? per.VenForPag_ImporteRecibido
                            : per.VenForPag_Imp).ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        fecha = per.VenForPag_Fec.ToString("dd/MM/yyyy"),
                        desc = per.VenForPag_Desc ?? "",
                        monederoBilleteId = per.BilMov_Id != null ? per.BilMov_Id : 0,
                        estado = per.VenForPag_EstRend ?? "",
                        cobrador = per.Empleados != null ? per.Empleados.Personas.Per_Ape : "",
                        conciliado = per.CD_Id.HasValue,//per.CuentasBancariasMovimientos != null && per.CuentasBancariasMovimientos.ExtBan_Id != null,
                        interes = per.TarjetasCuotas != null ? per.TarjetasCuotas.TarCuo_Interes : 0,
                        importeInteres = per.VenForPag_Interes,
                        turistaObservaciones = decimal.TryParse(per.VenForPag_Desc, out salida)
                            ? Convert.ToDecimal(per.VenForPag_Desc).ToString("N", CultureInfo.CreateSpecificCulture("en-US"))
                            : per.VenForPag_Desc ?? "",
                        adjuntoNombre = per.VenForPag_AdjuntoNombre ?? "",
                        adjuntoArchivo = per.VenForPag_AdjuntoArchivo ?? "",
                        cuentaBancaria = per.CuentasBancariasMovimientos != null
                            ? per.CuentasBancariasMovimientos.CuentasBancarias.CueBan_Den
                            : "",
                        chequera = per.ChequesRecibidos != null
                            ? per.ChequesRecibidos.CheqRec_Detalle
                            : "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        private static string Detalle(VentasFormasPagos objeto)
        {
            try
            {
                var texto = "";
                switch (objeto.Clas_ForPag.Clas_Abrev)
                {
                    case "CON":
                        texto = objeto.BilMov_Id != null 
                            ? objeto.BilletesMovimientos.BilMov_Fecha.ToString("dd/MM/yyyy") + " - " + objeto.BilletesMovimientos.BilMov_Detalle 
                            : "NO TIENE MONEDERO RELACIONADO";
                        ; break;
                    case "CHE":
                        if (objeto.ChequesRecibidos == null)
                            throw new SystemException("El Clas_ForPag es 'CHEQUE', pero no tiene relación con ChequesRecibidos");
                        texto = "Nro: " + objeto.ChequesRecibidos.CheqRec_Nro + " - Fecha Pago: " + objeto.ChequesRecibidos.CheqRec_FechaPago.ToString("dd/MM/yyyy");
                        break;
                    case "TRA":
                        texto = "Cta Destino: " + (objeto.CuentasBancariasMovimientos != null
                                                    ? objeto.CuentasBancariasMovimientos.CuentasBancarias.CueBan_Den
                                                    : "SIN CUENTA ASOCIADA");
                        break;
                    case "TAR":
                        if (objeto.Tarjetas == null)
                            throw new SystemException("El Clas_ForPag es 'TARJETA', pero no tiene relación con Tarjetas");
                        texto = objeto.Tarjetas.Clasificadores.Clas_Desc + " - " + (objeto.Tarjetas.Tar_Debito ? "DEBITO" : "CRÉDITO")
                            + "(Cuotas: " + objeto.VenForPag_Cant + " - Interés: " + (objeto.TarCuo_Id != null ? objeto.TarjetasCuotas.TarCuo_Interes.ToString() : "0") + ")";
                        break;

                }
                return texto;
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "No se pudo recuperar los datos");

            }

        }

        public static void InsertOrUpdate(VentasFormasPagos model, ChequesRecibidos chequeNuevo, int? cuentaBancariaId, string nroComprobante,
            int? proveedorIdCotizacion)
        {
            try
            {
                var contado = ClasificadoresRepository.Get("CON", "Formas de Pago");
                var vuelto = ClasificadoresRepository.Get("VUE", "Formas de Pago");

                if (model.Clas_ForPag_Id == contado.Clas_Id || model.Clas_ForPag_Id == vuelto.Clas_Id)
                {
                    CajasDiariasAdmin.VerificarCajaDiaria(model.VenForPag_Fec);
                }

                var formaPago = ClasificadoresRepository.Get(model.Clas_ForPag_Id);


                CuentasBancariasMovimientos movimiento = null;
                BilletesMovimientos billeteMovimientos = null;
                VentasFormasPagos notaCreditoFormaPago = null;
                Ventas ventaRedondeo = null;
                VentasDetalles ventaDetalleRedondeo = null;
                VentasFormasPagos ventaFormaPagoRedondeo = null;
                

                model.AudFecha = DateTime.Now;
                model.VenForPag_EstRend = "SIN RENDIR";
                model.Emp_Cobro_Id = SeguridadUsuariosAdmin.Get(model.AudUser).Per.Empleados.FirstOrDefault().Emp_Id;
                //controlo si estoy creando un nuevo cheque - 18/02/2019
                if (model.CheqRec_Id == null && chequeNuevo.CheqRec_Imp > 0 && model.Clas_ForPag_Id == ClasificadoresRepository.Get("CHE", "Formas de Pago").Clas_Id)
                {
                    chequeNuevo.AudFecha = model.AudFecha;
                    chequeNuevo.AudUser = model.AudUser;
                    chequeNuevo.Clas_Estado_Id = ClasificadoresRepository.Get("PEN", "Cheques - Estados").Clas_Id;
                    model.ChequesRecibidos = chequeNuevo;
                }

                //se cobro a traves de CONTADO
                if (formaPago.Clas_Abrev == "CON" || formaPago.Clas_Abrev == "VUE")
                {
                    model.VenForPag_ImporteRecibido = formaPago.Clas_Abrev == "CON" ? model.VenForPag_ImporteRecibido : model.VenForPag_ImporteRecibido * -1;
                    model.VenForPag_Imp = formaPago.Clas_Abrev == "CON" ? model.VenForPag_Imp : model.VenForPag_Imp * -1;

                    var venta = VentasRepository.Get(model.Ven_Id);
                    billeteMovimientos = new BilletesMovimientos
                    {
                        AudFecha = model.AudFecha,
                        AudUser = model.AudUser,
                        BilMov_Fecha = model.VenForPag_Fec,
                        BilMov_Total = model.VenForPag_ImporteRecibido,
                        BilMov_Detalle = (formaPago.Clas_Abrev == "VUE" ? "Devolución " : "") + "Venta - " + venta.ReciboCompleto + (!string.IsNullOrEmpty(venta.Ven_Apellido) ? " - " + venta.Ven_Apellido : ""),
                        Clas_Mov_Id = ClasificadoresRepository.Get("COB", "Monederos - Movimientos").Clas_Id,
                        Mon_Id = (int)model.MonederoId
                    };

                    model.BilletesMovimientos = billeteMovimientos;
                }

                //se cobro a traves de una transferencia
                if (formaPago.Clas_Abrev == "TRA")
                {
                    // Compruebo si la forma de pago está en una cotización
                    var origen = "";

                    movimiento = new CuentasBancariasMovimientos
                    {
                        CueBan_Id = (int)cuentaBancariaId,
                        Clas_TipoMov_Id = ClasificadoresRepository.Get("AUT", "Cuentas Bancarias Movimientos")
                            .Clas_Id,
                        CueBanMov_Egreso = false,
                        CueBanMov_Comprobante = nroComprobante,
                        CueBanMov_Detalle = (model.VenForPag_Desc ?? "TRANSFERENCIA") + origen,
                        CueBanMov_FecEmi = model.VenForPag_Fec,
                        CueBanMov_Imp = model.VenForPag_ImporteRecibido,
                        AudFecha = model.AudFecha,
                        AudUser = model.AudUser
                    };

                    model.CuentasBancariasMovimientos = movimiento;
                }

                //se cobro a traves de una COMPENSACION
                if (formaPago.Clas_Abrev == "COM")
                {
                    var factura = VentasRepository.GetPersonalizado(model.Ven_Id, []);
                    //creo la forma de pago que le cargo a la nota de credito
                    notaCreditoFormaPago = new VentasFormasPagos
                    {
                        Ven_Id = (int)model.NotaCreditoId,
                        VenForPag_Fec = model.VenForPag_Fec,
                        Clas_ForPag_Id = model.Clas_ForPag_Id,
                        Clas_MonedasTipos_Id = model.Clas_MonedasTipos_Id,
                        VenForPag_Imp = model.VenForPag_Imp * -1,
                        VenForPag_ImporteRecibido = model.VenForPag_ImporteRecibido * -1,
                        VenForPag_Cotizacion = model.VenForPag_Cotizacion,
                        VenForPag_Desc = factura.ReciboCompleto,
                        AudUser = model.AudUser,
                        AudFecha = model.AudFecha
                    };
                }

                // Se cobro a traves de un redondeo
                if (formaPago.Clas_Abrev == "RED")
                {
                    var venta = VentasRepository.Get(model.Ven_Id);


                    //creo la forma de pago que le cargo a la nota de credito
                    ventaRedondeo = new Ventas
                    {
                        AudFecha = model.AudFecha,
                        AudUser = model.AudUser,
                        ForPunVen_Nom = "RECIBO X",
                        ForPunVen_Nro = 0,
                        ForPunVen_Punto = 0,
                        Ven_Fec = model.AudFecha,
                        Ven_Subtotal = model.VenForPag_Imp,
                        Ven_Total = model.VenForPag_Imp,
                        Ven_IVA = 0,
                        Ven_ImpInterno = 0,
                    };

                    ventaDetalleRedondeo = new VentasDetalles
                    {
                        VenDet_PrecioVenta = model.VenForPag_Imp,
                        VenDet_Cant = 1,
                        VenDet_Desc = "Recibo X - Redondeo",
                        VenDet_Bonif = 0,
                        VenDet_ImpInterno = 0,
                        VenDet_ValorIVA = 0,
                        VenDet_NetoIVA = 0,
                        Ventas = ventaRedondeo,
                    };
                    model.Ven_Id = 0;
                    model.Ventas = ventaRedondeo;
                }

                if (model.VenForPag_Id > 0)
                {
                    VentasFormasPagosRepository.Update(model);
                }
                else
                {
                    VentasFormasPagosRepository.Insert(model, chequeNuevo, movimiento, billeteMovimientos, notaCreditoFormaPago,
                        ventaRedondeo, ventaDetalleRedondeo);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static string Delete(int id)
        {
            try
            {
                CuentasBancariasMovimientos movimiento = null;
                var cambioMovimiento = "";
                var formaPago = VentasFormasPagosRepository.GetPersonalizado(id, []);

                //verifico si fue un pago por transferencia
                if (formaPago.CueBanMov_Id != null)
                {
                    movimiento = CuentasBancariasMovimientosRepository.Get((int)formaPago.CueBanMov_Id);
                    if (movimiento.CueBanMov_Imp == Math.Abs(formaPago.VenForPag_Imp))
                    {
                        cambioMovimiento = "D";
                    }
                    else
                    {
                        movimiento.CueBanMov_Imp -= Math.Abs(formaPago.VenForPag_Imp);
                        cambioMovimiento = "U";
                    }
                }

                VentasFormasPagosRepository.Delete(id, cambioMovimiento, movimiento);

                return "";
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
