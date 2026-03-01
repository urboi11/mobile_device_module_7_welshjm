namespace mobile_device_module_7_welshjm;

[QueryProperty(nameof(Username), "username")]
[QueryProperty(nameof(Email), "email")]
public partial class ProfilePage : ContentPage
{
	public string Username { get; set; }

	public string Email { get; set; }
	public ProfilePage()
	{
		InitializeComponent();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		UsernameLabel.Text = $"Username: {Username}";
		EmailLabel.Text = $"Email: {Email}";

        await DisplayAlertAsync("Success!", "User creation was successful!", "Okay");
    }

	private async void Button_Clicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");

    }
}