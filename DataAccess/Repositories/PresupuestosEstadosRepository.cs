using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class PresupuestosEstadosRepository
    {
        public static List<PresupuestosEstados> GetListByPresupuesto(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PresupuestosEstados
                            .Include("Clasificadores")
                            .Include("SeguridadUsuarios.Per")
                            where p.Pres_Id == id
                            select p).OrderByDescending(x => x.AudFecha).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
    }
}
