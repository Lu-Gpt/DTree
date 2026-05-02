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
            if (disposing)
            {
                requestCancellationTokenSource?.Cancel();
                requestCancellationTokenSource?.Dispose();
                geminiService?.Dispose();
                components?.Dispose();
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
            inputLabel = new Label();
            promptTextBox = new TextBox();
            sendButton = new Button();
            cancelButton = new Button();
            responseLabel = new Label();
            responseTextBox = new TextBox();
            serviceLabel = new Label();
            serviceComboBox = new ComboBox();
            SuspendLayout();
            // 
            // inputLabel
            // 
            inputLabel.AutoSize = true;
            inputLabel.Location = new Point(24, 20);
            inputLabel.Name = "inputLabel";
            inputLabel.Size = new Size(56, 19);
            inputLabel.TabIndex = 0;
            inputLabel.Text = "輸入文字";
            // 
            // promptTextBox
            // 
            promptTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            promptTextBox.Location = new Point(24, 48);
            promptTextBox.Multiline = true;
            promptTextBox.Name = "promptTextBox";
            promptTextBox.ScrollBars = ScrollBars.Vertical;
            promptTextBox.Size = new Size(752, 120);
            promptTextBox.TabIndex = 1;
            // 
            // sendButton
            // 
            sendButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sendButton.Location = new Point(664, 180);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(112, 34);
            sendButton.TabIndex = 5;
            sendButton.Text = "送出";
            sendButton.UseVisualStyleBackColor = true;
            sendButton.Click += sendButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cancelButton.Enabled = false;
            cancelButton.Location = new Point(536, 180);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(112, 34);
            cancelButton.TabIndex = 4;
            cancelButton.Text = "取消";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // responseLabel
            // 
            responseLabel.AutoSize = true;
            responseLabel.Location = new Point(24, 222);
            responseLabel.Name = "responseLabel";
            responseLabel.Size = new Size(56, 19);
            responseLabel.TabIndex = 6;
            responseLabel.Text = "回應內容";
            // 
            // responseTextBox
            // 
            responseTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            responseTextBox.Location = new Point(24, 250);
            responseTextBox.Multiline = true;
            responseTextBox.Name = "responseTextBox";
            responseTextBox.ReadOnly = true;
            responseTextBox.ScrollBars = ScrollBars.Vertical;
            responseTextBox.Size = new Size(752, 176);
            responseTextBox.TabIndex = 7;
            // 
            // serviceLabel
            // 
            serviceLabel.AutoSize = true;
            serviceLabel.Location = new Point(24, 188);
            serviceLabel.Name = "serviceLabel";
            serviceLabel.Size = new Size(84, 19);
            serviceLabel.TabIndex = 2;
            serviceLabel.Text = "JSON 服務";
            // 
            // serviceComboBox
            // 
            serviceComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            serviceComboBox.FormattingEnabled = true;
            serviceComboBox.Items.AddRange(new object[] { "Newtonsoft.Json", "System.Text.Json + Configuration" });
            serviceComboBox.Location = new Point(120, 184);
            serviceComboBox.Name = "serviceComboBox";
            serviceComboBox.Size = new Size(280, 27);
            serviceComboBox.TabIndex = 3;
            serviceComboBox.SelectedIndexChanged += serviceComboBox_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(serviceComboBox);
            Controls.Add(serviceLabel);
            Controls.Add(responseTextBox);
            Controls.Add(responseLabel);
            Controls.Add(cancelButton);
            Controls.Add(sendButton);
            Controls.Add(promptTextBox);
            Controls.Add(inputLabel);
            Text = "Gemini API Demo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label inputLabel;
        private TextBox promptTextBox;
        private Button sendButton;
        private Button cancelButton;
        private Label responseLabel;
        private TextBox responseTextBox;
        private Label serviceLabel;
        private ComboBox serviceComboBox;
    }
}
