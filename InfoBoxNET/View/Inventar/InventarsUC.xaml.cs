//-----------------------------------------------------------------------
// <copyright file="InventarsUC.cs" company="Lifeprojects.de">
//     Class: InventarsUC
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>GERHARD-G6\gerha - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>29.11.2026</date>
//
// <summary>
// Übersicht Dialog für Inventarverwaltung. Zeigt die Inventarverwaltung an und ermöglicht die Navigation zurück zum Hauptmenü.
// </summary>
//-----------------------------------------------------------------------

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
    /// Interaktionslogik für InventarsUC.xaml
    /// </summary>
    public partial class InventarsUC : UserControlBase
    {
        public InventarsUC(ChangeViewEventArgs args) : base(typeof(InventarsUC))

        {
            this.InitializeComponent();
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
            if (commandParam != null && commandParam is CommandButtons button)
            {
                if (button == CommandButtons.GoBack)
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
        }

        private async void OnAddEntry(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.AddEntry)
            {
                this.IsLoadingDetail = Visibility.Collapsed;

                AdvancedTabItem inventarTab = new AdvancedTabItem()
                {
                    Header = $"Eintrag [Neu]",
                    HeaderImage = CreateDrawingImageFromString(),
                };

                inventarTab.Name = CommandButtons.InventarOverview.ToString();
                bool isTabFound = InventarsTabControl.Items.OfType<AdvancedTabItem>().Any(tab => tab.Header?.ToString() == inventarTab.Header.ToString());
                if (isTabFound == false)
                {
                    Inventars newInventar = new Inventars()
                    {
                        Id = ID.NewID().ToGuid(),
                        Title = string.Empty,
                        KaufBetrag = 0,
                        GekauftAm = DateTime.Now,
                        InventarTyp = 0,
                        VerkauftTyp = 0,
                        Schlagworte = string.Empty,
                        Description = string.Empty,
                        InventarInfo = string.Empty,

                    };

                    inventarTab.Content = new InventarDetailUC(newInventar, DataRowAction.Add);

                    this.InventarsTabControl.Items.Add(inventarTab);

                    if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                    {
                        await App.EventAgg.PublishAsync(new StatusEvent($"Bereit"));
                    }
                }

                this.InventarsTabControl.SelectedItem = inventarTab;
            }
        }

        private async void OnDeleteEntry(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.DeleteEntry)
            {
                string titel = this.CurrentSelectedItem["Title"].ToString();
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
                        int countDelete = ds.Connection.RecordSet<int>("SELECT COUNT(*) FROM TAB_Inventar WHERE Id=@key_Id", parameterCollection).Get().Result;
                        if (countDelete == 1)
                        {
                            int rowsAffected = ds.DeleteRows(this.CurrentSelectedItem.ToModel<Inventars>(),$"[Id] = '{this.CurrentSelectedItem["Id"]}'");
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
            if (commandParam is CommandButtons button && button == CommandButtons.ExportInventar)
            {
                if (this.RowCount == 0)
                {
                    this.Message.Hinweis("Excel Export", "Keine Daten zum exportieren vorhanden.");
                    return;
                }

                var dialog = new SaveFileDialog
                {
                    Title = "Inventar exportieren",
                    Filter = "Excel-Datei (*.xlsx)|*.xlsx",
                    DefaultExt = ".xlsx",
                    AddExtension = true,
                    FileName = $"Inventar_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.IsLoadingOverlay = true;

                    // 2. Warten, bis der Dispatcher das UI-Layout und die Container im Hintergrund gerendert hat
                    await Dispatcher.InvokeAsync(() =>
                    {

                        IEnumerable<Inventars> exportInventars = this.DialogDataView.ToModels<Inventars>().ToList();

                        ExcelExportService.Export<Inventars>(exportInventars, dialog.FileName);

                    }, System.Windows.Threading.DispatcherPriority.Background);

                    this.IsLoadingOverlay = false;
                }
            }
        }

        private async void OnPrint(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.PrintInventarDocument)
            {
                if (this.RowCount == 0)
                {
                    this.Message.Hinweis("Drucken", "Keine Daten zum drucken vorhanden.");
                    return;
                }

                ChangeViewEventArgs args = new();
                args.MenuButton = CommandButtons.PrintDocument;
                args.FromPage = this.CurrentCtorArgs.MenuButton;
                args.DataSource = this.DialogDataView;
                args.Tag = nameof(Inventars);
                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnImportExport(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.ImportExportInventar)
            {
                ChangeViewEventArgs args = new();
                args.MenuButton = CommandButtons.ImportExportInventar;
                args.FromPage = this.CurrentCtorArgs.MenuButton;
                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }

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
            if (commandParam != null && commandParam is DataRowView inventar)
            {
                this.IsLoadingDetail = Visibility.Collapsed;

                AdvancedTabItem inventarTab = new AdvancedTabItem()
                {
                    Header = $"Eintrag [{inventar["Title"]}]",
                    HeaderImage = CreateDrawingImageFromString(),
                };

                inventarTab.Name = CommandButtons.InventarOverview.ToString();
                bool isTabFound = InventarsTabControl.Items.OfType<AdvancedTabItem>().Any(tab => tab.Header?.ToString() == inventarTab.Header.ToString());
                if (isTabFound == false)
                {
                    Inventars inv = this.CurrentSelectedItem.ToModel<Inventars>();
                    inventarTab.Content = new InventarDetailUC(inv, DataRowAction.Change);
                    this.InventarsTabControl.Items.Add(inventarTab);

                    if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                    {
                        await App.EventAgg.PublishAsync(new StatusEvent($"Bereit"));
                    }
                }

                this.InventarsTabControl.SelectedItem = inventarTab;
            }
        }

        private void OnSelectionTabChanged(object commandParam)
        {
            if (commandParam is SelectionChangedEventArgs tabControl)
            {
                AdvancedTabControl tab = (AdvancedTabControl)tabControl.Source;
                AdvancedTabItem selectedTab = tab.SelectedItem as AdvancedTabItem;
                if (selectedTab != null && selectedTab.Tag is Inventars rowView)
                {
                    Inventars inv = this.CurrentSelectedItem.ToModel<Inventars>();
                    selectedTab.Content = new InventarDetailUC(inv, DataRowAction.Change);
                }
            }
        }

        private async void OnCloseTab(object commandParam)
        {
            if (commandParam is AdvancedTabItem tabItem)
            {
                if (tabItem.Name != "")
                {
                    Inventars inventarOriginal = this.CurrentSelectedItem.ToModel<Inventars>();
                    Inventars rowView = ((InventarDetailUC)tabItem.Content).CurrentRow;
                    DataRowAction rowAction = ((InventarDetailUC)tabItem.Content).RowAction;

                    string errorMessage = string.Empty;
                    if (this.ModelValidationInventar(rowView, out errorMessage) == false)
                    {
                        MessageBoxResult validResult = this.Message.CheckValidation("Eingabefehler", errorMessage);
                        if (validResult == MessageBoxResult.Cancel)
                        {
                            this.InventarsTabControl.Items.Remove(tabItem);
                        }

                        return;
                    }

                    if (rowAction == DataRowAction.Change)
                    {
                        IEnumerable<PropertyDifference> areEqual = PropertyComparer.Compare(rowView, inventarOriginal);
                        if (areEqual.Any() == true)
                        {
                            IEnumerable<Attachment> attachments = ((InventarDetailUC)tabItem.Content).Attachments;
                            string titel = rowView.Title;
                            MessageBoxResult result = this.Message.CancelQuestion("Änderungen speichern", $"Die Änderungen am Eintrag [{titel}] wurden noch nicht gespeichert. Wollen Sie die Änderungen speichern oder verwerfen. Der Tab wird danach geschlossen.");
                            if (result == MessageBoxResult.Yes)
                            {
                                /* Änderungen speichern */
                                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                                {
                                    if (ds.UpdateRow<Inventars>(rowView) == true)
                                    {
                                        /* Eventuell vorhandene Bilder speichern */
                                        foreach (Attachment item in attachments)
                                        {
                                            if (item.RowAction == "Add")
                                            {
                                                ds.InsertRow<Attachment>(item);
                                            }
                                        }

                                        if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                                        {
                                            await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' aktualisiert. Bereit: {this.RowCount} Einträge"));
                                        }
                                    }
                                }
                            }
                            else if (result == MessageBoxResult.Cancel)
                            {
                                this.InventarsTabControl.Items.Remove(tabItem);
                            }
                        }
                        else
                        {
                            IEnumerable<Attachment> attachments = ((InventarDetailUC)tabItem.Content).Attachments;
                            if (attachments.Any() == true && (attachments.Any(a => a.RowAction == "Add") || attachments.Any(a => a.RowAction == "Update")))
                            {
                                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                                {
                                    foreach (Attachment item in attachments)
                                    {
                                        if (item.RowAction == "Add")
                                        {
                                            ds.InsertRow<Attachment>(item);
                                        }
                                    }
                                }
                            }
                        }

                        this.InventarsTabControl.Items.Remove(tabItem);
                    }
                    else if (rowAction == DataRowAction.Add)
                    {
                        string titel = rowView.Title;
                        MessageBoxResult result = this.Message.CancelQuestion("Neuer Eintrag speichern", $"Soll der neue Eintrag [{titel}] gespeichert werden. Der Tab wird danach geschlossen.");
                        if (result == MessageBoxResult.Yes)
                        {
                            IEnumerable<Attachment> attachments = ((InventarDetailUC)tabItem.Content).Attachments;

                            ID rowId = rowView.Id;
                            /* Neuer Eintrag speichern */
                            using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                            {
                                if (ds.InsertRow<Inventars>(rowView) == true)
                                {
                                    if (attachments.Any() == true && (attachments.Any(a => a.RowAction == "Add") || attachments.Any(a => a.RowAction == "Update")))
                                    {
                                        foreach (Attachment item in attachments)
                                        {
                                            if (item.RowAction == "Add")
                                            {
                                                ds.InsertRow<Attachment>(item);
                                            }
                                        }
                                    }

                                    this.RowPosition = -99;
                                }

                                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                                {
                                    await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' neu erstellt. Bereit: {this.RowCount} Einträge"));
                                }
                            }

                            this.InventarsTabControl.Items.Remove(tabItem);
                        }
                        else if (result == MessageBoxResult.Cancel)
                        {
                            this.InventarsTabControl.Items.Remove(tabItem);
                        }
                    }

                    this.InventarsTabControl.Items.Remove(tabItem);
                    this.LoadDataHandler(true, this.RowPosition);
                    this.IsLoadingDetail = Visibility.Visible;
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

                        string sql = "SELECT * FROM [VW_Inventar]";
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

                this.RowCount = this.DialogDataView?.Cast<DataRowView>().Count() ?? 0;

                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                {
                    await App.EventAgg.PublishAsync(new StatusEvent($"Bereit: {this.RowCount} Einträge; {t.TotalMilliseconds:N1} ms"));
                }

                this.IsLoadingDetail = Visibility.Visible;
            }
            catch (Exception ex)
            {
                string errorText = $"Error in {nameof(this.OnLoaded)}: {ex.Message}";
                throw;
            }
        }

        private bool ModelValidationInventar(Inventars rowView, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrEmpty(rowView.Title) == true)
            {
                errorMessage = "Titel darf nicht leer sein.";
                return false;
            }

            if (rowView.KaufBetrag == 0)
            {
                errorMessage = "Kaufbetrag darf nicht leer sein.";
                return false;
            }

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

                                <!--  Hintere Box links  -->
                                <GeometryDrawing Brush=""#FFFFFFFF"" Geometry=""M3,5 L9,2 L15,5 L9,8 Z"">
                                    <GeometryDrawing.Pen>
                                        <Pen
                                            Brush=""#FF606060""
                                            LineJoin=""Round""
                                            Thickness=""1.3"" />
                                    </GeometryDrawing.Pen>
                                </GeometryDrawing>

                                <GeometryDrawing Brush=""#FFE3E3E3"" Geometry=""M3,5 L9,8 V14 L3,11 Z"">
                                    <GeometryDrawing.Pen>
                                        <Pen
                                            Brush=""#FF606060""
                                            LineJoin=""Round""
                                            Thickness=""1.3"" />
                                    </GeometryDrawing.Pen>
                                </GeometryDrawing>

                                <GeometryDrawing Brush=""#FFF5F5F5"" Geometry=""M9,8 L15,5 V11 L9,14 Z"">
                                    <GeometryDrawing.Pen>
                                        <Pen
                                            Brush=""#FF606060""
                                            LineJoin=""Round""
                                            Thickness=""1.3"" />
                                    </GeometryDrawing.Pen>
                                </GeometryDrawing>

                                <!--  Vordere Box  -->
                                <GeometryDrawing Brush=""#FFFFFFFF"" Geometry=""M9,11 L15,8 L21,11 L15,14 Z"">
                                    <GeometryDrawing.Pen>
                                        <Pen
                                            Brush=""#FF606060""
                                            LineJoin=""Round""
                                            Thickness=""1.3"" />
                                    </GeometryDrawing.Pen>
                                </GeometryDrawing>

                                <GeometryDrawing Brush=""#FFE3E3E3"" Geometry=""M9,11 L15,14 V21 L9,18 Z"">
                                    <GeometryDrawing.Pen>
                                        <Pen
                                            Brush=""#FF606060""
                                            LineJoin=""Round""
                                            Thickness=""1.3"" />
                                    </GeometryDrawing.Pen>
                                </GeometryDrawing>

                                <GeometryDrawing Brush=""#FFF5F5F5"" Geometry=""M15,14 L21,11 V18 L15,21 Z"">
                                    <GeometryDrawing.Pen>
                                        <Pen
                                            Brush=""#FF606060""
                                            LineJoin=""Round""
                                            Thickness=""1.3"" />
                                    </GeometryDrawing.Pen>
                                </GeometryDrawing>

                                <!--  Blaue Bestandsmarkierung  -->
                                <GeometryDrawing Brush=""#FF1976D2"" Geometry=""M12,15 H14 V17 H12 Z"" />

                            </DrawingGroup>
                        </DrawingImage.Drawing>
                    </DrawingImage>";

            return iconText;
        }
    }
}
