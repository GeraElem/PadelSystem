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
    public static class PersonasDomiciliosAdmin
    {
        public static List<PersonasDomicilios> GetList()
        {
            try
            {
                return PersonasDomiciliosRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<PersonasDomicilios> GetListByPersona(int id)
        {
            try
            {
                return PersonasDomiciliosRepository.GetListByPersona(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByPersonaJson(int id)
        {
            try
            {
                return PersonasDomiciliosRepository.GetListByPersona(id).Select(per =>
                    new
                    {
                        id = per.PerDom_Id,
                        tipo = per.Clas_DomTip != null ? per.Clas_DomTip.Clas_Desc : "",
                        tipoId = per.Clas_DomTip != null ? per.Clas_DomTip.Clas_Id.ToString() : "",
                        domicilio = per.PerDom_Direccion ?? "",
                        localidad = per.Clas_LugNac != null ? per.Clas_LugNac.Clas_Desc : "",
                        localidadId = per.Clas_LugNac != null ? per.Clas_LugNac.Clas_Id : 0,
                        principal = per.PerDom_Marca ? "SI" : "NO",
                        fechaDesde = per.PerDom_FecDes.ToString("dd/MM/yyyy"),
                        fechaHasta = per.PerDom_FecHas.HasValue ? per.PerDom_FecHas.Value.ToString("dd/MM/yyyy") : "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static PersonasDomicilios Get(int id)
        {
            try
            {
                return PersonasDomiciliosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(PersonasDomicilios varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;

                if (varia.PerDom_Id > 0)
                {
                    var o = PersonasDomiciliosRepository.Get(varia.PerDom_Id);
                    //if (o.Doc_Id != null)
                    //{
                    //    varia.Doc_Id = o.Doc_Id;
                    //}
                    PersonasDomiciliosRepository.Update(varia);
                }
                else
                {
                    PersonasDomiciliosRepository.Insert(varia);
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
                PersonasDomiciliosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
