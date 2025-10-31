using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class TarjetasCuotasAdmin
    {
        public static object GetListJson(int id, bool activo)
        {
            try
            {
                return TarjetasCuotasRepository.GetListByTarjId(id, activo).Select(per =>
                    new
                    {
                        id = per.TarCuo_Id,
                        cuotas = per.TarCuo_Cant,
                        interes = per.TarCuo_Interes.ToString("N", CultureInfo.CreateSpecificCulture("en-US")),
                        activo = per.TarCuo_Activo ? "SI" : "NO",
                        observacion = per.TarCuo_Obs ?? "",
                        usado = per.VentasFormasPagos.Any()
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static TarjetasCuotas Get(int id)
        {
            try
            {
                return TarjetasCuotasRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<TarjetasCuotas> GetList(int id)
        {
            try
            {
                return TarjetasCuotasRepository.GetListByTarjId(id, true);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(TarjetasCuotas model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.TarCuo_Id > 0)
                {
                    TarjetasCuotasRepository.Update(model);
                }
                else
                {

                    TarjetasCuotasRepository.Insert(model);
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
                TarjetasCuotasRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
