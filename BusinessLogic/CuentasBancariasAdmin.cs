using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using DataAccess;

namespace BusinessLogic
{
    public static class CuentasBancariasAdmin
    {
        public static List<CuentasBancarias> GetList()
        {
            try
            {
                return CuentasBancariasRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static List<CuentasBancarias> GetListActivas()
        {
            try
            {
                return CuentasBancariasRepository.GetListActivas();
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
                return CuentasBancariasRepository.GetList().Select(per =>
                    new
                    {
                        id = per.CueBan_Id,
                        bancoId = per.Clas_Banco_Id,
                        banco = per.Clas_Banco_Id != null ? per.Clas_Banco.Clas_Desc : "",
                        tipoCuenta = per.Clas_TipoCuenta.Clas_Desc,
                        tipoCuentaId = per.Clas_TipoCuenta_Id,
                        tipoMoneda = per.Clas_TipoMoneda.Clas_Desc,
                        tipoMonedaId = per.Clas_TipoMoneda_Id,
                        nombre = per.CueBan_Den,
                        cbu = per.CueBan_CBU,
                        alias = per.CueBan_Alias,
                        chequera = per.CueBan_Cheq ? "SI" : "NO",
                        fechaDesde = per.CueBan_FecDes.ToString("dd/MM/yyyy"),
                        fechaHasta = per.CueBan_FecHas.HasValue ? per.CueBan_FecHas.Value.ToString("dd/MM/yyyy") : "",
                        porDefecto = per.CueBan_PorDefecto ? "SI" : "NO",
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static CuentasBancarias Get(int id)
        {
            try
            {
                return CuentasBancariasRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static CuentasBancarias GetPorDefecto(int monedaId)
        {
            try
            {
                return CuentasBancariasRepository.GetPorDefecto(monedaId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(CuentasBancarias model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.CueBan_Id > 0)
                {
                    CuentasBancariasRepository.Update(model);
                }
                else
                {
                    CuentasBancariasRepository.Insert(model);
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
                CuentasBancariasRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        //public static object GetListDesagregadosJson(int id)
        //{
        //    try
        //    {
        //        return CuentasBancariasRepository.GetListDesagregados(id).Select(per =>
        //            new
        //            {
        //                id = per.CueBan_Id,
        //                bancoId = per.Clas_Banco_Id,
        //                banco = per.Clasificadores.Clas_Desc,
        //                nombre = per.CueBan_Den,
        //                cuenta = "",
        //                numero = ""
        //            }).ToList();
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}

        public static object GetListDesplegableJson(int tipoMonedaId)
        {
            try
            {
                return CuentasBancariasRepository.GetListByTipoMoneda(tipoMonedaId).Select(per =>
                    new
                    {
                        id = per.CueBan_Id,
                        text = per.CueBan_Den,
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<CuentasBancarias> GetListByMoneda(int monedaId)
        {
            try
            {
                return CuentasBancariasRepository.GetListByMoneda(monedaId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetCuentasBancariasDistintasByMoneda(int cueBanId, int tipoMonedaId)
        {
            try
            {
                return CuentasBancariasRepository.GetCuentasBancariasDistintasByMoneda(cueBanId, tipoMonedaId).Select(per =>
                    new
                    {
                        id = per.CueBan_Id,
                        text = per.CueBan_Den,
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
