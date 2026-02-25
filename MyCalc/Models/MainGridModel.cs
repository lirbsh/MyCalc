namespace MyCalc.Models
{
    internal abstract class MainGridModel
    {
        protected Label lblDisplay = new() { VerticalOptions = LayoutOptions.Center, FontSize = 30, HorizontalTextAlignment = TextAlignment.Center };
        protected abstract void Init(Grid grdMain);
        protected abstract Button CreateButton(string text);

        public EventHandler<string>? ButtonClicked;
        public string Display { set => lblDisplay.Text = value; } 
    }
}