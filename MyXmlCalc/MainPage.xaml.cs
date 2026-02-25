using Android.Views;
using System.Data;

namespace MyXmlCalc
{
    public partial class MainPage : ContentPage
    {
        private readonly DataTable dt = new ();
        public MainPage()
        {
            InitializeComponent();
        }
   
        private void Button_Clicked(object sender, EventArgs e)
        {
            UpdateDisplay((sender as Button)?.Text ?? string.Empty);
        }

        public void UpdateDisplay(string newData)
        {
            string display = lblDisplay.Text;
            if (newData == "C")
                display = string.Empty;
            else if (newData == "=")
            {
                try
                {
                    display = dt.Compute(display, null).ToString() ?? string.Empty;
                }
                catch
                {
                    display = "Error";
                }
            }
            else
                display = display == "Error" ? newData : display + newData;
           lblDisplay.Text = display;
        }
    }

}
