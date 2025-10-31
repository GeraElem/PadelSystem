using BusinessLogic.Utiless;
using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class CajasDiariasAdmin
    {
        public static CajasDiarias Get(int id)
        {
            try
            {
                return CajasDiariasRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson(int anio)
        {
            try
            {
                return CajasDiariasRepository.GetList(anio).Select(per => new
                {
                    id = per.CD_Id,
                    fecha = per.CD_Fecha.ToString("dd/MM/yyyy"),
                    usuarioVentas = per.SeguridadUsuarios_AudUser_ConfirmaVenta.Per.Per_Ape,
                    usuarioVentasId = per.SeguridadUsuarios_AudUser_ConfirmaVenta.SegUsu_Id,
                    fechaVentas = per.CD_ConfirmaVenta.ToString("dd/MM/yyyy"),
                    usuarioAdministracion = per.AudUser_ConfirmaAdministracion.HasValue 
                        ? per.SeguridadUsuarios_AudUser_ConfirmaAdministracion.Per.Per_Ape 
                        : "",
                    fechaAdministracion = per.CD_ConfirmaAdministracion.HasValue 
                        ? per.CD_ConfirmaAdministracion.Value.ToString("dd/MM/yyyy") 
                        : "",
                    cierre = per.CD_Diario ? "DIARIO" : "PARCIAL",
                    tieneFormasPagos = per.VentasFormasPagos.Any(),
                    observacion = per.CD_Obs ?? "",
                    contados = per.CajasDiariasDetalles.Where(x => x.CDDet_Forma == "CONTADO").Select(x => new
                    {
                        tipoId = x.Clas_Moneda_Id,
                        tipo = x.CDDet_Moneda,
                        cantidad = x.CDDet_ImporteMoneda
                    }),
                    tieneNota = per.VentasFormasPagos.Any(x => x.Ventas.ForPunVen_Nom.Contains("NOTA"))
                });
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void CierreDiario(string observacion, string clave, DateTime fecha, int segUsuIdLogeado)
        {
            try
            {
                //valido que la clave del usuario logueado este correcta
                var usuario = SeguridadUsuariosAdmin.Get(segUsuIdLogeado);
                if (usuario.SegUsu_Pass != Security.GetSHA512WithSalt(clave, usuario.Salt))
                    throw new Exception("La clave ingresada no corresponde con la del usuario que se encuentra asignado en el sistema.");

                //creo la cabecera
                var cajaDiaria = new CajasDiarias();
                cajaDiaria.AudFecha = DateTime.Now;
                cajaDiaria.AudUser = segUsuIdLogeado;
                cajaDiaria.CD_ConfirmaVenta = DateTime.Now;
                cajaDiaria.AudUser_ConfirmaVenta = segUsuIdLogeado;
                cajaDiaria.CD_Diario = true;
                cajaDiaria.CD_Obs = observacion;
                cajaDiaria.CD_Fecha = fecha;

                //obtengo los Detalles sin render y creo los CajasDiariasDetalles
                var detalles = CajasDiariasDetallesRepository.GetListSinCerrar(fecha, usuario.SegUsu_Id, true);
                var listaCDD = new List<CajasDiariasDetalles>();
                foreach (var item in detalles)
                {
                    listaCDD.Add(new CajasDiariasDetalles
                    {
                        //CD_Id = cajaDiaria.CD_Id,
                        CajasDiarias = cajaDiaria,
                        CDDet_Forma = item.Forma,
                        CDDet_ImporteMoneda = (decimal)item.ImpMoneda,
                        CDDet_ImportePesos = (decimal)item.Importe,
                        CDDet_Moneda = item.Moneda,
                        Clas_Moneda_Id = item.Clas_MonedasTipos_Id,
                        AudUser = cajaDiaria.AudUser,
                        AudFecha = cajaDiaria.AudFecha
                    });
                }
                //obtengo los VentasFormasPagos sin render y creo los CajasDiariasDetalles
                var ventasFormasPagos = VentasFormasPagosRepository.GetListCajaDiaria(fecha);

                //recorro los registros y creo los detalles
                foreach (var item in ventasFormasPagos)
                {
                    //item.CD_Id = cajaDiaria.CD_Id;
                    item.CajasDiarias = cajaDiaria;
                }

                CajasDiariasRepository.Insert(cajaDiaria, listaCDD, ventasFormasPagos/*,null,null*/);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void CierreParcial(string observacion, string clave, DateTime fecha, int segUsuIdLogeado)
        {
            try
            {
                //var movimientoEntrega = new BilletesMovimientos();
                //var movimientoRecibe = new BilletesMovimientos();

                //valido que la clave del usuario RECEPTOR este correcta
                //var usuarioRecibe = SeguridadUsuariosRepository.Login(usuarioReceptor);
                //if (usuarioRecibe.SegUsu_Pass != Security.GetSHA512WithSalt(claveReceptor, usuarioRecibe.Salt))
                //    throw new Exception("La clave ingresada no corresponde con la del usuario que se ingresó como Receptor de la caja.");

                //valido que la clave del usuario LOGUEADO este correcta
                var usuario = SeguridadUsuariosAdmin.Get(segUsuIdLogeado);
                if (usuario.SegUsu_Pass != Security.GetSHA512WithSalt(clave, usuario.Salt))
                    throw new Exception("La clave ingresada no corresponde con la del usuario que se encuentra asignado en el sistema.");

                //creo la cabecera
                var cajaDiaria = new CajasDiarias();
                cajaDiaria.AudFecha = DateTime.Now;
                cajaDiaria.AudUser = segUsuIdLogeado;
                cajaDiaria.CD_ConfirmaVenta = DateTime.Now;
                cajaDiaria.AudUser_ConfirmaVenta = segUsuIdLogeado;
                //cajaDiaria.CD_ConfirmaAdministracion = DateTime.Now;
                //cajaDiaria.AudUser_ConfirmaAdministracion = usuarioRecibe.SegUsu_Id;
                cajaDiaria.CD_Diario = false;
                cajaDiaria.CD_Obs = observacion;
                cajaDiaria.CD_Fecha = fecha;

                //obtengo los Detalles sin render y creo los CajasDiariasDetalles
                var detalles = CajasDiariasDetallesRepository.GetListSinCerrar(fecha, SeguridadUsuariosAdmin.Get(segUsuIdLogeado).Per.Empleados.FirstOrDefault().Emp_Id, false);
                var listaCDD = new List<CajasDiariasDetalles>();
                foreach (var item in detalles)
                {
                    listaCDD.Add(new CajasDiariasDetalles
                    {
                        CD_Id = cajaDiaria.CD_Id,
                        CDDet_Forma = item.Forma,
                        CDDet_ImporteMoneda = (decimal)item.ImpMoneda,
                        CDDet_ImportePesos = (decimal)item.Importe,
                        CDDet_Moneda = item.Moneda,
                        AudUser = cajaDiaria.AudUser,
                        AudFecha = cajaDiaria.AudFecha
                    });
                }

                CajasDiariasRepository.Insert(cajaDiaria, listaCDD, new List<VentasFormasPagos>());
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void ConfirmarParcial(string observacion, string clave, int id, int segUsuIdLogeado)
        {
            try
            {
                //valido que la clave del usuario logueado este correcta
                var usuario = SeguridadUsuariosAdmin.Get(segUsuIdLogeado);
                if (usuario.SegUsu_Pass != Security.GetSHA512WithSalt(clave, usuario.Salt))
                    throw new Exception("La clave ingresada no corresponde con la del usuario que se encuentra asignado en el sistema.");

                var cajaDiaria = CajasDiariasRepository.Get(id);
                cajaDiaria.AudUser_ConfirmaAdministracion = segUsuIdLogeado;
                cajaDiaria.CD_ConfirmaAdministracion = DateTime.Now;
                cajaDiaria.CD_Obs += " / " + observacion;

                //obtengo los VentasFormasPagos sin render y creo los CajasDiariasDetalles
                var ventasFormasPagos = VentasFormasPagosRepository.GetListCajaDiariaByEmpleado(cajaDiaria.CD_Fecha.Date, usuario.Per.Empleados.FirstOrDefault().Emp_Id);

                //recorro los registros y creo los detalles
                foreach (var item in ventasFormasPagos)
                {
                    item.Emp_Cobro_Id = usuario.Per.Empleados.FirstOrDefault().Emp_Id;
                }

                CajasDiariasRepository.ConfirmacionParcial(cajaDiaria, ventasFormasPagos);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void ConfirmarAdministracion(string observacion, string clave, int id,
            int? tipoMonedaId, decimal? diferenciaImporte, int segUsuIdLogeado)
        {
            try
            {
                BilletesMovimientos movimientoAjuste = null;
                var movimientoEntrega = new List<BilletesMovimientos>();
                var movimientoRecibe = new List<BilletesMovimientos>();

                //valido que la clave del usuario logueado este correcta
                var usuario = SeguridadUsuariosAdmin.Get(segUsuIdLogeado);
                if (usuario.SegUsu_Pass != Security.GetSHA512WithSalt(clave, usuario.Salt))
                    throw new Exception("La clave ingresada no corresponde con la del usuario que se encuentra asignado en el sistema.");

                var cajaDiaria = CajasDiariasRepository.Get(id);
                cajaDiaria.AudUser_ConfirmaAdministracion = segUsuIdLogeado;
                cajaDiaria.CD_ConfirmaAdministracion = DateTime.Now;
                cajaDiaria.CD_Obs += (cajaDiaria.CD_Obs != null ? " / " : null) + (observacion ?? null);

                //me obtengo los detalles de Caja Diaria
                var detalles = CajasDiariasDetallesRepository.GetList(cajaDiaria.CD_Id);
                //agrupo por Tipo Moneda
                foreach (var item in detalles.Where(x => x.CDDet_Forma == "CONTADO").GroupBy(x => new
                {
                    id = x.Clas_Moneda_Id,
                    detalleId = x.CDDet_Id,
                    moneda = x.CDDet_Moneda
                }))
                {
                    //obtengo el monedero de ese tipo de moneda del q creó la caja diaria
                    var monederoEntrega = MonederosRepository.GetByUsuario(cajaDiaria.AudUser_ConfirmaVenta, (int)item.Key.id, 0);
                    if (monederoEntrega == null)
                    {
                        var usuarioConfirmarVenta = SeguridadUsuariosRepository.Get(cajaDiaria.AudUser_ConfirmaVenta);
                        throw new Exception("No se encontró el monedero para el usuario " + usuarioConfirmarVenta.Per.Per_Ape + " la moneda " + item.Key.moneda + ".");
                    }

                    //genero el movimiento de SALIDA DE DINERO
                    var movEntUno = new BilletesMovimientos();
                    movEntUno.BilMov_Fecha = DateTime.Now;
                    movEntUno.AudUser = cajaDiaria.AudUser;
                    movEntUno.AudFecha = cajaDiaria.AudFecha;
                    movEntUno.Clas_Mov_Id = ClasificadoresRepository.Get("IM", "Monederos - Movimientos").Clas_Id;
                    movEntUno.BilMov_Detalle = "CAJA DIARIA " + cajaDiaria.CD_Fecha.ToString("dd/MM/yyyy") + " - ENTREGA DINERO";
                    movEntUno.Mon_Id = monederoEntrega.Mon_Id;
                    movEntUno.BilMov_Total = cajaDiaria.CajasDiariasDetalles.Where(x => x.CDDet_Moneda == item.Key.moneda && x.CDDet_Id == item.Key.detalleId).Sum(x => x.CDDet_ImporteMoneda) * -1;
                    movEntUno.CDDet_Id = item.Key.detalleId;

                    movimientoEntrega.Add(movEntUno);

                    //obtengo el monedero del usuario que RECIBE
                    var monederoRecibe = MonederosRepository.GetByUsuario(segUsuIdLogeado, (int)item.Key.id, monederoEntrega.Mon_Id);

                    //valido que el que recibe tenga monedero de ese tipo
                    if (monederoRecibe == null)
                    {
                        throw new Exception("El usuario que recibe no tiene Monedero asignado con el tipo de Moneda: " + item.Key.moneda);
                    }

                    //genero el movimiento de ENTRADA DE DINERO
                    var movRecUno = new BilletesMovimientos();
                    movRecUno.BilMov_Fecha = DateTime.Now;
                    movRecUno.AudUser = (int)cajaDiaria.AudUser_ConfirmaAdministracion;
                    movRecUno.AudFecha = (DateTime)cajaDiaria.CD_ConfirmaAdministracion;
                    movRecUno.Clas_Mov_Id = ClasificadoresRepository.Get("IM", "Monederos - Movimientos").Clas_Id;
                    movRecUno.BilMov_Detalle = "CAJA DIARIA " + cajaDiaria.CD_Fecha.ToString("dd/MM/yyyy") + " - RECIBE DINERO";
                    movRecUno.Mon_Id = monederoRecibe.Mon_Id;
                    movRecUno.BilMov_Total = cajaDiaria.CajasDiariasDetalles.Where(x => x.CDDet_Moneda == item.Key.moneda && x.CDDet_Id == item.Key.detalleId).Sum(x => x.CDDet_ImporteMoneda);
                    movRecUno.BilletesMovimientos_BilMov_Rel_Id = movEntUno;
                    movRecUno.CDDet_Id = item.Key.detalleId;

                    movimientoRecibe.Add(movRecUno);

                    if (tipoMonedaId == monederoRecibe.Clas_MoneTipo_Id && diferenciaImporte > 0)
                    {
                        movimientoAjuste = new BilletesMovimientos();
                        movimientoAjuste.BilMov_Fecha = DateTime.Now;
                        movimientoAjuste.AudUser = (int)cajaDiaria.AudUser_ConfirmaAdministracion;
                        movimientoAjuste.AudFecha = (DateTime)cajaDiaria.CD_ConfirmaAdministracion;
                        movimientoAjuste.Clas_Mov_Id = ClasificadoresRepository.Get("IM", "Monederos - Movimientos").Clas_Id;
                        movimientoAjuste.BilMov_Detalle = "CAJA DIARIA " + cajaDiaria.CD_Fecha.ToString("dd/MM/yyyy") + " - AJUSTE DIFERENCIA IMPORTE";
                        movimientoAjuste.Mon_Id = monederoRecibe.Mon_Id;
                        movimientoAjuste.BilMov_Total = (decimal)diferenciaImporte;
                        movimientoAjuste.BilletesMovimientos_BilMov_Rel_Id = movEntUno;
                        movimientoAjuste.CDDet_Id = item.Key.detalleId;
                    }
                }

                CajasDiariasRepository.ConfirmacionAdministracion(cajaDiaria, movimientoEntrega, movimientoRecibe, movimientoAjuste);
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
                CajasDiariasRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        /// <summary>
        /// verifique si YA existe cargada una Caja Diaria para ese dia. Si la caja existe NO debe permitir para esa fecha cargar el registro.
        /// </summary>
        /// <param name="fecha"></param>
        public static void VerificarCajaDiaria(DateTime fecha)
        {
            try
            {
                var diaria = true;
                //Hay cajas que pueden ser diarias o no segun el CD_Diario
                var cajaDiaria = CajasDiariasRepository.GetByFecha(fecha, diaria);
                if (cajaDiaria != null)
                {
                    throw new Exception("No se puede cargar un cobro de CONTADO para la fecha seleccionada ya que existe una caja diaria creada");
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
