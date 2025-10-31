using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace BusinessLogic
{
    public static class PlanesPagosAdmin
    {
        public static List<PlanesPagos> GetListByPresupuesto(int id)
        {
            try
            {
                return PlanesPagosRepository.GetListByPresupuesto(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByPresupuestoJson(int id)
        {
            try
            {
                return PlanesPagosRepository.GetListByPresupuesto(id).Select(per =>
                    new
                    {
                        id = per.PlanPago_Id,
                        cuotaNro = per.PlanPago_CuotaNro,
                        fecha = per.PlanPago_Fecha.ToString("dd/MM/yyyy"),
                        importe = per.PlanPago_Importe.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        observaciones = per.PlanPago_Obs ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static PlanesPagos Get(int id)
        {
            try
            {
                return PlanesPagosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(PlanesPagos varia, int repite)
        {
            try
            {
                varia.AudFecha = DateTime.Now;

                if (varia.PlanPago_Id > 0)
                {
                    PlanesPagosRepository.Update(varia);
                }
                else
                {
                    List<PlanesPagos> listaPlanes = new List<PlanesPagos>();
                    
                    listaPlanes.Add(varia);

                    if (repite > 1)
                    {
                        var numeroCuotaAux = varia.PlanPago_CuotaNro + 1;
                        for (int i = 1; i < repite; i++)
                        {
                            listaPlanes.Add(new PlanesPagos
                            {
                                AudFecha = varia.AudFecha,
                                AudUser = varia.AudUser,
                                PlanPago_CuotaNro = numeroCuotaAux,
                                PlanPago_Importe = varia.PlanPago_Importe,
                                PlanPago_Obs = varia.PlanPago_Obs,
                                PlanPago_Fecha = varia.PlanPago_Fecha.AddMonths(i),
                                Pres_Id = varia.Pres_Id
                            });

                            numeroCuotaAux++;
                        }
                    }

                    PlanesPagosRepository.Insert(listaPlanes);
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
                PlanesPagosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void DeleteTodas(int id)
        {
            try
            {
                PlanesPagosRepository.DeleteTodas(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
