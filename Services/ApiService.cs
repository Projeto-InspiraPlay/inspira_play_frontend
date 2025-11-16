using System.Text.Json;
using InspiraPlayApp.Models;

namespace InspiraPlayApp.Services
{
    public interface IApiService
    {
        Task<List<T>> GetAllAsync<T>(string endpoint);
        Task<T?> GetByIdAsync<T>(string endpoint, int id);
        Task<T> CreateAsync<T>(string endpoint, T item);
        Task<T?> UpdateAsync<T>(string endpoint, T item);
        Task<bool> DeleteAsync(string endpoint, int id);
    }

    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:5001/") // Ajustar para a URL do seu backend
            };

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public async Task<List<T>> GetAllAsync<T>(string endpoint)
        {
            try
            {
                var response = await _httpClient.GetStringAsync(endpoint);
                return JsonSerializer.Deserialize<List<T>>(response, _jsonOptions) ?? new List<T>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao buscar dados: {ex.Message}");
                return new List<T>();
            }
        }

        public async Task<T?> GetByIdAsync<T>(string endpoint, int id)
        {
            try
            {
                var response = await _httpClient.GetStringAsync($"{endpoint}/{id}");
                return JsonSerializer.Deserialize<T>(response, _jsonOptions);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao buscar item: {ex.Message}");
                return default(T);
            }
        }

        public async Task<T> CreateAsync<T>(string endpoint, T item)
        {
            try
            {
                var json = JsonSerializer.Serialize(item, _jsonOptions);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync(endpoint, content);
                response.EnsureSuccessStatusCode();
                
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(responseContent, _jsonOptions);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao criar item: {ex.Message}");
                throw;
            }
        }

        public async Task<T?> UpdateAsync<T>(string endpoint, T item)
        {
            try
            {
                var json = JsonSerializer.Serialize(item, _jsonOptions);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync(endpoint, content);
                response.EnsureSuccessStatusCode();
                
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(responseContent, _jsonOptions);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao atualizar item: {ex.Message}");
                return default(T);
            }
        }

        public async Task<bool> DeleteAsync(string endpoint, int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{endpoint}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao deletar item: {ex.Message}");
                return false;
            }
        }
    }
}