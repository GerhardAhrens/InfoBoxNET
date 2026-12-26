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
    using System.Windows.Input;

    using InfoBoxNET.Core;
    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für CatInventarTyp.xaml
    /// </summary>
    public partial class CatInventarTypUC : UserControlBase
    {
        public CatInventarTypUC(ChangeViewEventArgs args) : base(typeof(CatInventarTypUC))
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

        public IEnumerable<InfoBoxNET.Model.InventarTyp> DataSource
        {
            get => base.GetValue<IEnumerable<InfoBoxNET.Model.InventarTyp>>();
            set => base.SetValue(value);
        }

        public InfoBoxNET.Model.InventarTyp SelectedCurrentItem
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

        public byte[] Photo
        {
            get => base.GetValue<byte[]>();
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
                bool? isTyp = this.DataSource?.Cast<InfoBoxNET.Model.InventarTyp>().Any(k => k.Typ == this.Typ);
                if (isTyp == true)
                {
                    this.CountMax = this.DataSource.Cast<InfoBoxNET.Model.InventarTyp>().Max(k => k.Typ) + 1;
                    this.Message.ShowMessage("Katalog", $"Der Inventartyp '{this.Typ}' existiert bereits. Sie können '{this.CountMax}' vergeben");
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
                    parameterCollection.Add("@Name", this.Title.Trim());
                    int foundCount = ds.Connection.RecordSet<int>("SELECT Count(*) FROM TAB_InventarTyp WHERE Title=@Name", parameterCollection).Get().Result;
                    if (foundCount == 0)
                    {
                        InventarTyp inventarTyp = new();
                        inventarTyp.Title = this.Title.Trim();
                        inventarTyp.Description = this.Description;
                        inventarTyp.Typ = this.Typ;
                        inventarTyp.Content = this.Photo;
                        inventarTyp.IsAktiv = this.IsAktiv;
                        inventarTyp.CreatedBy = Environment.UserName;
                        inventarTyp.CreatedOn = DateTime.Now;
                        ds.InsertRow<InventarTyp>(inventarTyp);
                    }
                    else
                    {
                        this.Message.ShowMessage("Katalog", $"Der Inventartyp '{this.Title}' existiert bereits.");
                    }

                    this.LoadDataHandler();
                }
            }
            else
            {
                this.Message.ShowMessage("Katalog","Geben Sie einen gültigen Inventartyp-Namen ein.");
            }
        }

        private void OnUpdateRow(object commandParam)
        {
            if (commandParam is InventarTyp inventarTyp)
            {
                inventarTyp.Title = this.Title;
                inventarTyp.Description = this.Description;
                inventarTyp.Typ = this.Typ;
                inventarTyp.Content = this.Photo;
                inventarTyp.IsAktiv = this.IsAktiv;
                inventarTyp.ModifiedBy = Environment.UserName;
                inventarTyp.ModifiedOn = DateTime.Now;

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.UpdateRow<InventarTyp>(inventarTyp);
                }

                this.LoadDataHandler(this.GruppeListbox.SelectedIndex);
            }
        }

        private void OnDeleteRow(object commandParam)
        {
            if (commandParam is InventarTyp inventarTyp)
            {
                MessageBoxResult result = MessageBox.Show($"Wollen Sie den Eintrag '{inventarTyp.Title}' löschen?", "Eintrag löschen", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    /* Eintrag löschen */
                    ID id = new ID(inventarTyp.Id);
                    this.DeleteInventarTyp(id);
                }
            }
        }

        private void OnSelectedItem(object commandParam)
        {
            if (commandParam is SelectionChangedInfo currentItemInfo)
            {
                if (currentItemInfo.SelectedItem != null && currentItemInfo.SelectedItems.Any() == true)
                {
                    InfoBoxNET.Model.InventarTyp inventarTyp = (InfoBoxNET.Model.InventarTyp)currentItemInfo.SelectedItems[0];

                    this.Title = inventarTyp.Title;
                    this.Description = inventarTyp.Description;
                    this.Typ = inventarTyp.Typ;
                    this.IsAktiv = inventarTyp.IsAktiv;
                    this.Photo = inventarTyp.Content;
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

                    this.DataSource = ds.Connection.RecordSet<List<InventarTyp>>("SELECT Id, Title, Description, Typ, IsAktiv, Content FROM TAB_InventarTyp").Get().Result;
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

        private void DeleteInventarTyp(ID id)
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

                    string sql = "DELETE FROM TAB_InventarTyp WHERE Id=@Id";
                    Dictionary<string, object> parameterCollection = new();
                    parameterCollection.Add("@Id", id.ToString());
                    int rowsAffected = ds.Connection.RecordSet<int>(sql, parameterCollection).Execute().Result;
                    if (rowsAffected > 0)
                    {
                        this.LoadDataHandler();
                    }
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
