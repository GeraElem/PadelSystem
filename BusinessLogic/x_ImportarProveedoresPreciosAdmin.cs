using DataAccess.Repositories;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class x_ImportarProveedoresPreciosAdmin
    {
        public static List<x_ImportarProveedoresPrecios> GetList()
        {
            try
            {
                return x_ImportarProveedoresPreciosRepository.GetList();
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
                return x_ImportarProveedoresPreciosRepository.GetList().Select(per =>
                    new
                    {
                        id = per.x_ImpProvPrec_Id,
                        fecha = per.x_ImpProvPrec_Fecha.ToString("dd/MM/yyyy"),
                        archivoNombre = per.x_ImpProvPrec_ArchivoNombre,
                        columnaA = per.ColumnaA ?? "",
                        columnaB = per.ColumnaB ?? "",
                        columnaC = per.ColumnaC ?? "",
                        columnaD = per.ColumnaD ?? "",
                        columnaE = per.ColumnaE ?? "",
                        columnaF = per.ColumnaF ?? "",
                        columnaG = per.ColumnaG ?? "",
                        columnaH = per.ColumnaH ?? "",
                        columnaI = per.ColumnaI ?? "",
                        columnaJ = per.ColumnaJ ?? "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static void Insert(List<x_ImportarProveedoresPrecios> lista)
        {
            try
            {
                DateTime fechaHoraActual = DateTime.Now;

                foreach (var item in lista)
                {
                    item.x_ImpProvPrec_Fecha = fechaHoraActual;
                }

                x_ImportarProveedoresPreciosRepository.Insert(lista);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
