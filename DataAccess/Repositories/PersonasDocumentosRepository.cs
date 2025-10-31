using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    namespace DataAccess
    {
        public static class PersonasDocumentosRepository
        {
            public static List<PersonasDocumentos> GetList()
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.PersonasDocumentos
                                    .Include("Clasificadores")
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static List<PersonasDocumentos> GetListByPersona(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.PersonasDocumentos
                                    .Include("Clasificadores")
                                where p.Per_Id == id
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static PersonasDocumentos Get(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.PersonasDocumentos
                                    .Include("Clasificadores")
                                where p.PerDoc_Id == id
                                select p).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static void Insert(PersonasDocumentos varia)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        context.PersonasDocumentos.Add(varia);
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static void Update(PersonasDocumentos varia)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var viejo = context.PersonasDocumentos.FirstOrDefault(x => x.PerDoc_Id == varia.PerDoc_Id);

                        context.Entry(viejo).CurrentValues.SetValues(varia);
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static void Delete(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var valor = (from p in context.PersonasDocumentos where p.PerDoc_Id == id select p).FirstOrDefault();
                        context.PersonasDocumentos.Remove(valor);
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }
        }
    }
}
