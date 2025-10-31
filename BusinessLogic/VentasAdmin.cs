using DataAccess;
using DataAccess.Repositories;
using DataAccess.Repositories.DataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class VentasAdmin
    {
        public static object GetListJson(DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                return VentasRepository.GetList(fechaDesde, fechaHasta).Select(per =>
                    new
                    {
                        id = per.Ven_Id,
                        cliente = per.Clientes != null ? per.Clientes.Personas.NombreCompleto : "",
                        fecha = per.Ven_Fec.ToString("dd/MM/yyyy"),
                        comprobante = per.ReciboCompleto,
                        importe = per.Ven_Total.ToString("N2", CultureInfo.CreateSpecificCulture("en-US"))
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByClienteJson(int clidId)
        {
            try
            {
                var monedaPesos = ClasificadoresRepository.Get("PES", "Monedas Tipos").Clas_Id;

                return VentasRepository.GetListByCliente(clidId).Select(per =>
                    new
                    {
                        id = per.Ven_Id,
                        fecha = per.Ven_Fec.ToString("dd/MM/yyyy"),
                        comprobante = per.ReciboCompleto,
                        importe = per.Ven_Total.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        pagado = per.VentasFormasPagos.Sum(x => x.Clas_MonedasTipos.Clas_Desc == "PESOS" ? x.VenForPag_Imp : x.VenForPag_ImporteRecibido).ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        saldo = ((per.Clas_Moneda_Id == null || per.Clasificadores.Clas_Desc == "PESOS") ?
                            (
                                per.ForPunVen_Nom.Contains("CRÉDITO")
                                    ? per.Ven_Total - per.VentasFormasPagos.Sum(x => x.VenForPag_Imp) * -1
                                    : per.Ven_Total - per.VentasFormasPagos.Sum(x => x.VenForPag_Imp)
                            )
                            : (
                                per.ForPunVen_Nom.Contains("CRÉDITO")
                                    //Ven_TotalPesos
                                    ? per.Ven_Total - per.VentasFormasPagos.Sum(x => x.Clas_MonedasTipos.Clas_Desc == "PESOS" ? x.VenForPag_Imp : x.VenForPag_ImporteRecibido) * -1
                                    : per.Ven_Total - per.VentasFormasPagos.Sum(x => x.Clas_MonedasTipos.Clas_Desc == "PESOS" ? x.VenForPag_Imp : x.VenForPag_ImporteRecibido)
                            )).ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        fechaPago = per.VentasFormasPagos.Count > 0 ? per.VentasFormasPagos.Max(m => m.VenForPag_Fec).ToString("dd/MM/yyyy") : "",
                        moneda = per.Clas_Moneda_Id == null || per.Clas_Moneda_Id == monedaPesos ? "PESOS" : per.Clasificadores.Clas_Desc,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Ventas Get(int id)
        {
            try
            {
                return VentasRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Ventas GetPersonalizado(int id, string[] joins)
        {
            try
            {
                return VentasRepository.GetPersonalizado(id, joins);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetNotasCreditoCompensarJson(int id)
        {
            try
            {
                return VentasRepository.GetNotasCreditoCompensar(id).Select(per =>
                    new
                    {
                        id = per.Ven_Id,
                        text = per.Ven_Fec.ToString("dd/MM/yyyy") + " - " + per.ReciboCompleto + " - Importe: " + per.Ven_Total + " - Saldo: " + per.SaldoTotal,
                        nc = per.ReciboCompleto,
                        importe = per.Ven_Total.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        saldo = per.SaldoTotal.ToString("N", CultureInfo.CreateSpecificCulture("en-US"))
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Ventas InsertOrUpdateFacturaManual(Ventas model, List<VentasDetalles> detalles, List<VentasFormasPagos> pagos)
        {
            try
            {

                model.AudFecha = DateTime.Now;
                model.Emp_VendVenta_Id = model.Emp_VendVenta_Id == 0 ? 1 : model.Emp_VendVenta_Id;
                model.Ven_Fec = model.Ven_Fec.AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute).AddSeconds(DateTime.Now.Second);

                Ventas variaVenta = new Ventas();
                //SUMO TODOS LOS TOTALES PARA LA CABECERA
                model.Ven_Total = detalles.Sum(x => x.VenDet_PrecioVenta);
                model.Ven_TotalPesos = Math.Round(model.Ven_Total * model.Ven_Cotizacion, 2);
                model.Ven_Exento = model.Ven_Total;
                // Asigno la letra comprobante a la factura segun el cliente
                if (model.Cli_Id != null)
                {
                    var cliente = ClientesRepository.Get((int)model.Cli_Id);
                    //var formulario = PuntosVentasAdmin.Get(model.ForPunVen_Nro);

                    //if (cliente.AFIP_CondicionIVA_Id == null)
                    //    throw new Exception("Para poder facturar debe cargar la Condición de IVA al cliente.");

                    //model.ForPunVen_Nom += PuntosVentasRepository.ObtenerLetraComprobante((int)cliente.AFIP_CondicionIVA_Id);
                    //model.Ven_Documento = Convert.ToInt64(cliente.Personas.Per_Cuil_Cod +
                    //                      cliente.Personas.Per_Cuil_Doc.Value.ToString("00000000") +
                    //                      cliente.Personas.Per_Cuil_Con);
                    model.Ven_Domicilio = cliente.Personas.Per_Domicilio;
                    model.AFIP_TipDoc_Id = 80;
                    //model.Clas_CondicionIVA_Id = cliente.Clas_CondIVA_Id;
                    model.AFIP_CondicionIVA_Id = cliente.AFIP_CondicionIVA_Id;
                }

                if (model.Ven_Id > 0)
                {
                    VentasRepository.Update(model, detalles, pagos);
                }
                else
                {
                    VentasRepository.InsertFacturaManual(model, detalles);
                }

                return variaVenta;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void UpdateVentasArchivos(Ventas varia)
        {
            try
            {
                VentasRepository.Update(varia);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
