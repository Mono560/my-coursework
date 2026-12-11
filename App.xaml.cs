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
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL DEFAULT 'Клиент'
                    );
                    """);            
                
                var hasRole = Convert.ToInt64(Db.Scalar(
                    "SELECT COUNT(*) FROM pragma_table_info('Users') WHERE name = 'Role'")) > 0;
                if (!hasRole)
                    Db.Execute("ALTER TABLE Users ADD COLUMN Role TEXT NOT NULL DEFAULT 'Клиент'");
                Db.Execute("""
                    
                    CREATE TABLE IF NOT EXISTS Devices(
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    Type TEXT NOT NULL,
                    Model TEXT NOT NULL,
                    FOREIGN KEY (UserId) REFERENCES Users(Id)
                    );
                    
                    CREATE TABLE IF NOT EXISTS Requests(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Number INTEGER NOT NULL UNIQUE,
                        ClientId INTEGER NOT NULL,
                        DeviceId INTEGER NOT NULL,
                        Description TEXT NOT NULL,
                        Status TEXT NOT NULL DEFAULT 'Новая',
                        MasterId INTEGER,
                        ManagerReply TEXT,
                        MasterResult TEXT,
                        ReturnReason TEXT,
                        DeclineReason TEXT,
                        CreatedAt TEXT NOT NULL,
                        AssignedAt TEXT,
                        CompletedAt TEXT,
                        FOREIGN KEY (ClientId) REFERENCES Users(Id),
                        FOREIGN KEY (DeviceId) REFERENCES Devices(Id),
                        FOREIGN KEY (MasterId) REFERENCES Users(Id)
                    );

                    CREATE TABLE IF NOT EXISTS RequestHistory(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        RequestId INTEGER NOT NULL,
                        Status TEXT NOT NULL,
                        Comment TEXT,
                        ChangedAt TEXT NOT NULL,
                        FOREIGN KEY (RequestId) REFERENCES Requests(Id)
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
