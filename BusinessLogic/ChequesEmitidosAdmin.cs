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
    public static class ChequesEmitidosAdmin
    {
        public static object GetListJson(int id)
        {
            try
            {
                return ChequesEmitidosRepository.GetList(id).Select(per =>
                    new
                    {
                        id = per.CheqEmi_Id,
                        numero = per.CheqEmi_Nro,
                        detalle = per.CheqEmi_Detalle ?? "",
                        importe = per.CheqEmi_Imp.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        diferido = per.CheqEmi_Dif ? "SI" : "NO",
                        estadoId = per.Clas_Estado_Id,
                        estado = per.Clasificadores.Clas_Desc,
                        persona = per.Personas != null ? per.Personas.NombreCompleto : "",
                        personaId = per.Per_Id,
                        fechaEmision = per.CheqEmi_FechaEmi.HasValue ? per.CheqEmi_FechaEmi.Value.ToString("dd/MM/yyyy") : "",
                        fechaPago = per.CheqEmi_FechaPago.HasValue ? per.CheqEmi_FechaPago.Value.ToString("dd/MM/yyyy") : "",
                        fechaCancelacion = per.CheqEmi_FechaCanc.HasValue ? per.CheqEmi_FechaCanc.Value.ToString("dd/MM/yyyy") : "",
                        saldo = per.CheqEmi_Imp.ToString("N2", CultureInfo.CreateSpecificCulture("en-US"))/* - per.ComprasFormasPagos.Sum(x => x.ComForPag_Imp)*/
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static ChequesEmitidos Get(int id)
        {
            try
            {
                return ChequesEmitidosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(ChequesEmitidos model, int? cueBanId, int? inicio, int? cantidad, bool diferido)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.CueBan_Id > 0)
                {
                    //lo pongo en estado PENDIENTE
                    model.Clas_Estado_Id = ClasificadoresRepository.Get("PEN", "Cheques - Estados").Clas_Id;

                    //verifico si existe un movimiento o lo creo si no existe
                    var movimiento = CuentasBancariasMovimientosRepository.GetByChequeEmitido(model.CheqEmi_Id);

                    if (movimiento != null)
                    {
                        movimiento.CueBanMov_Imp = model.CheqEmi_Imp;
                        movimiento.CueBanMov_Detalle = model.CheqEmi_Detalle;
                        movimiento.AudFecha = model.AudFecha;
                        movimiento.AudUser = model.AudUser;
                        movimiento.CueBanMov_FecDif = model.CheqEmi_FechaPago;
                        movimiento.CueBanMov_FecEmi = (DateTime)model.CheqEmi_FechaEmi;
                    }
                    else
                    {
                        movimiento = new CuentasBancariasMovimientos
                        {
                            CueBan_Id = model.CueBan_Id,
                            CheqEmi_Id = model.CheqEmi_Id,
                            Clas_TipoMov_Id = ClasificadoresRepository.Get("AUT", "Cuentas Bancarias Movimientos")
                                .Clas_Id,
                            CueBanMov_Egreso = true,
                            CueBanMov_Comprobante = model.CheqEmi_Nro.ToString(),
                            CueBanMov_Detalle = model.CheqEmi_Detalle,
                            CueBanMov_FecDif = model.CheqEmi_FechaPago,
                            CueBanMov_FecEmi = (DateTime)model.CheqEmi_FechaEmi,
                            CueBanMov_Imp = model.CheqEmi_Imp,
                            AudFecha = model.AudFecha,
                            AudUser = model.AudUser
                        };
                        movimiento.CueBanMov_Imp = model.CheqEmi_Imp;
                        movimiento.CueBanMov_Detalle = model.CheqEmi_Detalle;
                    }

                    ChequesEmitidosRepository.Update(model, movimiento);
                }
                else
                {
                    ChequesEmitidosRepository.Insert((int)cueBanId, (int)inicio, (int)cantidad, diferido, model.AudUser);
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
                ChequesEmitidosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static int GetUltimoCreado(int id)
        {
            try
            {
                return ChequesEmitidosRepository.GetUltimoCreado(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Anular(int id, int audUser)
        {
            try
            {
                //obtengo el cheque con el id y cambio el estado
                var model = ChequesEmitidosRepository.Get(id);
                model.AudFecha = DateTime.Now;
                model.AudUser = audUser;
                model.Clas_Estado_Id = ClasificadoresRepository.Get("ANU", "Cheques - Estados").Clas_Id;

                //obtengo el movimiento que voy a eliminar
                var movimiento = CuentasBancariasMovimientosRepository.GetByChequeEmitido(id);

                ChequesEmitidosRepository.Anular(model, movimiento);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<ChequesEmitidos> GetListDisponiblePendiente(int id)
        {
            try
            {
                return ChequesEmitidosRepository.GetListDisponiblePendiente(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<ChequesEmitidos> GetListPendiente(int id)
        {
            try
            {
                return ChequesEmitidosRepository.GetListPendiente(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
