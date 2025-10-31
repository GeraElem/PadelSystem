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
    public static class CajasDiariasDetallesAdmin
    {
        public static object GetListJson(DateTime fecha, bool cierre, int segUsuIdLogeado)
        {
            try
            {
                return CajasDiariasDetallesRepository.GetListSinCerrar(fecha, SeguridadUsuariosAdmin.Get(segUsuIdLogeado).Per.Empleados.FirstOrDefault().Emp_Id, cierre).Select(per =>
                    new
                    {
                        forma = per.Forma,
                        moneda = per.Moneda,
                        importeMoneda = per.ImpMoneda.HasValue ? per.ImpMoneda.Value.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")) : "",
                        importe = per.Importe.HasValue ? per.Importe.Value.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")) : "",
                        observacion = "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson(int id)
        {
            try
            {
                return CajasDiariasDetallesRepository.GetList(id).Select(per =>
                    new
                    {
                        id = per.CD_Id,
                        forma = per.CDDet_Forma,
                        moneda = per.CDDet_Moneda,
                        importeMoneda = per.CDDet_ImporteMoneda.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        importe = per.CDDet_ImportePesos.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        cierreCaja = per.CajasDiarias.CD_Diario,
                        fechaCaja = per.CajasDiarias.CD_Fecha.ToString("dd/MM/yyyy"),
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        /// <summary>
        /// Devuelve una lista de Formas de Pago por una CajaDetalle (dede un SP)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static object GetListFormasPagoJson(DateTime fecha, string forma, string moneda, int seguridadUsuarioId, bool cierre)
        {
            try
            {
                // Obtengo el empleado segun el SegUsuId

                var seguridadUsuario = SeguridadUsuariosAdmin.Get(seguridadUsuarioId);

                var empleadoId = EmpleadosRepository.GetByPerId((int)seguridadUsuario.Per_Id).Emp_Id;

                var listaSP = CajasDiariasDetallesRepository.GetListFormasPago(
                    fecha, forma, moneda,
                    //SeguridadUsuariosAdmin.Get(SeguridadUsuariosAdmin.GetValorToken("SegUsuId")).Personas1.Empleados.FirstOrDefault().Emp_Id,
                    empleadoId,
                    cierre);


                return listaSP.Select(per =>
                    new
                    {
                        forma = per.Forma,
                        moneda = per.Moneda,
                        importeMoneda = per.ImpMoneda.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        importe = per.Importe.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        comprobante = per.ForPunVen_Nom + " " + per.ForPunVen_Punto.ToString().PadLeft(4, '0') + "-" + per.ForPunVen_Nro.ToString().PadLeft(8, '0')
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
