namespace NitroStudio2 {
    partial class CreateStreamTool {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateStreamTool));
            tableLayoutPanel1 = new TableLayoutPanel();
            impFileBox = new TextBox();
            impFileButton = new Button();
            label1 = new Label();
            label2 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            outFileBox = new TextBox();
            outFileButton = new Button();
            outputFormat = new ComboBox();
            label3 = new Label();
            exportButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85.7971F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2029F));
            tableLayoutPanel1.Controls.Add(impFileBox, 0, 0);
            tableLayoutPanel1.Controls.Add(impFileButton, 1, 0);
            tableLayoutPanel1.Location = new Point(14, 33);
            tableLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(402, 33);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // impFileBox
            // 
            impFileBox.Dock = DockStyle.Fill;
            impFileBox.Location = new Point(4, 3);
            impFileBox.Margin = new Padding(4, 3, 4, 3);
            impFileBox.Name = "impFileBox";
            impFileBox.ReadOnly = true;
            impFileBox.Size = new Size(336, 23);
            impFileBox.TabIndex = 0;
            // 
            // impFileButton
            // 
            impFileButton.Dock = DockStyle.Fill;
            impFileButton.Location = new Point(348, 3);
            impFileButton.Margin = new Padding(4, 3, 4, 3);
            impFileButton.Name = "impFileButton";
            impFileButton.Size = new Size(50, 27);
            impFileButton.TabIndex = 1;
            impFileButton.Text = "...";
            impFileButton.UseVisualStyleBackColor = true;
            impFileButton.Click += impFileButton_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(14, 8);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(402, 22);
            label1.TabIndex = 1;
            label1.Text = "Input File:";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.Location = new Point(14, 67);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(402, 22);
            label2.TabIndex = 3;
            label2.Text = "Output File:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85.7971F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2029F));
            tableLayoutPanel2.Controls.Add(outFileBox, 0, 0);
            tableLayoutPanel2.Controls.Add(outFileButton, 1, 0);
            tableLayoutPanel2.Location = new Point(14, 92);
            tableLayoutPanel2.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(402, 33);
            tableLayoutPanel2.TabIndex = 2;
            // 
            // outFileBox
            // 
            outFileBox.Dock = DockStyle.Fill;
            outFileBox.Location = new Point(4, 3);
            outFileBox.Margin = new Padding(4, 3, 4, 3);
            outFileBox.Name = "outFileBox";
            outFileBox.ReadOnly = true;
            outFileBox.Size = new Size(336, 23);
            outFileBox.TabIndex = 0;
            // 
            // outFileButton
            // 
            outFileButton.Dock = DockStyle.Fill;
            outFileButton.Location = new Point(348, 3);
            outFileButton.Margin = new Padding(4, 3, 4, 3);
            outFileButton.Name = "outFileButton";
            outFileButton.Size = new Size(50, 27);
            outFileButton.TabIndex = 1;
            outFileButton.Text = "...";
            outFileButton.UseVisualStyleBackColor = true;
            outFileButton.Click += outFileButton_Click;
            // 
            // outputFormat
            // 
            outputFormat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            outputFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            outputFormat.FormattingEnabled = true;
            outputFormat.Items.AddRange(new object[] { "PCM8", "PCM16", "IMA-ADPCM" });
            outputFormat.Location = new Point(14, 155);
            outputFormat.Margin = new Padding(4, 3, 4, 3);
            outputFormat.Name = "outputFormat";
            outputFormat.Size = new Size(402, 23);
            outputFormat.TabIndex = 4;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.Location = new Point(14, 129);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(402, 22);
            label3.TabIndex = 5;
            label3.Text = "Format:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // exportButton
            // 
            exportButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            exportButton.Location = new Point(14, 186);
            exportButton.Margin = new Padding(4, 3, 4, 3);
            exportButton.Name = "exportButton";
            exportButton.Size = new Size(402, 27);
            exportButton.TabIndex = 6;
            exportButton.Text = "Export";
            exportButton.UseVisualStyleBackColor = true;
            exportButton.Click += exportButton_Click;
            // 
            // CreateStreamTool
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(430, 235);
            Controls.Add(exportButton);
            Controls.Add(label3);
            Controls.Add(outputFormat);
            Controls.Add(label2);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(label1);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "CreateStreamTool";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create Stream";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox impFileBox;
        private System.Windows.Forms.Button impFileButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TextBox outFileBox;
        private System.Windows.Forms.Button outFileButton;
        private System.Windows.Forms.ComboBox outputFormat;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button exportButton;
    }
}