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
    public static class BilletesMovimientosAdmin
    {
        public static void Insert(BilletesMovimientos model,
                                          int? cuentaBancariaId, string nroComprobante,
                                          int? personaId, string obsEmpEfe,
                                          int? monederoDestinoId,
                                          decimal? cotizacion)
        {
            try
            {
                model.AudFecha = DateTime.Now;
                var tipoMoneda = ClasificadoresRepository.Get((int)model.Clas_Mov_Id);
                CuentasBancariasMovimientos movimiento = null;
                BilletesMovimientos monederoDestino = null;

                //INTERCAMBIO MONEDERO
                if (tipoMoneda.Clas_Abrev == "IM")
                {
                    monederoDestino = new BilletesMovimientos
                    {
                        Mon_Id = (int)monederoDestinoId,
                        BilMov_Fecha = model.BilMov_Fecha,
                        BilMov_Detalle = model.BilMov_Detalle,
                        //segundo movimiento con signo positivo
                        BilMov_Total = model.BilMov_Total,
                        Clas_Mov_Id = model.Clas_Mov_Id,
                        AudUser = model.AudUser,
                        AudFecha = model.AudFecha,
                    };
                    model.BilletesMovimientos_BilMov_Rel_Id = monederoDestino;
                    //monedero egreso
                    model.BilMov_Total *= -1;
                }

                //CAMBIO MONEDA
                if (tipoMoneda.Clas_Abrev == "CAMO")
                {
                    var moneDestino = MonederosRepository.Get((int)monederoDestinoId);
                    var moneOrigen = MonederosRepository.Get(model.Mon_Id);

                    monederoDestino = new BilletesMovimientos
                    {
                        Mon_Id = (int)monederoDestinoId,
                        BilMov_Fecha = model.BilMov_Fecha,
                        BilMov_Detalle = model.BilMov_Detalle + " / Cotización: " + cotizacion + " / Origen: " + moneOrigen.Mon_Nom + " - " + moneOrigen.Clasificadores.Clas_Desc,
                        //segundo movimiento con signo positivo
                        BilMov_Total = model.BilMov_Total / (decimal)cotizacion,
                        Clas_Mov_Id = model.Clas_Mov_Id,
                        AudUser = model.AudUser,
                        AudFecha = model.AudFecha,
                    };
                    model.BilMov_Detalle = model.BilMov_Detalle + " / Cotización: " + cotizacion + " / Destino: " +
                                           moneDestino.Mon_Nom + " - " + moneDestino.Clasificadores.Clas_Desc;
                    model.BilletesMovimientos_BilMov_Rel_Id = monederoDestino;
                    //monedero egreso
                    model.BilMov_Total *= -1;
                }

                //DEPOSITO - BANCO
                if (tipoMoneda.Clas_Abrev == "DEPB")
                {
                    movimiento = new CuentasBancariasMovimientos
                    {
                        CueBan_Id = (int)cuentaBancariaId,
                        Clas_TipoMov_Id = ClasificadoresRepository.Get("AUT", "Cuentas Bancarias Movimientos")
                            .Clas_Id,
                        // CueBanMov_Egreso = 0
                        CueBanMov_Egreso = false,
                        CueBanMov_Comprobante = nroComprobante,
                        CueBanMov_Detalle = model.BilMov_Detalle ?? "TRANSFERENCIA",
                        CueBanMov_FecEmi = model.BilMov_Fecha,
                        // Es un ingreso positivo
                        CueBanMov_Imp = model.BilMov_Total,
                        AudFecha = model.AudFecha,
                        AudUser = model.AudUser
                    };
                    model.CuentasBancariasMovimientos = movimiento;

                    // Al confirmar, graba el registro en el monedero como un egreso
                    model.BilMov_Total = movimiento.CueBanMov_Imp * -1;
                }

                //EXTRACCION - BANCO
                if (tipoMoneda.Clas_Abrev == "EXTB")
                {
                    movimiento = new CuentasBancariasMovimientos
                    {
                        CueBan_Id = (int)cuentaBancariaId,
                        Clas_TipoMov_Id = ClasificadoresRepository.Get("AUT", "Cuentas Bancarias Movimientos")
                            .Clas_Id,
                        // CueBanMov_Egreso = 1
                        CueBanMov_Egreso = true,
                        CueBanMov_Comprobante = nroComprobante,
                        CueBanMov_Detalle = model.BilMov_Detalle ?? "EXTRACCION",
                        CueBanMov_FecEmi = model.BilMov_Fecha,
                        // El importe va siempre positivo
                        CueBanMov_Imp = model.BilMov_Total,
                        AudFecha = model.AudFecha,
                        AudUser = model.AudUser
                    };

                    model.CuentasBancariasMovimientos = movimiento;
                }

                BilletesMovimientosRepository.Insert(model);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson(int id, DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                var saldoAnterior = BilletesMovimientosRepository.GetSaldoAnterior(id, fechaDesde);
                var registros = BilletesMovimientosRepository.GetListByMonedero(id, fechaDesde, fechaHasta);
                decimal _cantidad = (saldoAnterior ?? 0) + registros.Sum(x => x.BilMov_Total);
                var lista = new List<object>();
                lista.Add(new
                {
                    id = 0,
                    fecha = "",
                    detalle = "TOTAL",
                    ingreso = "",
                    egreso = "",
                    saldo = _cantidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                    tipo = "",
                    total = "",
                    conciliado = false,
                });
                foreach (var item in registros)
                {
                    lista.Add(
                        new
                        {
                            id = item.BilMov_Id,
                            fecha = item.BilMov_Fecha.ToString("dd/MM/yyyy"),
                            detalle = item.BilMov_Detalle,
                            ingreso = item.BilMov_Total > 0 ? item.BilMov_Total.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")) : "",
                            egreso = item.BilMov_Total < 0 ? (item.BilMov_Total * -1).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")) : "",
                            saldo = _cantidad.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            tipo = item.Clasificadores != null ? item.Clasificadores.Clas_Desc : "",
                            total = item.BilMov_Total.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                            conciliado = item.CuentasBancariasMovimientos != null && item.CuentasBancariasMovimientos.CueBanMov_FecReg.HasValue,
                        });
                    _cantidad -= item.BilMov_Total;
                }

                lista.Add(new
                {
                    id = 0,
                    fecha = fechaDesde.ToString("dd/MM/yyyy"),
                    detalle = "SALDO ANTERIOR",
                    ingreso = "",
                    egreso = "",
                    saldo = (saldoAnterior ?? 0).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                    tipo = "",
                    total = "",
                    conciliado = false,
                });

                return lista;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                var original = BilletesMovimientosRepository.Get(id);
                BilletesMovimientosRepository.Delete(id, original.CueBanMov_Id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Update(BilletesMovimientos model)
        {
            try
            {
                CuentasBancariasMovimientos ctaBancariaMov = null;

                var original = BilletesMovimientosRepository.Get(model.BilMov_Id);

                original.BilMov_Detalle = model.BilMov_Detalle;
                original.BilMov_Total = original.BilMov_Total > 0 ? model.BilMov_Total : model.BilMov_Total * -1;
                original.BilMov_Fecha = model.BilMov_Fecha;
                original.AudFecha = DateTime.Now;

                //verifico si estoy actualizando un movimiento de DEPOSITO o EXTRACCIÓN
                if (original.CueBanMov_Id != null)
                {
                    ctaBancariaMov = CuentasBancariasMovimientosRepository.Get((int)original.CueBanMov_Id);

                    ctaBancariaMov.CueBanMov_FecEmi = model.BilMov_Fecha;
                    ctaBancariaMov.CueBanMov_Imp = ctaBancariaMov.CueBanMov_Egreso ? model.BilMov_Total * -1 : model.BilMov_Total;
                    ctaBancariaMov.CueBanMov_Detalle = model.BilMov_Detalle;
                }

                BilletesMovimientosRepository.Update(original, ctaBancariaMov);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
