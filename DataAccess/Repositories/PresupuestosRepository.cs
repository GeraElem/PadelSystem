using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    namespace DataAccess
    {
        public static class PresupuestosRepository
        {
            public static List<Presupuestos> GetList()
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.Presupuestos
                                    .Include("Clasificadores")
                                    .Include("Clientes.Personas")
                                    .Include("PresupuestosTotales")
                                select p).OrderByDescending(x => x.Pres_AA).ThenByDescending(x => x.Pres_Numero).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static List<Presupuestos> GetListByEstado(int clasEstadoId)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        if (clasEstadoId != 0)
                            return (from p in context.Presupuestos
                                    .Include("Clasificadores")
                                    .Include("Clientes.Personas")
                                    .Include("PresupuestosTotales")
                                    where p.Clas_PresupuestoEstado_Id == clasEstadoId
                                    select p).OrderByDescending(x => x.Pres_FechaPresupuesto).ThenByDescending(x => x.Pres_Numero).ToList();
                        return (from p in context.Presupuestos
                                    .Include("Clasificadores")
                                    .Include("Clientes.Personas")
                                    .Include("PresupuestosTotales")
                                select p).OrderByDescending(x => x.Pres_FechaPresupuesto).ThenByDescending(x => x.Pres_Numero).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static List<Presupuestos> GetListPorAnio(int anio)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.Presupuestos
                                    .Include("Clasificadores")
                                    .Include("Clientes")
                                where p.Pres_AA == anio
                                select p).OrderByDescending(x => x.Pres_AA).ThenByDescending(x => x.Pres_Numero).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static Presupuestos Get(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.Presupuestos
                                    .Include("Clasificadores")
                                    .Include("Clientes.Personas")
                                    .Include("PlanesPagos")
                                    .Include("PresupuestosAdjuntos")
                                    .Include("PresupuestosEstados")
                                    .Include("PresupuestosItems.PresupuestosItemsMateriales")
                                    .Include("PresupuestosTextos")
                                    .Include("PresupuestosTotales")
                                where p.Pres_Id == id
                                select p).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static Presupuestos GetPersonalizado(int id, string[] joins)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        // Iniciar la consulta con la entidad Reservas
                        var query = context.Presupuestos.AsQueryable();

                        // Aplicar los Includes dinámicamente
                        foreach (var join in joins)
                        {
                            query = query.Include(join);
                        }

                        // Filtrar por el ID y obtener el primer resultado
                        return query.FirstOrDefault(c => c.Pres_Id == id);
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
                }
            }
            public static void Insert(Presupuestos varia, PresupuestosEstados presupuestoEstado)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        using (var dbcxtransaction = context.Database.BeginTransaction())
                        {
                            try
                            {
                                context.Presupuestos.Add(varia);
                                context.SaveChanges();

                                varia.Pres_Numero = varia.Pres_Id + 1000000; // Asigno el número del presupuesto

                                var viejo = context.Presupuestos.FirstOrDefault(x => x.Pres_Id == varia.Pres_Id);

                                context.Entry(viejo).CurrentValues.SetValues(varia);

                                // Creo el estado nuevo
                                context.PresupuestosEstados.Add(presupuestoEstado);

                                context.SaveChanges();

                                dbcxtransaction.Commit();

                            }
                            catch (Exception ex)
                            {
                                dbcxtransaction.Rollback();
                                throw ex;
                            }
                        }
                        
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static void Update(Presupuestos varia, PresupuestosEstados presupuestoEstado)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var viejo = context.Presupuestos.FirstOrDefault(x => x.Pres_Id == varia.Pres_Id);

                        context.Entry(viejo).CurrentValues.SetValues(varia);

                        // Creo el estado nuevo
                        if (presupuestoEstado != null)
                            context.PresupuestosEstados.Add(presupuestoEstado);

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
                        var valor = (from p in context.Presupuestos where p.Pres_Id == id select p).FirstOrDefault();
                        context.Presupuestos.Remove(valor);

                        // Elimino los estados
                        var estados = (from p in context.PresupuestosEstados where p.Pres_Id == id select p).ToList();
                        context.PresupuestosEstados.RemoveRange(estados);

                        // Elimino los items
                        var items = (from p in context.PresupuestosItems where p.Pres_Id == id select p).ToList();
                        context.PresupuestosItems.RemoveRange(items);

                        // Elimino los totales
                        var totales = (from p in context.PresupuestosTotales where p.Pres_Id == id select p).ToList();
                        context.PresupuestosTotales.RemoveRange(totales);

                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static List<Presupuestos> rpt_PresupuestosEstados(int anio)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.Presupuestos
                                    .Include("Clasificadores")
                                    .Include("Clientes")
                                where p.Pres_AA == anio
                                select p).OrderByDescending(x => x.Pres_AA).ThenByDescending(x => x.Pres_Numero).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static rpt_PresupuestoEncabezadoReturnModel rpt_PresupuestosEncabezado(int presId, int opcion)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.rpt_PresupuestoEncabezado(presId, opcion)
                                select p).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
                }
            }

            public static List<rpt_PresupuestoItemsReturnModel> rpt_PresupuestoItems(int presId, int opcion)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.rpt_PresupuestoItems(presId, opcion)
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
                }
            }

            public static List<rpt_PresupuestoPieReturnModel> rpt_PresupuestoPie(int presId)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.rpt_PresupuestoPie(presId)
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
                }
            }
        }
    }
}
