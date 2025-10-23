using CineApp.Modelos;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineApp.VistaModelos
{
    public class PeliculasVistaModelo : Notificador
    {
        public ObservableCollection<Pelicula> Peliculas { get; } = new();
        public ObservableCollection<string> ListaFiltroUnica { get; } = new();
        public ObservableCollection<Pelicula> PeliculasFiltradas { get; } = new();

        private Pelicula _peliculaActual = new();
        public Pelicula PeliculaActual
        {
            get => _peliculaActual;
            set
            {
                if (SetProperty(ref _peliculaActual, value))
                    ((Command)GuardarCommand).ChangeCanExecute();
            }
        }

        private Pelicula? _peliculaSeleccionada;
        public Pelicula? PeliculaSeleccionada
        {
            get => _peliculaSeleccionada;
            set => SetProperty(ref _peliculaSeleccionada, value);
        }

        private string? _filtroSeleccionado;
        public string? FiltroSeleccionado
        {
            get => _filtroSeleccionado;
            set
            {
                if (SetProperty(ref _filtroSeleccionado, value))
                    AplicarFiltro();
            }
        }

        // NUEVA PROPIEDAD para el texto dinámico del encabezado
        private string _textoFiltro = "Directores";
        public string TextoFiltro
        {
            get => _textoFiltro;
            set => SetProperty(ref _textoFiltro, value);
        }

        private bool _consultaPorDirector = true;
        public bool ConsultaPorDirector
        {
            get => _consultaPorDirector;
            set
            {
                if (SetProperty(ref _consultaPorDirector, value))
                {
                    if (value)
                    {
                        ConsultaPorProductora = false;
                        TextoFiltro = "Directores"; // ACTUALIZA EL TEXTO
                    }
                    CargarListaFiltro();
                    AplicarFiltro();
                }
            }
        }

        private bool _consultaPorProductora;
        public bool ConsultaPorProductora
        {
            get => _consultaPorProductora;
            set
            {
                if (SetProperty(ref _consultaPorProductora, value))
                {
                    if (value)
                    {
                        ConsultaPorDirector = false;
                        TextoFiltro = "Productoras"; // ACTUALIZA EL TEXTO
                    }
                    CargarListaFiltro();
                    AplicarFiltro();
                }
            }
        }

        public ICommand GuardarCommand { get; }
        public ICommand LimpiarCommand { get; }
        public ICommand SeleccionarImagenCommand { get; }

        public PeliculasVistaModelo()
        {
            GuardarCommand = new Command(GuardarPelicula, ValidarPelicula);
            LimpiarCommand = new Command(LimpiarCampos);
            SeleccionarImagenCommand = new Command(async () => await SeleccionarImagen());
        }

        private bool ValidarPelicula() =>
            !string.IsNullOrWhiteSpace(PeliculaActual.Titulo) &&
            !string.IsNullOrWhiteSpace(PeliculaActual.Director) &&
            !string.IsNullOrWhiteSpace(PeliculaActual.Productora) &&
            !string.IsNullOrWhiteSpace(PeliculaActual.ImagenRuta);

        private async void GuardarPelicula()
        {
            Peliculas.Add(new Pelicula
            {
                Titulo = PeliculaActual.Titulo,
                Director = PeliculaActual.Director,
                Productora = PeliculaActual.Productora,
                ImagenRuta = PeliculaActual.ImagenRuta
            });

            CargarListaFiltro();

            await Shell.Current.DisplayAlert("Éxito", $"Película '{PeliculaActual.Titulo}' guardada.", "OK");
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            PeliculaActual = new Pelicula();
            OnPropertyChanged(nameof(PeliculaActual));
            ((Command)GuardarCommand).ChangeCanExecute();
        }

        private async Task SeleccionarImagen()
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                FileTypes = FilePickerFileType.Images,
                PickerTitle = "Selecciona la portada de la película"
            });

            if (result != null)
            {
                PeliculaActual.ImagenRuta = result.FullPath;
                OnPropertyChanged(nameof(PeliculaActual));
                ((Command)GuardarCommand).ChangeCanExecute();
            }
        }

        public void CargarListaFiltro()
        {
            ListaFiltroUnica.Clear();
            PeliculasFiltradas.Clear();

            if (!Peliculas.Any()) return;

            IEnumerable<string> lista = ConsultaPorDirector
                ? Peliculas.Where(p => !string.IsNullOrWhiteSpace(p.Director)).Select(p => p.Director!)
                : Peliculas.Where(p => !string.IsNullOrWhiteSpace(p.Productora)).Select(p => p.Productora!);

            foreach (var item in lista.Distinct().OrderBy(i => i))
                ListaFiltroUnica.Add(item);

            FiltroSeleccionado = ListaFiltroUnica.FirstOrDefault();
        }

        private void AplicarFiltro()
        {
            PeliculasFiltradas.Clear();
            if (string.IsNullOrWhiteSpace(FiltroSeleccionado))
            {
                PeliculaSeleccionada = null;
                return;
            }

            IEnumerable<Pelicula> resultado = ConsultaPorDirector
                ? Peliculas.Where(p => p.Director == FiltroSeleccionado)
                : Peliculas.Where(p => p.Productora == FiltroSeleccionado);

            foreach (var p in resultado.OrderBy(p => p.Titulo))
                PeliculasFiltradas.Add(p);

            PeliculaSeleccionada = PeliculasFiltradas.FirstOrDefault();
        }
    }
}