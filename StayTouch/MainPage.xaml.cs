namespace StayTouch;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnRegistrarseClicked(object sender, EventArgs e)
    {
        // Validar campos
        if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
            string.IsNullOrWhiteSpace(CorreoEntry.Text) ||
            string.IsNullOrWhiteSpace(TelefonoEntry.Text) ||
            string.IsNullOrWhiteSpace(ContrasenaEntry.Text))
        {
            await DisplayAlert("Error", "Completa todos los campos", "OK");
            return;
        }

        // Validar correo
        if (!CorreoEntry.Text.Contains("@") || !CorreoEntry.Text.Contains("."))
        {
            await DisplayAlert("Error", "Correo no válido", "OK");
            return;
        }

        // Guardar datos del usuario
        string nombreUsuario = NombreEntry.Text;
        string correoUsuario = CorreoEntry.Text;
        string telefonoUsuario = TelefonoEntry.Text;

        // Crear Dashboard y pasar datos
        var dashboard = new DashboardPage(nombreUsuario);
        dashboard.SetDatosUsuario(nombreUsuario, correoUsuario, telefonoUsuario);

        await Navigation.PushAsync(dashboard);
    }

    private async void OnIniciarSesionTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Información", "Funcionalidad de inicio de sesión próximamente", "OK");
    }
}