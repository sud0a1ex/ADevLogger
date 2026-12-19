namespace ADevLogger
{
    partial class NewProject
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TableLayoutMain = new TableLayoutPanel();
            TextBoxDirectory = new TextBox();
            LabelContent1 = new Label();
            TextBoxName = new TextBox();
            LabelContent2 = new Label();
            ButtonOpenExplorer = new Button();
            ButtonCreate = new Button();
            TableLayoutMain.SuspendLayout();
            SuspendLayout();
            // 
            // TableLayoutMain
            // 
            TableLayoutMain.AutoSize = true;
            TableLayoutMain.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            TableLayoutMain.BackColor = Color.Transparent;
            TableLayoutMain.ColumnCount = 2;
            TableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 49F));
            TableLayoutMain.Controls.Add(TextBoxDirectory, 0, 3);
            TableLayoutMain.Controls.Add(LabelContent1, 0, 0);
            TableLayoutMain.Controls.Add(TextBoxName, 0, 1);
            TableLayoutMain.Controls.Add(LabelContent2, 0, 2);
            TableLayoutMain.Controls.Add(ButtonOpenExplorer, 1, 3);
            TableLayoutMain.Controls.Add(ButtonCreate, 0, 4);
            TableLayoutMain.Location = new Point(76, 35);
            TableLayoutMain.Name = "TableLayoutMain";
            TableLayoutMain.RowCount = 5;
            TableLayoutMain.RowStyles.Add(new RowStyle());
            TableLayoutMain.RowStyles.Add(new RowStyle());
            TableLayoutMain.RowStyles.Add(new RowStyle());
            TableLayoutMain.RowStyles.Add(new RowStyle());
            TableLayoutMain.RowStyles.Add(new RowStyle());
            TableLayoutMain.Size = new Size(430, 151);
            TableLayoutMain.TabIndex = 0;
            // 
            // TextBoxDirectory
            // 
            TextBoxDirectory.BackColor = Color.FromArgb(22, 22, 22);
            TextBoxDirectory.BorderStyle = BorderStyle.FixedSingle;
            TextBoxDirectory.ForeColor = Color.LightGray;
            TextBoxDirectory.Location = new Point(3, 84);
            TextBoxDirectory.Margin = new Padding(3, 6, 3, 6);
            TextBoxDirectory.Name = "TextBoxDirectory";
            TextBoxDirectory.PlaceholderText = "Click \"...\" to select a folder.";
            TextBoxDirectory.ReadOnly = true;
            TextBoxDirectory.Size = new Size(375, 26);
            TextBoxDirectory.TabIndex = 3;
            // 
            // LabelContent1
            // 
            LabelContent1.AutoSize = true;
            LabelContent1.Location = new Point(3, 0);
            LabelContent1.Name = "LabelContent1";
            LabelContent1.Size = new Size(108, 20);
            LabelContent1.TabIndex = 0;
            LabelContent1.Text = "Project's Name";
            // 
            // TextBoxName
            // 
            TextBoxName.BackColor = Color.FromArgb(22, 22, 22);
            TextBoxName.BorderStyle = BorderStyle.FixedSingle;
            TableLayoutMain.SetColumnSpan(TextBoxName, 2);
            TextBoxName.ForeColor = Color.WhiteSmoke;
            TextBoxName.Location = new Point(3, 26);
            TextBoxName.Margin = new Padding(3, 6, 3, 6);
            TextBoxName.MaxLength = 128;
            TextBoxName.Name = "TextBoxName";
            TextBoxName.PlaceholderText = "Maximum 128 characters";
            TextBoxName.Size = new Size(375, 26);
            TextBoxName.TabIndex = 1;
            // 
            // LabelContent2
            // 
            LabelContent2.AutoSize = true;
            LabelContent2.Location = new Point(3, 58);
            LabelContent2.Name = "LabelContent2";
            LabelContent2.Size = new Size(131, 20);
            LabelContent2.TabIndex = 2;
            LabelContent2.Text = "Project's Directory";
            // 
            // ButtonOpenExplorer
            // 
            ButtonOpenExplorer.FlatStyle = FlatStyle.Popup;
            ButtonOpenExplorer.Location = new Point(384, 84);
            ButtonOpenExplorer.Margin = new Padding(3, 6, 3, 3);
            ButtonOpenExplorer.Name = "ButtonOpenExplorer";
            ButtonOpenExplorer.Size = new Size(43, 26);
            ButtonOpenExplorer.TabIndex = 4;
            ButtonOpenExplorer.Text = "…";
            ButtonOpenExplorer.UseVisualStyleBackColor = true;
            ButtonOpenExplorer.Click += ButtonOpenExplorer_Click;
            // 
            // ButtonCreate
            // 
            ButtonCreate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TableLayoutMain.SetColumnSpan(ButtonCreate, 2);
            ButtonCreate.FlatStyle = FlatStyle.Popup;
            ButtonCreate.Location = new Point(3, 119);
            ButtonCreate.Name = "ButtonCreate";
            ButtonCreate.Size = new Size(424, 29);
            ButtonCreate.TabIndex = 5;
            ButtonCreate.Text = "Create";
            ButtonCreate.UseVisualStyleBackColor = true;
            ButtonCreate.Click += ButtonCreate_Click;
            // 
            // NewProject
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(20, 20, 20);
            ClientSize = new Size(582, 243);
            Controls.Add(TableLayoutMain);
            Font = new Font("Book Antiqua", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.WhiteSmoke;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewProject";
            Text = "ADevLogger II ▪ New Project";
            TableLayoutMain.ResumeLayout(false);
            TableLayoutMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel TableLayoutMain;
        private TextBox TextBoxDirectory;
        private Label LabelContent1;
        private TextBox TextBoxName;
        private Label LabelContent2;
        private Button ButtonOpenExplorer;
        private Button ButtonCreate;
    }
}