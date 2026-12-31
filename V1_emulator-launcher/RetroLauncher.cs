using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace RetroLauncher
{
    internal sealed class EmulatorEntry
    {
        public string Id;
        public string Name;
        public string Executable;
        public string Arguments;
    }

    internal sealed class MainForm : Form
    {
        private readonly List<EmulatorEntry> entries = new List<EmulatorEntry>();
        private readonly ListBox consoles = new ListBox();
        private readonly Label status = new Label();

        public MainForm()
        {
            Text = "RetroLauncher";
            ClientSize = new Size(520, 360);
            MinimumSize = new Size(440, 300);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(11, 16, 32);
            ForeColor = Color.FromArgb(230, 238, 248);
            Font = new Font("Tahoma", 10F, FontStyle.Regular);

            Label title = new Label();
            title.Text = "RETROLAUNCHER";
            title.Font = new Font("Courier New", 19F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(65, 229, 224);
            title.Location = new Point(24, 18);
            title.Size = new Size(470, 34);
            Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Choisissez une console, puis ouvrez son emulateur.";
            subtitle.Location = new Point(26, 58);
            subtitle.Size = new Size(460, 24);
            Controls.Add(subtitle);

            consoles.Location = new Point(24, 94);
            consoles.Size = new Size(470, 170);
            consoles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            consoles.IntegralHeight = false;
            consoles.BackColor = Color.FromArgb(23, 36, 58);
            consoles.ForeColor = Color.White;
            consoles.BorderStyle = BorderStyle.FixedSingle;
            consoles.Font = new Font("Tahoma", 12F, FontStyle.Regular);
            consoles.KeyDown += new KeyEventHandler(ConsoleKeyDown);
            Controls.Add(consoles);

            Button launch = new Button();
            launch.Text = "Lancer";
            launch.Location = new Point(24, 278);
            launch.Size = new Size(130, 36);
            launch.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            launch.Click += new EventHandler(LaunchSelected);
            Controls.Add(launch);
            AcceptButton = launch;

            status.Text = "Chargement de la configuration...";
            status.Location = new Point(170, 284);
            status.Size = new Size(324, 42);
            status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            status.ForeColor = Color.FromArgb(255, 198, 109);
            Controls.Add(status);

            LoadConfiguration();
        }

        private void LoadConfiguration()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RetroLauncher.xml");
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(path);
                XmlNodeList nodes = doc.SelectNodes("/retroLauncher/emulator");
                if (nodes != null)
                {
                    foreach (XmlNode node in nodes)
                    {
                        EmulatorEntry entry = new EmulatorEntry();
                        entry.Id = ReadAttribute(node, "id");
                        entry.Name = ReadAttribute(node, "name");
                        entry.Executable = ReadAttribute(node, "executable");
                        entry.Arguments = ReadAttribute(node, "arguments");
                        if (entry.Name.Length > 0) entries.Add(entry);
                    }
                }
                if (entries.Count == 0) status.Text = "Aucune console dans RetroLauncher.xml.";
            }
            catch (Exception ex)
            {
                status.Text = "Configuration absente ou invalide : " + ex.Message;
            }

            consoles.Items.Clear();
            foreach (EmulatorEntry entry in entries) consoles.Items.Add(entry.Name);
            if (consoles.Items.Count > 0) consoles.SelectedIndex = 0;
        }

        private static string ReadAttribute(XmlNode node, string name)
        {
            XmlAttribute attribute = node.Attributes[name];
            return attribute == null ? "" : attribute.Value;
        }

        private void ConsoleKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LaunchSelected(this, EventArgs.Empty);
                e.Handled = true;
            }
        }

        private void LaunchSelected(object sender, EventArgs e)
        {
            int index = consoles.SelectedIndex;
            if (index < 0 || index >= entries.Count) return;
            EmulatorEntry entry = entries[index];
            if (entry.Executable.Length == 0)
            {
                status.Text = "Configurez le chemin de " + entry.Name + " dans RetroLauncher.xml.";
                return;
            }
            if (!File.Exists(entry.Executable))
            {
                status.Text = "Emulateur introuvable : " + entry.Executable;
                return;
            }

            try
            {
                ProcessStartInfo info = new ProcessStartInfo();
                info.FileName = entry.Executable;
                info.Arguments = entry.Arguments;
                info.WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(entry.Executable));
                info.UseShellExecute = true;
                Process.Start(info);
                status.Text = entry.Name + " demarre.";
            }
            catch (Exception ex)
            {
                status.Text = "Echec du lancement : " + ex.Message;
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
