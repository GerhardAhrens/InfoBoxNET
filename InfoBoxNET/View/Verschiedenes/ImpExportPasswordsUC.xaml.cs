//-----------------------------------------------------------------------
// <copyright file="ImpExportPasswordsUC.cs" company="Lifeprojects.de">
//     Class: ImpExportPasswordsUC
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

    using DocumentFormat.OpenXml.Bibliography;

    using InfoBoxNET.Core;
    using InfoBoxNET.Core.Enums;
    using InfoBoxNET.Model;

    /// <summary>
    /// Interaktionslogik für ImpExportPasswordsUC.xaml
    /// </summary>
    public partial class ImpExportPasswordsUC : UserControlBase
    {
        public ImpExportPasswordsUC(ChangeViewEventArgs args) : base(typeof(ImpExportPasswordsUC))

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

            try
            {
                if (string.IsNullOrEmpty(this.ExportFolder) == true)
                {
                    this.Message.Warning("Verzeichnis", "Es wurde kein Verzeichnis ausgewählt");
                    return;
                }

                exportSyncFile = $"{this.ExportFolder}\\PasswortSync.Tag";

                if (Directory.Exists(folder) == false)
                {
                    Directory.CreateDirectory(folder);
                }

                this.ProgressText = "Export Passwortdaten [Region]";
                this.ProgressValue = 33;
                Thread.Sleep(500);
                App.DoEvents();

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    List<InfoBoxNET.Model.Region> regions = ds.Connection.RecordSet<List<InfoBoxNET.Model.Region>>("SELECT * FROM TAB_Region").Get().Result;
                    if (regions != null && regions.Count > 0)
                    {
                        regions.ToJson<Model.Region>(exportSyncFile);
                    }
                }

                this.ProgressText = "Export Passwortdaten [Passwörter/Pin/Lizenzen]";
                this.ProgressValue = 66;
                Thread.Sleep(500);
                App.DoEvents();

                exportSyncFile = $"{this.ExportFolder}\\PasswortSync.Passwort";
                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    List<InfoBoxNET.Model.PasswordPin> regions = ds.Connection.RecordSet<List<InfoBoxNET.Model.PasswordPin>>("SELECT * FROM TAB_PasswordPin").Get().Result;
                    if (regions != null && regions.Count > 0)
                    {
                        regions.ToJson<Model.PasswordPin>(exportSyncFile);
                    }

                    this.ProgressText = "Export Passwortdaten [Attachments]";
                    this.ProgressValue = 0;
                    App.DoEvents();

                    exportSyncFile = $"{this.ExportFolder}\\PasswortSync.Attachment";
                    List<InfoBoxNET.Model.Attachment> attachments = ds.Connection.RecordSet<List<InfoBoxNET.Model.Attachment>>("SELECT * FROM TAB_Attachment WHERE ObjectName = 'PasswordPin'").Get().Result;
                    if (attachments != null && attachments.Count > 0)
                    {
                        double maxValue = attachments.Count;
                        double stepValue = 0;

                        attachments.ToJson<Model.Attachment>(exportSyncFile);

                        string attachmentPath = Path.Combine(this.ExportFolder, $"Attachments{nameof(PasswordPin)}");
                        if (Directory.Exists(attachmentPath) == false)
                        {
                            Directory.CreateDirectory(attachmentPath);
                        }

                        foreach (Attachment row in attachments)
                        {
                            ID objectId = row.ObjectId;
                            byte[] content = row.Content;
                            string extension = row.FileExtension;
                            File.WriteAllBytes(Path.Combine(attachmentPath, $"{objectId}.{extension}"), content);

                            stepValue++;
                            this.ProgressValue = Convert.ToInt32(Math.Abs((stepValue / maxValue) * 100));
                            Thread.Sleep(100);
                            App.DoEvents();

                        }
                    }
                }

                this.ProgressValue = 100;
                Thread.Sleep(500);
                App.DoEvents();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("ExportAllRows:", ex);
            }
        }

        private void ImportAllRows(string folder)
        {
            string importSyncFile = string.Empty;
            string symbol = string.Empty;

            try
            {
                symbol = "<DrawingImage\r\n    xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"\r\n    xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"\r\n    x:Key=\"MySymbol\">\r\n    <DrawingImage.Drawing>\r\n        <GeometryDrawing\r\n            Brush=\"Transparent\"\r\n            Geometry=\"M 0,0 L 16,0 16,16 0,16 Z\" />\r\n    </DrawingImage.Drawing>\r\n</DrawingImage>";
                importSyncFile = $"{this.ImportFolder}\\PasswortSync.Tag";
                if (File.Exists(importSyncFile) == false)
                {
                    return;
                }

                string jsonText = File.ReadAllText(importSyncFile);
                List<InfoBoxNET.Model.Region> importRegion = jsonText.JsonToList<InfoBoxNET.Model.Region>();
                if (importRegion != null || importRegion.Count > 0)
                {
                    this.ProgressText = "Import Passwortdaten [Region]";
                    this.ProgressValue = 0;
                    App.DoEvents();

                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        int deleteCount = ds.Connection.RecordSet<int>("DELETE FROM TAB_Region").Execute().Result;
                        if (deleteCount >= 0)
                        {
                            double stepValue = 0;
                            double maxValue = importRegion.Count;
                            foreach (InfoBoxNET.Model.Region region in importRegion)
                            {
                                stepValue++;
                                this.ProgressValue = Convert.ToInt32(Math.Abs((stepValue / maxValue) * 100));
                                Thread.Sleep(500);
                                App.DoEvents();
                                ds.InsertRow<InfoBoxNET.Model.Region>(region);
                            }
                        }
                    }
                }

                importSyncFile = $"{this.ImportFolder}\\PasswortSync.Passwort";
                if (File.Exists(importSyncFile) == false)
                {
                    return;
                }

                jsonText = File.ReadAllText(importSyncFile);
                List<InfoBoxNET.Model.PasswordPin> importPass = jsonText.JsonToList<InfoBoxNET.Model.PasswordPin>();
                if (importPass != null || importPass.Count > 0)
                {
                    this.ProgressText = "Import Passwortdaten [Passwörter/Pin/Lizenzen]";
                    this.ProgressValue = 0;
                    App.DoEvents();

                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        int deleteCount = ds.Connection.RecordSet<int>("DELETE FROM TAB_PasswordPin").Execute().Result;
                        if (deleteCount >= 0)
                        {
                            this.IsProgressOverlay = true;
                            double stepValue = 0;
                            double maxValue = importPass.Count;
                            foreach (InfoBoxNET.Model.PasswordPin pass in importPass)
                            {
                                stepValue++;
                                this.ProgressValue = Convert.ToInt32(Math.Abs((stepValue / maxValue) * 100));
                                Thread.Sleep(100);
                                App.DoEvents();

                                string symbolColor = string.Empty;
                                if (pass.AccessTyp == AccessTyp.None)
                                {
                                    symbolColor = symbol.Replace("Transparent", "Transparent");
                                }
                                else if (pass.AccessTyp == AccessTyp.Passwort)
                                {
                                    symbolColor = symbol.Replace("Transparent", "Orange");
                                }
                                else if (pass.AccessTyp == AccessTyp.Pin)
                                {
                                    symbolColor = symbol.Replace("Transparent", "Blue");
                                }
                                else if (pass.AccessTyp == AccessTyp.Website)
                                {
                                    symbolColor = symbol.Replace("Transparent", "Green");
                                }
                                else if (pass.AccessTyp == AccessTyp.License)
                                {
                                    symbolColor = symbol.Replace("Transparent", "Yellow");
                                }

                                pass.AccessSymbol = symbolColor;
                                pass.Version = 0;
                                pass.LastExport = DateTime.MinValue;
                                pass.ShowLast = DateTime.MinValue;
                                pass.IsShowLast = false;
                                pass.SyncHash = string.Empty;
                                ds.InsertRow<InfoBoxNET.Model.PasswordPin>(pass);
                                App.DoEvents();
                            }
                        }
                    }
                }

                importSyncFile = Path.Combine(this.ImportFolder, $"Attachments{ nameof(PasswordPin)}");
                if (Directory.Exists(importSyncFile) == false)
                {
                    return;
                }

                List<FileInfo> importFiles = new List<FileInfo>();
                foreach (string file in Directory.GetFiles(importSyncFile))
                {
                    importFiles.Add(new FileInfo(file));
                }

                if (importFiles != null || importFiles.Count > 0)
                {
                    this.ProgressText = "Import Passwortdaten [Attachments]";
                    this.ProgressValue = 0;
                    App.DoEvents();

                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        int deleteCount = ds.Connection.RecordSet<int>("DELETE FROM TAB_Attachment").Execute().Result;
                        if (deleteCount >= 0)
                        {
                            this.IsProgressOverlay = true;
                            double stepValue = 0;
                            double maxValue = importFiles.Count;
                            foreach (FileInfo item in importFiles)
                            {
                                stepValue++;
                                this.ProgressValue = Convert.ToInt32(Math.Abs((stepValue / maxValue) * 100));
                                Thread.Sleep(100);
                                App.DoEvents();
                                byte[] fileData = File.ReadAllBytes(item.FullName);
                                InfoBoxNET.Model.Attachment attachment = new InfoBoxNET.Model.Attachment()
                                {
                                    Filename = item.Name,
                                    FileExtension = item.Extension,
                                    FileDateTime = item.LastWriteTime,
                                    FileSize = item.Length,
                                    Content = fileData,
                                    ObjectId = new Guid(Path.GetFileNameWithoutExtension(item.Name).Replace(".","")),
                                    ObjectName = "PasswordPin",
                                };

                                ds.InsertRow<InfoBoxNET.Model.Attachment>(attachment);
                                App.DoEvents();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("ImportAllRows:", ex);
            }
        }

    }
}
