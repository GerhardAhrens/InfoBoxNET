//-----------------------------------------------------------------------
// <copyright file="CatSchlagworte.cs" company="Lifeprojects.de">
//     Class: CatSchlagworte
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>GERHARD-G6\gerha - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>29.11.2026</date>
//
// <summary>
// Katalog für Schlagworte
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
    /// Interaktionslogik für CatSchlagworte.xaml
    /// </summary>
    public partial class CatSchlagworte : UserControlBase
    {
        public CatSchlagworte(ChangeViewEventArgs args) : base(typeof(CatSchlagworte))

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

        public IEnumerable<InfoBoxNET.Model.Schlagwoerter> DataSource
        {
            get => base.GetValue<IEnumerable<InfoBoxNET.Model.Schlagwoerter>>();
            set => base.SetValue(value);
        }

        public InfoBoxNET.Model.Schlagwoerter SelectedCurrentItem
        {
            get => base.GetValue<InfoBoxNET.Model.Schlagwoerter>();
            set => base.SetValue(value);
        }

        public string Title
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public string Rubrik
        {
            get => base.GetValue<string>();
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
            if (commandParam is null || commandParam is Schlagwoerter keyWords)
            {
                if (string.IsNullOrEmpty(this.Title) == false)
                {
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        Dictionary<string, object> parameterCollection = new();
                        parameterCollection.Add("@Name", this.Title.Trim());
                        int foundCount = ds.Connection.RecordSet<int>("SELECT Count(*) FROM TAB_Schlagwoerter WHERE Title=@Name", parameterCollection).Get().Result;
                        if (foundCount == 0)
                        {
                            Schlagwoerter schlagwoerter = new();
                            schlagwoerter.Title = this.Title.Trim();
                            schlagwoerter.Rubrik = this.Rubrik;
                            schlagwoerter.IsAktiv = this.IsAktiv;
                            ds.InsertRow<Schlagwoerter>(schlagwoerter);
                        }
                        else
                        {
                            this.Message.ShowMessage("Katalog", $"Der Schlagwort '{this.Title}' existiert bereits.");
                        }

                        this.LoadDataHandler();
                    }
                }
                else
                {
                    this.Message.ShowMessage("Katalog", "Geben Sie einen gültigen Schlagwort-Namen ein.");
                }
            }
        }

        private void OnUpdateRow(object commandParam)
        {
            if (commandParam is Schlagwoerter keyWords)
            {
                keyWords.Title = this.Title;
                keyWords.Rubrik = this.Rubrik;
                keyWords.IsAktiv = this.IsAktiv;
                keyWords.ModifiedBy = Environment.UserName;
                keyWords.ModifiedOn = DateTime.Now;

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.UpdateRow<Schlagwoerter>(keyWords);
                }

                this.LoadDataHandler(this.GruppeListbox.SelectedIndex);
            }
        }

        private void OnDeleteRow(object commandParam)
        {
            if (commandParam is Schlagwoerter keyWords)
            {
                MessageBoxResult result = MessageBox.Show($"Wollen Sie den Eintrag '{keyWords.Title}' löschen?", "Eintrag löschen", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    /* Eintrag löschen */
                    ID id = new ID(keyWords.Id);
                    this.DeleteSchlagwoerter(id);
                }
            }
        }

        private void OnSelectedItem(object commandParam)
        {
            if (commandParam is SelectionChangedInfo currentItemInfo)
            {
                if (currentItemInfo.SelectedItem != null && currentItemInfo.SelectedItems.Any() == true)
                {
                    InfoBoxNET.Model.Schlagwoerter keyWords = (InfoBoxNET.Model.Schlagwoerter)currentItemInfo.SelectedItems[0];

                    this.Title = keyWords.Title;
                    this.Rubrik = keyWords.Rubrik;
                    this.IsAktiv = keyWords.IsAktiv;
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

                    this.DataSource = ds.Connection.RecordSet<List<Schlagwoerter>>("SELECT Id, Title, Rubrik, IsAktiv FROM TAB_Schlagwoerter").Get().Result;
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
                }

            }
            catch (Exception ex)
            {
                string errorText = ex.Message;
                throw;
            }
        }

        private void DeleteSchlagwoerter(ID id)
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

                    string sql = "DELETE FROM TAB_Schlagwoerter WHERE Id=@Id";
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
