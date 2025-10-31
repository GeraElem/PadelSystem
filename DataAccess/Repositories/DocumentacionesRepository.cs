using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class DocumentacionesRepository
    {
        public static List<Documentaciones> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.Documentaciones
                            .Include("Clas_DomTip")
                            .Include("VehiculosDocumentaciones")
                            .Include("UnidadesFuncionalesDocumentaciones")
                            .Include("ProyectosDocumentaciones")
                            .Include("ProyectosDisenos")
                            .Include("ProyectosAccionesClientes")
                            .Include("PersonasDomicilios")
                            .Include("PersonasCuentas")
                            .Include("PersonasDocumentaciones")
                            .Include("Inversiones")
                            .Include("EmpleadosDocumentaciones")
                            .Include("EmpleadosLicencias")
                            .Include("BienesServiciosRecibidos")
                            select p).OrderByDescending(x => x.Doc_Fec).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
            }
        }

        public static List<Documentaciones> GetListGrilla()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.Documentaciones
                            .Include("Clas_DomTip")
                            .Include("PersonasDomicilios")
                            .Include("PersonasDocumentaciones")
                            select p).OrderByDescending(x => x.Doc_Fec).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
            }
        }

        public static List<Documentaciones> GetListFiltros(bool activo, int? aa, DateTime? fecha, string letra, int? num, int? tipo)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Documentaciones.Include("Clas_DomTip")
                            where p.Doc_Activo == activo &&
                            (p.Doc_AA == aa || aa == null) &&
                            (p.Doc_Fec == fecha || fecha == null) &&
                            (p.Doc_Let == letra || letra == "") &&
                            (p.Doc_Num == num || num == null) &&
                            (p.Clas_Doc_Id == tipo || tipo == null)
                            select p).OrderByDescending(x => x.Doc_Fec).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
            }
        }

        public static Documentaciones Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Documentaciones
                            where p.Doc_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
            }
        }

        public static void Update(Documentaciones varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo =
                        context.Documentaciones.Attach(
                            context.Documentaciones.Single(i => i.Doc_Id == varia.Doc_Id));

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueDocumentacion"))
                    throw new Exception("Ya existe un documento con ese tipo, año, letra y número.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id,string path)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.Documentaciones where p.Doc_Id == id select p).FirstOrDefault();

                    if (!string.IsNullOrEmpty(valor.Doc_Dig))
                    {
                        // Check if file exists with its full path    
                        if (File.Exists(Path.Combine(path, valor.Doc_Dig)))
                        {
                            // If file found, delete it    
                            File.Delete(Path.Combine(path, valor.Doc_Dig));
                        }
                    }

                    context.Documentaciones.Remove(valor);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    if (ex.InnerException.InnerException != null)
                    {
                        if (ex.InnerException.InnerException.Message.Contains("REFERENCE") &&
                            ex.InnerException.InnerException.Message.Contains("DELETE"))
                            throw new Exception(
                                "No puede eliminar el lugar ya que tiene relación con otros registros.");
                    }
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
