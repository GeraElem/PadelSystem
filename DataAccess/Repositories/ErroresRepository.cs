using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class ErroresRepository
    {
        public static List<Errores> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Errores
                            select p).OrderByDescending(x => x.Fecha).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Hubo un problema al obtener la información del error (" + ex.Message + ")");
            }
        }
        public static void Insert(Errores varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Errores.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Hubo un problema al registrar el error (" + ex.Message + ")");
            }
        }
    }
}
