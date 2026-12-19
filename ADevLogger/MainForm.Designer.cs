namespace ADevLogger
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PanelMenu = new TableLayoutPanel();
            LabelSlogan = new Label();
            PanelMenuButtons = new TableLayoutPanel();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            listBox1 = new ListBox();
            LabelApp = new Label();
            PanelMenu.SuspendLayout();
            PanelMenuButtons.SuspendLayout();
            SuspendLayout();
            // 
            // PanelMenu
            // 
            PanelMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PanelMenu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            PanelMenu.ColumnCount = 1;
            PanelMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            PanelMenu.Controls.Add(LabelSlogan, 0, 1);
            PanelMenu.Controls.Add(PanelMenuButtons, 0, 2);
            PanelMenu.Controls.Add(listBox1, 0, 3);
            PanelMenu.Controls.Add(LabelApp, 0, 0);
            PanelMenu.Location = new Point(221, 41);
            PanelMenu.Name = "PanelMenu";
            PanelMenu.RowCount = 4;
            PanelMenu.RowStyles.Add(new RowStyle());
            PanelMenu.RowStyles.Add(new RowStyle());
            PanelMenu.RowStyles.Add(new RowStyle());
            PanelMenu.RowStyles.Add(new RowStyle());
            PanelMenu.Size = new Size(341, 331);
            PanelMenu.TabIndex = 0;
            // 
            // LabelSlogan
            // 
            LabelSlogan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LabelSlogan.AutoSize = true;
            LabelSlogan.BackColor = Color.Transparent;
            LabelSlogan.Font = new Font("Book Antiqua", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelSlogan.ForeColor = Color.WhiteSmoke;
            LabelSlogan.Location = new Point(3, 54);
            LabelSlogan.Name = "LabelSlogan";
            LabelSlogan.Size = new Size(335, 22);
            LabelSlogan.TabIndex = 1;
            LabelSlogan.Text = "\"Just a simple devlog writer.\"";
            LabelSlogan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PanelMenuButtons
            // 
            PanelMenuButtons.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            PanelMenuButtons.AutoSize = true;
            PanelMenuButtons.ColumnCount = 3;
            PanelMenuButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            PanelMenuButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            PanelMenuButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            PanelMenuButtons.Controls.Add(button3, 2, 0);
            PanelMenuButtons.Controls.Add(button2, 1, 0);
            PanelMenuButtons.Controls.Add(button1, 0, 0);
            PanelMenuButtons.Location = new Point(3, 82);
            PanelMenuButtons.Margin = new Padding(3, 6, 3, 6);
            PanelMenuButtons.Name = "PanelMenuButtons";
            PanelMenuButtons.RowCount = 1;
            PanelMenuButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            PanelMenuButtons.Size = new Size(335, 35);
            PanelMenuButtons.TabIndex = 2;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(22, 22, 22);
            button3.Dock = DockStyle.Top;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Location = new Point(225, 3);
            button3.Name = "button3";
            button3.Size = new Size(107, 29);
            button3.TabIndex = 2;
            button3.Text = "GitHub";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(22, 22, 22);
            button2.Dock = DockStyle.Top;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Location = new Point(114, 3);
            button2.Name = "button2";
            button2.Size = new Size(105, 29);
            button2.TabIndex = 1;
            button2.Text = "Open";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(22, 22, 22);
            button1.Dock = DockStyle.Top;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(3, 3);
            button1.Name = "button1";
            button1.Size = new Size(105, 29);
            button1.TabIndex = 0;
            button1.Text = "Create";
            button1.UseVisualStyleBackColor = false;
            // 
            // listBox1
            // 
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBox1.BackColor = Color.FromArgb(20, 20, 20);
            listBox1.BorderStyle = BorderStyle.FixedSingle;
            listBox1.ForeColor = Color.DarkGray;
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(3, 126);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(335, 202);
            listBox1.TabIndex = 3;
            // 
            // LabelApp
            // 
            LabelApp.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LabelApp.AutoSize = true;
            LabelApp.BackColor = Color.Transparent;
            LabelApp.Font = new Font("Book Antiqua", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelApp.ForeColor = Color.WhiteSmoke;
            LabelApp.ImageAlign = ContentAlignment.MiddleRight;
            LabelApp.Location = new Point(3, 0);
            LabelApp.Name = "LabelApp";
            LabelApp.Size = new Size(335, 54);
            LabelApp.TabIndex = 0;
            LabelApp.Text = "ADevLogger II";
            LabelApp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(20, 20, 20);
            ClientSize = new Size(782, 453);
            Controls.Add(PanelMenu);
            Font = new Font("Book Antiqua", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.WhiteSmoke;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(800, 500);
            Name = "MainForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ADevLogger 2";
            PanelMenu.ResumeLayout(false);
            PanelMenu.PerformLayout();
            PanelMenuButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel PanelMenu;
        private Label LabelApp;
        private Label LabelSlogan;
        private TableLayoutPanel PanelMenuButtons;
        private Button button3;
        private Button button2;
        private Button button1;
        private ListBox listBox1;
    }
}
