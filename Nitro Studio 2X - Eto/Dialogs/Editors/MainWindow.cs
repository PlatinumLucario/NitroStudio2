using Eto.Forms;
using NitroFileLoader;
using System;
using System.Diagnostics;

namespace NitroStudio2X.Dialogs.Editors
{
    internal class MainWindow : EditorBase
    {
        public override void Init()
        {
            TestPlayBtn.MenuText = "Test Play";
            TestPlayBtn.Executed += TestPlayBtn_Executed;
        }

        private void TestPlayBtn_Executed(object? sender, EventArgs e)
        {
            TreeGridItem s = (TreeGridItem)(tree.SelectedItem);
            Debug.WriteLine(s.Tag);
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
