using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using DTree.Model;
using Microsoft.Extensions.Configuration;

namespace DTree.Service
{
    /// <summary>
    /// 使用 System.Text.Json 實作的 Gemini API 服務，支援文字與圖片內容生成。
    /// </summary>
    public sealed class GeminiSystemTextJsonService : IGeminiService
    {
        private const string DefaultModel = "gemini-flash-latest";
        private const string ApiKeyPlaceholder = "YOUR_GEMINI_API_KEY";

        private readonly HttpClient httpClient;
        private readonly GeminiOptions options;
        private readonly bool disposeHttpClient;
        private readonly JsonSerializerOptions serializerOptions = new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        /// <summary>
        /// 初始化 <see cref="GeminiSystemTextJsonService"/> 類別的新執行個體。
        /// </summary>
        /// <param name="options">Gemini 設定選項。</param>
        /// <param name="httpClient">選用的 HttpClient。若未提供則會自動建立。</param>
        public GeminiSystemTextJsonService(GeminiOptions options, HttpClient? httpClient = null)
        {
            this.options = options;
            this.httpClient = httpClient ?? new HttpClient
            {
                BaseAddress = new Uri("https://generativelanguage.googleapis.com/")
            };
            disposeHttpClient = httpClient is null;
        }

        /// <summary>
        /// 從應用程式設定檔 (預設為 appsettings.json) 建立服務執行個體。
        /// </summary>
        /// <param name="filePath">設定檔路徑。</param>
        /// <returns>初始化完成的 <see cref="GeminiSystemTextJsonService"/>。</returns>
        public static GeminiSystemTextJsonService FromAppSettings(string filePath = "appsettings.json")
        {
            var fullPath = Path.GetFullPath(filePath);
            var basePath = Path.GetDirectoryName(fullPath) ?? AppContext.BaseDirectory;
            var fileName = Path.GetFileName(fullPath);

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile(fileName, optional: false, reloadOnChange: true)
                .Build();

            var options = configuration.GetSection("Gemini").Get<GeminiOptions>() ?? new GeminiOptions();

            return new GeminiSystemTextJsonService(options);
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

            if (string.IsNullOrWhiteSpace(options.ApiKey) || options.ApiKey == ApiKeyPlaceholder)
            {
                throw new InvalidOperationException("請在 appsettings.json 的 Gemini:ApiKey 設定有效的 API Key。");
            }

            var requestBody = CreateRequest(prompt, images ?? Array.Empty<GeminiImageInput>());

            using var request = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/{DefaultModel}:generateContent");
            request.Headers.Add("x-goog-api-key", options.ApiKey);
            request.Content = JsonContent.Create(requestBody, options: serializerOptions);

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

        private GeminiRequest CreateRequest(string prompt, IReadOnlyList<GeminiImageInput> images)
        {
            var systemInstruction = string.IsNullOrWhiteSpace(options.SystemInstruction)
                ? null
                : new GeminiContent(new[] { GeminiPart.FromText(options.SystemInstruction.Trim()) });

            var parts = images
                .Select(GeminiPart.FromImage)
                .Append(GeminiPart.FromText(prompt))
                .ToArray();

            return new GeminiRequest(
                systemInstruction,
                new[]
                {
                    new GeminiContent(parts)
                });
        }

        private string GetResponseText(string responseBody)
        {
            var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(responseBody, serializerOptions);
            var text = string.Join(Environment.NewLine, geminiResponse?.Candidates?
                .SelectMany(candidate => candidate.Content?.Parts ?? Array.Empty<GeminiPart>())
                .Select(part => part.Text)
                .Where(partText => !string.IsNullOrWhiteSpace(partText)) ?? Array.Empty<string>());

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new InvalidOperationException("Gemini API 回應中沒有可顯示的文字內容。");
            }

            return text;
        }

        private string GetErrorMessage(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                return "沒有回應內容。";
            }

            try
            {
                var errorResponse = JsonSerializer.Deserialize<GeminiErrorResponse>(responseBody, serializerOptions);
                return errorResponse?.Error?.Message ?? responseBody;
            }
            catch (JsonException)
            {
                return responseBody;
            }
        }

        private sealed record GeminiRequest(
            [property: JsonPropertyName("system_instruction")] GeminiContent? SystemInstruction,
            GeminiContent[] Contents);

        private sealed record GeminiContent(GeminiPart[] Parts);

        private sealed record GeminiPart(
            string? Text,
            [property: JsonPropertyName("inline_data")] GeminiInlineData? InlineData)
        {
            public static GeminiPart FromText(string text)
            {
                return new GeminiPart(text, null);
            }

            public static GeminiPart FromImage(GeminiImageInput image)
            {
                return new GeminiPart(null, new GeminiInlineData(image.MimeType, image.Base64Data));
            }
        }

        private sealed record GeminiInlineData(
            [property: JsonPropertyName("mime_type")] string MimeType,
            string Data);

        private sealed record GeminiResponse(GeminiCandidate[]? Candidates);

        private sealed record GeminiCandidate(GeminiContent? Content);

        private sealed record GeminiErrorResponse(GeminiError? Error);

        private sealed record GeminiError(string? Message);
    }
}
