namespace NitroStudio2 {
    partial class SequenceRecorder {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SequenceRecorder));
            tableLayoutPanel1 = new TableLayoutPanel();
            label2 = new Label();
            label1 = new Label();
            loopsBox = new NumericUpDown();
            fadeBox = new CheckBox();
            exportButton = new Button();
            progressBar1 = new ProgressBar();
            lbUpdate = new Label();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)loopsBox).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.Controls.Add(label2, 1, 0);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(loopsBox, 0, 1);
            tableLayoutPanel1.Controls.Add(fadeBox, 1, 1);
            tableLayoutPanel1.Location = new Point(9, 14);
            tableLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            tableLayoutPanel1.Size = new Size(351, 55);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(249, 0);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(98, 12);
            label2.TabIndex = 1;
            label2.Text = "Fade Out:";
            label2.TextAlign = ContentAlignment.BottomCenter;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(4, 0);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(237, 12);
            label1.TabIndex = 0;
            label1.Text = "Number Of Loops:";
            label1.TextAlign = ContentAlignment.BottomCenter;
            // 
            // loopsBox
            // 
            loopsBox.Dock = DockStyle.Fill;
            loopsBox.Location = new Point(4, 15);
            loopsBox.Margin = new Padding(4, 3, 4, 3);
            loopsBox.Name = "loopsBox";
            loopsBox.Size = new Size(237, 23);
            loopsBox.TabIndex = 2;
            loopsBox.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // fadeBox
            // 
            fadeBox.CheckAlign = ContentAlignment.MiddleCenter;
            fadeBox.Checked = true;
            fadeBox.CheckState = CheckState.Checked;
            fadeBox.Dock = DockStyle.Fill;
            fadeBox.Location = new Point(249, 15);
            fadeBox.Margin = new Padding(4, 3, 4, 3);
            fadeBox.Name = "fadeBox";
            fadeBox.Size = new Size(98, 13);
            fadeBox.TabIndex = 3;
            fadeBox.TextAlign = ContentAlignment.MiddleCenter;
            fadeBox.UseVisualStyleBackColor = true;
            // 
            // exportButton
            // 
            exportButton.Location = new Point(9, 75);
            exportButton.Margin = new Padding(4, 3, 4, 3);
            exportButton.Name = "exportButton";
            exportButton.Size = new Size(351, 27);
            exportButton.TabIndex = 1;
            exportButton.Text = "Export";
            exportButton.UseVisualStyleBackColor = true;
            exportButton.Click += exportButton_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(9, 75);
            progressBar1.Margin = new Padding(4, 3, 4, 3);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(351, 27);
            progressBar1.TabIndex = 2;
            // 
            // lbUpdate
            // 
            lbUpdate.AutoSize = true;
            lbUpdate.Location = new Point(9, 57);
            lbUpdate.Margin = new Padding(4, 0, 4, 0);
            lbUpdate.Name = "lbUpdate";
            lbUpdate.Size = new Size(38, 15);
            lbUpdate.TabIndex = 4;
            lbUpdate.Text = "label3";
            // 
            // SequenceRecorder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(368, 112);
            Controls.Add(progressBar1);
            Controls.Add(exportButton);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(lbUpdate);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SequenceRecorder";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sequence Recorder";
            Load += SequenceRecorder_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)loopsBox).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown loopsBox;
        private System.Windows.Forms.CheckBox fadeBox;
        private System.Windows.Forms.Button exportButton;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lbUpdate;
    }
}