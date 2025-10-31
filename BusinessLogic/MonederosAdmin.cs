using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class MonederosAdmin
    {
        public static List<Monederos> GetList()
        {
            try
            {
                return MonederosRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Monederos> GetListByMonedero(int monederoId, int tipoMonedaId)
        {
            try
            {
                return MonederosRepository.GetListByMonedero(monederoId, tipoMonedaId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static List<Monederos> GetListByMonederoDistinto(int monederoId, int tipoMonedaId, int segUsuId)
        {
            try
            {
                return MonederosRepository.GetListByMonederoDistinto(monederoId, tipoMonedaId, segUsuId);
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
                return MonederosRepository.GetList().Select(per =>
                {
                    var movimientosLista = BilletesMovimientosRepository.GetListByMonedero(per.Mon_Id);
                    return new
                    {
                        id = per.Mon_Id,
                        nombre = per.Mon_Nom ?? "",
                        tipo = per.Clasificadores.Clas_Desc,
                        tipoId = per.Clas_MoneTipo_Id,
                        fechaDesde = per.Mon_FechaDesde.ToString("dd/MM/yyyy"),
                        fechaHasta = per.Mon_FechaHasta.HasValue ? per.Mon_FechaHasta.Value.ToString("dd/MM/yyyy") : "",
                        tieneMovimientos = movimientosLista.Count(),
                        tieneSaldo = movimientosLista.Sum(x => x.BilMov_Total),
                        cuentaContable = per.PlandeCuentas != null ? per.PlandeCuentas.PC_Cuenta + " - " + per.PlandeCuentas.PC_Nombre : "",
                        cuentaContableId = per.PC_Id != null ? per.PC_Id : 0
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListSinFechaHastaJson()
        {
            try
            {
                return MonederosRepository.GetListSinFechaHasta().Select(per =>
                    new
                    {
                        id = per.Mon_Id,
                        nombre = per.Mon_Nom ?? "",
                        tipo = per.Clasificadores.Clas_Desc,
                        tipoId = per.Clas_MoneTipo_Id,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Monederos Get(int id)
        {
            try
            {
                return MonederosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Monederos Get()
        {
            try
            {
                return MonederosRepository.Get();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Monederos model, List<MonederosUsuarios> monederosUsuarios)
        {
            try
            {
                model.AudFecha = DateTime.Now;
                if (model.Mon_Id > 0)
                {
                    MonederosRepository.Update(model);
                }
                else
                {
                    foreach (var item in monederosUsuarios)
                    {
                        item.AudUser = model.AudUser;
                        item.AudFecha = model.AudFecha;
                        item.Monederos = model;
                    }
                    MonederosRepository.Insert(model, monederosUsuarios);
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
                MonederosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetMonederosDistintosJson(int id)
        {
            try
            {
                return MonederosRepository.GetMonederosDistintos(id).Select(per =>
                    new
                    {
                        id = per.Mon_Id,
                        text = per.Mon_Nom ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetMonederosAutorizadosJson(int segUsuId)
        {
            try
            {
                return MonederosRepository.GetListUsuariosAutorizados(segUsuId).Select(per =>
                    new
                    {
                        id = per.Mon_Id,
                        text = per.Monederos.Mon_Nom ?? "",
                        moneda = per.Monederos.Clasificadores.Clas_Desc,
                        tipoMonedaId = per.Monederos.Clas_MoneTipo_Id
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetMonederosAutorizadosTipoMonedaJson(int segUsuId, int tipoMoneda)
        {
            try
            {
                return MonederosRepository.GetListUsuariosAutorizadosTipoMoneda(segUsuId, tipoMoneda).Select(per =>
                    new
                    {
                        id = per.Mon_Id,
                        text = per.Monederos.Mon_Nom ?? "",
                        moneda = per.Monederos.Clasificadores.Clas_Desc,
                        tipoMonedaId = per.Monederos.Clas_MoneTipo_Id
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        #region Monedero Usuarios

        public static void InsertUsuario(MonederosUsuarios model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                MonederosRepository.InsertUsuario(model);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }


        public static void DeleteUsuario(int id)
        {
            try
            {
                MonederosRepository.DeleteUsuario(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListUsuariosJson(int id)
        {
            try
            {
                return MonederosRepository.GetListUsuarios(id).Select(
                    per =>
                        new
                        {
                            id = per.MonUsu_Id,
                            usuario = per.SegUsu.Per.NombreCompleto
                        }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<MonederosUsuarios> GetListAutorizados(int segUsuId)
        {
            try
            {
                return MonederosRepository.GetListUsuariosAutorizados(segUsuId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        #endregion
    }
}
