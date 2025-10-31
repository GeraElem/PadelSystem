using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using DataAccess;
using DataAccess.Repositories;

namespace BusinessLogic
{
    public static class ClientesAdmin
    {
        public static List<Clientes> GetList()
        {
            try
            {
                return ClientesRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson()
        {
            try
            {
                return ClientesRepository.GetList().OrderBy(x => x.Personas.NombreCompleto).Select(per =>
                    new
                    {
                        id = per.Per_Id,
                        idCliente = per.Cli_Id,
                        nombreAlias = per.NombreCompleto,
                        cuit = per.Personas.Cuit,
                        telefono = per.Personas.Per_Telefono ?? "",
                        mail = per.Personas.Per_MAIL ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Clientes Get(int id)
        {
            try
            {
                return ClientesRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Clientes GetByPerId(int id)
        {
            try
            {
                return ClientesRepository.GetByPerId(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Clientes model, string email)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.Cli_Id > 0)
                {
                    ClientesRepository.Update(model);
                }
                else
                {
                    PersonasContactos personasContactos = null;
                    if (!string.IsNullOrEmpty(email))
                    {

                        personasContactos = new PersonasContactos {
                            Per_Id = model.Per_Id,
                            PerCon_Det = email,
                            PerCon_Act = true,
                            PerDom_Marca = true,
                            Clas_ConTip_Id = ClasificadoresRepository.Get("EMA", "Contactos Tipos").Clas_Id,
                            PerCon_Obs = "Creado desde creación de Cliente",
                            AudFecha = model.AudFecha,
                            AudUser = model.AudUser, 
                        };
                    }
                    
                    ClientesRepository.Insert(model, personasContactos);
                }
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
                ClientesRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }


        public static object GetClientesComboJson()
        {
            try
            {
                return ClientesRepository.GetList().Select(per =>
                    new
                    {
                        id = per.Cli_Id,
                        text = per.Personas.Per_Ape,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

    }
}
