using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class ChequesEmitidosRepository
    {
        public static List<ChequesEmitidos> GetList(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ChequesEmitidos
                            .Include("Clasificadores")
                            .Include("Personas")
                            where p.CueBan_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static ChequesEmitidos Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ChequesEmitidos
                            where p.CheqEmi_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(ChequesEmitidos varia, CuentasBancariasMovimientos movimiento)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    //actualizo el cheque
                    var viejo = context.ChequesEmitidos.FirstOrDefault(x => x.CheqEmi_Id == varia.CheqEmi_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    //actualizo o creo el movimiento en la cuenta
                    if (movimiento.CueBanMov_Id > 0)
                    {
                        var viejoMov = context.CuentasBancariasMovimientos.FirstOrDefault(x => x.CueBanMov_Id == movimiento.CueBanMov_Id);

                        context.Entry(viejoMov).CurrentValues.SetValues(movimiento);
                    }
                    else
                    {
                        context.CuentasBancariasMovimientos.Add(movimiento);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniqueCheque"))
                    throw new Exception("Ya existe uno de los número de cheque generado para la cuenta bancaria");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(int cueBanId, int inicio, int cantidad, bool diferido, int audUser)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var audFecha = DateTime.Now;
                    var clasEstado = ClasificadoresRepository.Get("DIS", "Cheques - Estados").Clas_Id;
                    for (int i = 0; i < cantidad; i++)
                    {
                        var cheque = new ChequesEmitidos
                        {
                            CueBan_Id = cueBanId,
                            CheqEmi_Nro = inicio,
                            CheqEmi_Imp = 0,
                            CheqEmi_Dif = diferido,
                            Clas_Estado_Id = clasEstado,
                            AudFecha = audFecha,
                            AudUser = audUser
                        };

                        context.ChequesEmitidos.Add(cheque);
                        inicio++;
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniqueCheque"))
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
                    var valor = (from p in context.ChequesEmitidos where p.CheqEmi_Id == id select p).FirstOrDefault();

                    context.ChequesEmitidos.Remove(valor);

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
        public static int GetUltimoCreado(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var algo = (from p in context.ChequesEmitidos
                                where p.CueBan_Id == id
                                select p).OrderByDescending(x => x.CheqEmi_Nro).FirstOrDefault();

                    return algo != null ? algo.CheqEmi_Nro + 1 : 1;
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Anular(ChequesEmitidos varia, CuentasBancariasMovimientos movimiento)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    //actualizo el cheque
                    var viejo = context.ChequesEmitidos.FirstOrDefault(x => x.CheqEmi_Id == varia.CheqEmi_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    //elimino el movimiento en la cuenta
                    if (movimiento != null)
                        context.CuentasBancariasMovimientos.Remove(movimiento);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniqueCheque"))
                    throw new Exception("Ya existe uno de los número de cheque generado para la cuenta bancaria");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static List<ChequesEmitidos> GetListDisponiblePendiente(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ChequesEmitidos.Include("Clasificadores").Include("ComprasFormasPagos")
                                //where p.CueBan_Id == id && (p.Clasificadores.Clas_Desc == "DISPONIBLE" || (p.Clasificadores.Clas_Desc == "PENDIENTE" && p.ComprasFormasPagos.Sum(x=>x.ComForPag_Imp) < p.CheqEmi_Imp))
                            where p.CueBan_Id == id && p.Clasificadores.Clas_Desc != "ANULADO"
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<ChequesEmitidos> GetListPendiente(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ChequesEmitidos.Include("Clasificadores").Include("ComprasFormasPagos")
                                //where p.CueBan_Id == id && (p.Clasificadores.Clas_Desc == "DISPONIBLE" || (p.Clasificadores.Clas_Desc == "PENDIENTE" && p.ComprasFormasPagos.Sum(x=>x.ComForPag_Imp) < p.CheqEmi_Imp))
                            where p.CueBan_Id == id
                                  && p.Clasificadores.Clas_Desc == "PENDIENTE"
                            select p).OrderBy(x => x.CheqEmi_Nro).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
    }
}
