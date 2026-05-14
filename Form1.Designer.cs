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
            components = new System.ComponentModel.Container();
            topPanel = new Panel();
            zoomResetButton = new Button();
            zoomOutButton = new Button();
            zoomInButton = new Button();
            saveImageButton = new Button();
            copyButton = new Button();
            themeComboBox = new ComboBox();
            cancelAiButton = new Button();
            sendAiButton = new Button();
            aiComboBox = new ComboBox();
            renderButton = new Button();
            offlineRenderButton = new Button();
            selectFolderButton = new Button();
            depthNumericUpDown = new NumericUpDown();
            depthLabel = new Label();
            splitContainer1 = new SplitContainer();
            richTextBox1 = new RichTextBox();
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            statusStrip1 = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusProgressBar = new ToolStripProgressBar();
            folderBrowserDialog1 = new FolderBrowserDialog();
            autoRenderTimer = new System.Windows.Forms.Timer(components);
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)depthNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.Controls.Add(zoomResetButton);
            topPanel.Controls.Add(zoomOutButton);
            topPanel.Controls.Add(zoomInButton);
            topPanel.Controls.Add(saveImageButton);
            topPanel.Controls.Add(copyButton);
            topPanel.Controls.Add(themeComboBox);
            topPanel.Controls.Add(cancelAiButton);
            topPanel.Controls.Add(sendAiButton);
            topPanel.Controls.Add(aiComboBox);
            topPanel.Controls.Add(offlineRenderButton);
            topPanel.Controls.Add(renderButton);
            topPanel.Controls.Add(selectFolderButton);
            topPanel.Controls.Add(depthNumericUpDown);
            topPanel.Controls.Add(depthLabel);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(1100, 34);
            topPanel.TabIndex = 0;
            // 
            // zoomResetButton
            // 
            zoomResetButton.Location = new Point(0, 0);
            zoomResetButton.Name = "zoomResetButton";
            zoomResetButton.Size = new Size(40, 24);
            zoomResetButton.TabIndex = 9;
            zoomResetButton.Text = "1:1";
            zoomResetButton.UseVisualStyleBackColor = true;
            zoomResetButton.Click += zoomResetButton_Click;
            // 
            // zoomOutButton
            // 
            zoomOutButton.Location = new Point(0, 0);
            zoomOutButton.Name = "zoomOutButton";
            zoomOutButton.Size = new Size(30, 24);
            zoomOutButton.TabIndex = 8;
            zoomOutButton.Text = "-";
            zoomOutButton.UseVisualStyleBackColor = true;
            zoomOutButton.Click += zoomOutButton_Click;
            // 
            // zoomInButton
            // 
            zoomInButton.Location = new Point(0, 0);
            zoomInButton.Name = "zoomInButton";
            zoomInButton.Size = new Size(30, 24);
            zoomInButton.TabIndex = 7;
            zoomInButton.Text = "+";
            zoomInButton.UseVisualStyleBackColor = true;
            zoomInButton.Click += zoomInButton_Click;
            // 
            // saveImageButton
            // 
            saveImageButton.Location = new Point(0, 0);
            saveImageButton.Name = "saveImageButton";
            saveImageButton.Size = new Size(40, 24);
            saveImageButton.TabIndex = 13;
            saveImageButton.Text = "🖼️";
            saveImageButton.UseVisualStyleBackColor = true;
            saveImageButton.Click += saveImageButton_Click;
            // 
            // copyButton
            // 
            copyButton.Location = new Point(0, 0);
            copyButton.Name = "copyButton";
            copyButton.Size = new Size(40, 24);
            copyButton.TabIndex = 12;
            copyButton.Text = "📄";
            copyButton.UseVisualStyleBackColor = true;
            copyButton.Click += copyButton_Click;
            // 
            // themeComboBox
            // 
            themeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            themeComboBox.FormattingEnabled = true;
            themeComboBox.Items.AddRange(new object[] { "dark", "default", "forest", "neutral" });
            themeComboBox.Location = new Point(0, 0);
            themeComboBox.Name = "themeComboBox";
            themeComboBox.Size = new Size(80, 23);
            themeComboBox.TabIndex = 11;
            themeComboBox.SelectedIndexChanged += themeComboBox_SelectedIndexChanged;
            // 
            // cancelAiButton
            // 
            cancelAiButton.Location = new Point(0, 0);
            cancelAiButton.Name = "cancelAiButton";
            cancelAiButton.Size = new Size(75, 23);
            cancelAiButton.TabIndex = 10;
            cancelAiButton.Text = "取消";
            cancelAiButton.UseVisualStyleBackColor = true;
            cancelAiButton.Visible = false;
            cancelAiButton.Click += cancelAiButton_Click;
            // 
            // sendAiButton
            // 
            sendAiButton.Location = new Point(600, 5);
            sendAiButton.Name = "sendAiButton";
            sendAiButton.Size = new Size(100, 24);
            sendAiButton.TabIndex = 6;
            sendAiButton.Text = "傳送 AI 分析";
            sendAiButton.UseVisualStyleBackColor = true;
            sendAiButton.Click += sendAiButton_Click;
            // 
            // aiComboBox
            // 
            aiComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            aiComboBox.FormattingEnabled = true;
            aiComboBox.Items.AddRange(new object[] { "流程圖", "心智圖" });
            aiComboBox.Location = new Point(475, 6);
            aiComboBox.Name = "aiComboBox";
            aiComboBox.Size = new Size(120, 23);
            aiComboBox.TabIndex = 5;
            // 
            // renderButton
            // 
            renderButton.Location = new Point(270, 5);
            renderButton.Name = "renderButton";
            renderButton.Size = new Size(100, 24);
            renderButton.TabIndex = 3;
            renderButton.Text = "手動繪製";
            renderButton.UseVisualStyleBackColor = true;
            renderButton.Click += renderButton_Click;
            // 
            // offlineRenderButton
            // 
            offlineRenderButton.Location = new Point(375, 5);
            offlineRenderButton.Name = "offlineRenderButton";
            offlineRenderButton.Size = new Size(95, 24);
            offlineRenderButton.TabIndex = 4;
            offlineRenderButton.Text = "本地轉圖";
            offlineRenderButton.UseVisualStyleBackColor = true;
            offlineRenderButton.Click += offlineRenderButton_Click;
            // 
            // selectFolderButton
            // 
            selectFolderButton.Location = new Point(160, 5);
            selectFolderButton.Name = "selectFolderButton";
            selectFolderButton.Size = new Size(100, 24);
            selectFolderButton.TabIndex = 2;
            selectFolderButton.Text = "選擇資料夾";
            selectFolderButton.UseVisualStyleBackColor = true;
            selectFolderButton.Click += selectFolderButton_Click;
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
            // depthLabel
            // 
            depthLabel.AutoSize = true;
            depthLabel.Location = new Point(12, 9);
            depthLabel.Name = "depthLabel";
            depthLabel.Size = new Size(55, 15);
            depthLabel.TabIndex = 0;
            depthLabel.Text = "圖表層數";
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
            splitContainer1.Panel1MinSize = 200;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(webView21);
            splitContainer1.Panel2MinSize = 200;
            splitContainer1.Size = new Size(1100, 712);
            splitContainer1.SplitterDistance = 400;
            splitContainer1.TabIndex = 1;
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(0, 0);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(400, 712);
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
            webView21.Size = new Size(696, 712);
            webView21.TabIndex = 0;
            webView21.ZoomFactor = 1D;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusLabel, statusProgressBar });
            statusStrip1.Location = new Point(0, 746);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1100, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(31, 17);
            statusLabel.Text = "就緒";
            // 
            // statusProgressBar
            // 
            statusProgressBar.Name = "statusProgressBar";
            statusProgressBar.Size = new Size(100, 16);
            statusProgressBar.Visible = false;
            // 
            // autoRenderTimer
            // 
            autoRenderTimer.Interval = 800;
            autoRenderTimer.Tick += autoRenderTimer_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 768);
            Controls.Add(splitContainer1);
            Controls.Add(topPanel);
            Controls.Add(statusStrip1);
            MinimumSize = new Size(800, 600);
            Name = "Form1";
            Text = "DTree - Mermaid AI 視覺化工具";
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)depthNumericUpDown).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel topPanel;
        private Button selectFolderButton;
        private Button renderButton;
        private Button offlineRenderButton;
        private ComboBox aiComboBox;
        private Button sendAiButton;
        private Button cancelAiButton;
        private Button zoomInButton;
        private Button zoomOutButton;
        private Button zoomResetButton;
        private Label depthLabel;
        private NumericUpDown depthNumericUpDown;
        private SplitContainer splitContainer1;
        private RichTextBox richTextBox1;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel statusLabel;
        private ToolStripProgressBar statusProgressBar;
        private FolderBrowserDialog folderBrowserDialog1;
        private ComboBox themeComboBox;
        private Button copyButton;
        private Button saveImageButton;
        private System.Windows.Forms.Timer autoRenderTimer;
    }
}
