namespace System.Windows.Controls
{
    using System.Collections;
    using System.Windows;

    /// <summary>
    /// Interaktionslogik für ActionButtonPanel.xaml
    /// </summary>
    public partial class ActionButtonPanel : UserControl
    {
        public ActionButtonPanel()
        {
            this.InitializeComponent();
        }

        public static readonly DependencyProperty ItemsProperty =
            DependencyProperty.Register(
                nameof(Items),
                typeof(IEnumerable),
                typeof(ActionButtonPanel),
                new PropertyMetadata(null));

        public IEnumerable Items
        {
            get => (IEnumerable)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }
    }
}
