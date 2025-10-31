using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class MaterialesMedidasRepository
    {
        public static MaterialesMedidas GetLastByMaterial(int materialId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.MaterialesMedidas
                            where p.Mat_Id == materialId
                            select p).OrderByDescending(x => x.MatMed_Id).LastOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<MaterialesMedidas> GetListByMaterial(int materialId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.MaterialesMedidas
                            where p.Mat_Id == materialId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Update(MaterialesMedidas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.MaterialesMedidas.FirstOrDefault(x => x.MatMed_Id == varia.MatMed_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(MaterialesMedidas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.MaterialesMedidas.Add(varia);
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
