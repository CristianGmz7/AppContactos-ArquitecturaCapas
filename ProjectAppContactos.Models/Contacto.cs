using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAppContactos.Models
{
    public class Contacto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Telefono { get; set; } = "";
        public DateTime? FechaNacimiento { get; set; }
        public DateTime FechaRegistro { get; set; } //lo genera automaticamente la DB segun configuracion
    }
}
