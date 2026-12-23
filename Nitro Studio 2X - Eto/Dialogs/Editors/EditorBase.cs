using Eto.Drawing;
using Eto.Forms;
using GotaSoundIO.IO;
using NitroFileLoader;
using NitroStudio2X.Core;
using System;
using System.ComponentModel;
using static System.Net.Mime.MediaTypeNames;
using Application = Eto.Forms.Application;

namespace NitroStudio2X.Dialogs.Editors
{
    /// <summary>
    /// An editor base for files.
    /// </summary>
    [TypeDescriptionProvider(typeof(AbstractCommunicatorProvider))]
    public abstract class EditorBase : Form
	{
        /// <summary>
        /// File type to use.
        /// </summary>
        public IOFile File;

        /// <summary>
        /// External file.
        /// </summary>
        public IOFile ExtFile;

        /// <summary>
        /// File name.
        /// </summary>
        public string FileName;

        /// <summary>
        /// File path.
        /// </summary>
        public string FilePath;

        /// <summary>
        /// Description of the extension.
        /// </summary>
        public string ExtensionDescription;

        /// <summary>
        /// Extension of format.
        /// </summary>
        public string Extension;

        /// <summary>
        /// Editor name.
        /// </summary>
        public string EditorName;

        /// <summary>
        /// Current file open.
        /// </summary>
        public bool FileOpen;

        /// <summary>
        /// Has the file been changed?
        /// </summary>
        public bool FileChanged;

        /// <summary>
        /// File type.
        /// </summary>
        public Type FileType;

        /// <summary>
        /// Other editor.
        /// </summary>
        public EditorBase OtherEditor;

        /// <summary>
        /// Writing info.
        /// </summary>
        public bool WritingInfo;

        public Configuration c = new Configuration();

        // Form Controls
        public TreeGridView tree = new TreeGridView();
        public TreeGridItemCollection tree_items = new TreeGridItemCollection();
        public Command OpenFileBtn = new Command();
        public Command TestPlayBtn = new Command();

        public abstract void Init();

        public EditorBase()
        {
            Init();
            // Initialize Data
            Title = "Nitro Studio 2X";
            Icon = new Icon("../Nitro Studio 2X - Core/Resources/icon.ico");
            MinimumSize = new Size(640, 480);

            OpenFileBtn.MenuText = "Open";
            OpenFileBtn.Executed += OpenFileBtn_Executed;

            GridColumn c = new GridColumn();
            // c.HeaderText = "Test";
            c.DataCell = new TextBoxCell(0);
            tree.Columns.Add(c);

            TreeGridItem i = new TreeGridItem();
            i.Values = new string[] { "Test Item", "Test 2" };
            tree_items.Add(i);
            tree.DataStore = tree_items;

            Content = tree;

			var quitCommand = new Command { MenuText = "Quit", Shortcut = Application.Instance.CommonModifier | Keys.Q };
			quitCommand.Executed += (sender, e) => Application.Instance.Quit();

			var aboutCommand = new Command { MenuText = "About..." };
			aboutCommand.Executed += (sender, e) => new AboutDialog().ShowDialog(this);

			// create menu
			Menu = new MenuBar
			{
				Items =
				{
					// File submenu
					new SubMenuItem { Text = "&File", Items = { OpenFileBtn } },
                    new SubMenuItem { Text = "&Tests", Items = { TestPlayBtn } },
					// new SubMenuItem { Text = "&Edit", Items = { /* commands/items */ } },
					// new SubMenuItem { Text = "&View", Items = { /* commands/items */ } },
				},
				ApplicationItems =
				{
					// application (OS X) or file menu (others)
					new ButtonMenuItem { Text = "&Preferences..." },
				},
				QuitItem = quitCommand,
				AboutItem = aboutCommand
			};
		}

        private void OpenFileBtn_Executed(object? sender, EventArgs e)
        {
            OpenFileDialog o = new OpenFileDialog();
            o.Filters.Add(new FileFilter("Sound Archive", new string[] { "*.sdat" }));
            o.Title = "Open Sound Archive";
            DialogResult r = o.ShowDialog(this);
            if(r == DialogResult.Ok)
            {
                //Set value.
                File = (IOFile)Activator.CreateInstance(typeof(SoundArchive));
                ExtFile = null;
                FilePath = o.FileName;
                Title = "Nitro Studio 2X" + " - " + o.FileName;
                FileOpen = true;
                FileChanged = false;

                //Read data.
                File.Read(o.FileName);

                //Update.
                UpdateNodes();
                DoInfoStuff();
            }
        }

        public abstract void DoInfoStuff();

        public abstract void UpdateNodes();
    }
    public class AbstractCommunicatorProvider : TypeDescriptionProvider
    {
        public AbstractCommunicatorProvider() : base(TypeDescriptor.GetProvider(typeof(Control)))
        {
        }
        public override Type GetReflectionType(Type objectType, object instance)
        {
            return typeof(Control);
        }
        public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
        {
            objectType = typeof(Control);
            return base.CreateInstance(provider, objectType, argTypes, args);
        }
    }
}
