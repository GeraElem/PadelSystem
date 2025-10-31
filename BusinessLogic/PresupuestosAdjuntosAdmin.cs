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
    public static class PresupuestosAdjuntosAdmin
    {
        public static PresupuestosAdjuntos Get(int id)
        {
            try
            {
                return PresupuestosAdjuntosRepository.Get(id);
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
                return PresupuestosAdjuntosRepository.GetListByPresupuesto(id).Select(per =>
                    new
                    {
                        id = per.PresAdj_Id,
                        referencia = per.PresAdj_Referencia,
                        fecha = per.PresAdj_Fecha.ToString("dd/MM/yyyy"),
                        adjunto = per.PresAdj_Adjunto,
                        observaciones = per.PresAdj_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(PresupuestosAdjuntos model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.PresAdj_Id > 0)
                {
                    var original = PresupuestosAdjuntosRepository.Get(model.PresAdj_Id);
                    
                    model.PresAdj_Adjunto = original.PresAdj_Adjunto;

                    PresupuestosAdjuntosRepository.Update(model);
                }
                else
                {
                    model.PresAdj_Adjunto = "";
                    PresupuestosAdjuntosRepository.Insert(model);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void UpdateArchivos(PresupuestosAdjuntos varia)
        {
            try
            {
                PresupuestosAdjuntosRepository.Update(varia);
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
                PresupuestosAdjuntosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
