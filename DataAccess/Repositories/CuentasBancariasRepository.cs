using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class CuentasBancariasRepository
    {
        public static List<CuentasBancarias> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancarias
                            .Include("Clas_Banco")
                            .Include("Clas_TipoCuenta")
                            .Include("Clas_TipoMoneda")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<CuentasBancarias> GetListActivas()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancarias
                            .Include("Clas_Banco")
                            .Include("Clas_TipoCuenta")
                            .Include("Clas_TipoMoneda")
                            where p.CueBan_FecHas == null | p.CueBan_FecHas > DateTime.Now
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<CuentasBancarias> GetListByTipoMoneda(int tipoMonedaId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancarias
                            where p.Clas_TipoMoneda_Id == tipoMonedaId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static CuentasBancarias Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancarias
                            .Include("Clas_Banco")
                            .Include("Clas_TipoCuenta")
                            .Include("Clas_TipoMoneda")
                            .Include("ChequesEmitidos")
                            .Include("CuentasBancariasMovimientos")
                            where p.CueBan_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static CuentasBancarias GetPorDefecto(int monedaId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancarias
                            .Include("Clas_Banco")
                            .Include("Clas_TipoCuenta")
                            .Include("Clas_TipoMoneda")
                            where ((p.Clas_TipoMoneda_Id == monedaId) & (p.CueBan_PorDefecto))
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(CuentasBancarias varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.CuentasBancarias.FirstOrDefault(x => x.CueBan_Id == varia.CueBan_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                //if (ex.InnerException.InnerException.Message.Contains("uniqueCuentaBancariaCBU"))
                //    throw new Exception("Ese número de CBU ya se encuentra cargado en otro registro.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(CuentasBancarias varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.CuentasBancarias.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                //if (ex.InnerException.InnerException.Message.Contains("uniqueCuentaBancariaCBU"))
                //    throw new Exception("Ese número de CBU ya se encuentra cargado en otro registro.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.CuentasBancarias where p.CueBan_Id == id select p).FirstOrDefault();

                    //var cheques = (from p in context.ChequesEmitidos where p.CueBan_Id == id select p).ToList();

                    //context.ChequesEmitidos.RemoveRange(cheques);

                    context.CuentasBancarias.Remove(valor);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                //if (ex.InnerException != null)
                //{
                //    if (ex.InnerException.InnerException != null)
                //    {
                //        if (ex.InnerException.InnerException.Message.Contains("REFERENCE") &&
                //            ex.InnerException.InnerException.Message.Contains("DELETE"))
                //            throw new Exception(
                //                "No puede eliminar el lugar ya que tiene relación con otros registros.");
                //    }
                //    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                //}
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        //public static List<CuentasBancarias> GetListDesagregados(int id)
        //{
        //    try
        //    {
        //        using (var context = Utiles.ContextoLocal())
        //        {
        //            return (from p in context.CuentasBancarias.Include("Clasificadores")
        //                    .Include("PlandeCuentas")
        //                    where !p.CueBan_FecHas.HasValue && p.PlandeCuentas.Count(i => i.PC_Padre == id) == 0
        //                    select p).ToList();
        //        }
        //    }
        //    catch (DbEntityValidationException ex)
        //    {
        //        throw new Exception(ErrorHelper.dbError(ex));
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Hubo un problema, no se pudo obtener la información.");
        //    }
        //}

        public static List<CuentasBancarias> GetListByMoneda(int monedaId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancarias
                            .Include("Clas_Banco")
                            .Include("Clas_TipoCuenta")
                            .Include("Clas_TipoMoneda")
                            where p.Clas_TipoMoneda_Id == monedaId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<CuentasBancarias> GetCuentasBancariasDistintasByMoneda(int cueBanId, int tipoMonedaId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.CuentasBancarias
                            where p.Clas_TipoMoneda_Id == tipoMonedaId
                            && p.CueBan_Id != cueBanId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
    }
}
