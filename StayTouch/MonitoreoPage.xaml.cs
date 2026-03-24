using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Dispatching;

namespace StayTouch;

public partial class MonitoreoPage : ContentPage
{
    private Random random = new Random();
    private bool monitoreando = false;
    private System.Timers.Timer timer;
    private List<int> lecturas = new List<int> { 72, 68, 75, 70, 78, 72, 85, 68, 73, 71 };

    public MonitoreoPage()
    {
        InitializeComponent();
        CargarDatosIniciales();
    }

    private void CargarDatosIniciales()
    {
        FrecuenciaLabel.Text = "72";
        MinimoLabel.Text = "68";
        PromedioLabel.Text = "72";
        MaximoLabel.Text = "85";
        EstadoLabel.Text = "Normal";
        EstadoLabel.TextColor = Color.FromArgb("#4CAF50");
        RecomendacionLabel.Text = "Tu ritmo cardíaco está en niveles saludables";
        UltimaMedicionLabel.Text = DateTime.Now.ToString("HH:mm");
    }

    private async void OnIniciarMonitoreoClicked(object sender, EventArgs e)
    {
        if (!monitoreando)
        {
            monitoreando = true;
            MonitoreoButton.Text = "Detener Monitoreo";
            MonitoreoButton.BackgroundColor = Color.FromArgb("#D32F2F");

            await DisplayAlert("Monitoreo", "Iniciando monitoreo...", "OK");

            timer = new System.Timers.Timer(3000);
            timer.Elapsed += SimularLectura;
            timer.Start();
        }
        else
        {
            monitoreando = false;
            MonitoreoButton.Text = "Iniciar Monitoreo";
            MonitoreoButton.BackgroundColor = Color.FromArgb("#4A90E2");

            timer?.Stop();
            timer?.Dispose();

            await DisplayAlert("Monitoreo", "Monitoreo detenido", "OK");
        }
    }

    private void SimularLectura(object sender, System.Timers.ElapsedEventArgs e)
    {
        int nuevaFrecuencia = random.Next(60, 95);
        lecturas.Add(nuevaFrecuencia);

        int minimo = lecturas.Min();
        int maximo = lecturas.Max();
        double promedio = lecturas.Average();

        MainThread.BeginInvokeOnMainThread(() =>
        {
            FrecuenciaLabel.Text = nuevaFrecuencia.ToString();
            MinimoLabel.Text = minimo.ToString();
            MaximoLabel.Text = maximo.ToString();
            PromedioLabel.Text = Math.Round(promedio).ToString();
            UltimaMedicionLabel.Text = DateTime.Now.ToString("HH:mm:ss");

            if (nuevaFrecuencia < 60)
            {
                EstadoLabel.Text = "Bajo";
                EstadoLabel.TextColor = Color.FromArgb("#FF9800");
                RecomendacionLabel.Text = "Frecuencia baja. Consulta a tu médico.";
            }
            else if (nuevaFrecuencia > 90)
            {
                EstadoLabel.Text = "Elevado";
                EstadoLabel.TextColor = Color.FromArgb("#D32F2F");
                RecomendacionLabel.Text = "Frecuencia elevada. Respira profundo.";
            }
            else
            {
                EstadoLabel.Text = "Normal";
                EstadoLabel.TextColor = Color.FromArgb("#4CAF50");
                RecomendacionLabel.Text = "Tu ritmo cardíaco está saludable";
            }
        });
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        if (monitoreando)
        {
            timer?.Stop();
            timer?.Dispose();
        }
        await Navigation.PopAsync();
    }
}