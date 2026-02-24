using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ScintillaNET;
using EditorOpenI8.Core;
using EditorOpenI8.Editor;
using EditorOpenI8.Models;

namespace EditorOpenI8
{
    public partial class Form1 : Form
    {
        // Core objects for OI8 connection and procedure management
        private OIConnection _conn;
        private OIProcedureManager _manager;
        private Scintilla _editor;
        private OIProcedure _currentProcedure;

        public Form1()
        {
            InitializeComponent();
            SetupLayout();
            SetupEditor();
        }

        /// <summary>
        /// Builds the main form layout programmatically
        /// </summary>
        private void SetupLayout()
        {
            this.Text = "OpenInsight 8 - Procedure Editor";
            this.Size = new Size(1200, 700);
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            // --- Top toolbar panel ---
            Panel toolbar = new Panel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 40;
            toolbar.BackColor = Color.FromArgb(45, 45, 45);

            // Connect button
            Button btnConnect = new Button();
            btnConnect.Text = "Connect";
            btnConnect.Location = new Point(5, 7);
            btnConnect.Size = new Size(80, 26);
            btnConnect.BackColor = Color.FromArgb(0, 122, 204);
            btnConnect.ForeColor = Color.White;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.Click += BtnConnect_Click;

            // Save button
            Button btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(90, 7);
            btnSave.Size = new Size(80, 26);
            btnSave.BackColor = Color.FromArgb(40, 160, 40);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += BtnSave_Click;

            // Compile button
            Button btnCompile = new Button();
            btnCompile.Text = "Compile";
            btnCompile.Location = new Point(175, 7);
            btnCompile.Size = new Size(80, 26);
            btnCompile.BackColor = Color.FromArgb(200, 120, 0);
            btnCompile.ForeColor = Color.White;
            btnCompile.FlatStyle = FlatStyle.Flat;
            btnCompile.Click += BtnCompile_Click;

            // Status label
            Label lblStatus = new Label();
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Not connected";
            lblStatus.Location = new Point(270, 12);
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(180, 180, 180);

            toolbar.Controls.AddRange(new Control[] { btnConnect, btnSave, btnCompile, lblStatus });

            // --- Left panel for procedure list ---
            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 220;
            leftPanel.BackColor = Color.FromArgb(37, 37, 38);

            Label lblProcedures = new Label();
            lblProcedures.Text = "Procedures";
            lblProcedures.Dock = DockStyle.Top;
            lblProcedures.Height = 25;
            lblProcedures.ForeColor = Color.FromArgb(180, 180, 180);
            lblProcedures.TextAlign = ContentAlignment.MiddleCenter;
            lblProcedures.BackColor = Color.FromArgb(45, 45, 45);

            ListBox listProcedures = new ListBox();
            listProcedures.Name = "listProcedures";
            listProcedures.Dock = DockStyle.Fill;
            listProcedures.BackColor = Color.FromArgb(37, 37, 38);
            listProcedures.ForeColor = Color.FromArgb(220, 220, 220);
            listProcedures.BorderStyle = BorderStyle.None;
            listProcedures.SelectedIndexChanged += ListProcedures_SelectedIndexChanged;

            leftPanel.Controls.Add(listProcedures);
            leftPanel.Controls.Add(lblProcedures);

            // --- Editor panel ---
            Panel editorPanel = new Panel();
            editorPanel.Name = "panelEditor";
            editorPanel.Dock = DockStyle.Fill;

            // Add all controls to form
            this.Controls.Add(editorPanel);
            this.Controls.Add(leftPanel);
            this.Controls.Add(toolbar);
        }

        /// <summary>
        /// Initializes and configures the Scintilla editor control
        /// </summary>
        private void SetupEditor()
        {
            _editor = new Scintilla();
            _editor.Dock = DockStyle.Fill;

            // Apply BASIC+ syntax highlighting
            SyntaxHighlighter.Apply(_editor);

            // Track unsaved changes
            _editor.TextChanged += (s, e) =>
            {
                if (_currentProcedure != null)
                    _currentProcedure.IsModified = true;
            };

            // Add editor to the editor panel
            Panel editorPanel = this.Controls["panelEditor"] as Panel;
            editorPanel.Controls.Add(_editor);
        }

