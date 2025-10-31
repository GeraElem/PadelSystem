using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class TarjetasAdmin
    {
        public static List<Tarjetas> GetList()
        {
            try
            {
                return TarjetasRepository.GetList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Tarjetas> GetListTipo(bool debito)
        {
            try
            {
                List<Tarjetas> tarjetas = TarjetasRepository.GetListTipo(debito);
                return tarjetas;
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
                return TarjetasRepository.GetList().Select(per =>
                    new
                    {
                        id = per.Tar_Id,
                        detalle = per.Tar_Detalle ?? "",
                        tarjetaId = per.Clas_Tarjeta_Id,
                        tarjeta = per.Clasificadores.Clas_Desc,
                        propia = per.Tar_Propia ? "SI" : "NO",
                        tipo = per.Tar_Debito ? "DÉBITO" : "CRÉDITO",
                        numero = per.Tar_Num.HasValue ? per.Tar_Num.ToString() : "",
                        cuentaBancariaId = per.CueBan_Id,
                        cuentaBancaria = per.CuentasBancarias.CueBan_Den,
                        fechaDesde = per.Tar_FechaDesde.ToString("dd/MM/yyyy"),
                        fechaHasta = per.Tar_FechaHasta.HasValue ? per.Tar_FechaHasta.Value.ToString("dd/MM/yyyy") : "",
                        fechaVencimiento = per.Tar_FechaVenc.HasValue ? per.Tar_FechaVenc.Value.ToString("dd/MM/yyyy") : "",
                        //tieneCobro = per.VentasFormasPagos.Count > 0,
                        //activo = per.Tar_Activo ? "SI" : "NO",
                        //tienePago = per.ComprasFormasPagos.Count > 0
                        observaciones = per.Tar_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static Tarjetas Get(int id)
        {
            try
            {
                return TarjetasRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Tarjetas> GetListCobrosGastos(bool propia)
        {
            try
            {
                return TarjetasRepository.GetListActivasCobrosGastos(propia);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Tarjetas model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.Tar_Id > 0)
                {
                    TarjetasRepository.Update(model);
                }
                else
                {
                    //var tarCuo = new TarjetasCuotas();
                    //tarCuo.AudFecha = DateTime.Now;
                    //tarCuo.AudUser = SeguridadUsuariosAdmin.GetValorToken("SegUsuId");
                    //tarCuo.TarCuo_Cant = 1;
                    //tarCuo.TarCuo_Interes = 0;
                    //tarCuo.Tar_Id = model.Tar_Id;
                    TarjetasRepository.Insert(model/*, tarCuo*/);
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
                TarjetasRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
