#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using PremierLeagueFinal.Client.WinForms.Models;
using PremierLeagueFinal.Client.WinForms.Services;

namespace PremierLeagueFinal.Client.WinForms
{
    public partial class Form1 : Form
    {
        private readonly ApiClient _api = new ApiClient("http://localhost:5000/");
        private bool _isDark = false;
        private bool _askBeforeDelete = true;

        private TabControl mainTabs;
        private TabPage tabClubs, tabCompetitions, tabEnrollments, tabLookupConfig, tabSettings;

        // Clubs tab
        private DataGridView gridClubs;
        private TextBox txtSearchClub, txtClubName, txtClubCity, txtClubStadium;
        private ComboBox cmbClubRegion;

        // Competitions tab
        private DataGridView gridComps;
        private TextBox txtSearchComp, txtCompName, txtCompSeason, txtCompTier;

        // Enrollments tab (Many-to-Many)
        private DataGridView gridEnrollments;
        private ComboBox cmbEnrollClub, cmbEnrollComp, cmbFilterClub, cmbFilterComp;

        // Lookup & Config tab (Read-Only)
        private DataGridView gridRegions, gridConfigs;

        // Settings tab
        private RadioButton radLight, radDark;
        private CheckBox chkAskDelete;
        private Label lblStatus;

        // Theme palette
        private Color themeBg, themeFg, themeBox, themeButton, themeHeader;

        private class ComboItem
        {
            public int? Id { get; set; }
            public string Name { get; set; }
            public override string ToString() => Name;
        }

        public Form1()
        {
            InitializeComponent();
            SetupLayout();
            this.Load += async (s, e) => await RunSafelyAsync(LoadAllDataAsync);
        }

        private void SetupLayout()
        {
            this.Text = "Premier League Manager (WinForms Client)";
            this.Size = new Size(1020, 680);
            this.MinimumSize = new Size(920, 560);
            this.StartPosition = FormStartPosition.CenterScreen;

            mainTabs = new TabControl { Dock = DockStyle.Fill, DrawMode = TabDrawMode.OwnerDrawFixed };
            mainTabs.DrawItem += MainTabs_DrawItem;

            tabClubs = new TabPage("Clubs");
            SetupClubsTab();

            tabCompetitions = new TabPage("Competitions");
            SetupCompetitionsTab();

            tabEnrollments = new TabPage("Enrollments");
            SetupEnrollmentsTab();

            tabLookupConfig = new TabPage("Regions & Config");
            SetupLookupConfigTab();

            tabSettings = new TabPage("Settings");
            SetupSettingsTab();

            mainTabs.TabPages.AddRange(new[] { tabClubs, tabCompetitions, tabEnrollments, tabLookupConfig, tabSettings });
            this.Controls.Add(mainTabs);

            ApplyTheme(false);
        }

        private void MainTabs_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage page = mainTabs.TabPages[e.Index];
            Color back = _isDark ? Color.FromArgb(40, 44, 52) : Color.White;
            Color fore = _isDark ? Color.White : Color.Black;
            if (e.State == DrawItemState.Selected)
                back = _isDark ? Color.FromArgb(70, 74, 82) : Color.LightGray;

            using var bgBrush = new SolidBrush(back);
            using var fgBrush = new SolidBrush(fore);
            e.Graphics.FillRectangle(bgBrush, e.Bounds);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString(page.Text, e.Font, fgBrush, e.Bounds, sf);
        }

        // ================= 1. CLUBS TAB =================
        private void SetupClubsTab()
        {
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 155 };

            Label lblSearch = MakeLabel("Search clubs by name, city, or stadium:", 15, 6);
            txtSearchClub = MakeTextBox(15, 30, 260, 100);
            Button btnSearch = MakeButton("Search", 285, 28, 85);
            Button btnShowAll = MakeButton("Show All", 380, 28, 85);

