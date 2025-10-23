using Microsoft.Maui.Controls;
using CineApp.VistaModelos;

namespace CineApp.Vistas
{
    public partial class Alta : ContentPage
    {
        // El constructor AHORA recibe el ViewModel inyectado (DI)
        public Alta(PeliculasVistaModelo viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}


