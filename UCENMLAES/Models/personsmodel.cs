using SQLite;
using Microsoft.Maui.Controls;
using System;
using System.IO;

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

        // NUEVO CAMPO
        public string? FotoBase64 { get; set; }

        [Ignore]
        public string FullName =>
            string.IsNullOrWhiteSpace(apellido)
                ? nombre
                : $"{nombre} {apellido}";

        // Esta propiedad solo sirve para mostrar la imagen
        [Ignore]
        public ImageSource FotoImage
        {
            get
            {
                if (string.IsNullOrWhiteSpace(FotoBase64))
                    return "dotnet_bot.png";

                try
                {
                    byte[] bytes = Convert.FromBase64String(FotoBase64);

                    return ImageSource.FromStream(() => new MemoryStream(bytes));
                }
                catch
                {
                    return "dotnet_bot.png";
                }
            }
        }
    }
}