namespace DTree.Service
{
    /// <summary>
    /// 定義與 Gemini AI 服務互動的介面。
    /// </summary>
    public interface IGeminiService : IDisposable
    {
        /// <summary>
        /// 根據文字提示詞和選用的圖片生成內容。
        /// </summary>
        /// <param name="prompt">要傳送給 AI 的文字提示詞。</param>
        /// <param name="images">選用的圖片輸入列表。</param>
        /// <param name="cancellationToken">取消作業的權杖。</param>
        /// <returns>AI 生成的文字內容。</returns>
        Task<string> GenerateContentAsync(
            string prompt,
            IReadOnlyList<Model.GeminiImageInput>? images = null,
            CancellationToken cancellationToken = default);
    }
}
