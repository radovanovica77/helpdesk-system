using System;
using System.Windows.Forms;

namespace HelpdeskSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Inicijalizuje WinForms okruženje (DPI, stilovi, fontovi)
            ApplicationConfiguration.Initialize();

            // Pokreće aplikaciju i otvara početnu formu
            Application.Run(new FormPrijava());
        }
    }
}
