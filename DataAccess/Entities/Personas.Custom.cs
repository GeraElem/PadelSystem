using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public partial class Personas
    {
        public string NombreCompleto
        {
            get { return (!string.IsNullOrEmpty(Per_SoloApe) ? Per_SoloApe : Per_Ape) + " " + Per_SoloNom + (!string.IsNullOrEmpty(Per_Alias) ? " - " + Per_Alias : ""); }
        }

        public string DocumentoNombre
        {
            get { return Per_Cuil_Doc + " - " + Per_SoloApe + " " + Per_SoloNom; }
        }

        public string Cuit
        {
            get { return Per_Cuil_Cod + "-" + Per_Cuil_Doc.ToString().PadLeft(8,'0') + "-" + Per_Cuil_Con; }
        }

        public string CuitNombre
        {
            get { return Cuit + " - " + Per_SoloApe + " " + Per_SoloNom; }
        }
    }
}
