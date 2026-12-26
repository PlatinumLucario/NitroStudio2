using Eto.Forms;
using GotaSequenceLib.Playback;
using NitroFileLoader;
using NitroStudio2X.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace NitroStudio2X.Dialogs.Editors
{
    internal class MainWindow : EditorBase
    {
        private Configuration Config;

        // We want to have special trees for each type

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
            if(i.Parent.GetType() == typeof(TreeGridItem))
            {
                TreeGridItem parent = (TreeGridItem)(i.Parent);
                if(parent.Values.First() != "Sequences")
                {
                    MessageBox.Show("This is not a sequence!");
                    return;
                }
            }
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
            tree_items.Clear();

            // Sequences
            List<ITreeGridItem> seq_items = new List<ITreeGridItem>();
            foreach (var s in SA.Sequences)
            {
                TreeGridItem i = new TreeGridItem();
                i.Values = new string[] { "[" + s.Index + "] " + s.Name };
                i.Tag = "entry" + s.Index;
                seq_items.Add(i);
            }
            TreeGridItem seq = new TreeGridItem(seq_items, new string[] { "Sequences" });
            tree_items.Add(seq);

            // Sequence Archvies
            List<ITreeGridItem> seqa_items = new List<ITreeGridItem>();
            foreach (var s in SA.SequenceArchives)
            {
                TreeGridItem i = new TreeGridItem();
                i.Values = new string[] { "[" + s.Index + "] " + s.Name };
                i.Tag = "entry" + s.Index;
                seq_items.Add(i);
            }
            TreeGridItem seqa = new TreeGridItem(seqa_items, new string[] { "Sequence Archives" });
            tree_items.Add(seqa);

            // Banks
            List<ITreeGridItem> bnk_items = new List<ITreeGridItem>();
            foreach (var s in SA.Banks)
            {
                TreeGridItem i = new TreeGridItem();
                i.Values = new string[] { "[" + s.Index + "] " + s.Name };
                i.Tag = "entry" + s.Index;
                bnk_items.Add(i);
            }
            TreeGridItem bnk = new TreeGridItem(bnk_items, new string[] { "Banks" });
            tree_items.Add(bnk);

            // Wave 
            List<ITreeGridItem> wav_items = new List<ITreeGridItem>();
            foreach (var s in SA.WaveArchives)
            {
                TreeGridItem i = new TreeGridItem();
                i.Values = new string[] { "[" + s.Index + "] " + s.Name };
                i.Tag = "entry" + s.Index;
                wav_items.Add(i);
            }
            TreeGridItem wav = new TreeGridItem(wav_items, new string[] { "Wave Archives" });
            tree_items.Add(wav);

            // Sequence Players 
            List<ITreeGridItem> sp_items = new List<ITreeGridItem>();
            foreach (var s in SA.Sequences)
            {
                TreeGridItem i = new TreeGridItem();
                i.Values = new string[] { "[" + s.Index + "] " + s.Name };
                i.Tag = "entry" + s.Index;
                sp_items.Add(i);
            }
            TreeGridItem sp = new TreeGridItem(sp_items, new string[] { "Sequence Players" });
            tree_items.Add(sp);

            // Groups 
            List<ITreeGridItem> grp_items = new List<ITreeGridItem>();
            foreach (var s in SA.Groups)
            {
                TreeGridItem i = new TreeGridItem();
                i.Values = new string[] { "[" + s.Index + "] " + s.Name };
                i.Tag = "entry" + s.Index;
                grp_items.Add(i);
            }
            TreeGridItem grp = new TreeGridItem(grp_items, new string[] { "Groups" });
            tree_items.Add(grp);
            
            // Stream Players 
            List<ITreeGridItem> stp_items = new List<ITreeGridItem>();
            foreach (var s in SA.StreamPlayers)
            {
                TreeGridItem i = new TreeGridItem();
                i.Values = new string[] { "[" + s.Index + "] " + s.Name };
                i.Tag = "entry" + s.Index;
                stp_items.Add(i);
            }
            TreeGridItem stp = new TreeGridItem(stp_items, new string[] { "Stream Players" });
            tree_items.Add(stp);

            // Streams 
            List<ITreeGridItem> strm_items = new List<ITreeGridItem>();
            foreach (var s in SA.Streams)
            {
                TreeGridItem i = new TreeGridItem();
                i.Values = new string[] { "[" + s.Index + "] " + s.Name };
                i.Tag = "entry" + s.Index;
                strm_items.Add(i);
            }
            TreeGridItem strm = new TreeGridItem(strm_items, new string[] { "Streams" });
            tree_items.Add(strm);
        }
    }
}
