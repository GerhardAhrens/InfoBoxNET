//-----------------------------------------------------------------------
// <copyright file="HomeUC.cs" company="Lifeprojects.de">
//     Class: HomeUC
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>GERHARD-G6\gerha - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>04.08.2026</date>
//
// <summary>
// Template für eine neues UserControl
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.View
{
    using System.IO;
    using System.Reflection;
    using System.Windows;
    using System.Windows.Controls;

    using InfoBoxNET.Core;

    /// <summary>
    /// Interaktionslogik für HomeUC.xaml
    /// </summary>
    public partial class HomeUC : UserControlBase
    {
        public HomeUC() : base(typeof(HomeUC))

        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);


            this.QuitCommand = new CommandBase(commandParam => this.OnQuit(commandParam), () => true);
            this.PasswordsCommand = new CommandBase(commandParam => this.OnPasswords(commandParam), () => true);
            this.InventarCommand = new CommandBase(commandParam => this.OnInventar(commandParam), () => true);
            this.KontaktCommand = new CommandBase(commandParam => this.OnKontakt(commandParam), () => true);
            this.DokumentCommand = new CommandBase(commandParam => this.OnDokument(commandParam), () => true);
            this.InformationCommand = new CommandBase(commandParam => this.OnPopup(commandParam));
            this.SettingsCommand = new CommandBase(commandParam => this.OnPopup(commandParam));
            this.CloseInformationPopupCommand = new CommandBase(commandParam => this.OnPopup(commandParam));
            this.CloseSettingsPopupCommand = new CommandBase(commandParam => this.OnPopup(commandParam));
            this.SelectionChangedCommand = new CommandBase(commandParam => this.OnSelectionChanged(commandParam), () => true);
            this.CloseTabCommand = new CommandBase(commandParam => this.OnCloseTab(commandParam), () => true);
            this.DropDownCommand = new CommandBase(commandParam => this.OnDropDown(commandParam), () => true);
            this.CatalogPasswordGroupCommand = new CommandBase(commandParam => this.OnCatalogPasswordGroup(commandParam), () => true);
            this.CatalogInventoryTypesCommand = new CommandBase(commandParam => this.OnCatalogInventoryTypes(commandParam), () => true);
            this.CatalogKeywordsCommand = new CommandBase(commandParam => this.OnCatalogKeywords(commandParam), () => true);
            this.CatalogVerkaeferCommand = new CommandBase(commandParam => this.OnCatalogVerkaefer(commandParam), () => true);
            this.CatalogKontaktTypCommand = new CommandBase(commandParam => this.OnCatalogKontaktTyp(commandParam), () => true);
            this.CatalogDokumentTypCommand = new CommandBase(commandParam => this.OnCatalogDokumentTyp(commandParam), () => true);

            this.DataContext = this;
        }

        private void OnCloseTab(object commandParam)
        {
            AdvancedTabItem tabItem = (AdvancedTabItem)commandParam;
        }

        private void OnDropDown(object commandParam)
        {
            Button button = (Button)commandParam;
            if (button != null && button.ContextMenu != null)
            {
                // Setzt den Button als Bezugspunkt, damit das Menü bündig darunter erscheint
                button.ContextMenu.PlacementTarget = button;

                // Öffnet das Menü
                button.ContextMenu.IsOpen = true;
            }
        }

        private void OnSelectionChanged(object commandParam)
        {
        }

        #region Properties
        public CommandBase QuitCommand { get; private set; }
        public CommandBase PasswordsCommand { get; private set; }
        public CommandBase InventarCommand { get; private set; }
        public CommandBase KontaktCommand { get; private set; }
        public CommandBase DokumentCommand { get; private set; }
        public CommandBase InformationCommand { get; private set; }
        public CommandBase SettingsCommand { get; private set; }
        public CommandBase CloseInformationPopupCommand { get; private set; }
        public CommandBase CloseSettingsPopupCommand { get; private set; }
        public CommandBase SelectionChangedCommand { get; private set; }
        public CommandBase CloseTabCommand { get; private set; }
        public CommandBase DropDownCommand { get; private set; }
        public CommandBase CatalogPasswordGroupCommand { get; private set; }
        public CommandBase CatalogInventoryTypesCommand { get; private set; }
        public CommandBase CatalogKeywordsCommand { get; private set; }
        public CommandBase CatalogVerkaeferCommand { get; private set; }
        public CommandBase CatalogKontaktTypCommand { get; private set; }
        public CommandBase CatalogDokumentTypCommand { get; private set; }

        public string InstallFolder
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public string SettingsFolder
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        private ChangeViewEventArgs CurrentCtorArgs { get; set; }
        #endregion Properties

        #region Windows Events

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            this.InstallFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            this.SettingsFolder = App.Settings.Pathname;

            if (App.EventAgg.IsSubscription<StatusEvent>() == true)
            {
                await App.EventAgg.PublishAsync(new StatusEvent("Bereit"));
            }
        }
        #endregion Windows Events

        #region Command Events
        private async void OnQuit(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.AppQuit)
            {
                ChangeViewEventArgs args = new();
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnPasswords(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.Passwords)
            {
                ChangeViewEventArgs args = new();
                args.FromPage = CommandButtons.Home;
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnInventar(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.InventarOverview)
            {
                ChangeViewEventArgs args = new();
                args.FromPage = CommandButtons.Home;
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnKontakt(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.KontaktOverview)
            {
                ChangeViewEventArgs args = new();
                args.FromPage = CommandButtons.Home;
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnDokument(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.DokumentOverview)
            {
                ChangeViewEventArgs args = new();
                args.FromPage = CommandButtons.Home;
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnCatalogPasswordGroup(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.CatPasswordGroup)
            {
                ChangeViewEventArgs args = new();
                args.FromPage = CommandButtons.Home;
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnCatalogInventoryTypes(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.CatInventoryTypes)
            {
                ChangeViewEventArgs args = new();
                args.FromPage = CommandButtons.Home;
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnCatalogKeywords(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.CatKeywords)
            {
                ChangeViewEventArgs args = new();
                args.FromPage = CommandButtons.Home;
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnCatalogVerkaefer(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.CatVerkaefer)
            {
                ChangeViewEventArgs args = new();
                args.FromPage = CommandButtons.Home;
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnCatalogKontaktTyp(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.CatKontaktTyp)
            {
                ChangeViewEventArgs args = new();
                args.FromPage = CommandButtons.Home;
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private async void OnCatalogDokumentTyp(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.CatDokumentTyp)
            {
                ChangeViewEventArgs args = new();
                args.FromPage = CommandButtons.Home;
                args.MenuButton = button;

                if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                {
                    await App.EventAgg.PublishAsync(args);
                }
            }
        }

        private void OnPopup(object commandParam)
        {
            CommandButtons cb = (CommandButtons)commandParam;

            switch (cb)
            {
                case CommandButtons.InformationPopup:
                    if (this.InformationPopup.IsOpen == false)
                    {
                        this.InformationPopup.SetValue(MaskLayerBehavior.IsOpenProperty, true);
                    }
                    else
                    {
                        this.InformationPopup.SetValue(MaskLayerBehavior.IsOpenProperty, false);
                    }

                    break;
                case CommandButtons.SettingsPopup:
                    if (this.SettingsPopup.IsOpen == false)
                    {
                        this.SettingsPopup.SetValue(MaskLayerBehavior.IsOpenProperty, true);
                    }
                    else
                    {
                        this.SettingsPopup.SetValue(MaskLayerBehavior.IsOpenProperty, false);
                    }
                    break;
            }
        }

        #endregion Command Events

    }
}
