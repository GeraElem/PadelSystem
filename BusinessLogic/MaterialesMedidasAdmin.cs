using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices.ObjectiveC;

namespace BusinessLogic
{
    public static class MaterialesMedidasAdmin
    {
        public static MaterialesMedidas GetLastByMaterial(int materialId)
        {
            try
            {
                return MaterialesMedidasRepository.GetLastByMaterial(materialId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static object GetListByMaterialJson(int materialId)
        {
            try
            {
                return MaterialesMedidasRepository.GetListByMaterial(materialId).Select(per => {
                    return new
                    {
                        id = per.MatMed_Id,
                        largo = per.MatMed_Largo.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        ancho = per.MatMed_Ancho.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        espesor = per.MatMed_Espesor.ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                        observaciones = per.MatMed_Obs ?? ""
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(MaterialesMedidas varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;
                if (varia.MatMed_Id > 0)
                {
                    MaterialesMedidasRepository.Update(varia);
                }
                else
                {
                    MaterialesMedidasRepository.Insert(varia);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
