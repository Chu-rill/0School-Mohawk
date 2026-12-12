namespace Lab5b
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.doctorGroupBox = new System.Windows.Forms.GroupBox();
            this.doctorPictureBox = new System.Windows.Forms.PictureBox();
            this.titleTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ageTextBox = new System.Windows.Forms.TextBox();
            this.seriesTextBox = new System.Windows.Forms.TextBox();
            this.yearTextBox = new System.Windows.Forms.TextBox();
            this.playedTextBox = new System.Windows.Forms.TextBox();
            this.ageLabel = new System.Windows.Forms.Label();
            this.seriesLabel = new System.Windows.Forms.Label();
            this.yearLabel = new System.Windows.Forms.Label();
            this.playedLabel = new System.Windows.Forms.Label();
            this.doctorComboBox = new System.Windows.Forms.ComboBox();
            this.doctorLabel = new System.Windows.Forms.Label();
            this.companionGroupBox = new System.Windows.Forms.GroupBox();
            this.companionListBox = new System.Windows.Forms.ListBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            this.doctorGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.doctorPictureBox)).BeginInit();
            this.companionGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1003, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q)));
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(135, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // doctorGroupBox
            // 
            this.doctorGroupBox.Controls.Add(this.doctorPictureBox);
            this.doctorGroupBox.Controls.Add(this.titleTextBox);
            this.doctorGroupBox.Controls.Add(this.label1);
            this.doctorGroupBox.Controls.Add(this.ageTextBox);
            this.doctorGroupBox.Controls.Add(this.seriesTextBox);
            this.doctorGroupBox.Controls.Add(this.yearTextBox);
            this.doctorGroupBox.Controls.Add(this.playedTextBox);
            this.doctorGroupBox.Controls.Add(this.ageLabel);
            this.doctorGroupBox.Controls.Add(this.seriesLabel);
            this.doctorGroupBox.Controls.Add(this.yearLabel);
            this.doctorGroupBox.Controls.Add(this.playedLabel);
            this.doctorGroupBox.Controls.Add(this.doctorComboBox);
            this.doctorGroupBox.Controls.Add(this.doctorLabel);
            this.doctorGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.doctorGroupBox.Location = new System.Drawing.Point(12, 38);
            this.doctorGroupBox.Name = "doctorGroupBox";
            this.doctorGroupBox.Size = new System.Drawing.Size(378, 358);
            this.doctorGroupBox.TabIndex = 1;
            this.doctorGroupBox.TabStop = false;
            this.doctorGroupBox.Text = "The Doctor";
            // 
            // doctorPictureBox
            // 
            this.doctorPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.doctorPictureBox.Location = new System.Drawing.Point(210, 140);
            this.doctorPictureBox.Name = "doctorPictureBox";
            this.doctorPictureBox.Size = new System.Drawing.Size(162, 142);
            this.doctorPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.doctorPictureBox.TabIndex = 12;
            this.doctorPictureBox.TabStop = false;
            // 
            // titleTextBox
            // 
            this.titleTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.titleTextBox.Location = new System.Drawing.Point(20, 326);
            this.titleTextBox.Name = "titleTextBox";
            this.titleTextBox.ReadOnly = true;
            this.titleTextBox.Size = new System.Drawing.Size(352, 26);
            this.titleTextBox.TabIndex = 11;
            this.titleTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 295);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 20);
            this.label1.TabIndex = 10;
            this.label1.Text = "First full episode:";
            // 
            // ageTextBox
            // 
            this.ageTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.ageTextBox.Location = new System.Drawing.Point(111, 219);
            this.ageTextBox.Name = "ageTextBox";
            this.ageTextBox.ReadOnly = true;
            this.ageTextBox.Size = new System.Drawing.Size(55, 26);
            this.ageTextBox.TabIndex = 9;
            this.ageTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // seriesTextBox
            // 
            this.seriesTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.seriesTextBox.Location = new System.Drawing.Point(111, 179);
            this.seriesTextBox.Name = "seriesTextBox";
            this.seriesTextBox.ReadOnly = true;
            this.seriesTextBox.Size = new System.Drawing.Size(55, 26);
            this.seriesTextBox.TabIndex = 8;
            this.seriesTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // yearTextBox
            // 
            this.yearTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.yearTextBox.Location = new System.Drawing.Point(111, 137);
            this.yearTextBox.Name = "yearTextBox";
            this.yearTextBox.ReadOnly = true;
            this.yearTextBox.Size = new System.Drawing.Size(55, 26);
            this.yearTextBox.TabIndex = 7;
            this.yearTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // playedTextBox
            // 
            this.playedTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.playedTextBox.Location = new System.Drawing.Point(111, 89);
            this.playedTextBox.Name = "playedTextBox";
            this.playedTextBox.ReadOnly = true;
            this.playedTextBox.Size = new System.Drawing.Size(261, 26);
            this.playedTextBox.TabIndex = 6;
            this.playedTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // ageLabel
            // 
            this.ageLabel.AutoSize = true;
            this.ageLabel.Location = new System.Drawing.Point(6, 225);
            this.ageLabel.Name = "ageLabel";
            this.ageLabel.Size = new System.Drawing.Size(99, 20);
            this.ageLabel.TabIndex = 5;
            this.ageLabel.Text = "Age at Start:";
            // 
            // seriesLabel
            // 
            this.seriesLabel.AutoSize = true;
            this.seriesLabel.Location = new System.Drawing.Point(6, 185);
            this.seriesLabel.Name = "seriesLabel";
            this.seriesLabel.Size = new System.Drawing.Size(58, 20);
            this.seriesLabel.TabIndex = 4;
            this.seriesLabel.Text = "Series:";
            // 
            // yearLabel
            // 
            this.yearLabel.AutoSize = true;
            this.yearLabel.Location = new System.Drawing.Point(6, 140);
            this.yearLabel.Name = "yearLabel";
            this.yearLabel.Size = new System.Drawing.Size(47, 20);
            this.yearLabel.TabIndex = 3;
            this.yearLabel.Text = "Year:";
            // 
            // playedLabel
            // 
            this.playedLabel.AutoSize = true;
            this.playedLabel.Location = new System.Drawing.Point(6, 92);
            this.playedLabel.Name = "playedLabel";
            this.playedLabel.Size = new System.Drawing.Size(80, 20);
            this.playedLabel.TabIndex = 2;
            this.playedLabel.Text = "Played by:";
            // 
            // doctorComboBox
            // 
            this.doctorComboBox.FormattingEnabled = true;
            this.doctorComboBox.Location = new System.Drawing.Point(111, 42);
            this.doctorComboBox.Name = "doctorComboBox";
            this.doctorComboBox.Size = new System.Drawing.Size(261, 28);
            this.doctorComboBox.TabIndex = 1;
            this.doctorComboBox.SelectedIndexChanged += new System.EventHandler(this.doctorComboBox_SelectedIndexChanged);
            // 
            // doctorLabel
            // 
            this.doctorLabel.AutoSize = true;
            this.doctorLabel.Location = new System.Drawing.Point(6, 45);
            this.doctorLabel.Name = "doctorLabel";
            this.doctorLabel.Size = new System.Drawing.Size(61, 20);
            this.doctorLabel.TabIndex = 0;
            this.doctorLabel.Text = "Doctor:";
            // 
            // companionGroupBox
            // 
            this.companionGroupBox.Controls.Add(this.companionListBox);
            this.companionGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.companionGroupBox.Location = new System.Drawing.Point(396, 38);
            this.companionGroupBox.Name = "companionGroupBox";
            this.companionGroupBox.Size = new System.Drawing.Size(382, 358);
            this.companionGroupBox.TabIndex = 2;
            this.companionGroupBox.TabStop = false;
            this.companionGroupBox.Text = "Companions and their first episode with the doctor";
            // 
            // companionListBox
            // 
            this.companionListBox.FormattingEnabled = true;
            this.companionListBox.ItemHeight = 20;
            this.companionListBox.Location = new System.Drawing.Point(6, 43);
            this.companionListBox.Name = "companionListBox";
            this.companionListBox.ScrollAlwaysVisible = true;
            this.companionListBox.Size = new System.Drawing.Size(370, 304);
            this.companionListBox.TabIndex = 0;
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(19, 414);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(0, 13);
            this.statusLabel.TabIndex = 3;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(802, 38);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(174, 189);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 436);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.companionGroupBox);
            this.Controls.Add(this.doctorGroupBox);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Form1";
            this.Text = "Doctor and Companions";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.doctorGroupBox.ResumeLayout(false);
            this.doctorGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.doctorPictureBox)).EndInit();
            this.companionGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.GroupBox doctorGroupBox;
        private System.Windows.Forms.GroupBox companionGroupBox;
        private System.Windows.Forms.Label doctorLabel;
        private System.Windows.Forms.Label yearLabel;
        private System.Windows.Forms.Label playedLabel;
        private System.Windows.Forms.ComboBox doctorComboBox;
        private System.Windows.Forms.TextBox playedTextBox;
        private System.Windows.Forms.Label ageLabel;
        private System.Windows.Forms.Label seriesLabel;
        private System.Windows.Forms.TextBox yearTextBox;
        private System.Windows.Forms.TextBox ageTextBox;
        private System.Windows.Forms.TextBox seriesTextBox;
        private System.Windows.Forms.PictureBox doctorPictureBox;
        private System.Windows.Forms.TextBox titleTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ListBox companionListBox;
    }
}

