using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class TarjetasRepository
    {
        public static List<Tarjetas> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Tarjetas
                            .Include("Clasificadores")
                            .Include("CuentasBancarias")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<Tarjetas> GetListTipo(bool debito)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Tarjetas
                            .Include("Clasificadores")
                            .Include("CuentasBancarias")
                                //.Include("ComprasFormasPagos")
                                //.Include("TarjetasConciliaciones")
                                //.Include("VentasFormasPagos")
                            where p.Tar_Debito == debito
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<Tarjetas> GetListActivasCobrosGastos(bool propia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Tarjetas
                            .Include("Clasificadores")
                            .Include("CuentasBancarias")
                            where p.Tar_Propia == propia
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static Tarjetas Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Tarjetas
                            .Include("Clasificadores")
                            .Include("CuentasBancarias.Clas_Banco")
                            .Include("TarjetasCuotas")
                            //.Include("TarjetasConciliaciones")
                            //.Include("TarjetasAdherentes")
                            where p.Tar_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(Tarjetas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.Tarjetas.FirstOrDefault(x => x.Tar_Id == varia.Tar_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null 
                    && ex.InnerException.InnerException != null 
                    && ex.InnerException.InnerException.Message.Contains("uniqueCheque"))
                    throw Catcher.Catchear(ex, "Ya existe uno de los número de cheque generado para la cuenta bancaria");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(Tarjetas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Tarjetas.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                //if (ex.InnerException.InnerException.Message.Contains("uniqueCheque"))
                //    throw new Exception("Ya existe uno de los número de cheque generado para la cuenta bancaria");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        //public static void Insert(Tarjetas varia, TarjetasCuotas Cuotas)
        //{
        //    try
        //    {
        //        using (var context = Utiles.ContextoLocal())
        //        {
        //            context.Tarjetas.Add(varia);
        //            context.TarjetasCuotas.Add(Cuotas);
        //            context.SaveChanges();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        if (ex.InnerException.InnerException.Message.Contains("uniqueCheque"))
        //            throw Catcher.Catchear(ex, "Ya existe uno de los número de cheque generado para la cuenta bancaria");
        //        throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
        //    }
        //}

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.Tarjetas where p.Tar_Id == id select p).FirstOrDefault();

                    context.Tarjetas.Remove(valor);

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

        public static List<Tarjetas> GetListCobrosGastos(bool propia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Tarjetas
                            .Include("Clasificadores")
                            .Include("CuentasBancarias.Clasificadores")
                            where p.Tar_Propia == propia
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        //public static List<Tarjetas> GetListActivasCobrosGastos(bool propia)
        //{
        //    try
        //    {
        //        using (var context = Utiles.ContextoLocal())
        //        {
        //            return (from p in context.Tarjetas
        //                    .Include("Clasificadores")
        //                    .Include("CuentasBancarias.Clasificadores")
        //                    where p.Tar_Propia == propia && p.Tar_Activo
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
    }
}
