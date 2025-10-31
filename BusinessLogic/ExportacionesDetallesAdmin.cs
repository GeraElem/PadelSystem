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
    public static class ExportacionesDetallesAdmin
    {
        public static List<ExportacionesDetalles> GetListParametros(int id)
        {
            try
            {
                return ExportacionesDetallesRepository.GetListParametros(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<ExportacionesDetalles> GetListByPasoAndSector(int id, string sector)
        {
            try
            {
                return ExportacionesDetallesRepository.GetListByPasoAndSector(id, sector);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByPasoAndSectorJson(int id, string sector)
        {
            try
            {
                return ExportacionesDetallesRepository.GetListByPasoAndSector(id, sector).Select(per =>
                    new
                    {
                        id = per.ExpDet_Id,
                        //nombre = per.Dic_Tablas.Tab_Nom,
                        //desc = per.Dic_Tablas.Tab_Desc,
                        //orden = per.RutPasDet_Orden,
                        //tabla1 = per.Dic_Tablas != null ? per.Dic_Tablas.Tab_Nom : "",
                        //tabla1Id = per.Dic_Tablas != null ? per.Dic_Tablas.Tab_Id.ToString() : "",
                        //campo1 = per.Dic_Campos != null ? per.Dic_Campos.Cam_Nom : "",
                        //campo1Id = per.Dic_Campos != null ? per.Dic_Campos.Cam_Id.ToString() : "",
                        //tabla2 = per.Dic_Tablas1 != null ? per.Dic_Tablas1.Tab_Nom : "",
                        //tabla2Id = per.Dic_Tablas1 != null ? per.Dic_Tablas1.Tab_Id.ToString() : "",
                        //campo2 = per.Dic_Campos1 != null ? per.Dic_Campos1.Cam_Nom : "",
                        //campo2Id = per.Dic_Campos1 != null ? per.Dic_Campos1.Cam_Id.ToString() : "",
                        //nexo = per.Clasificadores != null ? per.Clasificadores.Clas_Desc : "",
                        //nexoId = per.Clasificadores != null ? per.Clasificadores.Clas_Id.ToString() : "",
                        //operador = per.Clasificadores1 != null ? per.Clasificadores1.Clas_Desc : "",
                        //operadorId = per.Clasificadores1 != null ? per.Clasificadores1.Clas_Id.ToString() : "",
                        constanteNro =
                            per.RutPasDet_ConsNum != null ? per.RutPasDet_ConsNum.ToString().Replace(",", ".") : "",
                        constanteTxt = per.RutPasDet_ConsAlf ?? "",
                        variable = per.RutPasDet_Var == true ? "SI" : "NO"
                    }).ToList(); ;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(ExportacionesDetalles model, string sector)
        {
            try
            {
                model.AudFecha = DateTime.Now;
                model.Clas_PasSec_Id = ClasificadoresRepository.Get(sector,"Pasos Sectores").Clas_Id;
                model.RutPasDet_Orden = Dic_TablasRepository.Get((int)model.RutPasDet_TabId).Tab_Orden;

                if (model.ExpDet_Id > 0)
                {
                    ExportacionesDetallesRepository.Update(model);
                }
                else
                {
                    ExportacionesDetallesRepository.Insert(model);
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
                ExportacionesDetallesRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
