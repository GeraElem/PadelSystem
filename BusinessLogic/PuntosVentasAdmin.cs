using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class PuntosVentasAdmin
    {
        public static List<PuntosVentas> GetList()
        {
            try
            {
                return PuntosVentasRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<PuntosVentas> GetListActivos()
        {
            try
            {
                return PuntosVentasRepository.GetListActivos();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson(string tipo)
        {
            try
            {
                return PuntosVentasRepository.GetList(tipo).Select(per =>
                    new
                    {
                        id = per.PtoVta_Id,
                        remito = per.PtoVta_Rem_UltNro,
                        facturaA = per.PtoVta_FactA_UltNro,
                        reciboA = per.PtoVta_ReciboA_UltNro,
                        debitoA = per.PtoVta_NotDebA_UltNro,
                        creditoA = per.PtoVta_NotCreA_UltNro,
                        facturaB = per.PtoVta_FactA_UltNro,
                        reciboB = per.PtoVta_ReciboA_UltNro,
                        debitoB = per.PtoVta_NotDebA_UltNro,
                        creditoB = per.PtoVta_NotCreA_UltNro,
                        //facturaC = per.PtoVta_FactA_UltNro,
                        //reciboC = per.PtoVta_ReciboA_UltNro,
                        //debitoC = per.PtoVta_NotDebA_UltNro,
                        //creditoC = per.PtoVta_NotCreA_UltNro,
                        tiqueFacturaB = per.PtoVta_TiqueFactB_UltNro,
                        tiqueDebitoB = per.PtoVta_TiqueNotDebB_UltNro,
                        tiqueCreditoB = per.PtoVta_TiqueNotCreB_UltNro,
                        tiqueFacturaA = per.PtoVta_TiqueFactA_UltNro,
                        tiqueDebitoA = per.PtoVta_TiqueNotDebA_UltNro,
                        tiqueCreditoA = per.PtoVta_TiqueNotCreA_UltNro,
                        reciboX = per.PtoVta_ReciboX_UltNro,
                        afip = per.PtoVta_AFIP ? "SI" : "NO",
                        impresora = per.PtoVta_ImpFis ? "SI" : "NO",
                        fechaDesde = per.PtoVta_FechaAlta.ToString("dd/MM/yyyy"),
                        fechaHasta = per.PtoVta_FechaBaja.HasValue ? per.PtoVta_FechaBaja.Value.ToString("dd/MM/yyyy") : "",
                        porDefecto = per.PtoVta_PorDefecto ? "SI" : "NO",
                        telefono = per.PtoVta_FacturaTelefono ?? "",
                        email = per.PtoVta_FacturaEmail ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<PuntosVentas> GetListById(int id)
        {
            try
            {
                return PuntosVentasRepository.GetListById(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static PuntosVentas Get(int id)
        {
            try
            {
                return PuntosVentasRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static int ObtenerUltimoNumero(string form, PuntosVentas puntoVenta)
        {
            try
            {
                return PuntosVentasRepository.ObtenerUltimoNumero(form, puntoVenta);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        //public static PuntosVentas Get(string nombre, int punto)
        //{
        //    try
        //    {
        //        return PuntosVentasRepository.Get(nombre, punto);
        //    }
        //    catch (Exception ex)
        //    {
        //          throw Catcher.Catchear(ex, "");
        //    }
        //}

        public static void InsertOrUpdate(PuntosVentas model)
        {
            try
            {

                var existe = PuntosVentasRepository.Get(model.PtoVta_Id);

                List<PuntosVentas> puntosEditar = null;
                // Si se actualizo un punto de venta con PorDefecto en True actualizo los otros puntos de venta con PorDefecto en False
                if (model.PtoVta_PorDefecto)
                {
                    puntosEditar = PuntosVentasRepository.GetList().Where(x => x.PtoVta_Id != model.PtoVta_Id).ToList();

                    foreach (var item in puntosEditar)
                    {
                        item.PtoVta_PorDefecto = false;
                    }
                }

                if (existe != null)
                {
                    PuntosVentasRepository.Update(model, puntosEditar);
                }
                else
                {
                    PuntosVentasRepository.Insert(model, puntosEditar);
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
                PuntosVentasRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void ActualizarPorDefecto(int id, bool defecto, string telefono, string email)
        {
            try
            {
                var punto = PuntosVentasRepository.Get(id);

                punto.PtoVta_PorDefecto = defecto;
                punto.PtoVta_FacturaTelefono = telefono;
                punto.PtoVta_FacturaEmail = email;

                List<PuntosVentas> puntosEditar = new List<PuntosVentas>();
                // Si se actualizo un punto de venta con PorDefecto en True actualizo los otros puntos de venta con PorDefecto en False
                if (defecto)
                {
                    puntosEditar = PuntosVentasRepository.GetList().Where(x => x.PtoVta_Id != id).ToList();

                    foreach (var item in puntosEditar)
                    {
                        item.PtoVta_PorDefecto = false;
                    }
                }

                PuntosVentasRepository.UpdatePorDefecto(punto, puntosEditar);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
