namespace mobile_device_module_7_welshjm
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            UsernameEntry.Text = "";
            EmailEntry.Text = "";
            PasswordEntry.Text = "";
            ConfirmPasswordEntry.Text = "";
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            bool isPasswordMatch = true;
            bool isFieldsPresent = true;
            if (!PasswordEntry.Text.Equals(ConfirmPasswordEntry.Text))
            {
                isPasswordMatch = false;
            }
            if (UsernameEntry.Text.Equals("") || EmailEntry.Text.Equals("") || PasswordEntry.Equals("") || ConfirmPasswordEntry.Text.Equals(""))
            {
                isFieldsPresent = false;
            }

            if(isPasswordMatch.Equals(false))
            {
                await DisplayAlertAsync("Error", "The passwords are not matching!", "Back");
            }
            else if(isFieldsPresent.Equals(false))
            {
                await DisplayAlertAsync("Error", "One of the required fields are missing!", "Back");
            }
            else if(isPasswordMatch.Equals(false) && isFieldsPresent.Equals(false))
            {
                await DisplayAlertAsync("Error", "The password fields are not matching and one of the required fields are missing!", "Back");
            }

            if (isPasswordMatch.Equals(false) || isFieldsPresent.Equals(false))
            {
                await Shell.Current.GoToAsync($"{nameof(ProfilePage)}?username={UsernameEntry.Text}&email={EmailEntry.Text}");
            }
        }

    }
}
