namespace System.Windows.Controls
{
    using System.Collections;
    using System.Windows;
    using System.Windows.Controls.Primitives;
    using System.Windows.Input;
    using System.Windows.Media;

    [TemplatePart(Name = PartEditor, Type = typeof(TextBox))]
    [TemplatePart(Name = PartClearButton, Type = typeof(Button))]
    [TemplatePart(Name = PartPopup, Type = typeof(Popup))]
    [TemplatePart(Name = PartSuggestions, Type = typeof(ListBox))]
    public class IconListTextBox : Control
    {
        private const string PartEditor = "PART_Editor";
        private const string PartClearButton = "PART_ClearButton";
        private const string PartPopup = "PART_Popup";
        private const string PartSuggestions = "PART_Suggestions";

        private TextBox _editor;
        private Button _clearButton;
        private Popup _popup;
        private ListBox _suggestions;

        private bool _updatingText;

        static IconListTextBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(IconListTextBox), new FrameworkPropertyMetadata(typeof(IconListTextBox)));
        }

        public IconListTextBox()
        {
            Loaded += (_, _) => UpdateSuggestions();
        }

        #region Dependency Properties

        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(
                nameof(Text),
                typeof(string),
                typeof(IconListTextBox),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnTextChanged));

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(
                nameof(ItemsSource),
                typeof(IEnumerable),
                typeof(IconListTextBox),
                new PropertyMetadata(null, OnItemsSourceChanged));

        public IEnumerable ItemsSource
        {
            get => (IEnumerable)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        public static readonly DependencyProperty SeparatorProperty =
            DependencyProperty.Register(
                nameof(Separator),
                typeof(string),
                typeof(IconListTextBox),
                new PropertyMetadata(";"));

        public string Separator
        {
            get => (string)GetValue(SeparatorProperty);
            set => SetValue(SeparatorProperty, value);
        }

        public static readonly DependencyProperty CaseSensitiveProperty =
            DependencyProperty.Register(
                nameof(CaseSensitive),
                typeof(bool),
                typeof(IconListTextBox),
                new PropertyMetadata(false, OnSearchOptionsChanged));

        public bool CaseSensitive
        {
            get => (bool)GetValue(CaseSensitiveProperty);
            set => SetValue(CaseSensitiveProperty, value);
        }

        public static readonly DependencyProperty AllowPartialMatchProperty =
            DependencyProperty.Register(
                nameof(AllowPartialMatch),
                typeof(bool),
                typeof(IconListTextBox),
                new PropertyMetadata(true, OnSearchOptionsChanged));

        public bool AllowPartialMatch
        {
            get => (bool)GetValue(AllowPartialMatchProperty);
            set => SetValue(AllowPartialMatchProperty, value);
        }

        public static readonly DependencyProperty ClearButtonVisibleProperty =
            DependencyProperty.Register(
                nameof(ClearButtonVisible),
                typeof(bool),
                typeof(IconListTextBox),
                new PropertyMetadata(true));

        public bool ClearButtonVisible
        {
            get => (bool)GetValue(ClearButtonVisibleProperty);
            set => SetValue(ClearButtonVisibleProperty, value);
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(
                nameof(Icon),
                typeof(DrawingImage),
                typeof(IconListTextBox),
                new PropertyMetadata(null));

        public DrawingImage Icon
        {
            get => (DrawingImage)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.Register(
                nameof(Placeholder),
                typeof(string),
                typeof(IconListTextBox),
                new PropertyMetadata(string.Empty));

        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
        }

        public static readonly DependencyProperty MaxSuggestionsProperty =
            DependencyProperty.Register(
                nameof(MaxSuggestions),
                typeof(int),
                typeof(IconListTextBox),
                new PropertyMetadata(8, OnSearchOptionsChanged),
                value => value is int count && count > 0);

        public int MaxSuggestions
        {
            get => (int)GetValue(MaxSuggestionsProperty);
            set => SetValue(MaxSuggestionsProperty, value);
        }

        #endregion

        #region Events

        public event EventHandler TextChanged;

        public event EventHandler<string> SuggestionAccepted;

        #endregion

        #region Template

        public override void OnApplyTemplate()
        {
            if (_editor is not null)
            {
                _editor.TextChanged -= Editor_TextChanged;
                _editor.PreviewKeyDown -= Editor_PreviewKeyDown;
            }

            if (_clearButton is not null)
            {
                _clearButton.Click -= ClearButton_Click;
            }

            if (_suggestions is not null)
            {
                _suggestions.MouseLeftButtonUp -= Suggestions_MouseLeftButtonUp;
            }

            base.OnApplyTemplate();

            _editor = GetTemplateChild(PartEditor) as TextBox;
            _clearButton = GetTemplateChild(PartClearButton) as Button;
            _popup = GetTemplateChild(PartPopup) as Popup;
            _suggestions = GetTemplateChild(PartSuggestions) as ListBox;

            if (_editor is not null)
            {
                _editor.Text = Text;

                _editor.TextChanged += Editor_TextChanged;
                _editor.PreviewKeyDown += Editor_PreviewKeyDown;
            }

            if (_clearButton is not null)
            {
                _clearButton.Click += ClearButton_Click;
            }

            if (_suggestions is not null)
            {
                _suggestions.MouseLeftButtonUp += Suggestions_MouseLeftButtonUp;
            }

            UpdateSuggestions();
        }

        #endregion

        #region Text Handling

        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (IconListTextBox)d;

            if (control._updatingText)
            {
                return;
            }

            if (control._editor is not null && control._editor.Text != (string)e.NewValue)
            {
                control._editor.Text = (string)e.NewValue ?? string.Empty;
                control._editor.CaretIndex = control._editor.Text.Length;
            }

            control.TextChanged?.Invoke(control, EventArgs.Empty);
            control.UpdateSuggestions();
        }


        private void Editor_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_updatingText || _editor is null)
                return;

            _updatingText = true;

            try
            {
                SetCurrentValue(TextProperty, _editor.Text);
            }
            finally
            {
                _updatingText = false;
            }

            TextChanged?.Invoke(this, EventArgs.Empty);

            if (!string.IsNullOrEmpty(Separator) &&
                _editor.Text.EndsWith(Separator, StringComparison.Ordinal))
            {
                AcceptTrailingToken();
                return;
            }

            UpdateSuggestions();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            SetCurrentValue(TextProperty, string.Empty);

            if (_editor is not null)
            {
                _editor.Clear();
                _editor.Focus();
            }

            ClosePopup();
        }

        #endregion

        #region Autocomplete

        private void UpdateSuggestions()
        {
            if (_editor is null || _suggestions is null || _popup is null)
                return;

            var token = GetCurrentToken();

            if (string.IsNullOrWhiteSpace(token))
            {
                ClosePopup();
                return;
            }

            var comparison = CaseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

            var matches = new List<string>();

            if (ItemsSource is not null)
            {
                foreach (var item in ItemsSource)
                {
                    if (item is not string word || string.IsNullOrWhiteSpace(word))
                    {
                        continue;
                    }

                    var isMatch = AllowPartialMatch ? word.Contains(token, comparison) : word.StartsWith(token, comparison);

                    if (isMatch == true)
                    {
                        matches.Add(word);
                    }

                    if (matches.Count >= MaxSuggestions)
                    {
                        break;
                    }
                }
            }

            _suggestions.ItemsSource = matches;

            if (matches.Count == 0)
            {
                ClosePopup();
                return;
            }

            _suggestions.SelectedIndex = -1;
            _popup.IsOpen = true;
        }

        private string FindExactMatch(string token)
        {
            if (ItemsSource is null)
                return null;

            var comparison = CaseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

            foreach (var item in ItemsSource)
            {
                if (item is string word &&
                    string.Equals(word, token, comparison))
                {
                    return word;
                }
            }

            return null;
        }

        private string GetCurrentToken()
        {
            if (_editor is null)
                return string.Empty;

            var text = _editor.Text;
            var caret = _editor.CaretIndex;

            if (string.IsNullOrEmpty(Separator))
                return text;

            var start = 0;

            if (caret > 0)
            {
                var previousSeparator = text.LastIndexOf(
                    Separator,
                    caret - 1,
                    StringComparison.Ordinal);

                if (previousSeparator >= 0)
                    start = previousSeparator + Separator.Length;
            }

            var nextSeparator = text.IndexOf(Separator, caret, StringComparison.Ordinal);

            var end = nextSeparator >= 0 ? nextSeparator : text.Length;

            return text[start..end].Trim();
        }

        private void ReplaceCurrentToken(
            string word,
            bool appendSeparator)
        {
            if (_editor is null)
                return;

            var text = _editor.Text;
            var caret = _editor.CaretIndex;

            var start = 0;
            var end = text.Length;

            if (!string.IsNullOrEmpty(Separator))
            {
                var previousSeparator = caret > 0
                    ? text.LastIndexOf(
                        Separator,
                        caret - 1,
                        StringComparison.Ordinal)
                    : -1;

                start = previousSeparator >= 0
                    ? previousSeparator + Separator.Length
                    : 0;

                var nextSeparator = text.IndexOf(
                    Separator,
                    caret,
                    StringComparison.Ordinal);

                end = nextSeparator >= 0
                    ? nextSeparator
                    : text.Length;
            }

            var prefix = text[..start];
            var suffix = text[end..];

            var replacement = word +
                (appendSeparator ? Separator : string.Empty);

            var result = prefix + replacement + suffix;

            _updatingText = true;

            try
            {
                _editor.Text = result;
                SetCurrentValue(TextProperty, result);

                _editor.CaretIndex = start + replacement.Length;
            }
            finally
            {
                _updatingText = false;
            }

            ClosePopup();

            _editor.Focus();

            SuggestionAccepted?.Invoke(this, word);

            TextChanged?.Invoke(this, EventArgs.Empty);
        }

        private void AcceptSelectedSuggestion()
        {
            if (_suggestions?.SelectedItem is string word)
                ReplaceCurrentToken(word, appendSeparator: true);
        }

        #endregion

        #region Keyboard

        private void Editor_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (_popup?.IsOpen != true || _suggestions is null)
            {
                return;
            }

            switch (e.Key)
            {
                case Key.Down:
                    if (_suggestions.SelectedIndex < _suggestions.Items.Count - 1)
                    {
                        _suggestions.SelectedIndex++;
                    }

                    e.Handled = true;
                    break;

                case Key.Up:
                    if (_suggestions.SelectedIndex > 0)
                    {
                        _suggestions.SelectedIndex--;
                    }

                    e.Handled = true;
                    break;

                case Key.Enter:
                case Key.Tab:
                    if (_suggestions.SelectedItem is not null)
                    {
                        AcceptSelectedSuggestion();
                        e.Handled = true;
                    }
                    break;

                case Key.Escape:
                    ClosePopup();
                    e.Handled = true;
                    break;
            }
        }

        private void Suggestions_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_suggestions?.SelectedItem is string word)
            {
                ReplaceCurrentToken(word, appendSeparator: true);
            }
        }

        #endregion

        #region Helpers

        private void ClosePopup()
        {
            if (_popup is not null)
            {
                _popup.IsOpen = false;
            }
        }

        private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((IconListTextBox)d).UpdateSuggestions();
        }

        private static void OnSearchOptionsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((IconListTextBox)d).UpdateSuggestions();
        }


        private void AcceptTrailingToken()
        {
            if (_editor is null || string.IsNullOrEmpty(Separator))
            {
                return;
            }

            var text = _editor.Text;
            var content = text[..^Separator.Length];

            var previousSeparator = content.LastIndexOf(
                Separator,
                StringComparison.Ordinal);

            var start = previousSeparator >= 0
                ? previousSeparator + Separator.Length
                : 0;

            var token = content[start..].Trim();

            var match = FindExactMatch(token);

            if (match is null)
            {
                UpdateSuggestions();
                return;
            }

            var result = text[..start] + match + Separator;

            _updatingText = true;

            try
            {
                _editor.Text = result;
                SetCurrentValue(TextProperty, result);
                _editor.CaretIndex = result.Length;
            }
            finally
            {
                _updatingText = false;
            }

            ClosePopup();

            SuggestionAccepted?.Invoke(this, match);
            TextChanged?.Invoke(this, EventArgs.Empty);
        }

        #endregion
    }
}
