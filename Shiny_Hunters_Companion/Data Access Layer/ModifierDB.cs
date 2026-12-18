using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Shiny_Hunters_Companion
{
    public class ModifierDB
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\ShinyCompanion.accdb;";

        private OleDbConnection myConnection;
        private OleDbDataAdapter myDataAdapter;

        public DataSet ModifierDataSet { get; set; }

        public ModifierDB()
        {
            ModifierDataSet = new DataSet("ShinyModifierDB");
            myConnection = new OleDbConnection(connectionString);

        }

        private PlayerModifier GetModifierFromRow(DataRow row)
        {
            return new PlayerModifier
            {
                ModifierID = Convert.ToInt32(row["ModifierID"]),
                ModifierName = row["ModifierName"].ToString(),
                OddsMultiplier = Convert.ToDouble(row["OddsMultiplier"]),
                Description = row["Description"].ToString()
            };
        }

        public List<PlayerModifier> GetAllModifiers()
        {
            List<PlayerModifier> results = new List<PlayerModifier>();

            string strSQL = @"
                SELECT * FROM tblModifiers 
                ORDER BY ModifierName";

            myDataAdapter = new OleDbDataAdapter(strSQL, myConnection);
            DataTable table = new DataTable();

            myDataAdapter.Fill(table);

            foreach (DataRow row in table.Rows)
            {
                results.Add(GetModifierFromRow(row));
            }

            return results;
        }

        public List<PlayerModifier> GetModifiersByGame(int gameID)
        {
            List<PlayerModifier> results = new List<PlayerModifier>();

            string strSQL = @"
                SELECT m.* FROM tblModifiers AS m
                INNER JOIN tblGameModifiers AS gm ON m.ModifierID = gm.ModifierID_FK
                WHERE gm.GameID_FK = @GameID
                ORDER BY m.ModifierName";

            myDataAdapter = new OleDbDataAdapter(strSQL, myConnection);
            myDataAdapter.SelectCommand.Parameters.AddWithValue("@GameID", gameID);

            DataTable table = new DataTable();
            myDataAdapter.Fill(table);

            foreach (DataRow row in table.Rows)
            {
                results.Add(GetModifierFromRow(row));
            }

            return results;
        }

        public List<PlayerModifier> GetModifiersByHunt(int huntID)
        {
            List<PlayerModifier> results = new List<PlayerModifier>();

            string strSQL = @"
                SELECT m.* FROM tblModifiers AS m
                INNER JOIN tblHuntModifiers AS hm ON m.ModifierID = hm.ModifierID_FK
                WHERE hm.HuntID_FK = @HuntID";

            myDataAdapter = new OleDbDataAdapter(strSQL, myConnection);
            myDataAdapter.SelectCommand.Parameters.AddWithValue("@HuntID", huntID);

            DataTable table = new DataTable();
            myDataAdapter.Fill(table);

            foreach (DataRow row in table.Rows)
            {
                results.Add(GetModifierFromRow(row));
            }

            return results;
        }
    }
}