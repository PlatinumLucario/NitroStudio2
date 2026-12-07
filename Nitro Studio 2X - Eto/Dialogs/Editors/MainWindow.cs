using Eto.Forms;
using GotaSequenceLib.Playback;
using NitroFileLoader;
using NitroStudio2X.Core;
using System;
using System.Diagnostics;
using System.Linq;

namespace NitroStudio2X.Dialogs.Editors
{
    internal class MainWindow : EditorBase
    {
        private Configuration Config;

        /// <summary>
        /// Mixer.
        /// </summary>
        public Mixer Mixer;

        /// <summary>
        /// Player.
        /// </summary>
        public Player Player;
        public override void Init()
        {
            Config = new Configuration();
            Mixer = new Mixer(Config.Settings["outputWaveDevice"]);
            Player = new Player(Mixer);
            TestPlayBtn.MenuText = "Test Play";
            TestPlayBtn.Executed += TestPlayBtn_Executed;
            Closing += MainWindow_Closing;
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if(Player != null & Player.State == PlayerState.Playing)
            {
                Player.Stop();
            }
        }

        private void TestPlayBtn_Executed(object? sender, EventArgs e)
        {
            TreeGridItem i = (TreeGridItem)(tree.SelectedItem);
            Debug.WriteLine(i.Tag);
            var s = SA.Sequences.Where(x => x.Index == GetIdFromNode(i)).FirstOrDefault();
            try { Player.PrepareForSong(new PlayableBank[] { s.Bank.File }, s.Bank.GetAssociatedWaves()); } catch { MessageBox.Show("Sequence entry has no valid bank hooked up to it!"); return; }
            s.File.ReadCommandData();
            Player.LoadSong(s.File.Commands);
            Player.Play();
        }

        private int GetIdFromNode(TreeGridItem s)
        {
            string str = (string)(s.Values.First());
            return int.Parse(str.Split('[')[1].Split(']')[0]);
        }

        public SoundArchive SA => File as SoundArchive;
        public override void DoInfoStuff()
        {
            tree.DataStore = tree_items;
        }

        public override void UpdateNodes()
        {
            foreach (var s in SA.Sequences)
            {
                TreeGridItem i = new TreeGridItem();
                i.Values = new string[] { "[" + s.Index + "] " + s.Name };
                i.Tag = "entry" + s.Index;
                tree_items.Add(i);
            }
        }
    }
}
