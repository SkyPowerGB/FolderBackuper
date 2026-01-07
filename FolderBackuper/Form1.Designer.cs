namespace FolderBackuper
{
    partial class FolderBackup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FolderBackup));
            this.lbFoldersList = new System.Windows.Forms.ListBox();
            this.tbBackupsPath = new System.Windows.Forms.TextBox();
            this.btnSelectFolderPath = new System.Windows.Forms.Button();
            this.btnAddFolderPath = new System.Windows.Forms.Button();
            this.btnSelectBackupPath = new System.Windows.Forms.Button();
            this.btnRemoveFolderPath = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSettings = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tbFolderPath = new System.Windows.Forms.TextBox();
            this.btnKopiraj = new System.Windows.Forms.Button();
            this.lbBckpLocList = new System.Windows.Forms.ListBox();
            this.removeBckpLocBtn = new System.Windows.Forms.Button();
            this.addBckpLocBtn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.OpenFolder1 = new System.Windows.Forms.Button();
            this.OpenFolder2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbFoldersList
            // 
            this.lbFoldersList.FormattingEnabled = true;
            this.lbFoldersList.Location = new System.Drawing.Point(15, 93);
            this.lbFoldersList.Name = "lbFoldersList";
            this.lbFoldersList.Size = new System.Drawing.Size(277, 329);
            this.lbFoldersList.TabIndex = 0;
            // 
            // tbBackupsPath
            // 
            this.tbBackupsPath.Location = new System.Drawing.Point(390, 46);
            this.tbBackupsPath.Name = "tbBackupsPath";
            this.tbBackupsPath.Size = new System.Drawing.Size(206, 20);
            this.tbBackupsPath.TabIndex = 2;
            // 
            // btnSelectFolderPath
            // 
            this.btnSelectFolderPath.Location = new System.Drawing.Point(227, 43);
            this.btnSelectFolderPath.Name = "btnSelectFolderPath";
            this.btnSelectFolderPath.Size = new System.Drawing.Size(65, 23);
            this.btnSelectFolderPath.TabIndex = 5;
            this.btnSelectFolderPath.Text = "Odaberi";
            this.btnSelectFolderPath.UseVisualStyleBackColor = true;
            this.btnSelectFolderPath.Click += new System.EventHandler(this.btnSelectFolderPath_Click);
            // 
            // btnAddFolderPath
            // 
            this.btnAddFolderPath.Location = new System.Drawing.Point(298, 43);
            this.btnAddFolderPath.Name = "btnAddFolderPath";
            this.btnAddFolderPath.Size = new System.Drawing.Size(75, 23);
            this.btnAddFolderPath.TabIndex = 6;
            this.btnAddFolderPath.Text = "Dodaj";
            this.btnAddFolderPath.UseVisualStyleBackColor = true;
            this.btnAddFolderPath.Click += new System.EventHandler(this.btnAddFolderPath_Click);
            // 
            // btnSelectBackupPath
            // 
            this.btnSelectBackupPath.Location = new System.Drawing.Point(602, 43);
            this.btnSelectBackupPath.Name = "btnSelectBackupPath";
            this.btnSelectBackupPath.Size = new System.Drawing.Size(65, 23);
            this.btnSelectBackupPath.TabIndex = 7;
            this.btnSelectBackupPath.Text = "odaberi";
            this.btnSelectBackupPath.UseVisualStyleBackColor = true;
            this.btnSelectBackupPath.Click += new System.EventHandler(this.btnSelectBackupPath_Click);
            // 
            // btnRemoveFolderPath
            // 
            this.btnRemoveFolderPath.Location = new System.Drawing.Point(298, 93);
            this.btnRemoveFolderPath.Name = "btnRemoveFolderPath";
            this.btnRemoveFolderPath.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveFolderPath.TabIndex = 8;
            this.btnRemoveFolderPath.Text = "Makni";
            this.btnRemoveFolderPath.UseVisualStyleBackColor = true;
            this.btnRemoveFolderPath.Click += new System.EventHandler(this.btnRemoveFolderPath_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Popis Mapa";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(387, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Lokacije za kopije";
            // 
            // btnSettings
            // 
            this.btnSettings.Location = new System.Drawing.Point(673, 439);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(75, 83);
            this.btnSettings.TabIndex = 12;
            this.btnSettings.Text = "postavke";
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Putanja do mape";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbFolderPath
            // 
            this.tbFolderPath.Location = new System.Drawing.Point(15, 43);
            this.tbFolderPath.Name = "tbFolderPath";
            this.tbFolderPath.Size = new System.Drawing.Size(206, 20);
            this.tbFolderPath.TabIndex = 4;
            // 
            // btnKopiraj
            // 
            this.btnKopiraj.Location = new System.Drawing.Point(15, 439);
            this.btnKopiraj.Name = "btnKopiraj";
            this.btnKopiraj.Size = new System.Drawing.Size(652, 83);
            this.btnKopiraj.TabIndex = 13;
            this.btnKopiraj.Text = "Napravi kopiju Sad ->";
            this.btnKopiraj.UseVisualStyleBackColor = true;
            this.btnKopiraj.Click += new System.EventHandler(this.btnKopiraj_Click);
            // 
            // lbBckpLocList
            // 
            this.lbBckpLocList.FormattingEnabled = true;
            this.lbBckpLocList.Location = new System.Drawing.Point(390, 93);
            this.lbBckpLocList.Name = "lbBckpLocList";
            this.lbBckpLocList.Size = new System.Drawing.Size(277, 329);
            this.lbBckpLocList.TabIndex = 14;
            this.lbBckpLocList.SelectedIndexChanged += new System.EventHandler(this.bckpLocList_SelectedIndexChanged);
            // 
            // removeBckpLocBtn
            // 
            this.removeBckpLocBtn.Location = new System.Drawing.Point(673, 93);
            this.removeBckpLocBtn.Name = "removeBckpLocBtn";
            this.removeBckpLocBtn.Size = new System.Drawing.Size(75, 23);
            this.removeBckpLocBtn.TabIndex = 15;
            this.removeBckpLocBtn.Text = "Makni";
            this.removeBckpLocBtn.UseVisualStyleBackColor = true;
            this.removeBckpLocBtn.Click += new System.EventHandler(this.removeBckpLocBtn_Click);
            // 
            // addBckpLocBtn
            // 
            this.addBckpLocBtn.Location = new System.Drawing.Point(673, 43);
            this.addBckpLocBtn.Name = "addBckpLocBtn";
            this.addBckpLocBtn.Size = new System.Drawing.Size(75, 23);
            this.addBckpLocBtn.TabIndex = 16;
            this.addBckpLocBtn.Text = "Dodaj";
            this.addBckpLocBtn.UseVisualStyleBackColor = true;
            this.addBckpLocBtn.Click += new System.EventHandler(this.addBckpLocBtn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(387, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "Lokacije za kopije";
            // 
            // OpenFolder1
            // 
            this.OpenFolder1.Location = new System.Drawing.Point(298, 399);
            this.OpenFolder1.Name = "OpenFolder1";
            this.OpenFolder1.Size = new System.Drawing.Size(75, 23);
            this.OpenFolder1.TabIndex = 18;
            this.OpenFolder1.Text = "Otvori";
            this.OpenFolder1.UseVisualStyleBackColor = true;
            this.OpenFolder1.Click += new System.EventHandler(this.OpenFolder1_Click);
            // 
            // OpenFolder2
            // 
            this.OpenFolder2.Location = new System.Drawing.Point(673, 399);
            this.OpenFolder2.Name = "OpenFolder2";
            this.OpenFolder2.Size = new System.Drawing.Size(75, 23);
            this.OpenFolder2.TabIndex = 19;
            this.OpenFolder2.Text = "Otvori";
            this.OpenFolder2.UseVisualStyleBackColor = true;
            this.OpenFolder2.Click += new System.EventHandler(this.OpenFolder2_Click);
            // 
            // FolderBackup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(756, 580);
            this.Controls.Add(this.OpenFolder2);
            this.Controls.Add(this.OpenFolder1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.addBckpLocBtn);
            this.Controls.Add(this.removeBckpLocBtn);
            this.Controls.Add(this.lbBckpLocList);
            this.Controls.Add(this.btnKopiraj);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRemoveFolderPath);
            this.Controls.Add(this.btnSelectBackupPath);
            this.Controls.Add(this.btnAddFolderPath);
            this.Controls.Add(this.btnSelectFolderPath);
            this.Controls.Add(this.tbFolderPath);
            this.Controls.Add(this.tbBackupsPath);
            this.Controls.Add(this.lbFoldersList);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FolderBackup";
            this.Text = "DataBackup";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbFoldersList;
        private System.Windows.Forms.TextBox tbBackupsPath;
        private System.Windows.Forms.Button btnSelectFolderPath;
        private System.Windows.Forms.Button btnAddFolderPath;
        private System.Windows.Forms.Button btnSelectBackupPath;
        private System.Windows.Forms.Button btnRemoveFolderPath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbFolderPath;
        private System.Windows.Forms.Button btnKopiraj;
        private System.Windows.Forms.ListBox lbBckpLocList;
        private System.Windows.Forms.Button removeBckpLocBtn;
        private System.Windows.Forms.Button addBckpLocBtn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button OpenFolder1;
        private System.Windows.Forms.Button OpenFolder2;
    }
}

