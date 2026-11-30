using System.Threading.Tasks;

namespace Shared.Model
{
    public interface ILLMProvider
    {
        Task<string> GenerateContentAsync(LLMRequest request);
        Task<T> GenerateJsonAsync<T>(LLMRequest request);
        string GetAPIKey();
        void SetAPIKey(string apiKey);
    }
}
