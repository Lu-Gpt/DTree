using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using DTree.Service;

namespace DTree
{
    public partial class Form1 : Form
    {
        private IGeminiService? geminiService;

        public Form1()
        {
            InitializeComponent();
            InitializeWebView();
            InitializeGeminiService();
            aiComboBox.SelectedIndex = 0;
        }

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

        private async void InitializeWebView()
        {
            await webView21.EnsureCoreWebView2Async(null);
            
            // Map the local wwwroot folder to a virtual host
            string wwwroot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot");
            // If the folder doesn't exist in the output directory, try the project directory (for debugging)
            if (!Directory.Exists(wwwroot))
            {
                wwwroot = Path.Combine(Application.StartupPath, "..", "..", "..", "wwwroot");
            }
            
            webView21.CoreWebView2.SetVirtualHostNameToFolderMapping("dtree.local", wwwroot, Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);
            webView21.Source = new Uri("http://dtree.local/index.html");

            // Initial diagram
            richTextBox1.Text = "graph TD\n    A[Start] --> B{Is it working?}\n    B -- Yes --> C[Great!]\n    B -- No --> D[Check console]";
        }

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

        private async Task RenderCurrentDiagramAsync()
        {
            if (webView21.CoreWebView2 != null)
            {
                string code = JsonSerializer.Serialize(richTextBox1.Text);
                int depth = (int)depthNumericUpDown.Value;
                await webView21.ExecuteScriptAsync($"renderMermaid({code}, {depth})");
            }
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

        private void AppendMindmapNodes(System.Text.StringBuilder sb, Dictionary<string, object> data, int indent)
        {
            string space = new string(' ', indent * 2);

            // 處理檔案
            if (data.ContainsKey("files") && data["files"] is JsonElement filesElement && filesElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var file in filesElement.EnumerateArray())
                {
                    sb.AppendLine($"{space}[\"{file.GetString()}\"]");
                }
            }

            // 處理子資料夾
            foreach (var kvp in data)
            {
                if (kvp.Key == "files") continue;
                
                sb.AppendLine($"{space}{kvp.Key}");
                if (kvp.Value is JsonElement subDirElement && subDirElement.ValueKind == JsonValueKind.Object)
                {
                    var subDirData = JsonSerializer.Deserialize<Dictionary<string, object>>(subDirElement.GetRawText());
                    if (subDirData != null)
                    {
                        AppendMindmapNodes(sb, subDirData, indent + 1);
                    }
                }
            }
        }

        private void AppendFlowchartNodes(System.Text.StringBuilder sb, string parentId, Dictionary<string, object> data)
        {
            // 處理檔案
            if (data.ContainsKey("files") && data["files"] is JsonElement filesElement && filesElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var file in filesElement.EnumerateArray())
                {
                    string fileName = file.GetString() ?? "";
                    string fileId = Guid.NewGuid().ToString("N").Substring(0, 8);
                    sb.AppendLine($"    {parentId} --> {fileId}[\"{fileName}\"]");
                }
            }

            // 處理子資料夾
            foreach (var kvp in data)
            {
                if (kvp.Key == "files") continue;

                string subDirName = kvp.Key;
                string subDirId = Guid.NewGuid().ToString("N").Substring(0, 8);
                sb.AppendLine($"    {parentId} --> {subDirId}([{subDirName}])");

                if (kvp.Value is JsonElement subDirElement && subDirElement.ValueKind == JsonValueKind.Object)
                {
                    var subDirData = JsonSerializer.Deserialize<Dictionary<string, object>>(subDirElement.GetRawText());
                    if (subDirData != null)
                    {
                        AppendFlowchartNodes(sb, subDirId, subDirData);
                    }
                }
            }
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

            sendAiButton.Enabled = false;
            statusLabel.Text = "AI 正在分析中，請稍候...";
            statusProgressBar.Visible = true;
            statusProgressBar.Style = ProgressBarStyle.Marquee;
            Cursor = Cursors.WaitCursor;

            try
            {
                string result = await geminiService.GenerateContentAsync(prompt);
                
                statusLabel.Text = "正在處理 AI 回應...";
                // 移除 AI 回應中可能包含的 Markdown 語法標記 (如 ```mermaid ... ```)
                result = CleanMermaidResult(result);
                
                richTextBox1.Text = result;
                statusLabel.Text = "正在渲染圖表...";
                await RenderCurrentDiagramAsync();
                statusLabel.Text = "分析完成";
            }
            catch (Exception ex)
            {
                statusLabel.Text = "分析失敗";
                MessageBox.Show($"AI 分析失敗: {ex.Message}");
            }
            finally
            {
                sendAiButton.Enabled = true;
                statusProgressBar.Visible = false;
                Cursor = Cursors.Default;
            }
        }

        private string CleanMermaidResult(string result)
        {
            if (string.IsNullOrWhiteSpace(result)) return result;

            // 移除 ```mermaid 和 ``` 標記
            var lines = result.Split('\n');
            var filteredLines = lines
                .Where(line => !line.Trim().StartsWith("```"))
                .ToArray();

            return string.Join("\n", filteredLines).Trim();
        }

        private void selectFolderButton_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var structure = GetDirectoryStructure(folderBrowserDialog1.SelectedPath);
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    richTextBox1.Text = JsonSerializer.Serialize(structure, options);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"掃描資料夾時發生錯誤: {ex.Message}");
                }
            }
        }

        private object GetDirectoryStructure(string path)
        {
            var directoryInfo = new DirectoryInfo(path);
            var result = new Dictionary<string, object>();

            // 檔案放入名為 "files" 的陣列
            var files = directoryInfo.GetFiles().Select(f => f.Name).ToArray();
            result["files"] = files;

            // 子資料夾作為物件
            foreach (var subDir in directoryInfo.GetDirectories())
            {
                result[subDir.Name] = GetDirectoryStructure(subDir.FullName);
            }

            return result;
        }
    }
}
