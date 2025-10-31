
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public static class EmpleadosRepository
    {

        public static Empleados GetByPerId(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Empleados
                            .Include("Personas")
                            where p.Per_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }
        public static List<Empleados> GetListActivos()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Empleados
                            .Include("Personas")
                            where p.Emp_FechaBaja == null 
                        select p).OrderByDescending(x => x.Emp_FechaAlta).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
        
        public static List<Empleados> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Empleados
                                .Include("Personas")
                            select p).OrderByDescending(x=> x.Emp_FechaAlta).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Empleados> GetList(string palabra)
        {
            using (var context = Utiles.ContextoLocal())
            {
                int doc;
                int.TryParse(palabra, out doc);

                return (from p in context.Empleados.Include("Personas")
                        where (p.Personas.Per_Ape.Contains(palabra) ||
                        (doc > 0 ? p.Personas.Per_Cuil_Doc == doc : p.Personas.Per_Cuil_Doc == null)) &&
                        p.Emp_FechaBaja == null
                        select p).ToList();
            }
        }

        /*public static List<Empleados> GetList(string palabra, bool perFisica)
        {
            using (var context = Utiles.ContextoLocal())
            {
                int doc;
                int.TryParse(palabra, out doc);

                return (from p in context.Empleados
                        where p.Personas.Per_Ape.Contains(palabra) ||
                        (doc > 0 ? p.Personas.Per_Cuil_Doc == doc : p.Personas.Per_Cuil_Doc == null) &&
                            p.Personas.Per_PerFis == perFisica
                        select p).ToList();
            }
        }*/

        public static List<Empleados> GetList(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Empleados
                                    .Include("Personas")
                            where p.Emp_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información");
            }
        }

        public static Empleados Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Empleados
                                .Include("Personas")                      
                            where p.Emp_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Empleados GetEmpleadoByPersona(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Empleados
                            where p.Per_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Update(Empleados varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.Empleados.FirstOrDefault(x => x.Emp_Id == varia.Emp_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);
                    
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueEmpleadosPersonas"))
                    throw new Exception("Esa persona ya se encuentra cargada como empleado.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(Empleados varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Empleados.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueEmpleadosPersonas"))
                    throw new Exception("Esa persona ya se encuentra cargada como empleado.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(Empleados varia,
            SeguridadUsuarios usuario, List<SeguridadUsuariosPaginas> listaSegUsuariosPaginas)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Empleados.Add(varia);

                    if (usuario != null)
                    {
                        context.SeguridadUsuarios.Add(usuario);

                        if (listaSegUsuariosPaginas != null && listaSegUsuariosPaginas.Any())
                            context.SeguridadUsuariosPaginas.AddRange(listaSegUsuariosPaginas);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null
                    && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("uniqueEmpleadosPtoVta"))
                    throw new Exception("Ya existe un vendedor con ese punto de venta asignado.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