            btnSearch.Click += async (s, e) => await RunSafelyAsync(LoadClubsAsync);
            btnShowAll.Click += async (s, e) => { txtSearchClub.Clear(); await RunSafelyAsync(LoadClubsAsync); };
            txtSearchClub.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await RunSafelyAsync(LoadClubsAsync); }
            };

            Label lblN = MakeLabel("Name:", 15, 76);
            txtClubName = MakeTextBox(62, 74, 150, 100);
            Label lblC = MakeLabel("City:", 222, 76);
            txtClubCity = MakeTextBox(258, 74, 130, 100);
            Label lblS = MakeLabel("Stadium:", 398, 76);
            txtClubStadium = MakeTextBox(458, 74, 165, 100);
            Label lblR = MakeLabel("Region:", 633, 76);
            cmbClubRegion = MakeCombo(688, 74, 165);

            Button btnAdd = MakeButton("Add Club", 15, 114, 100);
            Button btnSave = MakeButton("Save Changes", 125, 114, 110);
            Button btnDelete = MakeButton("Delete Club", 245, 114, 105);
            Button btnClear = MakeButton("Clear", 360, 114, 80);
            Label lblTip = MakeLabel("Click any club row to edit or delete.", 455, 118);

            btnAdd.Click += async (s, e) => await AddClubAsync();
            btnSave.Click += async (s, e) => await SaveClubAsync();
            btnDelete.Click += async (s, e) => await DeleteClubAsync();
            btnClear.Click += (s, e) => ClearClubBoxes();

            pnlTop.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearchClub, btnSearch, btnShowAll,
                lblN, txtClubName, lblC, txtClubCity, lblS, txtClubStadium, lblR, cmbClubRegion,
                btnAdd, btnSave, btnDelete, btnClear, lblTip
            });

            gridClubs = MakeGrid();
            gridClubs.CurrentCellChanged += (s, e) => FillClubBoxes();

            tabClubs.Controls.AddRange(new Control[] { gridClubs, pnlTop });
        }

        private async Task AddClubAsync()
        {
            if (string.IsNullOrWhiteSpace(txtClubName.Text) || string.IsNullOrWhiteSpace(txtClubCity.Text) || string.IsNullOrWhiteSpace(txtClubStadium.Text))
            {
                Say("Please enter Club Name, City, and Stadium.");
                return;
            }

            await RunSafelyAsync(async () =>
            {
                await _api.AddClubAsync(ReadClubInputs());
                txtSearchClub.Clear();
                await LoadClubsAsync();
                await RefreshEnrollmentDropdownsAsync();
                ClearClubBoxes();
            });
        }

        private async Task SaveClubAsync()
        {
            if (gridClubs.CurrentRow?.DataBoundItem is not ClubModel selected)
            {
                Say("Click a club in the table first.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtClubName.Text))
            {
                Say("Club Name cannot be empty.");
                return;
            }

            await RunSafelyAsync(async () =>
            {
                var updated = ReadClubInputs();
                updated.ClubID = selected.ClubID;
                await _api.UpdateClubAsync(selected.ClubID, updated);
                await LoadClubsAsync();
                await RefreshEnrollmentDropdownsAsync();
                await LoadEnrollmentsAsync();
            });
        }

        private async Task DeleteClubAsync()
        {
            if (gridClubs.CurrentRow?.DataBoundItem is not ClubModel selected)
            {
                Say("Click a club in the table first.");
                return;
            }
            if (!ConfirmDelete(selected.ClubName)) return;

            await RunSafelyAsync(async () =>
            {
                await _api.DeleteClubAsync(selected.ClubID);
                await LoadClubsAsync();
                await RefreshEnrollmentDropdownsAsync();
                await LoadEnrollmentsAsync();
                ClearClubBoxes();
            });
        }

        private ClubModel ReadClubInputs() => new ClubModel
        {
            ClubName = txtClubName.Text.Trim(),
            City = txtClubCity.Text.Trim(),
            Stadium = txtClubStadium.Text.Trim(),
            RegionID = (cmbClubRegion.SelectedItem as ComboItem)?.Id
        };

        private void FillClubBoxes()
        {
            if (gridClubs.CurrentRow?.DataBoundItem is not ClubModel c) return;
            txtClubName.Text = c.ClubName;
            txtClubCity.Text = c.City;
            txtClubStadium.Text = c.Stadium;
            SelectComboById(cmbClubRegion, c.RegionID);
        }

        private void ClearClubBoxes()
        {
            txtClubName.Clear();
            txtClubCity.Clear();
            txtClubStadium.Clear();
            if (cmbClubRegion.Items.Count > 0) cmbClubRegion.SelectedIndex = 0;
        }

        // ================= 2. COMPETITIONS TAB =================
        private void SetupCompetitionsTab()
        {
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 155 };

            Label lblSearch = MakeLabel("Search competitions by name, season, or tier:", 15, 6);
            txtSearchComp = MakeTextBox(15, 30, 260, 100);
            Button btnSearch = MakeButton("Search", 285, 28, 85);
            Button btnShowAll = MakeButton("Show All", 380, 28, 85);

            btnSearch.Click += async (s, e) => await RunSafelyAsync(LoadCompetitionsAsync);
            btnShowAll.Click += async (s, e) => { txtSearchComp.Clear(); await RunSafelyAsync(LoadCompetitionsAsync); };
            txtSearchComp.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await RunSafelyAsync(LoadCompetitionsAsync); }
            };

            Label lblN = MakeLabel("Competition:", 15, 76);
            txtCompName = MakeTextBox(100, 74, 210, 100);
            Label lblSeas = MakeLabel("Season:", 322, 76);
            txtCompSeason = MakeTextBox(378, 74, 110, 20);
            Label lblTier = MakeLabel("Tier:", 500, 76);
            txtCompTier = MakeTextBox(538, 74, 180, 50);

            Button btnAdd = MakeButton("Add Competition", 15, 114, 125);
            Button btnSave = MakeButton("Save Changes", 150, 114, 110);
            Button btnDelete = MakeButton("Delete Competition", 270, 114, 135);
            Button btnClear = MakeButton("Clear", 415, 114, 80);
            Label lblTip = MakeLabel("Click any competition row to edit or delete.", 510, 118);

            btnAdd.Click += async (s, e) => await AddCompetitionAsync();
            btnSave.Click += async (s, e) => await SaveCompetitionAsync();
            btnDelete.Click += async (s, e) => await DeleteCompetitionAsync();
            btnClear.Click += (s, e) => ClearCompBoxes();

            pnlTop.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearchComp, btnSearch, btnShowAll,
                lblN, txtCompName, lblSeas, txtCompSeason, lblTier, txtCompTier,
                btnAdd, btnSave, btnDelete, btnClear, lblTip
            });

            gridComps = MakeGrid();
            gridComps.CurrentCellChanged += (s, e) => FillCompBoxes();

            tabCompetitions.Controls.AddRange(new Control[] { gridComps, pnlTop });
        }

        private async Task AddCompetitionAsync()
        {
            if (string.IsNullOrWhiteSpace(txtCompName.Text) || string.IsNullOrWhiteSpace(txtCompSeason.Text) || string.IsNullOrWhiteSpace(txtCompTier.Text))
            {
                Say("Please enter Competition Name, Season, and Tier.");
                return;
            }

            await RunSafelyAsync(async () =>
            {
                await _api.AddCompetitionAsync(ReadCompInputs());
                txtSearchComp.Clear();
                await LoadCompetitionsAsync();
                await RefreshEnrollmentDropdownsAsync();
                ClearCompBoxes();
            });
        }

        private async Task SaveCompetitionAsync()
        {
            if (gridComps.CurrentRow?.DataBoundItem is not CompetitionModel selected)
            {
                Say("Click a competition in the table first.");
                return;
            }

            await RunSafelyAsync(async () =>
            {
                var updated = ReadCompInputs();
                updated.CompetitionID = selected.CompetitionID;
                await _api.UpdateCompetitionAsync(selected.CompetitionID, updated);
                await LoadCompetitionsAsync();
                await RefreshEnrollmentDropdownsAsync();
                await LoadEnrollmentsAsync();
            });
        }

        private async Task DeleteCompetitionAsync()
        {
            if (gridComps.CurrentRow?.DataBoundItem is not CompetitionModel selected)
            {
                Say("Click a competition in the table first.");
                return;
            }
            if (!ConfirmDelete(selected.CompetitionName)) return;

            await RunSafelyAsync(async () =>
            {
                await _api.DeleteCompetitionAsync(selected.CompetitionID);
                await LoadCompetitionsAsync();
                await RefreshEnrollmentDropdownsAsync();
                await LoadEnrollmentsAsync();
                ClearCompBoxes();
            });
        }

        private CompetitionModel ReadCompInputs() => new CompetitionModel
        {
            CompetitionName = txtCompName.Text.Trim(),
            Season = txtCompSeason.Text.Trim(),
            Tier = txtCompTier.Text.Trim()
        };

        private void FillCompBoxes()
        {
            if (gridComps.CurrentRow?.DataBoundItem is not CompetitionModel c) return;
            txtCompName.Text = c.CompetitionName;
            txtCompSeason.Text = c.Season;
            txtCompTier.Text = c.Tier;
        }

        private void ClearCompBoxes()
        {
            txtCompName.Clear();
            txtCompSeason.Clear();
            txtCompTier.Clear();
        }

        // ================= 3. ENROLLMENTS TAB (MANY-TO-MANY) =================
        private void SetupEnrollmentsTab()
        {
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 135 };

            Label lblClub = MakeLabel("Club:", 15, 18);
            cmbEnrollClub = MakeCombo(60, 15, 190);
            Label lblComp = MakeLabel("Competition:", 265, 18);
            cmbEnrollComp = MakeCombo(350, 15, 220);
            Button btnEnroll = MakeButton("Enroll Club", 585, 13, 110);
            Button btnUnenroll = MakeButton("Unenroll Selected", 705, 13, 135);

            Label lblFClub = MakeLabel("Filter by Club:", 15, 62);
            cmbFilterClub = MakeCombo(105, 59, 170);
            Button btnFilterClub = MakeButton("Filter", 282, 57, 65);

            Label lblFComp = MakeLabel("Filter by Comp:", 365, 62);
            cmbFilterComp = MakeCombo(465, 59, 190);
            Button btnFilterComp = MakeButton("Filter", 662, 57, 65);

            Button btnShowAll = MakeButton("Show All", 740, 57, 100);
            Label lblTip = MakeLabel("Manage many-to-many Club <-> Competition enrollments. Click a row and click Unenroll Selected to remove it.", 15, 102);

            btnEnroll.Click += async (s, e) => await EnrollClubAsync();
            btnUnenroll.Click += async (s, e) => await UnenrollSelectedAsync();
            btnFilterClub.Click += async (s, e) => await FilterEnrollmentsByClubAsync();
            btnFilterComp.Click += async (s, e) => await FilterEnrollmentsByCompAsync();
            btnShowAll.Click += async (s, e) => await RunSafelyAsync(LoadEnrollmentsAsync);

            pnlTop.Controls.AddRange(new Control[]
            {
                lblClub, cmbEnrollClub, lblComp, cmbEnrollComp, btnEnroll, btnUnenroll,
                lblFClub, cmbFilterClub, btnFilterClub, lblFComp, cmbFilterComp, btnFilterComp,
                btnShowAll, lblTip
            });

            gridEnrollments = MakeGrid();
            tabEnrollments.Controls.AddRange(new Control[] { gridEnrollments, pnlTop });
        }

        private async Task EnrollClubAsync()
        {
            var club = cmbEnrollClub.SelectedItem as ComboItem;
            var comp = cmbEnrollComp.SelectedItem as ComboItem;
            if (club?.Id == null || comp?.Id == null)
            {
                Say("Choose both a club and a competition first.");
                return;
            }

            await RunSafelyAsync(async () =>
            {
                var (ok, msg) = await _api.EnrollClubAsync(club.Id.Value, comp.Id.Value);
                if (!ok) Say(msg);
                await LoadEnrollmentsAsync();
            });
        }

        private async Task UnenrollSelectedAsync()
        {
            if (gridEnrollments.CurrentRow?.DataBoundItem is not EnrollmentModel selected)
            {
                Say("Click an enrollment row in the table first.");
                return;
            }
            if (!ConfirmDelete($"{selected.ClubName} from {selected.CompetitionName}")) return;

            await RunSafelyAsync(async () =>
            {
                await _api.UnenrollClubAsync(selected.ClubID, selected.CompetitionID);
                await LoadEnrollmentsAsync();
            });
        }

        private async Task FilterEnrollmentsByClubAsync()
        {
            var club = cmbFilterClub.SelectedItem as ComboItem;
            if (club?.Id == null) return;
            await RunSafelyAsync(async () =>
            {
                gridEnrollments.DataSource = await _api.GetEnrollmentsByClubAsync(club.Id.Value);
                TidyGrid(gridEnrollments, "ClubID", "CompetitionID");
            });
        }

        private async Task FilterEnrollmentsByCompAsync()
        {
            var comp = cmbFilterComp.SelectedItem as ComboItem;
            if (comp?.Id == null) return;
            await RunSafelyAsync(async () =>
            {
                gridEnrollments.DataSource = await _api.GetEnrollmentsByCompetitionAsync(comp.Id.Value);
                TidyGrid(gridEnrollments, "ClubID", "CompetitionID");
            });
        }

        // ================= 4. LOOKUP & CONFIG TAB (READ-ONLY) =================
        private void SetupLookupConfigTab()
        {
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 48 };
            Label lblInfo = MakeLabel("Read-only Lookup (Region) and Configuration (AppConfig) tables loaded from the Web API.", 15, 14);
            Button btnRefresh = MakeButton("Refresh Tables", 720, 10, 120);
            btnRefresh.Click += async (s, e) => await RunSafelyAsync(LoadLookupAndConfigAsync);
            pnlTop.Controls.AddRange(new Control[] { lblInfo, btnRefresh });

            SplitContainer split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 220
            };

            Label lblReg = new Label { Text = "  Regions (Lookup Table)", Dock = DockStyle.Top, Height = 26, TextAlign = ContentAlignment.MiddleLeft, Font = new Font(Font, FontStyle.Bold) };
            gridRegions = MakeGrid();
            split.Panel1.Controls.AddRange(new Control[] { gridRegions, lblReg });

            Label lblCfg = new Label { Text = "  AppConfig (Configuration Table)", Dock = DockStyle.Top, Height = 26, TextAlign = ContentAlignment.MiddleLeft, Font = new Font(Font, FontStyle.Bold) };
            gridConfigs = MakeGrid();
            split.Panel2.Controls.AddRange(new Control[] { gridConfigs, lblCfg });

            tabLookupConfig.Controls.AddRange(new Control[] { split, pnlTop });
        }

        // ================= 5. SETTINGS TAB =================
        private void SetupSettingsTab()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill };

            Label lblTheme = new Label { Text = "Appearance", Location = new Point(25, 25), Font = new Font(Font, FontStyle.Bold), AutoSize = true };
            radLight = new RadioButton { Text = "Light mode", Location = new Point(30, 55), AutoSize = true, Checked = true };
            radDark = new RadioButton { Text = "Dark mode", Location = new Point(30, 85), AutoSize = true };

            Label lblSafety = new Label { Text = "Behavior", Location = new Point(25, 130), Font = new Font(Font, FontStyle.Bold), AutoSize = true };
            chkAskDelete = new CheckBox { Text = "Ask before deleting records", Location = new Point(30, 160), AutoSize = true, Checked = true };

            Label lblConn = new Label { Text = "Service Layer Connection", Location = new Point(25, 210), Font = new Font(Font, FontStyle.Bold), AutoSize = true };
            lblStatus = new Label { Text = $"API Base URL: {_api.BaseUrl}", Location = new Point(30, 240), AutoSize = true };
            Button btnReconnect = MakeButton("Reload All Data from API", 30, 275, 190);

            radDark.CheckedChanged += (s, e) => ApplyTheme(radDark.Checked);
            chkAskDelete.CheckedChanged += (s, e) => _askBeforeDelete = chkAskDelete.Checked;
            btnReconnect.Click += async (s, e) => await RunSafelyAsync(LoadAllDataAsync);

            pnl.Controls.AddRange(new Control[] { lblTheme, radLight, radDark, lblSafety, chkAskDelete, lblConn, lblStatus, btnReconnect });
            tabSettings.Controls.Add(pnl);
        }

        // ================= DATA LOADING =================
        private async Task LoadAllDataAsync()
        {
            await LoadLookupAndConfigAsync();
            await LoadClubsAsync();
            await LoadCompetitionsAsync();
            await RefreshEnrollmentDropdownsAsync();
            await LoadEnrollmentsAsync();
        }

        private async Task LoadLookupAndConfigAsync()
        {
            var regions = await _api.GetRegionsAsync();
            gridRegions.DataSource = regions;
            TidyGrid(gridRegions);

            cmbClubRegion.Items.Clear();
            cmbClubRegion.Items.Add(new ComboItem { Id = null, Name = "(None)" });
            foreach (var r in regions)
                cmbClubRegion.Items.Add(new ComboItem { Id = r.RegionID, Name = r.RegionName });
            cmbClubRegion.SelectedIndex = 0;

            var configs = await _api.GetConfigsAsync();
            gridConfigs.DataSource = configs;
            TidyGrid(gridConfigs);

            // Apply AppTitle from AppConfig table
            var titleCfg = configs.FirstOrDefault(c => c.ConfigKey == "AppTitle");
            if (titleCfg != null) this.Text = $"{titleCfg.ConfigValue} (WinForms Client)";

            lblStatus.Text = $"Connected to {_api.BaseUrl}  |  Loaded {configs.Count} config settings";
        }

        private async Task LoadClubsAsync()
        {
            string kw = txtSearchClub.Text.Trim();
            var clubs = string.IsNullOrEmpty(kw) ? await _api.GetClubsAsync() : await _api.SearchClubsAsync(kw);
            gridClubs.DataSource = clubs;
            TidyGrid(gridClubs, "RegionID");
        }

        private async Task LoadCompetitionsAsync()
        {
            string kw = txtSearchComp.Text.Trim();
            var comps = string.IsNullOrEmpty(kw) ? await _api.GetCompetitionsAsync() : await _api.SearchCompetitionsAsync(kw);
            gridComps.DataSource = comps;
            TidyGrid(gridComps);
        }

        private async Task RefreshEnrollmentDropdownsAsync()
        {
            var clubs = await _api.GetClubsAsync();
            var comps = await _api.GetCompetitionsAsync();

            foreach (var box in new[] { cmbEnrollClub, cmbFilterClub })
            {
                box.Items.Clear();
                foreach (var c in clubs) box.Items.Add(new ComboItem { Id = c.ClubID, Name = c.ClubName });
                if (box.Items.Count > 0) box.SelectedIndex = 0;
            }

            foreach (var box in new[] { cmbEnrollComp, cmbFilterComp })
            {
                box.Items.Clear();
                foreach (var c in comps) box.Items.Add(new ComboItem { Id = c.CompetitionID, Name = $"{c.CompetitionName} ({c.Season})" });
                if (box.Items.Count > 0) box.SelectedIndex = 0;
            }
        }

        private async Task LoadEnrollmentsAsync()
        {
            gridEnrollments.DataSource = await _api.GetAllEnrollmentsAsync();
            TidyGrid(gridEnrollments, "ClubID", "CompetitionID");
        }

        // ================= THEME & HELPERS =================
        private void ApplyTheme(bool dark)
        {
            _isDark = dark;
            themeBg = dark ? Color.FromArgb(40, 44, 52) : Color.White;
            themeFg = dark ? Color.White : Color.Black;
            themeBox = dark ? Color.FromArgb(52, 56, 66) : Color.White;
            themeButton = dark ? Color.FromArgb(70, 74, 84) : Color.LightGray;
            themeHeader = dark ? Color.FromArgb(55, 60, 70) : Color.LightGray;

            this.BackColor = themeBg;
            this.ForeColor = themeFg;
            foreach (TabPage tab in mainTabs.TabPages)
            {
                tab.BackColor = themeBg;
                tab.ForeColor = themeFg;
            }
            mainTabs.Invalidate();
            ColorControls(this);
        }

        private void ColorControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is DataGridView g)
                {
                    g.BackgroundColor = themeBg;
                    g.DefaultCellStyle.BackColor = themeBg;
                    g.DefaultCellStyle.ForeColor = themeFg;
                    g.GridColor = Color.Gray;
                    g.EnableHeadersVisualStyles = false;
                    g.ColumnHeadersDefaultCellStyle.BackColor = themeHeader;
                    g.ColumnHeadersDefaultCellStyle.ForeColor = themeFg;
                }
                else if (c is TextBox || c is ComboBox)
                {
                    c.BackColor = themeBox;
                    c.ForeColor = themeFg;
                }
                else if (c is Button btn)
                {
                    btn.BackColor = themeButton;
                    btn.ForeColor = themeFg;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = Color.Gray;
                }
                else if (c is Panel || c is SplitContainer)
                {
                    c.BackColor = themeBg;
                    c.ForeColor = themeFg;
                }

                if (c.HasChildren) ColorControls(c);
            }
        }

        private async Task RunSafelyAsync(Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not complete request to the Web API:\n\n" + ex.Message + "\n\nMake sure PremierLeagueFinal.Services is running on http://localhost:5000.",
                    "Service Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Say(string msg) => MessageBox.Show(msg, "Premier League Manager", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private bool ConfirmDelete(string target)
        {
            if (!_askBeforeDelete) return true;
            return MessageBox.Show($"Really remove {target}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        private static void SelectComboById(ComboBox box, int? id)
        {
            if (box.Items.Count == 0) return;
            box.SelectedIndex = 0;
            if (id == null) return;
            for (int i = 0; i < box.Items.Count; i++)
            {
                if (box.Items[i] is ComboItem item && item.Id == id) { box.SelectedIndex = i; return; }
            }
        }

        private static void TidyGrid(DataGridView grid, params string[] hiddenCols)
        {
            foreach (DataGridViewColumn col in grid.Columns)
            {
                col.HeaderText = Regex.Replace(col.Name, "(?<=[a-z])(?=[A-Z])", " ");
                if (hiddenCols.Contains(col.Name)) col.Visible = false;
            }
        }

        private Label MakeLabel(string text, int x, int y) => new Label { Text = text, Location = new Point(x, y), AutoSize = true };
        private TextBox MakeTextBox(int x, int y, int width, int maxLen) => new TextBox { Location = new Point(x, y), Width = width, MaxLength = maxLen };
        private ComboBox MakeCombo(int x, int y, int width) => new ComboBox { Location = new Point(x, y), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
        private Button MakeButton(string text, int x, int y, int width) => new Button { Text = text, Location = new Point(x, y), Width = width, Height = 28 };

        private DataGridView MakeGrid() => new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false
        };
    }
}
