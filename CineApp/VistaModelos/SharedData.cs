using CineApp.VistaModelos;

namespace CineApp
{
    
    public static class SharedData
    {
        
        private static PeliculasVistaModelo _sharedViewModel = new PeliculasVistaModelo();

        public static PeliculasVistaModelo SharedViewModel
        {
            get { return _sharedViewModel; }
        }
    }
}
