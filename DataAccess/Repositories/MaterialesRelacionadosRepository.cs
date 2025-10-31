using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class MaterialesRelacionadosRepository
    {
        public static MaterialesRelacionados GetByMaterialAndRelacion(int materialId, int materialRelacionId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.MaterialesRelacionados
                            where (p.Mat_Id == materialId && p.Mat_Id2 == materialRelacionId)
                                || (p.Mat_Id == materialRelacionId && p.Mat_Id2 == materialId)
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<MaterialesRelacionados> GetListByMaterial(int materialId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.MaterialesRelacionados
                            .Include("Materiales_Mat_Id2.Rubros.UnidadesMedidas")
                            .Include("Materiales_Mat_Id2.RubrosSub.UnidadesMedidas")
                            where p.Mat_Id == materialId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(MaterialesRelacionados varia, MaterialesRelacionados relacionInvertida)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.MaterialesRelacionados.Add(varia);

                    context.MaterialesRelacionados.Add(relacionInvertida);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
