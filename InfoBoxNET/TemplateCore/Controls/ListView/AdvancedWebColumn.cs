
namespace System.Windows.Controls
{
    using System;
    using System.Diagnostics;
    using System.Windows;
    using System.Windows.Data;
    using System.Windows.Input;
    using System.Windows.Media;

    /// <summary>
    /// GridViewColumn zur Anzeige einer URL mit einer zusätzlichen
    /// Schaltfläche zum Öffnen der Webseite.
    /// </summary>
    public class AdvancedWebColumn : GridViewColumn
    {
        private BindingBase _webBinding;

        #region WebBinding

        /// <summary>
        /// Binding für die anzuzeigende URL.
        /// </summary>
        public BindingBase WebBinding
        {
            get => _webBinding;
            set
            {
                _webBinding = value;
                CreateCellTemplate();
            }
        }

        #endregion

        #region Button-Eigenschaften

        public Brush ButtonBackground { get; set; } =
            Brushes.Transparent;

        public Brush ButtonForeground { get; set; } =
            new SolidColorBrush(Color.FromRgb(0x30, 0x78, 0xD4));

        public Brush ButtonHoverBackground { get; set; } =
            new SolidColorBrush(Color.FromRgb(0xE5, 0xE5, 0xE5));

        public Brush ButtonPressedBackground { get; set; } =
            new SolidColorBrush(Color.FromRgb(0xD6, 0xD6, 0xD6));

        #endregion

        public AdvancedWebColumn()
        {
            CreateCellTemplate();
        }

        private void CreateCellTemplate()
        {
            if (_webBinding == null)
                return;

            // Haupt-Grid
            var gridFactory =
                new FrameworkElementFactory(typeof(Grid));

            // Spalten
            var textColumn =
                new FrameworkElementFactory(typeof(ColumnDefinition));

            textColumn.SetValue(
                ColumnDefinition.WidthProperty,
                new GridLength(1, GridUnitType.Star));

            var buttonColumn =
                new FrameworkElementFactory(typeof(ColumnDefinition));

            buttonColumn.SetValue(
                ColumnDefinition.WidthProperty,
                GridLength.Auto);

            gridFactory.AppendChild(textColumn);
            gridFactory.AppendChild(buttonColumn);

            // URL-Text
            var textFactory =
                new FrameworkElementFactory(typeof(TextBlock));

            textFactory.SetBinding(
                TextBlock.TextProperty,
                _webBinding);

            textFactory.SetValue(
                FrameworkElement.VerticalAlignmentProperty,
                VerticalAlignment.Center);

            textFactory.SetValue(
                FrameworkElement.MarginProperty,
                new Thickness(2, 0, 4, 0));

            textFactory.SetValue(
                TextBlock.TextTrimmingProperty,
                TextTrimming.CharacterEllipsis);

            gridFactory.AppendChild(textFactory);

            // Öffnen-Button
            var buttonFactory =
                new FrameworkElementFactory(typeof(Button));

            buttonFactory.AddHandler(UIElement.PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(Button_PreviewMouseLeftButtonDown));
            buttonFactory.SetValue(FrameworkElement.TagProperty, "AdvancedWebColumnButton");

            buttonFactory.SetValue(
                Grid.ColumnProperty, 1);

            buttonFactory.SetValue(
                FrameworkElement.WidthProperty, 28.0);

            buttonFactory.SetValue(
                FrameworkElement.HeightProperty, 26.0);

            buttonFactory.SetValue(
                FrameworkElement.VerticalAlignmentProperty,
                VerticalAlignment.Center);

            buttonFactory.SetValue(
                Control.PaddingProperty,
                new Thickness(0));

            buttonFactory.SetValue(
                Control.BackgroundProperty,
                ButtonBackground);

            buttonFactory.SetValue(
                Control.ForegroundProperty,
                ButtonForeground);

            buttonFactory.SetValue(
                Control.BorderThicknessProperty,
                new Thickness(0));

            buttonFactory.SetValue(
                Control.CursorProperty,
                Cursors.Hand);

            buttonFactory.SetValue(
                FrameworkElement.ToolTipProperty,
                "URL im Browser öffnen");

            // URL aus dem TextBlock übernehmen
            buttonFactory.SetBinding(
                FrameworkElement.TagProperty,
                new Binding
                {
                    Path = new PropertyPath(TextBlock.TextProperty),
                    RelativeSource = new RelativeSource(
                        RelativeSourceMode.FindAncestor,
                        typeof(TextBlock),
                        1)
                });

            // Symbol
            buttonFactory.SetValue(
                ContentControl.ContentProperty,
                "↗");

            buttonFactory.SetValue(
                Control.FontSizeProperty,
                17.0);

            buttonFactory.SetValue(
                Control.FontWeightProperty,
                FontWeights.SemiBold);

            // Windows-11-ähnliches Button-Template
            buttonFactory.SetValue(
                Control.TemplateProperty,
                CreateButtonTemplate());

            buttonFactory.AddHandler(
                Button.ClickEvent,
                new RoutedEventHandler(OpenUrl_Click));

            gridFactory.AppendChild(buttonFactory);

            CellTemplate = new DataTemplate
            {
                VisualTree = gridFactory
            };
        }

