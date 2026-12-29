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
    using System.Diagnostics;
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
            this.ContextMenuCommand = new CommandBase(commandParam => this.OnContextMenu(commandParam), () => true);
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

        private void OnContextMenu(object commandParam)
        {
            if (commandParam is not ContextMenuCommandArgs args)
            {
                return;
            }

            if (args.IsWebColumn)
            {
                args.ContextMenu.Items.Clear();
                var openItem = new MenuItem
                {
                    Header = "URL öffnen",
                    Command = new RelayCommand(() =>
                    {
                        if (TryNormalizeUrl(args.WebUrl, out Uri uri))
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = uri.AbsoluteUri,
                                UseShellExecute = true
                            });
                        }
                    })
                };

                var copyItem = new MenuItem
                {
                    Header = "URL kopieren",
                    Command = new RelayCommand(() =>
                    {
                        Clipboard.SetText(args.WebUrl!);
                    })
                };

                args.ContextMenu.Items.Add(openItem);
                args.ContextMenu.Items.Add(copyItem);
            }
            else
            {
                // Hier bleibt deine bisherige Menüerzeugung erhalten.
            }
        }


        #region Properties
        public CommandBase GoBackCommand { get; private set; }
        public CommandBase ContextMenuCommand { get; private set; }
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
                MessageBoxResult result = Message.Question($"Wollen Sie den Eintrag '{titel}' löschen?", "Eintrag löschen");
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

                                    List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE UPPER(ObjectId) = '{rowId.ToString().ToUpper()}'").Get().Result;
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

                                    int countUpdate = ds.Connection.RecordSet<int>($"SELECT COUNT(*) FROM TAB_Attachment WHERE UPPER(ObjectId) ='{rowId.ToString().ToUpper()}'").Get().Result;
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
                                        List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE UPPER(ObjectId) = '{rowId.ToString().ToUpper()}'").Get().Result;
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

                                    List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE UPPER(ObjectId) = '{rowId.ToString().ToUpper()}'").Get().Result;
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

                                    if (rowView.Photo != null)
                                    {
                                        List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE UPPER(ObjectId) = '{rowId.ToString().ToUpper()}'").Get().Result;
                                        if (photo != null && photo.Any() == true)
                                        {
                                            ds.DeleteRows<Attachment>(photo[0]);
                                        }
                                    }

                                    int countUpdate = ds.Connection.RecordSet<int>($"SELECT COUNT(*) FROM TAB_Attachment WHERE UPPER(ObjectId)='{rowId.ToString().ToUpper()}'").Get().Result;
                                    if (countUpdate == 0)
                                    {
                                        InfoBoxNET.Model.Attachment photo = new()
                                        {
                                            Filename = "Clipboard",
                                            FileExtension = "Raw",
                                            FileDateTime = DateTime.Now,
                                            FileSize = rowView.Photo.Length,
                                            Content = rowView.Photo,
                                            ObjectId = new Guid(rowId.Value.ToString().ToUpper()),
                                            ObjectName = nameof(PasswordPin),
                                        };

                                        ds.InsertRow<Attachment>(photo);
                                    }
                                    else
                                    {
                                        List<Attachment> photo = ds.Connection.RecordSet<List<Attachment>>($"SELECT * FROM TAB_Attachment WHERE UPPER(ObjectId) = '{rowId.ToString().ToUpper()}'").Get().Result;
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
            else if (typ == "PH")
            {
                iconText = @"
                    <DrawingImage 
                    xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                    <DrawingImage.Drawing>
                        <DrawingGroup>
                            <DrawingGroup.Transform>
                                <ScaleTransform ScaleX=""0.25"" ScaleY=""0.25"" />
                            </DrawingGroup.Transform>

                            <GeometryDrawing Brush=""#FFFBE7B7"" Geometry=""F1M234.049,184.229L0,184.229 0,0 234.049,0 234.049,184.229z"" />
                            <GeometryDrawing Brush=""#FF85CCE3"" Geometry=""F1M207.654,159.371L26.395,159.371 26.395,24.857 207.654,24.857 207.654,159.371z"" />
                            <GeometryDrawing Brush=""#FFFCC943"" Geometry=""F1M194.775,49.528C194.775,50.086 187.536,50.345 187.49,50.892 187.446,51.448 194.544,52.882 194.454,53.424 194.364,53.973 187.181,53.04 187.046,53.574 186.91,54.113 193.674,56.701 193.495,57.222 193.314,57.748 186.387,55.636 186.166,56.141 185.942,56.649 192.184,60.322 191.921,60.808 191.656,61.295 185.172,58.068 184.869,58.531 184.566,58.995 190.117,63.646 189.777,64.081 189.438,64.518 183.571,60.271 183.196,60.677 182.821,61.084 187.536,66.582 187.129,66.957 186.723,67.332 181.63,62.182 181.193,62.522 180.758,62.862 184.509,69.058 184.045,69.36 183.583,69.663 179.406,63.747 178.917,64.011 178.433,64.275 181.113,71.004 180.604,71.227 180.099,71.448 176.957,64.924 176.432,65.104 175.91,65.283 177.438,72.362 176.9,72.499 176.366,72.633 174.35,65.677 173.8,65.769 173.257,65.858 173.594,73.093 173.038,73.139 172.49,73.183 171.643,65.991 171.084,65.991 170.525,65.991 169.678,73.183 169.132,73.139 168.576,73.093 168.911,65.858 168.37,65.769 167.82,65.677 165.803,72.633 165.27,72.499 164.73,72.362 166.259,65.283 165.736,65.104 165.211,64.924 162.069,71.447 161.565,71.227 161.056,71.003 163.734,64.274 163.25,64.011 162.763,63.747 158.585,69.663 158.123,69.36 157.659,69.057 161.41,62.861 160.975,62.521 160.538,62.182 155.444,67.331 155.038,66.956 154.632,66.582 159.347,61.084 158.971,60.676 158.597,60.27 152.73,64.517 152.391,64.081 152.051,63.645 157.602,58.993 157.298,58.53 156.996,58.067 150.512,61.294 150.248,60.807 149.984,60.322 156.226,56.649 156.003,56.141 155.78,55.636 148.854,57.747 148.673,57.222 148.494,56.701 155.258,54.112 155.122,53.573 154.986,53.04 147.805,53.973 147.714,53.424 147.624,52.882 154.723,51.448 154.677,50.892 154.634,50.345 147.395,50.086 147.395,49.528 147.395,48.969 154.634,48.711 154.677,48.164 154.723,47.609 147.624,46.174 147.714,45.632 147.805,45.082 154.986,46.016 155.122,45.482 155.258,44.943 148.494,42.355 148.673,41.834 148.854,41.308 155.781,43.419 156.004,42.915 156.227,42.407 149.984,38.733 150.249,38.248 150.512,37.76 156.997,40.987 157.298,40.525 157.602,40.062 152.051,35.411 152.391,34.974 152.731,34.538 158.598,38.785 158.972,38.379 159.347,37.971 154.632,32.473 155.039,32.099 155.446,31.724 160.538,36.875 160.975,36.534 161.41,36.194 157.66,29.998 158.124,29.695 158.586,29.392 162.764,35.309 163.25,35.044 163.734,34.781 161.057,28.052 161.565,27.83 162.069,27.607 165.211,34.133 165.736,33.952 166.259,33.773 164.73,26.694 165.27,26.557 165.803,26.423 167.82,33.378 168.37,33.288 168.913,33.198 168.576,25.962 169.132,25.918 169.678,25.873 170.525,33.065 171.084,33.065 171.643,33.065 172.49,25.872 173.038,25.917 173.594,25.962 173.257,33.198 173.8,33.288 174.35,33.378 176.366,26.423 176.9,26.557 177.438,26.694 175.91,33.773 176.432,33.953 176.958,34.133 180.099,27.607 180.604,27.83 181.113,28.053 178.434,34.781 178.92,35.044 179.406,35.309 183.584,29.393 184.046,29.696 184.509,29.999 180.758,36.195 181.194,36.535 181.631,36.875 186.723,31.725 187.129,32.099 187.536,32.474 182.822,37.972 183.196,38.379 183.572,38.786 189.438,34.539 189.779,34.975 190.119,35.411 184.566,40.063 184.871,40.526 185.173,40.988 191.656,37.761 191.921,38.249 192.184,38.734 185.942,42.407 186.166,42.916 186.387,43.419 193.316,41.309 193.495,41.834 193.676,42.355 186.91,44.944 187.048,45.483 187.181,46.017 194.364,45.082 194.454,45.632 194.544,46.174 187.446,47.609 187.49,48.164 187.536,48.711 194.775,48.969 194.775,49.528z"" />
                            <GeometryDrawing Brush=""#FFE8E8E9"" Geometry=""F1M169.101,58.202C167.151,58.202 165.337,58.725 163.81,59.625 160.023,54.636 153.814,51.381 146.791,51.381 136.024,51.381 127.164,59.028 126.032,68.852 119.437,69.262 114.221,74.425 114.221,80.738 114.221,87.319 119.888,92.654 126.879,92.654 130.88,92.654 134.444,90.905 136.764,88.177 139.74,89.709 143.157,90.581 146.791,90.581 156.434,90.581 164.543,84.449 166.948,76.114 167.642,76.256 168.361,76.335 169.101,76.335 174.537,76.335 178.944,72.275 178.944,67.268 178.944,62.261 174.537,58.202 169.101,58.202z"" />
                            <GeometryDrawing Brush=""#FFE9EEF1"" Geometry=""F1M171.4,68.822C163.311,68.822 156.535,73.573 154.74,79.958 153.141,79.624 151.439,79.443 149.672,79.443 140.374,79.443 132.836,84.431 132.836,90.582 132.836,96.733 140.374,101.721 149.672,101.721 155.737,101.721 161.05,99.599 164.015,96.418 166.251,97.325 168.756,97.833 171.4,97.833 180.859,97.833 188.529,91.339 188.529,83.327 188.529,75.316 180.859,68.822 171.4,68.822z"" />
                            <GeometryDrawing Brush=""#FFABBB00"" Geometry=""F1M157.658,129.921C131.513,139.108 122.324,111.547 80.631,108.976 53.886,107.327 35.879,114.664 26.395,120.14L26.395,159.371 207.654,159.371 207.654,111.596C191.459,117.656,171.286,125.133,157.658,129.921z"" />
                            <GeometryDrawing Brush=""#FFE8E8E9"" Geometry=""F1M77.259,40.764C76.189,40.764 75.194,41.051 74.354,41.545 72.277,38.807 68.869,37.02 65.013,37.02 59.104,37.02 54.239,41.218 53.618,46.611 49.998,46.835 47.134,49.67 47.134,53.134 47.134,56.747 50.245,59.676 54.083,59.676 56.279,59.676 58.235,58.716 59.509,57.218 61.143,58.059 63.018,58.538 65.013,58.538 70.306,58.538 74.758,55.171 76.078,50.597 76.458,50.674 76.853,50.717 77.259,50.717 80.243,50.717 82.663,48.49 82.663,45.741 82.663,42.992 80.243,40.764 77.259,40.764z"" />
                            <GeometryDrawing Brush=""#FFE9EEF1"" Geometry=""F1M78.522,46.594C74.081,46.594 70.362,49.202 69.376,52.706 68.499,52.523 67.564,52.424 66.595,52.424 61.491,52.424 57.353,55.162 57.353,58.539 57.353,61.915 61.491,64.653 66.595,64.653 69.924,64.653 72.84,63.488 74.467,61.742 75.695,62.24 77.07,62.519 78.522,62.519 83.714,62.519 87.924,58.954 87.924,54.557 87.924,50.158 83.714,46.594 78.522,46.594z"" />

                        </DrawingGroup>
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

        private static bool TryNormalizeUrl(string input, out Uri uri)
        {
            uri = null;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            input = input.Trim();

            // Falls kein Schema vorhanden ist, HTTPS ergänzen.
            if (!input.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !input.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                input = $"https://{input}";
            }

            return Uri.TryCreate(input, UriKind.Absolute, out uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp ||
                    uri.Scheme == Uri.UriSchemeHttps) &&
                   !string.IsNullOrWhiteSpace(uri.Host);
        }
    }
}
