using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace UCENMLAES.Models
{
    public class Personas
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string nombre { get; set; } = string.Empty;
        public string apellido { get; set; } = string.Empty;
        public DateTime fechaNac { get; set; }
        public string correo { get; set; } = string.Empty;

        [Unique]
        public string? telefono { get; set; }
        [Ignore]
        public string FullName => string.IsNullOrWhiteSpace(apellido) ? nombre : $"{nombre} {apellido}";
    }
}
