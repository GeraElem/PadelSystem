using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class PersonasDomiciliosRepository
    {
        public static List<PersonasDomicilios> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PersonasDomicilios
                                .Include("Clas_DomTip")
                                .Include("Clas_LugNac")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<PersonasDomicilios> GetListByPersona(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PersonasDomicilios
                                .Include("Clas_DomTip")
                                .Include("Clas_LugNac")
                            where p.Per_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static PersonasDomicilios Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PersonasDomicilios
                                .Include("Clas_DomTip")
                                .Include("Clas_LugNac")
                            where p.PerDom_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(PersonasDomicilios varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.PersonasDomicilios.Add(varia);

                    if (varia.PerDom_Marca && varia.PerDom_FecHas == null)
                    {
                        //verifico si existe otro principal
                        var otroPrincipal = (from p in context.PersonasDomicilios where p.Per_Id == varia.Per_Id && p.PerDom_Marca && !p.PerDom_FecHas.HasValue select p).FirstOrDefault();

                        if (otroPrincipal != null)
                        {
                            var viejoPrincipal = context.PersonasDomicilios.FirstOrDefault(x => x.PerDom_Id == otroPrincipal.PerDom_Id);

                            viejoPrincipal.PerDom_Marca = false;

                            context.Entry(viejoPrincipal).CurrentValues.SetValues(viejoPrincipal);
                        }

                        var viejoPersona = context.Personas.FirstOrDefault(x => x.Per_Id == varia.Per_Id);

                        viejoPersona.Clas_Localidad_Id = varia.Clas_LugNac_Id;
                        viejoPersona.Per_Domicilio = varia.PerDom_Direccion;

                        context.Entry(viejoPersona).CurrentValues.SetValues(viejoPersona);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(PersonasDomicilios varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.PersonasDomicilios.FirstOrDefault(x => x.PerDom_Id == varia.PerDom_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    if (varia.PerDom_Marca)
                    {
                        //verifico si existe otro principal
                        var otroPrincipal = (from p in context.PersonasDomicilios where p.Per_Id == varia.Per_Id && p.PerDom_Marca && !p.PerDom_FecHas.HasValue && p.PerDom_Id != varia.PerDom_Id select p).FirstOrDefault();

                        if (otroPrincipal != null)
                        {
                            var viejoPrincipal = context.PersonasDomicilios.FirstOrDefault(x => x.PerDom_Id == otroPrincipal.PerDom_Id);

                            viejoPrincipal.PerDom_Marca = false;

                            context.Entry(viejoPrincipal).CurrentValues.SetValues(viejoPrincipal);
                        }

                        var viejoPersona = context.Personas.FirstOrDefault(x => x.Per_Id == varia.Per_Id);


                        viejoPersona.Clas_Localidad_Id = varia.Clas_LugNac_Id;
                        viejoPersona.Per_Domicilio = varia.PerDom_Direccion;

                        context.Entry(viejoPersona).CurrentValues.SetValues(viejoPersona);
                    }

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
                    var valor = (from p in context.PersonasDomicilios where p.PerDom_Id == id select p).FirstOrDefault();

                    if (valor.PerDom_Marca)
                    {
                        var viejo = context.Personas.FirstOrDefault(x => x.Per_Id == valor.Per_Id);

                        viejo.Per_Domicilio = null;

                        context.Entry(viejo).CurrentValues.SetValues(viejo);
                    }
                    context.PersonasDomicilios.Remove(valor);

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
