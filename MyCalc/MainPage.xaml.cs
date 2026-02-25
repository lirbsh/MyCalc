using MyCalc.ViewModels;

namespace MyCalc
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            _ = new MainPageVM(grdMain);
        }
    }
}
