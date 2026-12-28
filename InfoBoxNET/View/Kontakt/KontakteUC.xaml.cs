namespace InfoBoxNET.View
{
    using System.ComponentModel;
    using System.Data;
    using System.Data.SQLite;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Data;
    using System.Windows.Input;
    using System.Windows.Markup;
    using System.Windows.Media;

    using InfoBoxNET.Core;
    using InfoBoxNET.Data;
    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für KontakteUC.xaml
    /// </summary>
    public partial class KontakteUC : UserControlBase
    {
        public KontakteUC(ChangeViewEventArgs args) : base(typeof(KontakteUC))
        {
            InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);

            this.GoBackCommand = new CommandBase(commandParam => this.OnGoBack(commandParam), () => true);
            this.AddEntryCommand = new CommandBase(commandParam => this.OnAddEntry(commandParam), () => true);
            this.DeleteEntryCommand = new CommandBase(commandParam => this.OnDeleteEntry(commandParam), () => true);
            this.ExportCommand = new CommandBase(commandParam => this.OnExportExcel(commandParam), () => true);
            this.PrintCommand = new CommandBase(commandParam => this.OnPrint(commandParam), () => true);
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
        public CommandBase ExportCommand { get; private set; }
        public CommandBase PrintCommand { get; private set; }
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
                string titel = $"{this.CurrentSelectedItem["Vorname"]} {this.CurrentSelectedItem["Nachname1"]}";
                MessageBoxResult result = Message.Question("Eintrag löschen", $"Wollen Sie den Eintrag '{titel}' löschen?");
                if (result == MessageBoxResult.Yes)
                {
                    // Implement the deletion logic here
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        Dictionary<string, object> parameterCollection = new();
                        parameterCollection.Add("@key_Id", this.CurrentSelectedItem["Id"].ToString().ToUpper());
                        int countDelete = ds.Connection.RecordSet<int>("SELECT COUNT(*) FROM TAB_Kontakte WHERE Id=@key_Id", parameterCollection).Get().Result;
                        if (countDelete == 1)
                        {
                            int rowsAffected = ds.DeleteRows(this.CurrentSelectedItem.ToModel<Kontakte>(), $"[Id] = '{this.CurrentSelectedItem["Id"]}'");
                            if (rowsAffected > 0)
                            {
                                this.LoadDataHandler();

                                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                                {
                                    await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' gelöscht. Bereit: {this.RowCount} Einträge"));
                                }
                            }
                        }
                    }
                }
            }
        }

        private async void OnExportExcel(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.ExportKontakt)
            {
                var dialog = new SaveFileDialog
                {
                    Title = "Kontake exportieren",
                    Filter = "Excel-Datei (*.xlsx)|*.xlsx",
                    DefaultExt = ".xlsx",
                    AddExtension = true,
                    FileName = $"Kontakt_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.IsLoadingOverlay = true;

                    // 2. Warten, bis der Dispatcher das UI-Layout und die Container im Hintergrund gerendert hat
                    await Dispatcher.InvokeAsync(() =>
                    {

                        IEnumerable<Kontakte> export = this.DialogDataView.ToModels<Kontakte>().ToList();

                        ExcelExportService.Export<Kontakte>(export, dialog.FileName);

                    }, System.Windows.Threading.DispatcherPriority.Background);

                    this.IsLoadingOverlay = false;
                }
            }
        }

        private async void OnPrint(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.PrintKontaktDocument)
            {
                ChangeViewEventArgs args = new();
                args.MenuButton = CommandButtons.PrintDocument;
                args.FromPage = this.CurrentCtorArgs.MenuButton;
                args.DataSource = this.DialogDataView;
                args.Tag = nameof(Kontakte);
                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }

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
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        string sql = "SELECT * FROM [VW_Kontakte]";
                        DataTable dataSource = ds.Connection.RecordSet<DataTable>(sql).Get().Result;
                        if (dataSource != null)
                        {
                            this.DialogDataView = CollectionViewSource.GetDefaultView(dataSource);
                        }
                    }
                });

                if (pos > 0)
                {
                    // 2. Warten, bis der Dispatcher das UI-Layout und die Container im Hintergrund gerendert hat
                    await Dispatcher.InvokeAsync(() =>
                    {
                        this.lvwMain.SelectedIndex = pos;

                        var firstItem = this.lvwMain.ItemContainerGenerator.ContainerFromIndex(pos) as ListViewItem;
                        if (firstItem != null)
                        {
                            firstItem.Focus();
                            Keyboard.Focus(firstItem);
                        }
                    }, System.Windows.Threading.DispatcherPriority.Background);
                }
                else
                {
                    // 2. Warten, bis der Dispatcher das UI-Layout und die Container im Hintergrund gerendert hat
                    await Dispatcher.InvokeAsync(() =>
                    {
                        this.lvwMain.SelectedIndex = 0;

                        var firstItem = this.lvwMain.ItemContainerGenerator.ContainerFromIndex(0) as ListViewItem;
                        if (firstItem != null)
                        {
                            firstItem.Focus();
                            Keyboard.Focus(firstItem);
                        }
                    }, System.Windows.Threading.DispatcherPriority.Background);
                }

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

                                <!--  Linke Person: Kopf  -->
                                <GeometryDrawing Brush=""#FFBDBDBD"" Geometry=""M6.5,4.5 A2.5,2.5 0 1 1 6.499,4.5 Z"" />

                                <!--  Linke Person: Körper  -->
                                <GeometryDrawing Brush=""#FFBDBDBD"" Geometry=""M2,15 C2,11.8 3.8,10 6.5,10 C9.2,10 11,11.8 11,15 V17 H2 Z"" />

                                <!--  Rechte Person: Kopf  -->
                                <GeometryDrawing Brush=""#FFBDBDBD"" Geometry=""M17.5,4.5 A2.5,2.5 0 1 1 17.499,4.5 Z"" />

                                <!--  Rechte Person: Körper  -->
                                <GeometryDrawing Brush=""#FFBDBDBD"" Geometry=""M13,15 C13,11.8 14.8,10 17.5,10 C20.2,10 22,11.8 22,15 V17 H13 Z"" />

                                <!--  Zentrale Person: Kopf  -->
                                <GeometryDrawing Brush=""#FF1976D2"" Geometry=""M12,3 A3,3 0 1 1 11.999,3 Z"" />

                                <!--  Zentrale Person: Körper  -->
                                <GeometryDrawing Brush=""#FF1976D2"" Geometry=""M7.5,18 C7.5,13.8 9.2,12 12,12 C14.8,12 16.5,13.8 16.5,18 V21 H7.5 Z"">
                                    <GeometryDrawing.Pen>
                                        <Pen
                                            Brush=""#FF606060""
                                            LineJoin=""Round""
                                            Thickness=""0.8"" />
                                    </GeometryDrawing.Pen>
                                </GeometryDrawing>

                                <!--  Kontaktliste / Übersichtslinien  -->
                                <GeometryDrawing Brush=""#FFFFFFFF"" Geometry=""M9.5,17 H14.5 V18 H9.5 Z M10,19 H14 V19.5 H10 Z"" />

                                </DrawingGroup>
                            </DrawingImage.Drawing>
                    </DrawingImage>";

            return iconText;
        }
    }
}

