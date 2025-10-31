using DataAccess.Repositories;
using DataAccess;

namespace BusinessLogic
{
    public static class UnidadesMedidasAdmin
    {
        public static List<UnidadesMedidas> GetList()
        {
            try
            {
                return UnidadesMedidasRepository.GetList();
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
                return UnidadesMedidasRepository.GetList().Select(per =>
                    new
                    {
                        id = per.UnidMed_Id,
                        nombre = per.UnidMed_Nombre,
                        descripcion = per.UnidMed_Descripcion,
                        cantidad = per.UnidMed_Cantidad ? "SI" : "NO",
                        largo = per.UnidMed_Largo ? "SI" : "NO",
                        ancho = per.UnidMed_Ancho ? "SI" : "NO",
                        espesor = per.UnidMed_Espesor ? "SI" : "NO",
                        cantos = per.UnidMed_Cantos ? "SI" : "NO",
                        activo = per.UnidMed_Activo ? "SI" : "NO",
                        observaciones = per.UnidMed_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListAplicadoJson(int id)
        {
            try
            {
                var listaRubros = RubrosRepository.GetListByUnidadMedida_NoSub(id);
                var listaSubrubros = RubrosSubRepository.GetListByUnidadMedida(id);

                var listaFinal = listaRubros.Select(per =>
                    new { 
                        rubro = per.Rub_Descripcion,
                        subrubro = ""
                    }).ToList();

                listaFinal.AddRange(listaSubrubros.Select(per => new
                {
                    rubro = per.Rubros.Rub_Descripcion,
                    subrubro = per.RubSub_Descripcion
                }).ToList());

                return listaFinal;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static UnidadesMedidas Get(int id)
        {
            try
            {
                return UnidadesMedidasRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(UnidadesMedidas model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                var listaUnidades = UnidadesMedidasRepository.GetList().Where(x => x.UnidMed_Id != model.UnidMed_Id).ToList();

                if (listaUnidades.Any(x => x.UnidMed_Nombre == model.UnidMed_Nombre))
                {
                    throw new Exception("Ya existe un registro con el nombre " + model.UnidMed_Nombre);
                }

                if (model.UnidMed_Id > 0)
                {
                    UnidadesMedidasRepository.Update(model);
                }
                else
                {
                    UnidadesMedidasRepository.Insert(model);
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
                UnidadesMedidasRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
