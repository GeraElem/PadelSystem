using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class PuntosVentasRepository
    {
        public static List<PuntosVentas> GetListById(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PuntosVentas
                            where p.PtoVta_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<PuntosVentas> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PuntosVentas select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<PuntosVentas> GetList(string tipo)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    if (tipo == "IF")
                        return (from p in context.PuntosVentas where p.PtoVta_ImpFis select p).ToList();

                    return (from p in context.PuntosVentas where !p.PtoVta_ImpFis select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<PuntosVentas> GetListActivos()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PuntosVentas
                            where p.PtoVta_FechaBaja == null
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static PuntosVentas Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PuntosVentas
                            where p.PtoVta_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Update(PuntosVentas varia, List<PuntosVentas> puntosVentas)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    var viejo = context.PuntosVentas.FirstOrDefault(x => x.PtoVta_Id == varia.PtoVta_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    if (puntosVentas != null)
                        foreach (var item in puntosVentas)
                        {
                            var viejoVentas = context.PuntosVentas.FirstOrDefault(x => x.PtoVta_Id == item.PtoVta_Id);

                            context.Entry(viejoVentas).CurrentValues.SetValues(item);
                        }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void UpdatePorDefecto(PuntosVentas varia, List<PuntosVentas> puntosVentas)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.PuntosVentas.FirstOrDefault(x => x.PtoVta_Id == varia.PtoVta_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    foreach (var item in puntosVentas)
                    {
                        var viejoVentas = context.PuntosVentas.FirstOrDefault(x => x.PtoVta_Id == item.PtoVta_Id);

                        context.Entry(viejoVentas).CurrentValues.SetValues(item);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(PuntosVentas varia, List<PuntosVentas> puntosVentas)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.PuntosVentas.Add(varia);

                    if (puntosVentas != null)
                        foreach (var item in puntosVentas)
                        {
                            var viejoVentas = context.PuntosVentas.FirstOrDefault(x => x.PtoVta_Id == item.PtoVta_Id);

                            context.Entry(viejoVentas).CurrentValues.SetValues(item);
                        }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.PuntosVentas where p.PtoVta_Id == id select p).FirstOrDefault();

                    context.PuntosVentas.Remove(valor);

                    context.SaveChanges();

                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static int SetearUltimoNumero(string form, PuntosVentas puntoVenta, int ultimoNumero)
        {
            try
            {
                switch (form)
                {
                    case "REMITO":
                        puntoVenta.PtoVta_Rem_UltNro = ultimoNumero;
                        break;
                    case "FACTURA A":
                        puntoVenta.PtoVta_FactA_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE DÉBITO A":
                        puntoVenta.PtoVta_NotDebA_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE CRÉDITO A":
                        puntoVenta.PtoVta_NotCreA_UltNro = ultimoNumero;
                        break;
                    case "RECIBO A":
                        puntoVenta.PtoVta_ReciboA_UltNro = ultimoNumero;
                        break;
                    case "FACTURA B":
                        puntoVenta.PtoVta_FactB_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE DÉBITO B":
                        puntoVenta.PtoVta_NotDebB_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE CRÉDITO B":
                        puntoVenta.PtoVta_NotCreB_UltNro = ultimoNumero;
                        break;
                    case "RECIBO B":
                        puntoVenta.PtoVta_ReciboB_UltNro = ultimoNumero;
                        break;
                    case "FACTURA C":
                        puntoVenta.PtoVta_FactC_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE DÉBITO C":
                        puntoVenta.PtoVta_NotDebC_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE CRÉDITO C":
                        puntoVenta.PtoVta_NotCreC_UltNro = ultimoNumero;
                        break;
                    case "RECIBO C":
                        puntoVenta.PtoVta_ReciboC_UltNro = ultimoNumero;
                        break;
                    case "TIQUE FACTURA A":
                        puntoVenta.PtoVta_TiqueFactA_UltNro = ultimoNumero;
                        break;
                    case "TIQUE NOTA DE DÉBITO A":
                        puntoVenta.PtoVta_TiqueNotDebA_UltNro = ultimoNumero;
                        break;
                    case "TIQUE NOTA DE CRÉDITO A":
                        puntoVenta.PtoVta_TiqueNotCreA_UltNro = ultimoNumero;
                        break;
                    case "TIQUE FACTURA B":
                        puntoVenta.PtoVta_TiqueFactB_UltNro = ultimoNumero;
                        break;
                    case "TIQUE NOTA DE DÉBITO B":
                        puntoVenta.PtoVta_TiqueNotDebB_UltNro = ultimoNumero;
                        break;
                    case "TIQUE NOTA DE CRÉDITO B":
                        puntoVenta.PtoVta_TiqueNotCreB_UltNro = ultimoNumero;
                        break;
                    case "RECIBO X":
                        puntoVenta.PtoVta_ReciboX_UltNro = ultimoNumero;
                        break;
                    case "FACTURA M":
                        puntoVenta.PtoVta_FactM_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE DÉBITO M":
                        puntoVenta.PtoVta_NotDebM_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE CRÉDITO M":
                        puntoVenta.PtoVta_NotCreM_UltNro = ultimoNumero;
                        break;
                    case "RECIBO M":
                        puntoVenta.PtoVta_ReciboM_UltNro = ultimoNumero;
                        break;
                }
                return ultimoNumero;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static int ObtenerUltimoNumero(string form, PuntosVentas puntoVenta)
        {
            try
            {
                var ultimoNumero = 0;
                switch (form)
                {
                    case "REMITO":
                        ultimoNumero = puntoVenta.PtoVta_Rem_UltNro;
                        break;
                    case "FACTURA A":
                        ultimoNumero = puntoVenta.PtoVta_FactA_UltNro;
                        break;
                    case "NOTA DE DÉBITO A":
                        ultimoNumero = puntoVenta.PtoVta_NotDebA_UltNro;
                        break;
                    case "NOTA DE CRÉDITO A":
                        ultimoNumero = puntoVenta.PtoVta_NotCreA_UltNro;
                        break;
                    case "RECIBO A":
                        ultimoNumero = puntoVenta.PtoVta_ReciboA_UltNro;
                        break;
                    case "FACTURA B":
                        ultimoNumero = puntoVenta.PtoVta_FactB_UltNro;
                        break;
                    case "NOTA DE DÉBITO B":
                        ultimoNumero = puntoVenta.PtoVta_NotDebB_UltNro;
                        break;
                    case "NOTA DE CRÉDITO B":
                        ultimoNumero = puntoVenta.PtoVta_NotCreB_UltNro;
                        break;
                    case "RECIBO B":
                        ultimoNumero = puntoVenta.PtoVta_ReciboB_UltNro;
                        break;
                    case "FACTURA C":
                        ultimoNumero = puntoVenta.PtoVta_FactC_UltNro;
                        break;
                    case "NOTA DE DÉBITO C":
                        ultimoNumero = puntoVenta.PtoVta_NotDebC_UltNro;
                        break;
                    case "NOTA DE CRÉDITO C":
                        ultimoNumero = puntoVenta.PtoVta_NotCreC_UltNro;
                        break;
                    case "RECIBO C":
                        ultimoNumero = puntoVenta.PtoVta_ReciboC_UltNro;
                        break;
                    case "TIQUE FACTURA A":
                        ultimoNumero = puntoVenta.PtoVta_TiqueFactA_UltNro;
                        break;
                    case "TIQUE NOTA DE DÉBITO A":
                        ultimoNumero = puntoVenta.PtoVta_TiqueNotDebA_UltNro;
                        break;
                    case "TIQUE NOTA DE CRÉDITO A":
                        ultimoNumero = puntoVenta.PtoVta_TiqueNotCreA_UltNro;
                        break;
                    case "TIQUE FACTURA B":
                        ultimoNumero = puntoVenta.PtoVta_TiqueFactB_UltNro;
                        break;
                    case "TIQUE NOTA DE DÉBITO B":
                        ultimoNumero = puntoVenta.PtoVta_TiqueNotDebB_UltNro;
                        break;
                    case "TIQUE NOTA DE CRÉDITO B":
                        ultimoNumero = puntoVenta.PtoVta_TiqueNotCreB_UltNro;
                        break;
                    case "RECIBO X":
                        ultimoNumero = puntoVenta.PtoVta_ReciboX_UltNro;
                        break;
                    case "FACTURA M":
                        ultimoNumero = puntoVenta.PtoVta_FactM_UltNro;
                        break;
                    case "NOTA DE DÉBITO M":
                        ultimoNumero = puntoVenta.PtoVta_NotDebM_UltNro;
                        break;
                    case "NOTA DE CRÉDITO M":
                        ultimoNumero = puntoVenta.PtoVta_NotCreM_UltNro;
                        break;
                    case "RECIBO M":
                        ultimoNumero = puntoVenta.PtoVta_ReciboM_UltNro;
                        break;
                }
                return ultimoNumero;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static string ObtenerLetraComprobante(int condicionIva)
        {
            try
            {
                // 1: Responsable Inscripto
                if (condicionIva == 1 || condicionIva == 6 || condicionIva == 13 || condicionIva == 16)
                    return " A";

                return " B";
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "ObtenerLetraComprobante: Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static int SetearUltimoNumero(string form, PuntosVentas puntoVenta, int ultimoNumero, MyDbContext context)
        {
            try
            {
                switch (form)
                {
                    case "REMITO":
                        puntoVenta.PtoVta_Rem_UltNro = ultimoNumero;
                        break;
                    case "FACTURA A":
                        puntoVenta.PtoVta_FactA_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE DÉBITO A":
                        puntoVenta.PtoVta_NotDebA_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE CRÉDITO A":
                        puntoVenta.PtoVta_NotCreA_UltNro = ultimoNumero;
                        break;
                    case "RECIBO A":
                        puntoVenta.PtoVta_ReciboA_UltNro = ultimoNumero;
                        break;
                    case "FACTURA B":
                        puntoVenta.PtoVta_FactB_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE DÉBITO B":
                        puntoVenta.PtoVta_NotDebB_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE CRÉDITO B":
                        puntoVenta.PtoVta_NotCreB_UltNro = ultimoNumero;
                        break;
                    case "RECIBO B":
                        puntoVenta.PtoVta_ReciboB_UltNro = ultimoNumero;
                        break;
                    case "FACTURA C":
                        puntoVenta.PtoVta_FactC_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE DÉBITO C":
                        puntoVenta.PtoVta_NotDebC_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE CRÉDITO C":
                        puntoVenta.PtoVta_NotCreC_UltNro = ultimoNumero;
                        break;
                    case "RECIBO C":
                        puntoVenta.PtoVta_ReciboC_UltNro = ultimoNumero;
                        break;
                    case "TIQUE FACTURA A":
                        puntoVenta.PtoVta_TiqueFactA_UltNro = ultimoNumero;
                        break;
                    case "TIQUE NOTA DE DÉBITO A":
                        puntoVenta.PtoVta_TiqueNotDebA_UltNro = ultimoNumero;
                        break;
                    case "TIQUE NOTA DE CRÉDITO A":
                        puntoVenta.PtoVta_TiqueNotCreA_UltNro = ultimoNumero;
                        break;
                    case "TIQUE FACTURA B":
                        puntoVenta.PtoVta_TiqueFactB_UltNro = ultimoNumero;
                        break;
                    case "TIQUE NOTA DE DÉBITO B":
                        puntoVenta.PtoVta_TiqueNotDebB_UltNro = ultimoNumero;
                        break;
                    case "TIQUE NOTA DE CRÉDITO B":
                        puntoVenta.PtoVta_TiqueNotCreB_UltNro = ultimoNumero;
                        break;
                    case "RECIBO X":
                        puntoVenta.PtoVta_ReciboX_UltNro = ultimoNumero;
                        break;
                    case "FACTURA M":
                        puntoVenta.PtoVta_FactM_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE DÉBITO M":
                        puntoVenta.PtoVta_NotDebM_UltNro = ultimoNumero;
                        break;
                    case "NOTA DE CRÉDITO M":
                        puntoVenta.PtoVta_NotCreM_UltNro = ultimoNumero;
                        break;
                    case "RECIBO M":
                        puntoVenta.PtoVta_ReciboM_UltNro = ultimoNumero;
                        break;
                }
                return ultimoNumero;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
    }
}
