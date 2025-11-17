using InspiraPlayApp.ViewModels;

namespace InspiraPlayApp.Views;

public partial class UsuariosPage : ContentPage
{
	private readonly UsuarioViewModel _viewModel;

	public UsuariosPage(UsuarioViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.CarregarUsuarios();
	}
}