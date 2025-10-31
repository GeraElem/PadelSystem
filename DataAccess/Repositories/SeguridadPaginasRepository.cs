using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataAccess
{
    public static class SeguridadPaginasRepository
    {
        public static List<SeguridadPaginas> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.SeguridadPaginas
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static SeguridadPaginas GetByPagina(string pagina)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.SeguridadPaginas
                            where p.SegPag_Nom == pagina
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
    }
}
