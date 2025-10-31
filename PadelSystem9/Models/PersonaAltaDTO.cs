using DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace Gepeto9.Models
{
    public class PersonaAltaDto
    {
        public Personas Personas { get; set; }
        public Clientes? Clientes { get; set; }
        public Proveedores? Proveedores { get; set; }
        public SeguridadUsuarios? Usuarios { get; set; }
    }
}
