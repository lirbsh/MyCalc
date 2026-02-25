using MyCalc.Models;
namespace MyCalc.ModelsLogic
{
    internal class MainGrid : MainGridModel
    {
        public MainGrid(Grid grdMain)
        {
            Init(grdMain);
        }
        protected override void Init(Grid grdMain)
        {
            grdMain.RowSpacing = 1;
            grdMain.ColumnSpacing = 1;
            for (int i = 0; i < 4; i++)
                grdMain.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            for (int i = 0; i < 6; i++)
                grdMain.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grdMain.AddWithSpan(lblDisplay, 0, 0, 1, 6);
            int count = 1;
            for (int i = 3; i > 0; i--)
                for (int j = 0; j < 3; j++)
                    grdMain.Add(CreateButton(count++.ToString()), j, i);
             grdMain.Add(CreateButton("0"), 1, 4);
             grdMain.Add(CreateButton(Keys.Clear), 0, 4);
             grdMain.Add(CreateButton(Keys.Equal), 2, 4);
             string[] ops = [Keys.Plus,Keys.Minus,Keys.Multiply,Keys.Divide] ;
                for (int i = 0; i < 4; i++)
                    grdMain.Add(CreateButton(ops[i]), 3, i + 1);
        }
        protected override Button CreateButton(string text)
        {
            Button btn = new() { Text = text, FontSize = 30 };
            btn.Clicked += (s, e) => 
                ButtonClicked?.Invoke(s, (s as Button)?.Text ?? string.Empty);
            return btn;
        }
    }
}