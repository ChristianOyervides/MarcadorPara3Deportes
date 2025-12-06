using System.Security.Cryptography.X509Certificates;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        bool bas;
        bool ten;
        int set1;
        int set2;
        public MainPage()
        {
            ten = false;
            bas = false;
            set1 = 0;
            set2 = 0;

            InitializeComponent();
        }
        
        private async void OnAumentarVal1Clicked(object? sender, EventArgs e)
        {
            if (bas)
            {
                string opcion = await DisplayActionSheet("Selecciona una opción", "Cancelar", null, "1 punto", "2 puntos", "3 puntos");

                switch (opcion)
                {
                    case "1 punto":
                        try
                        {
                            int punto = int.Parse(lblVal1.Text);
                            int total;
                            total = punto + 1;
                            lblVal1.Text = $"{total}";
                        }
                        catch (Exception ex)
                        {
                            DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
                        }
                        break;
                    case "2 puntos":
                        try
                        {
                            int punto = int.Parse(lblVal1.Text);
                            int total;
                            total = punto + 2;
                            lblVal1.Text = $"{total}";
                        }
                        catch (Exception ex)
                        {
                            DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
                        }
                        break;
                    case "3 puntos":
                        try
                        {
                            int punto = int.Parse(lblVal1.Text);
                            int total;
                            total = punto + 3;
                            lblVal1.Text = $"{total}";
                        }
                        catch (Exception ex)
                        {
                            DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
                        }
                        break;
                    default:
                        return;
                }
            }
            else if(ten == true)
            {
                switch(lblVal1.Text)
                {
                    case "0":
                        lblVal1.Text = "15";
                        break;
                    case "15":
                        lblVal1.Text = "30";
                        break;
                    case "30":
                        lblVal1.Text = "40";
                        break;
                    case "40":
                        if(lblVal2.Text == "40")
                            lblVal1.Text = "Ventaja";
                        else if(lblVal2.Text == "Ventaja")
                        {
                            lblVal2.Text = "40";
                        }
                        else
                        {
                            if (set1 == 2)
                            {
                                DisplayAlert("Ganador", $"El jugador local {eLocal.Text} ha ganado el partido.", "OK");
                                Reiniciar();
                                Vset.Text = "0";
                                Lset.Text = "0";
                            }
                            else
                            {
                                set1 += 1;
                                Lset.Text = set1.ToString();
                                lblVal1.Text = "0";
                                lblVal2.Text = "0";
                                DisplayAlert("Set Ganado", $"El jugador local {eLocal.Text} ha ganado el set {set1}-{set2}.", "OK");
                            }
                        }
                        break;
                    case "Ventaja":
                        if (set1 == 2)
                        {
                            DisplayAlert("Ganador", $"El jugador local {eLocal.Text} ha ganado el partido.", "OK");
                            Vset.Text = "0";
                            Lset.Text = "0";
                            Reiniciar();
                            ten = true;
                        }
                        else
                        {
                            set1 += 1;
                            Lset.Text = set1.ToString();
                            lblVal1.Text = "0";
                            lblVal2.Text = "0";
                            DisplayAlert("Set Ganado", $"El jugador local {eLocal.Text} ha ganado el set {set1}-{set2}.", "OK");
                            ten = true;
                        }
                        break;
                    default:
                        lblVal1.Text = "0";
                        lblVal2.Text = "0";
                        break;
                }
            }
            else
            {
                try
                {
                    int punto = int.Parse(lblVal1.Text);
                    int total;
                    total = punto + 1;
                    lblVal1.Text = $"{total}";
                }
                catch (Exception ex)
                {
                    DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
                }
            }
        }

        private async void OnAumentarVal2Clicked(object? sender, EventArgs e)
        {
            if (bas)
            {
                string opcion = await DisplayActionSheet("Selecciona una opción", "Cancelar", null, "1 punto", "2 puntos", "3 puntos");

                switch (opcion)
                {
                    case "1 punto":
                        try
                        {
                            int punto = int.Parse(lblVal1.Text);
                            int total;
                            total = punto + 1;
                            lblVal2.Text = $"{total}";
                        }
                        catch (Exception ex)
                        {
                            DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
                        }
                        break;
                    case "2 puntos":
                        try
                        {
                            int punto = int.Parse(lblVal1.Text);
                            int total;
                            total = punto + 2;
                            lblVal2.Text = $"{total}";
                        }
                        catch (Exception ex)
                        {
                            DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
                        }
                        break;
                    case "3 puntos":
                        try
                        {
                            int punto = int.Parse(lblVal1.Text);
                            int total;
                            total = punto + 3;
                            lblVal2.Text = $"{total}";
                        }
                        catch (Exception ex)
                        {
                            DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
                        }
                        break;
                    default:
                        return;
                }
            }
            else if (ten == true)
            {
                switch (lblVal2.Text)
                {
                    case "0":
                        lblVal2.Text = "15";
                        break;
                    case "15":
                        lblVal2.Text = "30";
                        break;
                    case "30":
                        lblVal2.Text = "40";
                        break;
                    case "40":
                        if (lblVal1.Text == "40")
                            lblVal2.Text = "Ventaja";
                        else if (lblVal1.Text == "Ventaja")
                        {
                            lblVal1.Text = "40";
                        }
                        else
                        {
                            if (set2 == 2)
                            {
                                DisplayAlert("Ganador", $"El jugador visitante {eVisitante.Text} ha ganado el partido.", "OK");
                                Reiniciar();
                                Vset.Text = "0";
                                Lset.Text = "0";
                                ten = true;
                            }
                            else
                            {
                                set2 += 1;
                                Vset.Text = set2.ToString();
                                lblVal1.Text = "0";
                                lblVal2.Text = "0";
                                DisplayAlert("Set Ganado", $"El jugador visitante {eVisitante.Text} ha ganado el set {set1}-{set2}.", "OK");
                            }
                        }
                        break;
                    case "Ventaja":
                        if (set2 == 2)
                        {
                            DisplayAlert("Ganador", $"El jugador visitante {eVisitante.Text} ha ganado el partido.", "OK");
                            Reiniciar();
                            Vset.Text = "0";
                            Lset.Text = "0";
                            ten = true;
                        }
                        else
                        {
                            set2 += 1;
                            Vset.Text = set2.ToString();
                            lblVal1.Text = "0";
                            lblVal2.Text = "0";
                            DisplayAlert("Set Ganado", $"El jugador visitante {eVisitante.Text} ha ganado el set {set1}-{set2}.", "OK");
                        }
                        break;
                    default:
                        lblVal1.Text = "0";
                        lblVal2.Text = "0";
                        break;
                }
            }
            else
            {
                try
                {
                    int punto = int.Parse(lblVal2.Text);
                    int total = punto + 1;
                    lblVal2.Text = $"{total}";
                }
                catch (Exception ex)
                {
                    DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
                }
            }
        }

        private void OnReducirVal1Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (ten == true)
                {
                    switch (lblVal1.Text)
                    {
                        case "15":
                            lblVal1.Text = "0";
                            break;
                        case "30":
                            lblVal1.Text = "15";
                            break;
                        case "40":
                            lblVal1.Text = "30";
                            if (lblVal2.Text == "Ventaja")
                                lblVal2.Text = "40";
                            break;
                        case "Ventaja":
                            lblVal1.Text = "40";
                            break;
                        default:
                            lblVal1.Text = "0";
                            break;
                    }
                    return;
                }
                else
                {
                    int punto = int.Parse(lblVal1.Text);
                    if (punto > 0)
                    {
                        int total = punto - 1;
                        lblVal1.Text = $"{total}";
                    }
                    else
                        lblVal1.Text = "0";
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
            }
        }

        private void OnReducirVal2Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (ten == true)
                {
                    switch (lblVal2.Text)
                    {
                        case "15":
                            lblVal2.Text = "0";
                            break;
                        case "30":
                            lblVal2.Text = "15";
                            break;
                        case "40":
                            lblVal2.Text = "30";
                            if (lblVal1.Text == "Ventaja")
                                lblVal1.Text = "40";
                            break;
                        case "Ventaja":
                            lblVal2.Text = "40";
                            break;
                        default:
                            lblVal2.Text = "0";
                            break;
                    }
                    return;
                }
                else
                {
                    int punto = int.Parse(lblVal2.Text);
                    if (punto > 0)
                    {
                        int total = punto - 1;
                        lblVal2.Text = $"{total}";
                    }
                    else
                        lblVal2.Text = "0";
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
            }
        }

        private void OnDeporteSeleccionado(object? sender, EventArgs e)
        {
            try
            {
                Reiniciar();
                lblSet1.Text = "";
                lblSet2.Text = "";
                Vset.Text = "";
                Lset.Text = "";
                string deporteSeleccionado = Deporte.SelectedItem?.ToString();

                if (deporteSeleccionado != null)
                {
                    switch(deporteSeleccionado
                        )
                    {
                        case "Futbol":
                            DisplayAlert("Deporte Seleccionado", "Has seleccionado Fútbol.", "OK");
                            colorFutbol();
                            break;
                        case "Baloncesto":
                            DisplayAlert("Deporte Seleccionado", "Has seleccionado Baloncesto.", "OK");
                            bas = true;
                            colorBasketball();
                            break;
                        case "Tenis":
                            DisplayAlert("Deporte Seleccionado", "Has seleccionado Tenis.", "OK");
                            ten = true;
                            lblSet1.Text = "Set";
                            lblSet2.Text = "Set";
                            Vset.Text = "0";
                            Lset.Text = "0";
                            colorTenis();
                            break;
                        default:
                            DisplayAlert("Deporte Seleccionado", "Deporte no reconocido.", "OK");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
            }
        }

        private void OnGanadorClicked(object? sender, EventArgs e)
        {
            try
            {
                int val1 = int.Parse(lblVal1.Text);
                int val2 = int.Parse(lblVal2.Text);
                if(set1 > set2)
                {
                    DisplayAlert("Ganador", $"El equipo local {eLocal.Text} es el ganador.", "OK");
                }else if(set1 < set2)
                {
                    DisplayAlert("Ganador", $"El equipo visitante {eVisitante.Text} es el ganador.", "OK");
                }
                else{
                    if (val1 > val2)
                    {
                        DisplayAlert("Ganador", $"El equipo local {eLocal.Text} es el ganador.", "OK");
                    }
                    else if (val2 > val1)
                    {
                        DisplayAlert("Ganador", $"El equipo visitante {eVisitante.Text} es el ganador.", "OK");
                    }
                    else
                    {
                        DisplayAlert("Empate", "El partido ha terminado en empate.", "OK");
                    }
                }
                Reiniciar();
                Deporte.SelectedItem = null;
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", "Por favor ingrese números válidos.", "OK");
            }
        }

        private void OnReiniciarClicked(object? sender, EventArgs e)
        {
            Reiniciar();
            Deporte.SelectedItem = null;
            lblSet1.Text = "";
            lblSet2.Text = "";
            Vset.Text = "";
            Lset.Text = "";
            colorPrincipal();
        }

        private void Reiniciar()
        {
            lblVal1.Text = "0";
            lblVal2.Text = "0";
            ten = false;
            bas = false;
            eLocal.Text = "";
            eVisitante.Text = "";
            set1 = 0;
            set2 = 0;
        }

        private void colorPrincipal()
        {
            MainLayout.BackgroundColor = Color.FromArgb("#546e7a");
            btnAumentar1.BackgroundColor = Color.FromArgb("#800080");
            btnAumentar2.BackgroundColor = Color.FromArgb("#800080");
            btnReducir1.BackgroundColor = Color.FromArgb("#800080");
            btnReducir2.BackgroundColor = Color.FromArgb("#800080");
            btnAumentar1.TextColor = Color.FromArgb("#ffffff");
            btnAumentar2.TextColor = Color.FromArgb("#ffffff");
            btnReducir1.TextColor = Color.FromArgb("#ffffff");
            btnReducir2.TextColor = Color.FromArgb("#ffffff");
        }

        private void colorFutbol()
        {
            MainLayout.BackgroundColor = Color.FromArgb("#4caf50");
            btnAumentar1.BackgroundColor = Color.FromArgb("#f5f5f5");
            btnAumentar2.BackgroundColor = Color.FromArgb("#f5f5f5");
            btnReducir1.BackgroundColor = Color.FromArgb("#f5f5f5");
            btnReducir2.BackgroundColor = Color.FromArgb("#f5f5f5");
            btnAumentar1.TextColor = Color.FromArgb("#000000");
            btnAumentar2.TextColor = Color.FromArgb("#000000");
            btnReducir1.TextColor = Color.FromArgb("#000000");
            btnReducir2.TextColor = Color.FromArgb("#000000");
        }

        private void colorBasketball()
        {
            MainLayout.BackgroundColor = Color.FromArgb("#d7b98e");
            btnAumentar1.BackgroundColor = Color.FromArgb("#f57c00");
            btnAumentar2.BackgroundColor = Color.FromArgb("#f57c00");
            btnReducir1.BackgroundColor = Color.FromArgb("#f57c00");
            btnReducir2.BackgroundColor = Color.FromArgb("#f57c00");
            btnAumentar1.TextColor = Color.FromArgb("#000000");
            btnAumentar2.TextColor = Color.FromArgb("#000000");
            btnReducir1.TextColor = Color.FromArgb("#000000");
            btnReducir2.TextColor = Color.FromArgb("#000000");
        }

        private void colorTenis()
        {
            MainLayout.BackgroundColor = Color.FromArgb("#1e90ff");
            btnAumentar1.BackgroundColor = Color.FromArgb("#ccff00");
            btnAumentar2.BackgroundColor = Color.FromArgb("#ccff00");
            btnReducir1.BackgroundColor = Color.FromArgb("#ccff00");
            btnReducir2.BackgroundColor = Color.FromArgb("#ccff00");
            btnAumentar1.TextColor = Color.FromArgb("#ffffff");
            btnAumentar2.TextColor = Color.FromArgb("#ffffff");
            btnReducir1.TextColor = Color.FromArgb("#ffffff");
            btnReducir2.TextColor = Color.FromArgb("#ffffff");
        }
    }
}