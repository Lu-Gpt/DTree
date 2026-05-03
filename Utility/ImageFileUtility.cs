using DTree.Model;

namespace DTree.Utility
{
    public static class ImageFileUtility
    {
        public const long MaxTotalImageBytes = 18L * 1024L * 1024L;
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

        public static bool IsSupportedImage(string filePath)
        {
            return MimeTypes.ContainsKey(Path.GetExtension(filePath));
        }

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
