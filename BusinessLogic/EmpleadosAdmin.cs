using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class EmpleadosAdmin
    {
        public static List<Empleados> GetList()
        {
            try
            {
                return EmpleadosRepository.GetList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static object GetListActivosJson()
        {
            try
            {
                return EmpleadosRepository.GetListActivos().Select(per =>
                    new
                    {
                        id = per.Emp_Id,
                        empleado = per.Personas.NombreCompleto,
                        empleadoId = per.Emp_Id,
                        importe = 0,
                        observacion = "",
                        cargado = false,
                        legajo = per.Emp_Legajo != null ? Convert.ToInt32(per.Emp_Legajo) : 0
                    })/*.Where(i=>i.legajo > 0)*/.ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson(string perfil, bool activo)
        {
            try
            {
                return PersonasRepository.GetListPerfiles(perfil).Select(per =>
                    new
                    {
                        id = per.Empleados.FirstOrDefault().Emp_Id,
                        personaId = per.Per_Id,
                        persona = per.Per_Ape,
                        cuil = per.Per_Cuil_Cod.ToString() + "-" + per.Per_Cuil_Doc.ToString() + "-" + per.Per_Cuil_Con.ToString(),
                        telefono = per.Per_Telefono ?? "",
                        mail = per.Per_MAIL ?? "",
                        legajo = per.Empleados.FirstOrDefault().Emp_Legajo ?? "",
                        fechaDesde = per.Empleados.FirstOrDefault().Emp_FechaAlta.ToString("dd/MM/yyyy"),
                        fechaHasta = per.Empleados.FirstOrDefault().Emp_FechaBaja.HasValue ? per.Empleados.FirstOrDefault().Emp_FechaBaja.Value.ToString("dd/MM/yyyy") : "",
                        observaciones = per.Per_Obs ?? "",
                    }).OrderBy(x => x.persona).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Empleados Get(int id)
        {
            try
            {
                return EmpleadosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Empleados GetByPerId(int id)
        {
            try
            {
                return EmpleadosRepository.GetByPerId(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Empleados> GetListActivos()
        {
            try
            {
                return EmpleadosRepository.GetListActivos();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Empleados model, SeguridadUsuarios usuarios)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.Emp_Id > 0)
                {
                    EmpleadosRepository.Update(model);
                }
                else
                {
                    List<SeguridadUsuariosPaginas> listaSegUsuariosPaginas = new List<SeguridadUsuariosPaginas>();
                    if (usuarios != null)
                    {
                        usuarios.Per_Id = model.Per_Id;
                        //usuarios.Salt = Security.GenerateSalt().ToString();

                        var persona = PersonasRepository.Get(model.Per_Id);

                        //usuarios.SegUsu_Pass = Security.GetSHA512WithSalt(persona.Per_Cuil_Doc.ToString().Trim(), usuarios.Salt);

                        var paginas = SeguridadPaginasRepository.GetList();
                        foreach (var item in paginas)
                        {
                            listaSegUsuariosPaginas.Add(new SeguridadUsuariosPaginas
                            {
                                SegPagUsu_Alta = false,
                                SegPagUsu_Expo = false,
                                SegPagUsu_Ver = false,
                                SegPag_Id = item.SegPag_Id,
                                SegUsu_Id = usuarios.SegUsu_Id,
                            });
                        }
                    }

                    EmpleadosRepository.Insert(model, usuarios, listaSegUsuariosPaginas);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
