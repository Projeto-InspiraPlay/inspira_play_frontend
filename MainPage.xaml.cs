namespace InspiraPlayApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private async void OnUsuariosClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//usuarios");
	}

	private async void OnCategoriasClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//categorias");
	}

	private async void OnConteudosClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//conteudos");
	}

	private async void OnPlaylistsClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//playlists");
	}
}

