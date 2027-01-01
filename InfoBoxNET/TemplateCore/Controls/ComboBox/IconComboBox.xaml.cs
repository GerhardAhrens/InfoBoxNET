namespace System.Windows.Controls
{
    using System.Collections;
    using System.Windows.Input;
    using System.Windows.Media;

    /// <summary>
    /// Interaktionslogik für IconComboBox.xaml
    /// </summary>
    public partial class IconComboBox : UserControl
    {
        public IconComboBox()
        {
            this.InitializeComponent();
            this.UpdateWaterTextVisibility();
        }

        #region Icon

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(
                nameof(Icon),
                typeof(DrawingImage),
                typeof(IconComboBox),
                new FrameworkPropertyMetadata(null));

        public DrawingImage Icon
        {
            get => (DrawingImage)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        #endregion

        #region IconBackground

        public static readonly DependencyProperty IconBackgroundProperty =
            DependencyProperty.Register(
                nameof(IconBackground),
                typeof(Brush),
                typeof(IconComboBox),
                new FrameworkPropertyMetadata(Brushes.LightBlue));

        public Brush IconBackground
        {
            get => (Brush)GetValue(IconBackgroundProperty);
            set => SetValue(IconBackgroundProperty, value);
        }

        #endregion

        #region WaterText

        public static readonly DependencyProperty WaterTextProperty =
            DependencyProperty.Register(
                nameof(WaterText),
                typeof(string),
                typeof(IconComboBox),
                new PropertyMetadata("Bitte auswählen ..."));

        public string WaterText
        {
            get => (string)GetValue(WaterTextProperty);
            set => SetValue(WaterTextProperty, value);
        }

        #endregion

        #region ItemsSource

        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(
                nameof(ItemsSource),
                typeof(IEnumerable),
                typeof(IconComboBox),
                new FrameworkPropertyMetadata(null, OnWaterTextStateChanged));
        
        public IEnumerable ItemsSource
        {
            get => (IEnumerable)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        #endregion

        #region SelectedItem

        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.Register(
                nameof(SelectedItem),
                typeof(object),
                typeof(IconComboBox),
                new FrameworkPropertyMetadata( null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnWaterTextStateChanged));
        public object SelectedItem
        {
            get => GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }

        #endregion

        #region SelectedIndex

        public static readonly DependencyProperty SelectedIndexProperty =
            DependencyProperty.Register(
                nameof(SelectedIndex),
                typeof(int),
                typeof(IconComboBox),
                new FrameworkPropertyMetadata(
                    -1,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public int SelectedIndex
        {
            get => (int)GetValue(SelectedIndexProperty);
            set => SetValue(SelectedIndexProperty, value);
        }

        #endregion

        #region SelectedValue

        public static readonly DependencyProperty SelectedValueProperty =
            DependencyProperty.Register(
                nameof(SelectedValue),
                typeof(object),
                typeof(IconComboBox),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public object SelectedValue
        {
            get => GetValue(SelectedValueProperty);
            set => SetValue(SelectedValueProperty, value);
        }

        #endregion

        #region SelectedValuePath

        public static readonly DependencyProperty SelectedValuePathProperty =
            DependencyProperty.Register(
                nameof(SelectedValuePath),
                typeof(string),
                typeof(IconComboBox),
                new PropertyMetadata(string.Empty));

        public string SelectedValuePath
        {
            get => (string)GetValue(SelectedValuePathProperty);
            set => SetValue(SelectedValuePathProperty, value);
        }

        #endregion

        #region DisplayMemberPath

        public static readonly DependencyProperty DisplayMemberPathProperty =
            DependencyProperty.Register(
                nameof(DisplayMemberPath),
                typeof(string),
                typeof(IconComboBox),
                new PropertyMetadata(string.Empty));

        public string DisplayMemberPath
        {
            get => (string)GetValue(DisplayMemberPathProperty);
            set => SetValue(DisplayMemberPathProperty, value);
        }

        #endregion

        #region IsEditable

        public static readonly DependencyProperty IsEditableProperty =
            DependencyProperty.Register(
                nameof(IsEditable),
                typeof(bool),
                typeof(IconComboBox),
                new FrameworkPropertyMetadata(false, OnWaterTextStateChanged));
        public bool IsEditable
        {
            get => (bool)GetValue(IsEditableProperty);
            set => SetValue(IsEditableProperty, value);
        }

        #endregion

        #region IsDropDownOpen

        public static readonly DependencyProperty IsDropDownOpenProperty =
            DependencyProperty.Register(
                nameof(IsDropDownOpen),
                typeof(bool),
                typeof(IconComboBox),
                new FrameworkPropertyMetadata(
                    false,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public bool IsDropDownOpen
        {
            get => (bool)GetValue(IsDropDownOpenProperty);
            set => SetValue(IsDropDownOpenProperty, value);
        }

        #endregion

        #region Text

        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(
                nameof(Text),
                typeof(string),
                typeof(IconComboBox),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnWaterTextStateChanged));
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }
        #endregion

        #region SelectedItemChangedCommand

        public static readonly DependencyProperty SelectedItemChangedCommandProperty =
            DependencyProperty.Register(
                nameof(SelectedItemChangedCommand),
                typeof(ICommand),
                typeof(IconComboBox),
                new PropertyMetadata(null));

        public ICommand SelectedItemChangedCommand
        {
            get => (ICommand)GetValue(SelectedItemChangedCommandProperty);
            set => SetValue(SelectedItemChangedCommandProperty, value);
        }

        #endregion

        #region SelectionChanged

        private void PART_ComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            var command = SelectedItemChangedCommand;
            var parameter = comboBox.SelectedItem;

            if (command?.CanExecute(parameter) == true)
            {
                command.Execute(parameter);
            }
        }
        #endregion

        private static readonly DependencyPropertyKey WaterTextVisibilityPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(WaterTextVisibility),
                typeof(Visibility),
                typeof(IconComboBox),
                new PropertyMetadata(Visibility.Visible));

        public static readonly DependencyProperty WaterTextVisibilityProperty = WaterTextVisibilityPropertyKey.DependencyProperty;

        public Visibility WaterTextVisibility => (Visibility)GetValue(WaterTextVisibilityProperty);

        private static void OnWaterTextStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is IconComboBox control)
            {
                control.UpdateWaterTextVisibility();
            }
        }

        private void UpdateWaterTextVisibility()
        {
            bool showWaterText =
                ItemsSource is null ||
                (SelectedItem is null &&
                 (!IsEditable || string.IsNullOrEmpty(Text)));

            SetValue(
                WaterTextVisibilityPropertyKey,
                showWaterText
                    ? Visibility.Visible
                    : Visibility.Collapsed);
        }
    }
}
