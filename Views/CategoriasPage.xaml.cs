using InspiraPlayApp.ViewModels;

namespace InspiraPlayApp.Views;

public partial class CategoriasPage : ContentPage
{
	private readonly CategoriaViewModel _viewModel;

	public CategoriasPage(CategoriaViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.CarregarCategorias();
	}
}