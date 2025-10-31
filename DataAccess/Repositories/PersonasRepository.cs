using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public static class PersonasRepository
    {
        public static List<Personas> GetList()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Personas
                            .Include("Clasificadores")
                            .Include("Clientes")
                            select p).OrderBy(x => x.Per_Ape).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        /// <summary>
        /// Devuelve las personas que NO son clientes
        /// </summary>
        /// <returns></returns>
        public static List<Personas> GetListClientes()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Personas
                            .Include("Clasificadores")
                            where p.Clientes.Count() == 0
                            select p).OrderBy(x => x.Per_Ape).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
        public static List<Personas> GetListProveedores()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Personas
                            .Include("Clasificadores")
                            where p.Proveedores.Count() == 0
                            select p).OrderBy(x => x.Per_Ape).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Personas> GetList(bool perFisica)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Personas
                                .Include("Clasificadores")
                                .Include("Empleados")

                            where p.Per_PerFisica == perFisica
                            select p).OrderBy(x => x.Per_Ape).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Personas> GetListPerfiles(string perfil)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    List<Personas> lista = null;
                    switch (perfil)
                    {
                        case "CLI":
                            lista = (from p in context.Personas.Include("Clasificadores")
                                    .Include("Clientes")
                                    .Include("Empleados")
                                    .Include("Proveedores")
                                    .Include("SeguridadUsuarios")
                                    .Include("SeguridadUsuarios_Per_Id")
                                     where p.Clientes.Count() > 0
                                     select p).ToList();
                            break;
                        case "PROV":
                            lista = (from p in context.Personas.Include("Clasificadores")
                                    .Include("Clientes")
                                    .Include("Empleados")
                                    .Include("Proveedores")
                                    .Include("SeguridadUsuarios_Per_Id")
                                     where p.Proveedores.Count() > 0
                                     select p).ToList();
                            break;
                        case "USU":
                            lista = (from p in context.Personas.Include("Clasificadores")
                                    .Include("Clientes")
                                    .Include("Empleados")
                                    .Include("Proveedores")
                                    .Include("SeguridadUsuarios_Per_Id")
                                     where p.SeguridadUsuarios_Per_Id.FirstOrDefault() != null
                                     select p).ToList();
                            break;
                        case "EMP":
                            lista = (from p in context.Personas.Include("Clasificadores")
                                    .Include("Clientes")
                                    .Include("Empleados")
                                    .Include("Proveedores")
                                    .Include("SeguridadUsuarios_Per_Id")
                                     where p.Empleados.Any()
                                     select p).ToList();
                            break;
                        default:
                            lista = (from p in context.Personas.Include("Clasificadores")
                                    .Include("Clientes")
                                    .Include("Empleados")
                                    .Include("Proveedores")
                                    .Include("SeguridadUsuarios_Per_Id")
                                     select p).ToList();
                            break;
                    }
                    return lista;
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }


        public static List<Personas> GetList(string palabra)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    int doc;
                    int.TryParse(palabra, out doc);

                    return (from p in context.Personas
                            where p.Per_Ape.Contains(palabra) ||
                            p.Per_Cuil_Doc == doc
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Personas GetByNombre(string palabra)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Personas
                            where p.Per_Ape == palabra.ToUpper()
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Personas> GetList(string palabra, bool perFisica)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    int doc;
                    int.TryParse(palabra, out doc);

                    return (from p in context.Personas
                            where (p.Per_Ape.Contains(palabra) ||
                                        p.Per_Cuil_Doc == doc) && p.Per_PerFisica == perFisica
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static List<Personas> GetListParaSerEmpleados()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Personas
                                .Include("Clasificadores")
                                .Include("Empleados")
                            where p.Per_PerFisica == true &&
                                (p.Empleados.Count == 0)
                            select p).OrderBy(x => x.Per_SoloApe).ThenBy(x => x.Per_SoloNom).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
            }
        }

        public static List<Personas> GetList(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Personas
                            where p.Per_Id == id
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }
        public static List<Personas> GetListSinUsuarioAsignado()
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Personas
                            where p.SeguridadUsuarios_Per_Id.FirstOrDefault() == null && p.Per_PerFisica
                            select p).ToList();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Personas Get(int codigo, int numero, int control)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Personas
                            where p.Per_Cuil_Cod == codigo && p.Per_Cuil_Doc == numero && p.Per_Cuil_Con == control
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static Personas Get(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    return (from p in context.Personas
                                .Include("Clientes")
                                .Include("Empleados")
                                .Include("PersonasDomicilios")
                                .Include("PersonasContactos")
                                .Include("PersonasDocumentos")
                                .Include("Proveedores")
                                .Include("SeguridadUsuarios_Per_Id")
                            where p.Per_Id == id
                            select p).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información");
            }
        }

        public static void Update(Personas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var viejo = context.Personas.FirstOrDefault(x => x.Per_Id == varia.Per_Id);

                    context.Entry(viejo).CurrentValues.SetValues(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniquePersonasDoc"))
                    throw new Exception("Ya existe ese número de documento asignado a una persona.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(Personas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Personas.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniquePersonasDoc"))
                    throw new Exception("Ya existe ese número de documento asignado a una persona.");
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueCarnet"))
                    throw new Exception("Ya existe ese número de carnet asignado a una persona.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Insert(Personas varia, List<PersonasContactos> contacto,
            List<PersonasDomicilios> domicilio,
            Clientes cliente, Proveedores proveedor,
            SeguridadUsuarios usuario, List<SeguridadUsuariosPaginas> listaSegUsuariosPaginas)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Personas.Add(varia);

                    if (contacto.Count > 0)
                        context.PersonasContactos.AddRange(contacto);

                    if (domicilio != null)
                        context.PersonasDomicilios.AddRange(domicilio);

                    if (cliente != null)
                        context.Clientes.Add(cliente);

                    if (proveedor != null)
                        context.Proveedores.Add(proveedor);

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
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniquePersonasDoc"))
                    throw new Exception("Ya existe ese número de documento asignado a una persona.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void Delete(int id)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    var valor = (from p in context.Personas where p.Per_Id == id select p).FirstOrDefault();

                    // Elimino los PersonasContactos
                    var contactos = (from p in context.PersonasContactos where p.Per_Id == id select p).ToList();
                    context.PersonasContactos.RemoveRange(contactos);

                    // Elimino los PersonasDomicilios
                    var domicilios = (from p in context.PersonasDomicilios where p.Per_Id == id select p).ToList();
                    context.PersonasDomicilios.RemoveRange(domicilios);

                    // Elimino los PersonasDocumentos
                    var documentos = (from p in context.PersonasDocumentos where p.Per_Id == id select p).ToList();
                    context.PersonasDocumentos.RemoveRange(documentos);

                    context.Personas.Remove(valor);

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
                            throw new Exception("No puede eliminar el lugar ya que tiene relación con otros registros.");
                    }
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
                }
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }

        public static void InsertApp(Personas varia)
        {
            try
            {
                using (var context = Utiles.ContextoLocal())
                {
                    context.Personas.Add(varia);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.InnerException != null && ex.InnerException.InnerException.Message.Contains("uniqueCarnet"))
                    throw new Exception("Ya existe ese número de carnet asignado a otra Persona.");
                throw Catcher.Catchear(ex, "Hubo un problema, no se pudo realizar la modificación.");
            }
        }
    }
}
