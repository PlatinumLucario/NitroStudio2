using GotaSoundBank.DLS;
using GotaSoundBank.SF2;
using GotaSoundIO.Sound;
using NitroFileLoader;
using NitroStudio2.Dialogs;
using NitroStudio2.Dialogs.Editors;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using NitroStudio2X.Core;
using System.Xml;
using Microsoft.VisualBasic.Devices;
using System.Net;
using System.Runtime.CompilerServices;

namespace NitroStudio2 {
    static class Program {

        /// <summary>
        /// Path.
        /// </summary>
        public static string NitroPath = Application.StartupPath;

        static async Task CheckUpdates()
        {
            for (int i = 0; i < 5; i++)
            {
                Keyboard k = new Keyboard();
                if (k.CtrlKeyDown)
                {
                    DialogResult r = MessageBox.Show("CTRL was held. Do you wish to reset your User Configuration?", "Reset Configuration", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r == DialogResult.Yes)
                    {
                        File.Delete(Configuration.GetConfigPath());
                    } else
                    {
                        break;
                    }
                }
                Thread.Sleep(100);
            }

            if (!Global.c.Settings.ContainsKey("checkForUpdates"))
            {
                DialogResult r2 = MessageBox.Show("Would you like Nitro Studio 2X to automatically check for updates for you?", "Check for Updates?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r2 == DialogResult.Yes)
                {
                    Global.c.Settings["checkForUpdates"] = "true";
                }
                else
                {
                    Global.c.Settings["checkForUpdates"] = "false";
                }
                Global.c.WriteConfig();
            }

            if (Global.c.Settings["checkForUpdates"] == "true")
            {
                HttpClient c = new HttpClient();
                using HttpResponseMessage r = await c.GetAsync("http://nitrostudio2x.github.io/versions.inf");
                r.EnsureSuccessStatusCode();
                string response = await r.Content.ReadAsStringAsync();
                if (response.Split("\n").First() != Global.version && !Global.version.Contains("beta"))
                {
                    DialogResult r2 = MessageBox.Show("A new version of Nitro Studio 2X - " + response.Split("\n").First() + " - is out now. Would you like to visit the GitHub to get the latest version?\n\nYou can turn this message off at any time in Settings.", "Update Avalible", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r2 == DialogResult.Yes)
                    {
                        Process p = new Process();
                        Process.Start(new ProcessStartInfo { FileName = "https://github.com/NitroStudio2X/NitroStudio2X/releases/latest", UseShellExecute = true });
                    }
                }
            }
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args) {
            
            //Start.
            Application.EnableVisualStyles();
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.SetCompatibleTextRenderingDefault(false);

            CheckUpdates();
            CheckUpdates().Wait();

            try
            {
                //Argument mode.
                if (args.Length > 0)
                {

                    //Switch type.
                    switch (Path.GetExtension(args[0]))
                    {

                        //Sound archive.
                        case ".sdat":
                            Application.Run(new MainWindow(args[0]));
                            break;

                        //Sound sequence.
                        case ".sseq":
                            Application.Run(new SequenceEditor(args[0]));
                            break;

                        //Sound archive.
                        case ".ssar":
                            Application.Run(new SequenceArchiveEditor(args[0]));
                            break;

                        //Sound bank.
                        case ".sbnk":
                            Application.Run(new BankEditor(args[0]));
                            break;

                        //Sound wave archive.
                        case ".swar":
                            Application.Run(new WaveArchiveEditor(args[0]));
                            break;

                        //Stream.
                        case ".strm":
                            RiffWave r = new RiffWave();
                            NitroFileLoader.Stream s = new NitroFileLoader.Stream();
                            s.Read(args[0]);
                            r.FromOtherStreamFile(s);
                            r.Write(MainWindow.NitroPath + "/" + "tmpStream" + 0 + ".wav");
                            Application.Run(new StreamPlayer(null, MainWindow.NitroPath + "/" + "tmpStream" + 0 + ".wav", Path.GetFileNameWithoutExtension(args[0])));
                            break;

                    }

                }
                else
                {
                    //Start the editor.
                    Application.Run(new MainWindow());

                }
            }
            catch (Exception e)
            {
                if (MessageBox.Show("An exception has occurred, and Nitro Studio 2X will need to close.\nType: " + e.GetType() + "\n\nMessage:\n" + e.Message + "\n\nIf you would like to report this to our GitHub, click on 'Yes'.\n\nA stack trace log has been made at " + NitroStudio2X.Core.Configuration.WriteStackTraceLog(e), "Exception Handler", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) == DialogResult.Yes)
                {
                    Process p = new Process();
                    p.StartInfo.UseShellExecute = true;
                    p.StartInfo.FileName = "https://github.com/NitroStudio2X/NitroStudio2X/issues/new?labels=bug&title=" + e.GetType().Name + "+occurred+in+" + e.Source + "&body=" + e.Message;
                    p.Start();
                }
            }
        }
    }
}
