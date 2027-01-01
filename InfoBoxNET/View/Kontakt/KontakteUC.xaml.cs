namespace InfoBoxNET.View
{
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
    using InfoBoxNET.Data;
    using InfoBoxNET.Model;
    using InfoBoxNET.View.Kontakt;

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
            this.ContextMenuCommand = new CommandBase(commandParam => this.OnContextMenu(commandParam), () => true);
            this.AddEntryCommand = new CommandBase(commandParam => this.OnAddEntry(commandParam), () => true);
            this.DeleteEntryCommand = new CommandBase(commandParam => this.OnDeleteEntry(commandParam), () => true);
            this.ExportCommand = new CommandBase(commandParam => this.OnExportExcel(commandParam), () => true);
            this.PrintCommand = new CommandBase(commandParam => this.OnPrint(commandParam), () => true);
            this.ImpExportKontakteCommand = new CommandBase(commandParam => this.OnImportExport(commandParam), () => true);
            this.DoubleClickEntryCommand = new CommandBase(commandParam => this.OnDoubleClickEntry(commandParam), () => true);
            this.SelectEntryCommand = new CommandBase(commandParam => this.OnSelectEntry(commandParam), () => true);
            this.SelectionTabChangedCommand = new CommandBase(commandParam => this.OnSelectionTabChanged(commandParam), () => true);
            this.CloseTabCommand = new CommandBase(commandParam => this.OnCloseTab(commandParam), () => true);

            this.CurrentCtorArgs = args;
            this.DataContext = this;
        }

        #region Properties
        public CommandBase GoBackCommand { get; private set; }
        public CommandBase ContextMenuCommand { get; private set; }
        public CommandBase AddEntryCommand { get; private set; }
        public CommandBase DeleteEntryCommand { get; private set; }
        public CommandBase ExportCommand { get; private set; }
        public CommandBase PrintCommand { get; private set; }
        public CommandBase ImpExportKontakteCommand { get; private set; }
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

        private void OnContextMenu(object commandParam)
        {
            if (commandParam is not ContextMenuCommandArgs args)
            {
                return;
            }

            if (args.IsWebColumn)
            {
                args.ContextMenu.Items.Clear();

                var imageCopy = new Image
                {
                    Source = CreateDrawingImageFromString(IconTyp.Copy),
                    Width = 20,
                    Height = 20,
                    Stretch = Stretch.Uniform
                };

                var imageUrl = new Image
                {
                    Source = CreateDrawingImageFromString(IconTyp.Url),
                    Width = 16,
                    Height = 16,
                    Stretch = Stretch.Uniform
                };

                var copyItem = new MenuItem
                {
                    Icon = imageCopy,
                    Header = "URL kopieren",
                    Command = new RelayCommand(() =>
                    {
                        Clipboard.SetText(args.WebUrl!);
                    })
                };

                var openItem = new MenuItem
                {
                    Icon = imageUrl,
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

                args.ContextMenu.Items.Add(copyItem);
                args.ContextMenu.Items.Add(openItem);
            }
            else if (args.IsMailColumn)
            {
                args.ContextMenu.Items.Clear();
                string email = args.EmailAddress!;

                var imageCopy = new Image
                {
                    Source = CreateDrawingImageFromString(IconTyp.Copy),
                    Width = 20,
                    Height = 20,
                    Stretch = Stretch.Uniform
                };

                var imageMail = new Image
                {
                    Source = CreateDrawingImageFromString(IconTyp.Mail),
                    Width = 16,
                    Height = 16,
                    Stretch = Stretch.Uniform
                };

                var copyItem = new MenuItem
                {
                    Icon = imageCopy,
                    Header = "E-Mail-Adresse kopieren",
                    Command = new RelayCommand(() =>
                    {
                        Clipboard.SetText(email);
                    })
                };

                var sendItem = new MenuItem
                {
                    Icon = imageMail,
                    Header = "E-Mail schreiben",
                    Command = new RelayCommand(() =>
                    {
                        if (System.Net.Mail.MailAddress.TryCreate(
                                email,
                                out var mailAddress))
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = $"mailto:{mailAddress.Address}",
                                UseShellExecute = true
                            });
                        }
                    })
                };

                args.ContextMenu.Items.Add(copyItem);
                args.ContextMenu.Items.Add(sendItem);

                return;
            }
            else
            {
                // Hier bleibt deine bisherige Menüerzeugung erhalten.
            }
        }

        private async void OnAddEntry(object commandParam)
        {
            if (commandParam != null && commandParam is CommandButtons button && button == CommandButtons.AddEntry)
            {
                this.IsLoadingDetail = Visibility.Collapsed;

                AdvancedTabItem kontaktTab = new AdvancedTabItem()
                {
                    Header = "Eintrag [Neu]",
                    HeaderImage = CreateDrawingImageFromString(IconTyp.Kontakt),
                };

                kontaktTab.Name = CommandButtons.KontaktOverview.ToString();
                bool isTabFound = this.KontakteTabControl.Items.OfType<AdvancedTabItem>().Any(tab => tab.Header?.ToString() == kontaktTab.Header.ToString());
                if (isTabFound == false)
                {
                    Kontakte kontakt = new Kontakte
                    {
                        Id = ID.NewID().ToGuid(),
                        Anrede = string.Empty,
                        CreatedBy = Environment.UserName,
                        CreatedOn = DateTime.Now,
                    };

                    kontaktTab.Content = new KontaktDetailUC(kontakt, DataRowAction.Add);
                    this.KontakteTabControl.Items.Add(kontaktTab);

                    if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                    {
                        await App.EventAgg.PublishAsync(new StatusEvent($"Bereit"));
                    }
                }

                this.KontakteTabControl.SelectedItem = kontaktTab;
            }
        }

        private async void OnDoubleClickEntry(object commandParam)
        {
            if (commandParam != null && commandParam is DataRowView kontakte)
            {
                this.IsLoadingDetail = Visibility.Collapsed;
                AdvancedTabItem kontaktTab = new AdvancedTabItem()
                {
                    Header = $"Eintrag [{kontakte["Nachname1"]}]",
                    HeaderImage = CreateDrawingImageFromString(IconTyp.Kontakt),
                };

                kontaktTab.Name = CommandButtons.KontaktOverview.ToString();
                bool isTabFound = this.KontakteTabControl.Items.OfType<AdvancedTabItem>().Any(tab => tab.Header?.ToString() == kontaktTab.Header.ToString());
                if (isTabFound == false)
                {
                    Kontakte kontakt = this.CurrentSelectedItem.ToModel<Kontakte>();
                    kontaktTab.Content = new KontaktDetailUC(kontakt, DataRowAction.Change);
                    this.KontakteTabControl.Items.Add(kontaktTab);

                    if (App.EventAgg.IsSubscription<StatusEvent>() == true)
                    {
                        await App.EventAgg.PublishAsync(new StatusEvent($"Bereit"));
                    }
                }

                this.KontakteTabControl.SelectedItem = kontaktTab;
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
                if (this.RowCount == 0)
                {
                    this.Message.Hinweis("Excel Export", "Keine Daten zum exportieren vorhanden.");
                    return;
                }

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
                if (this.RowCount == 0)
                {
                    this.Message.Hinweis("Drucken", "Keine Daten zum drucken vorhanden.");
                    return;
                }

                ChangeViewEventArgs args = new();
                args.MenuButton = CommandButtons.PrintDocument;
                args.FromPage = CommandButtons.KontaktOverview;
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
                ChangeViewEventArgs args = new();
                args.MenuButton = CommandButtons.ImportExportKontakte;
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

        private bool ModelValidationKontakt(Inventars rowView, out string errorMessage)
        {
            errorMessage = string.Empty;

            return true;
        }

        private DrawingImage CreateDrawingImageFromString(IconTyp iconTyp)
        {
            return (DrawingImage)XamlReader.Parse(GetIconText(iconTyp));
        }

        private string GetIconText(IconTyp iconTyp)
        {
            string iconText = string.Empty;

            if (iconTyp == IconTyp.Kontakt)
            {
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
            }
            else if (iconTyp == IconTyp.Copy)
            {
                iconText = @"<DrawingImage
                            xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                        <DrawingImage.Drawing>
                            <DrawingGroup>
                                <DrawingGroup.Transform>
                                    <ScaleTransform ScaleX=""4"" ScaleY=""4"" />
                                </DrawingGroup.Transform>

                                <GeometryDrawing Brush=""#202020"" Geometry=""M4.00029 4.08525L4 10.5C4 11.8255 5.03154 12.91 6.33562 12.9947L6.5 13L10.9144 13.0007C10.7083 13.5829 10.1528 14 9.5 14H6C4.34315 14 3 12.6569 3 11V5.5C3 4.84678 3.41754 4.29109 4.00029 4.08525ZM11.5 2C12.3284 2 13 2.67157 13 3.5V10.5C13 11.3284 12.3284 12 11.5 12H6.5C5.67157 12 5 11.3284 5 10.5V3.5C5 2.67157 5.67157 2 6.5 2H11.5ZM11.5 3H6.5C6.22386 3 6 3.22386 6 3.5V10.5C6 10.7761 6.22386 11 6.5 11H11.5C11.7761 11 12 10.7761 12 10.5V3.5C12 3.22386 11.7761 3 11.5 3Z"" />

                            </DrawingGroup>
                        </DrawingImage.Drawing>
                    </DrawingImage>";

            }
            else if (iconTyp == IconTyp.Mail)
            {
                iconText = @"<DrawingImage
                            xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                        <DrawingImage.Drawing>
                            <DrawingGroup>
                                <DrawingGroup.Transform>
                                    <ScaleTransform ScaleX=""4"" ScaleY=""4"" />
                                </DrawingGroup.Transform>

                                <GeometryDrawing Brush=""#202020"" Geometry=""M2 8.25736V4C2 2.89543 2.89543 2 4 2H12C13.1046 2 14 2.89543 14 4V10C14 11.1046 13.1046 12 12 12H7.97214C7.93394 11.6584 7.85679 11.3229 7.74264 11H12C12.5523 11 13 10.5523 13 10V5.87562L8.23715 8.44024C8.08916 8.51992 7.91104 8.51992 7.76305 8.44024L3 5.87552V8.02786C2.8736 8.042 2.74752 8.06152 2.6221 8.08647C2.41005 8.12865 2.2022 8.18587 2 8.25736ZM12 3H4C3.44772 3 3 3.44772 3 4V4.73976L8.0001 7.43212L13 4.73987V4C13 3.44772 12.5523 3 12 3Z"" />
                                <GeometryDrawing Brush=""#202020"" Geometry=""M3.50004 9C4.4283 9 5.31854 9.36875 5.97492 10.0251C6.63129 10.6815 7.00004 11.5717 7.00004 12.5C7.03339 12.9447 6.89063 13.3848 6.60256 13.7252C6.31448 14.0657 5.90416 14.2793 5.46004 14.32C5.28133 14.3277 5.10352 14.2906 4.94283 14.212C4.78214 14.1334 4.64367 14.0158 4.54004 13.87C4.40798 14.0138 4.24713 14.1282 4.06794 14.2057C3.88876 14.2832 3.69527 14.3222 3.50004 14.32C3.27793 14.3057 3.06098 14.2467 2.86218 14.1466C2.66338 14.0465 2.48682 13.9074 2.34305 13.7375C2.19928 13.5675 2.09125 13.3704 2.02545 13.1578C1.95964 12.9451 1.93739 12.7214 1.96004 12.5C1.93739 12.2786 1.95964 12.0549 2.02545 11.8422C2.09125 11.6296 2.19928 11.4325 2.34305 11.2625C2.48682 11.0926 2.66338 10.9535 2.86218 10.8534C3.06098 10.7533 3.27793 10.6943 3.50004 10.68C3.76687 10.6776 4.02882 10.7515 4.25504 10.893C4.29844 10.8168 4.36462 10.756 4.44428 10.7193C4.52395 10.6826 4.61311 10.6718 4.69926 10.6883C4.7854 10.7049 4.8642 10.748 4.9246 10.8116C4.985 10.8752 5.02397 10.9561 5.03604 11.043V11.1V12.5C5.03604 13.2 5.19304 13.48 5.45604 13.48C5.80804 13.48 6.15604 13.075 6.15604 12.5C6.15564 11.9465 5.98246 11.407 5.66068 10.9566C5.33889 10.5063 4.88455 10.1677 4.36105 9.98795C3.83756 9.80824 3.27102 9.79644 2.74049 9.95419C2.20996 10.1119 1.74192 10.4314 1.40165 10.8679C1.06139 11.3044 0.86589 11.8363 0.842432 12.3893C0.818973 12.9423 0.968727 13.4888 1.2708 13.9526C1.57287 14.4164 2.01218 14.7743 2.52744 14.9764C3.0427 15.1785 3.60821 15.2147 4.14504 15.08L4.30104 15.036L4.41504 15C4.51473 14.9644 4.62418 14.9677 4.7215 15.0094C4.81883 15.051 4.89684 15.1278 4.93994 15.2245C4.98303 15.3212 4.98803 15.4306 4.95394 15.5308C4.91984 15.631 4.84916 15.7147 4.75604 15.765L4.70304 15.789L4.56004 15.838C4.07906 15.9897 3.57098 16.0356 3.0706 15.9726C2.57021 15.9096 2.08935 15.7393 1.66093 15.4732C1.23251 15.2071 0.866658 14.8516 0.58842 14.4309C0.310182 14.0103 0.126134 13.5345 0.048878 13.0361C-0.0283781 12.5378 0.00298266 12.0286 0.140813 11.5435C0.278644 11.0583 0.519688 10.6087 0.847441 10.2254C1.17519 9.8421 1.58191 9.53415 2.03975 9.32265C2.49758 9.11115 2.99572 9.00108 3.50004 9V9ZM3.50004 11.52C3.09504 11.52 2.80004 11.942 2.80004 12.5C2.80004 13.058 3.09504 13.48 3.50004 13.48C3.90504 13.48 4.20004 13.058 4.20004 12.5C4.20004 11.942 3.90504 11.52 3.50004 11.52Z"" />

                            </DrawingGroup>
                        </DrawingImage.Drawing>
                    </DrawingImage>
                    ";
            }
            else if (iconTyp == IconTyp.Url)
            {
                iconText = @"<DrawingImage 
                    xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                        <DrawingImage.Drawing>
                            <DrawingGroup>
                                <DrawingGroup.Transform>
                                    <ScaleTransform ScaleX=""4"" ScaleY=""4"" />
                                </DrawingGroup.Transform>

                                <GeometryDrawing Brush=""#006CBF"" Geometry=""M8 14C11.3137 14 14 11.3137 14 8C14 4.68629 11.3137 2 8 2C4.68629 2 2 4.68629 2 8C2 11.3137 4.68629 14 8 14ZM8 3C8.37372 3 8.87543 3.35608 9.31258 4.31781C9.4073 4.52619 9.49448 4.75446 9.57265 5H6.42735C6.50552 4.75446 6.5927 4.52619 6.68742 4.31781C7.12457 3.35608 7.62628 3 8 3ZM5.77705 3.90401C5.62614 4.23601 5.49428 4.6038 5.38411 5H3.99963C4.52341 4.30269 5.22525 3.74677 6.03766 3.39978C5.94287 3.56117 5.85596 3.7304 5.77705 3.90401ZM5.16299 6C5.05694 6.6275 5 7.30146 5 8C5 8.69854 5.05694 9.3725 5.16299 10H3.41604C3.14845 9.38754 3 8.7111 3 8C3 7.2889 3.14845 6.61246 3.41604 6H5.16299ZM5.38411 11C5.49428 11.3962 5.62614 11.764 5.77705 12.096C5.85596 12.2696 5.94287 12.4388 6.03766 12.6002C5.22525 12.2532 4.52341 11.6973 3.99963 11H5.38411ZM6.42735 11H9.57265C9.49448 11.2455 9.4073 11.4738 9.31258 11.6822C8.87543 12.6439 8.37372 13 8 13C7.62628 13 7.12457 12.6439 6.68742 11.6822C6.5927 11.4738 6.50552 11.2455 6.42735 11ZM9.82134 10H6.17866C6.06438 9.3892 6 8.71396 6 8C6 7.28604 6.06438 6.6108 6.17866 6H9.82134C9.93562 6.6108 10 7.28604 10 8C10 8.71396 9.93562 9.3892 9.82134 10ZM10.6159 11H12.0004C11.4766 11.6973 10.7747 12.2532 9.96234 12.6002C10.0571 12.4388 10.144 12.2696 10.2229 12.096C10.3739 11.764 10.5057 11.3962 10.6159 11ZM12.584 10H10.837C10.9431 9.3725 11 8.69854 11 8C11 7.30146 10.9431 6.6275 10.837 6H12.584C12.8516 6.61246 13 7.2889 13 8C13 8.7111 12.8516 9.38754 12.584 10ZM9.96234 3.39978C10.7747 3.74677 11.4766 4.30269 12.0004 5H10.6159C10.5057 4.6038 10.3739 4.23601 10.2229 3.90401C10.144 3.7304 10.0571 3.56117 9.96234 3.39978Z"" />

                            </DrawingGroup>
                        </DrawingImage.Drawing>
                    </DrawingImage>
                    ";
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

        private enum IconTyp
        {
            Kontakt = 1,
            Url = 2,
            Copy = 3,
            Mail = 4
        }
    }
}

