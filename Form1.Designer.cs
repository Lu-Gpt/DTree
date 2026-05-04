namespace DTree
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            topPanel = new Panel();
            depthLabel = new Label();
            depthNumericUpDown = new NumericUpDown();
            splitContainer1 = new SplitContainer();
            richTextBox1 = new RichTextBox();
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)depthNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.Controls.Add(depthNumericUpDown);
            topPanel.Controls.Add(depthLabel);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(800, 34);
            topPanel.TabIndex = 0;
            // 
            // depthLabel
            // 
            depthLabel.AutoSize = true;
            depthLabel.Location = new Point(12, 9);
            depthLabel.Name = "depthLabel";
            depthLabel.Size = new Size(55, 15);
            depthLabel.TabIndex = 0;
            depthLabel.Text = "圖表層數";
            // 
            // depthNumericUpDown
            // 
            depthNumericUpDown.Location = new Point(73, 6);
            depthNumericUpDown.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            depthNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            depthNumericUpDown.Name = "depthNumericUpDown";
            depthNumericUpDown.Size = new Size(64, 23);
            depthNumericUpDown.TabIndex = 1;
            depthNumericUpDown.Value = new decimal(new int[] { 3, 0, 0, 0 });
            depthNumericUpDown.ValueChanged += depthNumericUpDown_ValueChanged;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 34);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(richTextBox1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(webView21);
            splitContainer1.Size = new Size(800, 416);
            splitContainer1.SplitterDistance = 400;
            splitContainer1.TabIndex = 1;
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(0, 0);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(400, 416);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // webView21
            // 
            webView21.AllowExternalDrop = true;
            webView21.CreationProperties = null;
            webView21.DefaultBackgroundColor = Color.White;
            webView21.Dock = DockStyle.Fill;
            webView21.Location = new Point(0, 0);
            webView21.Name = "webView21";
            webView21.Size = new Size(396, 416);
            webView21.TabIndex = 0;
            webView21.ZoomFactor = 1D;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer1);
            Controls.Add(topPanel);
            Name = "Form1";
            Text = "Mermaid Live Editor";
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)depthNumericUpDown).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel topPanel;
        private Label depthLabel;
        private NumericUpDown depthNumericUpDown;
        private SplitContainer splitContainer1;
        private RichTextBox richTextBox1;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
    }
}
