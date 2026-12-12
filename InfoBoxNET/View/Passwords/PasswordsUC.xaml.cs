//-----------------------------------------------------------------------
// <copyright file="PasswordsUC.cs" company="Lifeprojects.de">
//     Class: PasswordsUC
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>GERHARD-G6\gerha - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>28.09.2026</date>
//
// <summary>
// Template für eine neues UserControl
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.View
{
    using System.Collections.ObjectModel;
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
    using InfoBoxNET.Core.Enums;
    using InfoBoxNET.Data;
    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für PasswordsUC.xaml
    /// </summary>
    public partial class PasswordsUC : UserControlBase
    {
        private Predicate<object> _gespeicherterFilter;

        public PasswordsUC(ChangeViewEventArgs args) : base(typeof(PasswordsUC))

        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);

            this.GoBackCommand = new CommandBase(commandParam => this.OnGoBack(commandParam), () => true);
            this.AddEntryCommand = new CommandBase(commandParam => this.OnAddEntry(commandParam), () => true);
            this.DeleteEntryCommand = new CommandBase(commandParam => this.OnDeleteEntry(commandParam), () => true);
            this.ExportPasswordsCommand = new CommandBase(commandParam => this.OnExportPasswords(commandParam), () => true);
            this.PrintPasswordsCommand = new CommandBase(commandParam => this.OnPrintPasswords(commandParam), () => true);
            this.ImpExportPasswordsCommand = new CommandBase(commandParam => this.OnImpExport(commandParam), () => true);
            this.DoubleClickEntryCommand = new CommandBase(commandParam => this.OnDoubleClickEntry(commandParam), () => true);
            this.SelectEntryCommand = new CommandBase(commandParam => this.OnSelectEntry(commandParam), () => true);
            this.FilterButtonCommand = new CommandBase(commandParam => this.OnFilterButtonClicked(commandParam), () => true);
            this.SelectionTabChangedCommand = new CommandBase(commandParam => this.OnSelectionTabChanged(commandParam), () => true);
            this.CloseTabCommand = new CommandBase(commandParam => this.OnCloseTab(commandParam), () => true);
            this.HistoryEntryCommand = new CommandBase(commandParam => this.OnHistoryEntry(commandParam), () => true);

            this.CurrentCtorArgs = args;

            this.DataContext = this;
        }


        #region Properties
        public CommandBase GoBackCommand { get; private set; }
        public CommandBase AddEntryCommand { get; private set; }
        public CommandBase DeleteEntryCommand { get; private set; }
        public CommandBase ExportPasswordsCommand { get; private set; }
        public CommandBase PrintPasswordsCommand { get; private set; }
        public CommandBase ImpExportPasswordsCommand { get; private set; }
        public CommandBase DoubleClickEntryCommand { get; private set; }
        public CommandBase SelectEntryCommand { get; private set; }
        public CommandBase FilterButtonCommand { get; private set; }
        public CommandBase SelectionTabChangedCommand { get; private set; }
        public CommandBase HistoryEntryCommand { get; private set; }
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

        public PasswordPin CurrentSelectedItem
        {
            get => base.GetValue<PasswordPin>();
            set => base.SetValue(value);
        }

        public string FilterDefaultSearch
        {
            get => base.GetValue<string>();
            set => base.SetValue(value, this.RefreschDataSource);
        }

        public ViewBase CustomView
        {
            get => base.GetValue<ViewBase>();
            set => base.SetValue(value);
        }

        public IEnumerable<Region> RegionSource
        {
            get => base.GetValue<IEnumerable<Region>>();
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

        public ObservableCollection<object> FilterButtonItem { get; } = new();
        public ObservableCollection<object> AddButtonItem { get; } = new();

        public string FilterValue { get; set; }
        private AdvancedTabItem CurrentTabItem { get; set; }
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

                // 2. Warten, bis der Dispatcher das UI-Layout und die Container im Hintergrund gerendert hat
                await Dispatcher.InvokeAsync(() =>
                {
                    this.lvwMain.SelectedIndex = 0;

                    var firstItem = lvwMain.ItemContainerGenerator.ContainerFromIndex(0) as ListViewItem;
                    if (firstItem != null)
                    {
                        firstItem.Focus();
                        Keyboard.Focus(firstItem);
                    }
                }, System.Windows.Threading.DispatcherPriority.Background);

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

            DrawingImage iconWeb = this.CreateDrawingImageFromString("W");
            DrawingImage iconPasswort = this.CreateDrawingImageFromString("PA");
            DrawingImage iconPin = this.CreateDrawingImageFromString("PI");
            DrawingImage iconLizenz = this.CreateDrawingImageFromString("L");

            if (commandParam is CommandButtons button && button == CommandButtons.AddEntry)
            {
                this.IsLoadingDetail = Visibility.Collapsed;
                AdvancedTabItem passwordsTab = new AdvancedTabItem()
                {
                    Header = $"Neu Webseite",
                    HeaderImage = iconWeb,
                };

                passwordsTab.Name = AccessTyp.Website.ToString();
                this.PasswordsTabControl.Items.Add(passwordsTab);

                PasswordPin pw = new()
                {
                    AccessTyp = AccessTyp.Website,
                    AccessSymbol = this.GetIconText("W"),
                    Version = 0,
                    Symbol = 1,
                    Background = ColorConverters.ConvertBrushToName(Brushes.Transparent),
                }
                ;
                passwordsTab.Content = new PasswordWEBDetailUC(pw, DataRowAction.Add);
                this.PasswordsTabControl.SelectedItem = passwordsTab;
                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                {
                    await App.EventAgg.PublishAsync(new StatusEvent($"Neuer Eintrag"));
                }

            }
            else if (commandParam is string addParamWeb && addParamWeb == "ADD_WEB")
            {
                this.IsLoadingDetail = Visibility.Collapsed;
                AdvancedTabItem passwordsTab = new AdvancedTabItem()
                {
                    Header = $"Neu Webseite",
                    HeaderImage = iconWeb,
                };

                passwordsTab.Name = AccessTyp.Website.ToString();
                this.PasswordsTabControl.Items.Add(passwordsTab);

                PasswordPin pw = new()
                {
                    AccessTyp = AccessTyp.Website,
                    AccessSymbol = this.GetIconText("W"),
                    Version = 0,
                    Symbol = 1,
                    Background = ColorConverters.ConvertBrushToName(Brushes.Transparent),
                };

                passwordsTab.Content = new PasswordWEBDetailUC(pw, DataRowAction.Add);
                this.PasswordsTabControl.SelectedItem = passwordsTab;
                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                {
                    await App.EventAgg.PublishAsync(new StatusEvent($"Neuer Eintrag"));
                }
            }
            else if (commandParam is string addParamPass && addParamPass == "ADD_PASS")
            {
                this.IsLoadingDetail = Visibility.Collapsed;
                AdvancedTabItem passwordsTab = new AdvancedTabItem()
                {
                    Header = $"Neu Passwort",
                    HeaderImage = iconPasswort,
                };

                passwordsTab.Name = AccessTyp.Passwort.ToString();
                this.PasswordsTabControl.Items.Add(passwordsTab);

                PasswordPin pw = new()
                {
                    AccessTyp = AccessTyp.Passwort,
                    AccessSymbol = this.GetIconText("PA"),
                    Version = 0,
                    Symbol = 1,
                    Background = ColorConverters.ConvertBrushToName(Brushes.Transparent),
                };

                passwordsTab.Content = new PasswordPASSDetailUC(pw, DataRowAction.Add);
                this.PasswordsTabControl.SelectedItem = passwordsTab;
                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                {
                    await App.EventAgg.PublishAsync(new StatusEvent($"Neuer Eintrag"));
                }
            }
            else if (commandParam is string addParamPin && addParamPin == "ADD_PIN")
            {
                this.IsLoadingDetail = Visibility.Collapsed;
                AdvancedTabItem passwordsTab = new AdvancedTabItem()
                {
                    Header = $"Neu Pin",
                    HeaderImage = iconPin,
                };

                passwordsTab.Name = AccessTyp.Pin.ToString();
                this.PasswordsTabControl.Items.Add(passwordsTab);

                PasswordPin pw = new()
                {
                    AccessTyp = AccessTyp.Pin,
                    AccessSymbol = this.GetIconText("PI"),
                    Version = 0,
                    Symbol = 1,
                    Background = ColorConverters.ConvertBrushToName(Brushes.Transparent),
                };

                passwordsTab.Content = new PasswordPINDetailUC(pw, DataRowAction.Add);
                this.PasswordsTabControl.SelectedItem = passwordsTab;
                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                {
                    await App.EventAgg.PublishAsync(new StatusEvent($"Neuer Eintrag"));
                }
            }
            else if (commandParam is string addParamLizenz && addParamLizenz == "ADD_LIZENZ")
            {
                this.IsLoadingDetail = Visibility.Collapsed;
                AdvancedTabItem passwordsTab = new AdvancedTabItem()
                {
                    Header = $"Neu Lizenz",
                    HeaderImage = iconLizenz,
                };

                passwordsTab.Name = AccessTyp.License.ToString();
                this.PasswordsTabControl.Items.Add(passwordsTab);

                PasswordPin pw = new()
                {
                    AccessTyp = AccessTyp.License,
                    AccessSymbol = this.GetIconText("L"),
                    Version = 0,
                    Symbol = 1,
                    Background = ColorConverters.ConvertBrushToName(Brushes.Transparent),
                };

                passwordsTab.Content = new PasswordLICDetailUC(pw, DataRowAction.Add);
                this.PasswordsTabControl.SelectedItem = passwordsTab;
                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                {
                    await App.EventAgg.PublishAsync(new StatusEvent($"Neuer Eintrag"));
                }
            }
        }

        private async void OnDeleteEntry(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.DeleteEntry)
            {
                string titel = this.CurrentSelectedItem.Title;
                MessageBoxResult result = MessageBox.Show($"Wollen Sie den Eintrag '{titel}' löschen?", "Eintrag löschen", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        Dictionary<string, object> parameterCollection = new();
                        parameterCollection.Add("@key_Id", this.CurrentSelectedItem.Id.ToString());
                        int countDelete = ds.Connection.RecordSet<int>("SELECT COUNT(*) FROM TAB_PasswordPin WHERE Id=@key_Id", parameterCollection).Get().Result;
                        if (countDelete == 1)
                        {
                            int rowsAffected = ds.DeleteRows<PasswordPin>(this.CurrentSelectedItem);
                            if (rowsAffected > 0)
                            {
                                this.LoadDataHandler();

                                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                                {
                                    await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' gelöscht. Bereit: {this.RowCount} Einträge"));
                                }
                            }
                        }
                        else
                        {
                            parameterCollection.Clear();
                            parameterCollection.Add("@key_Id", this.CurrentSelectedItem.Id.ToString());
                            int rowsAffected = ds.Connection.RecordSet<int>("DELETE FROM TAB_PasswordPin WHERE Id=@key_Id", parameterCollection).Execute().Result;
                            if (rowsAffected > 0)
                            {
                                this.LoadDataHandler();

                                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                                {
                                    await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' ({rowsAffected}) gelöscht. Bereit: {this.RowCount} Einträge"));
                                }
                            }
                        }
                    }
                }
            }
        }

        private async void OnDoubleClickEntry(object commandParam)
        {
            if (commandParam != null && commandParam is PasswordPin pw)
            {
                this.IsLoadingDetail = Visibility.Collapsed;

                DrawingImage iconWeb = this.CreateDrawingImageFromString("W");
                DrawingImage iconPasswort = this.CreateDrawingImageFromString("PA");
                DrawingImage iconPin = this.CreateDrawingImageFromString("PI");
                DrawingImage iconLizenz = this.CreateDrawingImageFromString("L");

                if (pw.AccessTyp == AccessTyp.Website)
                {
                    AdvancedTabItem passwordsTab = new AdvancedTabItem()
                    {
                        Header = $"Eintrag [{pw.Title}]",
                        HeaderImage = iconWeb,
                    };

                    passwordsTab.Name = AccessTyp.Website.ToString();
                    bool isTabFound = PasswordsTabControl.Items.OfType<AdvancedTabItem>().Any(tab => tab.Header?.ToString() == passwordsTab.Header.ToString());
                    if (isTabFound == false)
                    {
                        passwordsTab.Tag = this.CurrentSelectedItem;
                        this.PasswordsTabControl.Items.Add(passwordsTab);
                        if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new StatusEvent($"Bereit"));
                        }
                    }

                    this.PasswordsTabControl.SelectedItem = passwordsTab;
                }
                else if (pw.AccessTyp == AccessTyp.Passwort)
                {
                    AdvancedTabItem passwordsTab = new AdvancedTabItem()
                    {
                        Header = $"Eintrag [{pw.Title}]",
                        HeaderImage = iconPasswort,
                    };

                    passwordsTab.Name = AccessTyp.Passwort.ToString();

                    bool isTabFound = PasswordsTabControl.Items.OfType<AdvancedTabItem>().Any(tab => tab.Header?.ToString() == passwordsTab.Header.ToString());
                    if (isTabFound == false)
                    {
                        passwordsTab.Tag = this.CurrentSelectedItem;
                        this.PasswordsTabControl.Items.Add(passwordsTab);
                        if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new StatusEvent($"Bereit"));
                        }
                    }

                    this.PasswordsTabControl.SelectedItem = passwordsTab;
                }
                else if (pw.AccessTyp == AccessTyp.Pin)
                {
                    AdvancedTabItem passwordsTab = new AdvancedTabItem()
                    {
                        Header = $"Eintrag [{pw.Title}]",
                        HeaderImage = iconPin,
                    };

                    passwordsTab.Name = AccessTyp.Pin.ToString();

                    bool isTabFound = PasswordsTabControl.Items.OfType<AdvancedTabItem>().Any(tab => tab.Header?.ToString() == passwordsTab.Header.ToString());
                    if (isTabFound == false)
                    {
                        passwordsTab.Tag = this.CurrentSelectedItem;
                        this.PasswordsTabControl.Items.Add(passwordsTab);
                        if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new StatusEvent($"Bereit"));
                        }
                    }

                    this.PasswordsTabControl.SelectedItem = passwordsTab;
                }
                else if (pw.AccessTyp == AccessTyp.License)
                {
                    AdvancedTabItem passwordsTab = new AdvancedTabItem()
                    {
                        Header = $"Eintrag [{pw.Title}]",
                        HeaderImage = iconLizenz,
                    };

                    passwordsTab.Name = AccessTyp.License.ToString();

                    bool isTabFound = PasswordsTabControl.Items.OfType<AdvancedTabItem>().Any(tab => tab.Header?.ToString() == passwordsTab.Header.ToString());
                    if (isTabFound == false)
                    {
                        passwordsTab.Tag = this.CurrentSelectedItem;
                        this.PasswordsTabControl.Items.Add(passwordsTab);
                        if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new StatusEvent($"Bereit"));
                        }
                    }

                    this.PasswordsTabControl.SelectedItem = passwordsTab;
                }
            }
        }

        private void OnSelectEntry(object commandParam)
        {
            if (commandParam is PasswordPin rowView)
            {
                this.Id = rowView.Id;
                this.RowPosition = this.lvwMain.SelectedIndex;
            }
        }

        private async void OnFilterButtonClicked(object commandParam)
        {
            AccessTyp selectTyp = AccessTyp.None;
            bool isTagFilter = false;

            if (commandParam != null && commandParam is string filterParam)
            {
                if (filterParam.StartsWith("FILTER_"))
                {
                    this.FilterValue = filterParam.Substring("FILTER_".Length);
                    if (this.FilterValue == "0")
                    {
                        isTagFilter = false;
                        selectTyp = AccessTyp.All;
                    }
                    else if (this.FilterValue == "1")
                    {
                        isTagFilter = false;
                        selectTyp = AccessTyp.Website;
                    }
                    else if (this.FilterValue == "2")
                    {
                        isTagFilter = false;
                        selectTyp = AccessTyp.Passwort;
                    }
                    else if (this.FilterValue == "3")
                    {
                        isTagFilter = false;
                        selectTyp = AccessTyp.Pin;
                    }
                    else if (this.FilterValue == "4")
                    {
                        isTagFilter = false;
                        selectTyp = AccessTyp.License;
                    }
                }
                else if (filterParam.StartsWith("TAG_"))
                {
                    isTagFilter = true;
                    this.FilterValue = filterParam.Substring("TAG_".Length);
                }

                if (string.IsNullOrEmpty(this.FilterValue) == false)
                {
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        string sql = string.Empty;

                        if (isTagFilter == false)
                        {
                            if (selectTyp.In(AccessTyp.All) == true)
                            {
                                sql = ds.SelectRows<PasswordPin>(whereClause: $"Version = 0");
                            }
                            else
                            {
                                sql = ds.SelectRows<PasswordPin>(whereClause: $"Version = 0 AND AccessTyp = {(int)selectTyp}");
                            }
                        }
                        else
                        {
                            sql = ds.SelectRows<PasswordPin>(whereClause: $"Version = 0 AND Region = '{this.FilterValue}'");
                        }

                        List<PasswordPin> dataSource = ds.Connection.RecordSet<List<PasswordPin>>(sql).Get().Result;
                        this.DialogDataView = CollectionViewSource.GetDefaultView(dataSource);
                        if (this.DialogDataView != null)
                        {
                            this.DialogDataView.Filter = rowItem => this.DataDefaultFilter(rowItem as PasswordPin);
                            this.DialogDataView.SortDescriptions.Add(new SortDescription("AccessTyp", ListSortDirection.Ascending));
                            this.DialogDataView.SortDescriptions.Add(new SortDescription("Title", ListSortDirection.Ascending));
                            this.DialogDataView.MoveCurrentToFirst();
                            var item = this.DialogDataView.CurrentItem;
                        }

                        this.RowCount = this.DialogDataView?.Cast<PasswordPin>().Count() ?? 0;
                    }

                    if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                    {
                        await App.EventAgg.PublishAsync(new StatusEvent($"Bereit: {this.RowCount} Einträge"));
                    }
                }
            }
        }

        private void OnSelectionTabChanged(object commandParam)
        {
            if (commandParam is SelectionChangedEventArgs tabControl)
            {
                DrawingImage iconWeb = this.CreateDrawingImageFromString("W");
                DrawingImage iconPasswort = this.CreateDrawingImageFromString("PA");
                DrawingImage iconPin = this.CreateDrawingImageFromString("PI");
                DrawingImage iconLizenz = this.CreateDrawingImageFromString("L");

                AdvancedTabControl tab = (AdvancedTabControl)tabControl.Source;
                AdvancedTabItem selectedTab = tab.SelectedItem as AdvancedTabItem;

                if (selectedTab != null && selectedTab.Tag is PasswordPin rowView)
                {
                    if (rowView.AccessTyp == AccessTyp.Website)
                    {
                        selectedTab.Content = new PasswordWEBDetailUC(rowView.DeepClone(), DataRowAction.Change);
                    }
                    else if (rowView.AccessTyp == AccessTyp.Passwort)
                    {
                        selectedTab.Content = new PasswordPASSDetailUC(rowView.DeepClone(), DataRowAction.Change);
                    }
                    else if (rowView.AccessTyp == AccessTyp.Pin)
                    {
                        selectedTab.Content = new PasswordPINDetailUC(rowView.DeepClone(), DataRowAction.Change);
                    }
                    else if (rowView.AccessTyp == AccessTyp.License)
                    {
                        selectedTab.Content = new PasswordLICDetailUC(rowView.DeepClone(), DataRowAction.Change);
                    }
                }

                this.CurrentTabItem = selectedTab;
            }
        }

        private async void OnCloseTab(object commandParam)
        {
            if (commandParam is AdvancedTabItem tabItem)
            {
                if (tabItem.Name == AccessTyp.Website.ToString())
                {
                    this.SaveCloseWeb(tabItem);
                }
                else if (tabItem.Name == AccessTyp.Passwort.ToString())
                {
                    this.SaveClosePass(tabItem);
                }
                else if (tabItem.Name == AccessTyp.Pin.ToString())
                {
                    this.SaveClosePin(tabItem);
                }
                else if (tabItem.Name == AccessTyp.License.ToString())
                {
                    this.SaveCloseLic(tabItem);
                }
                else if (tabItem.Name == AccessTyp.History.ToString())
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }

                this.LoadDataHandler(true, this.RowPosition);
                this.IsLoadingDetail = Visibility.Visible;
            }
        }

        private async void OnPrintPasswords(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.PrintDocument)
            {
                ChangeViewEventArgs args = new();
                args.MenuButton = CommandButtons.PrintDocument;
                args.FromPage = this.CurrentCtorArgs.MenuButton;
                args.DataSource = this.DialogDataView;
                args.Tag = nameof(PasswordPin);
                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnExportPasswords(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.ExportPasswords)
            {
                var dialog = new SaveFileDialog
                {
                    Title = "PasswordPins exportieren",
                    Filter = "Excel-Datei (*.xlsx)|*.xlsx",
                    DefaultExt = ".xlsx",
                    AddExtension = true,
                    FileName = $"PasswordPins_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.IsLoadingOverlay = true;

                    // 2. Warten, bis der Dispatcher das UI-Layout und die Container im Hintergrund gerendert hat
                    await Dispatcher.InvokeAsync(() =>
                    {
                        ExcelExportService.Export<PasswordPin>(this.DialogDataView, dialog.FileName);

                    }, System.Windows.Threading.DispatcherPriority.Background);

                    this.IsLoadingOverlay = false;
                }
            }
        }

        private async void OnImpExport(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.ImportExportPasswords)
            {
                ChangeViewEventArgs args = new();
                args.MenuButton = CommandButtons.ImportExportPasswords;
                args.FromPage = this.CurrentCtorArgs.MenuButton;
                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnHistoryEntry(object commandParam)
        {
            try
            {
                if (commandParam is CommandButtons button && button == CommandButtons.HistoryEntry)
                {
                    ID id = this.CurrentSelectedItem.Id;

                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        string sql = ds.SelectRows<History>(whereClause: $"ObjectId = '{id}'");
                        List<History> dataSource = ds.Connection.RecordSet<List<History>>(sql).Get().Result;
                        if (dataSource == null || dataSource.Any() == false)
                        {
                            MessageBox.Show($"Keine Historie für den Eintrag [{this.CurrentSelectedItem.Title}] vorhanden.", "Historie", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                    }

                    AccessTyp accessTyp = this.CurrentSelectedItem.AccessTyp;

                    AdvancedTabItem historyTab = new AdvancedTabItem()
                    {
                        Header = $"Historie für [{this.CurrentSelectedItem.Title}]",
                        HeaderImage = this.FindResource("HistoryIcon") as ImageSource,
                    };

                    historyTab.Name = AccessTyp.History.ToString();
                    bool isTabFound = PasswordsTabControl.Items.OfType<AdvancedTabItem>().Any(tab => tab.Header?.ToString() == historyTab.Header.ToString());
                    if (isTabFound == false)
                    {
                        historyTab.Tag = null;
                        historyTab.Content = new HistoryUC(id, accessTyp);
                        this.PasswordsTabControl.Items.Add(historyTab);
                        if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new StatusEvent($"Bereit"));
                        }
                    }

                    this.PasswordsTabControl.SelectedItem = historyTab;
                }
            }
            catch (Exception ex)
            {
                string errorText = ex.Message;
                throw;
            }
        }

        #endregion Command Events

        #region Load Data and Filter
        private async void LoadDataHandler(bool reloadWithFilter = false, int pos = -1)
        {
            try
            {
                DrawingImage iconWeb = this.CreateDrawingImageFromString("W");
                DrawingImage iconPasswort = this.CreateDrawingImageFromString("PA");
                DrawingImage iconPin = this.CreateDrawingImageFromString("PI");
                DrawingImage iconLizenz = this.CreateDrawingImageFromString("L");

                this.AddButtonItem.Add(new SplitButtonItem { Content = "Neuer Eintrag Webseite", Icon = iconWeb, Command = this.AddEntryCommand, CommandParameter = "ADD_WEB" });
                this.AddButtonItem.Add(new SplitButtonItem { Content = "Neuer Eintrag Passwort", Icon = iconPasswort, Command = this.AddEntryCommand, CommandParameter = "ADD_PASS" });
                this.AddButtonItem.Add(new SplitButtonItem { Content = "Neuer Eintrag Pin", Icon = iconPin, Command = this.AddEntryCommand, CommandParameter = "ADD_PIN" });
                this.AddButtonItem.Add(new SplitButtonItem { Content = "Neuer Eintrag Lizenz", Icon = iconLizenz, Command = this.AddEntryCommand, CommandParameter = "ADD_LIZENZ" });

                this.FilterButtonItem.Add(new SplitButtonItem { Content = "Web", Icon = iconWeb, Command = this.FilterButtonCommand, CommandParameter = "FILTER_1" });
                this.FilterButtonItem.Add(new SplitButtonItem { Content = "Passwort", Icon = iconPasswort, Command = this.FilterButtonCommand, CommandParameter = $"FILTER_2" });
                this.FilterButtonItem.Add(new SplitButtonItem { Content = "Pin", Icon = iconPin, Command = this.FilterButtonCommand, CommandParameter = $"FILTER_3" });
                this.FilterButtonItem.Add(new SplitButtonItem { Content = "Lizenz", Icon = iconLizenz, Command = this.FilterButtonCommand, CommandParameter = $"FILTER_4" });
                this.FilterButtonItem.Add(new SplitButtonSeparator());

                TimeSpan t = Performance.Measure(() =>
                {
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        this.RegionSource = ds.Connection.RecordSet<List<Region>>(ds.SelectRows<Region>()).Get().Result;
                        if (this.RegionSource != null && this.RegionSource.Any() == true)
                        {
                            foreach (Region region in this.RegionSource)
                            {
                                this.FilterButtonItem.Add(new SplitButtonItem { Content = region.Name, Icon = iconWeb, Command = this.FilterButtonCommand, CommandParameter = $"TAG_{region.Name.Replace(" ", "_")}" });
                            }
                        }

                        string sql = ds.SelectRows<PasswordPin>(whereClause: "Version = 0");
                        List<PasswordPin> dataSource = ds.Connection.RecordSet<List<PasswordPin>>(sql).Get().Result;
                        this.DialogDataView = CollectionViewSource.GetDefaultView(dataSource);
                        if (this.DialogDataView != null)
                        {
                            if (reloadWithFilter == true && this._gespeicherterFilter != null)
                            {
                                this.DialogDataView.Filter = this._gespeicherterFilter;
                                this.DialogDataView?.Refresh();
                            }
                            else
                            {
                                this.DialogDataView.Filter = rowItem => this.DataDefaultFilter(rowItem as PasswordPin);
                                this._gespeicherterFilter = this.DialogDataView.Filter;
                            }

                            this.DialogDataView.SortDescriptions.Add(new SortDescription("AccessTyp", ListSortDirection.Ascending));
                            this.DialogDataView.SortDescriptions.Add(new SortDescription("Title", ListSortDirection.Ascending));
                            this.DialogDataView.MoveCurrentToFirst();

                            if (pos > 0)
                            {
                                // 2. Warten, bis der Dispatcher das UI-Layout und die Container im Hintergrund gerendert hat
                                Dispatcher.InvokeAsync(() =>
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

                        }

                        this.RowCount = this.DialogDataView?.Cast<PasswordPin>().Count() ?? 0;
                    }
                });

                this.IsLoadingDetail = Visibility.Visible;


                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                {
                    await App.EventAgg.PublishAsync(new StatusEvent($"Bereit: {this.RowCount} Einträge; {t.TotalMilliseconds:N1} ms"));
                }
            }
            catch (Exception ex)
            {
                string errorText = ex.Message;
                throw;
            }
        }

        private bool DataDefaultFilter(PasswordPin rowItem)
        {
            bool found = false;

            if (rowItem == null)
            {
                return false;
            }

            string textFilterString = (this.FilterDefaultSearch ?? string.Empty).ToUpper();
            if (string.IsNullOrEmpty(textFilterString) == false)
            {
                string fullRow = rowItem.ToSearchFilter.ToUpper();
                if (string.IsNullOrEmpty(fullRow) == true)
                {
                    return true;
                }

                string[] words = textFilterString.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string word in words.AsParallel<string>())
                {
                    found = fullRow.Contains(word);

                    if (found == false)
                    {
                        return false;
                    }
                }
            }
            else
            {
                return true;
            }

            return found;
        }

        private async void RefreschDataSource(string arg1, string arg2)
        {
            if (arg2 == nameof(this.FilterDefaultSearch))
            {
                if (string.IsNullOrEmpty(this.FilterDefaultSearch) == false)
                {
                    this.DialogDataView?.Refresh();
                    this.RowFilterCount = this.DialogDataView?.Cast<PasswordPin>().Count() ?? 0;

                    if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                    {
                        await App.EventAgg.PublishAsync(new StatusEvent($"Bereit: {this.RowCount} Einträge / {this.RowFilterCount} gefiltert"));
                    }
                }
                else
                {
                    this.DialogDataView?.Refresh();
                    if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                    {
                        await App.EventAgg.PublishAsync(new StatusEvent($"Bereit: {this.RowCount} Einträge"));
                    }
                }
            }
        }
        #endregion Load Data and Filter

        #region Validation Models
        private bool ModelValidationWeb(PasswordPin rowView, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrEmpty(rowView.Title) == true)
            {
                errorMessage = "Titel darf nicht leer sein.";
                return false;
            }

            if (string.IsNullOrEmpty(rowView.Username) == true)
            {
                errorMessage = "Benutzername darf nicht leer sein.";
                return false;
            }

            if (string.IsNullOrEmpty(rowView.Passwort) == true)
            {
                errorMessage = "Passwort darf nicht leer sein.";
                return false;
            }

            return true;
        }

        private bool ModelValidationPin(PasswordPin rowView, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrEmpty(rowView.Title) == true)
            {
                errorMessage = "Titel darf nicht leer sein.";
                return false;
            }

            if (string.IsNullOrEmpty(rowView.Pin) == true)
            {
                errorMessage = "PIN darf nicht leer sein.";
                return false;
            }

            return true;
        }

        private bool ModelValidationPass(PasswordPin rowView, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrEmpty(rowView.Title) == true)
            {
                errorMessage = "Titel darf nicht leer sein.";
                return false;
            }

            if (string.IsNullOrEmpty(rowView.Passwort) == true)
            {
                errorMessage = "Passwort darf nicht leer sein.";
                return false;
            }

            return true;
        }

        private bool ModelValidationLic(PasswordPin rowView, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrEmpty(rowView.Title) == true)
            {
                errorMessage = "Titel darf nicht leer sein.";
                return false;
            }

            if (string.IsNullOrEmpty(rowView.LicenseName) == true)
            {
                errorMessage = "Lizenzname darf nicht leer sein.";
                return false;
            }

            if (string.IsNullOrEmpty(rowView.LicenseKey) == true)
            {
                errorMessage = "Lizenzschlüssel darf nicht leer sein.";
                return false;
            }

            return true;
        }
        #endregion Validation Models

        #region Save Models and Close Tab
        private async void SaveCloseWeb(AdvancedTabItem tabItem)
        {
            PasswordPin rowView = ((PasswordWEBDetailUC)tabItem.Content).CurrentRow;
            DataRowAction rowAction = ((PasswordWEBDetailUC)tabItem.Content).RowAction;

            string errorMessage = string.Empty;
            if (this.ModelValidationWeb(rowView, out errorMessage) == false)
            {
                MessageBoxResult validResult = this.Message.CheckValidation("Eingabefehler", errorMessage);
                if (validResult == MessageBoxResult.Cancel)
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }

                return;
            }

            if (rowAction == DataRowAction.Change)
            {
                IEnumerable<PropertyDifference> areEqual = PropertyComparer.Compare(rowView, this.CurrentSelectedItem);
                if (areEqual.Any() == true)
                {
                    string titel = rowView.Title;
                    MessageBoxResult result = this.Message.CancelQuestion("Änderungen speichern", $"Die Änderungen am Eintrag [{titel}] wurden noch nicht gespeichert. Wollen Sie die Änderungen speichern oder verwerfen. Der Tab wird danach geschlossen.");
                    if (result == MessageBoxResult.Yes)
                    {
                        ID rowId = rowView.Id;
                        /* Änderungen speichern */
                        using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                        {
                            if (ds.UpdateRow<PasswordPin>(rowView) == true)
                            {
                                /* Eventuell vorhandene Bilder speichern */
                                if (rowView.Photo == null)
                                {
                                    if (ds.Connection == null)
                                    {
                                        ds.OpenConnection();
                                    }

                                    List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE ObjectId = '{rowId.ToString()}'").Get().Result;
                                    if (photo != null && photo.Any() == true)
                                    {
                                        ds.DeleteRows<Attachment>(photo[0]);
                                    }
                                }
                                else
                                {
                                    if (ds.Connection == null)
                                    {
                                        ds.OpenConnection();
                                    }

                                    int countUpdate = ds.Connection.RecordSet<int>($"SELECT COUNT(*) FROM TAB_Attachment WHERE ObjectId='{rowId.ToString()}'").Get().Result;
                                    if (countUpdate == 0)
                                    {
                                        InfoBoxNET.Model.Attachment photo = new()
                                        {
                                            Filename = "Clipboard",
                                            FileExtension = "Raw",
                                            FileDateTime = DateTime.Now,
                                            FileSize = rowView.Photo.Length,
                                            Content = rowView.Photo,
                                            ObjectId = new Guid(rowId.Value.ToString()),
                                            ObjectName = "PasswordPin",
                                        };

                                        ds.InsertRow<Attachment>(photo);
                                    }
                                    else
                                    {
                                        List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE ObjectId = '{rowId.ToString()}'").Get().Result;
                                        photo[0].FileSize = rowView.Photo.Length;
                                        photo[0].Content = rowView.Photo;
                                    }
                                }

                                ds.InsertHistoryRow(rowView.Id.ToGuid(), areEqual);

                                this.OnFilterButtonClicked(this.FilterValue);

                                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                                {
                                    await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' aktualisiert. Bereit: {this.RowCount} Einträge"));
                                }
                            }
                            ;
                        }

                        this.PasswordsTabControl.Items.Remove(tabItem);
                    }
                    else if (result == MessageBoxResult.Cancel)
                    {
                        this.PasswordsTabControl.Items.Remove(tabItem);
                    }
                }
                else
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }
            }
            else if (rowAction == DataRowAction.Add)
            {
                string titel = rowView.Title;
                MessageBoxResult result = this.Message.CancelQuestion("Neuer Eintrag speichern", $"Soll der neue Eintrag [{titel}] gespeichert werden. Der Tab wird danach geschlossen.");
                if (result == MessageBoxResult.Yes)
                {
                    ID rowId = rowView.Id;
                    /* Neuer Eintrag speichern */
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        if (ds.InsertRow<PasswordPin>(rowView) == true)
                        {
                            if (rowView.Photo != null)
                            {
                                InfoBoxNET.Model.Attachment photo = new()
                                {
                                    Filename = "Clipboard",
                                    FileExtension = "Raw",
                                    FileDateTime = DateTime.Now,
                                    FileSize = rowView.Photo.Length,
                                    Content = rowView.Photo,
                                    ObjectId = new Guid(rowId.Value.ToString()),
                                    ObjectName = "PasswordPin",
                                };

                                ds.InsertRow<Attachment>(photo);

                            }
                        }

                        if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' neu erstellt. Bereit: {this.RowCount} Einträge"));
                        }
                    }

                    this.PasswordsTabControl.Items.Remove(tabItem);
                    this.OnFilterButtonClicked(this.FilterValue);
                }
                else if (result == MessageBoxResult.Cancel)
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }
            }
        }

        private async void SaveClosePin(AdvancedTabItem tabItem)
        {
            PasswordPin rowView = ((PasswordPINDetailUC)tabItem.Content).CurrentRow;
            DataRowAction rowAction = ((PasswordPINDetailUC)tabItem.Content).RowAction;

            string errorMessage = string.Empty;
            if (this.ModelValidationPin(rowView, out errorMessage) == false)
            {
                MessageBoxResult validResult = this.Message.CheckValidation("Eingabefehler", errorMessage);
                if (validResult == MessageBoxResult.Cancel)
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }

                return;
            }

            if (rowAction == DataRowAction.Change)
            {
                IEnumerable<PropertyDifference> areEqual = PropertyComparer.Compare(rowView, this.CurrentSelectedItem);
                if (areEqual.Any() == true)
                {
                    string titel = rowView.Title;
                    MessageBoxResult result = this.Message.CancelQuestion("Änderungen speichern", $"Die Änderungen am Eintrag [{titel}] wurden noch nicht gespeichert. Wollen Sie die Änderungen speichern oder verwerfen. Der Tab wird danach geschlossen.");
                    if (result == MessageBoxResult.Yes)
                    {
                        ID rowId = rowView.Id;
                        /* Änderungen speichern */
                        using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                        {
                            if (ds.UpdateRow<PasswordPin>(rowView) == true)
                            {
                                if (rowView.Photo == null)
                                {
                                    if (ds.Connection == null)
                                    {
                                        ds.OpenConnection();
                                    }

                                    List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE ObjectId = '{rowId.ToString()}'").Get().Result;
                                    if (photo != null && photo.Any() == true)
                                    {
                                        ds.DeleteRows<Attachment>(photo[0]);
                                    }
                                }
                                else
                                {
                                    if (ds.Connection == null)
                                    {
                                        ds.OpenConnection();
                                    }

                                    int countUpdate = ds.Connection.RecordSet<int>($"SELECT COUNT(*) FROM TAB_Attachment WHERE ObjectId='{rowId.ToString()}'").Get().Result;
                                    if (countUpdate == 0)
                                    {
                                        InfoBoxNET.Model.Attachment photo = new()
                                        {
                                            Filename = "Clipboard",
                                            FileExtension = "Raw",
                                            FileDateTime = DateTime.Now,
                                            FileSize = rowView.Photo.Length,
                                            Content = rowView.Photo,
                                            ObjectId = new Guid(rowId.Value.ToString()),
                                            ObjectName = "PasswordPin",
                                        };

                                        ds.InsertRow<Attachment>(photo);
                                    }
                                    else
                                    {
                                        List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE ObjectId = '{rowId.ToString()}'").Get().Result;
                                        photo[0].FileSize = rowView.Photo.Length;
                                        photo[0].Content = rowView.Photo;
                                    }
                                }

                                ds.InsertHistoryRow(rowView.Id.ToGuid(), areEqual);
                                this.OnFilterButtonClicked(this.FilterValue);


                                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                                {
                                    await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' aktualisiert. Bereit: {this.RowCount} Einträge"));
                                }
                            }
                            ;
                        }

                        this.PasswordsTabControl.Items.Remove(tabItem);
                    }
                    else if (result == MessageBoxResult.Cancel)
                    {
                        this.PasswordsTabControl.Items.Remove(tabItem);
                    }
                }
                else
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }
            }
            else if (rowAction == DataRowAction.Add)
            {

                string titel = rowView.Title;
                MessageBoxResult result = this.Message.CancelQuestion("Neuer Eintrag speichern", $"Soll der neue Eintrag [{titel}] gespeichert werden. Der Tab wird danach geschlossen.");
                if (result == MessageBoxResult.Yes)
                {
                    ID rowId = rowView.Id;
                    /* Neuer Eintrag speichern */
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        if (ds.InsertRow<PasswordPin>(rowView) == true)
                        {
                            if (rowView.Photo != null)
                            {
                                InfoBoxNET.Model.Attachment photo = new()
                                {
                                    Filename = "Clipboard",
                                    FileExtension = "Raw",
                                    FileDateTime = DateTime.Now,
                                    FileSize = rowView.Photo.Length,
                                    Content = rowView.Photo,
                                    ObjectId = new Guid(rowId.Value.ToString()),
                                    ObjectName = "PasswordPin",
                                };

                                ds.InsertRow<Attachment>(photo);

                            }
                        }

                        if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' neu erstellt. Bereit: {this.RowCount} Einträge"));
                        }
                    }

                    this.PasswordsTabControl.Items.Remove(tabItem);
                    this.OnFilterButtonClicked(this.FilterValue);
                }
                else if (result == MessageBoxResult.Cancel)
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }
            }
        }

        private async void SaveClosePass(AdvancedTabItem tabItem)
        {
            PasswordPin rowView = ((PasswordPASSDetailUC)tabItem.Content).CurrentRow;
            DataRowAction rowAction = ((PasswordPASSDetailUC)tabItem.Content).RowAction;

            string errorMessage = string.Empty;
            if (this.ModelValidationPass(rowView, out errorMessage) == false)
            {
                MessageBoxResult validResult = this.Message.CheckValidation("Eingabefehler", errorMessage);
                if (validResult == MessageBoxResult.Cancel)
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }

                return;
            }

            if (rowAction == DataRowAction.Change)
            {
                IEnumerable<PropertyDifference> areEqual = PropertyComparer.Compare(rowView, this.CurrentSelectedItem);
                if (areEqual.Any() == true)
                {
                    string titel = rowView.Title;
                    MessageBoxResult result = this.Message.CancelQuestion("Änderungen speichern", $"Die Änderungen am Eintrag [{titel}] wurden noch nicht gespeichert. Wollen Sie die Änderungen speichern oder verwerfen. Der Tab wird danach geschlossen.");
                    if (result == MessageBoxResult.Yes)
                    {
                        ID rowId = rowView.Id;
                        /* Änderungen speichern */
                        using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                        {
                            if (ds.UpdateRow<PasswordPin>(rowView) == true)
                            {
                                if (rowView.Photo == null)
                                {
                                    if (ds.Connection == null)
                                    {
                                        ds.OpenConnection();
                                    }

                                    List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE ObjectId = '{rowId.ToString()}'").Get().Result;
                                    if (photo != null && photo.Any() == true)
                                    {
                                        ds.DeleteRows<Attachment>(photo[0]);
                                    }
                                }
                                else
                                {
                                    if (ds.Connection == null)
                                    {
                                        ds.OpenConnection();
                                    }

                                    int countUpdate = ds.Connection.RecordSet<int>($"SELECT COUNT(*) FROM TAB_Attachment WHERE ObjectId='{rowId.ToString()}'").Get().Result;
                                    if (countUpdate == 0)
                                    {
                                        InfoBoxNET.Model.Attachment photo = new()
                                        {
                                            Filename = "Clipboard",
                                            FileExtension = "Raw",
                                            FileDateTime = DateTime.Now,
                                            FileSize = rowView.Photo.Length,
                                            Content = rowView.Photo,
                                            ObjectId = new Guid(rowId.Value.ToString()),
                                            ObjectName = "PasswordPin",
                                        };

                                        ds.InsertRow<Attachment>(photo);
                                    }
                                    else
                                    {
                                        List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE ObjectId = '{rowId.ToString()}'").Get().Result;
                                        photo[0].FileSize = rowView.Photo.Length;
                                        photo[0].Content = rowView.Photo;
                                    }
                                }

                                ds.InsertHistoryRow(rowView.Id.ToGuid(), areEqual);
                                this.OnFilterButtonClicked(this.FilterValue);

                                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                                {
                                    await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' aktualisiert. Bereit: {this.RowCount} Einträge"));
                                }
                            }
                            ;
                        }

                        this.PasswordsTabControl.Items.Remove(tabItem);
                    }
                    else if (result == MessageBoxResult.Cancel)
                    {
                        this.PasswordsTabControl.Items.Remove(tabItem);
                    }
                }
                else
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }
            }
            else if (rowAction == DataRowAction.Add)
            {

                string titel = rowView.Title;
                MessageBoxResult result = this.Message.CancelQuestion("Neuer Eintrag speichern", $"Soll der neue Eintrag [{titel}] gespeichert werden. Der Tab wird danach geschlossen.");
                if (result == MessageBoxResult.Yes)
                {
                    ID rowId = rowView.Id;
                    /* Neuer Eintrag speichern */
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        if (ds.InsertRow<PasswordPin>(rowView) == true)
                        {
                            if (rowView.Photo != null)
                            {
                                InfoBoxNET.Model.Attachment photo = new()
                                {
                                    Filename = "Clipboard",
                                    FileExtension = "Raw",
                                    FileDateTime = DateTime.Now,
                                    FileSize = rowView.Photo.Length,
                                    Content = rowView.Photo,
                                    ObjectId = new Guid(rowId.Value.ToString()),
                                    ObjectName = "PasswordPin",
                                };

                                ds.InsertRow<Attachment>(photo);

                            }
                        }

                        if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' neu erstellt. Bereit: {this.RowCount} Einträge"));
                        }
                    }

                    this.PasswordsTabControl.Items.Remove(tabItem);
                    this.OnFilterButtonClicked(this.FilterValue);
                }
                else if (result == MessageBoxResult.Cancel)
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }
            }
        }

        private async void SaveCloseLic(AdvancedTabItem tabItem)
        {
            PasswordPin rowView = ((PasswordLICDetailUC)tabItem.Content).CurrentRow;
            DataRowAction rowAction = ((PasswordLICDetailUC)tabItem.Content).RowAction;

            string errorMessage = string.Empty;
            if (this.ModelValidationLic(rowView, out errorMessage) == false)
            {
                MessageBoxResult validResult = this.Message.CheckValidation("Eingabefehler", errorMessage);
                if (validResult == MessageBoxResult.Cancel)
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }

                return;
            }

            if (rowAction == DataRowAction.Change)
            {

                IEnumerable<PropertyDifference> areEqual = PropertyComparer.Compare(rowView, this.CurrentSelectedItem);
                if (areEqual.Any() == true)
                {
                    string titel = rowView.Title;
                    MessageBoxResult result = this.Message.CancelQuestion("Änderungen speichern", $"Die Änderungen am Eintrag [{titel}] wurden noch nicht gespeichert. Wollen Sie die Änderungen speichern oder verwerfen. Der Tab wird danach geschlossen.");
                    if (result == MessageBoxResult.Yes)
                    {
                        ID rowId = rowView.Id;
                        /* Änderungen speichern */
                        using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                        {
                            if (ds.UpdateRow<PasswordPin>(rowView) == true)
                            {
                                if (rowView.Photo == null)
                                {
                                    if (ds.Connection == null)
                                    {
                                        ds.OpenConnection();
                                    }

                                    List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE ObjectId = '{rowId.ToString()}'").Get().Result;
                                    if (photo != null && photo.Any() == true)
                                    {
                                        ds.DeleteRows<Attachment>(photo[0]);
                                    }
                                }
                                else
                                {
                                    if (ds.Connection == null)
                                    {
                                        ds.OpenConnection();
                                    }

                                    int countUpdate = ds.Connection.RecordSet<int>($"SELECT COUNT(*) FROM TAB_Attachment WHERE ObjectId='{rowId.ToString()}'").Get().Result;
                                    if (countUpdate == 0)
                                    {
                                        InfoBoxNET.Model.Attachment photo = new()
                                        {
                                            Filename = "Clipboard",
                                            FileExtension = "Raw",
                                            FileDateTime = DateTime.Now,
                                            FileSize = rowView.Photo.Length,
                                            Content = rowView.Photo,
                                            ObjectId = new Guid(rowId.Value.ToString()),
                                            ObjectName = "PasswordPin",
                                        };

                                        ds.InsertRow<Attachment>(photo);
                                    }
                                    else
                                    {
                                        List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE ObjectId = '{rowId.ToString()}'").Get().Result;
                                        photo[0].FileSize = rowView.Photo.Length;
                                        photo[0].Content = rowView.Photo;
                                    }
                                }

                                ds.InsertHistoryRow(rowView.Id.ToGuid(), areEqual);
                                this.OnFilterButtonClicked(this.FilterValue);

                                if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                                {
                                    await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' aktualisiert. Bereit: {this.RowCount} Einträge"));
                                }
                            }
                            ;
                        }

                        this.PasswordsTabControl.Items.Remove(tabItem);
                    }
                    else if (result == MessageBoxResult.Cancel)
                    {
                        this.PasswordsTabControl.Items.Remove(tabItem);
                    }
                }
                else
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }
            }
            else if (rowAction == DataRowAction.Add)
            {

                string titel = rowView.Title;
                MessageBoxResult result = this.Message.CancelQuestion("Neuer Eintrag speichern", $"Soll der neue Eintrag [{titel}] gespeichert werden. Der Tab wird danach geschlossen.");
                if (result == MessageBoxResult.Yes)
                {
                    ID rowId = rowView.Id;
                    /* Neuer Eintrag speichern */
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        if (ds.InsertRow<PasswordPin>(rowView) == true)
                        {
                            if (rowView.Photo != null)
                            {
                                InfoBoxNET.Model.Attachment photo = new()
                                {
                                    Filename = "Clipboard",
                                    FileExtension = "Raw",
                                    FileDateTime = DateTime.Now,
                                    FileSize = rowView.Photo.Length,
                                    Content = rowView.Photo,
                                    ObjectId = new Guid(rowId.Value.ToString()),
                                    ObjectName = "PasswordPin",
                                };

                                ds.InsertRow<Attachment>(photo);

                            }
                        }

                        if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new StatusEvent($"Eintrag '{titel}' neu erstellt. Bereit: {this.RowCount} Einträge"));
                        }
                    }

                    this.PasswordsTabControl.Items.Remove(tabItem);
                    this.OnFilterButtonClicked(this.FilterValue);
                }
                else if (result == MessageBoxResult.Cancel)
                {
                    this.PasswordsTabControl.Items.Remove(tabItem);
                }
            }
        }
        #endregion Save Models and Close Tab

        private DrawingImage CreateDrawingImageFromString(string typ)
        {
            return (DrawingImage)XamlReader.Parse(GetIconText(typ));
        }

        private string GetIconText(string typ)
        {
            string iconText = string.Empty;

            if (typ == "W")
            {
                iconText = @"
                <DrawingImage
                    xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                    <DrawingImage.Drawing>
                        <GeometryDrawing Brush = ""Green"" Geometry = ""M 0,0 L 16,0 16,16 0,16 Z"" />
                    </DrawingImage.Drawing>
                </DrawingImage>";
            }
            else if (typ == "PI")
            {
                iconText = @"
                <DrawingImage
                    xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                    <DrawingImage.Drawing>
                        <GeometryDrawing Brush = ""Blue"" Geometry = ""M 0,0 L 16,0 16,16 0,16 Z"" />
                    </DrawingImage.Drawing>
                </DrawingImage>";
            }
            else if (typ == "PA")
            {
                iconText = @"
                <DrawingImage
                    xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                    <DrawingImage.Drawing>
                        <GeometryDrawing Brush = ""Orange"" Geometry = ""M 0,0 L 16,0 16,16 0,16 Z"" />
                    </DrawingImage.Drawing>
                </DrawingImage>";
            }
            else if (typ == "L")
            {
                iconText = @"
                <DrawingImage
                    xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                    <DrawingImage.Drawing>
                        <GeometryDrawing Brush = ""Yellow"" Geometry = ""M 0,0 L 16,0 16,16 0,16 Z"" />
                    </DrawingImage.Drawing>
                </DrawingImage>";
            }
            else
            {
                iconText = @"
                <DrawingImage
                    xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                    <DrawingImage.Drawing>
                        <GeometryDrawing Brush = ""Black"" Geometry = ""M 0,0 L 16,0 16,16 0,16 Z"" />
                    </DrawingImage.Drawing>
                </DrawingImage>";
            }

            return iconText;
        }
    }
}
