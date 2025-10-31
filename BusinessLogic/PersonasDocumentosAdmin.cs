using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using DataAccess;
using DataAccess.Repositories;
using DataAccess.Repositories.DataAccess;

namespace BusinessLogic
{
    public static class PersonasDocumentosAdmin
    {
        public static List<PersonasDocumentos> GetList()
        {
            try
            {
                return PersonasDocumentosRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<PersonasDocumentos> GetListByPersona(int id)
        {
            try
            {
                return PersonasDocumentosRepository.GetListByPersona(id);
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
                return PersonasDocumentosRepository.GetListByPersona(id).Select(per =>
                    new
                    {
                        id = per.PerDoc_Id,
                        tipo = per.Clasificadores != null ? per.Clasificadores.Clas_Desc : "",
                        tipoId = per.Clasificadores != null ? per.Clasificadores.Clas_Id.ToString() : "",
                        fechaAprobado = per.PerDoc_FechaAprobado.ToString("dd/MM/yyyy"),
                        fechaVigencia = per.PerDoc_FechaVigencia.HasValue ? per.PerDoc_FechaVigencia.Value.ToString("dd/MM/yyyy") : "",
                        adjunto = per.PerDoc_Adjunto ?? "",
                        observaciones = per.PerDoc_Obs ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static PersonasDocumentos Get(int id)
        {
            try
            {
                return PersonasDocumentosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(PersonasDocumentos varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;
                if (varia.PerDoc_Id > 0)
                {
                    var original = PersonasDocumentosRepository.Get(varia.PerDoc_Id);
                    if (!String.IsNullOrEmpty(original.PerDoc_Adjunto))
                        varia.PerDoc_Adjunto = original.PerDoc_Adjunto;
                    PersonasDocumentosRepository.Update(varia);
                }
                else
                {
                    PersonasDocumentosRepository.Insert(varia);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void UpdatePersonasDocumentosArchivos(PersonasDocumentos varia)
        {
            try
            {
                PersonasDocumentosRepository.Update(varia);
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
                PersonasDocumentosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}