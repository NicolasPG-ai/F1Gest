using System;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Persistence;
using F1Gest.Services;

namespace F1GestGUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var context = new F1GestDbContext())
            {
                IDAL dal = new EntityFrameworkDAL(context);

                IF1GestService service = new F1GestService(dal);

                // Inicializar la BD si todavía no hay campeonatos
                if (!dal.GetAll<F1Championship>().Any())
                {
                    service.DBInitialization();
                }

                Application.Run(new MainForm(service));
            }
        }
    }
}