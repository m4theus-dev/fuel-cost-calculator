namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double etanol = Convert.ToDouble(txtEtanol.Text.Replace("R$", "").Trim());
                double gasolina = Convert.ToDouble(txtGasolina.Text.Replace("R$", "").Trim());

                string msg = "";

                if (etanol <= (gasolina * 0.7))
                {
                    msg = "Etanol é a melhor opção!";
                }
                else
                {
                    msg = "Gasolina é a melhor opção!";
                }

                DisplayAlert("Resultado", msg, "Fechar");
            }

            catch (Exception ex)
            {
                DisplayAlert("Ops!", ex.Message, "Fechar");
            }
        }

        private void OnCurrencyTextChanged(object sender, TextChangedEventArgs e)
        {
            var entry = sender as Entry;
            if (entry == null) return;

            string texto = new string(entry.Text.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(texto))
            {
                entry.Text = "R$ 0,00";
                return;
            }

            if (decimal.TryParse(texto, out decimal valor))
            {
                valor /= 100;
                string textoFormatado = $"R$ {valor:N2}";

                if (entry.Text != textoFormatado)
                {
                    entry.Text = textoFormatado;
                    entry.CursorPosition = entry.Text.Length;
                }
            }
        }

    }

}
