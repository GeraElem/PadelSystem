using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using DataAccess;
using DataAccess.Repositories;
using DataAccess.Repositories.DataAccess;

namespace BusinessLogic
{
    public static class MaterialesAdmin
    {
        public static List<Materiales> GetList()
        {
            try
            {
                var lista = MaterialesRepository.GetList();
                return lista;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        
        public static List<Materiales> GetListSinAsociarProveedor(int id, int? materialId)
        {
            try
            {
                return MaterialesRepository.GetListSinAsociarProveedor(id, materialId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Materiales> GetListByRubroOrSubrubro(int? rubroId, int? subrubroId)
        {
            try
            {
                return MaterialesRepository.GetListByRubroOrSubrubro(rubroId, subrubroId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Materiales> GetListByMaterialRelacionado(int materialRelacionadoId)
        {
            try
            {
                return MaterialesRepository.GetListByMaterialRelacionado(materialRelacionadoId);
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
                return MaterialesRepository.GetList().Select(per =>
                    new
                    {
                        id = per.Mat_Id,
                        nombre = per.Mat_Nombre,
                        descripcion = per.Mat_Descripcion ?? "",
                        rubro = per.Rubros.Rub_Descripcion,
                        subrubro = per.RubrosSub != null ? per.RubrosSub.RubSub_Descripcion : "",
                        unidadMedida = per.RubSub_Id != null
                            ? per.RubrosSub.UnidadesMedidas != null
                                ? per.RubrosSub.UnidadesMedidas.UnidMed_Descripcion
                                : ""
                            : per.Rubros.UnidMed_Id != null
                                ? per.Rubros.UnidadesMedidas.UnidMed_Descripcion
                                : "",
                        activo = per.Mat_Activo ? "SI" : "NO",
                        observaciones = per.Mat_Obs ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListBySubrubroJson_Completo(int subrubroId)
        {
            try
            {
                return MaterialesRepository.GetListBySubrubro_VistaCompleto(subrubroId).Select(per =>
                    new
                    {
                        id = per.Mat_Id,
                        nombre = per.Mat_Nombre,
                        descripcion = per.Mat_Descripcion
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Materiales Get(int id)
        {
            try
            {
                return MaterialesRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Materiales varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;

                varia.Mat_Nombre = varia.Mat_Nombre.ToUpper();
                varia.Mat_Descripcion = varia.Mat_Descripcion.ToUpper();
                if (varia.Mat_Id > 0)
                {
                    MaterialesRepository.Update(varia);
                }
                else
                {
                    MaterialesRepository.Insert(varia);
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
                MaterialesRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}