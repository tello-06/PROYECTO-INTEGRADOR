using System;
using System.Windows.Forms;
using SIGLO360.Presentacion;

namespace SIGLO360
{
    internal static class Program
    {

        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                using (FrmLogin login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;     
                }

                Application.Run(new FrmPrincipal());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error y el programa se cerrará:\n\n" + ex.Message,
                                "SIGLO 360", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
