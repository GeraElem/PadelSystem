using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class PresupuestosTextosRepository
    {
        public static List<PresupuestosTextos> GetListByPresupuesto(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PresupuestosTextos
                            where p.Pres_Id == id
                            select p).OrderBy(x => x.PresTexto_Orden).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<PresupuestosTextos> GetListSinPresupuesto()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PresupuestosTextos
                            where p.Pres_Id == null
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<PresupuestosTextos> GetListParaPasarAPermanente()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PresupuestosTextos
                            where p.Pres_Id == null
                                && p.PresTexto_Permanente == true
                                && p.PresTexto_Activo == true
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static PresupuestosTextos Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {

                    return (from p in context.PresupuestosTextos
                            where p.PresTexto_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(PresupuestosTextos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.PresupuestosTextos.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(List<PresupuestosTextos> varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.PresupuestosTextos.AddRange(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(PresupuestosTextos varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.PresupuestosTextos.FirstOrDefault(x => x.PresTexto_Id == varia.PresTexto_Id);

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
                    var valor = (from p in context.PresupuestosTextos where p.PresTexto_Id == id select p).FirstOrDefault();
                    context.PresupuestosTextos.Remove(valor);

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
