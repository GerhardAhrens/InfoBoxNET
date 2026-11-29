//-----------------------------------------------------------------------
// <copyright file="CatInventarTyp.cs" company="Lifeprojects.de">
//     Class: CatInventarTyp
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>GERHARD-G6\gerha - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>29.11.2026</date>
//
// <summary>
// Katalog für Inventartypen
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.View
{
    using System.ComponentModel;
    using System.Data.SQLite;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Media;

    using InfoBoxNET.Core;
    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für CatInventarTyp.xaml
    /// </summary>
    public partial class CatInventarTyp : UserControlBase
    {
        public CatInventarTyp(ChangeViewEventArgs args) : base(typeof(CatInventarTyp))

        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);

            this.GoBackCommand = new CommandBase(commandParam => this.OnGoBack(commandParam), () => true);
            this.SelectedGruppeItem = new CommandBase(commandParam => this.OnSelectedGruppe(commandParam), () => true);
            this.ActionDeleteCommand = new CommandBase(commandParam => this.OnActionDelete(commandParam), () => true);
            this.AddGruppeCommand = new CommandBase(commandParam => this.OnAddGruppe(commandParam), () => true);
            this.UpdateGruppeCommand = new CommandBase(commandParam => this.OnUpdateGruppe(commandParam), () => true);

            this.CurrentCtorArgs = args;
            this.DataContext = this;
        }

        #region Properties
        public CommandBase GoBackCommand { get; private set; }

        public CommandBase SelectedGruppeItem { get; private set; }
        public CommandBase ActionDeleteCommand { get; private set; }
        public CommandBase AddGruppeCommand { get; private set; }
        public CommandBase UpdateGruppeCommand { get; private set; }

        public IEnumerable<InfoBoxNET.Model.InventarTyp> InventarTypDataSource
        {
            get => base.GetValue<IEnumerable<InfoBoxNET.Model.InventarTyp>>();
            set => base.SetValue(value);
        }

        public InfoBoxNET.Model.InventarTyp SelectedInventarTypItem
        {
            get => base.GetValue<InfoBoxNET.Model.InventarTyp>();
            set => base.SetValue(value);
        }

        public string Title
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public string Description
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public int Typ
        {
            get => base.GetValue<int>();
            set => base.SetValue(value);
        }

        public bool IsAktiv
        {
            get => base.GetValue<bool>();
            set => base.SetValue(value);
        }

        private ChangeViewEventArgs CurrentCtorArgs { get; set; }
        #endregion Properties

        #region Windows Events

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            if ((bool)(DesignerProperties.IsInDesignModeProperty.GetMetadata(typeof(DependencyObject)).DefaultValue) == false)
            {
                this.LoadDataHandler();
            }

            if (App.EventAgg.IsSubscription<StatusEvent>() == true)
            {
                await App.EventAgg.PublishAsync(new StatusEvent("Bereit"));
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
                    args.MenuButton = this.CurrentCtorArgs.FromPage;
                    args.FromPage = this.CurrentCtorArgs.MenuButton;
                    if (App.EventAgg.IsSubscription<ChangeViewEventArgs>() == true)
                    {
                        await App.EventAgg.PublishAsync(args);
                    }
                }
            }
        }

        private void OnUpdateGruppe(object commandParam)
        {
        }

        private void OnAddGruppe(object commandParam)
        {
        }

        private void OnActionDelete(object commandParam)
        {
        }

        private void OnSelectedGruppe(object commandParam)
        {
            if (commandParam is SelectionChangedInfo region)
            {
                if (region.SelectedItem != null && region.SelectedItems.Any() == true)
                {
                    InfoBoxNET.Model.InventarTyp inventarTyp = (InfoBoxNET.Model.InventarTyp)region.SelectedItems[0];

                    this.Title = inventarTyp.Title;
                    this.Description = inventarTyp.Description;
                    this.Typ = inventarTyp.Typ;
                    this.IsAktiv = inventarTyp.IsAktiv;
                }
            }
        }

        #endregion Command Events

        private void LoadDataHandler()
        {
            try
            {
                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    this.InventarTypDataSource = ds.Connection.RecordSet<List<InventarTyp>>("SELECT Id, Title, Description, Typ, IsAktiv FROM TAB_InventarTyp").Get().Result;

                }
            }
            catch (Exception ex)
            {
                string errorText = ex.Message;
                throw;
            }
        }
    }
}
