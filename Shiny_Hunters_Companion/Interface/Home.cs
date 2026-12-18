using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Shiny_Hunters_Companion.Data_Access_Layer;

namespace Shiny_Hunters_Companion
{
    public partial class Home : Form
    {
        private User currentUser;
        private Hunt activeHunt;
        private int encounterSeconds = 0;

        private HuntDB huntDB = new HuntDB();
        private PokemonDB pokemonDB = new PokemonDB();
        private MethodDB methodDB = new MethodDB();
        private GameDB gameDB = new GameDB();
        private UserPokedexDB userPokedexDB = new UserPokedexDB();

        private MenuStrip menuStrip1;
        private Panel panel1;
        private PictureBox picProfile;
        private Label lblTitle;
        private Button btnMenu;
        private ContextMenuStrip dropDownMenu;
        private PictureBox pbLogo;

        private GroupBox grbActiveHunt;
        private PictureBox picPokemonSprite;
        private Label lblTargetPokemon;
        private Label lblMethod;
        private Label lblGame;
        private Label lblEncounters;
        private Panel pnlTimer;
        private Label lblTimer;
        private Label lblLapTimer;
        private Button btnToggleTimer;
        private Button btnIncrease;
        private Button btnDecrease;
        private Button btnCaught;
        private Button btnCancelHunt;

        private GroupBox grbStats;
        private Label lblTotalShinies;
        private Label lblTotalEncounters;

        private GroupBox grbOdds;
        private GroupBox grpProb;
        private Label lblProbTitle;
        private Label lblBaseOdds;
        private Label lblCurrentOdds;
        private ProgressBar progProb;

        private GroupBox grbHuntPace;
        private Label lblSpeed;
        private Label lblEstTitle;
        private Label lblEstTime;

        private GroupBox grbMilestones;
        private Label lblMilestone50;
        private Label lblMilestone90;
        private Label lblMilestone99;

        private Label lblLuckStatus;
        private Label lblPercentile;

        private Timer huntTimer;

        private ToolStripMenuItem startNewHuntToolStripMenuItem;
        private ToolStripMenuItem viewShinyPokedexToolStripMenuItem;
        private ToolStripMenuItem pastShinyHuntsToolStripMenuItem;
        private ToolStripMenuItem logOutToolStripMenuItem;

        public Home()
        {
            InitializeComponent();
            this.Controls.Clear();
            BuildDashboardUI();
        }

        private void BuildDashboardUI()
        {
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1084, 721);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Shiny Hunter's Companion";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            huntTimer = new Timer();
            huntTimer.Interval = 1000;
            huntTimer.Tick += huntTimer_Tick;

            menuStrip1 = new MenuStrip();
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Size = new Size(1084, 24);

            dropDownMenu = new ContextMenuStrip();
            startNewHuntToolStripMenuItem = new ToolStripMenuItem("Start New Hunt", null, Menu_NewHunt_Click);
            viewShinyPokedexToolStripMenuItem = new ToolStripMenuItem("View Shiny Pokedex", null, Menu_ViewPokedex_Click);
            pastShinyHuntsToolStripMenuItem = new ToolStripMenuItem("Past Shiny Hunts", null, Menu_PastHunts_Click);
            logOutToolStripMenuItem = new ToolStripMenuItem("Log Out", null, Menu_LogOut_Click);
            dropDownMenu.Items.AddRange(new ToolStripItem[] { startNewHuntToolStripMenuItem, viewShinyPokedexToolStripMenuItem, pastShinyHuntsToolStripMenuItem, logOutToolStripMenuItem });

            panel1 = new Panel();
            panel1.Location = new Point(0, 0);
            panel1.Size = new Size(1100, 60);
            this.Controls.Add(panel1);

            lblTitle = new Label();
            lblTitle.Text = "Shiny Hunter's Companion";
            lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.AutoSize = true;
            panel1.Controls.Add(lblTitle);

