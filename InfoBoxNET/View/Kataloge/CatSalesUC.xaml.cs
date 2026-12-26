//-----------------------------------------------------------------------
// <copyright file="CatSalesUC.cs" company="Lifeprojects.de">
//     Class: CatSalesUC
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>GERHARD-G6\gerha - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>02.12.2026</date>
//
// <summary>
// Template für eine neues UserControl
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
    /// Interaktionslogik für CatSalesUC.xaml
    /// </summary>
    public partial class CatSalesUC : UserControlBase
    {
        public CatSalesUC(ChangeViewEventArgs args) : base(typeof(CatSalesUC))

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

        public IEnumerable<InfoBoxNET.Model.VerkaeuferTyp> DataSource
        {
            get => base.GetValue<IEnumerable<InfoBoxNET.Model.VerkaeuferTyp>>();
            set => base.SetValue(value);
        }

        public InfoBoxNET.Model.VerkaeuferTyp SelectedCurrentItem
        {
            get => base.GetValue<InfoBoxNET.Model.VerkaeuferTyp>();
            set => base.SetValue(value);
        }

        public string Title
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public string Adresse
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

        public byte[] Photo
        {
            get => base.GetValue<byte[]>();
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
                bool? isTyp = this.DataSource?.Cast<InfoBoxNET.Model.VerkaeuferTyp>().Any(k => k.Typ == this.Typ);
                if (isTyp == true)
                {
                    this.CountMax = this.DataSource.Cast<InfoBoxNET.Model.VerkaeuferTyp>().Max(k => k.Typ) + 1;
                    this.Message.ShowMessage("Katalog", $"Der Shop/Laden Typ '{this.Typ}' existiert bereits. Sie können '{this.CountMax}' vergeben");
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
                    int foundCount = ds.Connection.RecordSet<int>("SELECT Count(*) FROM TAB_VerkaeuferTyp WHERE Title=@Name", parameterCollection).Get().Result;
                    if (foundCount == 0)
                    {
                        VerkaeuferTyp verkaeuferTyp = new();
                        verkaeuferTyp.Title = this.Title.Trim();
                        verkaeuferTyp.Adresse = this.Adresse;
                        verkaeuferTyp.Typ = this.Typ;
                        verkaeuferTyp.IsAktiv = this.IsAktiv;
                        verkaeuferTyp.Content = this.Photo;
                        verkaeuferTyp.CreatedBy = Environment.UserName;
                        verkaeuferTyp.CreatedOn = DateTime.Now;
                        ds.InsertRow<VerkaeuferTyp>(verkaeuferTyp);
                    }
                    else
                    {
                        this.Message.ShowMessage("Katalog", $"Der Shop/Laden '{this.Title}' existiert bereits.");
                    }

                    this.LoadDataHandler();
                }
            }
            else
            {
                this.Message.ShowMessage("Katalog", "Geben Sie einen gültigen Shop/Laden-Namen ein.");
            }
        }

        private void OnUpdateRow(object commandParam)
        {
            if (commandParam is VerkaeuferTyp verkaeuferTyp)
            {
                verkaeuferTyp.Title = this.Title;
                verkaeuferTyp.Adresse = this.Adresse;
                verkaeuferTyp.Typ = this.Typ;
                verkaeuferTyp.IsAktiv = this.IsAktiv;
                verkaeuferTyp.Content = this.Photo;
                verkaeuferTyp.ModifiedBy = Environment.UserName;
                verkaeuferTyp.ModifiedOn = DateTime.Now;

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    ds.UpdateRow<VerkaeuferTyp>(verkaeuferTyp);
                }

                this.LoadDataHandler(this.GruppeListbox.SelectedIndex);
            }
        }

        private void OnDeleteRow(object commandParam)
        {
            if (commandParam is VerkaeuferTyp verkaeuferTyp)
            {
                MessageBoxResult result = MessageBox.Show($"Wollen Sie den Eintrag '{verkaeuferTyp.Title}' löschen?", "Eintrag löschen", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    /* Eintrag löschen */
                    ID id = new ID(verkaeuferTyp.Id);
                    this.DeleteVerkaeuferTyp(id);
                }
            }
        }

        private void OnSelectedItem(object commandParam)
        {
            if (commandParam is SelectionChangedInfo currentItemInfo)
            {
                if (currentItemInfo.SelectedItem != null && currentItemInfo.SelectedItems.Any() == true)
                {
                    InfoBoxNET.Model.VerkaeuferTyp verkaeuferTyp = (InfoBoxNET.Model.VerkaeuferTyp)currentItemInfo.SelectedItems[0];

                    this.Title = verkaeuferTyp.Title;
                    this.Adresse = verkaeuferTyp.Adresse;
                    this.Typ = verkaeuferTyp.Typ;
                    this.IsAktiv = verkaeuferTyp.IsAktiv;
                    this.Photo = verkaeuferTyp.Content;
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

                    this.DataSource = ds.Connection.RecordSet<List<VerkaeuferTyp>>("SELECT Id, Title, Adresse, Typ, IsAktiv, Content FROM TAB_VerkaeuferTyp").Get().Result;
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

                    if (this.DataFound == false)
                    {
                        this.IsAktiv = true;
                        this.Typ = 1;
                    }

                }
            }
            catch (Exception ex)
            {
                string errorText = ex.Message;
                throw;
            }
        }

        private void DeleteVerkaeuferTyp(ID id)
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

                    string sql = "DELETE FROM TAB_VerkaeuferTyp WHERE Id=@Id";
                    Dictionary<string, object> parameterCollection = new();
                    parameterCollection.Add("@Id", id.ToString());
                    int rowsAffected = ds.Connection.RecordSet<int>(sql, parameterCollection).Execute().Result;
                    if (rowsAffected > 0)
                    {
                        this.LoadDataHandler(0);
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
