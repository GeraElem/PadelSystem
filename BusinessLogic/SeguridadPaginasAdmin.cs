using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class SeguridadPaginasAdmin
    {
        public static List<SeguridadPaginas> GetList()
        {
            try
            {
                return SeguridadPaginasRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
