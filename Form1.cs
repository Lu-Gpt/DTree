using DTree.Service;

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

            requestCancellationTokenSource?.Dispose();
            requestCancellationTokenSource = new CancellationTokenSource();

            SetBusyState(true);
            responseTextBox.Text = "處理中...";

            try
            {
                responseTextBox.Text = await geminiService.GenerateContentAsync(
                    prompt,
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
        }
    }
}
