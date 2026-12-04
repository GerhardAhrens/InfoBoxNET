namespace System.Windows.Controls
{
    using System.Windows.Input;
    using System.Windows.Media;

    public class ButtonItem
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ImageSource Icon { get; set; }

        public ICommand Command { get; set; }

        public object CommandParameter { get; set; }
    }
}
