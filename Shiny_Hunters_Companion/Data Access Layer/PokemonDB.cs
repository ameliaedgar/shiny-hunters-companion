using Shiny_Hunters_Companion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;

namespace Shiny_Hunters_Companion
{
    public class PokemonDB
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\ShinyCompanion.accdb;";
        private OleDbConnection myConnection;
        private OleDbDataAdapter myDataAdapter;
        public DataSet PokemonDataSet { get; set; }

        public PokemonDB()
        {
            PokemonDataSet = new DataSet("ShinyPokemonDB");
            myConnection = new OleDbConnection(connectionString);

        }

        private PokemonForm GetPokemonFromRow(DataRow row)
        {
            Pokemon basePokemon = new Pokemon
            {
                PokemonID = Convert.ToInt32(row["PokemonID"]),
                PokedexNumber = Convert.ToInt32(row["PokedexNumber"]),
                BaseName = row["BaseName"].ToString()
            };

            return new PokemonForm
            {
                FormID = Convert.ToInt32(row["FormID"]),
                FormName = row["FormName"].ToString(),
                DisplayName = row["DisplayName"].ToString(),
                SpriteURL = row["SpriteURL"].ToString(),
                BasePokemon = basePokemon
            };
        }

   
        public List<PokemonForm> GetAllPokemonForms()
        {
            List<PokemonForm> results = new List<PokemonForm>();


            string strSQL = @"
            SELECT
                f.FormID,
                f.FormName,
                f.DisplayName,
                f.SpriteURL,
                p.PokemonID,
                p.PokedexNumber,
                p.BaseName
            FROM
                tblPokemonForms AS f
            INNER JOIN
                tblPokemon AS p ON f.PokemonID_FK = p.PokemonID
            ORDER BY
                p.PokedexNumber, f.FormID";

            myDataAdapter = new OleDbDataAdapter(strSQL, myConnection);
            DataTable table = new DataTable();



            myDataAdapter.Fill(table);

            foreach (DataRow row in table.Rows)
            {
                results.Add(GetPokemonFromRow(row));
            }

            return results;
        }

        public PokemonForm GetPokemonFormByID(int formID)
        {

            string strSQL = @"
            SELECT
                f.FormID,
                f.FormName,
                f.DisplayName,
                f.SpriteURL,
                p.PokemonID,
                p.PokedexNumber,
                p.BaseName
            FROM
                tblPokemonForms AS f
            INNER JOIN
                tblPokemon AS p ON f.PokemonID_FK = p.PokemonID
            WHERE 
                f.FormID = @FormID";

            myDataAdapter = new OleDbDataAdapter(strSQL, myConnection);
            myDataAdapter.SelectCommand.Parameters.AddWithValue("@FormID", formID);

            DataTable table = new DataTable();
            myDataAdapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                return GetPokemonFromRow(table.Rows[0]);
            }

            return null;
        }

        public List<PokemonForm> GetFormsByGameAndMethod(int gameId, int methodId)
        {
            List<PokemonForm> results = new List<PokemonForm>();

            string strSQL = @"
                SELECT 
                    f.FormID, 
                    f.FormName,
                    f.DisplayName,
                    f.SpriteURL,
                    p.PokemonID, 
                    p.PokedexNumber, 
                    p.BaseName
                FROM 
                    ((tblPokemonForms AS f 
                    INNER JOIN tblPokemon AS p ON f.PokemonID_FK = p.PokemonID)
                    INNER JOIN tblEncounters AS e ON f.FormID = e.FormID_FK)
                WHERE 
                    e.GameID_FK = @GameID     
                AND 
                    e.MethodID_FK = @MethodID  
                ORDER BY 
                    p.PokedexNumber, f.FormID";

            myDataAdapter = new OleDbDataAdapter(strSQL, myConnection);

            myDataAdapter.SelectCommand.Parameters.AddWithValue("@GameID", gameId);
            myDataAdapter.SelectCommand.Parameters.AddWithValue("@MethodID", methodId);

            DataTable table = new DataTable();
            myDataAdapter.Fill(table);

            foreach (DataRow row in table.Rows)
            {
                results.Add(GetPokemonFromRow(row));
            }

            return results;
        }
    }
}
