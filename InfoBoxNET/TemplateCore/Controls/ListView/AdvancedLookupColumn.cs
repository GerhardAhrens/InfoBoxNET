
/*
 * AdvancedLookupColumn.cs

    <UI:AdvancedLookupColumn
        Header="Kategorie"
        Width="180"
        SelectedValueBinding="{Binding CategoryId}"
        DataSource="{Binding DataContext.Categories,
                             RelativeSource={RelativeSource AncestorType=ListView}}"
        SelectedValuePath="Id"
        DisplayMemberPath="Name" /> 
*/

namespace System.Windows.Controls
{
    using System;
    using System.Collections;
    using System.Globalization;
    using System.Windows.Data;
    using System.Windows.Media;

    public class AdvancedLookupColumn : GridViewColumn
    {
        private BindingBase _selectedValueBinding;
        private IEnumerable _dataSource;

        public BindingBase SelectedValueBinding
        {
            get => this._selectedValueBinding;
            set
            {
                this._selectedValueBinding = value;
                this.CreateCellTemplate();
            }
        }

        public IEnumerable DataSource
        {
            get => this._dataSource;
            set
            {
                this._dataSource = value;
                this.CreateCellTemplate();
            }
        }

        public string DisplayMemberPath { get; set; } = string.Empty;

        public string SelectedValuePath { get; set; } = string.Empty;

        public Brush LinkForeground { get; set; } = new SolidColorBrush(Color.FromRgb(0x30, 0x78, 0xD4));

        public double FontSize { get; set; } = 13;

        private void CreateCellTemplate()
        {
            if (this._selectedValueBinding == null)
            {
                return;
            }

            var textFactory = new FrameworkElementFactory(typeof(TextBlock));

            textFactory.SetBinding(TextBlock.TextProperty,
                new Binding
                {
                    Path = new PropertyPath("."),
                    Converter = new LookupValueConverter
                    {
                        DataSource = this._dataSource,
                        DisplayMemberPath = this.DisplayMemberPath,
                        SelectedValuePath = this.SelectedValuePath
                    },
                    ConverterParameter = this._selectedValueBinding
                });

            textFactory.SetValue(TextBlock.ForegroundProperty, LinkForeground);
            textFactory.SetValue(TextBlock.FontSizeProperty, FontSize);
            textFactory.SetValue(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis);
            textFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            textFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(2, 0, 4, 0));

            CellTemplate = new DataTemplate
            {
                VisualTree = textFactory
            };
        }
    }

    internal sealed class LookupValueConverter : IValueConverter
    {
        public IEnumerable DataSource { get; set; }

        public string DisplayMemberPath { get; set; } = string.Empty;

        public string SelectedValuePath { get; set; } = string.Empty;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || DataSource == null)
            {
                return string.Empty;
            }

            foreach (object item in DataSource)
            {
                if (item == null)
                {
                    continue;
                }

                object lookupValue = GetPropertyValue(item, SelectedValuePath);

                if (Equals(lookupValue, value))
                {
                    object displayValue = GetPropertyValue(item, DisplayMemberPath);

                    return displayValue?.ToString() ?? string.Empty;
                }
            }

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }

        private static object GetPropertyValue(object item, string propertyPath)
        {
            if (string.IsNullOrWhiteSpace(propertyPath))
            {
                return null;
            }

            object current = item;

            foreach (string propertyName in propertyPath.Split('.'))
            {
                if (current == null)
                {
                    return null;
                }

                var property = current.GetType().GetProperty(propertyName);

                if (property == null)
                {
                    return null;
                }

                current = property.GetValue(current);
            }

            return current;
        }
    }
}
