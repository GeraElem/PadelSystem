using DataAccess.Repositories;
using FacturaElectronicaProd.ConsumirWSFE.ClasesRequest;
using FacturaElectronicaProd.ConsumirWSFE;
using FacturaElectronicaProd;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public static class FacturaElectronica
    {
        public static string CrearFacturaArmada(string nombreComprobante, PuntosVentas formulario, Ventas ventaFactura, List<VentasDetalles> ventaFacturaDetalles, MyDbContext context)
        {
            try
            {
                if (ventaFactura.Ven_Total <= 0)
                {
                    throw new Exception("La facturación debe ser mayor a 0");
                }
                //FacturaElectronicaProd.
                var mensajeObservaciones = "";
                var mensajeEventosUA = "";
                //var cliente = ReservasRepository.Get((int)ventaFactura.Res_Id);

                var afipForm = AFIP_FormulariosCodigosRepository.Get(nombreComprobante);

                //ver ultimo cbte autorizado
                //PUNTO VTA DEL FORMULARIO / Comprobante Tipo = AFIP_Nro
                var cbteAut = new UltimoCbteAutorizado().obtenerUltimoCbtAut(formulario.PtoVta_Id, afipForm.AFIP_FormCod_Cod);

                //reviso si dio error
                var mensajeError = "";
                if (cbteAut.errores != null)
                    mensajeError = cbteAut.errores.Aggregate(mensajeError, (current, error) => current + (error.code + " - " + error.msg + ". "));

                //reviso si dio eventos
                var mensajeEventos = "";
                if (cbteAut.eventos != null)
                    mensajeEventos = cbteAut.eventos.Aggregate(mensajeEventos, (current, error) => current + (error.code + " - " + error.msg + ". "));

                if (mensajeError != "")
                {
                    throw new Exception((mensajeError != "" ? "Errores WS: " + mensajeError : "") +
                                        " // " +
                                        (mensajeEventos != "" ? "Eventos WS: " + mensajeEventos : ""));
                }

                //LLENO OBJETO PARA WEBSERVICE AFIP
                //ejemplo para cabecera
                var cabReq = new CabRequest { cantReg = 1, ptoVta = cbteAut.ptoVta, cbteTipo = cbteAut.cbteTipo };

                //ejemplo para detalle
                var detReq = new DetRequest { concepto = 1 };
                if (ventaFactura.Ven_Documento != null)
                {
                    //if (cliente.Personas.Per_Cuil_Con > 0 && cliente.Personas.Per_Cuil_Cod != null && nombreComprobante == "FACTURA A")
                    //{
                    //    detReq.docTipo = 80; //80 = CUIT / 96 0= DNI
                    //    detReq.docNro = Convert.ToInt64(String.Concat(cliente.Personas.Per_Cuil_Cod, cliente.Personas.Per_Cuil_Doc, cliente.Personas.Per_Cuil_Con)); //CUIT
                    //}
                    //else
                    //{
                    detReq.docTipo = (int)ventaFactura.AFIP_TipDoc_Id; //80 = CUIT / 96 0= DNI

                    // Si el tipo de documento es "Otro" (el numero 99) y el importe a facturar es menor a 10 millones, seteo el documento en 0
                    if (ventaFactura.AFIP_TipDoc_Id == 99 && ventaFactura.Ven_Total < 10000000)
                        detReq.docNro = 0; //N° Documento
                    else
                        detReq.docNro = Convert.ToInt64(ventaFactura.Ven_Documento); //N° Documento
                    //}
                }
                else
                {
                    detReq.docTipo = 99;
                }

                detReq.cbteDesde = cbteAut.cbteNro + 1;
                detReq.cbteHasta = cbteAut.cbteNro + 1;
                detReq.cbteFch = DateTime.Now.ToString("yyyyMMdd");
                detReq.impTotal = Convert.ToDouble(ventaFactura.Ven_Total.ToString("N"));
                detReq.impTotConc = 0;//Convert.ToDouble(ventaFactura.Ven_ImpInterno.ToString("N"));//total de impuestos internos o NO GRAVADO
                detReq.impNeto = cbteAut.cbteTipo == 11 || cbteAut.cbteTipo == 12 || cbteAut.cbteTipo == 13 ? Convert.ToDouble(ventaFactura.Ven_Total.ToString("N")) : Convert.ToDouble(ventaFactura.Ven_NetoGravado);// NETO GRAVADO
                detReq.impOpEx = cbteAut.cbteTipo == 11 || cbteAut.cbteTipo == 12 || cbteAut.cbteTipo == 13 ? 0 : Convert.ToDouble(ventaFactura.Ven_Exento);// EXENTO
                detReq.impTrib = 0;//va en 0
                detReq.impIVA = Convert.ToDouble(ventaFactura.Ven_IVA.ToString("N")); //TOTAL EN IVA


                //ACTUALIZACION DEL 15 DE ABRIL 2025
                AFIP_CondicionesIVARepository.AFIP_RG5616(detReq, ventaFactura);

                //asocio el comprobante
                if (ventaFactura.Ven_Rel_Id != null)
                {
                    var facturaAsociada = (from p in context.Ventas
                                           where p.Ven_Id == ventaFactura.Ven_Rel_Id
                                           select p).FirstOrDefault();

                    detReq.cbtesAsoc = new CbtesAsocRequest[1];
                    detReq.cbtesAsoc[0] = new CbtesAsocRequest
                    {
                        nro = facturaAsociada.ForPunVen_Nro,
                        ptoVta = facturaAsociada.ForPunVen_Punto,
                        tipo = AFIP_FormulariosCodigosRepository.Get(facturaAsociada.ForPunVen_Nom).AFIP_FormCod_Cod
                    };
                }

                //array de iva
                //obtener total de tipos de iva que hay
                var tiposIvaCantidad = ventaFacturaDetalles.Where(x => x.AFIP_TipoIVA_Id > 2)
                    .GroupBy(x => x.AFIP_TipoIVA_Id);

                if (tiposIvaCantidad.Count() > 0)
                {
                    detReq.iva = new IvaRequest[tiposIvaCantidad.Count()];

                    //recorrer el listado de los item sumando por cada tipo de iva
                    var i = 0;
                    foreach (var item in tiposIvaCantidad)
                    {
                        detReq.iva[i] = new IvaRequest
                        {
                            //agregar el total por cada iva
                            id = (short)item.Key.Value, //0%
                            importe = Convert.ToDouble(ventaFacturaDetalles
                                .Where(x => x.AFIP_TipoIVA_Id == item.Key.Value).Sum(x => x.VenDet_ValorIVA)
                                .ToString("N")),
                            baseImp = Convert.ToDouble(ventaFacturaDetalles
                                .Where(x => x.AFIP_TipoIVA_Id == item.Key.Value).Sum(x => x.VenDet_NetoIVA)
                                .ToString("N")),
                        };

                        i++;
                    }
                }

                //envio la factura al WS de AFIP
                var resultado = new SolicitarCAE().solicitar(cabReq, detReq);

                //reviso si dio error
                mensajeError = "";
                if (resultado.errores != null)
                    foreach (var error in resultado.errores)
                    {
                        mensajeError += error.code + " - " + error.msg + ". ";
                    }

                //reviso si dio eventos
                mensajeEventos = "";
                if (resultado.eventos != null)
                    foreach (var error in resultado.eventos)
                    {
                        mensajeEventos += error.code + " - " + error.msg + ". ";
                    }

                if (mensajeError != "")
                {
                    throw new Exception((mensajeError != "" ? "Errores WS: " + mensajeError : "") +
                                        " // " +
                                        (mensajeEventos != "" ? "Eventos WS: " + mensajeEventos : ""));
                }

                if (mensajeEventos != "")
                    mensajeEventosUA = "Eventos WS: " + mensajeEventos;

                if (resultado.detResp[0].observaciones != null)
                {
                    foreach (var itemObs in resultado.detResp[0].observaciones)
                    {
                        mensajeObservaciones += itemObs.code + " - " + itemObs.msg + ". ";
                    }


                    if (resultado.detResp[0].resultado == "R")
                        throw new Exception("WS AFIP Observación - " + mensajeObservaciones);
                }

                //completo el registro con los datos
                ventaFactura.Ven_CAE_FecVen = resultado.detResp[0].caeFchVto;
                ventaFactura.Ven_CAE_Nro = resultado.detResp[0].cae;
                ventaFactura.Ven_CAE_CodBar =
                    Consumir.DigitoVerificador(resultado.cabResp.cuit + resultado.cabResp.cbteTipo.ToString("00") +
                                               resultado.cabResp.ptoVta.ToString("0000") + ventaFactura.Ven_CAE_Nro +
                                               ventaFactura.Ven_CAE_FecVen);
                //ventaFactura.Ven_URL_CodBar = System.Configuration.ConfigurationManager.AppSettings["URL"] + "CodigosBarra/" + ventaFactura.Ven_CAE_Nro + ".png";
                //var imagenCodigoBarra = Int2of5.GenerateBarCode(ventaFactura.Ven_CAE_CodBar, 1000, 100, 2);
                //var path = HttpContext.Current.Server.MapPath("~/CodigosBarra/" + ventaFactura.Ven_CAE_Nro + ".png");
                //imagenCodigoBarra.Save(path);

                ventaFactura.ForPunVen_Nro = (int)detReq.cbteHasta;

                PuntosVentasRepository.SetearUltimoNumero(nombreComprobante, formulario, ventaFactura.ForPunVen_Nro, context);

                var mensajeTotal = mensajeEventosUA != "" ? mensajeEventosUA : "";
                mensajeTotal += mensajeObservaciones != ""
                    ? (mensajeTotal != "" ? " // " : "") + "WS AFIP Observación - " + mensajeObservaciones
                    : "";

                return mensajeTotal;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public static string CrearFacturaArmadaEmpresa(string nombreComprobante, PuntosVentas formulario, Ventas ventaFactura, GestionProcesosEntities context,
        //    string cbuCliente)
        //{
        //    try
        //    {
        //        if (ventaFactura.Ven_Total <= 0)
        //        {
        //            throw new Exception("La facturación debe ser mayor a 0");
        //        }
        //        var mensajeObservaciones = "";
        //        var mensajeEventosUA = "";
        //        //var cliente = ReservasRepository.Get((int)reservaFactura.Res_Id);

        //        var afipForm = AFIP_FormulariosCodigosRepository.Get(nombreComprobante);

        //        //ver ultimo cbte autorizado
        //        //PUNTO VTA DEL FORMULARIO / Comprobante Tipo = AFIP_Nro
        //        var cbteAut = new UltimoCbteAutorizado().obtenerUltimoCbtAut(formulario.PtoVta_Id, afipForm.AFIP_FormCod_Cod, null, null);

        //        //reviso si dio error
        //        var mensajeError = "";
        //        if (cbteAut.errores != null)
        //            mensajeError = cbteAut.errores.Aggregate(mensajeError, (current, error) => current + (error.code + " - " + error.msg + ". "));

        //        //reviso si dio eventos
        //        var mensajeEventos = "";
        //        if (cbteAut.eventos != null)
        //            mensajeEventos = cbteAut.eventos.Aggregate(mensajeEventos, (current, error) => current + (error.code + " - " + error.msg + ". "));

        //        if (mensajeError != "")
        //        {
        //            throw new Exception((mensajeError != "" ? "Errores WS: " + mensajeError : "") +
        //                                " // " +
        //                                (mensajeEventos != "" ? "Eventos WS: " + mensajeEventos : ""));
        //        }

        //        //LLENO OBJETO PARA WEBSERVICE AFIP
        //        //ejemplo para cabecera
        //        var cabReq = new CabRequest { cantReg = 1, ptoVta = cbteAut.ptoVta, cbteTipo = cbteAut.cbteTipo };

        //        //ejemplo para detalle
        //        var detReq = new DetRequest { concepto = 1 };
        //        if (ventaFactura.Ven_Documento != null)
        //        {
        //            //if (cliente.Personas.Per_Cuil_Con > 0 && cliente.Personas.Per_Cuil_Cod != null && nombreComprobante == "FACTURA A")
        //            //{
        //            //    detReq.docTipo = 80; //80 = CUIT / 96 0= DNI
        //            //    detReq.docNro = Convert.ToInt64(String.Concat(cliente.Personas.Per_Cuil_Cod, cliente.Personas.Per_Cuil_Doc, cliente.Personas.Per_Cuil_Con)); //CUIT
        //            //}
        //            //else
        //            //{
        //            detReq.docTipo = (int)ventaFactura.AFIP_TipDoc_Id; //80 = CUIT / 96 0= DNI
        //            detReq.docNro = Convert.ToInt64(ventaFactura.Ven_Documento); //N° Documento
        //            //}
        //        }
        //        else
        //        {
        //            detReq.docTipo = 99;
        //        }

        //        detReq.cbteDesde = cbteAut.cbteNro + 1;
        //        detReq.cbteHasta = cbteAut.cbteNro + 1;
        //        detReq.cbteFch = DateTime.Now.ToString("yyyyMMdd");
        //        detReq.impTotal = Convert.ToDouble(ventaFactura.Ven_Total.ToString("N"));
        //        detReq.impTotConc = 0;//Convert.ToDouble(reservaFactura.Ven_ImpInterno.ToString("N"));//total de impuestos internos o NO GRAVADO
        //        detReq.impNeto = Convert.ToDouble(ventaFactura.Ven_NetoGravado);// NETO GRAVADO
        //        detReq.impOpEx = Convert.ToDouble(ventaFactura.Ven_Exento);// EXENTO
        //        detReq.impTrib = 0;//va en 0
        //        detReq.impIVA = Convert.ToDouble(ventaFactura.Ven_IVA.ToString("N")); //TOTAL EN IVA
        //        //detReq.monId = ventaFactura.Clas_Moneda_Id == 0 ? "PES" : ClasificadoresRepository.Get(ventaFactura.Clas_Moneda_Id.Value).Clas_Abrev;
        //        //detReq.monCotiz = ventaFactura.Ven_Cotizacion == 0 ? (double)1 : (double)ventaFactura.Ven_Cotizacion;

        //        // ! Nuevos campos para actualización 15 de abril
        //        detReq.monCotizSpecified = true;
        //        if (ventaFactura.AFIP_CondicionIva_Id == null)
        //            throw new Exception("La factura no tiene condicion de iva.");
        //        detReq.condicionIVAReceptorId = ventaFactura.AFIP_CondicionIva_Id.Value;
        //        SetValoresMoneda(detReq, ventaFactura.Clas_Moneda_Id.Value, ventaFactura.Ven_Cotizacion, null, null);

        //        //cargo los Opcionales si corresponden
        //        if (cabReq.cbteTipo > 200)
        //        {
        //            detReq.opcional = new OpcionalRequest[2];
        //            //! Este es el opcional de turismo
        //            //detReq.opcional[0] = new OpcionalRequest
        //            //{
        //            //    id = "12",
        //            //    valor = "1"
        //            //};

        //            // ! este es el opcional por transferencia
        //            detReq.opcional[0] = new OpcionalRequest
        //            {
        //                id = "27",
        //                valor = "SCA"
        //            };

        //            // ! Como se pasa el opcional por transferencia, se tiene que mandar un CBU
        //            detReq.opcional[1] = new OpcionalRequest
        //            {
        //                id = "2101",
        //                valor = cbuCliente
        //            };


        //            detReq.fchVtoPago = detReq.cbteFch;
        //        }

        //        //asocio el comprobante
        //        if (ventaFactura.Ven_Rel_Id != null)
        //        {
        //            var facturaAsociada = (from p in context.Ventas
        //                                   where p.Ven_Id == ventaFactura.Ven_Rel_Id
        //                                   select p).FirstOrDefault();

        //            detReq.cbtesAsoc = new CbtesAsocRequest[1];
        //            detReq.cbtesAsoc[0] = new CbtesAsocRequest
        //            {
        //                nro = facturaAsociada.ForPunVen_Nro,
        //                ptoVta = facturaAsociada.ForPunVen_Punto,
        //                tipo = AFIP_FormulariosCodigosRepository.Get(facturaAsociada.ForPunVen_Nom).AFIP_FormCod_Cod
        //            };
        //        }

        //        //envio la factura al WS de AFIP
        //        var resultado = new SolicitarCAE().solicitar(cabReq, detReq, null, null);

        //        //reviso si dio error
        //        mensajeError = "";
        //        if (resultado.errores != null)
        //            foreach (var error in resultado.errores)
        //            {
        //                mensajeError += error.code + " - " + error.msg + ". ";
        //            }

        //        //reviso si dio eventos
        //        mensajeEventos = "";
        //        if (resultado.eventos != null)
        //            foreach (var error in resultado.eventos)
        //            {
        //                mensajeEventos += error.code + " - " + error.msg + ". ";
        //            }

        //        if (mensajeError != "")
        //        {
        //            throw new Exception((mensajeError != "" ? "Errores WS: " + mensajeError : "") +
        //                                " // " +
        //                                (mensajeEventos != "" ? "Eventos WS: " + mensajeEventos : ""));
        //        }

        //        if (mensajeEventos != "")
        //            mensajeEventosUA = "Eventos WS: " + mensajeEventos;

        //        if (resultado.detResp[0].observaciones != null)
        //        {
        //            foreach (var itemObs in resultado.detResp[0].observaciones)
        //            {
        //                mensajeObservaciones += itemObs.code + " - " + itemObs.msg + ". ";
        //            }


        //            if (resultado.detResp[0].resultado == "R")
        //                throw new Exception("WS AFIP Observación - " + mensajeObservaciones);
        //        }

        //        //completo el registro con los datos
        //        ventaFactura.Ven_CAE_FecVen = resultado.detResp[0].caeFchVto;
        //        ventaFactura.Ven_CAE_Nro = resultado.detResp[0].cae;
        //        ventaFactura.Ven_CAE_CodBar =
        //            Consumir.DigitoVerificador(resultado.cabResp.cuit + resultado.cabResp.cbteTipo.ToString("00") +
        //                                       resultado.cabResp.ptoVta.ToString("0000") + ventaFactura.Ven_CAE_Nro +
        //                                       ventaFactura.Ven_CAE_FecVen);
        //        //reservaFactura.Ven_URL_CodBar = System.Configuration.ConfigurationManager.AppSettings["URL"] + "CodigosBarra/" + reservaFactura.Ven_CAE_Nro + ".png";
        //        //var imagenCodigoBarra = Int2of5.GenerateBarCode(reservaFactura.Ven_CAE_CodBar, 1000, 100, 2);
        //        //var path = HttpContext.Current.Server.MapPath("~/CodigosBarra/" + reservaFactura.Ven_CAE_Nro + ".png");
        //        //imagenCodigoBarra.Save(path);

        //        ventaFactura.ForPunVen_Nro = (int)detReq.cbteHasta;

        //        PuntosVentasRepository.SetearUltimoNumero(nombreComprobante, formulario, ventaFactura.ForPunVen_Nro, context);

        //        var mensajeTotal = mensajeEventosUA != "" ? mensajeEventosUA : "";
        //        mensajeTotal += mensajeObservaciones != ""
        //            ? (mensajeTotal != "" ? " // " : "") + "WS AFIP Observación - " + mensajeObservaciones
        //            : "";

        //        return mensajeTotal;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //private static void SetValoresMoneda(DetRequest detReq, int clasMonedaId, decimal cotizacion, string certificadoP12Path, string certificadoXmlPath)
        //{
        //    var a = 0;
        //    // SI ES PESOS
        //    if (clasMonedaId == 0 || clasMonedaId == 408)
        //    {
        //        detReq.monId = "PES";
        //        detReq.canMisMonExt = "N";
        //    }
        //    else
        //    {
        //        detReq.monId = ClasificadoresRepository.Get(clasMonedaId).Clas_Abrev;
        //        detReq.canMisMonExt = "S";
        //    }

        //    if (cotizacion == 0)
        //    {
        //        detReq.monCotiz = (double)1;
        //    }
        //    else
        //    {
        //        detReq.monCotiz = (double)cotizacion;
        //    }
        //}

        public static double GetCotizacionFromFecha(string monId, string fecha, string certificadoP12Path, string certificadoXmlPath)
        {
            try
            {
                var FEParamGetCotizacion = new FacturaElectronicaProd.ConsumirWSFE.FEParamGetCotizacion();

                var resultado = FEParamGetCotizacion.obenerCotizacion(monId, fecha, certificadoXmlPath, certificadoP12Path);

                var mensajeError = "";
                if (resultado.errores != null)
                    foreach (var error in resultado.errores)
                    {
                        mensajeError += error.code + " - " + error.msg + ". ";
                    }

                //reviso si dio eventos
                var mensajeEventos = "";
                if (resultado.eventos != null)
                    foreach (var error in resultado.eventos)
                    {
                        mensajeEventos += error.code + " - " + error.msg + ". ";
                    }

                if (mensajeError != "")
                {
                    throw new Exception((mensajeError != "" ? "Errores WS: " + mensajeError : "") +
                                        " // " +
                                        (mensajeEventos != "" ? "Eventos WS: " + mensajeEventos : ""));
                }

                return resultado.cotizacion.MonCotiz;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
