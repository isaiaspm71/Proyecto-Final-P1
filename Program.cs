using System;
using System.Windows.Forms;

namespace Final_Inventario
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Aquí decides qué formulario se abre primero
            Application.Run(new Menu()); // ← Usa el formulario principal que conecta a los demás
        }
    }
}
