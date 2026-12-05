using System;
using System.Collections.Generic;
using System.Text;

namespace Электронная_система_центра_ремонта_компьютерной_техники.Data
{
    public static class Users
    {
        public static bool LoginExists(string login) =>
            Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM Users WHERE Login = $login", ("$login", login))) > 0;
        public static bool CheckPassword(string login, string password) =>
            Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM Users WHERE Login = $login AND Password = $password ", ("$login", login), 
                ("$password", PasswordHasher.Hash(password)))) == 1;
        public static string? GetFullName(string login) =>
            Db.Scalar("SELECT FullName FROM Users WHERE Login = $login", ("$login", login)) as string;
        public static void Add(string fullName,string phone,string login,string password) =>
             Db.Execute(
                    "INSERT INTO Users (FullName,Phone,Login,Password) " +
                    "VALUES ($fullName, $phone, $login, $password)",
                    ("$fullName", fullName),
                    ("$phone", phone),
                    ("$login", login),
                    ("$password", PasswordHasher.Hash(password)));
    }
}
