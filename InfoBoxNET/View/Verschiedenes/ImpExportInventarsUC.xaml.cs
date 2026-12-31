//-----------------------------------------------------------------------
// <copyright file="ImpExportInventarsUC.cs" company="Lifeprojects.de">
//     Class: ImpExportInventarsUC
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>GERHARD-G6\gerha - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>28.09.2026</date>
//
// <summary>
// Template für eine neues UserControl
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.View
{
    using System.Data.SQLite;
    using System.IO;
    using System.Text.Json;
    using System.Windows;
    using System.Windows.Controls;

    using InfoBoxNET.Core;
    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für ImpExportInventarsUC.xaml
    /// </summary>
    public partial class ImpExportInventarsUC : UserControlBase
    {
        public ImpExportInventarsUC(ChangeViewEventArgs args) : base(typeof(ImpExportInventarsUC))

        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);

            this.CurrentCtorArgs = args;

            this.GoBackCommand = new CommandBase(commandParam => this.OnGoBack(commandParam), () => true);
            this.ImportCommand = new CommandBase(commandParam => this.OnImport(commandParam), () => true);
            this.ExportCommand = new CommandBase(commandParam => this.OnExport(commandParam), () => true);

            this.DataContext = this;
        }

        #region Properties
        public CommandBase GoBackCommand { get; private set; }
        public CommandBase ImportCommand { get; private set; }
        public CommandBase ExportCommand { get; private set; }

        public bool IsProgressOverlay
        {
            get => base.GetValue<bool>();
            set => base.SetValue(value);
        }

        public int ProgressValue
        {
            get => base.GetValue<int>();
            set => base.SetValue(value);
        }

        public string ProgressText
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public string ExportFolder
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public string ImportFolder
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        private ChangeViewEventArgs CurrentCtorArgs { get; set; }
        private MessageBase Message { get; } = new MessageBase();
        #endregion Properties

        #region Windows Events

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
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

        private void OnExport(object commandParam)
        {
            if (string.IsNullOrEmpty(this.ExportFolder) == true)
            {
                this.Message.Warning("Verzeichnis", "Es wurde kein Verzeichnis ausgewählt");
                return;
            }

            try
            {
                this.IsProgressOverlay = true;

                this.ExportAllRows(this.ExportFolder);

                this.IsProgressOverlay = false;
            }
            catch (Exception ex)
            {
                App.ErrorMessage(ex, $"Dialog: {this.Name}");
                App.ApplicationExit();
            }
        }

        private void OnImport(object commandParam)
        {
            if (string.IsNullOrEmpty(this.ImportFolder) == true)
            {
                this.Message.Warning("Verzeichnis", "Es wurde kein Verzeichnis ausgewählt");
                return;
            }

            try
            {
                this.IsProgressOverlay = true;

                this.ImportAllRows(this.ImportFolder);

                this.IsProgressOverlay = false;
            }
            catch (Exception ex)
            {
                App.ErrorMessage(ex, $"Dialog: {this.Name}");
                App.ApplicationExit();
            }
        }
        #endregion Command Events

        private void ExportAllRows(string folder)
        {
            string exportSyncFile = string.Empty;
            int countExport = 0;

            try
            {
                if (Directory.Exists(folder) == false)
                {
                    Directory.CreateDirectory(folder);
                }

                this.ProgressText = "Export Inventardaten [InventarTyp]";
                this.ProgressValue = 20;
                Thread.Sleep(500);
                App.DoEvents();

                exportSyncFile = $"{this.ExportFolder}\\InventarTyp.inv";

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    List<InfoBoxNET.Model.InventarTyp> invTyp = ds.Connection.RecordSet<List<InfoBoxNET.Model.InventarTyp>>("SELECT * FROM TAB_InventarTyp").Get().Result;
                    if (invTyp != null && invTyp.Count > 0)
                    {
                        invTyp.ToJson<Model.InventarTyp>(exportSyncFile);
                        countExport = invTyp.Count;
                    }
                }

                this.ProgressText = "Export Inventardaten [VerkaeuferTyp]";
                this.ProgressValue = 40;
                Thread.Sleep(500);
                App.DoEvents();

                exportSyncFile = $"{this.ExportFolder}\\VerkaeuferTyp.inv";

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    List<InfoBoxNET.Model.VerkaeuferTyp> invTyp = ds.Connection.RecordSet<List<InfoBoxNET.Model.VerkaeuferTyp>>("SELECT * FROM TAB_VerkaeuferTyp").Get().Result;
                    if (invTyp != null && invTyp.Count > 0)
                    {
                        invTyp.ToJson<Model.VerkaeuferTyp>(exportSyncFile);
                        countExport = invTyp.Count;
                    }
                }

                this.ProgressText = "Export Inventardaten [Schlagwörter]";
                this.ProgressValue = 60;
                Thread.Sleep(500);
                App.DoEvents();

                exportSyncFile = $"{this.ExportFolder}\\Schlagwoerter.inv";

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    List<InfoBoxNET.Model.Schlagwoerter> schlagwoerters = ds.Connection.RecordSet<List<InfoBoxNET.Model.Schlagwoerter>>("SELECT * FROM TAB_Schlagwoerter").Get().Result;
                    if (schlagwoerters != null && schlagwoerters.Count > 0)
                    {
                        schlagwoerters.ToJson<Model.Schlagwoerter>(exportSyncFile);
                        countExport = schlagwoerters.Count;
                    }
                }

                this.ProgressText = "Export Inventardaten [Inventars]";
                this.ProgressValue = 80;
                Thread.Sleep(500);
                App.DoEvents();

                exportSyncFile = $"{this.ExportFolder}\\Inventars.inv";

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    List<InfoBoxNET.Model.Inventars> inventar = ds.Connection.RecordSet<List<InfoBoxNET.Model.Inventars>>("SELECT * FROM TAB_Inventar").Get().Result;
                    if (inventar != null && inventar.Count > 0)
                    {
                        inventar.ToJson<Model.Inventars>(exportSyncFile);
                        countExport = inventar.Count;
                    }
                }

                this.ProgressValue = 100;
                Thread.Sleep(500);
                App.DoEvents();

                if (countExport == 0)
                {
                    this.Message.Hinweis("Export", "Es sind keine Daten zum exportieren vorhanden.");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("ExportAllRows:", ex);
            }
        }

        private void ImportAllRows(string folder)
        {
            string importSyncFile = string.Empty;
            int countImport = 0;

            try
            {
                if (Directory.Exists(folder) == false)
                {
                    return;
                }

                importSyncFile = $"{this.ImportFolder}\\InventarTyp.inv";
                if (File.Exists(importSyncFile) == false)
                {
                    this.Message.Hinweis("Import", $"Es sind keine Daten zum importieren vorhanden. Die Importdatei {importSyncFile} ist nicht vorhanden.");
                    return;
                }

                string jsonText = File.ReadAllText(importSyncFile);
                List<InfoBoxNET.Model.InventarTyp> importInventarTyp = jsonText.JsonToList<InfoBoxNET.Model.InventarTyp>();
                if (importInventarTyp != null && importInventarTyp.Count > 0)
                {
                    this.ProgressText = "Import Inventar [InventarTyp]";
                    this.ProgressValue = 0;
                    App.DoEvents();

                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        int deleteCount = ds.Connection.RecordSet<int>("DELETE FROM TAB_InventarTyp").Execute().Result;
                        if (deleteCount >= 0)
                        {
                            double stepValue = 0;
                            double maxValue = importInventarTyp.Count;
                            foreach (InfoBoxNET.Model.InventarTyp inventarTyp in importInventarTyp)
                            {
                                stepValue++;
                                this.ProgressValue = Convert.ToInt32(Math.Abs((stepValue / maxValue) * 100));
                                Thread.Sleep(500);
                                App.DoEvents();
                                ds.InsertRow<InfoBoxNET.Model.InventarTyp>(inventarTyp);
                            }
                        }
                    }

                    countImport = importInventarTyp.Count;
                }

                importSyncFile = $"{this.ImportFolder}\\VerkaeuferTyp.inv";
                if (File.Exists(importSyncFile) == false)
                {
                    this.Message.Hinweis("Import", $"Es sind keine Daten zum importieren vorhanden. Die Importdatei {importSyncFile} ist nicht vorhanden.");
                    return;
                }

                jsonText = File.ReadAllText(importSyncFile);
                List<InfoBoxNET.Model.VerkaeuferTyp> importVerkaeuferTyp = jsonText.JsonToList<InfoBoxNET.Model.VerkaeuferTyp>();
                if (importVerkaeuferTyp != null && importVerkaeuferTyp.Count > 0)
                {
                    this.ProgressText = "Import Inventar [VerkaeuferTyp]";
                    this.ProgressValue = 0;
                    App.DoEvents();

                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        int deleteCount = ds.Connection.RecordSet<int>("DELETE FROM TAB_VerkaeuferTyp").Execute().Result;
                        if (deleteCount >= 0)
                        {
                            double stepValue = 0;
                            double maxValue = importVerkaeuferTyp.Count;
                            foreach (InfoBoxNET.Model.VerkaeuferTyp verkaeuferTyp in importVerkaeuferTyp)
                            {
                                stepValue++;
                                this.ProgressValue = Convert.ToInt32(Math.Abs((stepValue / maxValue) * 100));
                                Thread.Sleep(500);
                                App.DoEvents();
                                ds.InsertRow<InfoBoxNET.Model.VerkaeuferTyp>(verkaeuferTyp);
                            }
                        }
                    }

                    countImport = importVerkaeuferTyp.Count;
                }

                importSyncFile = $"{this.ImportFolder}\\Schlagwoerter.inv";
                if (File.Exists(importSyncFile) == false)
                {
                    this.Message.Hinweis("Import", $"Es sind keine Daten zum importieren vorhanden. Die Importdatei {importSyncFile} ist nicht vorhanden.");
                    return;
                }

                jsonText = File.ReadAllText(importSyncFile);
                List<InfoBoxNET.Model.Schlagwoerter> importSchlagwoerter = jsonText.JsonToList<InfoBoxNET.Model.Schlagwoerter>();
                if (importSchlagwoerter != null && importSchlagwoerter.Count > 0)
                {
                    this.ProgressText = "Import Inventar [Schlagwörter]";
                    this.ProgressValue = 0;
                    App.DoEvents();

                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        int deleteCount = ds.Connection.RecordSet<int>("DELETE FROM TAB_Schlagwoerter").Execute().Result;
                        if (deleteCount >= 0)
                        {
                            double stepValue = 0;
                            double maxValue = importSchlagwoerter.Count;
                            foreach (InfoBoxNET.Model.Schlagwoerter schlagwoerter in importSchlagwoerter)
                            {
                                stepValue++;
                                this.ProgressValue = Convert.ToInt32(Math.Abs((stepValue / maxValue) * 100));
                                Thread.Sleep(500);
                                App.DoEvents();
                                ds.InsertRow<InfoBoxNET.Model.Schlagwoerter>(schlagwoerter);
                            }
                        }
                    }

                    countImport = importSchlagwoerter.Count;
                }

                importSyncFile = $"{this.ImportFolder}\\Inventars.inv";
                if (File.Exists(importSyncFile) == false)
                {
                    this.Message.Hinweis("Import", $"Es sind keine Daten zum importieren vorhanden. Die Importdatei {importSyncFile} ist nicht vorhanden.");
                    return;
                }
 
                jsonText = File.ReadAllText(importSyncFile);
                List<InfoBoxNET.Model.Inventars> importInventars = jsonText.JsonToList<InfoBoxNET.Model.Inventars>();
                if (importInventars != null && importInventars.Count > 0)
                {
                    this.ProgressText = "Import Inventar [Inventars]";
                    this.ProgressValue = 0;
                    App.DoEvents();

                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        int deleteCount = ds.Connection.RecordSet<int>("DELETE FROM TAB_Inventar").Execute().Result;
                        if (deleteCount >= 0)
                        {
                            double stepValue = 0;
                            double maxValue = importInventars.Count;
                            foreach (InfoBoxNET.Model.Inventars inventar in importInventars)
                            {
                                stepValue++;
                                this.ProgressValue = Convert.ToInt32(Math.Abs((stepValue / maxValue) * 100));
                                Thread.Sleep(500);
                                App.DoEvents();
                                ds.InsertRow<InfoBoxNET.Model.Inventars>(inventar);
                            }
                        }
                    }

                    countImport = importInventars.Count;
                    if (countImport == 0)
                    {
                        this.Message.Hinweis("Import", "Es sind keine Daten zum importieren vorhanden.");
                    }

                }

                this.ProgressValue = 100;
                Thread.Sleep(500);
                App.DoEvents();

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("ImportAllRows:", ex);
            }
        }
    }
}
