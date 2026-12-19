namespace ADevLogger
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // Opens "New Project" form
        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            new NewProject().ShowDialog();
        }
    }
}
