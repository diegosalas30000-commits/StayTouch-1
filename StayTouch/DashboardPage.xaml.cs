using System.Collections.ObjectModel;

namespace StayTouch;

public partial class DashboardPage : ContentPage
{
    private string nombreUsuario;
    private string correoUsuario;
    private string telefonoUsuario;
    private ObservableCollection<Alerta> historialAlertas;

    public DashboardPage(string nombre)
    {
        InitializeComponent();
        nombreUsuario = nombre;
        LblNombreUsuario.Text = $"{nombreUsuario}";

        // Inicializar historial
        historialAlertas = new ObservableCollection<Alerta>();
        ListaAlertas.ItemsSource = historialAlertas;

        // Alerta de bienvenida
        historialAlertas.Add(new Alerta
        {
            Fecha = DateTime.Now.ToString("HH:mm"),
            Mensaje = "✅ Bienvenido a StayTouch"
        });
    }

    // Método para pasar datos del usuario
    public void SetDatosUsuario(string nombre, string correo, string telefono)
    {
        nombreUsuario = nombre;
        correoUsuario = correo;
        telefonoUsuario = telefono;
        LblNombreUsuario.Text = $"{nombreUsuario}";
    }

    // ==================== BOTÓN DE EMERGENCIA ====================
    private async void OnPanicButtonClicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert(
            "🚨 CONFIRMAR EMERGENCIA",
            "¿Estás seguro de enviar una alerta a tus contactos?",
            "SÍ, ENVIAR",
            "Cancelar");

        if (confirmar)
        {
            historialAlertas.Insert(0, new Alerta
            {
                Fecha = DateTime.Now.ToString("HH:mm:ss"),
                Mensaje = "🚨 ALERTA DE EMERGENCIA ENVIADA"
            });

            try { Vibration.Default.Vibrate(1000); } catch { }

            await DisplayAlert("✅ ALERTA ENVIADA", "Tus contactos han sido notificados", "OK");
        }
    }

    // ==================== SIGNOS CARDÍACOS ====================
    private async void OnSignosCardiacosClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MonitoreoPage());
    }

    // ==================== RASTREO GPS ====================
    // 👉 ESTE BOTÓN ABRE LA PANTALLA DE GPS
    private async void OnRastreoGPSClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RastreoGpsPage());
    }

    // ==================== ALERTAS ====================
    private async void OnAlertasClicked(object sender, EventArgs e)
    {
        if (historialAlertas.Count == 0)
        {
            await DisplayAlert("Historial de Alertas", "No hay alertas registradas", "OK");
            return;
        }

        string mensaje = "📋 HISTORIAL DE ALERTAS:\n\n";
        foreach (var alerta in historialAlertas)
        {
            mensaje += $"🕐 {alerta.Fecha}\n{alerta.Mensaje}\n\n";
        }
        await DisplayAlert("Historial de Alertas", mensaje, "OK");
    }

    // ==================== MI PERFIL ====================
    private async void OnMiPerfilClicked(object sender, EventArgs e)
    {
        string perfilInfo = $"👤 PERFIL DE USUARIO\n\n";
        perfilInfo += $"📛 Nombre: {nombreUsuario}\n";
        perfilInfo += $"📧 Correo: {correoUsuario ?? "No registrado"}\n";
        perfilInfo += $"📱 Teléfono: {telefonoUsuario ?? "No registrado"}\n";
        perfilInfo += $"📅 Miembro desde: {DateTime.Now.Year}\n\n";
        perfilInfo += $"🔔 Alertas enviadas: {historialAlertas.Count}\n";
        perfilInfo += $"🟢 Estado: Activo";

        await DisplayAlert("Mi Perfil", perfilInfo, "OK");
    }

    // ==================== CONEXIÓN WIFI ====================
    private async void OnConexionWiFiClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Conexión WiFi",
            "📶 Estado: Conectado\n🌐 Red: StayTouch_Network\n📡 Señal: Excelente (90%)\n🔒 Seguridad: WPA2\n📱 IP: 192.168.1.100",
            "OK");

        historialAlertas.Insert(0, new Alerta
        {
            Fecha = DateTime.Now.ToString("HH:mm:ss"),
            Mensaje = "📶 Estado de WiFi consultado"
        });
    }

    // ==================== CONTACTOS DE EMERGENCIA ====================
    private async void OnContactosClicked(object sender, EventArgs e)
    {
        bool agregar = await DisplayAlert("Contactos de Emergencia",
            "📞 CONTACTOS GUARDADOS:\n\n👩 Mamá: 444-123-4567\n👨 Papá: 444-234-5678\n👦 Hermano: 444-345-6789\n\n¿Quieres agregar un nuevo contacto?",
            "Agregar", "Cancelar");

        if (agregar)
        {
            string nombre = await DisplayPromptAsync("Nuevo contacto", "Nombre del contacto:");
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                string telefono = await DisplayPromptAsync("Nuevo contacto", "Teléfono:", keyboard: Keyboard.Telephone);
                if (!string.IsNullOrWhiteSpace(telefono))
                {
                    await DisplayAlert("Éxito", $"Contacto {nombre} agregado correctamente", "OK");
                    historialAlertas.Insert(0, new Alerta
                    {
                        Fecha = DateTime.Now.ToString("HH:mm:ss"),
                        Mensaje = $"📞 Nuevo contacto agregado: {nombre}"
                    });

                    // Actualizar la lista de contactos mostrada
                    if (LblContactos.Text == "No hay contactos configurados")
                    {
                        LblContactos.Text = $"📱 {nombre}: {telefono}";
                    }
                    else
                    {
                        LblContactos.Text += $"\n📱 {nombre}: {telefono}";
                    }
                }
            }
        }
    }

    // ==================== CERRAR SESIÓN ====================
    private async void OnCerrarSesionClicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Cerrar sesión", "¿Estás seguro de cerrar sesión?", "Sí", "No");
        if (confirmar)
        {
            await Navigation.PopToRootAsync();
        }
    }
}

// Clase para las alertas
public class Alerta
{
    public string Fecha { get; set; }
    public string Mensaje { get; set; }
}