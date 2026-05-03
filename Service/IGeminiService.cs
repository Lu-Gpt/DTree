namespace DTree.Service
{
    public interface IGeminiService : IDisposable
    {
        Task<string> GenerateContentAsync(
            string prompt,
            IReadOnlyList<Model.GeminiImageInput>? images = null,
            CancellationToken cancellationToken = default);
    }
}
