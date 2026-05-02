namespace DTree.Service
{
    public interface IGeminiService : IDisposable
    {
        Task<string> GenerateContentAsync(string prompt, CancellationToken cancellationToken = default);
    }
}
