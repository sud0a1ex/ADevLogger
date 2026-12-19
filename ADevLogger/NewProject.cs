namespace ADevLogger
{
    public partial class NewProject : Form
    {
        public NewProject()
        {
            InitializeComponent();
        }

        // Opens Folder Browser
        private void ButtonOpenExplorer_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new()
            {
                Description = "Select a folder for your Devlog.",
                UseDescriptionForTitle = true,
                RootFolder = Environment.SpecialFolder.MyDocuments
            };

            folderBrowserDialog.ShowDialog();
            TextBoxDirectory.Text = folderBrowserDialog.SelectedPath;
        }

        // Creates the project
        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            if (TextBoxName.Text == string.Empty || TextBoxDirectory.Text == string.Empty)
                MessageBox.Show("Fill all required information.", "ADevLogger");
            else
            {
                // Initialize project path once
                string ProjectPath = $@"{TextBoxDirectory.Text}\{TextBoxName.Text}";

                // Creates the project directory
                Directory.CreateDirectory(ProjectPath);

                // Creates "Rules" file
                StreamWriter RulesFile = new($@"{ProjectPath}\rules.dvlr");
                RulesFile.Write("-- Visit github.com to check out how to write custom rules.");
                RulesFile.Close();

                // Creates default markdown
                StreamWriter DefaultMarkdown = new($@"{ProjectPath}\default.md");
                DefaultMarkdown.Write("# Welcome to ADevLogger II\nThe newer, classier, and maybe better version of ADevLogger.");
                DefaultMarkdown.Close();

                // Notifies project created
                DialogResult StartProject = MessageBox.Show("Project created. Start now?", "ADevLogger", MessageBoxButtons.YesNo);
                if(StartProject == DialogResult.Yes)
                {
                    // Opens editor
                    MessageBox.Show("Testing.");
                }
            }
        }
    }
}
