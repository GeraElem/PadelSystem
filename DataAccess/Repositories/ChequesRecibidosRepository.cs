using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class ChequesRecibidosRepository
    {
        public static List<ChequesRecibidos> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ChequesRecibidos
                            .Include("Clas_Banco")
                            .Include("Clas_Estado")
                            .Include("Personas")
                            .Include("VentasFormasPagos")
                            select p).OrderByDescending(x => x.CheqRec_FechaEmi).ThenByDescending(x => x.CheqRec_FechaPago).ThenByDescending(x => x.CheqRec_FechaCanc).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<ChequesRecibidos> GetListPendientes(decimal montoTope)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ChequesRecibidos
                            .Include("Clas_Banco")
                            .Include("Clas_Estado")
                            .Include("CuentasBancariasMovimientos")
                            .Include("Personas")
                            .Include("VentasFormasPagos")
                            where p.Clas_Estado.Clas_Abrev == "PEN" && p.CheqRec_Imp <= montoTope
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<ChequesRecibidos> GetListParaCobrar()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var fechaHoy = DateTime.Now.Date;
                    return (from p in context.ChequesRecibidos
                            .Include("Clas_Banco")
                            .Include("Clas_Estado")
                            .Include("CuentasBancariasMovimientos")
                            .Include("Personas")
                            .Include("VentasFormasPagos")
                            where p.Clas_Estado.Clas_Abrev == "PEN"
                                  && p.CheqRec_FechaPago <= fechaHoy
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<ChequesRecibidos> GetListDisponiblePendiente(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ChequesRecibidos
                            .Include("Clas_Banco")
                            .Include("Clas_Estado")
                            .Include("CuentasBancariasMovimientos")
                            .Include("VentasFormasPagos")
                            where p.Clas_Estado.Clas_Desc != "ANULADO" && p.CuentasBancariasMovimientos.Any() == false && p.VentasFormasPagos.Sum(x => x.VenForPag_Imp) != p.CheqRec_Imp
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static ChequesRecibidos Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ChequesRecibidos
                            where p.CheqRec_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<ChequesRecibidos> GetListByPersona(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ChequesRecibidos
                            where p.Per_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(ChequesRecibidos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.ChequesRecibidos.FirstOrDefault(x => x.CheqRec_Id == varia.CheqRec_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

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

        public static void Insert(ChequesRecibidos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.ChequesRecibidos.Add(varia);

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
                    var valor = (from p in context.ChequesRecibidos where p.CheqRec_Id == id select p).FirstOrDefault();

                    context.ChequesRecibidos.Remove(valor);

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

        public static void Cancelar(ChequesRecibidos varia, CuentasBancariasMovimientos movimientoBancario, BilletesMovimientos movimientoMonedero)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    //actualizo el cheque
                    var viejo = context.ChequesRecibidos.FirstOrDefault(x => x.CheqRec_Id == varia.CheqRec_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    if (movimientoBancario != null)
                    {
                        //creo el movimiento en la cuenta
                        context.CuentasBancariasMovimientos.Add(movimientoBancario);
                    }
                    else if (movimientoMonedero != null)
                    {
                        context.BilletesMovimientos.Add(movimientoMonedero);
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

        
    }
}
