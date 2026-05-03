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
            imagesLabel = new Label();
            selectImagesButton = new Button();
            clearImagesButton = new Button();
            selectedImageCountLabel = new Label();
            selectedImagesListBox = new ListBox();
            sendButton = new Button();
            cancelButton = new Button();
            responseLabel = new Label();
            responseTextBox = new TextBox();
            serviceLabel = new Label();
            serviceComboBox = new ComboBox();
            imageOpenFileDialog = new OpenFileDialog();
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
            promptTextBox.Size = new Size(752, 100);
            promptTextBox.TabIndex = 1;
            // 
            // imagesLabel
            // 
            imagesLabel.AutoSize = true;
            imagesLabel.Location = new Point(24, 166);
            imagesLabel.Name = "imagesLabel";
            imagesLabel.Size = new Size(56, 19);
            imagesLabel.TabIndex = 2;
            imagesLabel.Text = "圖片附件";
            // 
            // selectImagesButton
            // 
            selectImagesButton.Location = new Point(120, 158);
            selectImagesButton.Name = "selectImagesButton";
            selectImagesButton.Size = new Size(112, 34);
            selectImagesButton.TabIndex = 3;
            selectImagesButton.Text = "選取圖片";
            selectImagesButton.UseVisualStyleBackColor = true;
            selectImagesButton.Click += selectImagesButton_Click;
            // 
            // clearImagesButton
            // 
            clearImagesButton.Enabled = false;
            clearImagesButton.Location = new Point(248, 158);
            clearImagesButton.Name = "clearImagesButton";
            clearImagesButton.Size = new Size(112, 34);
            clearImagesButton.TabIndex = 4;
            clearImagesButton.Text = "清除圖片";
            clearImagesButton.UseVisualStyleBackColor = true;
            clearImagesButton.Click += clearImagesButton_Click;
            // 
            // selectedImageCountLabel
            // 
            selectedImageCountLabel.AutoSize = true;
            selectedImageCountLabel.Location = new Point(384, 166);
            selectedImageCountLabel.Name = "selectedImageCountLabel";
            selectedImageCountLabel.Size = new Size(101, 19);
            selectedImageCountLabel.TabIndex = 5;
            selectedImageCountLabel.Text = "已選取 0 張圖片";
            // 
            // selectedImagesListBox
            // 
            selectedImagesListBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            selectedImagesListBox.FormattingEnabled = true;
            selectedImagesListBox.HorizontalScrollbar = true;
            selectedImagesListBox.ItemHeight = 19;
            selectedImagesListBox.Location = new Point(24, 204);
            selectedImagesListBox.Name = "selectedImagesListBox";
            selectedImagesListBox.Size = new Size(752, 61);
            selectedImagesListBox.TabIndex = 6;
            // 
            // sendButton
            // 
            sendButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sendButton.Location = new Point(664, 284);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(112, 34);
            sendButton.TabIndex = 10;
            sendButton.Text = "送出";
            sendButton.UseVisualStyleBackColor = true;
            sendButton.Click += sendButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cancelButton.Enabled = false;
            cancelButton.Location = new Point(536, 284);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(112, 34);
            cancelButton.TabIndex = 9;
            cancelButton.Text = "取消";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // responseLabel
            // 
            responseLabel.AutoSize = true;
            responseLabel.Location = new Point(24, 326);
            responseLabel.Name = "responseLabel";
            responseLabel.Size = new Size(56, 19);
            responseLabel.TabIndex = 11;
            responseLabel.Text = "回應內容";
            // 
            // responseTextBox
            // 
            responseTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            responseTextBox.Location = new Point(24, 354);
            responseTextBox.Multiline = true;
            responseTextBox.Name = "responseTextBox";
            responseTextBox.ReadOnly = true;
            responseTextBox.ScrollBars = ScrollBars.Vertical;
            responseTextBox.Size = new Size(752, 182);
            responseTextBox.TabIndex = 12;
            // 
            // serviceLabel
            // 
            serviceLabel.AutoSize = true;
            serviceLabel.Location = new Point(24, 292);
            serviceLabel.Name = "serviceLabel";
            serviceLabel.Size = new Size(84, 19);
            serviceLabel.TabIndex = 7;
            serviceLabel.Text = "JSON 服務";
            // 
            // serviceComboBox
            // 
            serviceComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            serviceComboBox.FormattingEnabled = true;
            serviceComboBox.Items.AddRange(new object[] { "Newtonsoft.Json", "System.Text.Json + Configuration" });
            serviceComboBox.Location = new Point(120, 288);
            serviceComboBox.Name = "serviceComboBox";
            serviceComboBox.Size = new Size(280, 27);
            serviceComboBox.TabIndex = 8;
            serviceComboBox.SelectedIndexChanged += serviceComboBox_SelectedIndexChanged;
            // 
            // imageOpenFileDialog
            // 
            imageOpenFileDialog.Filter = DTree.Utility.ImageFileUtility.ImageDialogFilter;
            imageOpenFileDialog.Multiselect = true;
            imageOpenFileDialog.Title = "選取圖片";
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 560);
            Controls.Add(serviceComboBox);
            Controls.Add(serviceLabel);
            Controls.Add(responseTextBox);
            Controls.Add(responseLabel);
            Controls.Add(cancelButton);
            Controls.Add(sendButton);
            Controls.Add(selectedImagesListBox);
            Controls.Add(selectedImageCountLabel);
            Controls.Add(clearImagesButton);
            Controls.Add(selectImagesButton);
            Controls.Add(imagesLabel);
            Controls.Add(promptTextBox);
            Controls.Add(inputLabel);
            MinimumSize = new Size(720, 520);
            Text = "Gemini API Demo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label inputLabel;
        private TextBox promptTextBox;
        private Label imagesLabel;
        private Button selectImagesButton;
        private Button clearImagesButton;
        private Label selectedImageCountLabel;
        private ListBox selectedImagesListBox;
        private Button sendButton;
        private Button cancelButton;
        private Label responseLabel;
        private TextBox responseTextBox;
        private Label serviceLabel;
        private ComboBox serviceComboBox;
        private OpenFileDialog imageOpenFileDialog;
    }
}
