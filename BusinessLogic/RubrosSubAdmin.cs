using DataAccess;
using DataAccess.Repositories;

namespace BusinessLogic
{
    public static class RubrosSubAdmin
    {
        public static List<RubrosSub> GetListByRubro(int id)
        {
            try
            {
                return RubrosSubRepository.GetListByRubro(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByRubroJson_Completo(int id)
        {
            try
            {
                return RubrosSubRepository.GetListByRubro_VistaCompleto(id).Select(per =>
                    new
                    {
                        id = per.RubSub_Id,
                        descripcion = per.RubSub_Descripcion,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByRubroJson(int id)
        {
            try
            {
                return RubrosSubRepository.GetListByRubro(id).Select(per =>
                    new
                    {
                        id = per.RubSub_Id,
                        codigo = per.RubSub_Codigo,
                        descripcion = per.RubSub_Descripcion,
                        unidadMedidaId = per.UnidMed_Id != null ? per.UnidMed_Id.Value : 0,
                        unidadMedida = per.UnidadesMedidas != null ? per.UnidadesMedidas.UnidMed_Nombre : "",
                        activo = per.RubSub_Activo ? "SI" : "NO",
                        observaciones = per.RubSub_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static RubrosSub Get(int id)
        {
            try
            {
                return RubrosSubRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(RubrosSub model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.RubSub_Id > 0)
                {
                    RubrosSubRepository.Update(model);
                }
                else
                {
                    RubrosSubRepository.Insert(model);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
