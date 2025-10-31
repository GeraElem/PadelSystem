using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class UtilesAdmin
    {
        public static SqlConnection GetConnection()
        {
            return DataAccess.Utiles.GetConnection();
        }
    }
}
