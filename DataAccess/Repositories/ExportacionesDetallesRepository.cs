using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace DataAccess
{
    public static class ExportacionesDetallesRepository
    {
        public static List<ExportacionesDetalles> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.ExportacionesDetalles
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
            }
        }

        public static List<ExportacionesDetalles> GetListByPaso(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.ExportacionesDetalles
                            where p.Exp_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
            }
        }

        public static List<ExportacionesDetalles> GetListByPasoAndSector(int id, string sector)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.ExportacionesDetalles
                                .Include("Dic_Tablas")
                                .Include("Dic_Campos")
                                .Include("Dic_Tablas1")
                                .Include("Dic_Campos1")
                                .Include("Dic_Tablas2")
                                .Include("Dic_Campos2")
                                .Include("Dic_Tablas3")
                                .Include("Dic_Campos3")
                                .Include("Clasificadores")
                                .Include("Clasificadores1")
                                .Include("Clasificadores2")
                            where p.Exp_Id == id && p.Clas_PasSec.Clas_Desc == sector// && p.Dic_Tablas.Tab_NomInt.Contains("x")
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
            }
        }

        public static List<ExportacionesDetalles> GetListParametros(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.ExportacionesDetalles
                                //.Include("Dic_Tablas")
                                .Include("RutPasDet_Cam")
                            where p.Exp_Id == id && p.Clas_PasSec.Clas_Desc == "Filtros" && p.RutPasDet_Var == true
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
            }
        }

        public static ExportacionesDetalles Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.ExportacionesDetalles
                            where p.ExpDet_Id == id
                            select p).FirstOrDefault();
                }

            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
            }
        }
        
        public static void Insert(ExportacionesDetalles varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.ExportacionesDetalles.Add(varia);

                    var exportacion = ExportacionesRepository.Get(varia.Exp_Id);

                    //exportacion.Exp_SQL = "";

                    var viejo =
                        context.Exportaciones.Attach(
                            context.Exportaciones.Single(i => i.Exp_Id == varia.Exp_Id));

                    context.Entry(viejo).CurrentValues.SetValues(exportacion);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueRutinasPasosDetalles"))
                    throw new Exception("No pueden haber dos pasos con el mismo nombre.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(ExportacionesDetalles varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo =
                        context.ExportacionesDetalles.Attach(
                            context.ExportacionesDetalles.Single(i => i.ExpDet_Id == varia.ExpDet_Id));

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    var exportacion = ExportacionesRepository.Get(varia.Exp_Id);

                    //exportacion.Exp_SQL = "";

                    var viejoRP =
                        context.Exportaciones.Attach(
                            context.Exportaciones.Single(i => i.Exp_Id == varia.Exp_Id));

                    context.Entry(viejoRP).CurrentValues.SetValues(exportacion);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueRutinasPasosDetalles"))
                    throw new Exception("No pueden haber dos pasos con el mismo nombre.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.ExportacionesDetalles where p.ExpDet_Id == id select p).FirstOrDefault();

                    context.ExportacionesDetalles.Remove(valor);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException.InnerException.Message.Contains("REFERENCE") && ex.InnerException.InnerException.Message.Contains("DELETE"))
                    throw new Exception("No puede eliminar el clasificador ya que tiene relación con otras tablas o tiene clasificadores que dependen de él.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
