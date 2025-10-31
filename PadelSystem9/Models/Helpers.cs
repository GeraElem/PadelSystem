using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;
using Utiles = DataAccess.Utiles;

namespace Gepeto9.Models
{
    public class Helpers
    {
        /// <summary>
        /// FUNCTION FOR EXPORT TO EXCEL
        /// </summary>
        /// <param name="dataTable"></param>
        /// <param name="worksheetName"></param>
        /// <param name="saveAsLocation"></param>
        /// <returns></returns>
        public DataTable ConvertToDataTable<T>(IList<T> data)
        {
            PropertyDescriptorCollection properties =
               TypeDescriptor.GetProperties(typeof(T));
            var table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
            {
                if (prop.PropertyType.Name.Contains("String")
                    || prop.PropertyType.Name.Contains("DateTime")
                    || prop.PropertyType.Name.Contains("Boolean")
                     || prop.PropertyType.Name.Contains("Int32"))
                    table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }
            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                {
                    if (prop.PropertyType.Name.Contains("String")
                    || prop.PropertyType.Name.Contains("DateTime")
                    || prop.PropertyType.Name.Contains("Boolean")
                     || prop.PropertyType.Name.Contains("Int32"))
                        row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }
            return table;

        }

        /// <summary>
        /// FUNCTION FOR EXPORT TO EXCEL
        /// </summary>
        /// <param name="dataTable"></param>
        /// <param name="worksheetName"></param>
        /// <param name="saveAsLocation"></param>
        /// <returns></returns>
        public string ConvertDataToHtml(System.Data.DataTable data)
        {
            var sb = new StringBuilder();
            sb.Append("<table>");
            sb.Append("<th>");

            foreach (DataColumn col in data.Columns)
            {
                sb.Append("<td>");
                sb.Append(col.ColumnName);
                sb.Append("</td>");
            }

            sb.Append("</th>");


            for (int i = 0; i < data.Rows.Count; i++)
            {

                sb.Append("<tr>");
                foreach (DataColumn col in data.Columns)
                {
                    sb.Append("<td>");

                    sb.Append(data.Rows[i][col].ToString());

                    sb.Append("</td>");
                }
                sb.Append("</tr>");
            }
            sb.Append("</table>");
            return sb.ToString();
        }


        public DataSet GetComboData(string query)
        {
            try
            {
                var con = Utiles.GetConnection();
                con.Open();

                var dadapter = new SqlDataAdapter();
                dadapter.SelectCommand = new SqlCommand(query, con);
                var data = new DataSet();
                dadapter.Fill(data);
                con.Close();

                data.Tables[0].Columns[1].ColumnName = "Text";
                data.Tables[0].Columns[0].ColumnName = "Id";

                // Determinar si la primera fila de "Text" es una fecha válida
                string firstRowText = data.Tables[0].Rows[0]["Text"].ToString();
                DateTime firstRowDate;
                bool isFirstRowDateTime = DateTime.TryParseExact(firstRowText, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out firstRowDate);

                // Ordenar el DataTable si la primera fila es DateTime
                if (isFirstRowDateTime)
                {
                    DataTable dtSorted = data.Tables[0].Clone(); // Clonar la estructura del DataTable original
                    var sortedRows = data.Tables[0].AsEnumerable().OrderByDescending(row => GetSortableValue(row["Text"]));
                    foreach (DataRow dr in sortedRows)
                    {
                        dtSorted.ImportRow(dr); // Importar filas ordenadas al nuevo DataTable
                    }
                    data.Tables.RemoveAt(0); // Eliminar el DataTable original del DataSet
                    data.Tables.Add(dtSorted); // Agregar el nuevo DataTable ordenado al DataSet
                }

                return data;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // Método auxiliar para obtener un valor ordenable
        private object GetSortableValue(object value)
        {
            DateTime dateValue;
            if (DateTime.TryParseExact(value.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue))
            {
                return dateValue;
            }
            return value; // Si no es una fecha válida, devolver el valor original
        }
    }
}