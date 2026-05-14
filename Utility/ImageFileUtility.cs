using DTree.Model;

namespace DTree.Utility
{
    /// <summary>
    /// 提供圖片檔案處理的公用程式，包含驗證格式與載入圖片至 Base64。
    /// </summary>
    public static class ImageFileUtility
    {
        /// <summary>
        /// 圖片上傳的總大小限制 (18 MB)。
        /// </summary>
        public const long MaxTotalImageBytes = 18L * 1024L * 1024L;

        /// <summary>
        /// 檔案選擇對話框的圖片過濾字串。
        /// </summary>
        public const string ImageDialogFilter = "Image files (*.jpg;*.jpeg;*.png;*.webp;*.gif;*.bmp)|*.jpg;*.jpeg;*.png;*.webp;*.gif;*.bmp";

        private static readonly Dictionary<string, string> MimeTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".webp"] = "image/webp",
            [".gif"] = "image/gif",
            [".bmp"] = "image/bmp"
        };

        /// <summary>
        /// 檢查指定的檔案路徑是否為支援的圖片格式。
        /// </summary>
        /// <param name="filePath">檔案路徑。</param>
        /// <returns>若支援則傳回 true，否則傳回 false。</returns>
        public static bool IsSupportedImage(string filePath)
        {
            return MimeTypes.ContainsKey(Path.GetExtension(filePath));
        }

        /// <summary>
        /// 載入一組圖片檔案並轉換為 Gemini 可接受的輸入格式。
        /// </summary>
        /// <param name="filePaths">圖片檔案路徑集合。</param>
        /// <returns>載入完成的 <see cref="GeminiImageInput"/> 唯讀列表。</returns>
        /// <exception cref="FileNotFoundException">當檔案不存在時拋出。</exception>
        /// <exception cref="InvalidOperationException">當格式不支援或總大小超過限制時拋出。</exception>
        public static IReadOnlyList<GeminiImageInput> LoadImages(IEnumerable<string> filePaths)
        {
            var paths = filePaths
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var totalBytes = 0L;
            var images = new List<GeminiImageInput>(paths.Length);

            foreach (var path in paths)
            {
                if (!File.Exists(path))
                {
                    throw new FileNotFoundException($"找不到圖片檔案：{path}", path);
                }

                if (!IsSupportedImage(path))
                {
                    throw new InvalidOperationException($"不支援的圖片格式：{Path.GetFileName(path)}");
                }

                var fileInfo = new FileInfo(path);
                totalBytes += fileInfo.Length;
                if (totalBytes > MaxTotalImageBytes)
                {
                    throw new InvalidOperationException("圖片總大小不可超過 18 MB。");
                }

                images.Add(new GeminiImageInput(
                    path,
                    MimeTypes[Path.GetExtension(path)],
                    Convert.ToBase64String(File.ReadAllBytes(path))));
            }

            return images;
        }
    }
}
