namespace ASCIIArt
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            labelSelectedFile = new Label();
            txtSelectedFile = new TextBox();
            btnBrowse = new Button();
            btnConvert = new Button();
            lblStatus = new Label();
            lnkSavedFile = new LinkLabel();
            openFileDialog = new OpenFileDialog();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 210);
            Controls.Add(lnkSavedFile);
            Controls.Add(lblStatus);
            Controls.Add(btnConvert);
            Controls.Add(btnBrowse);
            Controls.Add(txtSelectedFile);
            Controls.Add(labelSelectedFile);
            MinimumSize = new Size(650, 249);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ASCII Art Converter";

            labelSelectedFile.AutoSize = true;
            labelSelectedFile.Location = new Point(24, 28);
            labelSelectedFile.Name = "labelSelectedFile";
            labelSelectedFile.Size = new Size(76, 15);
            labelSelectedFile.TabIndex = 0;
            labelSelectedFile.Text = "Source file:";

            txtSelectedFile.Location = new Point(24, 52);
            txtSelectedFile.Name = "txtSelectedFile";
            txtSelectedFile.ReadOnly = true;
            txtSelectedFile.Size = new Size(570, 23);
            txtSelectedFile.TabIndex = 1;

            btnBrowse.Location = new Point(612, 51);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(112, 25);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;

            btnConvert.Enabled = false;
            btnConvert.Location = new Point(24, 96);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(112, 32);
            btnConvert.TabIndex = 3;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;

            lblStatus.Location = new Point(24, 142);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(700, 20);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Select an image or video to begin.";

            lnkSavedFile.AutoSize = true;
            lnkSavedFile.Location = new Point(24, 171);
            lnkSavedFile.Name = "lnkSavedFile";
            lnkSavedFile.Size = new Size(95, 15);
            lnkSavedFile.TabIndex = 5;
            lnkSavedFile.TabStop = true;
            lnkSavedFile.Text = "Open saved file";
            lnkSavedFile.Visible = false;
            lnkSavedFile.LinkClicked += lnkSavedFile_LinkClicked;

            openFileDialog.Filter = "Supported files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.mp4;*.mov;*.avi;*.wmv;*.mkv|Image files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Video files|*.mp4;*.mov;*.avi;*.wmv;*.mkv|All files|*.*";
            openFileDialog.Title = "Select an image or video";
        }

        #endregion

        private Label labelSelectedFile;
        private TextBox txtSelectedFile;
        private Button btnBrowse;
        private Button btnConvert;
        private Label lblStatus;
        private LinkLabel lnkSavedFile;
        private OpenFileDialog openFileDialog;
    }
}
