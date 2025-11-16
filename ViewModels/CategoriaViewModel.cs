using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using InspiraPlayApp.Models;
using InspiraPlayApp.Services;

namespace InspiraPlayApp.ViewModels
{
    public partial class CategoriaViewModel : ObservableObject
    {
        private readonly ICategoriaService _categoriaService;

        [ObservableProperty]
        private ObservableCollection<Categoria> categorias = new();

        [ObservableProperty]
        private Categoria categoriaSelecionada = new();

        [ObservableProperty]
        private Categoria novaCategoria = new();

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string mensagemStatus = string.Empty;

        public CategoriaViewModel(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
            NovaCategoria = new Categoria();
        }

        [RelayCommand]
        public async Task CarregarCategorias()
        {
            try
            {
                IsLoading = true;
                MensagemStatus = "Carregando categorias...";
                
                var listaCategorias = await _categoriaService.GetAllAsync();
                Categorias.Clear();
                
                foreach (var categoria in listaCategorias)
                {
                    Categorias.Add(categoria);
                }
                
                MensagemStatus = $"{Categorias.Count} categorias carregadas";
            }
            catch (Exception ex)
            {
                MensagemStatus = $"Erro ao carregar categorias: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public async Task SalvarCategoria()
        {
            try
            {
                IsLoading = true;
                MensagemStatus = "Salvando categoria...";

                if (NovaCategoria.Id == 0)
                {
                    var categoriaCriada = await _categoriaService.CreateAsync(NovaCategoria);
                    Categorias.Add(categoriaCriada);
                    MensagemStatus = "Categoria criada com sucesso!";
                }
                else
                {
                    var categoriaAtualizada = await _categoriaService.UpdateAsync(NovaCategoria);
                    if (categoriaAtualizada != null)
                    {
                        var index = Categorias.ToList().FindIndex(c => c.Id == categoriaAtualizada.Id);
                        if (index >= 0)
                        {
                            Categorias[index] = categoriaAtualizada;
                        }
                        MensagemStatus = "Categoria atualizada com sucesso!";
                    }
                }

                LimparFormulario();
            }
            catch (Exception ex)
            {
                MensagemStatus = $"Erro ao salvar categoria: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public async Task ExcluirCategoria(Categoria categoria)
        {
            try
            {
                IsLoading = true;
                MensagemStatus = "Excluindo categoria...";

                var sucesso = await _categoriaService.DeleteAsync(categoria.Id);
                if (sucesso)
                {
                    Categorias.Remove(categoria);
                    MensagemStatus = "Categoria excluída com sucesso!";
                }
                else
                {
                    MensagemStatus = "Erro ao excluir categoria";
                }
            }
            catch (Exception ex)
            {
                MensagemStatus = $"Erro ao excluir categoria: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void EditarCategoria(Categoria categoria)
        {
            NovaCategoria = new Categoria
            {
                Id = categoria.Id,
                Descricao = categoria.Descricao,
                DataCriacao = categoria.DataCriacao,
                DataAtualizacao = categoria.DataAtualizacao
            };
        }

        [RelayCommand]
        public void LimparFormulario()
        {
            NovaCategoria = new Categoria();
        }

        [RelayCommand]
        public async Task BuscarPorDescricao(string descricao)
        {
            try
            {
                IsLoading = true;
                MensagemStatus = "Buscando categorias...";
                
                var listaEncontradas = await _categoriaService.GetByDescricaoAsync(descricao);
                Categorias.Clear();
                
                foreach (var categoria in listaEncontradas)
                {
                    Categorias.Add(categoria);
                }
                
                MensagemStatus = $"{Categorias.Count} categorias encontradas";
            }
            catch (Exception ex)
            {
                MensagemStatus = $"Erro ao buscar categorias: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}