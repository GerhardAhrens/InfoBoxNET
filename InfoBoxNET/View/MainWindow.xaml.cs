namespace InfoBoxNET
{
    using System.ComponentModel;
    using System.IO;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;

    using InfoBoxNET.Core;
    using InfoBoxNET.View;

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : WindowBase
    {
        public MainWindow()
        {
            this.InitializeComponent();
            WeakEventManager<WindowBase, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);
            WeakEventManager<WindowBase, CancelEventArgs>.AddHandler(this, "Closing", this.OnWindowClosing);

            this.StatusBarAccountCommand = new CommandBase(commandParam => this.OnStatusBarCommand(commandParam), () => true);
            this.StatusBarDatasourceCommand = new CommandBase(commandParam => this.OnStatusBarCommand(commandParam), () => true);

            this.SetVectorIcon("IconApplicationLogo", 64);
            this.WindowTitel = LocalizationValue.Get("WindowsTitelZeile");

            this.RegisterFactory();

            this.DataContext = this;
        }

        #region Properties
        public CommandBase StatusBarAccountCommand { get; private set; }
        public CommandBase StatusBarDatasourceCommand { get; private set; }

        public string WindowTitel
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public System.Windows.Controls.UserControl WorkContent
        {
            get { return base.GetValue<System.Windows.Controls.UserControl>(); }
            set { base.SetValue(value); }
        }

        private MessageBase Message { get; } = new MessageBase();
        #endregion Properties

        #region Windows Events
        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            App.EventAgg.Subscribe<ChangeViewEventArgs>(async (evt, ct) => this.ChangeControl(evt));
            App.EventAgg.Subscribe<StatusEvent>(async (evt, ct) => this.OnUpdateStatusBar(evt));
            App.EventAgg.Subscribe<WindowsTitelEvent>(async (evt, ct) => this.OnUpdateWindowTitel(evt));


            this.ConfigurationStatusInfoBar();

            ChangeViewEventArgs args = new();
            args.MenuButton = CommandButtons.Home;
            args.FromPage = CommandButtons.Home;
            this.ChangeControl(args);
        }

        private void OnUpdateStatusBar(StatusEvent evt)
        {
            StatusBar.SetNotification(evt.Notification);
        }

        private void OnUpdateWindowTitel(WindowsTitelEvent evt)
        {
            if (string.IsNullOrEmpty(evt.DialogTitel) == true)
            {
                this.WindowTitel = $"{LocalizationValue.Get("WindowsTitelZeile")} ({base.ApplicationVersion})";
                return;
            }
            else
            {
                this.WindowTitel = $"{LocalizationValue.Get("WindowsTitelZeile")} ({base.ApplicationVersion}) [{evt.DialogTitel}]";
            }
        }

        private void ConfigurationStatusInfoBar()
        {
            #region Test Visibility
            this.StatusBar.Rights.Show(false);
            this.StatusBar.Datasource.Show(true);
            #endregion Test Visibility

            #region Lange Text in Notification
            //this.StatusBar.SetNotification("Dies ist eine sehr lange Meldung welche den gesamten freien Platz innerhalb der StatusInfoBar ausfüllen sollte. Danach muss der Text automatisch mit Ellipsis abgeschnitten werden.");
            #endregion Lange Text in Notification

            #region Test Text
            //this.StatusBar.Rights.Text = "Benutzerrechte";
            //this.StatusBar.Date.Text = System.DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            this.StatusBar.Datasource.Text = Path.GetFileName(App.Settings.DatabasePath);
            #endregion Test Text

            #region Test Farben
            //this.StatusBar.Account.SetColors(Brushes.Green, Brushes.AliceBlue);
            #endregion Test Farben

            #region Command
            this.StatusBar.Account.Command = this.StatusBarAccountCommand;
            this.StatusBar.Datasource.Command = this.StatusBarDatasourceCommand;

            #endregion Command

            #region Auto Timer
            this.StatusBar.AutoUpdateDateTime = true;
            #endregion Auto Timer
        }

        private void OnCloseApplication(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void OnQuit()
        {
            this.Close();
        }

        private void OnWindowClosing(object sender, CancelEventArgs e)
        {
            e.Cancel = false;

            // Beim Neustart den regulären Closing-Code überspringen
            if (App.IsRestarting)
            {
                return;
            }

            MessageBoxResult msgYN;
            if (App.Settings.FrageExit == true)
            {
                msgYN = this.Message.AppExitMessage();
                if (msgYN == MessageBoxResult.Yes)
                {
                    App.ApplicationExit();
                }
                else
                {
                    e.Cancel = true;
                }
            }
            else
            {
                e.Cancel = false;
            }
        }

        #endregion Windows Events

        #region Command Events
        private void OnStatusBarCommand(object commandParam)
        {
            if (commandParam is StatusInfoBarItem item && item.ItemType == StatusItemType.Account)
            {
                string accountText = item.Text;
                this.Message.Hinweis("StatusBar", $"Aktueller Benutzer: {item.ItemType} => {accountText}");
            }
            else if (commandParam is StatusInfoBarItem itemDB && itemDB.ItemType == StatusItemType.Datasource)
            {
                string databaseText = App.Settings.DatabasePath;
                this.Message.Hinweis("StatusBar", $"Datenquelle: {itemDB.ItemType} => {databaseText}");
            }
        }
        #endregion Command Events

        #region Event Aggregator Handler

        private async void ChangeControl(ChangeViewEventArgs commandParam)
        {
            try
            {
                this.Dispatcher.Invoke(() => Mouse.OverrideCursor = Cursors.Wait);

                if (commandParam != null && commandParam.MenuButton is CommandButtons button)
                {
                    if (button == CommandButtons.AppQuit)
                    {
                        this.OnQuit();
                    }
                    else if (button.In(CommandButtons.Passwords, CommandButtons.ImportExportPasswords, CommandButtons.PrintDocument))
                    {
                        if (App.EventAgg.IsSubscription<WindowsTitelEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new WindowsTitelEvent(button.ToDescription()));
                        }

                        this.WorkContent = null;
                        this.WorkContent = (UserControl)Factory.Get<UserControlBase, CommandButtons>((CommandButtons)commandParam.MenuButton, commandParam);
                    }
                    else if (button.In(CommandButtons.InventarOverview, CommandButtons.ImportExportInventar))
                    {
                        if (App.EventAgg.IsSubscription<WindowsTitelEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new WindowsTitelEvent(button.ToDescription()));
                        }

                        this.WorkContent = null;
                        this.WorkContent = (UserControl)Factory.Get<UserControlBase, CommandButtons>((CommandButtons)commandParam.MenuButton, commandParam);
                    }
                    else if (button.In(CommandButtons.KontaktOverview, CommandButtons.ExportKontakt, CommandButtons.ImportExportKontakte, CommandButtons.PrintKontaktDocument, CommandButtons.ImportExportKontakte))
                    {
                        if (App.EventAgg.IsSubscription<WindowsTitelEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new WindowsTitelEvent(button.ToDescription()));
                        }

                        this.WorkContent = null;
                        this.WorkContent = (UserControl)Factory.Get<UserControlBase, CommandButtons>((CommandButtons)commandParam.MenuButton, commandParam);
                    }
                    else if (button.In(CommandButtons.DokumentOverview))
                    {
                        if (App.EventAgg.IsSubscription<WindowsTitelEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new WindowsTitelEvent(button.ToDescription()));
                        }

                        this.WorkContent = null;
                        this.WorkContent = (UserControl)Factory.Get<UserControlBase, CommandButtons>((CommandButtons)commandParam.MenuButton, commandParam);
                    }
                    else if (button.In(CommandButtons.CatPasswordGroup, CommandButtons.CatInventoryTypes, CommandButtons.CatKeywords,CommandButtons.CatVerkaefer, CommandButtons.CatKontaktTyp, CommandButtons.CatDokumentTyp))
                    {
                        if (App.EventAgg.IsSubscription<WindowsTitelEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new WindowsTitelEvent(button.ToDescription()));
                        }

                        this.WorkContent = null;
                        this.WorkContent = (UserControl)Factory.Get<UserControlBase, CommandButtons>((CommandButtons)commandParam.MenuButton, commandParam);
                    }
                    else if (button.In(CommandButtons.Home, CommandButtons.GoBack))
                    {

                        if (App.EventAgg.IsSubscription<WindowsTitelEvent>() == true)
                        {
                            await App.EventAgg.PublishAsync(new WindowsTitelEvent(button.ToDescription()));
                        }

                        this.WorkContent = null;
                        this.WorkContent = (UserControl)Factory.Get<UserControlBase, CommandButtons>((CommandButtons)commandParam.MenuButton, commandParam);
                    }
                }

                this.Dispatcher.Invoke(() => Mouse.OverrideCursor = null);
            }
            catch (Exception ex)
            {
                string errorText = ex.Message;
                App.ErrorMessage(ex, $"Fehler in {this.GetType().Name}");
            }
        }

        #endregion Event Aggregator Handler

        /// <summary>
        /// Dialog aus UserControls werden hier für die Factory registriert 😊
        /// </summary>
        private void RegisterFactory()
        {
            Factory.RegisterSingleton<CommandButtons>(CommandButtons.Home, () => new HomeUC());
            Factory.RegisterTransient<CommandButtons>(CommandButtons.Passwords, (param) => new PasswordsUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.ImportExportPasswords, (param) => new ImpExportPasswordsUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.CatPasswordGroup, (param) => new PasswordGroupUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.InventarOverview, (param) => new InventarsUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.ImportExportInventar, (param) => new ImpExportInventarsUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.KontaktOverview, (param) => new KontakteUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.ImportExportKontakte, (param) => new ImpExportKontakteUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.DokumentOverview, (param) => new DokumenteUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.CatInventoryTypes, (param) => new CatInventarTypUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.CatKeywords, (param) => new CatSchlagworte((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.CatVerkaefer, (param) => new CatSalesUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.CatKontaktTyp, (param) => new CatKontaktTypUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.CatDokumentTyp, (param) => new CatDokumentTypUC((ChangeViewEventArgs)param!));
            Factory.RegisterTransient<CommandButtons>(CommandButtons.PrintDocument, (param) => new ReportingViewUC((ChangeViewEventArgs)param!));
        }
    }
}