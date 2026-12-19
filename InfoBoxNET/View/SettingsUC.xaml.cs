namespace InfoBoxNET.View
{
    using System.Diagnostics;
    using System.Windows;
    using System.Windows.Controls;

    using InfoBoxNET.Core;

    /// <summary>
    /// Interaktionslogik für SettingsUC.xaml
    /// </summary>
    public partial class SettingsUC : UserControlBase
    {
        public SettingsUC()
        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);
            this.NewStartApplicationCommand = new CommandBase(commandParam => this.OnNewStartApplication(commandParam), () => true);

            this.DataContext = this;
        }

        #region Properties

        public CommandBase NewStartApplicationCommand { get; private set; }
        public string WindowTitel
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public string DatabasePath
        {
            get => base.GetValue<string>();
            set => base.SetValue(value, this.SetStringSettingHandler);
        }

        public bool SelectionExitAnswer
        {
            get => base.GetValue<bool>();
            set => base.SetValue(value, this.SetBoolSettingHandler);
        }

        private ApplicationSettings Settings { get; set; }
        private MessageBase Message { get; } = new MessageBase();

        #endregion Properties


        #region WindowEventHandler
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this) == false)
            {
                this.WindowTitel = LocalizationValue.Get("WindowsTitelZeile");

                this.Settings = App.Settings;
                this.SelectionExitAnswer = this.Settings.FrageExit;
                this.DatabasePath = this.Settings.DatabasePath;
            }
        }
        #endregion WindowEventHandler

        private void OnNewStartApplication(object commandParam)
        {
            Message.Warning("Neustart erforderlich", "Die Änderungen an der Datenbankpfad werden erst nach einem Neustart der Anwendung wirksam.");
            App.Restart();
        }

        private void SetBoolSettingHandler(bool arg1, string arg2)
        {
            if (arg2 == nameof(this.SelectionExitAnswer))
            {
                App.Settings.FrageExit = arg1;
            }
        }

        private void SetStringSettingHandler(string arg1, string arg2)
        {
            if (string.IsNullOrEmpty(arg1) == true)
            {
                return;
            }

            if (arg2 == nameof(this.DatabasePath))
            {
                App.Settings.DatabasePath = arg1;
                App.DatabasePath = arg1;

                using (ApplicationSettings settings = new ApplicationSettings())
                {
                    if (settings.IsExitSettings() == true)
                    {
                        settings.LetzterZugriff = DateTime.Now;
                        settings.DatabasePath = arg1;
                        settings.Save();
                    }
                }
            }
        }
    }
}
