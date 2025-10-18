using OperacionesApp.Clases;

namespace OperacionesApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void BtnSuma_Clicked(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                var op = CrearOperacion();
                double resultado = op.Sumar();
                await NavegarResultado(resultado, "Suma");
            }
        }

        private async void BtnResta_Clicked(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                var op = CrearOperacion();
                double resultado = op.Restar();
                await NavegarResultado(resultado, "Resta");
            }
        }

        private async void BtnMultiplicar_Clicked(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                var op = CrearOperacion();
                double resultado = op.Multiplicar();
                await NavegarResultado(resultado, "Multiplicación");
            }
        }

        private async void BtnDividir_Clicked(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                var op = CrearOperacion();
                double resultado = op.Dividir();
                await NavegarResultado(resultado, "División");
            }
        }

        private Operaciones CrearOperacion()
        {
            double n1 = double.Parse(txtNumero1.Text);
            double n2 = double.Parse(txtNumero2.Text);
            return new Operaciones(n1, n2);
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtNumero1.Text) || string.IsNullOrEmpty(txtNumero2.Text))
            {
                DisplayAlert("Error", "Por favor ingrese ambos números", "OK");
                return false;
            }
            return true;
        }

        private async Task NavegarResultado(double resultado, string tipoOperacion)
        {
            await Navigation.PushAsync(new ResultadoPage(resultado, tipoOperacion));
        }
    }
}

