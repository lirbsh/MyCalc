using System.Data;

namespace MyCalc.Models
{
    internal abstract class CalculatorModel
    {
        protected string display = string.Empty;
        protected DataTable dt = new();
        public EventHandler<string>? DisplayChanged;
    }
}