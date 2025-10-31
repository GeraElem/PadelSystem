using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using DataAccess;
using DataAccess.Repositories;
using DataAccess.Repositories.DataAccess;

namespace BusinessLogic
{
    public static class PresupuestosAdmin
    {
        public static List<Presupuestos> GetList()
        {
            try
            {
                return PresupuestosRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByEstadoJson(int clasEstadoId)
        {
            try
            {
                return PresupuestosRepository.GetListByEstado(clasEstadoId).Select(per =>
                    new
                    {
                        id = per.Pres_Id,
                        cliente = per.Clientes.Personas.NombreCompleto,
                        clienteId = per.Cli_Id,
                        año = per.Pres_AA,
                        numero = per.Pres_Numero,
                        fechaPresupuesto = per.Pres_FechaPresupuesto.ToString("dd/MM/yyyy"),
                        clasificadorEstado = per.Clasificadores.Clas_Desc,
                        clasificadorEstadoId = per.Clas_PresupuestoEstado_Id,
                        precioVentaFinal = (per.PresupuestosTotales.Any()
                            ? per.PresupuestosTotales.OrderByDescending(x => x.PresTot_Fecha).FirstOrDefault().CalculoPrecioVentaFinal
                            : 0).ToString("N2", CultureInfo.CreateSpecificCulture("en-US")),
                    }).ToList();
            }
            catch (Exception ex)
            {

                throw Catcher.Catchear(ex, "");
            }
        }

        public static Presupuestos Get(int id)
        {
            try
            {
                return PresupuestosRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static Presupuestos GetPersonalizado(int id, string[] joins)
        {
            try
            {
                return PresupuestosRepository.GetPersonalizado(id, joins);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static int GetNumeroParaAnio(int anio)
        {
            try
            {
                var lista = PresupuestosRepository.GetListPorAnio(anio);

                var numero = 0;
                if (lista.Any() == false)
                    numero = 1;
                else
                    numero = lista.Max(x => x.Pres_Numero) + 1;

                return numero;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(Presupuestos varia)
        {
            try
            {
                varia.AudFecha = DateTime.Now;

                var presupuestoEstado = new PresupuestosEstados
                {
                    Clas_PresupuestoEstado_Id = varia.Clas_PresupuestoEstado_Id,
                    AudFecha = varia.AudFecha,
                    AudUser = varia.AudUser,
                };

                if (varia.Pres_Id > 0)
                {
                    var presupuestoOriginal = PresupuestosRepository.Get(varia.Pres_Id);

                    // Solo inserto un nuevo estado si se cambio el estado del presupuesto
                    if (presupuestoOriginal.Clas_PresupuestoEstado_Id == varia.Clas_PresupuestoEstado_Id)
                        presupuestoEstado = null;
                    else
                        presupuestoEstado.Pres_Id = varia.Pres_Id;

                        PresupuestosRepository.Update(varia, presupuestoEstado);
                }
                else
                {
                    presupuestoEstado.Presupuestos = varia;
                    PresupuestosRepository.Insert(varia, presupuestoEstado);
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
                PresupuestosRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<Presupuestos> rpt_PresupuestosEstados(int presId)
        {
            try
            {
                return PresupuestosRepository.rpt_PresupuestosEstados(presId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static rpt_PresupuestoEncabezadoReturnModel rpt_PresupuestosEncabezado(int presId, int opcion)
        {
            try
            {
                return PresupuestosRepository.rpt_PresupuestosEncabezado(presId, opcion);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<rpt_PresupuestoItemsReturnModel> rpt_PresupuestoItems(int presId, int opcion)
        {
            try
            {
                return PresupuestosRepository.rpt_PresupuestoItems(presId, opcion);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static List<rpt_PresupuestoPieReturnModel> rpt_PresupuestoPie(int presId)
        {
            try
            {
                return PresupuestosRepository.rpt_PresupuestoPie(presId);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}