using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using DataAccess;

namespace BusinessLogic
{
    public static class AlertasAdmin
    {
        public static object GetListJson()
        {
            try
            {
                return AlertasRepository.GetList().Select(per =>
                    new
                    {
                        id = per.Aler_Id,
                        nombre = per.Aler_Nombre ?? "",
                        detalle = per.Aler_Detalle ?? "",
                        dias = per.Aler_Dias,
                        activo = per.Aler_Activo ? "SI" : "NO",
                        usuarios = per.AlertasUsuarios.Count
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Alertas Get(int id)
        {
            try
            {
                return AlertasRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Update(Alertas model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                var original = AlertasRepository.Get(model.Aler_Id);
                model.Aler_Nombre = original.Aler_Nombre;
                model.Aler_Detalle = original.Aler_Detalle;

                AlertasRepository.Update(model);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static void InsertUsuario(AlertasUsuarios model)
        {
            try
            {
                model.AudFecha = DateTime.Now;

                AlertasRepository.InsertUsuario(model);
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
                AlertasRepository.DeleteUsuario(id);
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
                return AlertasRepository.GetListUsuarios(id).Select(
                        per =>
                            new
                            {
                                id = per.AlerUsu_Id,
                                usuario = per.SegUsu.Per.NombreCompleto
                            }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListAlertasJson()
        {
            try
            {
                //obtengo el usuario logueado
                var SegUsuId = 1 /*SeguridadUsuariosAdmin.GetValorToken("SegUsuId")*/;


                var listaAlertas = AlertasRepository.GetAlertas(SegUsuId, "").Select(per =>
                    new
                    {
                        area = per.Area,
                        texto = per.Texto,
                        cantidad = per.Cantidad
                    }).ToList();

                return listaAlertas;
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListAlertasDetallesJson(string area)
        {
            try
            {
                //obtengo el usuario logueado
                var SegUsuId = 1 /*SeguridadUsuariosAdmin.GetValorToken("SegUsuId")*/;

                var listaAlertas = AlertasRepository.GetAlertas(SegUsuId, area).Select(per =>
                    new
                    {
                        id = per.Id != null ? (int)per.Id : 0,
                        prefijo = per.Prefijo,
                        url = /*System.Configuration.ConfigurationManager.AppSettings["Url"] + */per.URL,
                        fechaAlerta = Convert.ToDateTime(per.Fecha),
                        fechaAlertaString = per.Fecha,
                        //textoCorto = per.Texto,
                        texto = per.Texto,
                        dato = per.Dato,
                        datoTitulo = per.Area,
                        //datos para grilla
                        area = per.Area,
                        //usuario = per.Usuario,
                    }).ToList();

                return listaAlertas.OrderByDescending(x => x.fechaAlerta).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }


        public static bool HayAlertas()
        {
            try
            {
                //obtengo el usuario logueado
                var SegUsuId = 1 /*SeguridadUsuariosAdmin.GetValorToken("SegUsuId")*/;

                var alertaSP = AlertasRepository.GetAlertas(SegUsuId, "");
                if (alertaSP.Count > 0)
                    return true;

                return false;
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static void DesestimarAlerta(int id, string origen)
        {
            try
            {
                switch (origen)
                {

                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
