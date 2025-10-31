using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public partial class Clientes
    {
        public string NombreCompleto
        {
            get {
                var personaNombreCompleto = Personas != null
                    ? Personas.NombreCompleto
                    : "";
                return Cli_NombreAlternativo != null 
                    ? personaNombreCompleto + " / " + Cli_NombreAlternativo 
                    : personaNombreCompleto; }
        }
    }
}
