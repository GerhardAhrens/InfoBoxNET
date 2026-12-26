namespace InfoBoxNET.View
{
    using System.ComponentModel;
    using System.Data;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Markup;
    using System.Windows.Media;

    using InfoBoxNET.Core;
    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für DokumenteUC.xaml
    /// </summary>
    public partial class DokumenteUC : UserControlBase
    {
        public DokumenteUC(ChangeViewEventArgs args) : base(typeof(DokumenteUC))
        {
            InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);

            this.GoBackCommand = new CommandBase(commandParam => this.OnGoBack(commandParam), () => true);
            this.AddEntryCommand = new CommandBase(commandParam => this.OnAddEntry(commandParam), () => true);
            this.DeleteEntryCommand = new CommandBase(commandParam => this.OnDeleteEntry(commandParam), () => true);
            this.ExportInventarCommand = new CommandBase(commandParam => this.OnExportExcel(commandParam), () => true);
            this.PrintInventarCommand = new CommandBase(commandParam => this.OnPrint(commandParam), () => true);
            this.ImpExportInventarCommand = new CommandBase(commandParam => this.OnImportExport(commandParam), () => true);
            this.DoubleClickEntryCommand = new CommandBase(commandParam => this.OnDoubleClickEntry(commandParam), () => true);
            this.SelectEntryCommand = new CommandBase(commandParam => this.OnSelectEntry(commandParam), () => true);
            this.SelectionTabChangedCommand = new CommandBase(commandParam => this.OnSelectionTabChanged(commandParam), () => true);
            this.CloseTabCommand = new CommandBase(commandParam => this.OnCloseTab(commandParam), () => true);

            this.CurrentCtorArgs = args;
            this.DataContext = this;
        }

        #region Properties
        public CommandBase GoBackCommand { get; private set; }
        public CommandBase AddEntryCommand { get; private set; }
        public CommandBase DeleteEntryCommand { get; private set; }
        public CommandBase ExportInventarCommand { get; private set; }
        public CommandBase PrintInventarCommand { get; private set; }
        public CommandBase ImpExportInventarCommand { get; private set; }
        public CommandBase DoubleClickEntryCommand { get; private set; }
        public CommandBase SelectEntryCommand { get; private set; }
        public CommandBase SelectionTabChangedCommand { get; private set; }
        public CommandBase CloseTabCommand { get; private set; }

        public ID Id
        {
            get => base.GetValue<ID>();
            set => base.SetValue(value);
        }

        public ICollectionView DialogDataView
        {
            get => base.GetValue<ICollectionView>();
            set => base.SetValue(value);
        }

        public DataRowView CurrentSelectedItem
        {
            get => base.GetValue<DataRowView>();
            set => base.SetValue(value);
        }

        public bool IsLoadingOverlay
        {
            get => base.GetValue<bool>();
            set => base.SetValue(value);
        }

        public Visibility IsLoadingDetail
        {
            get => base.GetValue<Visibility>();
            set => base.SetValue(value);
        }

        private int RowCount { get; set; }
        private int RowFilterCount { get; set; }
        private ChangeViewEventArgs CurrentCtorArgs { get; set; }
        private MessageBase Message { get; } = new MessageBase();
        #endregion Properties

        #region Windows Events

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            if ((bool)(DesignerProperties.IsInDesignModeProperty.GetMetadata(typeof(DependencyObject)).DefaultValue) == false)
            {
                this.IsLoadingOverlay = true;

                this.LoadDataHandler();

                this.IsLoadingOverlay = false;
            }
        }
        #endregion Windows Events

        #region Command Events
        private async void OnGoBack(object commandParam)
        {
            if (commandParam != null && commandParam is CommandButtons button && button == CommandButtons.GoBack)
            {
                ChangeViewEventArgs args = new();
                args.MenuButton = CommandButtons.Home;
                args.FromPage = this.CurrentCtorArgs.MenuButton;
                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnAddEntry(object commandParam)
        {
            if (commandParam != null && commandParam is CommandButtons button && button == CommandButtons.AddEntry)
            {

            }
        }

        private async void OnDeleteEntry(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.DeleteEntry)
            {

            }
        }

        private async void OnExportExcel(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.ExportKontakt)
            {

            }
        }

        private async void OnPrint(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.PrintKontaktDocument)
            {

            }
        }
        private async void OnImportExport(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.ImportExportKontakte)
            {

            }
        }

        private void OnSelectEntry(object commandParam)
        {
            if (commandParam is DataRowView inventar)
            {
                this.Id = inventar["Id"] as ID;
            }
        }

        private async void OnDoubleClickEntry(object commandParam)
        {
            if (commandParam != null && commandParam is DataRowView kontakte)
            {

            }
        }

        private void OnSelectionTabChanged(object commandParam)
        {
            if (commandParam is SelectionChangedEventArgs tabControl)
            {
                AdvancedTabControl tab = (AdvancedTabControl)tabControl.Source;
                AdvancedTabItem selectedTab = tab.SelectedItem as AdvancedTabItem;
                if (selectedTab != null && selectedTab.Tag is Kontakte rowView)
                {
                    Kontakte kontakte = this.CurrentSelectedItem.ToModel<Kontakte>();
                    //selectedTab.Content = new InventarDetailUC(kontakte, DataRowAction.Change);
                }
            }
        }

        private async void OnCloseTab(object commandParam)
        {
            if (commandParam is AdvancedTabItem tabItem)
            {
                if (tabItem.Name != "")
                {

                }
            }
        }
        #endregion Command Events

        private async void LoadDataHandler(bool reloadWithFilter = false, int pos = -1)
        {
            try
            {

                TimeSpan t = Performance.Measure(async () =>
                {
                    /* Daten Laden */

                });

                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                {
                    await App.EventAgg.PublishAsync(new StatusEvent($"Bereit; {t.TotalMilliseconds:N1} ms"));
                }

                this.IsLoadingDetail = Visibility.Visible;

            }
            catch (Exception ex)
            {
                string errorText = $"Error in {nameof(this.OnLoaded)}: {ex.Message}";
                throw;
            }
        }

        private bool ModelValidationKontakt(Inventars rowView, out string errorMessage)
        {
            errorMessage = string.Empty;

            return true;
        }

        private DrawingImage CreateDrawingImageFromString()
        {
            return (DrawingImage)XamlReader.Parse(GetIconText());
        }

        private string GetIconText()
        {
            string iconText = string.Empty;

            iconText = @"
                    <DrawingImage
                        xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                        <DrawingImage.Drawing>
                            <DrawingGroup>

                                <!--  Hinteres Dokument links  -->
                                <GeometryDrawing Brush=""#FFE8E8E8"" Geometry=""M3.5,4.5 H14 L17,7.5 V19.5 H3.5 Z"">
                                    <GeometryDrawing.Pen>
                                        <Pen
                                            Brush=""#FF707070""
                                            LineJoin=""Round""
                                            Thickness=""1.1"" />
                                    </GeometryDrawing.Pen>
                                </GeometryDrawing>

                                <!--  Hinteres Dokument rechts  -->
                                <GeometryDrawing Brush=""#FFE8E8E8"" Geometry=""M10,3.5 H17 L20,6.5 V18.5 H10 Z"">
                                    <GeometryDrawing.Pen>
                                        <Pen
                                            Brush=""#FF707070""
                                            LineJoin=""Round""
                                            Thickness=""1.1"" />
                                    </GeometryDrawing.Pen>
                                </GeometryDrawing>

                                <!--  Vorderes Dokument  -->
                                <GeometryDrawing Brush=""#FFFFFFFF"" Geometry=""M6.5,7 H17.5 L21,10.5 V21 H6.5 Z"">
                                    <GeometryDrawing.Pen>
                                        <Pen
                                            Brush=""#FF606060""
                                            LineJoin=""Round""
                                            Thickness=""1.2"" />
                                    </GeometryDrawing.Pen>
                                </GeometryDrawing>

                                <!--  Blaue Dokument-Kopfzeile  -->
                                <GeometryDrawing Brush=""#FF1976D2"" Geometry=""M7.1,7.6 H17.2 L20.4,10.8 H7.1 Z"" />

                                <!--  Textzeilen  -->
                                <GeometryDrawing Brush=""#FF909090"" Geometry=""M9,13 H18.5 V14 H9 Z"" />
                                <GeometryDrawing Brush=""#FF909090"" Geometry=""M9,15.5 H18.5 V16.5 H9 Z"" />
                                <GeometryDrawing Brush=""#FF909090"" Geometry=""M9,18 H16 V19 H9 Z"" />

                            </DrawingGroup>
                            </DrawingImage.Drawing>
                    </DrawingImage>";

            return iconText;
        }

    }
}