            picProfile = new PictureBox();
            picProfile.BackColor = Color.Gray;
            picProfile.BorderStyle = BorderStyle.FixedSingle;
            picProfile.Location = new Point(920, 10);
            picProfile.Size = new Size(40, 40);
            panel1.Controls.Add(picProfile);

            btnMenu = new Button();
            btnMenu.Text = "▼ Menu";
            btnMenu.Font = new Font("Microsoft Sans Serif", 14F);
            btnMenu.Location = new Point(970, 10);
            btnMenu.Size = new Size(100, 40);
            btnMenu.Click += btnMenu_Click;
            panel1.Controls.Add(btnMenu);

            pbLogo = new PictureBox();
            pbLogo.Image = Properties.Resources.phillyLogo2; pbLogo.Location = new Point(479, 80);
            pbLogo.Size = new Size(546, 119);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pbLogo);

            grbActiveHunt = new GroupBox();
            grbActiveHunt.Text = "Active Shiny Hunt";
            grbActiveHunt.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Bold);
            grbActiveHunt.Location = new Point(40, 80);
            grbActiveHunt.Size = new Size(400, 640);
            this.Controls.Add(grbActiveHunt);

            btnCancelHunt = new Button();
            btnCancelHunt.Text = "X";
            btnCancelHunt.BackColor = Color.OrangeRed;
            btnCancelHunt.ForeColor = Color.Black;
            btnCancelHunt.Location = new Point(370, 10);
            btnCancelHunt.Size = new Size(30, 30);
            btnCancelHunt.Click += btnCancelHunt_Click;
            grbActiveHunt.Controls.Add(btnCancelHunt);

            picPokemonSprite = new PictureBox();
            picPokemonSprite.BorderStyle = BorderStyle.FixedSingle;
            picPokemonSprite.Location = new Point(50, 40);
            picPokemonSprite.Size = new Size(300, 300);
            picPokemonSprite.SizeMode = PictureBoxSizeMode.Zoom;
            grbActiveHunt.Controls.Add(picPokemonSprite);

            lblTargetPokemon = new Label();
            lblTargetPokemon.Text = "Target:";
            lblTargetPokemon.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblTargetPokemon.Location = new Point(20, 340);
            lblTargetPokemon.Size = new Size(360, 40);
            lblTargetPokemon.TextAlign = ContentAlignment.MiddleCenter;
            grbActiveHunt.Controls.Add(lblTargetPokemon);

            lblMethod = new Label();
            lblMethod.Text = "Method:";
            lblMethod.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblMethod.Location = new Point(20, 377);
            lblMethod.Size = new Size(360, 30);
            lblMethod.TextAlign = ContentAlignment.MiddleCenter;
            grbActiveHunt.Controls.Add(lblMethod);

            lblGame = new Label();
            lblGame.Text = "Game:";
            lblGame.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblGame.Location = new Point(20, 407);
            lblGame.Size = new Size(360, 30);
            lblGame.TextAlign = ContentAlignment.MiddleCenter;
            grbActiveHunt.Controls.Add(lblGame);

            btnDecrease = new Button();
            btnDecrease.Text = "-";
            btnDecrease.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnDecrease.Location = new Point(30, 440);
            btnDecrease.Size = new Size(50, 50);
            btnDecrease.Click += btnDecrease_Click;
            grbActiveHunt.Controls.Add(btnDecrease);

            lblEncounters = new Label();
            lblEncounters.Text = "0"; // Placeholder
            lblEncounters.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            lblEncounters.Location = new Point(90, 440);
            lblEncounters.Size = new Size(220, 50);
            lblEncounters.TextAlign = ContentAlignment.MiddleCenter;
            grbActiveHunt.Controls.Add(lblEncounters);

            btnIncrease = new Button();
            btnIncrease.Text = "+";
            btnIncrease.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnIncrease.Location = new Point(320, 440);
            btnIncrease.Size = new Size(50, 50);
            btnIncrease.Click += btnIncrease_Click;
            grbActiveHunt.Controls.Add(btnIncrease);

            pnlTimer = new Panel();
            pnlTimer.BackColor = Color.WhiteSmoke;
            pnlTimer.Location = new Point(20, 500);
            pnlTimer.Size = new Size(360, 70);
            grbActiveHunt.Controls.Add(pnlTimer);

            lblTimer = new Label();
            lblTimer.Text = "00:00:00";
            lblTimer.Font = new Font("Microsoft Sans Serif", 20F);
            lblTimer.Location = new Point(10, 5);
            lblTimer.Size = new Size(200, 35);
            pnlTimer.Controls.Add(lblTimer);

            lblLapTimer = new Label();
            lblLapTimer.Text = "00:00:00";
            lblLapTimer.Font = new Font("Microsoft Sans Serif", 12F);
            lblLapTimer.Location = new Point(10, 40);
            lblLapTimer.Size = new Size(200, 25);
            pnlTimer.Controls.Add(lblLapTimer);

            btnToggleTimer = new Button();
            btnToggleTimer.Text = "▶";
            btnToggleTimer.Font = new Font("Microsoft Sans Serif", 20F);
            btnToggleTimer.ForeColor = Color.DarkGreen;
            btnToggleTimer.Location = new Point(280, 10);
            btnToggleTimer.Size = new Size(50, 50);
            btnToggleTimer.Click += btnToggleTimer_Click;
            pnlTimer.Controls.Add(btnToggleTimer);

            btnCaught = new Button();
            btnCaught.Text = "Caught!";
            btnCaught.BackColor = Color.Gold;
            btnCaught.Location = new Point(20, 580);
            btnCaught.Size = new Size(360, 50);
            btnCaught.Click += btnCaught_Click;
            grbActiveHunt.Controls.Add(btnCaught);

            grbStats = new GroupBox();
            grbStats.Text = "Hunter Stats";
            grbStats.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            grbStats.Location = new Point(460, 215);
            grbStats.Size = new Size(600, 120);
            this.Controls.Add(grbStats);

            lblTotalShinies = new Label();
            lblTotalShinies.Text = "Total Shinies:";
            lblTotalShinies.Font = new Font("Microsoft Sans Serif", 12F);
            lblTotalShinies.Location = new Point(30, 40);
            lblTotalShinies.Size = new Size(250, 30);
            grbStats.Controls.Add(lblTotalShinies);

            lblTotalEncounters = new Label();
            lblTotalEncounters.Text = "Total Encounters:";
            lblTotalEncounters.Font = new Font("Microsoft Sans Serif", 12F);
            lblTotalEncounters.Location = new Point(30, 70);
            lblTotalEncounters.Size = new Size(250, 30);
            grbStats.Controls.Add(lblTotalEncounters);

            grbOdds = new GroupBox();
            grbOdds.Text = "Hunt Analysis";
            grbOdds.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            grbOdds.Location = new Point(460, 350);
            grbOdds.Size = new Size(600, 360);
            this.Controls.Add(grbOdds);

            grpProb = new GroupBox();
            grpProb.Text = "Live Probability";
            grpProb.Font = new Font("Microsoft Sans Serif", 12F);
            grpProb.Location = new Point(15, 30);
            grpProb.Size = new Size(570, 100);
            grbOdds.Controls.Add(grpProb);

            lblBaseOdds = new Label();
            lblBaseOdds.Text = "Base Odds: 1/4,096";
            lblBaseOdds.Font = new Font("Microsoft Sans Serif", 10F);
            lblBaseOdds.Location = new Point(20, 25);
            lblBaseOdds.AutoSize = true;
            grpProb.Controls.Add(lblBaseOdds);

            lblCurrentOdds = new Label();
            lblCurrentOdds.Text = "Current Odds: 1/512";
            lblCurrentOdds.Font = new Font("Microsoft Sans Serif", 10F);
            lblCurrentOdds.ForeColor = Color.Blue;
            lblCurrentOdds.Location = new Point(250, 25);
            lblCurrentOdds.AutoSize = true;
            grpProb.Controls.Add(lblCurrentOdds);

            lblProbTitle = new Label();
            lblProbTitle.Text = "Probability:";
            lblProbTitle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblProbTitle.Location = new Point(20, 50);
            lblProbTitle.AutoSize = true;
            grpProb.Controls.Add(lblProbTitle);

            progProb = new ProgressBar();
            progProb.Location = new Point(20, 70);
            progProb.Size = new Size(530, 25);
            grpProb.Controls.Add(progProb);

            grbHuntPace = new GroupBox();
            grbHuntPace.Text = "Hunting Pace";
            grbHuntPace.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            grbHuntPace.Location = new Point(15, 136);
            grbHuntPace.Size = new Size(275, 130);
            grbOdds.Controls.Add(grbHuntPace);

            lblSpeed = new Label();
            lblSpeed.Text = "Speed: 145/hr";
            lblSpeed.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblSpeed.Location = new Point(20, 30);
            lblSpeed.AutoSize = true;
            grbHuntPace.Controls.Add(lblSpeed);

            lblEstTitle = new Label();
            lblEstTitle.Text = "Est. Time to Odds:";
            lblEstTitle.Font = new Font("Microsoft Sans Serif", 12F);
            lblEstTitle.ForeColor = Color.Gray;
            lblEstTitle.Location = new Point(20, 70);
            lblEstTitle.AutoSize = true;
            grbHuntPace.Controls.Add(lblEstTitle);

            lblEstTime = new Label();
            lblEstTime.Text = "4.2 Hours";
            lblEstTime.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblEstTime.Location = new Point(20, 90);
            lblEstTime.AutoSize = true;
            grbHuntPace.Controls.Add(lblEstTime);

            grbMilestones = new GroupBox();
            grbMilestones.Text = "Next Milestones";
            grbMilestones.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            grbMilestones.Location = new Point(310, 140);
            grbMilestones.Size = new Size(275, 130);
            grbOdds.Controls.Add(grbMilestones);

            lblMilestone50 = new Label();
            lblMilestone50.Text = "50%: Reached";
            lblMilestone50.Font = new Font("Microsoft Sans Serif", 10F);
            lblMilestone50.Location = new Point(20, 30);
            lblMilestone50.AutoSize = true;
            grbMilestones.Controls.Add(lblMilestone50);

            lblMilestone90 = new Label();
            lblMilestone90.Text = "90%: 1,100 left";
            lblMilestone90.Font = new Font("Microsoft Sans Serif", 10F);
            lblMilestone90.Location = new Point(20, 60);
            lblMilestone90.AutoSize = true;
            grbMilestones.Controls.Add(lblMilestone90);

            lblMilestone99 = new Label();
            lblMilestone99.Text = "99%: 2,300 left";
            lblMilestone99.Font = new Font("Microsoft Sans Serif", 10F);
            lblMilestone99.Location = new Point(20, 90);
            lblMilestone99.AutoSize = true;
            grbMilestones.Controls.Add(lblMilestone99);

            lblLuckStatus = new Label();
            lblLuckStatus.Text = "Status:";
            lblLuckStatus.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblLuckStatus.Location = new Point(21, 289);
            lblLuckStatus.Size = new Size(570, 35);
            lblLuckStatus.TextAlign = ContentAlignment.MiddleCenter;
            grbOdds.Controls.Add(lblLuckStatus);

            lblPercentile = new Label();
            lblPercentile.Text = "Slightly Lucky";
            lblPercentile.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Italic);
            lblPercentile.Location = new Point(15, 320);
            lblPercentile.Size = new Size(570, 35);
            lblPercentile.TextAlign = ContentAlignment.MiddleCenter;
            grbOdds.Controls.Add(lblPercentile);
        }


        private void Home_Load(object sender, EventArgs e)
        {
            if (Program.CurrentUser == null)
            {
                this.Close();
                return;
            }

            currentUser = Program.CurrentUser;

            if (lblTitle != null)
            {
                lblTitle.Text = $"Shiny Hunter's Companion  |  Welcome, {currentUser.Username}";
            }
            LoadMainDashboard();
        }

        private void LoadMainDashboard()
        {

            List<Hunt> activeHunts = huntDB.GetActiveHunts(currentUser.UserID);

            UpdateUserStats();

            if (activeHunts.Count > 0)
            {
                activeHunt = activeHunts[0];
                activeHunt.ActiveModifiers = huntDB.GetModifiersForHunt(activeHunt.HuntID);
            }
            else
            {
                activeHunt = null;
            }

            if (activeHunt != null)
            {
                PokemonForm pokemonForm = pokemonDB.GetPokemonFormByID(activeHunt.FormID);
                lblTargetPokemon.Text = pokemonForm != null ? pokemonForm.DisplayName : "Unknown";


                string methodName = methodDB.GetMethodName(activeHunt.MethodID);
                lblMethod.Text = "Method: " + methodName;
                lblEncounters.Text = activeHunt.EncounterCount.ToString("N0");

                Game gameInfo = gameDB.GetGameDetails(activeHunt.GameID);
                lblGame.Text = "Game: " + (gameInfo != null ? gameInfo.ToString() : "Unknown");

                if (pokemonForm != null && !string.IsNullOrEmpty(pokemonForm.SpriteURL))
                {
                    picPokemonSprite.LoadAsync(pokemonForm.SpriteURL);
                }
                else
                {
                    picPokemonSprite.Image = null;
                }

                TimeSpan time = TimeSpan.FromSeconds(activeHunt.TotalTimeSeconds);
                lblTimer.Text = time.ToString(@"hh\:mm\:ss");

                progProb.Visible = true;
                EnableControls(true);

                ProbabilityMath();
            }
            else
            {
                ClearDashBoard();
            }

        }

        private void EnableControls(bool enable)
        {
            btnIncrease.Enabled = enable;
            btnDecrease.Enabled = enable;
            btnToggleTimer.Enabled = enable;
            btnCaught.Enabled = enable;
        }

        private void ClearDashBoard()
        {
            lblTargetPokemon.Text = "No Active Shiny Hunt";
            lblMethod.Text = "Select 'New Hunt' from Menu";
            lblGame.Text = "--";
            lblEncounters.Text = "---";
            lblBaseOdds.Text = "Base: --";
            lblCurrentOdds.Text = "Current: --";
            lblProbTitle.Text = "Current: --";
            lblMilestone50.Text = "50%: ";
            lblMilestone90.Text = "90%: ";
            lblMilestone99.Text = "99%: ";
            lblMilestone50.ForeColor = Color.Black;
            lblMilestone90.ForeColor = Color.Black;
            lblMilestone99.ForeColor = Color.Black;
            lblLuckStatus.Text = "No Active Hunt";
            picPokemonSprite.Image = null;
            progProb.Visible= false;
            EnableControls(false);
           

        }

        private void ProbabilityMath()
        {
            if (activeHunt == null)
            {
                return;
            }

            double hours = activeHunt.TotalTimeSeconds / 3600.0;
            double speed = 0;
            string estTimeText = "--";
            if (hours > 0.01)
            {
                speed = activeHunt.EncounterCount / hours;
                lblSpeed.Text = $"Speed: {speed:N0}/ hr";
            }
            else
            {
                lblSpeed.Text = "Speed: --/hr";
            }

            double p = GetOdds();
            double n = activeHunt.EncounterCount;
            double oddsFormat = 1.0 / p;

            Method methodInfo = methodDB.GetMethodDetails(activeHunt.MethodID);
            lblBaseOdds.Text = $"Base: 1/{methodInfo.BaseOdds}";
            lblCurrentOdds.Text = $"Current: 1/{Math.Round(1.0 / p):N0}";

            double probability = 1.0 - (Math.Pow(1.0 - p, n));
            lblProbTitle.Text = $"Chance: {probability:P2}";

            int percentage = (int)(probability * 100);
            if (percentage < 0) percentage = 0;
            if (percentage > 100) percentage = 100;

            progProb.Value = percentage;

            double encountersRemain= oddsFormat - n;

            if (encountersRemain <= 0)
            {
                lblEstTime.Text = "Odds Reached";
                lblEstTime.ForeColor = Color.Green;

            } else if (speed > 0)
            {
                double hoursLeft = encountersRemain / speed;

                if (hoursLeft < 1.0)
                {
                    lblEstTime.Text = $"{(hoursLeft * 60):N0} mins";
                }
                else
                {
                    lblEstTime.Text = $"{hoursLeft:N1} Hours";
                }
                lblEstTime.ForeColor = Color.Black;
            } else {
                lblEstTime.Text = "--";
                lblEstTime.ForeColor = Color.Gray;
            }

            int n50 = Convert.ToInt32(Math.Log(1 - 0.5) / Math.Log(1 - p));
            int n90 = Convert.ToInt32(Math.Log(1 - 0.9) / Math.Log(1 - p));
            int n99 = Convert.ToInt32(Math.Log(1 - 0.99) / Math.Log(1 - p));


            if (n >= n50)
            {
                lblMilestone50.Text = "50%: Reached";
                lblMilestone50.ForeColor = Color.Green; 
            }
            else
            {
                lblMilestone50.Text = $"50%: {n50 - n:N0} left";
                lblMilestone50.ForeColor = Color.Black;
            }

            if (n >= n90)
            {
                lblMilestone90.Text = "90%: Reached";
                lblMilestone90.ForeColor = Color.Green;
            }
            else
            {
                lblMilestone90.Text = $"90%: {n90 - n:N0} left";
                lblMilestone90.ForeColor = Color.Black;
            }

            if (n >= n99)
            {
                lblMilestone99.Text = "99%: Reached";
                lblMilestone99.ForeColor = Color.Green;
            }
            else
            {
                lblMilestone99.Text = $"99%: {n99 - n:N0} left";
                lblMilestone99.ForeColor = Color.Black;
            }

            if (probability < 0.25)
            {
                lblLuckStatus.Text = "STATUS: EARLY GAME";
                lblLuckStatus.ForeColor = Color.Green;
                lblPercentile.Text = "Just getting started.";
            }
            else if (probability < 0.63)
            {
                lblLuckStatus.Text = "STATUS: ON PACE";
                lblLuckStatus.ForeColor = Color.Orange;
                lblPercentile.Text = "Approaching average luck.";
            }
            else if (probability < 0.90)
            {
                lblLuckStatus.Text = "STATUS: OVER ODDS";
                lblLuckStatus.ForeColor = Color.Red;
                lblPercentile.Text = $"Longer than {probability:P0} of hunts.";
            }
            else
            {
                lblLuckStatus.Text = "STATUS: DRY SPELL";
                lblLuckStatus.ForeColor = Color.DarkRed;
                lblPercentile.Text = "Extremely unlucky. Keep going!";
            }

        }
        private double GetOdds()
        {
            Method methodInfo = methodDB.GetMethodDetails(activeHunt.MethodID);
            double baseOdds = methodInfo.BaseOdds;

            double rolls = 0;

            if ((activeHunt.ActiveModifiers != null) && (activeHunt.ActiveModifiers.Count > 0))
            {
                foreach (var modifier in activeHunt.ActiveModifiers)
                {
                    if (modifier.OddsMultiplier > 1.0)
                    {
                        rolls += (modifier.OddsMultiplier - 1.0);
                    }
                }
            }
            return ((1.0 + rolls) / baseOdds);
        }

        private void UpdateUserStats()
        {
            int myShinies = huntDB.GetTotalShinies(currentUser.UserID);
            if (lblTotalShinies != null)
            {
                lblTotalShinies.Text = "Total Shinies Caught: " + myShinies.ToString();
            }

            int myEncounters = huntDB.GetTotalEncounters(currentUser.UserID);
            if (lblTotalEncounters != null)
            {
                lblTotalEncounters.Text = $"Total Encounters: " + myEncounters.ToString();
            }
        }
        private void btnIncrease_Click(object sender, EventArgs e)
        {
            if (activeHunt == null)
            {
                return;
            }
            if (activeHunt.EncounterCount == 0 && !huntTimer.Enabled)
            {
                huntTimer.Start();
                btnToggleTimer.Text = "||";
                btnToggleTimer.BackColor = Color.LightSalmon;
            }
            activeHunt.EncounterCount++;
            lblEncounters.Text = activeHunt.EncounterCount.ToString("N0");
            encounterSeconds = 0;
            lblLapTimer.Text = "00:00";


            ProbabilityMath();
            huntDB.UpdateHuntCount(activeHunt.HuntID, activeHunt.EncounterCount, activeHunt.TotalTimeSeconds);
        }
        private void btnDecrease_Click(object sender, EventArgs e)
        {
            if (activeHunt == null || activeHunt.EncounterCount == 0)
            {
                return;
            }
            activeHunt.EncounterCount--;
            lblEncounters.Text = activeHunt.EncounterCount.ToString("N0");
            ProbabilityMath();
            huntDB.UpdateHuntCount(activeHunt.HuntID, activeHunt.EncounterCount, activeHunt.TotalTimeSeconds);
        }
        private void btnToggleTimer_Click(object sender, EventArgs e)
        {
            if (huntTimer.Enabled)
            {
                huntTimer.Stop();
                btnToggleTimer.Text = "▶";
                btnToggleTimer.BackColor = Color.LightGreen;
            }
            else
            {
                huntTimer.Start();
                btnToggleTimer.Text = "||";
                btnToggleTimer.BackColor = Color.LightSalmon;
            }

        }
        private void huntTimer_Tick(object sender, EventArgs e)
        {
            if (activeHunt == null)
            {
                return;
            }

            activeHunt.TotalTimeSeconds++;
            TimeSpan time = TimeSpan.FromSeconds(activeHunt.TotalTimeSeconds);
            lblTimer.Text = time.ToString(@"hh\:mm\:ss");

            encounterSeconds++;
            TimeSpan lap = TimeSpan.FromSeconds(encounterSeconds);
            lblLapTimer.Text= "Lap: " + lap.ToString(@"mm\:ss");

        }
        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (dropDownMenu != null)
            {

                dropDownMenu.Show(btnMenu, new Point(0, btnMenu.Height));

            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void lblCurrentOdds_Click(object sender, EventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void picPokemonSprite_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        public void Menu_NewHunt_Click(object sender, EventArgs e)
        {

            NewHunt frm = new NewHunt();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadMainDashboard();
            }

        }

        public void Menu_ViewPokedex_Click(object sender, EventArgs e)
        {
            ShinyPokedex frm = new ShinyPokedex();
            frm.ShowDialog();
        }

        public void Menu_LogOut_Click(object sender, EventArgs e)
        {
            Program.CurrentUser = null;
            Application.Restart();
        }

        public void Menu_PastHunts_Click(object sender, EventArgs e)
        {
            PastHunts frm = new PastHunts();
            frm.ShowDialog();
        }

        private void btnCaught_Click(object sender, EventArgs e)
        {
            if (activeHunt == null)
            {
                return;
            }

            var result = MessageBox.Show($"Shiny {lblTargetPokemon.Text} Caught!");
            huntTimer.Stop();
            btnToggleTimer.Text = "▶";
            btnToggleTimer.BackColor = Color.LightGreen;
            userPokedexDB.UpdateCaughtStatus(currentUser.UserID, activeHunt.FormID, true);
            huntDB.UpdateHuntCount(activeHunt.HuntID, activeHunt.EncounterCount, activeHunt.TotalTimeSeconds);
            huntDB.CompleteHunt(activeHunt.HuntID);
            activeHunt = null;
            MessageBox.Show("Hunt Saved to History!");

            UpdateUserStats();
            ClearDashBoard();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void grbAchievements_Enter(object sender, EventArgs e)
        {

        }

        private void btnCancelHunt_Click(object sender, EventArgs e)
        {
            if (activeHunt == null) return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel this hunt?\n\nThis will permanently delete it from your history.",
                "Cancel Hunt",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                huntDB.DeleteHunt(activeHunt.HuntID);

                activeHunt = null;
                ClearDashBoard();
                UpdateUserStats();
            }
        }
    }
}
