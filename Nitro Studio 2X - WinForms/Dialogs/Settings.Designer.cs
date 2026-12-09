namespace NitroStudio2
{
    partial class Settings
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
            btnCancel = new Button();
            btnApply = new Button();
            btnOk = new Button();
            tabControl1 = new TabControl();
            genSettings = new TabPage();
            writeNames = new CheckBox();
            sdSettings = new TabPage();
            label1 = new Label();
            cbWaveOutput = new ComboBox();
            lblInput = new Label();
            cbMidiInput = new ComboBox();
            inSettings = new TabPage();
            virtualPiano = new CheckBox();
            comboHeap = new ComboBox();
            lHeapsizes = new Label();
            cvSettings = new TabPage();
            groupBox1 = new GroupBox();
            label2 = new Label();
            comboEncoding = new ComboBox();
            seqGroup = new GroupBox();
            lImportTool = new Label();
            comboExport = new ComboBox();
            lExportTool = new Label();
            comboImport = new ComboBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            checkForUpdatesBtn = new CheckBox();
            tabControl1.SuspendLayout();
            genSettings.SuspendLayout();
            sdSettings.SuspendLayout();
            inSettings.SuspendLayout();
            cvSettings.SuspendLayout();
            groupBox1.SuspendLayout();
            seqGroup.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(5, 376);
            btnCancel.Margin = new Padding(4, 3, 4, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 27);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnApply
            // 
            btnApply.Location = new Point(252, 376);
            btnApply.Margin = new Padding(4, 3, 4, 3);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(88, 27);
            btnApply.TabIndex = 4;
            btnApply.Text = "Apply";
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += btnApply_Click;
            // 
            // btnOk
            // 
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(346, 376);
            btnOk.Margin = new Padding(4, 3, 4, 3);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(88, 27);
            btnOk.TabIndex = 5;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(genSettings);
            tabControl1.Controls.Add(sdSettings);
            tabControl1.Controls.Add(inSettings);
            tabControl1.Controls.Add(cvSettings);
            tabControl1.Dock = DockStyle.Top;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(455, 369);
            tabControl1.TabIndex = 9;
            // 
            // genSettings
            // 
            genSettings.Controls.Add(groupBox3);
            genSettings.Controls.Add(groupBox2);
            genSettings.Location = new Point(4, 24);
            genSettings.Margin = new Padding(4, 3, 4, 3);
            genSettings.Name = "genSettings";
            genSettings.Padding = new Padding(4, 3, 4, 3);
            genSettings.Size = new Size(447, 341);
            genSettings.TabIndex = 0;
            genSettings.Text = "General Settings";
            genSettings.UseVisualStyleBackColor = true;
            // 
            // writeNames
            // 
            writeNames.AutoSize = true;
            writeNames.Checked = true;
            writeNames.CheckState = CheckState.Checked;
            writeNames.Location = new Point(7, 22);
            writeNames.Margin = new Padding(4, 3, 4, 3);
            writeNames.Name = "writeNames";
            writeNames.Size = new Size(139, 19);
            writeNames.TabIndex = 6;
            writeNames.Text = "Write Names of Files?";
            writeNames.UseVisualStyleBackColor = true;
            writeNames.CheckedChanged += writeNames_CheckedChanged;
            // 
            // sdSettings
            // 
            sdSettings.Controls.Add(label1);
            sdSettings.Controls.Add(cbWaveOutput);
            sdSettings.Controls.Add(lblInput);
            sdSettings.Controls.Add(cbMidiInput);
            sdSettings.Location = new Point(4, 24);
            sdSettings.Margin = new Padding(4, 3, 4, 3);
            sdSettings.Name = "sdSettings";
            sdSettings.Padding = new Padding(4, 3, 4, 3);
            sdSettings.Size = new Size(447, 341);
            sdSettings.TabIndex = 1;
            sdSettings.Text = "Device Settings";
            sdSettings.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 35);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(77, 15);
            label1.TabIndex = 3;
            label1.Text = "Wave Output";
            // 
            // cbWaveOutput
            // 
            cbWaveOutput.DropDownStyle = ComboBoxStyle.DropDownList;
            cbWaveOutput.FormattingEnabled = true;
            cbWaveOutput.Location = new Point(97, 31);
            cbWaveOutput.Margin = new Padding(4, 3, 4, 3);
            cbWaveOutput.Name = "cbWaveOutput";
            cbWaveOutput.Size = new Size(332, 23);
            cbWaveOutput.TabIndex = 2;
            cbWaveOutput.SelectedIndexChanged += cbWaveOutput_SelectedIndexChanged;
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Location = new Point(7, 7);
            lblInput.Margin = new Padding(4, 0, 4, 0);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(63, 15);
            lblInput.TabIndex = 1;
            lblInput.Text = "MIDI Input";
            // 
            // cbMidiInput
            // 
            cbMidiInput.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMidiInput.FormattingEnabled = true;
            cbMidiInput.Location = new Point(97, 3);
            cbMidiInput.Margin = new Padding(4, 3, 4, 3);
            cbMidiInput.Name = "cbMidiInput";
            cbMidiInput.Size = new Size(332, 23);
            cbMidiInput.TabIndex = 0;
            cbMidiInput.SelectedIndexChanged += cbMidiInput_SelectedIndexChanged;
            // 
            // inSettings
            // 
            inSettings.Controls.Add(virtualPiano);
            inSettings.Controls.Add(comboHeap);
            inSettings.Controls.Add(lHeapsizes);
            inSettings.Location = new Point(4, 24);
            inSettings.Margin = new Padding(4, 3, 4, 3);
            inSettings.Name = "inSettings";
            inSettings.Size = new Size(447, 341);
            inSettings.TabIndex = 2;
            inSettings.Text = "Interface Settings";
            inSettings.UseVisualStyleBackColor = true;
            // 
            // virtualPiano
            // 
            virtualPiano.AutoSize = true;
            virtualPiano.Location = new Point(9, 27);
            virtualPiano.Name = "virtualPiano";
            virtualPiano.Size = new Size(125, 19);
            virtualPiano.TabIndex = 2;
            virtualPiano.Text = "Show Virtual Piano";
            virtualPiano.UseVisualStyleBackColor = true;
            virtualPiano.CheckedChanged += virtualPiano_CheckedChanged;
            // 
            // comboHeap
            // 
            comboHeap.DropDownStyle = ComboBoxStyle.DropDownList;
            comboHeap.FormattingEnabled = true;
            comboHeap.Items.AddRange(new object[] { "Hexadecimal (0xFF)", "Decimal (255)" });
            comboHeap.Location = new Point(147, 6);
            comboHeap.Margin = new Padding(4, 3, 4, 3);
            comboHeap.Name = "comboHeap";
            comboHeap.Size = new Size(289, 23);
            comboHeap.TabIndex = 1;
            comboHeap.SelectedIndexChanged += comboHeap_SelectedIndexChanged;
            // 
            // lHeapsizes
            // 
            lHeapsizes.AutoSize = true;
            lHeapsizes.Location = new Point(9, 9);
            lHeapsizes.Margin = new Padding(4, 0, 4, 0);
            lHeapsizes.Name = "lHeapsizes";
            lHeapsizes.Size = new Size(120, 15);
            lHeapsizes.TabIndex = 0;
            lHeapsizes.Text = "Display Heap Sizes in:";
            // 
            // cvSettings
            // 
            cvSettings.Controls.Add(groupBox1);
            cvSettings.Controls.Add(seqGroup);
            cvSettings.Location = new Point(4, 24);
            cvSettings.Name = "cvSettings";
            cvSettings.Size = new Size(447, 341);
            cvSettings.TabIndex = 3;
            cvSettings.Text = "Conversion Settings";
            cvSettings.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(comboEncoding);
            groupBox1.Location = new Point(8, 89);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(422, 54);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "PCM Importing";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 19);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 9;
            label2.Text = "Encoding";
            // 
            // comboEncoding
            // 
            comboEncoding.DropDownStyle = ComboBoxStyle.DropDownList;
            comboEncoding.FormattingEnabled = true;
            comboEncoding.Items.AddRange(new object[] { "PCM8", "PCM16", "IMA-ADPCM" });
            comboEncoding.Location = new Point(101, 15);
            comboEncoding.Margin = new Padding(4, 3, 4, 3);
            comboEncoding.Name = "comboEncoding";
            comboEncoding.Size = new Size(314, 23);
            comboEncoding.TabIndex = 11;
            comboEncoding.SelectedIndexChanged += comboEncoding_SelectedIndexChanged;
            // 
            // seqGroup
            // 
            seqGroup.Controls.Add(lImportTool);
            seqGroup.Controls.Add(comboExport);
            seqGroup.Controls.Add(lExportTool);
            seqGroup.Controls.Add(comboImport);
            seqGroup.Location = new Point(8, 3);
            seqGroup.Name = "seqGroup";
            seqGroup.Size = new Size(422, 80);
            seqGroup.TabIndex = 13;
            seqGroup.TabStop = false;
            seqGroup.Text = "Sequence Conversion";
            // 
            // lImportTool
            // 
            lImportTool.AutoSize = true;
            lImportTool.Location = new Point(7, 19);
            lImportTool.Margin = new Padding(4, 0, 4, 0);
            lImportTool.Name = "lImportTool";
            lImportTool.Size = new Size(88, 15);
            lImportTool.TabIndex = 9;
            lImportTool.Text = "Import Method";
            // 
            // comboExport
            // 
            comboExport.DropDownStyle = ComboBoxStyle.DropDownList;
            comboExport.FormattingEnabled = true;
            comboExport.Items.AddRange(new object[] { "Nitro Studio", "Sseq2Midi" });
            comboExport.Location = new Point(101, 46);
            comboExport.Margin = new Padding(4, 3, 4, 3);
            comboExport.Name = "comboExport";
            comboExport.Size = new Size(314, 23);
            comboExport.TabIndex = 12;
            // 
            // lExportTool
            // 
            lExportTool.AutoSize = true;
            lExportTool.Location = new Point(7, 50);
            lExportTool.Margin = new Padding(4, 0, 4, 0);
            lExportTool.Name = "lExportTool";
            lExportTool.Size = new Size(85, 15);
            lExportTool.TabIndex = 10;
            lExportTool.Text = "Export Method";
            // 
            // comboImport
            // 
            comboImport.DropDownStyle = ComboBoxStyle.DropDownList;
            comboImport.FormattingEnabled = true;
            comboImport.Items.AddRange(new object[] { "Nitro Studio", "Midi2Sseq", "Nintendo Tools" });
            comboImport.Location = new Point(101, 15);
            comboImport.Margin = new Padding(4, 3, 4, 3);
            comboImport.Name = "comboImport";
            comboImport.Size = new Size(314, 23);
            comboImport.TabIndex = 11;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(writeNames);
            groupBox2.Location = new Point(7, 6);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(432, 47);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Archive Settings";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(checkForUpdatesBtn);
            groupBox3.Location = new Point(7, 59);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(432, 52);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Update Settings";
            // 
            // checkForUpdatesBtn
            // 
            checkForUpdatesBtn.AutoSize = true;
            checkForUpdatesBtn.Checked = true;
            checkForUpdatesBtn.CheckState = CheckState.Checked;
            checkForUpdatesBtn.Location = new Point(7, 22);
            checkForUpdatesBtn.Margin = new Padding(4, 3, 4, 3);
            checkForUpdatesBtn.Name = "checkForUpdatesBtn";
            checkForUpdatesBtn.Size = new Size(205, 19);
            checkForUpdatesBtn.TabIndex = 7;
            checkForUpdatesBtn.Text = "Automatically Check for Updates?";
            checkForUpdatesBtn.UseVisualStyleBackColor = true;
            checkForUpdatesBtn.CheckedChanged += checkForUpdatesBtn_CheckedChanged;
            // 
            // Settings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(455, 412);
            Controls.Add(tabControl1);
            Controls.Add(btnOk);
            Controls.Add(btnApply);
            Controls.Add(btnCancel);
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Settings";
            ShowIcon = false;
            Text = "Settings";
            Load += Settings_Load;
            tabControl1.ResumeLayout(false);
            genSettings.ResumeLayout(false);
            sdSettings.ResumeLayout(false);
            sdSettings.PerformLayout();
            inSettings.ResumeLayout(false);
            inSettings.PerformLayout();
            cvSettings.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            seqGroup.ResumeLayout(false);
            seqGroup.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbWaveOutput;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.ComboBox cbMidiInput;
        public System.Windows.Forms.TabControl tabControl1;
        public System.Windows.Forms.TabPage sdSettings;
        private System.Windows.Forms.TabPage inSettings;
        private System.Windows.Forms.ComboBox comboHeap;
        private System.Windows.Forms.Label lHeapsizes;
        private System.Windows.Forms.CheckBox virtualPiano;
        private TabPage cvSettings;
        private TabPage genSettings;
        private CheckBox writeNames;
        private ComboBox comboExport;
        private Label lImportTool;
        private ComboBox comboImport;
        private Label lExportTool;
        private GroupBox groupBox1;
        private Label label2;
        private ComboBox comboEncoding;
        private GroupBox seqGroup;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private CheckBox checkForUpdatesBtn;
    }
}