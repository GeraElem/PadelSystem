using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class x_ImportarProveedoresPreciosRepository
    {
        public static List<x_ImportarProveedoresPrecios> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.x_ImportarProveedoresPrecios
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(List<x_ImportarProveedoresPrecios> lista)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    // Elimino todos los registros

                    var valoresActuales = (from p in context.x_ImportarProveedoresPrecios select p).ToList();

                    context.x_ImportarProveedoresPrecios.RemoveRange(valoresActuales);

                    context.x_ImportarProveedoresPrecios.AddRange(lista);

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
