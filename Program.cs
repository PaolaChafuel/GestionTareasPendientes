using GestionTareasPendientes.Vistas;

namespace GestionTareasPendientes
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frm_Inicio());
        }
    }
}
