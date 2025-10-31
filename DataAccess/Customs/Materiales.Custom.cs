using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public partial class Materiales
    {
        public string NombreCompleto
        {
            get { return Mat_Nombre + " - " + Mat_Descripcion; }
        }

        public string UnidadMedidaFromRubro_Descripcion()
        {
            
            if (RubrosSub != null && RubrosSub.UnidadesMedidas != null)
                return RubrosSub.UnidadesMedidas.UnidMed_Descripcion;
            else if (Rubros.UnidMed_Id != null && Rubros.UnidadesMedidas != null)
                return Rubros.UnidadesMedidas.UnidMed_Descripcion;
            else
                return string.Empty;
        }

        public UnidadesMedidas UnidadMedidaFromRubro_Objeto()
        {
            
            if (RubrosSub != null && RubrosSub.UnidadesMedidas != null)
                return RubrosSub.UnidadesMedidas;
            else if (Rubros.UnidMed_Id != null && Rubros.UnidadesMedidas != null)
                return Rubros.UnidadesMedidas;
            else
                return null;
        }
    }
}
