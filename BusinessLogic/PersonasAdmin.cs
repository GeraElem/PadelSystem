using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using BusinessLogic;
using DataAccess;
using DataAccess.Repositories;


namespace BusinessLogic
{
    public static class PersonasAdmin
    {
        public static List<Personas> GetList()
        {
            try
            {
                return PersonasRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Personas> GetList(bool perFisica)
        {
            try
            {
                return PersonasRepository.GetList(perFisica);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson(string perfil)
        {
            try
            {
                return PersonasRepository.GetListPerfiles(perfil).Select(per =>
                    new
                    {
                        id = per.Per_Id,
                        nombreCompleto = per.Per_Ape,
                        documento = per.Per_Cuil_Doc != null ? per.Cuit : "",
                        telefono = per.Per_Telefono ?? "",
                        mail = per.Per_MAIL ?? "",
                        estado = per.Clasificadores != null ? per.Clasificadores.Clas_Desc : "",
                        usu = per.SeguridadUsuarios_Per_Id.FirstOrDefault() != null,
                        prov = per.Proveedores.Count == 0 ? false : true,
                        provId = per.Proveedores.Count == 0 ? (int?)null : per.Proveedores.FirstOrDefault().Prov_Id,
                        cli = per.Clientes.Count == 0 ? false : true,
                        cliId = per.Clientes.Count == 0
                            ? 0
                            : per.Clientes.FirstOrDefault().Cli_Id,
                        emp = per.Empleados.Any(),
                        empId = per.Empleados.Any()
                            ? per.Empleados.FirstOrDefault().Emp_Id
                            : 0
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJsonPrestadores(string perfil)
        {
            try
            {
                return PersonasRepository.GetListPerfiles(perfil).Select(per =>
                    new
                    {
                        id = per.Per_Id,
                        nombreCompleto = per.Per_Ape + (!String.IsNullOrEmpty(per.Per_Alias) ? " / " + per.Per_Alias : ""),
                        cuit = per.Cuit ?? "",
                        telefonoFijo = per.Per_Telefono ?? "",
                        mail = per.Per_MAIL ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        /// <summary>
        /// Devuelve un json con personas que sean fisicas y no sean empleados, o que sean empleados con fechabaja
        /// </summary>
        /// <param name="perfil"></param>
        /// <returns></returns>
        //public static object GetListParaSerComisionistasComboJson()
        //{
        //    try
        //    {
        //        return PersonasRepository.GetListParaSerComisionistas().Select(per =>
        //            new
        //            {
        //                id = per.Per_Id,
        //                text = per.Per_Ape + (!String.IsNullOrEmpty(per.Per_Alias) ? " / " + per.Per_Alias : ""),
        //            }).ToList();
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}

        public static List<Personas> GetList(int id)
        {
            try
            {
                return PersonasRepository.GetList(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Personas> GetList(string q)
        {
            try
            {
                return PersonasRepository.GetList(q);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Personas GetByNombre(string q)
        {
            try
            {
                return PersonasRepository.GetByNombre(q);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Personas> GetList(string q, bool fisica)
        {
            try
            {
                return PersonasRepository.GetList(q, fisica);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Personas> GetListSinUsuarioAsignado()
        {
            try
            {
                return PersonasRepository.GetListSinUsuarioAsignado();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListParaSerEmpleadosComboJson()
        {
            try
            {
                return PersonasRepository.GetListParaSerEmpleados().Select(per =>
                    new
                    {
                        id = per.Per_Id,
                        text = per.Per_Ape + (!String.IsNullOrEmpty(per.Per_Alias) ? " / " + per.Per_Alias : ""),
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Personas> GetListParaSerEmpleadosCombo()
        {
            try
            {
                return PersonasRepository.GetListParaSerEmpleados();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Personas Get(int id)
        {
            try
            {
                return PersonasRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Personas Get(string cuit)
        {
            try
            {
                var codigo = cuit.Substring(0, 2);
                var numero = cuit.Substring(3, 8);
                var control = cuit.Substring(12, 1);
                return PersonasRepository.Get(Convert.ToInt32(codigo), Convert.ToInt32(numero), Convert.ToInt32(control));
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Personas model)
        {
            try
            {
                model.AudFecha = DateTime.Now;
                if (model.Per_PerFisica)
                    model.Per_Ape = model.Per_SoloApe.Trim() + " " + model.Per_SoloNom.Trim();
                else
                {
                    model.Per_Ape = model.Per_SoloApe.Trim();
                    model.Per_SoloNom = "";
                }

                if (model.Per_Id > 0)
                {
                    PersonasRepository.Update(model);
                }
                else
                {
                    PersonasRepository.Insert(model);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertAlta(Personas Personas, Clientes PersonasClientes, Proveedores Proveedores, SeguridadUsuarios Usuarios)
        {
            try
            {
                List<PersonasContactos> ListaPersonasContactos = new List<PersonasContactos>();
                List<PersonasDomicilios> ListaPersonasDomicilios = new List<PersonasDomicilios>();

                Personas.AudFecha = DateTime.Now;

                Personas.Per_SoloApe = Personas.Per_SoloApe.Trim().ToUpper();
                if (!String.IsNullOrEmpty(Personas.Per_SoloNom))
                    Personas.Per_SoloNom = Personas.Per_SoloNom.Trim().ToUpper();
                if (Personas.Per_PerFisica)
                    Personas.Per_Ape = Personas.Per_SoloApe + " " + Personas.Per_SoloNom;
                else
                {
                    Personas.Per_Ape = Personas.Per_SoloApe;
                    Personas.Per_SoloNom = "";
                }

                if (!string.IsNullOrEmpty(Personas.Per_Telefono))
                    ListaPersonasContactos.Add(new PersonasContactos
                    {
                        AudFecha = Personas.AudFecha,
                        AudUser = Personas.AudUser,
                        Clas_ConTip_Id = ClasificadoresRepository.Get("TEL", "Contactos Tipos").Clas_Id,
                        Per_Id = Personas.Per_Id,
                        Personas = Personas,
                        PerCon_Act = true,
                        PerCon_Det = Personas.Per_Telefono,
                        PerDom_Marca = true,
                    });

                if (!string.IsNullOrEmpty(Personas.Per_MAIL))
                    ListaPersonasContactos.Add(new PersonasContactos
                    {
                        AudFecha = Personas.AudFecha,
                        AudUser = Personas.AudUser,
                        Clas_ConTip_Id = ClasificadoresRepository.Get("EMA", "Contactos Tipos").Clas_Id,
                        Per_Id = Personas.Per_Id,
                        Personas = Personas,
                        PerCon_Act = true,
                        PerCon_Det = Personas.Per_MAIL,
                        PerDom_Marca = true,
                    });

                if (!string.IsNullOrEmpty(Personas.Per_Domicilio))
                    ListaPersonasDomicilios.Add(new PersonasDomicilios
                    {
                        AudFecha = DateTime.Now,
                        Clas_DomTip_Id = ClasificadoresRepository.Get("REAL", "Domicilios Tipos").Clas_Id,
                        Clas_LugNac_Id = (int)Personas.Clas_Localidad_Id,
                        Per_Id = Personas.Per_Id,
                        Personas = Personas,
                        PerDom_FecDes = DateTime.Now,
                        PerDom_Direccion = Personas.Per_Domicilio,
                        PerDom_Marca = true,
                        AudUser = Personas.AudUser,
                    });

                if (PersonasClientes != null)
                {
                    PersonasClientes.AudFecha = Personas.AudFecha;
                    PersonasClientes.AudUser = Personas.AudUser;
                    PersonasClientes.Per_Id = Personas.Per_Id;
                    PersonasClientes.Personas = Personas;
                }
                if (Proveedores != null)
                {
                    Proveedores.AudFecha = Personas.AudFecha;
                    Proveedores.AudUser = Personas.AudUser;
                    Proveedores.Per_Id = Personas.Per_Id;
                    Proveedores.Personas = Personas;
                }

                List<SeguridadUsuariosPaginas> listaSegUsuariosPaginas = new List<SeguridadUsuariosPaginas>();
                if (Usuarios != null)
                {
                    Usuarios.Per_Id = Personas.Per_Id;
                    Usuarios.Per = Personas;
                    Usuarios.Salt = BusinessLogic.Utiless.Security.GenerateSalt().ToString();
                    Usuarios.SegUsu_Pass = BusinessLogic.Utiless.Security.GetSHA512WithSalt(Personas.Per_Cuil_Doc.ToString().Trim(), Usuarios.Salt);

                    var paginas = SeguridadPaginasRepository.GetList();
                    foreach (var item in paginas)
                    {
                        listaSegUsuariosPaginas.Add(new SeguridadUsuariosPaginas
                        {
                            SegPagUsu_Alta = false,
                            SegPagUsu_Expo = false,
                            SegPagUsu_Ver = false,
                            SegPag_Id = item.SegPag_Id,
                            SegUsu_Id = Usuarios.SegUsu_Id,
                            SeguridadUsuarios = Usuarios
                        });
                    }
                }

                PersonasRepository.Insert(Personas,
                    ListaPersonasContactos,
                    ListaPersonasDomicilios,
                    PersonasClientes,
                    Proveedores,
                    Usuarios, listaSegUsuariosPaginas);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static void Delete(int id)
        {
            try
            {
                PersonasRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertApp(string nombre, string cuit, bool sexo, int carnet, bool chofer, string prontuario)
        {
            try
            {
                var Personas = new Personas();

                Personas.AudFecha = DateTime.Now;
                Personas.AudUser = 1;
                Personas.Per_Ape = nombre.Trim().ToUpper();
                Personas.Per_Cuil_Cod = Convert.ToInt32(cuit.Substring(0, 2));
                Personas.Per_Cuil_Doc = Convert.ToInt32(cuit.Substring(2, 8));
                Personas.Per_Cuil_Con = Convert.ToInt32(cuit.Substring(10, 1));
                Personas.Per_PerFisica = true;

                PersonasRepository.InsertApp(Personas);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Personas> GetListClientes()
        {
            try
            {
                return PersonasRepository.GetListClientes();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static List<Personas> GetListProveedores()
        {
            try
            {
                return PersonasRepository.GetListProveedores();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
