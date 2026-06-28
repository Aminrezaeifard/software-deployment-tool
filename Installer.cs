using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

class Program
{
    static string[] apps = { "App1", "App2", "App3", "App4", "App5", "App6" };

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Form form = new Form { Text = "App Installer", Width = 450, Height = 550, FormBorderStyle = FormBorderStyle.FixedSingle, MaximizeBox = false, StartPosition = FormStartPosition.CenterScreen, BackColor = Color.FromArgb(240, 240, 240), Font = new Font("Segoe UI", 9) };

        AddLabel(form, "Select Server:", 20, 10);
        ComboBox cmbServer = new ComboBox { Left = 20, Top = 35, Width = 400, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbServer.Items.AddRange(new string[] { "Office (172.18.144.59)", "Factory (172.19.0.12)" });
        cmbServer.SelectedIndex = 0;
        form.Controls.Add(cmbServer);

        AddLabel(form, "Select Softwares:", 20, 90);
        CheckedListBox chkList = new CheckedListBox { Left = 20, Top = 120, Width = 400, Height = 160, CheckOnClick = true, BackColor = Color.White };
        chkList.Items.AddRange(apps);
        form.Controls.Add(chkList);

        Label statusLbl = new Label { Text = "Select The Program And Click Install", Left = 20, Top = 305, Width = 400, Height = 45, Font = new Font("Segoe UI", 12, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
        form.Controls.Add(statusLbl);

        ProgressBar progress = new ProgressBar { Left = 20, Top = 370, Width = 400, Height = 25, Style = ProgressBarStyle.Blocks };
        form.Controls.Add(progress);

        Button btn = new Button { Text = "INSTALL", Left = 150, Top = 420, Width = 150, Height = 40, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        form.Controls.Add(btn);

        btn.Click += delegate {
            if (chkList.CheckedItems.Count == 0) return;
            string serverPath = (cmbServer.SelectedIndex == 0) ? @"File sharing 1" : @"File sharing 2";
            
            btn.Enabled = chkList.Enabled = cmbServer.Enabled = false;
            progress.Style = ProgressBarStyle.Marquee;
            statusLbl.Text = "Installing... Please wait.";

            List<string> installedApps = new List<string>();
            string baseTargetDir = @"C:\App";
            if (!Directory.Exists(baseTargetDir)) Directory.CreateDirectory(baseTargetDir);

            foreach (var item in chkList.CheckedItems) {
                string app = item.ToString();
                try {
                    string appDir = Path.Combine(baseTargetDir, app);
                    if (Directory.Exists(appDir)) Directory.Delete(appDir, true);

                    string zipFile = Path.Combine(baseTargetDir, app + ".zip");
                    File.Copy(Path.Combine(serverPath, app + ".zip"), zipFile, true);

                    ZipFile.ExtractToDirectory(zipFile, baseTargetDir);
                    
                    File.Delete(zipFile);

                    string[] foundExe = Directory.GetFiles(appDir, "App.exe", SearchOption.AllDirectories);
                    if (foundExe.Length > 0) {
                        CreateNormalShortcut(app, foundExe[0]);
                        installedApps.Add(foundExe[0]);
                    }
                } catch (Exception ex) { MessageBox.Show("Error on " + app + ": " + ex.Message); }
            }

            statusLbl.Text = "FINISHED!";
            progress.Style = ProgressBarStyle.Blocks;
            progress.Value = 100;
            MessageBox.Show("All tasks completed!");
            foreach (string exePath in installedApps) RunOnceAsAdmin(exePath);
            btn.Enabled = chkList.Enabled = cmbServer.Enabled = true;
        };
        Application.Run(form);
    }

    static void AddLabel(Form f, string text, int x, int y) { f.Controls.Add(new Label { Text = text, Left = x, Top = y, Width = 350 }); }
    static void CreateNormalShortcut(string name, string targetPath) {
        string lnkPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), name + ".lnk");
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic shortcut = shell.CreateShortcut(lnkPath);
        shortcut.TargetPath = targetPath;
        shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
        shortcut.Save();
    }
    static void RunOnceAsAdmin(string filePath) {
        try { Process.Start(new ProcessStartInfo { FileName = filePath, UseShellExecute = true, Verb = "runas" }); } catch { }
    }
}