        private ControlTemplate CreateButtonTemplate()
        {
            var borderFactory = new FrameworkElementFactory(typeof(Border));

            borderFactory.Name = "buttonBorder";

            borderFactory.SetValue(
                Border.CornerRadiusProperty,
                new CornerRadius(6));

            borderFactory.SetBinding(
                Border.BackgroundProperty,
                new Binding(nameof(Control.Background))
                {
                    RelativeSource = RelativeSource.TemplatedParent
                });

            borderFactory.SetBinding(
                Border.BorderBrushProperty,
                new Binding(nameof(Control.BorderBrush))
                {
                    RelativeSource = RelativeSource.TemplatedParent
                });

            var contentFactory =
                new FrameworkElementFactory(typeof(ContentPresenter));

            contentFactory.SetValue(
                FrameworkElement.HorizontalAlignmentProperty,
                HorizontalAlignment.Center);

            contentFactory.SetValue(
                FrameworkElement.VerticalAlignmentProperty,
                VerticalAlignment.Center);

            borderFactory.AppendChild(contentFactory);

            var template = new ControlTemplate(typeof(Button))
            {
                VisualTree = borderFactory
            };

            var hoverTrigger = new Trigger
            {
                Property = UIElement.IsMouseOverProperty,
                Value = true
            };

            hoverTrigger.Setters.Add(
                new Setter(
                    Control.BackgroundProperty,
                    ButtonHoverBackground,
                    "buttonBorder"));

            var pressedTrigger = new Trigger
            {
                Property = Button.IsPressedProperty,
                Value = true
            };

            pressedTrigger.Setters.Add(
                new Setter(
                    Control.BackgroundProperty,
                    ButtonPressedBackground,
                    "buttonBorder"));

            template.Triggers.Add(hoverTrigger);
            template.Triggers.Add(pressedTrigger);

            return template;
        }

        private static void Button_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;

            if (sender is Button button)
            {
                button.Focus();
            }
        }

        private static void OpenUrl_Click(object sender, RoutedEventArgs e)
        {
            // Verhindert die weitere Verarbeitung des Click-Events.
            e.Handled = true;

            if (sender is not Button button)
                return;

            if (button.Tag is not string url ||
                string.IsNullOrWhiteSpace(url))
                return;

            url = url.Trim();

            if (!Uri.TryCreate(
                    url,
                    UriKind.Absolute,
                    out Uri uri))
                return;

            if (uri.Scheme != Uri.UriSchemeHttp &&
                uri.Scheme != Uri.UriSchemeHttps)
                return;

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = uri.AbsoluteUri,
                    UseShellExecute = true
                });
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // Browser konnte nicht gestartet werden.
            }
            catch (InvalidOperationException)
            {
                // Prozess konnte nicht gestartet werden.
            }
        }
    }
}
