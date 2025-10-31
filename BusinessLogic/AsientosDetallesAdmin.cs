using System.Globalization;
using DataAccess;
using DataAccess.Repositories.DataAccess;

namespace BusinessLogic
{
    public static class AsientosDetallesAdmin
    {
        public static List<AsientosDetalles> GetList(int id)
        {
            try
            {
                return AsientosDetallesRepository.GetList(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListJson(int id)
        {
            try
            {
                return AsientosDetallesRepository.GetList(id).Select(per =>
                    new
                    {
                        id = per.AsiDet_Id,
                        debe = per.AsiDet_DebeHaber.Trim() == "D" ? per.AsiDet_Imp.ToString() : "",
                        haber = per.AsiDet_DebeHaber.Trim() == "H" ? per.AsiDet_Imp.ToString() : "",
                        cuenta = per.PlandeCuentas.PC_Cuenta + " - " + per.PlandeCuentas.PC_Nombre,
                        cuentaId = per.PC_Id,
                        importe = per.AsiDet_Imp,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static object GetListByCuentaJson(int id)
        {
            try
            {
                return AsientosDetallesRepository.GetListByCuenta(id).Select(per =>
                    new
                    {
                        fecha = per.Asientos.Asi_Fecha.ToString("dd/MM/yyyy"),
                        numero = per.Asientos.Asi_Nro,
                        descripcion = per.Asientos.Asi_Desc ?? "",
                        debe = per.AsiDet_DebeHaber.Trim() == "D" ? per.AsiDet_Imp.ToString() : "",
                        haber = per.AsiDet_DebeHaber.Trim() == "H" ? per.AsiDet_Imp.ToString() : "",
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}