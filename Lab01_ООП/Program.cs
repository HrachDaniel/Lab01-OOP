using System;
using System.Windows.Forms;

namespace Lab01_ООП
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FfrmLab1());
        }
    }
}