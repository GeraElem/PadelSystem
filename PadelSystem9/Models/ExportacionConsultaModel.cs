using DataAccess;
using System.Data;

namespace Gepeto9.Models
{
    public class ExportacionConsultaModel
    {
        public string Query { set; get; }
        public DataTable QueryResultado { set; get; }
        public List<Dic_Campos> Filtros { set; get; }

        public string TipoArchivo { set; get; }
        public string Nombre { set; get; }
        public int Id { set; get; }
    }
}
