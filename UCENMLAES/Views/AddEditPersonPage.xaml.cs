using System;
using System.Linq;
using Microsoft.Maui.Controls;
using UCENMLAES.Models;
using UCENMLAES.Controllers;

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
                _persona = new Personas { fechaNac = DateTime.Now };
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
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            _persona.fechaNac = FechaNacPicker?.Date ?? DateTime.Now;

            _persona.nombre = NombreEntry.Text ?? string.Empty;
            _persona.apellido = ApellidoEntry.Text ?? string.Empty;
          
            _persona.correo = CorreoEntry.Text ?? string.Empty;
            _persona.telefono = string.IsNullOrWhiteSpace(TelefonoEntry.Text) ? null : TelefonoEntry.Text;

            if (!string.IsNullOrWhiteSpace(_persona.telefono))
            {
                var lista = await _db.ObtenerListaPersonas();
                bool existe = lista.Any(p => p.telefono == _persona.telefono && p.Id != _persona.Id);
                if (existe)
                {
                    await DisplayAlert("Error", "El teléfono ya está en uso por otra persona.", "OK");
                    return;
                }
            }

            if (_isNew)
                await _db.InsertPerson(_persona);
            else
                await _db.UpdatePerson(_persona);

            if (Navigation.ModalStack.Count > 0 && Navigation.ModalStack[^1] == this)
                await Navigation.PopModalAsync();
            else
                await Navigation.PopAsync();
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            if (Navigation.ModalStack.Count > 0 && Navigation.ModalStack[^1] == this)
                await Navigation.PopModalAsync();
            else
                await Navigation.PopAsync();
        }
    }
}