namespace InfoBoxNET.View
{
    using System.Data;
    using System.Windows;
    using System.Windows.Controls;

    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für InventarDetailUC.xaml
    /// </summary>
    public partial class InventarDetailUC : UserControlBase
    {
        public InventarDetailUC(DataRowView rowView, DataRowAction rowAction = DataRowAction.Change)
        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);

            this.CurrentRow = rowView;
            this.RowAction = rowAction;
            this.Background = System.Windows.Media.Brushes.LightBlue;

            this.DataContext = this;
        }

        #region Properties
        public DataRowView CurrentRow
        {
            get => base.GetValue<DataRowView>();
            set => base.SetValue(value);
        }

        public ID Id { get; set; }
        public DataRowAction RowAction { get; set; }
        #endregion Properties

        #region Windows Events
        private async void OnLoaded(object sender, RoutedEventArgs e)
        {

        }
        #endregion Windows Events
    }
}
