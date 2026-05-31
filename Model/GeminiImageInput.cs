namespace DTree.Model
{
    /// <summary>
    /// 代表傳送至 Gemini API 的圖片輸入資料。
    /// </summary>
    /// <param name="FilePath">圖片檔案的原始路徑。</param>
    /// <param name="MimeType">圖片的 MIME 類型 (例如 image/jpeg)。</param>
    /// <param name="Base64Data">圖片內容的 Base64 編碼字串。</param>
    public sealed record GeminiImageInput(string FilePath, string MimeType, string Base64Data);
}
