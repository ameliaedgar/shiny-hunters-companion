using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Windows.Forms;

namespace Shiny_Hunters_Companion.Data_Access_Layer
{
    public class UserPokedexDB
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\ShinyCompanion.accdb;";

        private OleDbConnection myConnection;
        private OleDbDataAdapter myDataAdapter;
        private OleDbCommandBuilder myCommandBuilder;

        public DataSet PokedexDataSet { get; set; }

        public UserPokedexDB()
        {
            PokedexDataSet = new DataSet("ShinyPokedexDB");
            myConnection = new OleDbConnection(connectionString);

        }

        public HashSet<int> GetCaughtPokemonIDs(int userID)
        {
            HashSet<int> caughtIds = new HashSet<int>();

            string strSQL = "SELECT * FROM tblUserPokedex";

            myDataAdapter = new OleDbDataAdapter(strSQL, myConnection);
            DataTable table = new DataTable();
            myDataAdapter.Fill(table);

            foreach (DataRow row in table.Rows)
            {
                if (Convert.ToInt32(row["UserID"]) == userID)
                {
                    caughtIds.Add(Convert.ToInt32(row["PokemonID"]));
                }
            }

            return caughtIds;
        }

        public void UpdateCaughtStatus(int userID, int pokemonID, bool isCaught)
        {
            string strSQL = "SELECT * FROM tblUserPokedex";

            myDataAdapter = new OleDbDataAdapter(strSQL, myConnection);
            myCommandBuilder = new OleDbCommandBuilder(myDataAdapter);

            myCommandBuilder.QuotePrefix = "[";
            myCommandBuilder.QuoteSuffix = "]";

            DataTable table = new DataTable();
            myDataAdapter.Fill(table);

            DataRow existingRow = null;

            foreach (DataRow row in table.Rows)
            {
                
                if (row.RowState != DataRowState.Deleted &&
                    Convert.ToInt32(row["UserID"]) == userID &&
                    Convert.ToInt32(row["PokemonID"]) == pokemonID)
                {
                    existingRow = row;
                    break;
                }
            }

            if (isCaught)
            {
                if (existingRow == null)
                {
                    DataRow newRow = table.NewRow();
                    newRow["UserID"] = userID;
                    newRow["PokemonID"] = pokemonID;
                    newRow["DateCaught"] = DateTime.Now.ToString(); // Or use DateTime object if column type permits

                    table.Rows.Add(newRow);
                }
            }
            else
            {
                if (existingRow != null)
                {
                    existingRow.Delete();
                }
            }

            myDataAdapter.Update(table);
        }
    }
}