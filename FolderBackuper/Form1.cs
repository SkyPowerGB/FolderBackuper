using FolderBackuper.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace FolderBackuper
{
    public partial class FolderBackup : Form
    {


        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private NotifyIcon notify;
       

        public FolderBackup()
        {
            InitializeComponent();
            InitializeTray();
            
            AppTelDataModel md=AppTelDataModelFileMngr.ReadAllAppSettings();
            this.StartPosition = FormStartPosition.CenterScreen;
            if (md == null) { md = new AppTelDataModel(); }
          
            if (md.FoldersToBackup != null)
            {
                foreach (string fp in md.FoldersToBackup)
                {
                    lbFoldersList.Items.Add(fp);
                }
            }
            
            if(md.BackupLocations != null)
            {
               foreach(BackupFolder item in md.BackupLocations)
                {

                    lbBckpLocList.Items.Add(item.BackupFolderPth);
                    Console.WriteLine("addint item:");
                }
            }
           


        }

        
        private void InitializeTray()
        {
            
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("Exit", null, Exit_Click);
            trayMenu.Items.Add("Open", null, Open_Click);

         
            trayIcon = new NotifyIcon()
            {
                Icon = new Icon("assets/FolderBackuperIcon.ico"),
                ContextMenuStrip = trayMenu,
                Visible = true,
                Text = "Folder Backuper"
            };

           
          
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            trayIcon.Visible = true; 
            Application.Exit();
        }

        
        protected override void OnLoad(EventArgs e)
        {


            base.OnLoad(e);
        
           
                this.Show();  

        }

        private void Open_Click(object sender, EventArgs e)
        {
          
            this.Show();
            this.WindowState = FormWindowState.Normal;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);


            if (e.CloseReason == CloseReason.UserClosing)
            {

                DialogResult result = MessageBox.Show(
                    "Do you want to eixt? or your app will minimize to tray ",
                    "Exit Conformation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                   e.Cancel = true;

                    Exit_Click(e,e);
                }
                else
                {
                    e.Cancel = true;
                    this.Hide();

                }

         }


             
            
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm form = new SettingsForm(AppTelDataModelFileMngr.ReadAllAppSettings());
            form.ShowDialog();
        }

        private void btnSelectFolderPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
           var res= dialog.ShowDialog();
            if (res == DialogResult.OK) {
              tbFolderPath.Text=dialog.SelectedPath;
            }
        }

        private void btnSelectBackupPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            var res = dialog.ShowDialog();
            if (res == DialogResult.OK)
            {
                tbBackupsPath.Text = dialog.SelectedPath;

                AppTelDataModel model = AppTelDataModelFileMngr.ReadAllAppSettings();
                if (model == null) { model = new AppTelDataModel(); }
             
               BackupFolder folder = new BackupFolder();
                if (model.BackupLocations == null)
                {
                    model.BackupLocations = new List<BackupFolder>();
                }
                folder.BackupFolderPth=tbBackupsPath.Text;
              
                AppTelDataModelFileMngr.SaveNewAppSettings(model);

            }

        }

        private void btnAddFolderPath_Click(object sender, EventArgs e)
        {
            
            AppTelDataModel model = AppTelDataModelFileMngr.ReadAllAppSettings();
            if (model.FoldersToBackup == null) { model.FoldersToBackup = new List<string>(); }
            if (tbFolderPath.Text == null) { return; }
            model.FoldersToBackup.Add(tbFolderPath.Text);

            Console.WriteLine(FolderFunctionHelper.GetBackupsFolderPath(true, tbFolderPath.Text));

            AppTelDataModelFileMngr.SaveNewAppSettings(model);
            lbFoldersList.DataSource= model.FoldersToBackup;
            tbFolderPath.Text = "";
        }

        private void btnRemoveFolderPath_Click(object sender, EventArgs e)
        {
            if (lbFoldersList.SelectedItem != null)
            {
                
                AppTelDataModel model = AppTelDataModelFileMngr.ReadAllAppSettings();
                model.FoldersToBackup.Remove(lbFoldersList.SelectedItem.ToString());
                AppTelDataModelFileMngr.SaveNewAppSettings(model);
                lbFoldersList.Items.Remove(lbFoldersList.SelectedItem.ToString());
            }
        }

        private void btnKopiraj_Click(object sender, EventArgs e)
        {
            Backuper bc=new Backuper();
            bc.PerformBackup(AppTelDataModelFileMngr.ReadAllAppSettings());

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void addBckpLocBtn_Click(object sender, EventArgs e)
        {
  
            var folderPath=   tbBackupsPath.Text;
            BackupFolder folder=new BackupFolder();
            folder.BackupFolderPth= folderPath;

            if (!lbBckpLocList.Items.Contains(folderPath))
            {
                AppTelDataModel model = AppTelDataModelFileMngr.ReadAllAppSettings();
                lbBckpLocList.Items.Add(folderPath);
                model.BackupLocations.Add(folder);
                AppTelDataModelFileMngr.SaveNewAppSettings(model);



            }
          



        }

        private void bckpLocList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void removeBckpLocBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (lbBckpLocList.SelectedIndex == -1) { return; }

                string backupPth = lbBckpLocList.Items[lbBckpLocList.SelectedIndex].ToString();
                int index = lbBckpLocList.SelectedIndex;


                AppTelDataModel md = AppTelDataModelFileMngr.ReadAllAppSettings();
                md.BackupLocations.RemoveAt(index);


                lbBckpLocList.Items.RemoveAt(index);
                AppTelDataModelFileMngr.SaveNewAppSettings(md);

            }catch(Exception exception) { 
            }
        }

        private void OpenFolder1_Click(object sender, EventArgs e)
        {
            try
            {
                var value = lbFoldersList.SelectedItem.ToString();
                if (value != null) { Backuper.OpenFolder(value); }
            }catch(Exception E) { }
          
        }

        private void OpenFolder2_Click(object sender, EventArgs e)
        {
            try
            {
                var value = lbBckpLocList.SelectedItem.ToString();
                if (value != null) { Backuper.OpenFolder(value); }
            }
            catch (Exception E) { }

        }
    
    
    
       
    }


    
}
