namespace kantor_sroda
{
    public partial class MainPage : ContentPage
    {
        double kurs = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            
           if(!double.TryParse(kwotaEntry.Text, out double kwota))
            {
                DisplayAlertAsync("Błąd", "Wprowadź poprawną kwotę", "OK");
                return;
            }
            double wynik = kwota * kurs;
            wynikEntry.Text = $"{wynik:F2}";
        
        }

        private void euroRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
         
            
                przeliczbtn.IsEnabled = true;
                kurs = 4.24;
                kursLbl.Text = "Kurs: " + kurs;
                obrazekImg.Source = "euro.png";
            
        }

        private void dolarRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
           
            
                przeliczbtn.IsEnabled = true;
                kurs = 3.63;
                kursLbl.Text = "Kurs: " + kurs;
                obrazekImg.Source = "dolar.png";
            
        }

        private void funtRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
          
            
                przeliczbtn.IsEnabled = true;
                kurs = 4.85;
                kursLbl.Text = "Kurs: " + kurs;
                obrazekImg.Source = "funt.png";
            
        }
    }
}