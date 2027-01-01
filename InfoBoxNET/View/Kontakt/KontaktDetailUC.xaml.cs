namespace InfoBoxNET.View.Kontakt
{
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.Data;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Media;

    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für KontaktDetailUC.xaml
    /// </summary>
    public partial class KontaktDetailUC : UserControlBase
    {
        public KontaktDetailUC(Kontakte rowView, DataRowAction rowAction = DataRowAction.Change)
        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);

            this.CurrentRow = rowView;
            this.RowAction = rowAction;

            this.DataContext = this;
        }

        #region Properties

        public Dictionary<string,string> AnredeSource
        {
            get => base.GetValue<Dictionary<string,string>>();
            set => base.SetValue(value);
        }

        public string SelectedAnrede
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public IEnumerable<KontaktTyp> KontaktTypSource
        {
            get => base.GetValue<IEnumerable<KontaktTyp>>();
            set => base.SetValue(value);
        }

        public int SelectedKontaktTyp
        {
            get => base.GetValue<int>();
            set => base.SetValue(value);
        }


        public IEnumerable<string> SchlagworteSource
        {
            get => base.GetValue<IEnumerable<string>>();
            set => base.SetValue(value);
        }


        public byte[] Photo
        {
            get => base.GetValue<byte[]>();
            set => base.SetValue(value);
        }

        public DrawingImage DrawingSymbol
        {
            get => base.GetValue<DrawingImage>();
            set => base.SetValue(value);
        }

        public Kontakte CurrentRow
        {
            get => base.GetValue<Kontakte>();
            set => base.SetValue(value);
        }

        public List<Attachment> Attachments { get; set; }

        public ID Id { get; set; }
        public DataRowAction RowAction { get; set; }

        public ObservableCollection<SplitButtonItem> AddButtonInventar { get; } = new();
        public ObservableCollection<SplitButtonItem> AddButtonPayment { get; } = new();

        private MessageBase Message { get; } = new MessageBase();


        #endregion Properties

        #region Windows Events

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            if ((bool)(DesignerProperties.IsInDesignModeProperty.GetMetadata(typeof(DependencyObject)).DefaultValue) == false)
            {
                this.AnredeSource = new Dictionary<string, string>
                {
                    { "Herr", "Herr" },
                    { "Frau", "Frau" },
                    { "Firma", "Firma" }
                };
            }
        }
        #endregion Windows Events

    }
}
