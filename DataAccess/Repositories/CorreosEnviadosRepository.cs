using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public static class CorreosEnviadosRepository
    {
        public static List<CorreosEnviados> GetList(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    if (fechaDesde != null)
                        return (from c in context.CorreosEnviados
                                where c.CorEnv_Fecha.Date >= fechaDesde && c.CorEnv_Fecha.Date <= fechaHasta
                                select c).OrderByDescending(x => x.CorEnv_Fecha).ToList();

                    return (from c in context.CorreosEnviados
                            select c).OrderByDescending(x => x.CorEnv_Fecha).ToList().Take(200).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static CorreosEnviados Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from c in context.CorreosEnviados
                            where c.CorEnv_Id == id
                            select c).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Update(CorreosEnviados cru)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.CorreosEnviados.FirstOrDefault(x => x.CorEnv_Id == cru.CorEnv_Id);

                    context.Entry(viejo).CurrentValues.SetValues(cru);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(CorreosEnviados cru)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.CorreosEnviados.Add(cru);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(List<CorreosEnviados> listaCorreosEnviados)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.CorreosEnviados.AddRange(listaCorreosEnviados);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(MyDbContext context, CorreosEnviados varia)
        {
            try
            {
                context.CorreosEnviados.Add(varia);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static List<CorreosEnviados> GetListByCliente(int idCliente)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from c in context.CorreosEnviados
                            where c.Cli_Id == idCliente
                            select c).OrderByDescending(x => x.CorEnv_Fecha).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<CorreosEnviados> GetListByProveedor(int idProveedor)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from c in context.CorreosEnviados
                            where c.Prov_Id == idProveedor
                            select c).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
    }
}
