using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using DataAccess;
using DataAccess.Repositories;

namespace BusinessLogic
{
    public static class ParametrosGeneralesAdmin
    {
        public static List<ParametrosGenerales> GetList()
        {
            try
            {
                return ParametrosGeneralesRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, ""); ;
            }
        }

        public static object GetListJson()
        {
            try
            {
                return ParametrosGeneralesRepository.GetList().Select(per =>
                    new
                    {
                        id = per.ParGer_Id,
                        nombre = per.ParGer_Nombre,
                        valor = per.ParGer_Valor,
                        descripcion = per.ParGer_Descripcion,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, ""); ;
            }
        }

        public static ParametrosGenerales Get(string nombre)
        {
            try
            {
                return ParametrosGeneralesRepository.Get(nombre);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, ""); ;
            }
        }

        public static ParametrosGenerales Get(int id)
        {
            try
            {
                return ParametrosGeneralesRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, ""); ;
            }
        }

        public static void Update(ParametrosGenerales model)
        {
            try
            {
                ParametrosGeneralesRepository.Update(model);

            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, ""); ;
            }
        }
    }
}
