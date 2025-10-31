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
    public static class PersonasContactosAdmin
    {
        public static List<PersonasContactos> GetList()
        {
            try
            {
                return PersonasContactosRepository.GetList();

            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");;
            }
        }

        public static List<PersonasContactos> GetListByPersona(int id)
        {
            try
            {
                return PersonasContactosRepository.GetListByPersona(id);

            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");;
            }
        }

        public static PersonasContactos GetEmailActivoByPersona(int id)
        {
            try
            {
                return PersonasContactosRepository.GetEmailActivoByPersona(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");;
            }
        }

        public static object GetListByPersonaJson(int id)
        {
            try
            {
                return PersonasContactosRepository.GetListByPersona(id).Select(per =>
                    new
                    {
                        id = per.PerCon_Id,
                        tipo = per.Clasificadores != null ? per.Clasificadores.Clas_Desc : "",
                        tipoId = per.Clasificadores != null ? per.Clasificadores.Clas_Id.ToString() : "",
                        detalle = per.PerCon_Det ?? "",
                        principal = per.PerDom_Marca ? "SI" : "NO",
                        observacion = per.PerCon_Obs ?? "",
                        activo = per.PerCon_Act ? "SI" : "NO"
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");;
            }
        }

        public static PersonasContactos Get(int id)
        {
            try
            {
                return PersonasContactosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");;
            }
        }

        public static void InsertOrUpdate(PersonasContactos varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;
                if (varia.PerCon_Id > 0)
                {
                    PersonasContactosRepository.Update(varia);
                }
                else
                {
                    PersonasContactosRepository.Insert(varia);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");;
            }
        }

        public static void Delete(int id)
        {
            try
            {
                PersonasContactosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");;
            }
        }
    }
}