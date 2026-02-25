using MyCalc.Models;
using System.Data;

namespace MyCalc.ModelsLogic
{
    internal class Calculator: CalculatorModel
    {
        public void UpdateDisplay(string newData)
        {
            if (newData == Keys.Clear)
                display = string.Empty;
            else if (newData == Keys.Equal)
            {
                try
                {
                    display = new DataTable().Compute(display, null).ToString() ?? string.Empty;
                }
                catch
                {
                    display = Keys.Error;
                }
            }
            else
                display = display == Keys.Error ? newData : display + " " + newData;
            DisplayChanged?.Invoke(this, display);
        }
    }
}