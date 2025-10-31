using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public static class PlandeCuentasRepository
    {
        public static List<PlandeCuentas> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PlandeCuentas
                            .Include("PlandeCuentas1")
                            .Include("PlandeCuentas2")
                            .Include("AsientosDetalles")
                            select p).OrderBy(x => x.PC_Cuenta).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<PlandeCuentas> GetListAsientosAutomaticos()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PlandeCuentas
                            .Include("PlandeCuentas1")
                            .Include(x => x.PlandeCuentas2.Select(i => i.PlandeCuentas2))
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<PlandeCuentas> GetList(string palabra, int? idPropio)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PlandeCuentas
                            where p.PC_Nombre.Contains(palabra) &&
                                  p.PC_Padre == null &&
                                  (idPropio == null || p.PC_Id != idPropio)
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static List<PlandeCuentas> GetListByTablaAndPreviousId(int id, string palabra, int? idPropio)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PlandeCuentas
                            where p.PC_Padre == id &&
                                  p.PC_Nombre.Contains(palabra) &&
                                  (idPropio == null || p.PC_Id != idPropio)
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static int Ultimo(int? padreId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var ultimo = (from p in context.PlandeCuentas
                                  where p.PC_Padre == padreId
                                  select p).OrderByDescending(x => x.PC_Nro).FirstOrDefault();

                    return ultimo != null ? ultimo.PC_Nro + 1 : 1;
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static List<PlandeCuentas> GetListHijos(int padreId)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PlandeCuentas
                            where p.PC_Padre == padreId
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
        public static PlandeCuentas Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.PlandeCuentas
                            .Include("PlandeCuentas2")
                            where p.PC_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Insert(PlandeCuentas varia, List<PlandeCuentas> desagregados/*, List<AsientosAutomaticosDetalles> automaticos*/)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    //! si tiene padre reviso si es ultimo nivel o no si lo es lo actualizo
                    if (varia.PC_Padre != null)
                    {
                        var padre = (from p in context.PlandeCuentas where p.PC_Id == varia.PC_Padre select p).FirstOrDefault();
                        if (padre != null)
                        {
                            var viejo = context.PlandeCuentas.FirstOrDefault(x => x.PC_Id == padre.PC_Id);

                            //if (viejo.PC_UltNivel)
                            //    padre.PC_Cuenta = padre.PC_Cuenta + padre.PC_Nro;
                            padre.PC_UltNivel = false;
                            context.Entry(viejo).CurrentValues.SetValues(padre);
                        }
                    }

                    if (desagregados.Count > 0)
                        context.PlandeCuentas.AddRange(desagregados);
                    else
                        context.PlandeCuentas.Add(varia);

                    //if (automaticos.Count > 0)
                    //    context.AsientosAutomaticosDetalles.AddRange(automaticos);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniqueCuenta"))
                    throw new Exception("Ya existe esa cuenta.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Update(PlandeCuentas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.PlandeCuentas.FirstOrDefault(x => x.PC_Id == varia.PC_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniqueCuenta"))
                    throw new Exception("Ya existe esa cuenta.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.PlandeCuentas where p.PC_Id == id select p).FirstOrDefault();

                    //reviso que el padre aún tenga hijos, si no los tiene lo actualizo a ultimo nivel.
                    if (valor != null && valor.PC_Padre != null)
                    {
                        var padre = (from p in context.PlandeCuentas.Include("PlandeCuentas1") where p.PC_Id == valor.PC_Padre select p).FirstOrDefault();
                        if (padre != null && padre.PlandeCuentas1 != null)
                        {
                            var viejo = context.PlandeCuentas.FirstOrDefault(x => x.PC_Id == padre.PC_Id);
                            padre.PC_UltNivel = true;
                            //padre.PC_Cuenta = padre.PC_Cuenta.Substring(0, padre.PC_Cuenta.LastIndexOf('.')) + padre.PC_Nro;
                            context.Entry(viejo).CurrentValues.SetValues(padre);
                        }
                    }

                    context.PlandeCuentas.Remove(valor);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniqueCuenta"))
                    throw new Exception("Ya existe esa cuenta.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
