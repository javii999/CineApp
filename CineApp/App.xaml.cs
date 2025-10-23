using Microsoft.Maui;
using Microsoft.Maui.Controls;
using System;

namespace CineApp
{
    public partial class App : Application
    {
        // Exponer el ServiceProvider para poder resolver dependencias desde cualquier parte
        public static IServiceProvider Services { get; set; } = null!;

        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}
