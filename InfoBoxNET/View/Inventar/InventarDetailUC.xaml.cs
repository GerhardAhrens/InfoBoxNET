namespace InfoBoxNET.View
{
    using System.Collections.ObjectModel;
    using System.Data;
    using System.Data.SQLite;
    using System.IO;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Markup;
    using System.Windows.Media;
    using System.Windows.Media.Imaging;

    using InfoBoxNET.Core;
    using InfoBoxNET.Core.Types;
    using InfoBoxNET.Model;

    using Microsoft.Win32;

    /// <summary>
    /// Interaktionslogik für InventarDetailUC.xaml
    /// </summary>
    public partial class InventarDetailUC : UserControlBase
    {
        public InventarDetailUC(Inventars rowView, DataRowAction rowAction = DataRowAction.Change)
        {
            this.InitializeComponent();
            WeakEventManager<UserControl, RoutedEventArgs>.AddHandler(this, "Loaded", this.OnLoaded);
            this.ShowInventarCommand = new CommandBase(commandParam => this.OnShowInventar(commandParam), () => true);
            this.ShowPaymentCommand = new CommandBase(commandParam => this.OnShowPayment(commandParam), () => true);
            this.DoubleClickCommand = new CommandBase(commandParam => this.OnDoubleClick(commandParam), () => true);


            this.CurrentRow = rowView;
            this.RowAction = rowAction;
            this.Background = System.Windows.Media.Brushes.LightBlue;

            this.DataContext = this;
        }

        #region Properties
        public CommandBase ShowInventarCommand { get; private set; }
        public CommandBase ShowPaymentCommand { get; private set; }
        public CommandBase DoubleClickCommand { get; private set; }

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

        public byte[] Photo
        {
            get => base.GetValue<byte[]>();
            set => base.SetValue(value);
        }

        public DrawingImage DrawingSymbol
        {
            get => base.GetValue<DrawingImage>();
            set => base.SetValue(value);
        }

        public Inventars CurrentRow
        {
            get => base.GetValue<Inventars>();
            set => base.SetValue(value);
        }

        public string HeaderInventar
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        public string HeaderPayment
        {
            get => base.GetValue<string>();
            set => base.SetValue(value);
        }

        private byte[] PhotoInventar { get; set; }
        private byte[] PhotoPayment { get; set; }

        public List<Attachment> Attachments { get; set; }

        public ID Id { get; set; }
        public DataRowAction RowAction { get; set; }

        public ObservableCollection<SplitButtonItem> AddButtonInventar { get; } = new();
        public ObservableCollection<SplitButtonItem> AddButtonPayment { get; } = new();

        private MessageBase Message { get; } = new MessageBase();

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
                this.HeaderInventar = "Inventarbild";
                this.HeaderPayment = "Kaufbeleg";

                DrawingImage iconInvAdd = this.CreateDrawingImageFromString("PHADD");
                DrawingImage iconInvDel = this.CreateDrawingImageFromString("PHDEL");

                this.AddButtonInventar.Add(new SplitButtonItem { Content = "Bild hinzufügen/ändern", Icon = iconInvAdd, Command = this.ShowInventarCommand, CommandParameter = "ADD_PIC" });
                this.AddButtonInventar.Add(new SplitButtonItem { Content = "Bild löschen", Icon = iconInvDel, Command = this.ShowInventarCommand, CommandParameter = "DEL_PIC" });

                DrawingImage iconPayAdd = this.CreateDrawingImageFromString("PAYADD");
                DrawingImage iconPayDel = this.CreateDrawingImageFromString("PAYDEL");

                this.AddButtonPayment.Add(new SplitButtonItem { Content = "Zahlung hinzufügen/ändern", Icon = iconPayAdd, Command = this.ShowPaymentCommand, CommandParameter = "ADD_PAY" });
                this.AddButtonPayment.Add(new SplitButtonItem { Content = "Zahlung löschen", Icon = iconPayDel, Command = this.ShowPaymentCommand, CommandParameter = "DEL_PAY" });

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

                        /* Kaufbeleg */
                        this.PhotoPayment = ds.Connection.RecordSet<byte[]>($"SELECT Content FROM TAB_Attachment WHERE ObjectName = '{nameof(Inventars)}' AND ObjectId = '{this.CurrentRow.Id.ToString()}' COLLATE NOCASE AND ContentTyp = 'PAYMENT'").Get().Result;
                        if (this.PhotoPayment != null && this.PhotoPayment.Length > 0)
                        {
                            Guid paymentId = ds.Connection.RecordSet<Guid>($"SELECT Id FROM TAB_Attachment WHERE ObjectName = '{nameof(Inventars)}' AND ObjectId = '{this.CurrentRow.Id.ToString()}' COLLATE NOCASE AND ContentTyp = 'PAYMENT'").Get().Result;
                            ContentType contentType = ContentTypeDetector.Detect(this.PhotoPayment);
                            if (contentType == ContentType.Png || contentType == ContentType.Jpeg)
                            {
                                InfoBoxNET.Model.Attachment photo = new()
                                {
                                    Id = paymentId,
                                    Filename = "Select",
                                    FileExtension = "Raw",
                                    FileDateTime = DateTime.Now,
                                    FileSize = this.PhotoPayment.Length,
                                    Content = this.PhotoPayment,
                                    ContentTyp = "PAYMENT",
                                    ObjectId = this.CurrentRow.Id,
                                    ObjectName = nameof(Inventars),
                                    RowAction = DataRowAction.Nothing.ToString(),
                                };

                                if (this.Attachments == null)
                                {
                                    this.Attachments = new List<Attachment>();
                                }

                                this.Photo = this.PhotoPayment;
                                this.CurrentRow.Photo = this.PhotoPayment;
                                this.Attachments.Add(photo);
                                this.HeaderPayment = "Kaufbeleg (1)";
                            }
                            else
                            {
                                this.PhotoPayment = null;
                                this.Photo = null;
                                this.HeaderPayment = "Kaufbeleg";
                            }
                        }

                        /* Inventar Bild */
                        this.PhotoInventar = ds.Connection.RecordSet<byte[]>($"SELECT Content FROM TAB_Attachment WHERE ObjectName = '{nameof(Inventars)}' AND ObjectId = '{this.CurrentRow.Id.ToString()}' COLLATE NOCASE AND ContentTyp = 'IMAGE'").Get().Result;
                        if (this.PhotoInventar != null && this.PhotoInventar.Length > 0)
                        {
                            Guid photoId = ds.Connection.RecordSet<Guid>($"SELECT Id FROM TAB_Attachment WHERE ObjectName = '{nameof(Inventars)}' AND ObjectId = '{this.CurrentRow.Id.ToString()}' COLLATE NOCASE AND ContentTyp = 'IMAGE'").Get().Result;
                            ContentType contentType = ContentTypeDetector.Detect(this.PhotoInventar);
                            if (contentType == ContentType.Png || contentType == ContentType.Jpeg)
                            {
                                InfoBoxNET.Model.Attachment photo = new()
                                {
                                    Id = photoId,
                                    Filename = "Select",
                                    FileExtension = "Raw",
                                    FileDateTime = DateTime.Now,
                                    FileSize = this.PhotoInventar.Length,
                                    Content = this.PhotoInventar,
                                    ContentTyp = "IMAGE",
                                    ObjectId = this.CurrentRow.Id,
                                    ObjectName = nameof(Inventars),
                                    RowAction = DataRowAction.Nothing.ToString(),
                                };

                                if (this.Attachments == null)
                                {
                                    this.Attachments = new List<Attachment>();
                                }

                                this.Photo = this.PhotoInventar;
                                this.CurrentRow.Photo = this.PhotoInventar;
                                this.Attachments.Add(photo);
                                this.HeaderInventar = "Inventarbild (1)";
                            }
                            else
                            {
                                this.PhotoInventar = null;
                                this.Photo = null;
                                this.HeaderInventar = "Inventarbild";
                            }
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

        #region Command Events
        private async void OnShowPayment(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.ShowPaymentImage)
            {
                if (this.PhotoPayment != null && this.PhotoPayment.Length > 0)
                {
                    this.Photo = this.PhotoPayment;
                    this.CurrentRow.Photo = this.PhotoPayment;
                }
                else
                {
                    this.Photo = null;
                    this.CurrentRow.Photo = null;
                }
            }
            else if (commandParam.ToString() == "ADD_PAY")
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Bild auswählen",
                    Filter = "Bilddateien|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|Alle Dateien|*.*",

                    CheckFileExists = true,
                    Multiselect = false
                };

                if (dialog.ShowDialog() != true)
                {
                    return;
                }

                if (this.PhotoPayment != null && this.PhotoPayment.Length > 0)
                {
                    Attachment att = this.Attachments.Find(f => f.ContentTyp == "PAYMENT");
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        byte[] dataUpdate = File.ReadAllBytes(dialog.FileName);
                        this.LoadBitmap(dataUpdate);
                        this.PhotoPayment = dataUpdate;

                        att.Filename = Path.GetFileName(dialog.FileName);
                        att.FileExtension = Path.GetExtension(dialog.FileName);
                        att.Content = dataUpdate;
                        att.RowAction = DataRowAction.Change.ToString();
                        if (ds.UpdateRow<Attachment>(att) == true)
                        {
                            await Dispatcher.InvokeAsync(() =>
                            {
                                this.CurrentRow.Photo = this.PhotoPayment;
                                this.Photo = this.PhotoPayment;
                            }, System.Windows.Threading.DispatcherPriority.Background);
                        }
                    }

                    return;
                }
                else
                {
                    if (this.Attachments == null)
                    {
                        this.Attachments = new List<Attachment>();
                    }

                    byte[] dataNew = File.ReadAllBytes(dialog.FileName);
                    // Bild vor dem Übernehmen validieren
                    this.LoadBitmap(dataNew);

                    this.PhotoPayment = dataNew;
                    this.Photo = dataNew;
                    this.CurrentRow.Photo = this.PhotoPayment;

                    if (this.PhotoPayment != null && this.PhotoPayment.Length > 0)
                    {
                        InfoBoxNET.Model.Attachment photo = new()
                        {
                            Id = Guid.CreateVersion7(),
                            Filename = "Insert",
                            FileExtension = Path.GetExtension(dialog.FileName),
                            FileDateTime = DateTime.Now,
                            FileSize = this.PhotoPayment.Length,
                            Content = this.PhotoPayment,
                            ContentTyp = "PAYMENT",
                            ObjectId = this.CurrentRow.Id,
                            ObjectName = nameof(Inventars),
                            RowAction = DataRowAction.Add.ToString(),
                        };

                        this.Attachments.Add(photo);
                        this.HeaderPayment = "Kaufbeleg (1)";
                    }
                }
            }
            else if (commandParam.ToString() == "DEL_PAY")
            {
                if (this.Attachments == null)
                {
                    this.Attachments = new List<Attachment>();
                }

                Attachment att = this.Attachments.Find(f => f.ContentTyp == "PAYMENT");
                this.Attachments.Remove(att);
                att.RowAction = DataRowAction.Delete.ToString();
                this.Attachments.Add(att);

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    foreach (Attachment item in this.Attachments)
                    {
                        if (item.RowAction == "Delete")
                        {
                            ds.DeleteRows<Attachment>(item, $"ObjectId = '{item.ObjectId}' COLLATE NOCASE AND [ContentTyp] = 'PAYMENT' AND [ObjectName] = '{item.ObjectName}'");
                        }
                    }
                }

                this.PhotoPayment = null;
                this.Photo = null;
                this.CurrentRow.Photo = null;
                this.HeaderPayment = "Kaufbeleg";
            }

        }

        private async void OnShowInventar(object commandParam)
        {
            if (commandParam is CommandButtons button && button == CommandButtons.ShowInventarImage)
            {
                if (this.PhotoInventar != null && this.PhotoInventar.Length > 0)
                {
                    this.Photo = this.PhotoInventar;
                    this.CurrentRow.Photo = this.PhotoInventar;
                }
                else
                {
                    this.Photo = null;
                    this.CurrentRow.Photo = null;
                }
            }
            else if (commandParam.ToString() == "ADD_PIC")
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Bild auswählen",
                    Filter = "Bilddateien|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|Alle Dateien|*.*",

                    CheckFileExists = true,
                    Multiselect = false
                };

                if (dialog.ShowDialog() != true)
                {
                    return;
                }


                if (this.PhotoInventar != null && this.PhotoInventar.Length > 0)
                {
                    Attachment att = this.Attachments.Find(f => f.ContentTyp == "IMAGE");
                    using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                    {
                        ds.OpenConnection();
                        if (ds.Connection == null)
                        {
                            return;
                        }

                        byte[] dataUpdate = File.ReadAllBytes(dialog.FileName);
                        this.LoadBitmap(dataUpdate);
                        this.PhotoInventar = dataUpdate;

                        att.Filename = Path.GetFileName(dialog.FileName);
                        att.FileExtension = Path.GetExtension(dialog.FileName);
                        att.Content = dataUpdate;
                        att.RowAction = DataRowAction.Change.ToString();
                        if (ds.UpdateRow<Attachment>(att) == true)
                        {
                            await Dispatcher.InvokeAsync(() =>
                            {
                                this.CurrentRow.Photo = this.PhotoInventar;
                                this.Photo = this.PhotoInventar;
                            }, System.Windows.Threading.DispatcherPriority.Background);
                        }
                    }

                    return;
                }
                else
                {
                    if (this.Attachments == null)
                    {
                        this.Attachments = new List<Attachment>();
                    }

                    byte[] dataNew = File.ReadAllBytes(dialog.FileName);
                    // Bild vor dem Übernehmen validieren
                    this.LoadBitmap(dataNew);

                    this.PhotoInventar = dataNew;
                    this.Photo = dataNew;
                    this.CurrentRow.Photo = this.PhotoInventar;

                    if (this.PhotoInventar != null && this.PhotoInventar.Length > 0)
                    {
                        InfoBoxNET.Model.Attachment photo = new()
                        {
                            Id = Guid.CreateVersion7(),
                            Filename = "Insert",
                            FileExtension = Path.GetExtension(dialog.FileName),
                            FileDateTime = DateTime.Now,
                            FileSize = this.PhotoInventar.Length,
                            Content = this.PhotoInventar,
                            ContentTyp = "IMAGE",
                            ObjectId = this.CurrentRow.Id,
                            ObjectName = nameof(Inventars),
                            RowAction = DataRowAction.Add.ToString(),
                        };

                        this.Attachments.Add(photo);
                        this.HeaderInventar = "Inventarbild (1)";
                    }
                }
            }
            else if (commandParam.ToString() == "DEL_PIC")
            {
                if (this.Attachments == null)
                {
                    this.Attachments = new List<Attachment>();
                }

                Attachment att = this.Attachments.Find(f => f.ContentTyp == "IMAGE");
                this.Attachments.Remove(att);
                att.RowAction = DataRowAction.Delete.ToString();
                this.Attachments.Add(att);

                using (DatabaseService ds = new DatabaseService(App.DatabasePath))
                {
                    ds.OpenConnection();
                    if (ds.Connection == null)
                    {
                        return;
                    }

                    foreach (Attachment item in this.Attachments)
                    {
                        if (item.RowAction == "Delete")
                        {
                            ds.DeleteRows<Attachment>(item, $"ObjectId = '{item.ObjectId}' COLLATE NOCASE AND [ContentTyp] = 'IMAGE' AND [ObjectName] = '{item.ObjectName}'");
                        }
                    }
                }

                this.PhotoInventar = null;
                this.Photo = null;
                this.CurrentRow.Photo = null;
                this.HeaderInventar = "Inventarbild";
            }
        }

        private void OnDoubleClick(object commandParam)
        {
            if (commandParam != null && commandParam is byte[] imageBytes && imageBytes.Length > 0)
            {
                ContentType type = ContentTypeDetector.Detect(imageBytes);
                Message.Hinweis("Bild anzeigen", $"Bildtyp: {type.GetMimeType()}\n\nBildgröße: {imageBytes.Length} Bytes");
            }
        }

        #endregion Command Events

        #region Helper Methoden
        private BitmapImage LoadBitmap(byte[] data)
        {
            using var stream = new MemoryStream(data);

            var bitmap = new BitmapImage();

            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();

            bitmap.Freeze();

            return bitmap;
        }

        private DrawingImage CreateDrawingImageFromString(string typ)
        {
            return (DrawingImage)XamlReader.Parse(GetIconText(typ));
        }

        private string GetIconText(string typ)
        {
            string iconText = string.Empty;

            if (typ == "PHADD")
            {
                iconText = @"
                            <DrawingImage 
                            xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                            <DrawingImage.Drawing>
                                <DrawingGroup>
                                    <DrawingGroup.Transform>
                                        <ScaleTransform ScaleX=""0.25"" ScaleY=""0.25"" />
                                    </DrawingGroup.Transform>
        
                                    <GeometryDrawing Brush=""#FFFBE7B7"" Geometry=""F1M234.049,184.229L0,184.229 0,0 234.049,0 234.049,184.229z"" />
                                    <GeometryDrawing Brush=""#FF85CCE3"" Geometry=""F1M207.654,159.371L26.395,159.371 26.395,24.857 207.654,24.857 207.654,159.371z"" />
                                    <GeometryDrawing Brush=""#FFFCC943"" Geometry=""F1M194.775,49.528C194.775,50.086 187.536,50.345 187.49,50.892 187.446,51.448 194.544,52.882 194.454,53.424 194.364,53.973 187.181,53.04 187.046,53.574 186.91,54.113 193.674,56.701 193.495,57.222 193.314,57.748 186.387,55.636 186.166,56.141 185.942,56.649 192.184,60.322 191.921,60.808 191.656,61.295 185.172,58.068 184.869,58.531 184.566,58.995 190.117,63.646 189.777,64.081 189.438,64.518 183.571,60.271 183.196,60.677 182.821,61.084 187.536,66.582 187.129,66.957 186.723,67.332 181.63,62.182 181.193,62.522 180.758,62.862 184.509,69.058 184.045,69.36 183.583,69.663 179.406,63.747 178.917,64.011 178.433,64.275 181.113,71.004 180.604,71.227 180.099,71.448 176.957,64.924 176.432,65.104 175.91,65.283 177.438,72.362 176.9,72.499 176.366,72.633 174.35,65.677 173.8,65.769 173.257,65.858 173.594,73.093 173.038,73.139 172.49,73.183 171.643,65.991 171.084,65.991 170.525,65.991 169.678,73.183 169.132,73.139 168.576,73.093 168.911,65.858 168.37,65.769 167.82,65.677 165.803,72.633 165.27,72.499 164.73,72.362 166.259,65.283 165.736,65.104 165.211,64.924 162.069,71.447 161.565,71.227 161.056,71.003 163.734,64.274 163.25,64.011 162.763,63.747 158.585,69.663 158.123,69.36 157.659,69.057 161.41,62.861 160.975,62.521 160.538,62.182 155.444,67.331 155.038,66.956 154.632,66.582 159.347,61.084 158.971,60.676 158.597,60.27 152.73,64.517 152.391,64.081 152.051,63.645 157.602,58.993 157.298,58.53 156.996,58.067 150.512,61.294 150.248,60.807 149.984,60.322 156.226,56.649 156.003,56.141 155.78,55.636 148.854,57.747 148.673,57.222 148.494,56.701 155.258,54.112 155.122,53.573 154.986,53.04 147.805,53.973 147.714,53.424 147.624,52.882 154.723,51.448 154.677,50.892 154.634,50.345 147.395,50.086 147.395,49.528 147.395,48.969 154.634,48.711 154.677,48.164 154.723,47.609 147.624,46.174 147.714,45.632 147.805,45.082 154.986,46.016 155.122,45.482 155.258,44.943 148.494,42.355 148.673,41.834 148.854,41.308 155.781,43.419 156.004,42.915 156.227,42.407 149.984,38.733 150.249,38.248 150.512,37.76 156.997,40.987 157.298,40.525 157.602,40.062 152.051,35.411 152.391,34.974 152.731,34.538 158.598,38.785 158.972,38.379 159.347,37.971 154.632,32.473 155.039,32.099 155.446,31.724 160.538,36.875 160.975,36.534 161.41,36.194 157.66,29.998 158.124,29.695 158.586,29.392 162.764,35.309 163.25,35.044 163.734,34.781 161.057,28.052 161.565,27.83 162.069,27.607 165.211,34.133 165.736,33.952 166.259,33.773 164.73,26.694 165.27,26.557 165.803,26.423 167.82,33.378 168.37,33.288 168.913,33.198 168.576,25.962 169.132,25.918 169.678,25.873 170.525,33.065 171.084,33.065 171.643,33.065 172.49,25.872 173.038,25.917 173.594,25.962 173.257,33.198 173.8,33.288 174.35,33.378 176.366,26.423 176.9,26.557 177.438,26.694 175.91,33.773 176.432,33.953 176.958,34.133 180.099,27.607 180.604,27.83 181.113,28.053 178.434,34.781 178.92,35.044 179.406,35.309 183.584,29.393 184.046,29.696 184.509,29.999 180.758,36.195 181.194,36.535 181.631,36.875 186.723,31.725 187.129,32.099 187.536,32.474 182.822,37.972 183.196,38.379 183.572,38.786 189.438,34.539 189.779,34.975 190.119,35.411 184.566,40.063 184.871,40.526 185.173,40.988 191.656,37.761 191.921,38.249 192.184,38.734 185.942,42.407 186.166,42.916 186.387,43.419 193.316,41.309 193.495,41.834 193.676,42.355 186.91,44.944 187.048,45.483 187.181,46.017 194.364,45.082 194.454,45.632 194.544,46.174 187.446,47.609 187.49,48.164 187.536,48.711 194.775,48.969 194.775,49.528z"" />
                                    <GeometryDrawing Brush=""#FFE8E8E9"" Geometry=""F1M169.101,58.202C167.151,58.202 165.337,58.725 163.81,59.625 160.023,54.636 153.814,51.381 146.791,51.381 136.024,51.381 127.164,59.028 126.032,68.852 119.437,69.262 114.221,74.425 114.221,80.738 114.221,87.319 119.888,92.654 126.879,92.654 130.88,92.654 134.444,90.905 136.764,88.177 139.74,89.709 143.157,90.581 146.791,90.581 156.434,90.581 164.543,84.449 166.948,76.114 167.642,76.256 168.361,76.335 169.101,76.335 174.537,76.335 178.944,72.275 178.944,67.268 178.944,62.261 174.537,58.202 169.101,58.202z"" />
                                    <GeometryDrawing Brush=""#FFE9EEF1"" Geometry=""F1M171.4,68.822C163.311,68.822 156.535,73.573 154.74,79.958 153.141,79.624 151.439,79.443 149.672,79.443 140.374,79.443 132.836,84.431 132.836,90.582 132.836,96.733 140.374,101.721 149.672,101.721 155.737,101.721 161.05,99.599 164.015,96.418 166.251,97.325 168.756,97.833 171.4,97.833 180.859,97.833 188.529,91.339 188.529,83.327 188.529,75.316 180.859,68.822 171.4,68.822z"" />
                                    <GeometryDrawing Brush=""#FFABBB00"" Geometry=""F1M157.658,129.921C131.513,139.108 122.324,111.547 80.631,108.976 53.886,107.327 35.879,114.664 26.395,120.14L26.395,159.371 207.654,159.371 207.654,111.596C191.459,117.656,171.286,125.133,157.658,129.921z"" />
                                    <GeometryDrawing Brush=""#FFE8E8E9"" Geometry=""F1M77.259,40.764C76.189,40.764 75.194,41.051 74.354,41.545 72.277,38.807 68.869,37.02 65.013,37.02 59.104,37.02 54.239,41.218 53.618,46.611 49.998,46.835 47.134,49.67 47.134,53.134 47.134,56.747 50.245,59.676 54.083,59.676 56.279,59.676 58.235,58.716 59.509,57.218 61.143,58.059 63.018,58.538 65.013,58.538 70.306,58.538 74.758,55.171 76.078,50.597 76.458,50.674 76.853,50.717 77.259,50.717 80.243,50.717 82.663,48.49 82.663,45.741 82.663,42.992 80.243,40.764 77.259,40.764z"" />
                                    <GeometryDrawing Brush=""#FFE9EEF1"" Geometry=""F1M78.522,46.594C74.081,46.594 70.362,49.202 69.376,52.706 68.499,52.523 67.564,52.424 66.595,52.424 61.491,52.424 57.353,55.162 57.353,58.539 57.353,61.915 61.491,64.653 66.595,64.653 69.924,64.653 72.84,63.488 74.467,61.742 75.695,62.24 77.07,62.519 78.522,62.519 83.714,62.519 87.924,58.954 87.924,54.557 87.924,50.158 83.714,46.594 78.522,46.594z"" />
        
                                </DrawingGroup>
                            </DrawingImage.Drawing>
                        </DrawingImage>";
            }
            else if (typ == "PHDEL")
            {
                iconText = @"
                        <DrawingImage
                            xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                            <DrawingImage.Drawing>
                                <DrawingGroup>
                                    <DrawingGroup.Transform>
                                        <ScaleTransform ScaleX=""0.25"" ScaleY=""0.25"" />
                                    </DrawingGroup.Transform>
        
                                    <GeometryDrawing Brush=""#FFD34B31"" Geometry=""M124.152,97.443L189.352,32.244C196.727,24.869 196.727,12.91 189.352,5.535 181.977,-1.84 170.016,-1.84 162.641,5.535L97.443,70.736 32.238,5.531C24.863,-1.844 12.906,-1.844 5.531,5.531 -1.844,12.906 -1.844,24.865 5.531,32.24L70.734,97.443 5.537,162.641C-1.838,170.016 -1.838,181.977 5.537,189.348 12.912,196.723 24.869,196.723 32.244,189.348L97.443,124.152 162.637,189.344C170.012,196.723 181.969,196.723 189.344,189.344 196.719,181.969 196.719,170.012 189.344,162.637L124.152,97.443z"" />
        
                                </DrawingGroup>
                            </DrawingImage.Drawing>
                        </DrawingImage>";
            }
            else if (typ == "PAYADD")
            {
                iconText = @"
                        <DrawingImage
                            xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"">
                            <DrawingImage.Drawing>
                                <DrawingGroup>
        
                                    <!--  Kassenbon  -->
                                    <GeometryDrawing Brush=""#FFFFFFFF"" Geometry=""M5,2 H19 V19 L17.25,21 L15.5,19 L13.75,21 L12,19 L10.25,21 L8.5,19 L6.75,21 L5,19 Z"">
                                        <GeometryDrawing.Pen>
                                            <Pen
                                                Brush=""#FF606060""
                                                LineJoin=""Round""
                                                Thickness=""1.4"" />
                                        </GeometryDrawing.Pen>
                                    </GeometryDrawing>
        
                                    <!--  Rechnungsüberschrift  -->
                                    <GeometryDrawing Brush=""#FF1976D2"" Geometry=""M8,5 H16 V6.5 H8 Z"" />
        
                                    <!--  Artikelpositionen  -->
                                    <GeometryDrawing Brush=""#FF808080"" Geometry=""M7.5,9 H12 V10 H7.5 Z M14,9 H16.5 V10 H14 Z M7.5,12 H12 V13 H7.5 Z  M14,12 H16.5 V13 H14 Z"" />
        
                                    <!--  Trennlinie  -->
                                    <GeometryDrawing Brush=""{x:Null}"">
                                        <GeometryDrawing.Pen>
                                            <Pen Brush=""#FF909090"" Thickness=""0.9"">
                                                <Pen.DashStyle>
                                                    <DashStyle Dashes=""2,1"" />
                                                </Pen.DashStyle>
                                            </Pen>
                                        </GeometryDrawing.Pen>
                                        <GeometryDrawing.Geometry>
                                            <LineGeometry StartPoint=""7.5,15"" EndPoint=""16.5,15"" />
                                        </GeometryDrawing.Geometry>
                                    </GeometryDrawing>
        
                                    <!--  Gesamtsumme  -->
                                    <GeometryDrawing Brush=""#FF1976D2"" Geometry=""M7.5,16.5 H16.5 V18 H7.5 Z"" />
        
                                    <!--  Euro-Symbol als geometrische Darstellung  -->
                                    <GeometryDrawing Brush=""#FFFFFFFF"" Geometry=""M18,10 C17.2,9.2 16.3,9 15.5,9 C13.8,9 12.8,10.2 12.8,12 C12.8,13.8 13.8,15 15.5,15 C16.3,15 17.2,14.8 18,14"">
                                        <GeometryDrawing.Pen>
                                            <Pen
                                                Brush=""#FF4CAF50""
                                                EndLineCap=""Round""
                                                StartLineCap=""Round""
                                                Thickness=""1.4"" />
                                        </GeometryDrawing.Pen>
                                    </GeometryDrawing>
        
                                    <!--  Euro Querstriche  -->
                                    <GeometryDrawing Brush=""{x:Null}"">
                                        <GeometryDrawing.Pen>
                                            <Pen
                                                Brush=""#FF4CAF50""
                                                StartLineCap=""Round""
                                                Thickness=""1.2"" />
                                        </GeometryDrawing.Pen>
                                        <GeometryDrawing.Geometry>
                                            <GeometryGroup>
                                                <LineGeometry StartPoint=""12.2,11"" EndPoint=""16.8,11"" />
                                                <LineGeometry StartPoint=""12.2,12.8"" EndPoint=""16.8,12.8"" />
                                            </GeometryGroup>
                                        </GeometryDrawing.Geometry>
                                    </GeometryDrawing>
        
                                </DrawingGroup>
                            </DrawingImage.Drawing>
                        </DrawingImage>";
            }
            else if (typ == "PAYDEL")
            {
                iconText = @"
                        <DrawingImage
                            xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                            <DrawingImage.Drawing>
                                <DrawingGroup>
                                    <DrawingGroup.Transform>
                                        <ScaleTransform ScaleX=""0.25"" ScaleY=""0.25"" />
                                    </DrawingGroup.Transform>
        
                                    <GeometryDrawing Brush=""#FFD34B31"" Geometry=""M124.152,97.443L189.352,32.244C196.727,24.869 196.727,12.91 189.352,5.535 181.977,-1.84 170.016,-1.84 162.641,5.535L97.443,70.736 32.238,5.531C24.863,-1.844 12.906,-1.844 5.531,5.531 -1.844,12.906 -1.844,24.865 5.531,32.24L70.734,97.443 5.537,162.641C-1.838,170.016 -1.838,181.977 5.537,189.348 12.912,196.723 24.869,196.723 32.244,189.348L97.443,124.152 162.637,189.344C170.012,196.723 181.969,196.723 189.344,189.344 196.719,181.969 196.719,170.012 189.344,162.637L124.152,97.443z"" />
        
                                </DrawingGroup>
                            </DrawingImage.Drawing>
                        </DrawingImage>";
            }
            else
            {
                iconText = @"
                        <DrawingImage
                            xmlns = ""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
                            <DrawingImage.Drawing>
                                <GeometryDrawing Brush = ""Black"" Geometry = ""M 0,0 L 16,0 16,16 0,16 Z"" />
                            </DrawingImage.Drawing>
                        </DrawingImage>";
            }

            return iconText;
        }
        #endregion Helper Methoden

    }
}
