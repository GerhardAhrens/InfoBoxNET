//-----------------------------------------------------------------------
// <copyright file="CatDokumentTypUC.cs" company="Lifeprojects.de">
//     Class: CatDokumentTypUC
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>GERHARD-G6\gerha - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>25.12.2026</date>
//
// <summary>
// Katalog für Dokumententypen
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.View
{
    using System.ComponentModel;
    using System.Data.SQLite;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;

    using InfoBoxNET.Core;
    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für CatDokumentTypUC.xaml
    /// </summary>
    public partial class CatDokumentTypUC : UserControlBase
    {
        public CatDokumentTypUC(ChangeViewEventArgs args) : base(typeof(CatDokumentTypUC))
        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);

            this.GoBackCommand = new CommandBase(commandParam => this.OnGoBack(commandParam), () => true);
            this.SelectedItemCommand = new CommandBase(commandParam => this.OnSelectedItem(commandParam), () => true);
            this.DeleteRowCommand = new CommandBase(commandParam => this.OnDeleteRow(commandParam), () => true);
            this.AddRowCommand = new CommandBase(commandParam => this.OnAddRow(commandParam), () => true);
            this.UpdateRowCommand = new CommandBase(commandParam => this.OnUpdateRow(commandParam), () => true);

            this.CurrentCtorArgs = args;
            this.DataContext = this;
        }

        #region Properties
        public CommandBase GoBackCommand { get; private set; }

        public CommandBase SelectedItemCommand { get; private set; }
        public CommandBase DeleteRowCommand { get; private set; }
        public CommandBase AddRowCommand { get; private set; }
        public CommandBase UpdateRowCommand { get; private set; }

        public IEnumerable<InfoBoxNET.Model.DokumentTyp> DataSource
        {
            get => base.GetValue<IEnumerable<InfoBoxNET.Model.DokumentTyp>>();
            set => base.SetValue(value);
        }

        public InfoBoxNET.Model.DokumentTyp SelectedCurrentItem
        {
            get => base.GetValue<InfoBoxNET.Model.DokumentTyp>();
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

        public bool DataFound
        {
            get => base.GetValue<bool>();
            set => base.SetValue(value);
        }

        private int CountMax { get; set; }
        private ChangeViewEventArgs CurrentCtorArgs { get; set; }
        private MessageBase Message { get; } = new MessageBase();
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

        private void OnAddRow(object commandParam)
        {
            if (string.IsNullOrEmpty(this.Title) == false)
            {

                bool? isTyp = this.DataSource?.Cast<InfoBoxNET.Model.DokumentTyp>().Any(k => k.Typ == this.Typ);
                if (isTyp == true)
                {
                    this.CountMax = this.DataSource.Cast<InfoBoxNET.Model.DokumentTyp>().Max(k => k.Typ) + 1;
                    this.Message.ShowMessage("Katalog", $"Der Dokumententyp '{this.Typ}' existiert bereits. Sie können '{this.CountMax}' vergeben");
                    this.Typ = this.CountMax;
                    return;
                }

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    Dictionary<string, object> parameterCollection = new();
                    parameterCollection.Add("@Title", this.Title.Trim());
                    int foundCount = ds.Connection.RecordSet<int>("SELECT Count(*) FROM TAB_DokumentTyp WHERE Title=@Title", parameterCollection).Get().Result;
                    if (foundCount == 0)
                    {
                        DokumentTyp dokumentTyp = new();
                        dokumentTyp.Title = this.Title.Trim();
                        dokumentTyp.Description = this.Description;
                        dokumentTyp.Typ = this.Typ;
                        dokumentTyp.IsAktiv = this.IsAktiv;
                        dokumentTyp.CreatedBy = Environment.UserName;
                        dokumentTyp.CreatedOn = DateTime.Now;
                        ds.InsertRow<DokumentTyp>(dokumentTyp);
                    }
                    else
                    {
                        this.Message.ShowMessage("Katalog", $"Der Dokumenttyp '{this.Title}' existiert bereits.");
                    }

                    this.LoadDataHandler();
                }
            }
            else
            {
                this.Message.ShowMessage("Katalog","Geben Sie einen gültigen Dokumenttyp-Namen ein.");
            }
        }

        private void OnUpdateRow(object commandParam)
        {
            if (commandParam is DokumentTyp dokumentTyp)
            {
                dokumentTyp.Title = this.Title;
                dokumentTyp.Description = this.Description;
                dokumentTyp.Typ = this.Typ;
                dokumentTyp.IsAktiv = this.IsAktiv;
                dokumentTyp.ModifiedBy = Environment.UserName;
                dokumentTyp.ModifiedOn = DateTime.Now;

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.UpdateRow<DokumentTyp>(dokumentTyp);
                }

                this.LoadDataHandler(this.GruppeListbox.SelectedIndex);
            }
        }

        private void OnDeleteRow(object commandParam)
        {
            if (commandParam is DokumentTyp dokumentTyp)
            {
                MessageBoxResult result = MessageBox.Show($"Wollen Sie den Eintrag '{dokumentTyp.Title}' löschen?", "Eintrag löschen", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    /* Eintrag löschen */
                    ID id = new ID(dokumentTyp.Id);
                    this.DeleteDokumentTyp(id);
                }
            }
        }

        private void OnSelectedItem(object commandParam)
        {
            if (commandParam is SelectionChangedInfo currentItemInfo)
            {
                if (currentItemInfo.SelectedItem != null && currentItemInfo.SelectedItems.Any() == true)
                {
                    InfoBoxNET.Model.DokumentTyp dokumentTyp = (InfoBoxNET.Model.DokumentTyp)currentItemInfo.SelectedItems[0];
                    this.CountMax = this.DataSource.Cast<InfoBoxNET.Model.DokumentTyp>().Max(k => k.Typ) + 1;

                    this.Title = dokumentTyp.Title;
                    this.Description = dokumentTyp.Description;
                    this.Typ = dokumentTyp.Typ;
                    this.IsAktiv = dokumentTyp.IsAktiv;
                }
            }
        }

        #endregion Command Events

        private async void LoadDataHandler(int pos = -1)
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

                    this.DataSource = ds.Connection.RecordSet<List<DokumentTyp>>("SELECT Id, Title, Description, Typ, IsAktiv FROM TAB_DokumentTyp").Get().Result;
                    this.DataFound = (this.DataSource != null || this.DataSource?.Any() == false);
                    if (pos > 0)
                    {
                        // 2. Warten, bis der Dispatcher das UI-Layout und die Container im Hintergrund gerendert hat
                        await Dispatcher.InvokeAsync(() =>
                        {
                            this.GruppeListbox.SelectedIndex = pos;

                            var firstItem = this.GruppeListbox.ItemContainerGenerator.ContainerFromIndex(pos) as ListViewItem;
                            if (firstItem != null)
                            {
                                firstItem.Focus();
                                Keyboard.Focus(firstItem);
                            }
                        }, System.Windows.Threading.DispatcherPriority.Background);
                    }
                }

                if (this.DataFound == false)
                {
                    this.IsAktiv = true;
                    this.Typ = 1;
                }
            }
            catch (Exception ex)
            {
                string errorText = ex.Message;
                throw;
            }
        }

        private void DeleteDokumentTyp(ID id)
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

                    string sql = "DELETE FROM TAB_DokumentTyp WHERE UPPER(Id)=@Id";
                    Dictionary<string, object> parameterCollection = new();
                    parameterCollection.Add("@Id", id.ToString().ToUpper());
                    int rowsAffected = ds.Connection.RecordSet<int>(sql, parameterCollection).Execute().Result;
                    if (rowsAffected > 0)
                    {
                        this.LoadDataHandler();
                    }
                }

                this.Title = string.Empty;
                this.Description = string.Empty;
                this.Typ = 0;
                this.IsAktiv = false;
            }
            catch (Exception ex)
            {
                string errorText = ex.Message;
                throw;
            }
        }

    }
}
