using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class MaterialesRelacionadosAdmin
    {

        public static object GetListByMaterialJson(int materialId)
        {
            try
            {
                return MaterialesRelacionadosRepository.GetListByMaterial(materialId).Select(per =>
                    new
                    {
                        id = per.MatRel_Id,
                        materialRelacionado = per.Materiales_Mat_Id2.NombreCompleto,
                        rubro = per.Materiales_Mat_Id2.Rubros.Rub_Descripcion,
                        subrubro = per.Materiales_Mat_Id2.RubrosSub != null ? per.Materiales_Mat_Id2.RubrosSub.RubSub_Descripcion : "",
                        unidadMedida = per.Materiales_Mat_Id2.UnidadMedidaFromRubro_Descripcion(),
                        observaciones = per.MatRel_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(MaterialesRelacionados varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;
                if (varia.MatRel_Id > 0)
                {
                    //items.Update(varia);
                }
                else
                {
                    // Compruebo que no exista un registro con la relación
                    var existeRelacion = MaterialesRelacionadosRepository.GetByMaterialAndRelacion(varia.Mat_Id, varia.Mat_Id2);

                    if (existeRelacion != null)
                        throw new Exception("Ya existe la relación entre ambos materiales");

                    // Creo otro registro invirtiendo la relación
                    var relacionInvertida = new MaterialesRelacionados
                    {
                        Mat_Id = varia.Mat_Id2,
                        Mat_Id2 = varia.Mat_Id,
                        MatRel_Obs = varia.MatRel_Obs,
                        AudFecha = varia.AudFecha,
                        AudUser = varia.AudUser
                    };

                    MaterialesRelacionadosRepository.Insert(varia, relacionInvertida);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
