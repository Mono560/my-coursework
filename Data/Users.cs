using System;
using Электронная_система_центра_ремонта_компьютерной_техники;

namespace Электронная_система_центра_ремонта_компьютерной_техники.Data
{
    public static class Users
    {
        public static bool LoginExists(string login) =>
            Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM Users WHERE Login = $login", ("$login", login))) > 0;

        public static bool CheckPassword(string login, string password) =>
            Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM Users WHERE Login = $login AND Password = $password",
                ("$login", login),
                ("$password", PasswordHasher.Hash(password)))) == 1;

        public static string? GetFullName(string login) =>
            Db.Scalar("SELECT FullName FROM Users WHERE Login = $login", ("$login", login)) as string;

        public static string? GetRole(string login) =>
            Db.Scalar("SELECT Role FROM Users WHERE Login = $login", ("$login", login)) as string;

        public static void Add(string fullName, string phone, string login, string password,
            string role = Roles.Client) =>
            Db.Execute(
                "INSERT INTO Users (FullName, Phone, Login, Password, Role) " +
                "VALUES ($fullName, $phone, $login, $password, $role)",
                ("$fullName", fullName),
                ("$phone", phone),
                ("$login", login),
                ("$password", PasswordHasher.Hash(password)),
                ("$role", role));
    }
}
