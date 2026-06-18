using System;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Media;
using UCENMLAES.Models;
using UCENMLAES.Controllers;
using System.IO;

namespace UCENMLAES.Views
{
    public partial class AddEditPersonPage : ContentPage
    {
        private readonly DatabaseServices _db = new DatabaseServices();
        private Personas _persona;
        private readonly bool _isNew;

        public AddEditPersonPage(Personas persona = null)
        {
            InitializeComponent();

            if (persona == null)
            {
                _isNew = true;
                _persona = new Personas
                {
                    fechaNac = DateTime.Now
                };
            }
            else
            {
                _isNew = false;
                _persona = persona;
            }

            NombreEntry.Text = _persona.nombre;
            ApellidoEntry.Text = _persona.apellido;
            FechaNacPicker.Date = _persona.fechaNac;
            CorreoEntry.Text = _persona.correo;
            TelefonoEntry.Text = _persona.telefono;

            // Mostrar la fotografía si existe
            if (!string.IsNullOrWhiteSpace(_persona.FotoBase64))
            {
                try
                {
                    byte[] bytes = Convert.FromBase64String(_persona.FotoBase64);

                    FotoImage.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
                }
                catch
                {
                    // Si la imagen está dañada no hace nada
                }
            }
        }

        // Seleccionar fotografía desde la galería
        private async void OnSeleccionarFoto(object sender, EventArgs e)
        {
            try
            {
                FileResult foto = await MediaPicker.Default.PickPhotoAsync();

                if (foto == null)
                    return;

                using Stream stream = await foto.OpenReadAsync();
                using MemoryStream ms = new MemoryStream();

                await stream.CopyToAsync(ms);

                byte[] bytes = ms.ToArray();

                _persona.FotoBase64 = Convert.ToBase64String(bytes);

                FotoImage.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "Aceptar");
            }
        }

        // Tomar fotografía con la cámara
        private async void OnTomarFoto(object sender, EventArgs e)
        {
            try
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    await DisplayAlert("Error", "La cámara no está disponible.", "Aceptar");
                    return;
                }

                FileResult foto = await MediaPicker.Default.CapturePhotoAsync();

                if (foto == null)
                    return;

                using Stream stream = await foto.OpenReadAsync();
                using MemoryStream ms = new MemoryStream();

                await stream.CopyToAsync(ms);

                byte[] bytes = ms.ToArray();

                _persona.FotoBase64 = Convert.ToBase64String(bytes);

                FotoImage.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "Aceptar");
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            _persona.fechaNac = (DateTime) FechaNacPicker.Date;
            _persona.nombre = NombreEntry.Text ?? string.Empty;
            _persona.apellido = ApellidoEntry.Text ?? string.Empty;
            _persona.correo = CorreoEntry.Text ?? string.Empty;
            _persona.telefono = string.IsNullOrWhiteSpace(TelefonoEntry.Text)
                ? null
                : TelefonoEntry.Text;

            // Validar teléfono duplicado
            if (!string.IsNullOrWhiteSpace(_persona.telefono))
            {
                var lista = await _db.ObtenerListaPersonas();

                bool existe = lista.Any(p =>
                    p.telefono == _persona.telefono &&
                    p.Id != _persona.Id);

                if (existe)
                {
                    await DisplayAlert(
                        "Error",
                        "El teléfono ya está en uso por otra persona.",
                        "OK");

                    return;
                }
            }

            if (_isNew)
                await _db.InsertPerson(_persona);
            else
                await _db.UpdatePerson(_persona);

            if (Navigation.ModalStack.Count > 0 &&
                Navigation.ModalStack[^1] == this)
            {
                await Navigation.PopModalAsync();
            }
            else
            {
                await Navigation.PopAsync();
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            if (Navigation.ModalStack.Count > 0 &&
                Navigation.ModalStack[^1] == this)
            {
                await Navigation.PopModalAsync();
            }
            else
            {
                await Navigation.PopAsync();
            }
        }
    }
}