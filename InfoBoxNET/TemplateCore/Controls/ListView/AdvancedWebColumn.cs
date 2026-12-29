namespace System.Windows.Controls
{
    using System.Windows;
    using System.Windows.Data;
    using System.Windows.Media;

    /// <summary>
    /// GridViewColumn zur optischen Darstellung einer URL
    /// im Hyperlink-Stil ohne eigene Klickfunktion.
    /// </summary>
    public class AdvancedWebColumn : GridViewColumn
    {
        private BindingBase _webBinding;

        public BindingBase WebBinding
        {
            get => _webBinding;
            set
            {
                _webBinding = value;
                CreateCellTemplate();
            }
        }

        public Brush LinkForeground { get; set; } =
            new SolidColorBrush(Color.FromRgb(0x30, 0x78, 0xD4));

        public double LinkFontSize { get; set; } = 13;

        public AdvancedWebColumn()
        {
        }

        private void CreateCellTemplate()
        {
            if (_webBinding == null)
                return;

            var textFactory =
                new FrameworkElementFactory(typeof(TextBlock));

            textFactory.SetBinding(
                TextBlock.TextProperty,
                _webBinding);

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
        /// Ermittelt den angezeigten URL-Wert für einen Datensatz.
        /// Das Binding einschließlich Converter wird berücksichtigt.
        /// </summary>
        internal string GetUrl(object dataItem)
        {
            if (_webBinding == null || dataItem == null)
                return null;

            var textBlock = new TextBlock
            {
                DataContext = dataItem
            };

            BindingOperations.SetBinding(
                textBlock,
                TextBlock.TextProperty,
                _webBinding);

            return textBlock.Text;
        }
    }
}