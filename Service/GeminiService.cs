using System.Text;
using DTree.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DTree.Service
{
    /// <summary>
    /// 使用 Newtonsoft.Json 實作的 Gemini API 服務 (舊版實作，建議優先使用 GeminiSystemTextJsonService)。
    /// </summary>
    public sealed class GeminiService : IGeminiService
    {
        private const string DefaultModel = "gemini-flash-latest";
        private const string ApiKeyPlaceholder = "YOUR_GEMINI_API_KEY";

        private readonly HttpClient httpClient;
        private readonly string apiKey;
        private readonly string systemInstruction;
        private readonly bool disposeHttpClient;

        /// <summary>
        /// 初始化 <see cref="GeminiService"/> 類別的新執行個體。
        /// </summary>
        /// <param name="apiKey">Gemini API 金鑰。</param>
        /// <param name="systemInstruction">系統指示詞。</param>
        /// <param name="httpClient">選用的 HttpClient。</param>
        public GeminiService(string apiKey, string systemInstruction = "", HttpClient? httpClient = null)
        {
            this.apiKey = apiKey?.Trim() ?? string.Empty;
            this.systemInstruction = systemInstruction?.Trim() ?? string.Empty;
            this.httpClient = httpClient ?? new HttpClient
            {
                BaseAddress = new Uri("https://generativelanguage.googleapis.com/")
            };
            disposeHttpClient = httpClient is null;
        }

        /// <summary>
        /// 從應用程式設定檔建立服務執行個體。
        /// </summary>
        /// <param name="filePath">設定檔路徑。</param>
        /// <returns>初始化完成的 <see cref="GeminiService"/>。</returns>
        public static GeminiService FromAppSettings(string filePath = "appsettings.json")
        {
            if (!File.Exists(filePath))
            {
                throw new InvalidOperationException("找不到 appsettings.json，請確認設定檔已建立。");
            }

            var settings = JObject.Parse(File.ReadAllText(filePath));
            var geminiSettings = settings["Gemini"];
            var apiKey = geminiSettings?["ApiKey"]?.ToString();
            var systemInstruction = geminiSettings?["SystemInstruction"]?.ToString();

            return new GeminiService(apiKey ?? string.Empty, systemInstruction ?? string.Empty);
        }

        /// <inheritdoc/>
        public async Task<string> GenerateContentAsync(
            string prompt,
            IReadOnlyList<GeminiImageInput>? images = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                throw new ArgumentException("請輸入要傳送給 Gemini 的文字。", nameof(prompt));
            }

            if (string.IsNullOrWhiteSpace(apiKey) || apiKey == ApiKeyPlaceholder)
            {
                throw new InvalidOperationException("請在 appsettings.json 的 Gemini:ApiKey 設定有效的 API Key。");
            }

            var payload = CreatePayload(prompt, images ?? Array.Empty<GeminiImageInput>());

            using var content = new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json");
            using var request = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/{DefaultModel}:generateContent");

            request.Headers.Add("x-goog-api-key", apiKey);
            request.Content = content;

            using var response = await httpClient.SendAsync(request, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Gemini API 請求失敗 ({(int)response.StatusCode} {response.ReasonPhrase})：{GetErrorMessage(responseBody)}");
            }

            return GetResponseText(responseBody);
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (disposeHttpClient)
            {
                httpClient.Dispose();
            }
        }

        private JObject CreatePayload(string prompt, IReadOnlyList<GeminiImageInput> images)
        {
            var parts = new JArray();

            foreach (var image in images)
            {
                parts.Add(new JObject
                {
                    ["inline_data"] = new JObject
                    {
                        ["mime_type"] = image.MimeType,
                        ["data"] = image.Base64Data
                    }
                });
            }

            parts.Add(new JObject
            {
                ["text"] = prompt
            });

            var payload = new JObject
            {
                ["contents"] = new JArray
                {
                    new JObject
                    {
                        ["parts"] = parts
                    }
                }
            };

            if (!string.IsNullOrWhiteSpace(systemInstruction))
            {
                payload["system_instruction"] = new JObject
                {
                    ["parts"] = new JArray
                    {
                        new JObject
                        {
                            ["text"] = systemInstruction
                        }
                    }
                };
            }

            return payload;
        }

        private static string GetResponseText(string responseBody)
        {
            var json = JObject.Parse(responseBody);
            var parts = json["candidates"]?[0]?["content"]?["parts"] as JArray;
            var text = parts is null
                ? string.Empty
                : string.Join(Environment.NewLine, parts
                    .Select(part => part["text"]?.ToString())
                    .Where(partText => !string.IsNullOrWhiteSpace(partText)));

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new InvalidOperationException("Gemini API 回應中沒有可顯示的文字內容。");
            }

            return text;
        }

        private static string GetErrorMessage(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                return "沒有回應內容。";
            }

            try
            {
                var json = JObject.Parse(responseBody);
                return json["error"]?["message"]?.ToString() ?? responseBody;
            }
            catch (JsonReaderException)
            {
                return responseBody;
            }
        }
    }
}
