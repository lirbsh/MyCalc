using MyCalc.ModelsLogic;
namespace MyCalc.ViewModels
{
    internal class MainPageVM
    {
        public MainPageVM(Grid grdMain)
        {
            MainGrid mg = new(grdMain);
            Calculator calc = new();
            mg.ButtonClicked += (s, data) => calc.UpdateDisplay(data); //  OnButtonClicked;
            calc.DisplayChanged += (s, data) => mg.Display = data;
        }
    }
}