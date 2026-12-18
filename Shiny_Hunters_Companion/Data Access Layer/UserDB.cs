using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Shiny_Hunters_Companion
{
    public class UserDB
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\ShinyCompanion.accdb;";

        private OleDbConnection myConnection;
        private OleDbDataAdapter myDataAdapter;
        private OleDbCommandBuilder myCommandBuilder;

        public DataSet UserDataSet { get; set; }

        public UserDB()
        {
            UserDataSet = new DataSet("ShinyUserDB");
            myConnection = new OleDbConnection(connectionString);

        }

        private User GetUserFromRow(DataRow row)
        {
            return new User
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Username = row["Username"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                Salt = row["Salt"].ToString(),
                JoinDate = Convert.ToDateTime(row["JoinDate"])
            };
        }

        public User GetUserByUsername(string username)
        {
            string strSQL = "SELECT * FROM tblUsers";

            myDataAdapter = new OleDbDataAdapter(strSQL, myConnection);
            DataTable table = new DataTable();

            myDataAdapter.Fill(table);

            foreach (DataRow row in table.Rows)
            {
                if (row["Username"].ToString().Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    return GetUserFromRow(row);
                }
            }

            return null;
        }

        public bool RegisterUser(string username, string plainTextPassword)
        {
            if (GetUserByUsername(username) != null)
            {
                MessageBox.Show("Username already taken.");
                return false;
            }

            string salt = GenerateSalt();
            string hash = ComputeHash(plainTextPassword, salt);

            string strSQL = "SELECT * FROM tblUsers";

            myDataAdapter = new OleDbDataAdapter(strSQL, myConnection);
            myCommandBuilder = new OleDbCommandBuilder(myDataAdapter);

            myCommandBuilder.QuotePrefix = "[";
            myCommandBuilder.QuoteSuffix = "]";

            DataTable table = new DataTable();
            myDataAdapter.Fill(table);

            DataRow newRow = table.NewRow();
            newRow["Username"] = username;
            newRow["PasswordHash"] = hash;
            newRow["Salt"] = salt;
            newRow["JoinDate"] = DateTime.Now;

            table.Rows.Add(newRow);

            myDataAdapter.Update(table);

            return true;
        }

        public User VerifyLogin(string username, string plainTextPassword)
        {
            User user = GetUserByUsername(username);

            if (user == null)
            {
                return null; 
            }

            string checkHash = ComputeHash(plainTextPassword, user.Salt);

            if (checkHash == user.PasswordHash)
            {
                return user; 
            }
            else
            {
                return null; 
            }
        }

        private static string GenerateSalt()
        {
            byte[] saltBytes = new byte[32];
            using (var provider = RandomNumberGenerator.Create())
            {
                provider.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        private static string ComputeHash(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] combinedBytes = Encoding.UTF8.GetBytes(password + salt);
                byte[] hashBytes = sha256.ComputeHash(combinedBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}