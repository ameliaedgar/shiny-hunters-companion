using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Shiny_Hunters_Companion
{
    public partial class NewHunt : Form
    {
        private GameDB gameDB = new GameDB();
        private PokemonDB pokemonDB = new PokemonDB();
        private MethodDB methodDB = new MethodDB();
        private ModifierDB modifierDB = new ModifierDB();
        private HuntDB huntDB = new HuntDB();
        private List<PokemonForm> allAvailablePokemon = new List<PokemonForm>();

        public NewHunt()
        {
            InitializeComponent();

        }
        private void NewHunt_Load(object sender, EventArgs e)
        {


            List<Game> games = gameDB.GetAllGames();
            cbGames.DisplayMember = "GameName";
            cbGames.ValueMember = "GameID";
            cbGames.DataSource = games;
            cbGames.SelectedIndex = -1;

        }

        private void cbGames_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbGames.SelectedIndex == -1) return;

            int gameID = (int)cbGames.SelectedValue;

            List<Method> methods = methodDB.GetMethodsFromGame(gameID);

            cbMethods.DisplayMember = "MethodName";
            cbMethods.ValueMember = "MethodID";
            cbMethods.DataSource = methods;

            cbMethods.SelectedIndex = -1;

            LoadModifiersByGame(gameID);

            lstPokemon.DataSource = null;
            pbPreview.Image = null;
            lblPreviewName.Text = "";
            lblPreviewOdds.Text = "Est. Odds: --";
        }
        private void LoadModifiersByGame(int gameID)
        {
            List<PlayerModifier> modifiers = modifierDB.GetModifiersByGame(gameID);

            chkModifiers.DataSource = null;

            chkModifiers.DisplayMember = "ModifierName";
            chkModifiers.ValueMember = "ModifierID";
            chkModifiers.DataSource = modifiers;




            //Clear all values that were check by the user prior
            for (int i = 0; i < chkModifiers.Items.Count; i++)
            {
                chkModifiers.SetItemChecked(i, false);
            }
        }
        private void cbMethods_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((cbGames.SelectedIndex == -1) || (cbMethods.SelectedIndex == -1))
            {
                return;
            }
            int gameID = Convert.ToInt32(cbGames.SelectedValue);
            int methodID = Convert.ToInt32(cbMethods.SelectedValue);

            allAvailablePokemon = pokemonDB.GetFormsByGameAndMethod(gameID, methodID);

            List<PokemonForm> filteredList = new List<PokemonForm>();

            foreach (PokemonForm p in allAvailablePokemon)
            {
                if (!string.IsNullOrWhiteSpace(p.DisplayName))
                {
                    filteredList.Add(p);
                }
            }

            allAvailablePokemon = filteredList;
            UpdatePokemonList(filteredList);
        }

        private void UpdatePokemonList(List<PokemonForm> pokemonList)
        {
            lstPokemon.DataSource = null; 
            lstPokemon.DisplayMember = "DisplayName";
            lstPokemon.ValueMember = "FormID";
            lstPokemon.DataSource = pokemonList;
            lstPokemon.SelectedIndex = -1;
        }

        private void PreviewOdds()
        {
            if (cbMethods.SelectedItem == null)
            {
                lblPreviewOdds.Text = "Est. Odds: --";
                return;
            }

            Method selectedMethod = (Method)cbMethods.SelectedItem;
            double baseOdds = selectedMethod.BaseOdds;
            double roll = 0;

            foreach (PlayerModifier modifier in chkModifiers.CheckedItems)
            {
                if (modifier.OddsMultiplier > 1.0)
                {
                    roll += modifier.OddsMultiplier - 1.0;
                }
            }

            double format = baseOdds / (1.0 + roll);
            lblPreviewOdds.Text = $"Est. Odds: 1/{Math.Round(format):N0}";
        }

        private List<PlayerModifier> GetSelectModifiers()
        {
            List<PlayerModifier> selectedModifiers = new List<PlayerModifier>();

            //Basic foreach loop that looks at all checked modifiers and adds them to 
            //a list containing all modifiers for that player
            foreach (var item in chkModifiers.CheckedItems)
            {
                selectedModifiers.Add((PlayerModifier)item);
            }
            return selectedModifiers;

        }

        private void lstPokemon_SelectedIndexChanged(Object sender, EventArgs e)
        {
            if (lstPokemon.SelectedIndex == -1)
            {
                return;
            }

            PokemonForm selectedPokemon = (PokemonForm)lstPokemon.SelectedItem;

            lblPreviewName.Text = selectedPokemon.DisplayName;
            if (string.IsNullOrEmpty(selectedPokemon.SpriteURL))
            {
                pbPreview.Image = null;
            }
            else
            {
                pbPreview.LoadAsync(selectedPokemon.SpriteURL);
            }

            PreviewOdds();
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            if ((cbGames.SelectedIndex == -1) || (cbMethods.SelectedIndex == -1) || (lstPokemon.SelectedIndex == -1))
            {
                MessageBox.Show("Error! Please Complete All Selections");
                return;

            }

            Hunt newHunt = new Hunt();
            newHunt.GameID = Convert.ToInt32(cbGames.SelectedValue);
            newHunt.MethodID = Convert.ToInt32(cbMethods.SelectedValue);
            newHunt.FormID = Convert.ToInt32(lstPokemon.SelectedValue);
            newHunt.UserID = Program.CurrentUser.UserID;
            newHunt.EncounterCount = 0;
            newHunt.isActive = true;
            newHunt.TotalTimeSeconds = 0;
            newHunt.ActiveModifiers = GetSelectModifiers();

            int newHuntResult = huntDB.CreateHunt(newHunt);

            if (newHuntResult != -1)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error Creating a New Shiny Hunt");
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pbPreview_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void chkModifiers_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke(new Action(PreviewOdds));
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (allAvailablePokemon == null || allAvailablePokemon.Count == 0)
            {
                return;
            }

            string searchText = txtSearch.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                UpdatePokemonList(allAvailablePokemon);
            }
            else
            {
                List<PokemonForm> filteredList = new List<PokemonForm>();

                foreach (PokemonForm p in allAvailablePokemon)
                {
                    if (p.DisplayName.ToLower().Contains(searchText))
                    {
                        filteredList.Add(p);
                    }
                }

                UpdatePokemonList(filteredList);

            }
        }
    }
}
