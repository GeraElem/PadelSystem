using DataAccess.Repositories.DataAccess;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Repositories;

namespace BusinessLogic
{
    public static class PresupuestosTextosAdmin
    {
        public static List<PresupuestosTextos> GetListByPresupuesto(int id)
        {
            try
            {
                return PresupuestosTextosRepository.GetListByPresupuesto(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static object GetListByPresupuestoJson(int id)
        {
            try
            {
                return PresupuestosTextosRepository.GetListByPresupuesto(id).Select(per =>
                    new
                    {
                        id = per.PresTexto_Id,
                        presupuestoId = per.Pres_Id,
                        texto = per.PresTexto_Texto,
                        dato = per.PresTexto_Dato,
                        orden = per.PresTexto_Orden,
                        activo = per.PresTexto_Activo ? "SI" : "NO",
                        permanente = per.PresTexto_Permanente,
                        observaciones = per.PresTexto_Obs ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListSinPresupuestoJson()
        {
            try
            {
                return PresupuestosTextosRepository.GetListSinPresupuesto().Select(per =>
                    new
                    {
                        id = per.PresTexto_Id,
                        presupuestoId = per.Pres_Id,
                        texto = per.PresTexto_Texto,
                        dato = per.PresTexto_Dato,
                        orden = per.PresTexto_Orden,
                        activo = per.PresTexto_Activo ? "SI" : "NO",
                        observaciones = per.PresTexto_Obs ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static PresupuestosTextos Get(int id)
        {
            try
            {
                return PresupuestosTextosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(PresupuestosTextos varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;

                if (varia.PresTexto_Id > 0)
                {
                    PresupuestosTextosRepository.Update(varia);
                }
                else
                {
                    PresupuestosTextosRepository.Insert(varia);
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
                PresupuestosTextosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void PasarAPermanentes(int id, int usuarioId)
        {
            try
            {
                DateTime audFecha = DateTime.Now;

                var textosSinPresupuestos = PresupuestosTextosRepository.GetListParaPasarAPermanente();

                List<PresupuestosTextos> lista = new List<PresupuestosTextos>();

                foreach (var item in textosSinPresupuestos)
                {
                    lista.Add(new PresupuestosTextos
                    {
                        Pres_Id = id,
                        PresTexto_Texto = item.PresTexto_Texto,
                        PresTexto_Dato = item.PresTexto_Dato,
                        PresTexto_Orden = item.PresTexto_Orden,
                        PresTexto_Obs = item.PresTexto_Obs,
                        PresTexto_Activo = item.PresTexto_Activo,
                        PresTexto_Permanente = true,
                        AudFecha = audFecha,
                        AudUser = usuarioId,
                    });
                }

                PresupuestosTextosRepository.Insert(lista);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
