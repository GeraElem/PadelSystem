using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

using DataAccess;
using Microsoft.Data.SqlClient;


namespace BusinessLogic
{
    public static class ExportacionesAdmin
    {
        public static List<Exportaciones> GetList()
        {
            try
            {
                return ExportacionesRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");

            }
        }

        public static List<Exportaciones> GetListByUsuario(int id)
        {
            try
            {
                var usuario = SeguridadUsuariosRepository.Get(id);

                // Si el usuario no es adminsitrador devuelvo solamente las exportaciones relacionasda al usuario
                if (!usuario.SeguridadRoles.SegRol_Descr.ToUpper().Contains("ADMIN"))
                    return ExportacionesRepository.GetListByUsuario(id);

                // Si el usuario es administrador devuelvo todas las exportaciones
                return ExportacionesRepository.GetList();
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");

            }
        }

        public static Exportaciones Get(int id)
        {
            try
            {
                return ExportacionesRepository.Get(id);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");

            }
        }

        public static void InsertOrUpdate(Exportaciones model)
        {
            try
            {
                model.AudFecha = DateTime.Now;
                if (model.Exp_Id > 0)
                {
                    var orig = ExportacionesRepository.Get(model.Exp_Id);
                    model.Exp_SQL = orig.Exp_SQL;
                    ExportacionesRepository.Update(model);
                }
                else
                {
                    ExportacionesRepository.Insert(model);
                }
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }

        public static DataTable GetData(string query)
        {
            var con = DataAccess.Utiles.GetConnection();
            con.Open();

            var dadapter = new SqlDataAdapter { SelectCommand = new SqlCommand(query, con) };
            var data = new DataSet();
            dadapter.Fill(data);
            con.Close();

            if (data.Tables.Count > 0)
                return data.Tables[0];

            return null;
        }

        public static bool GenerarInstruccion(int id, string instruccion)
        {
            try
            {
                return ExportacionesRepository.GenerarInstruccion(id,instruccion);
            }
            catch (Exception ex)
            {
                throw Catcher.Catchear(ex, "");
            }
        }
    }
}
