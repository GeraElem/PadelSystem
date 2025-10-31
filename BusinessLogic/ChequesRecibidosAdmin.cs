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
    public static class ChequesRecibidosAdmin
    {
        public static List<ChequesRecibidos> GetListByPersona(int id)
        {
            try
            {
                return ChequesRecibidosRepository.GetListByPersona(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson()
        {
            try
            {
                return ChequesRecibidosRepository.GetList().Select(per =>
                    new
                    {
                        id = per.CheqRec_Id,
                        numero = per.CheqRec_Nro,
                        detalle = per.CheqRec_Detalle ?? "",
                        importe = per.CheqRec_Imp.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        diferido = per.CheqRec_Dif ? "SI" : "NO",
                        estadoId = per.Clas_Estado_Id,
                        estado = per.Clas_Estado.Clas_Desc,
                        bancoId = per.Clas_Banco_Id,
                        banco = per.Clas_Banco.Clas_Desc,
                        persona = per.Personas != null ? per.Personas.NombreCompleto : "",
                        personaId = per.Per_Id,
                        fechaEmision = per.CheqRec_FechaEmi.ToString("dd/MM/yyyy"),
                        fechaPago = per.CheqRec_FechaPago.ToString("dd/MM/yyyy"),
                        fechaCancelacion = per.CheqRec_FechaCanc.HasValue ? per.CheqRec_FechaCanc.Value.ToString("dd/MM/yyyy") : "",
                        saldo = (per.CheqRec_Imp - per.VentasFormasPagos.Sum(x => x.VenForPag_Imp)).ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        //tieneCobros = per.ComprasFormasPagos.Any(),
                        tienePagos = per.VentasFormasPagos.Any()
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<ChequesRecibidos> GetListDisponiblePendiente(int id)
        {
            try
            {
                return ChequesRecibidosRepository.GetListDisponiblePendiente(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<ChequesRecibidos> GetListPendientes(decimal montoTope)
        {
            try
            {
                return ChequesRecibidosRepository.GetListPendientes(montoTope);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListParaCobrarJson()
        {
            try
            {
                return ChequesRecibidosRepository.GetListParaCobrar().Select(per => new
                {
                    id = per.CheqRec_Id,
                    text = "Fecha Pago: " + per.CheqRec_FechaPago.ToString("dd/MM/yyyy") + " - " + per.CheqRec_Nro.ToString() + " - " + per.Personas.NombreCompleto + " - " + per.CheqRec_Detalle + " - Importe: " + per.CheqRec_Imp.ToString("N"),
                    importe = per.CheqRec_Imp
                }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }


        public static ChequesRecibidos Get(int id)
        {
            try
            {
                return ChequesRecibidosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(ChequesRecibidos model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                //lo pongo en estado PENDIENTE
                model.Clas_Estado_Id = ClasificadoresRepository.Get("PEN", "Cheques - Estados").Clas_Id;

                if (model.CheqRec_Id > 0)
                {
                    ChequesRecibidosRepository.Update(model);
                }
                else
                {
                    ChequesRecibidosRepository.Insert(model);
                }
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
                ChequesRecibidosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Cancelar(int id, int? cueBanId, int? monederoId, DateTime fechaDeposito)
        {
            try
            {
                //obtengo el cheque con el id y cambio el estado
                var model = ChequesRecibidosRepository.Get(id);
                model.AudFecha = DateTime.Now;
                model.Clas_Estado_Id = ClasificadoresRepository.Get("CAN", "Cheques - Estados").Clas_Id;
                model.CheqRec_FechaCanc = model.AudFecha;
                CuentasBancariasMovimientos movimientoBancario = null;
                BilletesMovimientos movimientoMonedero = null;

                if (cueBanId.HasValue)
                {
                    //creo el movimiento que voy a guardar
                    movimientoBancario = new CuentasBancariasMovimientos
                    {
                        CueBan_Id = cueBanId.Value,
                        CheqRec_Id = model.CheqRec_Id,
                        Clas_TipoMov_Id = ClasificadoresRepository.Get("AUT", "Cuentas Bancarias Movimientos")
                            .Clas_Id,
                        CueBanMov_Egreso = false,
                        CueBanMov_Comprobante = model.CheqRec_Nro.ToString(),
                        CueBanMov_Detalle = model.CheqRec_Detalle,
                        CueBanMov_FecDif = model.CheqRec_FechaPago,
                        CueBanMov_FecEmi = fechaDeposito,
                        CueBanMov_Imp = model.CheqRec_Imp,
                        AudFecha = model.AudFecha,
                        AudUser = model.AudUser
                    };
                }
                else if (monederoId.HasValue)
                {
                    var tipoMovimiento = ClasificadoresRepository.Get("EXTB", "Monederos - Movimientos");
                    if (tipoMovimiento == null)
                        throw new Exception("El clasificador Extracto Bancario no se ha configurado");

                    movimientoMonedero = new BilletesMovimientos
                    {
                        Mon_Id = monederoId.Value,
                        BilMov_Fecha = fechaDeposito,
                        BilMov_Detalle = "Cobro Cheque - " + model.CheqRec_Detalle,
                        BilMov_Total = model.CheqRec_Imp,
                        CheqRec_Id = model.CheqRec_Id,
                        Clas_Mov_Id = tipoMovimiento.Clas_Id,
                        AudUser = model.AudUser,
                        AudFecha = model.AudFecha,
                    };
                }

                ChequesRecibidosRepository.Cancelar(model, movimientoBancario, movimientoMonedero);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        
    }
}
