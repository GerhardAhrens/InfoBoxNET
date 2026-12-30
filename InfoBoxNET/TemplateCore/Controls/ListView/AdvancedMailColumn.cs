
namespace System.Windows.Controls
{
    using System.Windows;
    using System.Windows.Data;
    using System.Windows.Media;

    /// <summary>
    /// GridViewColumn zur optischen Darstellung einer E-Mail-Adresse
    /// im Hyperlink-Stil ohne eigene Klickfunktion.
    /// </summary>
    public class AdvancedMailColumn : GridViewColumn
    {
        private BindingBase _mailBinding;

        public BindingBase MailBinding
        {
            get => _mailBinding;
            set
            {
                _mailBinding = value;
                CreateCellTemplate();
            }
        }

        public Brush LinkForeground { get; set; } =
            new SolidColorBrush(Color.FromRgb(0x30, 0x78, 0xD4));

        public double LinkFontSize { get; set; } = 13;

        private void CreateCellTemplate()
        {
            if (_mailBinding == null)
                return;

            var textFactory = new FrameworkElementFactory(
                typeof(TextBlock));

            textFactory.SetBinding(
                TextBlock.TextProperty,
                _mailBinding);

            textFactory.SetValue(
                TextBlock.ForegroundProperty,
                LinkForeground);

            textFactory.SetValue(
                TextBlock.FontSizeProperty,
                LinkFontSize);

            textFactory.SetValue(
                TextBlock.TextDecorationsProperty,
                TextDecorations.Underline);

            textFactory.SetValue(
                TextBlock.TextTrimmingProperty,
                TextTrimming.CharacterEllipsis);

            textFactory.SetValue(
                FrameworkElement.VerticalAlignmentProperty,
                VerticalAlignment.Center);

            textFactory.SetValue(
                FrameworkElement.MarginProperty,
                new Thickness(2, 0, 4, 0));

            CellTemplate = new DataTemplate
            {
                VisualTree = textFactory
            };
        }

        /// <summary>
        /// Ermittelt die angezeigte E-Mail-Adresse eines Datensatzes.
        /// Das Binding einschließlich Converter wird berücksichtigt.
        /// </summary>
        internal string GetEmail(object dataItem)
        {
            if (_mailBinding == null || dataItem == null)
                return null;

            var textBlock = new TextBlock
            {
                DataContext = dataItem
            };

            BindingOperations.SetBinding(textBlock, TextBlock.TextProperty, _mailBinding);

            return textBlock.Text;
        }
    }
}
