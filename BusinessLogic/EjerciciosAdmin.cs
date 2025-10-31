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
    public static class EjerciciosAdmin
    {
        public static List<Ejercicios> GetList()
        {
            try
            {
                return EjerciciosRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Ejercicios> GetListAbiertos()
        {
            try
            {
                return EjerciciosRepository.GetListAbiertos();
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
                return EjerciciosRepository.GetList().Select(per =>
                    new
                    {
                        ejercicio = per.Ejercicio,
                        estado = per.Ejer_Abierto ? "ABIERTO" : "CERRADO",
                        fechaDesde = per.Ejer_FechaDesde.ToString("dd/MM/yyyy"),
                        fechaHasta = per.Ejer_FechaHasta.ToString("dd/MM/yyyy"),
                        observaciones = per.Ejer_Obs ?? "",
                        usuarios = per.EjerciciosUsuarios.Count()
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static Ejercicios Get(int id)
        {
            try
            {
                return EjerciciosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Ejercicios GetAbierto()
        {
            try
            {
                return EjerciciosRepository.GetAbierto();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }


        public static Ejercicios GetUltimo()
        {
            try
            {
                return EjerciciosRepository.GetUltimo();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Ejercicios varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;

                // ! Como no se va a mostrar la acción editar, no se programa el update

                EjerciciosRepository.Insert(varia);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}