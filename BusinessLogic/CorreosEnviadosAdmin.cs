using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class CorreosEnviadosAdmin
    {
        public static List<CorreosEnviados> GetList(DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                return CorreosEnviadosRepository.GetList(fechaDesde, fechaHasta);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            try
            {
                return CorreosEnviadosRepository.GetList(fechaDesde, fechaHasta).Select(per =>
                    new
                    {
                        id = per.CorEnv_Id,
                        fecha = per.CorEnv_Fecha.ToString("dd/MM/yyyy HH:mm"),
                        origen = per.CorEnv_Origen,
                        destino = per.CorEnv_Destino,
                        asunto = per.CorEnv_Asunto,
                        cuerpo = per.CorEnv_Cuerpo,
                        tipo = per.CorEnv_Tipo,
                        observaciones = per.CorEnv_Obs ?? "",
                        cliId = per.Cli_Id,
                        provId = per.Prov_Id,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static CorreosEnviados Get(int id)
        {
            try
            {
                return CorreosEnviadosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(CorreosEnviados model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                if (model.CorEnv_Id > 0)
                {
                    CorreosEnviadosRepository.Update(model);
                }
                else
                {
                    CorreosEnviadosRepository.Insert(model);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertRange(List<CorreosEnviados> listaCorreosEnviados)
        {
            try
            {
                foreach (var model in listaCorreosEnviados)
                {
                    model.AudFecha = DateTime.Now;
                }

                CorreosEnviadosRepository.Insert(listaCorreosEnviados);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<CorreosEnviados> GetListByCliente(int idCliente)
        {
            try
            {
                return CorreosEnviadosRepository.GetListByCliente(idCliente);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static object GetListByClienteJson(int idCliente)
        {
            try
            {
                return CorreosEnviadosRepository.GetListByCliente(idCliente).Select(per =>
                    new
                    {
                        id = per.CorEnv_Id,
                        fecha = per.CorEnv_Fecha.ToString("dd/MM/yyyy HH:mm"),
                        origen = per.CorEnv_Origen,
                        destino = per.CorEnv_Destino,
                        asunto = per.CorEnv_Asunto,
                        cuerpo = per.CorEnv_Cuerpo,
                        tipo = per.CorEnv_Tipo,
                        observaciones = per.CorEnv_Obs ?? "",
                        cliId = per.Cli_Id,
                        provId = per.Prov_Id,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByProveedorJson(int idProveedor)
        {
            try
            {
                return CorreosEnviadosRepository.GetListByProveedor(idProveedor).Select(per =>
                    new
                    {
                        id = per.CorEnv_Id,
                        fecha = per.CorEnv_Fecha.ToString("dd/MM/yyyy HH:mm"),
                        origen = per.CorEnv_Origen,
                        destino = per.CorEnv_Destino,
                        asunto = per.CorEnv_Asunto,
                        cuerpo = per.CorEnv_Cuerpo,
                        tipo = per.CorEnv_Tipo,
                        observaciones = per.CorEnv_Obs ?? "",
                        cliId = per.Cli_Id,
                        provId = per.Prov_Id,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

    }
}
