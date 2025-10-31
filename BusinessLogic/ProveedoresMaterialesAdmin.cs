using DataAccess.Repositories;
using DataAccess;

namespace BusinessLogic
{
    public static class ProveedoresMaterialesAdmin
    {
        public static ProveedoresMateriales Get(int id)
        {
            try
            {
                return ProveedoresMaterialesRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static object GetListByProveedorJson(int id)
        {
            try
            {
                return ProveedoresMaterialesRepository.GetListByProveedor(id).Select(per =>
                    new
                    {
                        id = per.ProvMat_Id,
                        material = per.Materiales.NombreCompleto,
                        materialId = per.Mat_Id,
                        unidadMedida = per.Materiales.RubSub_Id != null
                            ? per.Materiales.RubrosSub.UnidadesMedidas != null
                                ? per.Materiales.RubrosSub.UnidadesMedidas.UnidMed_Nombre
                                : ""
                            : per.Materiales.Rubros.UnidMed_Id != null
                                ? per.Materiales.Rubros.UnidadesMedidas.UnidMed_Nombre
                                : "",
                        codigo = per.ProvMat_CodigoProveedor ?? "",
                        activo = per.ProvMat_Activo ? "SI" : "NO",
                        observaciones = per.ProvMat_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(ProveedoresMateriales model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.ProvMat_Id > 0)
                {
                    ProveedoresMaterialesRepository.Update(model);
                }
                else
                {
                    ProveedoresMaterialesRepository.Insert(model);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
