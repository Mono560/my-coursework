using Microsoft.Data.Sqlite;
using System.Windows;

namespace Электронная_система_центра_ремонта_компьютерной_техники
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                Db.Execute("""
                    CREATE TABLE IF NOT EXISTS Users(
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Phone TEXT,
                    Login TEXT NOT NULL UNIQUE,
                    Password Text NOT NULL
                    );  
                    """);
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Ошибка базы данных:\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}


