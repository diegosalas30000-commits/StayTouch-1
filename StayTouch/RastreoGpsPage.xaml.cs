using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace StayTouch;

public partial class RastreoGpsPage : ContentPage
{
    private bool rastreando = false;
    private System.Timers.Timer timer;
    private double latitudActual = 19.4326; // Ciudad de México
    private double longitudActual = -99.1332;

    public RastreoGpsPage()
    {
        InitializeComponent();
        CargarUbicacionActual();
    }

    private async void CargarUbicacionActual()
    {
        try
        {
            // Intentar obtener ubicación real del GPS
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.Default.GetLocationAsync(request);
            
            if (location != null)
            {
                latitudActual = location.Latitude;
                longitudActual = location.Longitude;
                
                // Obtener nombre de la ciudad (geocodificación inversa)
                var placemarks = await Geocoding.Default.GetPlacemarksAsync(latitudActual, longitudActual);
                var placemark = placemarks?.FirstOrDefault();
                
                if (placemark != null)
                {
                    CiudadLabel.Text = $"{placemark.Locality}, {placemark.CountryName}";
                }
                else
                {
                    CiudadLabel.Text = "Ubicación obtenida";
                }
            }
            else
            {
                // Usar ubicación por defecto
                CiudadLabel.Text = "Ciudad de México, CDMX";
            }
        }
        catch (Exception)
        {
            // Si hay error, usar ubicación simulada
            CiudadLabel.Text = "Ciudad de México, CDMX";
        }
        
        LatitudLabel.Text = latitudActual.ToString("F4");
        LongitudLabel.Text = longitudActual.ToString("F4");
        UltimaActualizacionLabel.Text = DateTime.Now.ToString("HH:mm:ss");
    }

    private async void OnIniciarRastreoClicked(object sender, EventArgs e)
    {
        if (!rastreando)
        {
            // Iniciar rastreo
            rastreando = true;
            BtnRastreo.Text = "Detener Rastreo";
            BtnRastreo.BackgroundColor = Color.FromArgb("#D32F2F");
            EstadoRastreoLabel.Text = "Activo";
            EstadoRastreoLabel.TextColor = Color.FromArgb("#4CAF50");
            
            await DisplayAlert("Rastreo GPS", "Rastreo iniciado. La ubicación se actualizará cada 5 segundos.", "OK");
            
            // Iniciar timer para actualizar ubicación simulada (para prueba)
            timer = new System.Timers.Timer(5000);
            timer.Elapsed += SimularMovimiento;
            timer.Start();
        }
        else
        {
            // Detener rastreo
            rastreando = false;
            BtnRastreo.Text = "Iniciar Rastreo";
            BtnRastreo.BackgroundColor = Color.FromArgb("#4A90E2");
            EstadoRastreoLabel.Text = "Desactivado";
            EstadoRastreoLabel.TextColor = Color.FromArgb("#FF9800");
            
            timer?.Stop();
            timer?.Dispose();
            
            await DisplayAlert("Rastreo GPS", "Rastreo detenido", "OK");
        }
    }

    private void SimularMovimiento(object sender, System.Timers.ElapsedEventArgs e)
    {
        // Simular pequeño movimiento (para prueba)
        latitudActual += (new Random().NextDouble() - 0.5) * 0.001;
        longitudActual += (new Random().NextDouble() - 0.5) * 0.001;
        
        MainThread.BeginInvokeOnMainThread(() =>
        {
            LatitudLabel.Text = latitudActual.ToString("F4");
            LongitudLabel.Text = longitudActual.ToString("F4");
            UltimaActualizacionLabel.Text = DateTime.Now.ToString("HH:mm:ss");
            
            // Cambiar estado visual
            EstadoRastreoLabel.Text = "Activo • Actualizando";
        });
    }

    private async void OnCompartirUbicacionClicked(object sender, EventArgs e)
    {
        string mensaje = $"📍 Mi ubicación actual:\n" +
                         $"🌐 Latitud: {latitudActual:F4}\n" +
                         $"🌐 Longitud: {longitudActual:F4}\n" +
                         $"📍 {CiudadLabel.Text}\n\n" +
                         $"Enviado desde StayTouch - Tu salud en tus manos";
        
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Text = mensaje,
            Title = "Compartir ubicación"
        });
        
        // Registrar en historial (si tienes acceso al dashboard)
        await DisplayAlert("Compartido", "Ubicación compartida con tus contactos", "OK");
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        if (rastreando)
        {
            timer?.Stop();
            timer?.Dispose();
        }
        await Navigation.PopAsync();
    }
}