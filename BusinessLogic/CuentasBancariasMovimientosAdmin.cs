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
    public static class CuentasBancariasMovimientosAdmin
    {
        public static object GetListByCuentaJson(int id, DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                return CuentasBancariasMovimientosRepository.GetListCuentasBancariasMovimientosSP(id, fechaDesde, fechaHasta).Select(per =>
                    new
                    {
                        id = per.CueBanMov_Id,
                        detalle = per.Detalle,
                        comprobante = per.Comprobante ?? "",
                        ingreso = per.Ingreso.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        egreso = per.Egreso.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        saldo = per.Saldo?.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        cheque = per.Cheque,
                        fechaEmision = per.FechaEmision ?? "",
                        fechaDiferido = per.FechaDiferido ?? "",
                        fechaConciliacion = per.FechaConciliado ?? "",
                        conciliacion = per.Conciliado > 0,
                        origen = per.Origen,
                        origenId = per.Id_Origen,
                        tipoMovimiento = per.TipoCarga,
                        clasRubroId = per.Clas_Rubros_Id,
                        rubroId = per.RubroId,
                        empId = per.Emp_Id
                    }
                );
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static CuentasBancariasMovimientos Get(int id)
        {
            try
            {
                return CuentasBancariasMovimientosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(CuentasBancariasMovimientos varia, int? cuentaPropiaId)
        {
            try
            {
                varia.AudFecha = DateTime.Now;
                varia.Clas_TipoMov_Id = ClasificadoresRepository.Get("MAN", "Cuentas Bancarias Movimientos").Clas_Id;

                CuentasBancariasMovimientos cuentaDestino = null;

                //si es una transferencia entre cuentas genero el movimiento en la otra cuenta
                if (cuentaPropiaId != null)
                {
                    varia.Clas_TipoMov_Id = ClasificadoresRepository.Get("ENTCU", "Cuentas Bancarias Movimientos").Clas_Id;
                    cuentaDestino = new CuentasBancariasMovimientos
                    {
                        AudFecha = varia.AudFecha,
                        AudUser = varia.AudUser,
                        Clas_TipoMov_Id = varia.Clas_TipoMov_Id,
                        CueBanMov_Comprobante = varia.CueBanMov_Comprobante,
                        CueBanMov_Detalle = varia.CueBanMov_Detalle,
                        CueBanMov_Egreso = !varia.CueBanMov_Egreso,
                        CueBanMov_FecEmi = varia.CueBanMov_FecEmi,
                        CueBan_Id = (int)cuentaPropiaId,
                        CueBanMov_Imp = varia.CueBanMov_Imp
                    };
                }


                if (varia.CueBanMov_Id > 0)
                {
                    CuentasBancariasMovimientosRepository.Update(varia);
                }
                else
                {
                    CuentasBancariasMovimientosRepository.Insert(varia, cuentaDestino);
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
                CuentasBancariasMovimientosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void UpdateDetalle(CuentasBancariasMovimientos varia)
        {
            try
            {
                var model = CuentasBancariasMovimientosRepository.Get(varia.CueBanMov_Id);
                model.CueBanMov_Detalle = varia.CueBanMov_Detalle;
                model.AudFecha = DateTime.Now;
                model.AudUser = varia.AudUser;

                CuentasBancariasMovimientosRepository.Update(model);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
