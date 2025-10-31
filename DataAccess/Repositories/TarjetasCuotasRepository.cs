using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class TarjetasCuotasRepository
    {
        public static List<TarjetasCuotas> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.TarjetasCuotas

                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<TarjetasCuotas> GetListByTarjId(int id, bool activo)
        {
            try
            {
                if (activo)
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.TarjetasCuotas.Include("VentasFormasPagos")
                                where ((p.Tar_Id == id) && (p.TarCuo_Activo))
                                select p).OrderBy(x => x.TarCuo_Cant).ToList();
                    }
                }
                else
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.TarjetasCuotas.Include("VentasFormasPagos")
                                where ((p.Tar_Id == id) && (p.TarCuo_Activo == false))
                                select p).OrderBy(x => x.TarCuo_Cant).ToList();
                    }
                }

            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
        public static TarjetasCuotas Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.TarjetasCuotas

                            where p.TarCuo_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(TarjetasCuotas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.TarjetasCuotas.FirstOrDefault(x => x.TarCuo_Id == varia.TarCuo_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueCheque"))
                    throw new Exception("Ya existe uno de los número de cheque generado para la cuenta bancaria");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(TarjetasCuotas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.TarjetasCuotas.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueCheque"))
                    throw new Exception("Ya existe uno de los número de cheque generado para la cuenta bancaria");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }



        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.TarjetasCuotas where p.TarCuo_Id == id select p).FirstOrDefault();

                    context.TarjetasCuotas.Remove(valor);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    if (ex.InnerException.InnerException != null)
                    {
                        if (ex.InnerException.InnerException.Message.Contains("REFERENCE") &&
                            ex.InnerException.InnerException.Message.Contains("DELETE"))
                            throw new Exception(
                                "No puede eliminar el lugar ya que tiene relación con otros registros.");
                    }
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
