using DataAccess.Repositories.DataAccess;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Repositories;

namespace BusinessLogic
{
    public static class PresupuestosEstadosAdmin
    {
        public static object GetListByPresupuestoJson(int id)
        {
            try
            {
                return PresupuestosEstadosRepository.GetListByPresupuesto(id).Select(per =>
                    new
                    {
                        id = per.PresEst_Id,
                        estado = per.Clasificadores.Clas_Desc,
                        audFecha = per.AudFecha.ToString("dd/MM/yyyy HH:mm"),
                        usuario = per.SeguridadUsuarios.Per.Per_Ape,
                        observaciones = per.PresEst_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
