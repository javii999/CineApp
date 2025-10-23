using Microsoft.Maui.Controls;
using CineApp.VistaModelos;

namespace CineApp.Vistas
{
    public partial class Consulta : ContentPage
    {
        // El constructor AHORA recibe el ViewModel inyectado (DI)
        public Consulta(PeliculasVistaModelo viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // CRÍTICO: Forzar la recarga de los filtros cada vez que se navega a Consulta
            if (BindingContext is PeliculasVistaModelo viewModel)
            {
                viewModel.CargarListaFiltro();
            }
        }
    }
}



