using InspiraPlayApp.Models;

namespace InspiraPlayApp.Services
{
    public interface ICategoriaService
    {
        Task<List<Categoria>> GetAllAsync();
        Task<Categoria?> GetByIdAsync(int id);
        Task<List<Categoria>> GetByDescricaoAsync(string descricao);
        Task<Categoria> CreateAsync(Categoria categoria);
        Task<Categoria?> UpdateAsync(Categoria categoria);
        Task<bool> DeleteAsync(int id);
    }

    public class CategoriaService : ICategoriaService
    {
        private readonly IApiService _apiService;
        private const string Endpoint = "categorias";

        public CategoriaService(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<Categoria>> GetAllAsync()
        {
            return await _apiService.GetAllAsync<Categoria>(Endpoint);
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<Categoria>(Endpoint, id);
        }

        public async Task<List<Categoria>> GetByDescricaoAsync(string descricao)
        {
            return await _apiService.GetAllAsync<Categoria>($"{Endpoint}/descricao/{descricao}");
        }

        public async Task<Categoria> CreateAsync(Categoria categoria)
        {
            return await _apiService.CreateAsync(Endpoint, categoria);
        }

        public async Task<Categoria?> UpdateAsync(Categoria categoria)
        {
            return await _apiService.UpdateAsync(Endpoint, categoria);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _apiService.DeleteAsync(Endpoint, id);
        }
    }
}