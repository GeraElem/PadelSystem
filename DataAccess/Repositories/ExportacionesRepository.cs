using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataAccess
{
    public static class ExportacionesRepository
    {
        public static List<Exportaciones> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.Exportaciones
                            .Include("Clas_ExpArc")
                            .Include("Clas_ExpTipo")
                            .Include("ExportacionesUsuarios")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Exportaciones> GetListByUsuario(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.Exportaciones
                            .Include("Clas_ExpArc")
                            .Include("Clas_ExpTipo")
                            .Include("ExportacionesUsuarios")
                            where p.ExportacionesUsuarios.Any(x => x.SegUsu_Id == id)
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Exportaciones Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Exportaciones
                            .Include("Clas_ExpArc")
                            .Include("Clas_ExpTipo")
                            where p.Exp_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(Exportaciones varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    varia.Exp_SQL = "";
                    context.Exportaciones.Add(varia);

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

        public static void Update(Exportaciones varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo =
                        context.Exportaciones.Attach(
                            context.Exportaciones.Single(i => i.Exp_Id == varia.Exp_Id));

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

        public static bool GenerarInstruccion(int id, string instruccion)
        {
            using (var context = Utiles.ContextoLocal())
            {
                try
                {
                    if (string.IsNullOrEmpty(instruccion))
                    {
                        //var name = new ObjectParameter("Control", typeof(string));
                        //context.Exportacion_Generador(id, name);
                    }
                    else
                    {
                        var item = Get(id);
                        item.Exp_SQL = instruccion;

                        var viejo =
                        context.Exportaciones.Attach(
                            context.Exportaciones.Single(i => i.Exp_Id == item.Exp_Id));

                        context.Entry(viejo).CurrentValues.SetValues(item);

                        context.SaveChanges();
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }
        }
    }
}
