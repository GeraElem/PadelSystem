using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    namespace DataAccess
    {
        public static class AsientosDetallesRepository
        {
            public static List<AsientosDetalles> GetList(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.AsientosDetalles
                                .Include("PlandeCuentas")
                                where p.Asi_Id == id
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema no se pudo obtener la información.");
                }
            }

            public static List<AsientosDetalles> GetListByCuenta(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.AsientosDetalles.Include("Asientos")
                                where p.PC_Id == id
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
                }
            }

            public static List<AsientosDetalles> GetByPC(int id)
            {
                try
                {
                    using (var context = Utiles.ContextoLocal())
                    {
                        return (from p in context.AsientosDetalles.Include("PlandeCuentas")
                                where p.PC_Id == id
                                select p).ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw Catcher.Catchear(ex, "Hubo un problema, no se pudo obtener la información.");
                }
            }
        }
    }
}
