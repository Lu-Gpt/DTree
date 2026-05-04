using System.Text.Json;

namespace DTree
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeWebView();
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

        private async void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            await RenderCurrentDiagramAsync();
        }

        private async void depthNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            await RenderCurrentDiagramAsync();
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
    }
}
