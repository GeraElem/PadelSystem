using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class PersonasContactosRepository
    {
        public static List<PersonasContactos> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PersonasContactos
                                .Include("Clasificadores")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<PersonasContactos> GetListByPersona(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PersonasContactos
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

        public static PersonasContactos Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PersonasContactos
                                .Include("Clasificadores")
                            where p.PerCon_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static PersonasContactos GetEmailActivoByPersona(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PersonasContactos
                                .Include("Clasificadores")
                                .Include("Personas")
                            where p.Per_Id == id && p.Clasificadores.Clas_Desc == "EMAIL" && p.PerCon_Act && p.PerDom_Marca
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static void Insert(PersonasContactos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.PersonasContactos.Add(varia);

                    if (varia.PerDom_Marca && varia.PerCon_Act)
                    {
                        //verifico si existe otro principal
                        var otroPrincipal = (from p in context.PersonasContactos where p.Per_Id == varia.Per_Id && p.PerDom_Marca && p.PerCon_Act && p.Clas_ConTip_Id == varia.Clas_ConTip_Id select p).FirstOrDefault();

                        if (otroPrincipal != null)
                        {
                            var viejoPrincipal = context.PersonasContactos.FirstOrDefault(x => x.PerCon_Id == otroPrincipal.PerCon_Id);

                            viejoPrincipal.PerDom_Marca = false;

                            context.Entry(viejoPrincipal).CurrentValues.SetValues(viejoPrincipal);
                        }
                        var viejoPersona = context.Personas.FirstOrDefault(x => x.Per_Id == varia.Per_Id);

                        var clasificador = ClasificadoresRepository.Get(varia.Clas_ConTip_Id);
                        if (clasificador.Clas_Desc == "EMAIL")
                            viejoPersona.Per_MAIL = varia.PerCon_Det;
                        if (clasificador.Clas_Desc == "TELÉFONO")
                            viejoPersona.Per_Telefono = varia.PerCon_Det;

                        context.Entry(viejoPersona).CurrentValues.SetValues(viejoPersona);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                        && ex.InnerException.InnerException != null
                        && ex.InnerException.InnerException.Message.Contains("uniquePersonasContactosPrincipal"))
                    throw new Exception("No puede haber 2 tipos de contacto iguales como Principal.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(PersonasContactos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.PersonasContactos.FirstOrDefault(x => x.PerCon_Id == varia.PerCon_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    if (varia.PerDom_Marca)
                    {
                        //verifico si existe otro principal
                        var otroPrincipal = (from p in context.PersonasContactos where p.Per_Id == varia.Per_Id && p.PerDom_Marca && p.PerCon_Act && p.PerCon_Id != varia.PerCon_Id && p.Clas_ConTip_Id == varia.Clas_ConTip_Id select p).FirstOrDefault();

                        if (otroPrincipal != null)
                        {
                            var viejoPrincipal = context.PersonasContactos.FirstOrDefault(x => x.PerCon_Id == otroPrincipal.PerCon_Id);

                            viejoPrincipal.PerDom_Marca = false;

                            context.Entry(viejoPrincipal).CurrentValues.SetValues(viejoPrincipal);
                        }

                        var viejoPersona = context.Personas.FirstOrDefault(x => x.Per_Id == varia.Per_Id);

                        var clasificador = ClasificadoresRepository.Get(varia.Clas_ConTip_Id);
                        if (clasificador.Clas_Desc == "EMAIL")
                            viejoPersona.Per_MAIL = varia.PerCon_Det;
                        if (clasificador.Clas_Desc == "TELÉFONO")
                            viejoPersona.Per_Telefono = varia.PerCon_Det;

                        context.Entry(viejoPersona).CurrentValues.SetValues(viejoPersona);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniquePersonasContactosPrincipal"))
                    throw new Exception("No puede haber 2 tipos de contacto iguales como Principal.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.PersonasContactos where p.PerCon_Id == id select p).FirstOrDefault();

                    if (valor.PerDom_Marca && valor.PerCon_Act)
                    {
                        var viejoPersona = context.Personas.FirstOrDefault(x => x.Per_Id == valor.Per_Id);

                        var clasificador = ClasificadoresRepository.Get(valor.Clas_ConTip_Id);
                        if (clasificador.Clas_Desc == "EMAIL")
                            viejoPersona.Per_MAIL = null;
                        if (clasificador.Clas_Desc == "TELÉFONO")
                            viejoPersona.Per_Telefono = null;

                        context.Entry(viejoPersona).CurrentValues.SetValues(viejoPersona);
                    }

                    context.PersonasContactos.Remove(valor);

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
