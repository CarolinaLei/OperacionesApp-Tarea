namespace OperacionesApp
{
    public partial class ResultadoPage : ContentPage
    {
        public ResultadoPage(double resultado, string operacion)
        {
            InitializeComponent();
            lblOperacion.Text = $"Resultado de la {operacion}";
            lblResultado.Text = resultado.ToString("0.##");
        }

        private async void BtnVolver_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
