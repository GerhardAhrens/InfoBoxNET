namespace System.Windows.Controls
{
    using System.Collections;
    using System.ComponentModel;
    using System.Globalization;
    using System.Windows.Data;
    using System.Windows.Documents;
    using System.Windows.Input;
    using System.Windows.Media;

    public class AdvancedListView : ListView
    {
        private readonly SortingManager _sortingManager;
        private readonly FilterManager _filterManager;
        private RowNumberGridViewColumn _rowNumberColumn;
        private Point _rightClickPosition;
        private ListViewItem _rightClickedRow;
        private GridViewColumn _rightClickedColumn; private bool _rowNumberInitialized;
        private DataTemplate _rowNumberTemplate;

        public event EventHandler FilterChanged;
        public event EventHandler StatusChanged;

        static AdvancedListView()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AdvancedListView), new FrameworkPropertyMetadata(typeof(AdvancedListView)));
        }

        public AdvancedListView()
        {
            _sortingManager = new SortingManager(this);
            _filterManager = new FilterManager(this);

            AddHandler(GridViewColumnHeader.ClickEvent, new RoutedEventHandler(OnColumnHeaderClick));
            AddHandler(UIElement.PreviewMouseRightButtonDownEvent, new MouseButtonEventHandler(OnPreviewMouseRightButtonDown), true);

            // ContextMenu einmalig erzeugen.
            ContextMenu = new ContextMenu();

            // Event direkt registrieren.
            ContextMenu.Opened += ContextMenu_Opened;

            MouseDoubleClick += AdvancedListView_MouseDoubleClick;
        }

        public bool IsFilterActive => _filterManager.IsFilterActive;

        public int VisibleRowCount => _filterManager.VisibleRowCount;

        public int TotalRowCount => _filterManager.TotalRowCount;

        internal double EffectiveRowNumberWidth => ShowRowNumbers == true ? _rowNumberColumn == null ? 40.0 :_rowNumberColumn.Width : 0.0;

        public Func<CellStyleRequest, CellStyleInfo> CellStyleProvider
        {
            get;
            set;
        }

        #region EnableSorting

        public static readonly DependencyProperty EnableSortingProperty =
            DependencyProperty.Register(
                nameof(EnableSorting),
                typeof(bool),
                typeof(AdvancedListView),
                new PropertyMetadata(true));

        public bool EnableSorting
        {
            get => (bool)GetValue(EnableSortingProperty);
            set => SetValue(EnableSortingProperty, value);
        }

        #endregion

        #region ShowRowNumbers

        public static readonly DependencyProperty ShowRowNumbersProperty =
            DependencyProperty.Register(
                nameof(ShowRowNumbers),
                typeof(bool),
                typeof(AdvancedListView),
                new PropertyMetadata(false, OnShowRowNumbersChanged));

        public bool ShowRowNumbers
        {
            get => (bool)GetValue(ShowRowNumbersProperty);
            set => SetValue(ShowRowNumbersProperty, value);
        }

        #endregion

        #region AutoScrollToSelectedItem

        public static readonly DependencyProperty AutoScrollToSelectedItemProperty =
            DependencyProperty.Register(
                nameof(AutoScrollToSelectedItem),
                typeof(bool),
                typeof(AdvancedListView),
                new PropertyMetadata(false));

        public bool AutoScrollToSelectedItem
        {
            get => (bool)GetValue(AutoScrollToSelectedItemProperty);
            set => SetValue(AutoScrollToSelectedItemProperty, value);
        }

        #endregion

        #region ShowFilterRow

        public static readonly DependencyProperty ShowFilterRowProperty =
            DependencyProperty.Register(
                nameof(ShowFilterRow),
                typeof(bool),
                typeof(AdvancedListView),
                new PropertyMetadata(false));

        public bool ShowFilterRow
        {
            get => (bool)GetValue(ShowFilterRowProperty);
            set => SetValue(ShowFilterRowProperty, value);
        }
        #endregion

        #region FilterTemplate

        public static readonly DependencyProperty FilterTemplateProperty =
            DependencyProperty.Register(
                nameof(FilterTemplate),
                typeof(DataTemplate),
                typeof(AdvancedListView));

        public DataTemplate FilterTemplate
        {
            get => (DataTemplate)GetValue(FilterTemplateProperty);
            set => SetValue(FilterTemplateProperty, value);
        }

        #endregion

        #region SelectedItemChangedCommand

        public static readonly DependencyProperty SelectedItemChangedCommandProperty =
            DependencyProperty.Register(
                nameof(SelectedItemChangedCommand),
                typeof(ICommand),
                typeof(AdvancedListView));

        public ICommand SelectedItemChangedCommand
        {
            get => (ICommand)GetValue(SelectedItemChangedCommandProperty);
            set => SetValue(SelectedItemChangedCommandProperty, value);
        }

        #endregion

        #region DoubleClickCommand

        public static readonly DependencyProperty DoubleClickCommandProperty =
            DependencyProperty.Register(
                nameof(DoubleClickCommand),
                typeof(ICommand),
                typeof(AdvancedListView));

        public ICommand DoubleClickCommand
        {
            get => (ICommand)GetValue(DoubleClickCommandProperty);
            set => SetValue(DoubleClickCommandProperty, value);
        }

        #endregion

        #region ContextMenuCommand

        public static readonly DependencyProperty ContextMenuCommandProperty =
            DependencyProperty.Register(
                nameof(ContextMenuCommand),
                typeof(ICommand),
                typeof(AdvancedListView));

        public ICommand ContextMenuCommand
        {
            get => (ICommand)GetValue(ContextMenuCommandProperty);
            set => SetValue(ContextMenuCommandProperty, value);
        }

        #endregion

        #region RowNumberTextStyle
        public static readonly DependencyProperty RowNumberTextStyleProperty =
            DependencyProperty.Register(
                nameof(RowNumberTextStyle),
                typeof(Style),
                typeof(AdvancedListView),
                new PropertyMetadata(null));

        public Style RowNumberTextStyle
        {
            get => (Style)GetValue(RowNumberTextStyleProperty);
            set => SetValue(RowNumberTextStyleProperty, value);
        }
        #endregion RowNumberTextStyle

        #region RowNumberHeader
        public static readonly DependencyProperty RowNumberHeaderProperty =
            DependencyProperty.Register(
                nameof(RowNumberHeader),
                typeof(string),
                typeof(AdvancedListView),
                new PropertyMetadata("#", OnRowNumberPropertyChanged));

        public string RowNumberHeader
        {
            get => (string)GetValue(RowNumberHeaderProperty);
            set => SetValue(RowNumberHeaderProperty, value);
        }
        #endregion RowNumberHeader

        #region RowNumberWidth
        public static readonly DependencyProperty RowNumberWidthProperty =
            DependencyProperty.Register(
                nameof(RowNumberWidth),
                typeof(double),
                typeof(AdvancedListView),
                new PropertyMetadata(45.0, OnRowNumberPropertyChanged));

        public double RowNumberWidth
        {
            get => (double)GetValue(RowNumberWidthProperty);
            set => SetValue(RowNumberWidthProperty, value);
        }
        #endregion RowNumberWidth

        #region StatusRow

        internal void RaiseStatusChanged()
        {
            StatusChanged?.Invoke(this, EventArgs.Empty);
        }

        internal void RaiseFilterChanged()
        {
            FilterChanged?.Invoke(this, EventArgs.Empty);
        }


        #endregion StatusRow

        #region Zeilenhöhe für alle Columns
        public static readonly DependencyProperty RowHeightProperty =
            DependencyProperty.Register(nameof(RowHeight), typeof(double), typeof(AdvancedListView), new PropertyMetadata(double.NaN, OnRowHeightChanged));

        public double RowHeight
        {
            get => (double)GetValue(RowHeightProperty);
            set => SetValue(RowHeightProperty, value);
        }

        private static void OnRowHeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not AdvancedListView listView)
                return;

            listView.UpdateRowHeight();
        }

        private void UpdateRowHeight()
        {
            double height = RowHeight;

            if (!double.IsNaN(height) && (!double.IsFinite(height) || height <= 0))
            {
                throw new ArgumentOutOfRangeException(nameof(RowHeight), "Die Zeilenhöhe muss größer als 0 sein oder NaN betragen.");
            }

            ItemContainerStyle ??= new Style(typeof(ListViewItem));

            ItemContainerStyle.Setters.Remove(ItemContainerStyle.Setters.OfType<Setter>() .FirstOrDefault(s => s.Property == FrameworkElement.HeightProperty));

            if (!double.IsNaN(height))
            {
                ItemContainerStyle.Setters.Add(new Setter(FrameworkElement.HeightProperty, height));
            }

        }
        #endregion Zeilenhöhe für alle Columns festlegen


        protected override void OnItemsSourceChanged(IEnumerable oldValue, IEnumerable newValue)
        {
            base.OnItemsSourceChanged(oldValue, newValue);

            RaiseStatusChanged();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            this.InitializeColumns();
        }

        private void InitializeColumns()
        {
            this.PrepareColumns();
            this.UpdateRowNumberColumn();
            this.RegisterColumns();
        }

        private void OnPreviewMouseRightButtonDown(object sender,MouseButtonEventArgs e)
        {
            _rightClickPosition = e.GetPosition(this);

            _rightClickedRow = null;
            _rightClickedColumn = null;

            if (View is not GridView gridView)
                return;

            DependencyObject current = VisualTreeHelper.HitTest(this, _rightClickPosition)?.VisualHit;

            GridViewRowPresenter rowPresenter = null;

            while (current != null && current != this)
            {
                if (current is ListViewItem item)
                    _rightClickedRow = item;

                if (current is GridViewRowPresenter presenter)
                    rowPresenter = presenter;

                current = VisualTreeHelper.GetParent(current);
            }

            if (rowPresenter == null)
                return;

            Point position = TranslatePoint(
                _rightClickPosition,
                rowPresenter);

            double x = position.X;

            foreach (GridViewColumn column in gridView.Columns)
            {
                double width = column.ActualWidth;

                if (x >= 0 && x < width)
                {
                    _rightClickedColumn = column;
                    break;
                }

                x -= width;
            }
        }

        private void ContextMenu_Opened(object sender, RoutedEventArgs e)
        {
            if (ContextMenuCommand == null)
                return;

            if (sender is not ContextMenu menu)
                return;

            object clickedItem = null;

            if (_rightClickedRow != null)
            {
                clickedItem = ItemContainerGenerator.ItemFromContainer(_rightClickedRow);
            }

            string webUrl = null;

            if (_rightClickedColumn is AdvancedWebColumn webColumn)
            {
                webUrl = webColumn.GetUrl(clickedItem);
            }

            string emailAddress = null;

            if (_rightClickedColumn is AdvancedMailColumn mailColumn)
            {
                emailAddress = mailColumn.GetEmail(clickedItem);
            }

            var args = new ContextMenuCommandArgs
            {
                ListView = this,
                ContextMenu = menu,

                SelectedItem = SelectedItem,
                SelectedIndex = SelectedIndex,

                MousePosition = _rightClickPosition,
                ClickedElement = menu.PlacementTarget as FrameworkElement,

                ClickedItem = clickedItem,
                ClickedColumn = _rightClickedColumn,

                ClickedColumnIndex = View is GridView gridView ? gridView.Columns.IndexOf(_rightClickedColumn) : -1,

                WebUrl = webUrl,

                EmailAddress = emailAddress
            };

            if (ContextMenuCommand.CanExecute(args))
            {
                ContextMenuCommand.Execute(args);
            }
        }

        protected override void OnSelectionChanged(SelectionChangedEventArgs e)
        {
            base.OnSelectionChanged(e);

            if (AutoScrollToSelectedItem && SelectedItem != null)
            {
                ScrollIntoView(SelectedItem);
            }

            ExecuteCommand(SelectedItemChangedCommand);
        }

        private void AdvancedListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ExecuteCommand(DoubleClickCommand);
        }

        private void ExecuteCommand(ICommand command)
        {
            if (command == null)
            {
                return;
            }

            if (command.CanExecute(SelectedItem))
            {
                command.Execute(SelectedItem);
            }
        }

        protected virtual void OnColumnHeaderClick(object sender, RoutedEventArgs e)
        {
            if (EnableSorting == false)
            {
                return;
            }

            if (e.OriginalSource is not GridViewColumnHeader header)
            {
                return;
            }

            this._sortingManager.Sort(header);
        }

        private static void OnShowRowNumbersChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AdvancedListView)d).UpdateRowNumberColumn();
        }

        private static void OnRowNumberPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AdvancedListView)d).UpdateRowNumberColumn();
        }

        private void UpdateRowNumberColumn()
        {
            if (View is not GridView gridView)
                return;

            if (ShowRowNumbers)
            {
                if (!_rowNumberInitialized)
                {
                    _rowNumberColumn = new RowNumberGridViewColumn();

                    _rowNumberColumn.CellTemplate = GetRowNumberTemplate();

                    gridView.Columns.Insert(0, _rowNumberColumn);

                    _rowNumberInitialized = true;
                }

                _rowNumberColumn.Header = RowNumberHeader;
                _rowNumberColumn.Width = RowNumberWidth;
            }
            else
            {
                if (_rowNumberInitialized == false)
                {
                    return;
                }

                gridView.Columns.Remove(_rowNumberColumn);

                _rowNumberInitialized = false;
            }
        }

        private DataTemplate GetRowNumberTemplate()
        {
            if (_rowNumberTemplate != null)
                return _rowNumberTemplate;

            var factory = new FrameworkElementFactory(typeof(TextBlock));

            factory.SetBinding(TextBlock.TextProperty,
                new Binding()
                {
                    RelativeSource = new RelativeSource(
                        RelativeSourceMode.FindAncestor,
                        typeof(ListViewItem),
                        1),
                    Converter = new RowNumberConverter()
                });

            // Standarddarstellung
            factory.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            factory.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            factory.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Right);
            factory.SetValue(TextBlock.MarginProperty, new Thickness(2, 0, 4, 0));

            // Optionaler benutzerdefinierter Style
            factory.SetBinding(
                FrameworkElement.StyleProperty,
                new Binding(nameof(RowNumberTextStyle))
                {
                    Source = this
                });

            _rowNumberTemplate = new DataTemplate
            {
                VisualTree = factory
            };

            return _rowNumberTemplate;
        }


        private void PrepareColumns()
        {
            if (View is not GridView gridView)
                return;

            foreach (var column in gridView.Columns.OfType<AdvancedGridViewColumn>())
            {
                column.CreateDefaultCellTemplate();
            }
        }

        private void RegisterColumns()
        {
            _filterManager.Clear();

            if (View is not GridView gridView)
                return;

            foreach (var column in gridView.Columns.OfType<AdvancedGridViewColumn>())
            {
                string property = column.EffectiveFilterMemberPath;

                if (string.IsNullOrWhiteSpace(property))
                    continue;

                _filterManager.RegisterColumn(column, property);
            }
        }

        internal void SetFilter(AdvancedGridViewColumn column, string value)
        {
            _filterManager.SetFilter(column, value);
        }

        internal void UpdateFilter(AdvancedGridViewColumn column, string value)
        {
            _filterManager.SetFilter(column, value);
        }
    }

    public class RowNumberConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not ListViewItem item)
            {
                return string.Empty;
            }

            ListView listView = ItemsControl.ItemsControlFromItemContainer(item) as ListView;

            if (listView == null)
            {
                return string.Empty;
            }

            return listView.ItemContainerGenerator.IndexFromContainer(item) + 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    internal class SortAdorner : Adorner
    {
        private readonly ListSortDirection _direction;

        public SortAdorner(UIElement adornedElement,
                           ListSortDirection direction)
            : base(adornedElement)
        {
            _direction = direction;
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            if (AdornedElement.RenderSize.Width < 20)
                return;

            Geometry geometry;

            if (_direction == ListSortDirection.Ascending)
            {
                geometry = Geometry.Parse("M 0 6 L 4 0 L 8 6 Z");
            }
            else
            {
                geometry = Geometry.Parse("M 0 0 L 8 0 L 4 6 Z");
            }

            geometry.Freeze();

            dc.PushTransform(new TranslateTransform(AdornedElement.RenderSize.Width - 14, (AdornedElement.RenderSize.Height - 6) / 2));

            dc.DrawGeometry(Brushes.Gray, null, geometry);

            dc.Pop();
        }
    }

    public sealed class ContextMenuCommandArgs
    {
        public AdvancedListView ListView { get; init; } = null!;

        public ContextMenu ContextMenu { get; init; } = null!;

        public object SelectedItem { get; init; }

        public int SelectedIndex { get; init; }

        public FrameworkElement ClickedElement { get; init; }

        public Point MousePosition { get; init; }

        // Tatsächlich angeklickter Datensatz
        public object ClickedItem { get; init; }

        // Tatsächlich angeklickte Spalte
        public GridViewColumn ClickedColumn { get; init; }

        public int ClickedColumnIndex { get; init; } = -1;

        // URL, sofern eine AdvancedWebColumn angeklickt wurde
        public string WebUrl { get; init; }

        // Prüft, ob eine AdvancedWebColumn mit gültiger URL angeklickt wurde
        public bool IsWebColumn => ClickedColumn is AdvancedWebColumn && !string.IsNullOrWhiteSpace(WebUrl);

        public string EmailAddress { get; init; }

        public bool IsMailColumn => ClickedColumn is AdvancedMailColumn && !string.IsNullOrWhiteSpace(EmailAddress);
    }
}
