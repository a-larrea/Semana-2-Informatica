namespace alarreaS2B.Views;

public partial class vRegistro : ContentPage
{
    public vRegistro()
    {
        InitializeComponent();
    }

    private async void btnImprimir_Clicked(object sender, EventArgs e)
    {
        //Texto
        string nombre = txtNombre.Text;

        //DatePicker
        DateTime dt = dpNacimiento.Date ?? DateTime.Today;
        string fNac = $"{dt.Day:D2}/{dt.Month:D2}/{dt.Year}";


        //Picker

        if (pkCarrera.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Elije una carrera", "Cerrar");
        }
        else
        {
            string carrera = pkCarrera.Items[pkCarrera.SelectedIndex].ToString();

            await DisplayAlert("MENSAJE DE ALERTA",
                "Bienvenido " + nombre + " tu carrera es " + carrera,
                "Cerrar");
        }



        //Picker

        if (pkCarrera.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Elije una carrera", "Cerrar");
        }
        else
        {
            string carrera = pkCarrera.Items[pkCarrera.SelectedIndex].ToString();

            await DisplayAlert("MENSAJE DE ALERTA",
                "Bienvenido " + nombre + " tu carrera es " + carrera+
                "\n Naciste en "+fNac,
                "Cerrar" );
        }

    }
}