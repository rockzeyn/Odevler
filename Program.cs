using System;
using System.Windows.Forms;
using MeowTris.UI;

namespace MeowTris
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MenuForm());
        }
    }
}