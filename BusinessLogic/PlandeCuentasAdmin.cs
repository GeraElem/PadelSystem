using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.Models;

namespace BusinessLogic
{
    public static class PlandeCuentasAdmin
    {
        public static List<PlandeCuentas> listaPlan { set; get; }

        public static List<PlandeCuentas> GetList()
        {
            try
            {
                return PlandeCuentasRepository.GetList();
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
                return PlandeCuentasRepository.GetList().Select(per =>
                    new
                    {
                        id = per.PC_Id,
                        nombre = per.PC_Nombre,
                        numero = per.PC_Nro,
                        padre = per.PlandeCuentas1.PC_Nombre,
                        padreId = per.PC_Padre,
                        ultimoNivel = per.PC_UltNivel ? "SI" : "NO",
                        fechaDesde = per.PC_FechaDesde.ToString("dd/MM/yyyy"),
                        fechaHasta = per.PC_FechaHasta.HasValue ? per.PC_FechaHasta.Value.ToString("dd/MM/yyyy") : "",
                        desagregado = per.PC_Desagregado,
                        cuenta = per.PC_Cuenta,
                        observaciones = per.PC_Observaciones ?? "",
                        puedeEditar = per.AsientosDetalles.Any() /*&& per.AsientosAutomaticosDetalles.Count == 0*/
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static PlandeCuentas Get(int id)
        {
            try
            {
                return PlandeCuentasRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static int Ultimo()
        {
            try
            {
                return PlandeCuentasRepository.Ultimo(null);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void InsertOrUpdate(PlandeCuentas model, List<DesagregadosModel> desagregados)
        {
            try
            {
                var listaDesagregados = new List<PlandeCuentas>();
                //var listaAsientosAutomaticosDetalles = new List<AsientosAutomaticosDetalles>();
                model.AudFecha = DateTime.Now;
                if (model.PC_Id > 0)
                {
                    #region Update

                    //verifico si estoy dando de baja la cuenta
                    if (model.PC_FechaHasta.HasValue)
                    {
                        //tiene niveles inferiores deben estar dados de baja también
                        var nivelesInferiores = PlandeCuentasRepository.GetListHijos(model.PC_Id).Where(x => !x.PC_FechaHasta.HasValue).ToList();
                        if (nivelesInferiores.Count > 0)
                            throw new Exception("No puede dar de baja la cuenta ya que tiene cuentas dependientes aún activas.");
                        /*
                        var asientos = AsientosDetallesRepository.GetByPC(model.PC_Id);
                        var debe = asientos.Where(x => x.AsiDet_DebeHaber == "D").Sum(x => x.AsiDet_Imp);
                        var haber = asientos.Where(x => x.AsiDet_DebeHaber == "H").Sum(x => x.AsiDet_Imp);
                        if (debe != haber)
                            throw new Exception("No puede dar de baja la cuenta ya que tiene saldo de diferencia.");

                        var automaticos = AsientosAutomaticosDetallesRepository.GetByPC(model.PC_Id).Where(x => x.AsientosAutomaticos.AsiAut_Activo).ToList();
                        if (automaticos.Count > 0)
                            throw new Exception("No puede dar de baja la cuenta ya que tiene asientos automáticos activos.");
                        */
                    }

                    var original = PlandeCuentasRepository.Get(model.PC_Id);
                    model.PC_UltNivel = original.PC_UltNivel;

                    PlandeCuentasRepository.Update(model);
                    #endregion
                }
                else
                {
                    //verifico que tenga padre
                    if (model.PC_Padre != null)
                    {
                        var padre = PlandeCuentasRepository.Get((int)model.PC_Padre);

                        //verifico que ese padre no sea un Desagregado
                        if (!string.IsNullOrEmpty(padre.PC_Desagregado))
                            throw new Exception("No puede cargarle esa cuenta como padre ya que es una cuenta con Desagregado.");
                    }

                    /*
                    //si es una cuenta con desagregados
                    if (desagregados != null)
                    {
                        var asientosAutomaticos = AsientosAutomaticosRepository.GetListByCuenta(padre.PC_Cuenta);

                        var otro = new PlandeCuentas();
                        foreach (var item in desagregados)
                        {
                            otro = new PlandeCuentas
                            {
                                PC_Desagregado = model.PC_Desagregado,
                                PC_UltNivel = true,
                                AudFecha = model.AudFecha,
                                AudUser = model.AudUser,
                                PC_FechaDesde = model.PC_FechaDesde,
                                PC_Nombre = model.PC_Nombre + " - " + item.Descripcion,
                                PC_Cuenta = padre.PC_UltNivel ? item.Cuenta.Substring(0, item.Cuenta.LastIndexOf('.')) + "." + item.Nro : padre.PC_Cuenta + "." + item.Nro,
                                PC_Nro = item.Nro,
                                PC_Padre = model.PC_Padre,
                                PC_Observaciones = model.PC_Observaciones
                            };

                            if (model.PC_Desagregado == "PROVEEDORES")
                                otro.Pro_Id = item.Id;
                            if (model.PC_Desagregado == "CUENTA BANCARIA")
                                otro.CueBan_Id = item.Id;
                            if (model.PC_Desagregado == "VEHÍCULOS")
                                otro.Veh_Id = item.Id;
                            if (model.PC_Desagregado == "EMPLEADOS")
                                otro.Emp_Id = item.Id;
                            if (model.PC_Desagregado == "FORMAS DE PAGO")
                                otro.Clas_ForPag_Id = item.Id;
                            if (model.PC_Desagregado == "IMPUESTOS")
                                otro.Clas_Impuestos_Id = item.Id;
                            if (model.PC_Desagregado == "RUBROS")
                                otro.Clas_Rubros_Id = item.Id;
                            if (model.PC_Desagregado == "CLIENTES")
                                otro.Cli_Id = item.Id;
                            if (model.PC_Desagregado == "ASOCIADOS")
                                otro.Emp_Id = item.Id;

                            listaDesagregados.Add(otro);

                            foreach (var asiAut in asientosAutomaticos)
                            {
                                listaAsientosAutomaticosDetalles.Add(new AsientosAutomaticosDetalles
                                {
                                    AudUser = model.AudUser,
                                    AudFecha = model.AudFecha,
                                    AsiAutDet_DebeHaber = asiAut.AsientosAutomaticosDetalles.FirstOrDefault(i => i.PlandeCuentas.PlandeCuentas2.PC_Cuenta == padre.PC_Cuenta).AsiAutDet_DebeHaber,
                                    PlandeCuentas = otro,
                                    AsiAut_Id = asiAut.AsiAut_Id
                                });
                            }
                        }

                        //si ya existe el nivel OTros no lo agrego
                        if (padre.PlandeCuentas1.FirstOrDefault(x => x.PC_Nro == 0) == null)
                        {
                            otro = new PlandeCuentas
                            {
                                PC_Desagregado = model.PC_Desagregado,
                                PC_UltNivel = true,
                                AudFecha = model.AudFecha,
                                AudUser = model.AudUser,
                                PC_FechaDesde = model.PC_FechaDesde,
                                PC_Nombre = model.PC_Nombre + " - Otros",
                                PC_Cuenta = padre.PC_Cuenta + ".99",
                                PC_Nro = 0,
                                PC_Padre = model.PC_Padre,
                                PC_Observaciones = model.PC_Observaciones
                            };

                            listaDesagregados.Add(otro);

                            //verifico si hay asientos automaticos creados que tengan este nivel de cuenta
                            foreach (var item in asientosAutomaticos)
                            {
                                listaAsientosAutomaticosDetalles.Add(new AsientosAutomaticosDetalles
                                {
                                    AudUser = model.AudUser,
                                    AudFecha = model.AudFecha,
                                    AsiAutDet_DebeHaber = item.AsientosAutomaticosDetalles.FirstOrDefault(i => i.PlandeCuentas.PlandeCuentas2.PC_Cuenta == padre.PC_Cuenta).AsiAutDet_DebeHaber,
                                    PlandeCuentas = otro,
                                    AsiAut_Id = item.AsiAut_Id
                                });
                            }
                        }
                    }
                    else
                    {
                        model.PC_Cuenta = model.PC_Cuenta.Substring(0, model.PC_Cuenta.LastIndexOf('.')) + "." + model.PC_Nro;
                    }
                    */
                    model.PC_UltNivel = true;
                    PlandeCuentasRepository.Insert(model, listaDesagregados/*, listaAsientosAutomaticosDetalles*/);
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
                PlandeCuentasRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetPlanCuenta(int? id, string palabra, int? idPropio)
        {
            var list = id != null ? PlandeCuentasRepository.GetListByTablaAndPreviousId((int)id, palabra, idPropio) : PlandeCuentasRepository.GetList(palabra, idPropio);
            return
                list
                    .Select(x => new { id = x.PC_Id, text = x.PC_Nombre, cuenta = x.PC_Cuenta, ultimo = PlandeCuentasRepository.Ultimo(x.PC_Id), ultimoNivel = x.PC_UltNivel })
                    .ToList();
        }

        public static object GetPlanCuenta()
        {
            try
            {
                return GenerarMenuPadreSelect();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetPlanCuentaAsientos()
        {
            try
            {
                return GenerarMenuPadreAsientos();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetPlanCuentaAsientosAutomaticos()
        {
            try
            {
                return GenerarMenuPadreAsientosAutomaticos();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListCascade(int id)
        {
            try
            {
                var tope = false;
                var list = new List<PlandeCuentas>();

                while (tope == false)
                {
                    var clasi = PlandeCuentasRepository.Get(id);

                    list.Add(clasi);

                    if (clasi.PC_Padre == null)
                        tope = true;
                    else
                        id = (int)clasi.PC_Padre;
                }
                return list.Select(x => new { id = x.PC_Id, text = x.PC_Nombre, cuenta = x.PC_Cuenta, ultimo = PlandeCuentasRepository.Ultimo(x.PC_Id) })
                                .Reverse()
                                .ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
        public static object GenerarMenuPadreAsientosAutomaticos()
        {
            try
            {
                listaPlan = new List<PlandeCuentas>();
                var lista = PlandeCuentasRepository.GetList();

                foreach (var dr in lista)
                {
                    if (dr.PC_Padre == null)
                    {
                        listaPlan.Add(dr);

                        GenerarMenu(lista, dr);
                    }
                }

                return listaPlan.Select(per =>
                    new
                    {
                        id = per.PC_Id,
                        text = per.PC_Cuenta + " - " + per.PC_Nombre,
                        cuenta = per.PC_Cuenta,
                        numero = per.PC_Nro,
                        ultimo = UltimoNro(lista, per.PC_Id),
                        padre = per.PC_Padre,
                        disabled = !per.PC_UltNivel && per.PlandeCuentas2.Count(x => x.PlandeCuentas2.Count > 0) > 0
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GenerarMenuPadreAsientos()
        {
            try
            {
                listaPlan = new List<PlandeCuentas>();
                var lista = PlandeCuentasRepository.GetList();

                foreach (var dr in lista)
                {
                    if (dr.PC_Padre == null)
                    {
                        listaPlan.Add(dr);

                        GenerarMenu(lista, dr);
                    }
                }

                return listaPlan.Select(per =>
                    new
                    {
                        id = per.PC_Id,
                        text = per.PC_Cuenta + " - " + per.PC_Nombre,
                        cuenta = per.PC_Cuenta,
                        numero = per.PC_Nro,
                        ultimo = UltimoNro(lista, per.PC_Id),
                        disabled = !per.PC_UltNivel
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GenerarMenuPadreSelect()
        {
            try
            {
                listaPlan = new List<PlandeCuentas>();
                var lista = PlandeCuentasRepository.GetList();

                foreach (var dr in lista)
                {
                    if (dr.PC_Padre == null)
                    {
                        listaPlan.Add(dr);

                        GenerarMenu(lista, dr);
                    }
                }

                return listaPlan.Select(per =>
                    new
                    {
                        id = per.PC_Id,
                        text = per.PC_Cuenta + " - " + per.PC_Nombre,
                        cuenta = per.PC_Cuenta,
                        numero = per.PC_Nro,
                        ultimo = UltimoNro(lista, per.PC_Id),
                        ultimoNivel = per.PC_UltNivel,
                        ultimoNumeroHijo = per.PlandeCuentas2.Count > 0 ? per.PlandeCuentas2.Max(i => i.PC_Nro) : 0,
                        disabled = !per.PC_UltNivel //!String.IsNullOrEmpty(per.PC_Desagregado)// || per.PlandeCuentas1.Count > 0
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static int UltimoNro(List<PlandeCuentas> lista, int id)
        {
            try
            {
                var algo = lista.OrderByDescending(x => x.PC_Nro).FirstOrDefault(x => x.PC_Padre == id);
                return algo != null ? algo.PC_Nro + 1 : 1;
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GenerarMenuPadre()
        {
            try
            {
                listaPlan = new List<PlandeCuentas>();
                var lista = PlandeCuentasRepository.GetList();

                foreach (var dr in lista)
                {
                    if (dr.PC_Padre == null)
                    {
                        listaPlan.Add(dr);

                        GenerarMenu(lista, dr);
                    }
                }

                return listaPlan.Select(per =>
                        new
                        {
                            id = per.PC_Id,
                            nombre = per.PC_Nombre,
                            numero = per.PC_Nro,
                            padre = per.PlandeCuentas1 != null ? per.PlandeCuentas1.PC_Nombre : "",
                            padreId = per.PC_Padre != null ? per.PC_Padre.ToString() : "",
                            ultimoNivel = per.PC_UltNivel ? "SI" : "NO",
                            fechaDesde = per.PC_FechaDesde.ToString("dd/MM/yyyy"),
                            fechaHasta = per.PC_FechaHasta.HasValue ? per.PC_FechaHasta.Value.ToString("dd/MM/yyyy") : "",
                            desagregado = per.PC_Desagregado ?? "",
                            cuenta = per.PC_Cuenta,
                            observaciones = per.PC_Observaciones ?? "",
                            puedeEditar = per.AsientosDetalles.Any() == false && /*per.AsientosAutomaticosDetalles.Count == 0 &&*/ per.PlandeCuentas2.Count == 0,
                            puedeEliminar = per.AsientosDetalles.Any() == false && /*per.AsientosAutomaticosDetalles.Count == 0 &&*/ per.PlandeCuentas2.Count == 0,
                            proveedor = per.Pro_Id != null,
                            banco = per.CueBan_Id != null,
                            formaPago = per.Clas_ForPag_Id != null,
                            impuesto = per.Clas_Impuestos_Id != null,
                            rubro = per.Clas_Rubros_Id != null,
                            cliente = per.Cli_Id != null,
                            vehiculo = per.Veh_Id != null,
                            empleado = per.Emp_Id != null,
                            movimientos = per.AsientosDetalles.Count > 0,
                            ajusteInflacion = per.PC_Inflacion
                        }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void GenerarMenu(List<PlandeCuentas> list, PlandeCuentas clas)
        {
            foreach (var dr in list)
            {
                if (dr.PC_Padre == clas.PC_Id)
                {
                    listaPlan.Add(dr);

                    GenerarMenu(list, dr);
                }
            }
        }
    }
}
