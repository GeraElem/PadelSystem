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
    public static class EjerciciosUsuariosAdmin
    {
        public static object GetListByEjercicioJson(int ejercicio)
        {
            try
            {
                return EjerciciosUsuariosRepository.GetListByEjercicio(ejercicio).Select(per =>
                    new
                    {
                        id = per.EjerUsu_Id,
                        usuarioHabilitado = per.SegUsu.Per.NombreCompleto,
                        usuarioHabilitadoId = per.SegUsu_Id,
                        fecha = per.AudFecha.ToString("dd/MM/yyyy"),
                        observaciones = per.EjerUsu_Obs ?? "",
                        usuarios = 0,
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(EjerciciosUsuarios varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;
                if (varia.EjerUsu_Id > 0)
                {
                    EjerciciosUsuariosRepository.Update(varia);
                }
                else
                {
                    EjerciciosUsuariosRepository.Insert(varia);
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
                EjerciciosUsuariosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}