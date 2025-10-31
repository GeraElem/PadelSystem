using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class PresupuestosItemsMaterialesCostosRepository
    {
        public static List<PresupuestosItemsMaterialesCostos> GetListByPresupuestoAndFabricado(int id, bool fabricado)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PresupuestosItemsMaterialesCostos
                            .Include("MaterialesPrecios.Proveedores.Personas")
                            .Include("PresupuestosItemsMateriales.Materiales.Rubros.UnidadesMedidas")
                            .Include("PresupuestosItemsMateriales.Materiales.RubrosSub.UnidadesMedidas")
                            where p.PresupuestosItemsMateriales.PresupuestosItems.Pres_Id == id
                                && p.PresupuestosItemsMateriales.Materiales.Rubros.Rub_Fabricado == fabricado
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
    }
}
