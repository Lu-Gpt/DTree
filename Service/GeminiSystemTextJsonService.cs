using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using DTree.Model;
using Microsoft.Extensions.Configuration;

namespace DTree.Service
{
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

        public GeminiSystemTextJsonService(GeminiOptions options, HttpClient? httpClient = null)
        {
            this.options = options;
            this.httpClient = httpClient ?? new HttpClient
            {
                BaseAddress = new Uri("https://generativelanguage.googleapis.com/")
            };
            disposeHttpClient = httpClient is null;
        }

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

        public async Task<string> GenerateContentAsync(string prompt, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                throw new ArgumentException("請先輸入要傳送給 Gemini 的文字。", nameof(prompt));
            }

            if (string.IsNullOrWhiteSpace(options.ApiKey) || options.ApiKey == ApiKeyPlaceholder)
            {
                throw new InvalidOperationException("請先在 appsettings.json 的 Gemini:ApiKey 設定有效的 API Key。");
            }

            var requestBody = CreateRequest(prompt);

            using var request = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/{DefaultModel}:generateContent");
            request.Headers.Add("x-goog-api-key", options.ApiKey);
            request.Content = JsonContent.Create(requestBody, options: serializerOptions);

            using var response = await httpClient.SendAsync(request, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Gemini API 呼叫失敗 ({(int)response.StatusCode} {response.ReasonPhrase})：{GetErrorMessage(responseBody)}");
            }

            return GetResponseText(responseBody);
        }

        public void Dispose()
        {
            if (disposeHttpClient)
            {
                httpClient.Dispose();
            }
        }

        private GeminiRequest CreateRequest(string prompt)
        {
            var systemInstruction = string.IsNullOrWhiteSpace(options.SystemInstruction)
                ? null
                : new GeminiContent(new[] { new GeminiPart(options.SystemInstruction.Trim()) });

            return new GeminiRequest(
                systemInstruction,
                new[]
                {
                    new GeminiContent(
                        new[]
                        {
                            new GeminiPart(prompt)
                        })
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
                throw new InvalidOperationException("Gemini API 回傳內容中沒有可顯示的文字。");
            }

            return text;
        }

        private string GetErrorMessage(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                return "沒有錯誤內容。";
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

        private sealed record GeminiPart(string? Text);

        private sealed record GeminiResponse(GeminiCandidate[]? Candidates);

        private sealed record GeminiCandidate(GeminiContent? Content);

        private sealed record GeminiErrorResponse(GeminiError? Error);

        private sealed record GeminiError(string? Message);
    }
}
