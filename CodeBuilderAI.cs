using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace CodeBuilderAI
{
    public class MainForm : Form
    {
        private TextBox txtPrompt;
        private TextBox txtCode;
        private WebBrowser webPreview;
        private Button btnAskAI;
        private Button btnSave;
        private Button btnSettings;
        private Label lblStatus;
        private TabControl tabControl;

        private string apiKey = "";
        private string modelName = "gemini-3.8-flash";
        private string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "codebuilder_config.txt");

        public MainForm()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            LoadConfig();
            InitializeUI();
        }

        private void LoadConfig()
        {
            if (File.Exists(configPath))
            {
                string[] lines = File.ReadAllLines(configPath);
                if (lines.Length >= 1) apiKey = lines[0].Trim();
                if (lines.Length >= 2 && !string.IsNullOrWhiteSpace(lines[1])) modelName = lines[1].Trim();
            }
        }

        private void SaveConfig()
        {
            File.WriteAllLines(configPath, new string[] { apiKey, modelName });
        }

        private void InitializeUI()
        {
            this.Text = "CodeBuilder AI - Ultimate Suite (01)";
            this.Size = new Size(1080, 740);
            this.BackColor = Color.FromArgb(16, 18, 26);
            this.ForeColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(24, 27, 38) };
            Label lblTitle = new Label
            {
                Text = "CODEBUILDER AI",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(99, 179, 237),
                Location = new Point(18, 15),
                AutoSize = true
            };

            btnSettings = new Button
            {
                Text = "AI Settings",
                Width = 115,
                Height = 34,
                Location = new Point(820, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(45, 55, 72),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSettings.Click += BtnSettings_Click;

            btnSave = new Button
            {
                Text = "Export HTML",
                Width = 115,
                Height = 34,
                Location = new Point(945, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(49, 130, 206),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(btnSettings);
            topPanel.Controls.Add(btnSave);

            tabControl = new TabControl { Dock = DockStyle.Fill };
            TabPage tabEditor = new TabPage("Code Editor") { BackColor = Color.FromArgb(16, 18, 26) };
            TabPage tabPreview = new TabPage("Live HTML Preview") { BackColor = Color.White };

            txtCode = new TextBox
            {
                Multiline = true,
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(12, 14, 20),
                ForeColor = Color.FromArgb(144, 238, 144),
                Font = new Font("Consolas", 11),
                ScrollBars = ScrollBars.Both,
                BorderStyle = BorderStyle.None
            };

            webPreview = new WebBrowser { Dock = DockStyle.Fill, ScriptErrorsSuppressed = true };

            tabEditor.Controls.Add(txtCode);
            tabPreview.Controls.Add(webPreview);
            tabControl.TabPages.Add(tabEditor);
            tabControl.TabPages.Add(tabPreview);
            tabControl.SelectedIndexChanged += (s, e) =>
            {
                if (tabControl.SelectedTab == tabPreview)
                    webPreview.DocumentText = txtCode.Text;
            };

            Panel bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 90, BackColor = Color.FromArgb(24, 27, 38) };
            lblStatus = new Label
            {
                Text = string.IsNullOrEmpty(apiKey) ? "Status: Missing API Key (Click AI Settings)" : "Status: Ready (" + modelName + ")",
                ForeColor = Color.LightGray,
                Location = new Point(18, 8),
                AutoSize = true
            };

            txtPrompt = new TextBox
            {
                Location = new Point(18, 34),
                Width = 910,
                Height = 36,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BackColor = Color.FromArgb(35, 40, 56),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            btnAskAI = new Button
            {
                Text = "Ask AI",
                Width = 115,
                Height = 34,
                Location = new Point(940, 33),
                Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
                BackColor = Color.FromArgb(56, 161, 105),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnAskAI.Click += BtnAskAI_Click;

            bottomPanel.Controls.Add(lblStatus);
            bottomPanel.Controls.Add(txtPrompt);
            bottomPanel.Controls.Add(btnAskAI);

            this.Controls.Add(tabControl);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(topPanel);
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            Form dlg = new Form
            {
                Text = "AI Settings",
                Size = new Size(450, 240),
                BackColor = Color.FromArgb(24, 27, 38),
                ForeColor = Color.White,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label l1 = new Label { Text = "Google AI Studio API Key:", Location = new Point(20, 20), AutoSize = true };
            TextBox tKey = new TextBox { Text = apiKey, Location = new Point(20, 45), Width = 390, BackColor = Color.FromArgb(35, 40, 56), ForeColor = Color.White };

            Label l2 = new Label { Text = "Model Name (e.g. gemini-3.8-flash):", Location = new Point(20, 88), AutoSize = true };
            TextBox tModel = new TextBox { Text = modelName, Location = new Point(20, 113), Width = 390, BackColor = Color.FromArgb(35, 40, 56), ForeColor = Color.White };

            Button bSave = new Button { Text = "Save", Location = new Point(310, 155), Width = 100, Height = 30, BackColor = Color.FromArgb(49, 130, 206), FlatStyle = FlatStyle.Flat };
            bSave.Click += (s, ev) =>
            {
                apiKey = tKey.Text.Trim();
                modelName = tModel.Text.Trim();
                SaveConfig();
                lblStatus.Text = "Status: Settings saved (" + modelName + ")";
                dlg.Close();
            };

            dlg.Controls.AddRange(new Control[] { l1, tKey, l2, tModel, bSave });
            dlg.ShowDialog();
        }

        private async void BtnAskAI_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                MessageBox.Show("Please enter your Google Gemini API key in AI Settings first.", "Missing API Key");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPrompt.Text)) return;

            btnAskAI.Enabled = false;
            lblStatus.Text = "Status: Generating website... (Timeout: 120s)";
            string userPrompt = "Write a complete, single-file modern HTML document with embedded CSS and JavaScript. Return ONLY raw valid HTML code without markdown fences. Request: " + txtPrompt.Text;

            try
            {
                string result = await Task.Run(() => CallGeminiApi(userPrompt));
                result = Regex.Replace(result, @"^```html\s*|^```\s*|```$", "", RegexOptions.Multiline).Trim();
                txtCode.Text = result;
                webPreview.DocumentText = result;
                tabControl.SelectedIndex = 1;
                lblStatus.Text = "Status: Done! Viewing live preview.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Status: Error occurred.";
                MessageBox.Show("AI Error: " + ex.Message, "Error");
            }
            finally
            {
                btnAskAI.Enabled = true;
            }
        }

        private string CallGeminiApi(string prompt)
        {
            string url = "https://googleapis.com" + modelName + ":generateContent?key=" + apiKey;
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "POST";
            req.ContentType = "application/json";
            req.Timeout = 120000;

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = int.MaxValue;

            var payload = new
            {
                contents = new[]
                {
