using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;
using UCENMLAES.Controllers;
using UCENMLAES.Models;

namespace UCENMLAES.Views
{
    public partial class Listar_Personas : ContentPage
    {
        private readonly DatabaseServices _db = new DatabaseServices();
        private readonly PersonsController _controller;
        private readonly ObservableCollection<Models.Personas> _persons;

        public Listar_Personas()
        {
            InitializeComponent();
            _controller = new PersonsController();
            _persons = new ObservableCollection<Models.Personas>();
            personsCollection.ItemsSource = _persons;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadPersonsAsync();
        }

        private async System.Threading.Tasks.Task LoadPersonsAsync()
        {
            try
            {
                refreshView.IsRefreshing = true;
                _persons.Clear();
                var list = (await _controller.GetAllAsync()).OrderBy(p => p.FullName).ToList();
                foreach (var p in list)
                    _persons.Add(p);
            }
            finally
            {
                refreshView.IsRefreshing = false;
            }
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new AddEditPersonPage());
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
     
            if (sender is CollectionView cv)
                cv.SelectedItem = null;
        }

        private async void OnEditInvoked(object sender, EventArgs e)
        {
            if (sender is SwipeItem si && si.BindingContext is Models.Personas persona)
            {
      
                await Navigation.PushAsync(new AddEditPersonPage(persona));
            }
        }

        private async void OnDeleteInvoked(object sender, EventArgs e)
        {
            if (sender is SwipeItem si && si.BindingContext is Models.Personas persona)
            {
                var confirm = await DisplayAlert("Confirmar", $"¿Eliminar {persona.nombre} {persona.apellido}?", "Sí", "No");
                if (confirm)
                {
                    await _controller.DeleteAsync(persona);
                    await LoadPersonsAsync();
                }
            }
        }

        private async void OnEditButtonClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is Personas persona)
                await Navigation.PushAsync(new AddEditPersonPage(persona));
        }

        private async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is Personas persona)
            {
                var confirm = await DisplayAlert("Confirmar", $"¿Eliminar {persona.nombre}?", "Sí", "No");
                if (confirm) { await _controller.DeleteAsync(persona); await LoadPersonsAsync(); }
            }
        }
    }
}
