using DataAccess.Repositories;
using DataAccess;
using System.Globalization;

namespace BusinessLogic
{
    public static class DolaresCotizacionesAdmin
    {
        public static object GetListJson()
        {
            try
            {

                return DolaresCotizacionesRepository.GetList().Select(per =>
                    new
                    {
                        id = per.DolCot_Id,
                        fecha = per.DolCot_Fecha.ToString("dd/MM/yyyy"),
                        obs = per.DolCot_Obs ?? "",
                        cotizacion = per.DolCot_CotizacionCompra.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        stringAdjunto = per.DolCot_Adjunto ?? "",
                        moneda = per.Clasificadores.Clas_Desc,
                        monedaId = per.Clas_TipoMoneda_Id,
                        venta = per.DolCot_CotizacionVenta.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetDolarUnicoByFechaListJson(DateTime fecha)
        {
            try
            {

                return DolaresCotizacionesRepository.GetDolarByFechaList(fecha).Select(per =>
                    new
                    {
                        id = per.DolCot_Id,
                        fecha = per.DolCot_Fecha.ToString("dd/MM/yyyy"),
                        obs = per.DolCot_Obs ?? "",
                        cotizacion = per.DolCot_CotizacionCompra.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        stringAdjunto = per.DolCot_Adjunto ?? "",
                        moneda = per.Clasificadores.Clas_Desc,
                        monedaId = per.Clas_TipoMoneda_Id,
                        venta = per.DolCot_CotizacionVenta.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static DolaresCotizaciones Get(int id)
        {
            try
            {
                return DolaresCotizacionesRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static DolaresCotizaciones GetUltimo()
        {
            try
            {
                return DolaresCotizacionesRepository.GetUltimo();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(DolaresCotizaciones model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.DolCot_Id > 0)
                {
                    var cotizacionByFecha = DolaresCotizacionesRepository.GetDolarByFechaExactaYMoneda(model.DolCot_Fecha, model.Clas_TipoMoneda_Id);

                    if (cotizacionByFecha != null && cotizacionByFecha.DolCot_Id != model.DolCot_Id)
                    {
                        throw new Exception("Ya existe una cotización para la moneda y fecha ingresada");
                    }

                    DolaresCotizacionesRepository.Update(model);
                }
                else
                {
                    var cotizacionByFecha = DolaresCotizacionesRepository.GetDolarByFechaExactaYMoneda(model.DolCot_Fecha, model.Clas_TipoMoneda_Id);

                    if (cotizacionByFecha != null)
                    {
                        throw new Exception("Ya existe una cotización para la moneda y fecha ingresada");
                    }

                    DolaresCotizacionesRepository.Insert(model);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void CrearAutomaticamente(DolaresCotizaciones model)
        {
            try
            {

                var fechaAnterior = model.DolCot_Fecha.AddDays(-1);
                var cotizacionValor = Math.Round(GetCotizacionFromFacturacion(fechaAnterior), 2);

                model.AudFecha = DateTime.Now;
                model.DolCot_CotizacionCompra = (decimal)cotizacionValor;

                // Hago que la fecha de la cotizacion sea un dia anterior a la fecha de la factura
                model.DolCot_Fecha = model.DolCot_Fecha.AddDays(-1);

                DolaresCotizacionesRepository.Insert(model);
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
                DolaresCotizacionesRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static DolaresCotizaciones GetDolarByFechaExacta(DateTime fecha)
        {
            try
            {
                return DolaresCotizacionesRepository.GetDolarByFechaExacta(fecha);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static DolaresCotizaciones GetDolarByFechaExactaYMoneda(DateTime fecha, int clasMonedaId)
        {
            try
            {
                return DolaresCotizacionesRepository.GetDolarByFechaExactaYMoneda(fecha, clasMonedaId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static DolaresCotizaciones GetDolarByMoneda_UltimaFecha(int clasMonedaId)
        {
            try
            {
                return DolaresCotizacionesRepository.GetDolarByMoneda_UltimaFecha(clasMonedaId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static DolaresCotizaciones GetDolarByFecha(DateTime fecha)
        {
            try
            {
                return DolaresCotizacionesRepository.GetDolarByFecha(fecha);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static DolaresCotizaciones GetDolarByFechaHastaPeriodo(DateTime fecha)
        {
            try
            {
                return DolaresCotizacionesRepository.GetDolarByFechaHastaPeriodo(fecha);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static double GetCotizacionFromFacturacion(DateTime fecha)
        {
            try
            {
                var fechaFormateada = fecha.ToString("yyyyMMdd");
                var cotizacion = FacturaElectronica.GetCotizacionFromFecha("DOL", fechaFormateada, null, null);

                return cotizacion;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