        /// <summary>
        /// Handles the Connect button click - shows login dialog
        /// </summary>
        private void BtnConnect_Click(object sender, EventArgs e)
        {
            string server = Microsoft.VisualBasic.Interaction.InputBox(
                "Server IP or hostname:", "Connect to OpenInsight 8", "10.30.45.1");
            if (string.IsNullOrEmpty(server)) return;

            string portStr = Microsoft.VisualBasic.Interaction.InputBox(
                "Port:", "Connect to OpenInsight 8", "5500");
            if (string.IsNullOrEmpty(portStr)) return;

            string appName = Microsoft.VisualBasic.Interaction.InputBox(
                "Application name:", "Connect to OpenInsight 8", "PAYROLL");
            if (string.IsNullOrEmpty(appName)) return;

            string username = Microsoft.VisualBasic.Interaction.InputBox(
                "Username:", "Connect to OpenInsight 8", "PAYROLL");
            if (string.IsNullOrEmpty(username)) return;

            string password = Microsoft.VisualBasic.Interaction.InputBox(
                "Password:", "Connect to OpenInsight 8", "");

            try
            {
                int port = int.Parse(portStr);
                _conn = new OIConnection();

                if (_conn.Connect(server, port, username, password, appName))
                {
                    _manager = new OIProcedureManager(_conn);
                    UpdateStatus($"Connected to {server}:{port} / {appName}");
                    LoadProcedureList(appName);
                }
                else
                {
                    MessageBox.Show("Could not connect to OpenInsight 8.", "Connection Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads the list of procedures from the specified OI8 table
        /// </summary>
        private void LoadProcedureList(string tableName)
        {
            try
            {
                List<string> procedures = _manager.GetProcedureList(tableName);
                ListBox list = this.Controls.Find("listProcedures", true)[0] as ListBox;
                list.DataSource = procedures;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads the selected procedure into the editor
        /// </summary>
        private void ListProcedures_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListBox list = sender as ListBox;
            string selectedName = list.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedName)) return;

            try
            {
                // Warn user if current procedure has unsaved changes
                if (_currentProcedure != null && _currentProcedure.IsModified)
                {
                    DialogResult result = MessageBox.Show(
                        $"Procedure '{_currentProcedure.Name}' has unsaved changes. Discard them?",
                        "Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.No) return;
                }

                // Load the selected procedure into the editor
                _currentProcedure = _manager.ReadProcedure("SYSPROG", selectedName);
                _editor.Text = _currentProcedure.Code;
                UpdateStatus($"Editing: {selectedName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Saves the current procedure back to OpenInsight
        /// </summary>
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_currentProcedure == null)
            {
                MessageBox.Show("No procedure selected.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _currentProcedure.Code = _editor.Text;
                if (_manager.SaveProcedure(_currentProcedure))
                {
                    UpdateStatus($"Saved: {_currentProcedure.Name}");
                    MessageBox.Show("Procedure saved successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Compiles the current procedure in OpenInsight
        /// </summary>
        private void BtnCompile_Click(object sender, EventArgs e)
        {
            if (_currentProcedure == null)
            {
                MessageBox.Show("No procedure selected.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_manager.CompileProcedure(_currentProcedure.Name))
                {
                    UpdateStatus($"Compiled successfully: {_currentProcedure.Name}");
                    MessageBox.Show("Procedure compiled successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Compilation failed.", "Compile Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Compile Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates the status label text in the toolbar
        /// </summary>
        private void UpdateStatus(string message)
        {
            Label lbl = this.Controls.Find("lblStatus", true)[0] as Label;
            lbl.Text = message;
        }

        /// <summary>
        /// Releases resources when the form is closed
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _conn?.Disconnect();
            base.OnFormClosing(e);
        }
    }
}