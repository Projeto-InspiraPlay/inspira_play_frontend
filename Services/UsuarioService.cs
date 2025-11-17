using InspiraPlayApp.Models;

namespace InspiraPlayApp.Services
{
    public interface IUsuarioService
    {
        Task<List<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int id);
        Task<Usuario> CreateAsync(Usuario usuario);
        Task<Usuario?> UpdateAsync(Usuario usuario);
        Task<bool> DeleteAsync(int id);
        Task<Usuario?> LoginAsync(string email, string senha);
    }

    public class UsuarioService : IUsuarioService
    {
        private readonly IApiService _apiService;
        private const string Endpoint = "usuarios";

        public UsuarioService(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<Usuario>> GetAllAsync()
        {
            return await _apiService.GetAllAsync<Usuario>(Endpoint);
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<Usuario>(Endpoint, id);
        }

        public async Task<Usuario> CreateAsync(Usuario usuario)
        {
            return await _apiService.CreateAsync(Endpoint, usuario);
        }

        public async Task<Usuario?> UpdateAsync(Usuario usuario)
        {
            return await _apiService.UpdateAsync(Endpoint, usuario);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _apiService.DeleteAsync(Endpoint, id);
        }

        public async Task<Usuario?> LoginAsync(string email, string senha)
        {
            // Implementar login específico se houver endpoint no backend
            // Por enquanto, buscar por email e verificar senha localmente
            var usuarios = await GetAllAsync();
            return usuarios.FirstOrDefault(u => u.Email == email && u.Senha == senha);
        }
    }
}