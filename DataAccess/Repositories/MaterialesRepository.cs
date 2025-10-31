using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    namespace DataAccess
    {
        public static class MaterialesRepository
        {
            public static List<Materiales> GetList()
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {

                        return (from p in context.Materiales
                                .Include("MaterialesPrecios")
                                .Include("Rubros.UnidadesMedidas")
                                .Include("RubrosSub.UnidadesMedidas")
                                select p).OrderBy(x => x.Mat_Nombre).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            /// <summary>
            /// Obtiene una lista de materiales relacionados con un material dado,
            /// considerando que las relaciones pueden estar duplicadas con Mat_Id y Mat_Id2 invertidos.
            /// </summary>
            /// <param name="materialRelacionadoId">ID del material del cual se desean obtener sus materiales relacionados.</param>
            /// <returns>Lista de materiales relacionados, ordenados por nombre, sin duplicados.</returns>
            public static List<Materiales> GetListByMaterialRelacionado(int materialRelacionadoId)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        // 1. Traer todas las relaciones donde aparezca el material, sin importar si es Mat_Id o Mat_Id2
                        var relaciones = context.MaterialesRelacionados
                            .Where(mr => mr.Mat_Id == materialRelacionadoId || mr.Mat_Id2 == materialRelacionadoId)
                            .ToList();

                        // 2. Transformar todas las relaciones a pares ordenados (menor, mayor)
                        //    Esto permite tratar (4,10) y (10,4) como la misma relación
                        var paresUnicos = relaciones
                            .Select(mr =>
                                mr.Mat_Id < mr.Mat_Id2
                                ? new { A = mr.Mat_Id, B = mr.Mat_Id2 }
                                : new { A = mr.Mat_Id2, B = mr.Mat_Id })
                            .Distinct() // eliminar duplicados simétricos
                            .ToList();

                        // 3. Extraer el ID del otro material, distinto al materialRelacionadoId
                        var idsRelacionados = paresUnicos
                            .Select(p => p.A == materialRelacionadoId ? p.B : p.A)
                            .Distinct()
                            .ToList();

                        // 4. Buscar los materiales relacionados en la tabla Materiales y ordenarlos
                        return context.Materiales
                            .Where(m => idsRelacionados.Contains(m.Mat_Id))
                            .OrderBy(m => m.Mat_Nombre)
                            .ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
                }
            }

            public static List<Materiales> GetListBySubrubro_VistaCompleto(int subrubroId)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.Materiales
                                where p.RubSub_Id == subrubroId
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static List<Materiales> GetListSinAsociarProveedor(int id, int? materialId)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var result = (from p in context.Materiales
                                      where p.ProveedoresMateriales.Any(x => x.Prov_Id == id) == false
                                      select p).OrderBy(x => x.Mat_Nombre).ToList();

                        if (materialId != null)
                        {
                            result.Add((from p in context.Materiales
                                        where p.Mat_Id == materialId
                                        select p).FirstOrDefault());
                        }

                        return result;
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static List<Materiales> GetListByRubroOrSubrubro(int? rubroId, int? subrubroId)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        if (rubroId != null && subrubroId == null)
                            return (from p in context.Materiales
                                    where p.Rub_Id == rubroId.Value
                                    select p).ToList();

                        if (rubroId != null && subrubroId != null)
                            return (from p in context.Materiales
                                    where p.RubSub_Id == subrubroId.Value
                                    select p).ToList();

                        return (from p in context.Materiales
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static Materiales Get(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.Materiales
                                .Include("MaterialesMedidas")
                                .Include("MaterialesPrecios")
                                .Include("MaterialesRelacionados_Mat_Id")
                                .Include("PresupuestosItemsMateriales")
                                .Include("Rubros.UnidadesMedidas")
                                .Include("RubrosSub.UnidadesMedidas")
                                where p.Mat_Id == id
                                select p).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
                }
            }

            public static void Insert(Materiales varia)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        context.Materiales.Add(varia);
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
            }

            public static void Update(Materiales varia)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        var viejo = context.Materiales.FirstOrDefault(x => x.Mat_Id == varia.Mat_Id);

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
                        var valor = (from p in context.Materiales where p.Mat_Id == id select p).FirstOrDefault();
                        context.Materiales.Remove(valor);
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
