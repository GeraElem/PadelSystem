using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataAccess
{
    public static class Dic_TablasRepository
    {
        public static List<Dic_Tablas> GetList()
        {
            using (var context = Utiles.ContextoLocal())
            {

                return (from p in context.Dic_Tablas
                        .Include("Dic_Campos")
                        select p).ToList();
            }
        }

        public static List<Dic_Tablas> GetListAuditoria()
        {
            using (var context = Utiles.ContextoLocal())
            {

                return (from p in context.Dic_Tablas
                        .Include("Dic_Campos")
                        where p.Tab_Auditoria
                        select p).ToList();
            }
        }

        public static List<Dic_Tablas> GetListActivo()
        {
            using (var context = Utiles.ContextoLocal())
            {

                return (from p in context.Dic_Tablas
                        .Include("Dic_Campos")
                        where p.Tab_Activo
                        select p).ToList();
            }
        }

        public static Dic_Tablas Get(int id)
        {
            using (var context = Utiles.ContextoLocal())
            {
                return (from p in context.Dic_Tablas
                        where p.Tab_Id == id
                        select p).FirstOrDefault();
            }
        }

        public static Dic_Tablas Get(string tabla)
        {
            using (var context = Utiles.ContextoLocal())
            {
                return (from p in context.Dic_Tablas
                        where p.Tab_NomInt == tabla
                        select p).FirstOrDefault();
            }
        }

        public static void Insert(Dic_Tablas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Dic_Tablas.Add(varia);

                    context.SaveChanges();

                    //new Auditoria().AudInsertPersonaAntecedente(context,varia, "I");
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException.InnerException.Message.Contains("uniquePersonaDocumento"))
                    throw new Exception("Ya existe un documento con el tipo y número seleccionado.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static bool ExistNombre(int? current, string nombre)
        {

            bool result = false;
            using (var context = Utiles.ContextoLocal())
            {
                if (current == null)
                {
                    result = context.Dic_Tablas.Any(p => p.Tab_Nom == nombre);
                }
                else
                {
                    result = context.Dic_Tablas.Any(p => p.Tab_Nom == nombre && p.Tab_Id != current);
                }

            }



            return result;

        }

        public static bool ExistNombreInterno(int? current, string nombre)
        {

            bool result = false;
            using (var context = Utiles.ContextoLocal())
            {
                if (current == null)
                {
                    result = context.Dic_Tablas.Any(p => p.Tab_NomInt == nombre);
                }
                else
                {
                    result = context.Dic_Tablas.Any(p => p.Tab_NomInt == nombre && p.Tab_Id != current);
                }

            }



            return result;

        }

        //public static bool HasFields()
        //{
        //    try
        //    {
        //        bool result = this.Dic_Campos.Count != 0;
        //        return result;
        //    }
        //    catch
        //    { return false; }
        //}
        //public static bool HasRelationship()
        //{
        //    try
        //    {
        //        bool result = false;
        //        using (var context = Utiles.ContextoLocal())
        //        {
        //            result = (from p in context.Dic_Relaciones
        //                      where p.Tab_Id1 == this.Tab_Id
        //                      select p).Any();

        //            if (!result)
        //                result = (from p in context.Dic_Relaciones
        //                          where p.Tab_Id2 == this.Tab_Id
        //                          select p).Any();
        //        }
        //        return result;
        //    }
        //    catch
        //    { return false; }
        //}
        public static void Update(Dic_Tablas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo =
                        context.Dic_Tablas.Attach(
                            context.Dic_Tablas.Single(i => i.Tab_Id == varia.Tab_Id));

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException.InnerException.Message.Contains("uniquePersonaDocumento"))
                    throw new Exception("Ya existe un documento con el tipo y número seleccionado.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
