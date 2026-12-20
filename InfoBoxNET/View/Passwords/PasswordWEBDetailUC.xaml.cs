//-----------------------------------------------------------------------
// <copyright file="PasswordWEBDetailUC.cs" company="Lifeprojects.de">
//     Class: PasswordWEBDetailUC
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>GERHARD-G6\gerha - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>26.10.2026</date>
//
// <summary>
// Erstellen und Ändern von Zugangsdaten für Webseiten.
// Die Klasse PasswordWEBDetailUC ist eine Benutzeroberfläche (UserControl) in einer WPF-Anwendung,
// die es dem Benutzer ermöglicht, Details zu Web-Passwörtern anzuzeigen und zu bearbeiten.
// Sie enthält Logik für das Laden der Ansicht, das Zurücknavigieren und die Verwaltung von Befehlen.
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.View
{
    using System.Collections.ObjectModel;
    using System.Data;
    using System.Data.SQLite;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Media;

    using InfoBoxNET.Core;
    using InfoBoxNET.Core.Enums;
    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für PasswordWEBDetailUC.xaml
    /// </summary>
    public partial class PasswordWEBDetailUC : UserControlBase
    {
        public PasswordWEBDetailUC(PasswordPin rowView, DataRowAction rowAction = DataRowAction.Change) : base(typeof(PasswordWEBDetailUC))

        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);
            this.PasswordGeneratorCommand = new CommandBase(commandParam => this.OnPasswordGenerator(commandParam), () => true);

            this.CurrentRow = rowView;
            this.RowAction = rowAction;

            this.DataContext = this;
        }

        #region Properties
        public CommandBase PasswordGeneratorCommand { get; private set; }

        public IEnumerable<Region> RegionSource
        {
            get => base.GetValue<IEnumerable<Region>>();
            set => base.SetValue(value);
        }

        public Region SelectedRegion
        {
            get => base.GetValue<Region>();
            set => base.SetValue(value);
        }

        public Dictionary<int, string> SymbolSource
        {
            get => base.GetValue<Dictionary<int, string>>();
            set => base.SetValue(value);
        }

        public int SelectedSymbol
        {
            get => base.GetValue<int>();
            set => base.SetValue(value, this.ChangeValue);
        }

        public ObservableCollection<string> UsernameSource
        {
            get => base.GetValue<ObservableCollection<string>>();
            set => base.SetValue(value);
        }

        public string Username
        {
            get => base.GetValue<string>();
            set => base.SetValue(value, this.ChangeValue);
        }

        public Brush SelectedBackgroundColor
        {
            get => base.GetValue<Brush>();
            set => base.SetValue(value,this.ChangeValue);
        }

        public byte[] Photo
        {
            get => base.GetValue<byte[]>();
            set => base.SetValue(value,this.ChangeValue);
        }

        public ObservableCollection<string> RisikobewertungSource
        {
            get => base.GetValue<ObservableCollection<string>>();
            set => base.SetValue(value);
        }

        public string Risikobewertung
        {
            get => base.GetValue<string>();
            set => base.SetValue(value, this.ChangeValue);
        }

        private void ChangeValue(object arg1, string arg2)
        {
            if (arg2 == nameof(this.Photo))
            {
                this.CurrentRow.Photo = (byte[])arg1;
            }
            else if (arg2 == nameof(this.SelectedBackgroundColor))
            {
                this.CurrentRow.Background = ColorConverters.ConvertBrushToName((Brush)arg1);
            }
        }

        private void ChangeValue(int arg1, string arg2)
        {
            if (arg2 == nameof(this.SelectedSymbol))
            {
                this.CurrentRow.Symbol = arg1;
            }
        }

        private void ChangeValue(string arg1, string arg2)
        {
            if (arg2 == nameof(this.Username))
            {
                this.CurrentRow.Username = arg1;
            }
            else if (arg2 == nameof(this.Risikobewertung))
            {
                this.CurrentRow.Risikobewertung = arg1;
            }
        }

        public PasswordPin CurrentRow
        {
            get => base.GetValue<PasswordPin>();
            set => base.SetValue(value);
        }

        public DataRowAction RowAction { get; set; }

        #endregion Properties

        #region Windows Events

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            using (SymbolsList sl = new SymbolsList())
            {
                this.SymbolSource = sl.GetSymbols();
            }

            this.RisikobewertungSource = new ObservableCollection<string> { "Niedrig", "Mittel", "Hoch" };

            if (this.CurrentRow != null && this.RowAction == DataRowAction.Change)
            {
                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    this.RegionSource = ds.Connection.RecordSet<List<Region>>(ds.SelectRows<Region>()).Get().Result;

                    var usernamesAll = ds.Connection.RecordSet<List<PasswordPin>>("SELECT Username, AccessTyp FROM TAB_PasswordPin").Get().Result;
                    if (usernamesAll != null)
                    {
                        this.UsernameSource = usernamesAll
                            .Where(w => w.AccessTyp == AccessTyp.Website).Select(s => s.Username)
                            .OrderBy(o => o)
                            .DistinctBy(d => d).ToObservableCollection();
                    }

                    this.Photo = ds.Connection.RecordSet<byte[]>($"SELECT Content FROM TAB_Attachment WHERE UPPER(ObjectId) = '{this.CurrentRow.Id.ToString().ToUpper()}'").Get().Result;
                    this.CurrentRow.Photo = this.Photo;
                }

                this.HorizontalImageList.SelectedValue = this.CurrentRow.Symbol;
                this.HorizontalImageList.ScrollIntoView(this.HorizontalImageList.SelectedItem);
                this.HorizontalImageList.UpdateLayout();
                this.SelectedBackgroundColor = ColorConverters.ConvertNameToBrush(this.CurrentRow.Background);
                this.TitelField.PART_TextBox.Focus();
                this.TitelField.PART_TextBox.CaretIndex = 0;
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

                    this.RegionSource = ds.Connection.RecordSet<List<Region>>(ds.SelectRows<Region>()).Get().Result;

                    var usernamesAll = ds.Connection.RecordSet<List<PasswordPin>>("SELECT Username, AccessTyp FROM TAB_PasswordPin").Get().Result;
                    if (usernamesAll != null)
                    {
                        this.UsernameSource = usernamesAll
                            .Where(w => w.AccessTyp == AccessTyp.Website).Select(s => s.Username)
                            .OrderBy(o => o)
                            .DistinctBy(d => d).ToObservableCollection();
                    }
                }

                this.HorizontalImageList.SelectedValue = this.CurrentRow.Symbol;
                this.HorizontalImageList.ScrollIntoView(this.HorizontalImageList.SelectedItem);
                this.HorizontalImageList.UpdateLayout();
                this.SelectedBackgroundColor = ColorConverters.ConvertNameToBrush(this.CurrentRow.Background);
                this.TitelField.PART_TextBox.Focus();
                this.TitelField.PART_TextBox.CaretIndex = 0;
            }
        }
        #endregion Windows Events

        #region Command Events
        private void OnPasswordGenerator(object commandParam)
        {
            PasswordGeneratorResult result = PasswordGeneratorView.Execute();
            if (result != null && result.Error == null)
            {
                if (result.Cancelled == false)
                {
                    this.txtPassword.Password = result.Result;
                }
            }
        }
        #endregion Command Events
    }
}
