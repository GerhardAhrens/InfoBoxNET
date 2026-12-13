namespace InfoBoxNET.View
{
    using System.Collections.ObjectModel;
    using System.Data;
    using System.Data.SQLite;
    using System.Windows;
    using System.Windows.Controls;

    using InfoBoxNET.Core;
    using InfoBoxNET.Core.Enums;
    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für InventarDetailUC.xaml
    /// </summary>
    public partial class InventarDetailUC : UserControlBase
    {
        public InventarDetailUC(Inventars rowView, DataRowAction rowAction = DataRowAction.Change)
        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);

            this.CurrentRow = rowView;
            this.RowAction = rowAction;
            this.Background = System.Windows.Media.Brushes.LightBlue;

            this.DataContext = this;
        }

        #region Properties

        public IEnumerable<InventarTyp> InventarTypSource
        {
            get => base.GetValue<IEnumerable<InventarTyp>>();
            set => base.SetValue(value);
        }

        public int SelectedInventarTyp
        {
            get => base.GetValue<int>();
            set => base.SetValue(value, this.ChangeValue);
        }

        public IEnumerable<VerkaeuferTyp> VerkaeuferTypSource
        {
            get => base.GetValue<IEnumerable<VerkaeuferTyp>>();
            set => base.SetValue(value);
        }

        public IEnumerable<string> SchlagworteSource
        {
            get => base.GetValue<IEnumerable<string>>();
            set => base.SetValue(value);
        }

        public int SelectedVerkaeuferTyp
        {
            get => base.GetValue<int>();
            set => base.SetValue(value, this.ChangeValue);
        }

        public Inventars CurrentRow
        {
            get => base.GetValue<Inventars>();
            set => base.SetValue(value);
        }

        public ID Id { get; set; }
        public DataRowAction RowAction { get; set; }

        private void ChangeValue(int arg1, string arg2)
        {
            if (arg2 == nameof(this.SelectedInventarTyp))
            {
                this.CurrentRow.InventarTyp = arg1;
            }
            else if (arg2 == nameof(this.SelectedVerkaeuferTyp))
            {
                this.CurrentRow.VerkauftTyp = arg1;
            }
        }

        #endregion Properties

        #region Windows Events
        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.CurrentRow != null && this.RowAction == DataRowAction.Change)
                {
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        this.InventarTypSource = ds.Connection.RecordSet<List<InventarTyp>>(ds.SelectRows<InventarTyp>()).Get().Result;
                        this.SelectedInventarTyp = this.CurrentRow.InventarTyp;

                        this.VerkaeuferTypSource = ds.Connection.RecordSet<List<VerkaeuferTyp>>(ds.SelectRows<VerkaeuferTyp>()).Get().Result;
                        this.SelectedVerkaeuferTyp = this.CurrentRow.VerkauftTyp;

                        var schlagwoerterAll = ds.Connection.RecordSet<List<Schlagwoerter>>(ds.SelectRows<Schlagwoerter>()).Get().Result;
                        if (schlagwoerterAll != null && schlagwoerterAll.Count() > 0)
                        {
                            this.SchlagworteSource = schlagwoerterAll
                                .Select(s => s.Title)
                                .OrderBy(o => o)
                                .DistinctBy(d => d).ToObservableCollection();
                        }
                    }
                }
                else if (this.CurrentRow != null && this.RowAction == DataRowAction.Add)
                {
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        this.InventarTypSource = ds.Connection.RecordSet<List<InventarTyp>>(ds.SelectRows<InventarTyp>()).Get().Result;
                        this.SelectedInventarTyp = this.CurrentRow.InventarTyp;

                        this.VerkaeuferTypSource = ds.Connection.RecordSet<List<VerkaeuferTyp>>(ds.SelectRows<VerkaeuferTyp>()).Get().Result;
                        this.SelectedVerkaeuferTyp = this.CurrentRow.VerkauftTyp;

                        var schlagwoerterAll = ds.Connection.RecordSet<List<Schlagwoerter>>(ds.SelectRows<Schlagwoerter>()).Get().Result;
                        if (schlagwoerterAll != null && schlagwoerterAll.Count() > 0)
                        {
                            this.SchlagworteSource = schlagwoerterAll
                                .Select(s => s.Title)
                                .OrderBy(o => o)
                                .DistinctBy(d => d).ToObservableCollection();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorText = ex.Message;
                throw;
            }
        }
        #endregion Windows Events
    }
}
