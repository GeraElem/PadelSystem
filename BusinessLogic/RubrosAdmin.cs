using DataAccess;
using DataAccess.Repositories;

namespace BusinessLogic
{
    public static class RubrosAdmin
    {
        public static List<Rubros> GetList()
        {
            try
            {
                return RubrosRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson()
        {
            try
            {
                return RubrosRepository.GetList().Select(per =>
                    new
                    {
                        id = per.Rub_Id,
                        codigo = per.Rub_Codigo,
                        descripcion = per.Rub_Descripcion,
                        fabricado = per.Rub_Fabricado ? "SI" : "NO",
                        activo = per.Rub_Activo ? "SI" : "NO",
                        unidadMedida = per.UnidadesMedidas != null ? per.UnidadesMedidas.UnidMed_Nombre : "",
                        subrubro = per.Rub_Subrubro ? "SI" : "NO",
                        observaciones = per.Rub_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson_Completo()
        {
            try
            {
                return RubrosRepository.GetList_VistaCompleto().Select(per =>
                    new
                    {
                        id = per.Rub_Id,
                        descripcion = per.Rub_Descripcion,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Rubros Get(int id)
        {
            try
            {
                return RubrosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Rubros model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.Rub_Id > 0)
                {
                    RubrosRepository.Update(model);
                }
                else
                {
                    RubrosRepository.Insert(model);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                RubrosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
