using DTree.Model;
using DTree.Service;
using DTree.Utility;

namespace DTree
{
    public partial class Form1 : Form
    {
        private IGeminiService? geminiService;
        private CancellationTokenSource? requestCancellationTokenSource;

        public Form1()
        {
            InitializeComponent();
            serviceComboBox.SelectedIndex = 0;
        }

        private void serviceComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            InitializeGeminiService();
        }

        private void selectImagesButton_Click(object sender, EventArgs e)
        {
            if (imageOpenFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            var existingPaths = GetSelectedImagePaths().ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var fileName in imageOpenFileDialog.FileNames)
            {
                if (existingPaths.Add(fileName))
                {
                    selectedImagesListBox.Items.Add(new SelectedImageItem(fileName));
                }
            }

            UpdateSelectedImageCount();
        }

        private void clearImagesButton_Click(object sender, EventArgs e)
        {
            selectedImagesListBox.Items.Clear();
            UpdateSelectedImageCount();
        }

        private async void sendButton_Click(object sender, EventArgs e)
        {
            if (geminiService is null)
            {
                responseTextBox.Text = "Gemini 服務尚未初始化，請確認 appsettings.json 設定正確。";
                return;
            }

            var prompt = promptTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(prompt))
            {
                responseTextBox.Text = "請先輸入要傳送的文字。";
                return;
            }

            IReadOnlyList<GeminiImageInput> images;
            try
            {
                images = ImageFileUtility.LoadImages(GetSelectedImagePaths());
            }
            catch (Exception ex)
            {
                responseTextBox.Text = ex.Message;
                return;
            }

            requestCancellationTokenSource?.Dispose();
            requestCancellationTokenSource = new CancellationTokenSource();

            SetBusyState(true);
            responseTextBox.Text = "處理中...";

            try
            {
                responseTextBox.Text = await geminiService.GenerateContentAsync(
                    prompt,
                    images,
                    requestCancellationTokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                responseTextBox.Text = "已取消請求。";
            }
            catch (Exception ex)
            {
                responseTextBox.Text = ex.Message;
            }
            finally
            {
                requestCancellationTokenSource?.Dispose();
                requestCancellationTokenSource = null;
                SetBusyState(false);
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            requestCancellationTokenSource?.Cancel();
        }

        private void InitializeGeminiService()
        {
            requestCancellationTokenSource?.Cancel();
            geminiService?.Dispose();
            geminiService = null;

            try
            {
                geminiService = serviceComboBox.SelectedIndex == 1
                    ? GeminiSystemTextJsonService.FromAppSettings()
                    : GeminiService.FromAppSettings();

                sendButton.Enabled = true;
                cancelButton.Enabled = false;
                responseTextBox.Clear();
            }
            catch (Exception ex)
            {
                sendButton.Enabled = false;
                cancelButton.Enabled = false;
                responseTextBox.Text = ex.Message;
            }
        }

        private void SetBusyState(bool isBusy)
        {
            sendButton.Enabled = !isBusy;
            cancelButton.Enabled = isBusy;
            serviceComboBox.Enabled = !isBusy;
            selectImagesButton.Enabled = !isBusy;
            clearImagesButton.Enabled = !isBusy && selectedImagesListBox.Items.Count > 0;
            selectedImagesListBox.Enabled = !isBusy;
        }

        private IReadOnlyList<string> GetSelectedImagePaths()
        {
            return selectedImagesListBox.Items
                .OfType<SelectedImageItem>()
                .Select(item => item.FilePath)
                .ToArray();
        }

        private void UpdateSelectedImageCount()
        {
            selectedImageCountLabel.Text = $"已選取 {selectedImagesListBox.Items.Count} 張圖片";
            clearImagesButton.Enabled = selectedImagesListBox.Items.Count > 0;
        }

        private sealed record SelectedImageItem(string FilePath)
        {
            public override string ToString()
            {
                return Path.GetFileName(FilePath);
            }
        }
    }
}
