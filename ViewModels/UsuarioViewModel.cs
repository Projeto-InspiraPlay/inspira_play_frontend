using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using InspiraPlayApp.Models;
using InspiraPlayApp.Services;

namespace InspiraPlayApp.ViewModels
{
    public partial class UsuarioViewModel : ObservableObject
    {
        private readonly IUsuarioService _usuarioService;

        [ObservableProperty]
        private ObservableCollection<Usuario> usuarios = new();

        [ObservableProperty]
        private Usuario usuarioSelecionado = new();

        [ObservableProperty]
        private Usuario novoUsuario = new();

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string mensagemStatus = string.Empty;

        public UsuarioViewModel(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
            NovoUsuario = new Usuario();
        }

        [RelayCommand]
        public async Task CarregarUsuarios()
        {
            try
            {
                IsLoading = true;
                MensagemStatus = "Carregando usuários...";
                
                var listaUsuarios = await _usuarioService.GetAllAsync();
                Usuarios.Clear();
                
                foreach (var usuario in listaUsuarios)
                {
                    Usuarios.Add(usuario);
                }
                
                MensagemStatus = $"{Usuarios.Count} usuários carregados";
            }
            catch (Exception ex)
            {
                MensagemStatus = $"Erro ao carregar usuários: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public async Task SalvarUsuario()
        {
            try
            {
                IsLoading = true;
                MensagemStatus = "Salvando usuário...";

                if (NovoUsuario.Id == 0)
                {
                    var usuarioCriado = await _usuarioService.CreateAsync(NovoUsuario);
                    Usuarios.Add(usuarioCriado);
                    MensagemStatus = "Usuário criado com sucesso!";
                }
                else
                {
                    var usuarioAtualizado = await _usuarioService.UpdateAsync(NovoUsuario);
                    if (usuarioAtualizado != null)
                    {
                        var index = Usuarios.ToList().FindIndex(u => u.Id == usuarioAtualizado.Id);
                        if (index >= 0)
                        {
                            Usuarios[index] = usuarioAtualizado;
                        }
                        MensagemStatus = "Usuário atualizado com sucesso!";
                    }
                }

                LimparFormulario();
            }
            catch (Exception ex)
            {
                MensagemStatus = $"Erro ao salvar usuário: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public async Task ExcluirUsuario(Usuario usuario)
        {
            try
            {
                IsLoading = true;
                MensagemStatus = "Excluindo usuário...";

                var sucesso = await _usuarioService.DeleteAsync(usuario.Id);
                if (sucesso)
                {
                    Usuarios.Remove(usuario);
                    MensagemStatus = "Usuário excluído com sucesso!";
                }
                else
                {
                    MensagemStatus = "Erro ao excluir usuário";
                }
            }
            catch (Exception ex)
            {
                MensagemStatus = $"Erro ao excluir usuário: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void EditarUsuario(Usuario usuario)
        {
            NovoUsuario = new Usuario
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Senha = usuario.Senha,
                Foto = usuario.Foto
            };
        }

        [RelayCommand]
        public void LimparFormulario()
        {
            NovoUsuario = new Usuario();
        }

        public async Task<Usuario?> Login(string email, string senha)
        {
            try
            {
                IsLoading = true;
                MensagemStatus = "Fazendo login...";
                
                var usuario = await _usuarioService.LoginAsync(email, senha);
                if (usuario != null)
                {
                    MensagemStatus = "Login realizado com sucesso!";
                    return usuario;
                }
                else
                {
                    MensagemStatus = "Email ou senha incorretos";
                    return null;
                }
            }
            catch (Exception ex)
            {
                MensagemStatus = $"Erro ao fazer login: {ex.Message}";
                return null;
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}