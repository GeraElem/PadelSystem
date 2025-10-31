using System.Globalization;
using DataAccess;
using DataAccess.Repositories.DataAccess;

namespace BusinessLogic
{
    public static class AsientosAdmin
    {
        public static List<Asientos> GetList()
        {
            try
            {
                return AsientosRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByEjercicioJson(int ejercicio)
        {
            try
            {
                return AsientosRepository.GetListByEjercicio(ejercicio).Select(per =>
                    new
                    {
                        id = per.Asi_Id,
                        ejercicio = per.Ejercicio,
                        generacion = per.Asi_ManualAuto ? "Manual" : "Automático",
                        fecha = per.Asi_Fecha.ToString("dd/MM/yyyy"),
                        descripcion = per.Asi_Desc,
                        numero = per.Asi_Nro,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static Asientos Get(int id)
        {
            try
            {
                return AsientosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Asientos varia, List<AsientosDetalles> detalles)
        {
            try
            {
                varia.AudFecha = DateTime.Now;

                foreach (var item in detalles)
                {
                    item.AudFecha = varia.AudFecha;
                    item.AudUser = varia.AudUser;
                }

                if (varia.Asi_Id > 0)
                {
                    AsientosRepository.Update(varia, detalles);
                }
                else
                {
                    foreach (var item in detalles)
                    {
                        item.Asientos = varia;
                    }
                    AsientosRepository.Insert(varia, detalles);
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
                AsientosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static int Ultimo()
        {
            try
            {
                return AsientosRepository.Ultimo();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}