using DataAccess;
using DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class SegmentosAdmin
    {
        public static List<Segmentos> GetList()
        {
            try
            {
                return SegmentosRepository.GetList();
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
                return SegmentosRepository.GetList().Select(per =>
                    new
                    {
                        id = per.Segm_Id,
                        codigo = per.Segm_Codigo,
                        descripcion = per.Segm_Descripcion,
                        activo = per.Segm_Activo ? "SI" : "NO",
                        observaciones = per.Segm_Obs ?? ""
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Segmentos Get(int id)
        {
            try
            {
                return SegmentosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Segmentos model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.Segm_Id > 0)
                {
                    SegmentosRepository.Update(model);
                }
                else
                {
                    SegmentosRepository.Insert(model);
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
                SegmentosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
