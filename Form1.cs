using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using DTree.Service;
using Microsoft.Extensions.Configuration;

namespace DTree
{
    /// <summary>
    /// 應用程式的主要表單，負責 UI 邏輯、資料夾掃描與圖表渲染。
    /// </summary>
    public partial class Form1 : Form
    {
        private IGeminiService? geminiService;
        private CancellationTokenSource? aiCts;
        private List<string> excludedFolders = new List<string>();

        /// <summary>
        /// 初始化 <see cref="Form1"/> 類別的新執行個體。
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            LoadConfiguration();
            ApplyCustomStyles();
            InitializeWebView();
            InitializeGeminiService();
            aiComboBox.SelectedIndex = 0;
            themeComboBox.SelectedIndex = 0;
        }

        /// <summary>
        /// 從設定檔載入掃描排除清單與其他組態。
        /// </summary>
        private void LoadConfiguration()
        {
            try
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .Build();

                excludedFolders = config.GetSection("ScanOptions:ExcludedFolders")
                                        .Get<List<string>>() ?? new List<string> { ".git", "node_modules", "bin", "obj", ".vs" };
            }
            catch
            {
                excludedFolders = new List<string> { ".git", "node_modules", "bin", "obj", ".vs" };
            }
        }

        /// <summary>
        /// 應用自定義的視覺樣式與配色。
        /// </summary>
        private void ApplyCustomStyles()
        {
            // (內容保持不變...)
            // Colors
            Color bgColor = Color.FromArgb(37, 37, 38);       // #252526
            Color panelColor = Color.FromArgb(45, 45, 48);    // #2D2D30
            Color btnPrimary = Color.FromArgb(0, 120, 212);   // #0078D4
            Color btnDanger = Color.FromArgb(209, 52, 56);    // #D13438
            Color btnSuccess = Color.FromArgb(34, 126, 73);   // #227E49
            Color btnSecondary = Color.FromArgb(62, 62, 66);  // #3E3E42
            Color textColor = Color.FromArgb(225, 225, 225);  // #E1E1E1
            Color editorBg = Color.FromArgb(30, 30, 30);      // #1E1E1E

            Font mainFont = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular);
            Font editorFont = new Font("Consolas", 10F, FontStyle.Regular);

            // Form
            this.BackColor = bgColor;
            this.ForeColor = textColor;
            this.Font = mainFont;

            // Top Panel
            topPanel.BackColor = panelColor;
            topPanel.Height = 55; // Slightly taller for better spacing
            depthLabel.ForeColor = textColor;

            // --- 1. Rename and Style Buttons with Emojis ---
            selectFolderButton.Text = "📂 選擇資料夾";
            offlineRenderButton.Text = "🔨 本地生成";
            sendAiButton.Text = "🪄 AI 智慧美化";
            cancelAiButton.Text = "🛑 取消";
            renderButton.Text = "🎨 重新渲染";
            copyButton.Text = "📄 複製";
            saveImageButton.Text = "🖼️ 存圖";
            
            zoomInButton.Text = "➕";
            zoomOutButton.Text = "➖";
            zoomResetButton.Text = "↺";

            // --- 2. Logical Positioning ---
            int margin = 10;
            int currentX = 12;

            // Group 1: Input (Selection & Depth)
            depthLabel.Location = new Point(currentX, 20);
            currentX += depthLabel.Width + 5;
            depthNumericUpDown.Location = new Point(currentX, 17);
            currentX += depthNumericUpDown.Width + 15;
            selectFolderButton.Location = new Point(currentX, 15);
            selectFolderButton.Width = 120;
            currentX += selectFolderButton.Width + 15;

            // Separator 1
            AddSeparator(currentX, topPanel);
            currentX += 15;

            // Group 2: Process (Local & AI)
            offlineRenderButton.Location = new Point(currentX, 15);
            offlineRenderButton.Width = 100;
            currentX += offlineRenderButton.Width + 10;
            
            aiComboBox.Location = new Point(currentX, 17);
            aiComboBox.Width = 80;
            currentX += aiComboBox.Width + 5;

            sendAiButton.Location = new Point(currentX, 15);
            sendAiButton.Width = 130;

            cancelAiButton.Location = new Point(currentX, 15);
            cancelAiButton.Width = 80;
            cancelAiButton.Visible = false;

            currentX += Math.Max(sendAiButton.Width, cancelAiButton.Width) + 15;

            // Separator 2
            AddSeparator(currentX, topPanel);
            currentX += 15;

            // Group 3: Rendering & Utilities
            renderButton.Location = new Point(currentX, 15);
            renderButton.Width = 100;
            currentX += renderButton.Width + 10;

            themeComboBox.Location = new Point(currentX, 17);
            themeComboBox.Width = 80;
            currentX += themeComboBox.Width + 10;

            copyButton.Location = new Point(currentX, 15);
            copyButton.Width = 70;
            currentX += copyButton.Width + 5;

            saveImageButton.Location = new Point(currentX, 15);
            saveImageButton.Width = 70;
            currentX += saveImageButton.Width + 15;

            // Separator 3
            AddSeparator(currentX, topPanel);
            currentX += 15;

            // Group 4: Zoom (Sequential flow to prevent overlap)
            zoomInButton.Location = new Point(currentX, 15);
            zoomInButton.Width = 35;
            currentX += zoomInButton.Width + 5;

            zoomOutButton.Location = new Point(currentX, 15);
            zoomOutButton.Width = 35;
            currentX += zoomOutButton.Width + 5;

            zoomResetButton.Location = new Point(currentX, 15);
            zoomResetButton.Width = 45;

            // --- 3. Style All Controls ---
            foreach (var btn in topPanel.Controls.OfType<Button>())
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.ForeColor = Color.White;
                btn.Cursor = Cursors.Hand;
                btn.Height = 26;
                btn.Font = new Font(mainFont.FontFamily, 9F, FontStyle.Bold);

                if (btn == sendAiButton) {
                    btn.BackColor = btnPrimary;
                } else if (btn == cancelAiButton) {
                    btn.BackColor = btnDanger;
                } else if (btn == offlineRenderButton || btn == renderButton) {
                    btn.BackColor = btnSuccess;
                } else if (btn == copyButton || btn == saveImageButton) {
                    btn.BackColor = Color.FromArgb(80, 80, 80);
                } else {
                    btn.BackColor = btnSecondary;
                }
            }

            // Editor
            richTextBox1.BackColor = editorBg;
            richTextBox1.ForeColor = Color.FromArgb(212, 212, 212);
            richTextBox1.Font = editorFont;
            richTextBox1.BorderStyle = BorderStyle.None;

            // ComboBoxes & NumericUpDown
            foreach (var cb in topPanel.Controls.OfType<ComboBox>()) {
                cb.BackColor = btnSecondary;
                cb.ForeColor = Color.White;
                cb.FlatStyle = FlatStyle.Flat;
            }

            depthNumericUpDown.BackColor = btnSecondary;
            depthNumericUpDown.ForeColor = Color.White;
            depthNumericUpDown.BorderStyle = BorderStyle.None;

            // StatusStrip
            statusStrip1.BackColor = panelColor;
            statusStrip1.ForeColor = textColor;

            // SplitContainer
            splitContainer1.SplitterWidth = 6;
            splitContainer1.BackColor = bgColor;
            splitContainer1.ForeColor = Color.FromArgb(60, 60, 60); 
        }

        private void AddSeparator(int x, Panel panel)
        {
            Panel sep = new Panel();
            sep.BackColor = Color.FromArgb(80, 80, 80);
            sep.Width = 1;
            sep.Height = 24;
            sep.Location = new Point(x, 15);
            panel.Controls.Add(sep);
        }

        /// <summary>
        /// 初始化 Gemini AI 服務。
        /// </summary>
        private void InitializeGeminiService()
        {
            try
            {
                geminiService = GeminiSystemTextJsonService.FromAppSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初始化 AI 服務失敗: {ex.Message}");
            }
        }

        /// <summary>
        /// 初始化 WebView2 元件並導向至本地 HTML 渲染器。
        /// </summary>
        private async void InitializeWebView()
        {
            await webView21.EnsureCoreWebView2Async(null);
            
            string wwwroot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot");
            if (!Directory.Exists(wwwroot))
            {
                wwwroot = Path.Combine(Application.StartupPath, "..", "..", "..", "wwwroot");
            }
            
            webView21.CoreWebView2.SetVirtualHostNameToFolderMapping("dtree.local", wwwroot, Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);
            webView21.Source = new Uri("http://dtree.local/index.html");

            richTextBox1.Text = "graph TD\n    A[Start] --> B{Is it working?}\n    B -- Yes --> C[Great!]\n    B -- No --> D[Check console]";
        }

        /// <summary>
        /// 遞迴掃描資料夾結構並轉換為 JSON 物件。
        /// </summary>
        /// <param name="path">資料夾路徑。</param>
        /// <returns>代表資料夾結構的字典物件。</returns>
        private object GetDirectoryStructure(string path)
        {
            var directoryInfo = new DirectoryInfo(path);
            var result = new Dictionary<string, object>();

            var files = directoryInfo.GetFiles().Select(f => f.Name).ToArray();
            result["files"] = files;

            foreach (var subDir in directoryInfo.GetDirectories())
            {
                // Smart Scan: Filter out folders from config
                if (excludedFolders.Any(f => f.Equals(subDir.Name, StringComparison.OrdinalIgnoreCase)) || 
                    subDir.Attributes.HasFlag(FileAttributes.Hidden))
                    continue;

                result[subDir.Name] = GetDirectoryStructure(subDir.FullName);
            }

            return result;
        }

        /// <summary>
        /// 安全地在 WebView2 中執行 JavaScript 程式碼。
        /// </summary>
        /// <param name="script">JS 腳本。</param>
        private async Task SafeExecuteScriptAsync(string script)
        {
            if (webView21.CoreWebView2 != null)
            {
                try { await webView21.ExecuteScriptAsync(script); }
                catch { statusLabel.Text = "JS 執行失敗"; }
            }
        }

        /// <summary>
        /// 將指定的內容渲染為圖表。
        /// </summary>
        private async Task RenderCurrentDiagramAsync()
        {
            if (webView21.CoreWebView2 != null)
            {
                string code = JsonSerializer.Serialize(richTextBox1.Text);
                int depth = (int)depthNumericUpDown.Value;
                await SafeExecuteScriptAsync($"window.renderMermaid({code}, {depth})");
            }
        }

        /// <summary>
        /// 將 JSON 結構轉換為本地預設的 Mermaid 語法。
        /// </summary>
        private string ConvertJsonToMermaid(string json, string type)
        {
            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var data = JsonSerializer.Deserialize<Dictionary<string, object>>(json, options);
                if (data == null) return "";

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                if (type == "心智圖")
                {
                    sb.AppendLine("mindmap");
                    sb.AppendLine("  root");
                    AppendMindmapNodes(sb, data, 2);
                }
                else
                {
                    sb.AppendLine("graph TD");
                    AppendFlowchartNodes(sb, "root", data);
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"JSON 轉換失敗: {ex.Message}");
                return "";
            }
        }

        // (其餘事件處理常式保持不變...)
        private void selectFolderButton_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    statusLabel.Text = "正在掃描資料夾...";
                    var structure = GetDirectoryStructure(folderBrowserDialog1.SelectedPath);
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    richTextBox1.Text = JsonSerializer.Serialize(structure, options);
                    statusLabel.Text = "掃描完成 (已依設定自動過濾資料夾)";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"掃描資料夾時發生錯誤: {ex.Message}");
                }
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            autoRenderTimer.Stop();
            autoRenderTimer.Start();
        }

        private async void autoRenderTimer_Tick(object sender, EventArgs e)
        {
            autoRenderTimer.Stop();
            await RenderCurrentDiagramAsync();
        }

        private void copyButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(richTextBox1.Text)) {
                Clipboard.SetText(richTextBox1.Text);
                statusLabel.Text = "語法已複製到剪貼簿";
            }
        }

        private async void saveImageButton_Click(object sender, EventArgs e)
        {
            await SafeExecuteScriptAsync("window.exportAsSVG()");
            statusLabel.Text = "正在匯出圖片...";
        }

        private async void themeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string theme = themeComboBox.SelectedItem?.ToString() ?? "dark";
            await SafeExecuteScriptAsync($"window.changeTheme('{theme}')");
            await RenderCurrentDiagramAsync();
        }

        // --- Handlers & Helpers ---
        private async void depthNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            await RenderCurrentDiagramAsync();
        }

        private void zoomInButton_Click(object sender, EventArgs e)
        {
            webView21.ZoomFactor += 0.1;
        }

        private void zoomOutButton_Click(object sender, EventArgs e)
        {
            if (webView21.ZoomFactor > 0.2)
                webView21.ZoomFactor -= 0.1;
        }

        private void zoomResetButton_Click(object sender, EventArgs e)
        {
            webView21.ZoomFactor = 1.0;
        }

        private async void renderButton_Click(object sender, EventArgs e)
        {
            await RenderCurrentDiagramAsync();
        }

        private async void offlineRenderButton_Click(object sender, EventArgs e)
        {
            string json = richTextBox1.Text;
            if (string.IsNullOrWhiteSpace(json))
            {
                MessageBox.Show("請先選擇資料夾或輸入 JSON 資料。");
                return;
            }

            string type = aiComboBox.SelectedItem?.ToString() ?? "流程圖";
            string mermaidCode = ConvertJsonToMermaid(json, type);
            
            if (!string.IsNullOrEmpty(mermaidCode))
            {
                richTextBox1.Text = mermaidCode;
                await RenderCurrentDiagramAsync();
                statusLabel.Text = $"本地轉換完成 ({type})";
            }
        }

        private void AppendMindmapNodes(System.Text.StringBuilder sb, Dictionary<string, object> data, int indent)
        {
            string space = new string(' ', indent * 2);
            if (data.ContainsKey("files") && data["files"] is JsonElement filesElement && filesElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var file in filesElement.EnumerateArray())
                {
                    sb.AppendLine($"{space}[\"{file.GetString()}\"]");
                }
            }
            foreach (var kvp in data)
            {
                if (kvp.Key == "files") continue;
                sb.AppendLine($"{space}{kvp.Key}");
                if (kvp.Value is JsonElement subDirElement && subDirElement.ValueKind == JsonValueKind.Object)
                {
                    var subDirData = JsonSerializer.Deserialize<Dictionary<string, object>>(subDirElement.GetRawText());
                    if (subDirData != null) AppendMindmapNodes(sb, subDirData, indent + 1);
                }
            }
        }

        private void AppendFlowchartNodes(System.Text.StringBuilder sb, string parentId, Dictionary<string, object> data)
        {
            if (data.ContainsKey("files") && data["files"] is JsonElement filesElement && filesElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var file in filesElement.EnumerateArray())
                {
                    string fileName = file.GetString() ?? "";
                    string fileId = Guid.NewGuid().ToString("N").Substring(0, 8);
                    sb.AppendLine($"    {parentId} --> {fileId}[\"{fileName}\"]");
                }
            }
            foreach (var kvp in data)
            {
                if (kvp.Key == "files") continue;
                string subDirName = kvp.Key;
                string subDirId = Guid.NewGuid().ToString("N").Substring(0, 8);
                sb.AppendLine($"    {parentId} --> {subDirId}([{subDirName}])");
                if (kvp.Value is JsonElement subDirElement && subDirElement.ValueKind == JsonValueKind.Object)
                {
                    var subDirData = JsonSerializer.Deserialize<Dictionary<string, object>>(subDirElement.GetRawText());
                    if (subDirData != null) AppendFlowchartNodes(sb, subDirId, subDirData);
                }
            }
        }

        private void cancelAiButton_Click(object sender, EventArgs e)
        {
            aiCts?.Cancel();
        }

        private async void sendAiButton_Click(object sender, EventArgs e)
        {
            if (geminiService == null)
            {
                MessageBox.Show("AI 服務尚未初始化。");
                return;
            }

            string diagramType = aiComboBox.SelectedItem?.ToString() ?? "流程圖";
            string content = richTextBox1.Text;

            if (string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show("請先輸入內容或選擇資料夾產生結構。");
                return;
            }

            string prompt = $"請協助製作{diagramType}圖示語法並回傳,內容如下:{content}";

            sendAiButton.Visible = false;
            cancelAiButton.Visible = true;
            statusLabel.Text = "AI 正在分析中，請稍候...";
            statusProgressBar.Visible = true;
            statusProgressBar.Style = ProgressBarStyle.Marquee;
            Cursor = Cursors.WaitCursor;

            aiCts = new CancellationTokenSource();

            try
            {
                string result = await geminiService.GenerateContentAsync(prompt, null, aiCts.Token);
                statusLabel.Text = "正在處理 AI 回應...";
                result = CleanMermaidResult(result);
                richTextBox1.Text = result;
                statusLabel.Text = "正在渲染圖表...";
                await RenderCurrentDiagramAsync();
                statusLabel.Text = "分析完成";
            }
            catch (OperationCanceledException)
            {
                statusLabel.Text = "分析已取消";
            }
            catch (Exception ex)
            {
                statusLabel.Text = "分析失敗";
                MessageBox.Show($"AI 分析失敗: {ex.Message}");
            }
            finally
            {
                sendAiButton.Visible = true;
                cancelAiButton.Visible = false;
                statusProgressBar.Visible = false;
                Cursor = Cursors.Default;
                aiCts?.Dispose();
                aiCts = null;
            }
        }

        private string CleanMermaidResult(string result)
        {
            if (string.IsNullOrWhiteSpace(result)) return result;
            var lines = result.Split('\n');
            var filteredLines = lines
                .Where(line => !line.Trim().StartsWith("```"))
                .ToArray();
            return string.Join("\n", filteredLines).Trim();
        }
    }
}
