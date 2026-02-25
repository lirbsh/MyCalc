namespace MyCalc.Models
{
    internal abstract class CalculatorModel
    {
        protected string display = string.Empty;
        public EventHandler<string>? DisplayChanged;
    }
}