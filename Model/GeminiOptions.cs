namespace DTree.Model
{
    /// <summary>
    /// 設定 Gemini 服務所需的組態選項。
    /// </summary>
    public sealed class GeminiOptions
    {
        /// <summary>
        /// 取得或設定 Google Gemini API 的金鑰。
        /// </summary>
        public string ApiKey { get; set; } = string.Empty;

        /// <summary>
        /// 取得或設定傳送給 AI 的系統指示詞 (System Instruction)，用於定義 AI 的角色與行為。
        /// </summary>
        public string SystemInstruction { get; set; } = string.Empty;
    }
}
