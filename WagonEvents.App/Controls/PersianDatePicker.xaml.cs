using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WagonEvents.Core.Helpers;

namespace WagonEvents.App.Controls;

/// <summary>
/// انتخاب‌گر تاریخ شمسی
/// </summary>
public partial class PersianDatePicker : UserControl
{
    public static readonly DependencyProperty SelectedDateProperty =
        DependencyProperty.Register(
            nameof(SelectedDate),
            typeof(DateTime?),
            typeof(PersianDatePicker),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedDateChanged));

    public static readonly DependencyProperty SelectedPersianDateProperty =
        DependencyProperty.Register(
            nameof(SelectedPersianDate),
            typeof(string),
            typeof(PersianDatePicker),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedPersianDateChanged));

    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(PersianDatePicker), new PropertyMetadata("انتخاب تاریخ", OnDisplayPropertyChanged));

    public static readonly DependencyProperty IsNullableProperty =
        DependencyProperty.Register(nameof(IsNullable), typeof(bool), typeof(PersianDatePicker), new PropertyMetadata(true));

    public static readonly DependencyProperty MinDateProperty =
        DependencyProperty.Register(nameof(MinDate), typeof(DateTime?), typeof(PersianDatePicker), new PropertyMetadata(null, OnDisplayPropertyChanged));

    public static readonly DependencyProperty MaxDateProperty =
        DependencyProperty.Register(nameof(MaxDate), typeof(DateTime?), typeof(PersianDatePicker), new PropertyMetadata(null, OnDisplayPropertyChanged));

    private bool _isUpdating;
    private int _displayYear;
    private int _displayMonth;

    public PersianDatePicker()
    {
        InitializeComponent();
        var today = DateTime.Today;
        _displayYear = PersianDateHelper.GetPersianYear(today);
        _displayMonth = PersianDateHelper.GetPersianMonth(today);
        RefreshDisplay();
        BuildCalendar();
    }

    public DateTime? SelectedDate
    {
        get => (DateTime?)GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    public string SelectedPersianDate
    {
        get => (string)GetValue(SelectedPersianDateProperty);
        set => SetValue(SelectedPersianDateProperty, value);
    }

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public bool IsNullable
    {
        get => (bool)GetValue(IsNullableProperty);
        set => SetValue(IsNullableProperty, value);
    }

    public DateTime? MinDate
    {
        get => (DateTime?)GetValue(MinDateProperty);
        set => SetValue(MinDateProperty, value);
    }

    public DateTime? MaxDate
    {
        get => (DateTime?)GetValue(MaxDateProperty);
        set => SetValue(MaxDateProperty, value);
    }

    private static void OnSelectedDateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (PersianDatePicker)d;
        if (control._isUpdating)
            return;

        control._isUpdating = true;
        if (control.SelectedDate.HasValue)
        {
            var date = control.SelectedDate.Value.Date;
            control.SelectedPersianDate = PersianDateHelper.ToPersianDate(date);
            control._displayYear = PersianDateHelper.GetPersianYear(date);
            control._displayMonth = PersianDateHelper.GetPersianMonth(date);
        }
        else
        {
            control.SelectedPersianDate = string.Empty;
        }

        control._isUpdating = false;
        control.RefreshDisplay();
        control.BuildCalendar();
    }

    private static void OnSelectedPersianDateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (PersianDatePicker)d;
        if (control._isUpdating)
            return;

        control._isUpdating = true;
        var value = e.NewValue as string;
        if (!string.IsNullOrWhiteSpace(value) && PersianDateHelper.TryParsePersianDate(value, out var date))
        {
            control.SelectedDate = date;
            control._displayYear = PersianDateHelper.GetPersianYear(date);
            control._displayMonth = PersianDateHelper.GetPersianMonth(date);
        }
        else if (string.IsNullOrWhiteSpace(value))
        {
            control.SelectedDate = null;
        }

        control._isUpdating = false;
        control.RefreshDisplay();
        control.BuildCalendar();
    }

    private static void OnDisplayPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (PersianDatePicker)d;
        control.RefreshDisplay();
        control.BuildCalendar();
    }

    private void PickerButton_Click(object sender, RoutedEventArgs e)
    {
        BuildCalendar();
        CalendarPopup.IsOpen = true;
    }

    private void PreviousYear_Click(object sender, RoutedEventArgs e)
    {
        _displayYear--;
        BuildCalendar();
    }

    private void NextYear_Click(object sender, RoutedEventArgs e)
    {
        _displayYear++;
        BuildCalendar();
    }

    private void PreviousMonth_Click(object sender, RoutedEventArgs e)
    {
        _displayMonth--;
        if (_displayMonth < 1)
        {
            _displayMonth = 12;
            _displayYear--;
        }

        BuildCalendar();
    }

    private void NextMonth_Click(object sender, RoutedEventArgs e)
    {
        _displayMonth++;
        if (_displayMonth > 12)
        {
            _displayMonth = 1;
            _displayYear++;
        }

        BuildCalendar();
    }

    private void Today_Click(object sender, RoutedEventArgs e)
    {
        var today = DateTime.Today;
        if (IsDateAllowed(today))
            SelectDate(today);
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        if (!IsNullable)
            return;

        SelectedDate = null;
        CalendarPopup.IsOpen = false;
    }

    private void SelectDate(DateTime date)
    {
        if (!IsDateAllowed(date))
            return;

        SelectedDate = date.Date;
        CalendarPopup.IsOpen = false;
    }

    private void RefreshDisplay()
    {
        DisplayTextBlock.Text = SelectedDate.HasValue
            ? PersianDateHelper.ToPersianDate(SelectedDate.Value)
            : Placeholder;

        DisplayTextBlock.Foreground = SelectedDate.HasValue
            ? Brushes.Black
            : Brushes.Gray;
    }

    private void BuildCalendar()
    {
        DaysGrid.Children.Clear();
        MonthTitleTextBlock.Text = $"{PersianDateHelper.GetPersianMonthName(_displayMonth)} {_displayYear:D4}";

        var firstDay = PersianDateHelper.FromPersianDate($"{_displayYear:D4}/{_displayMonth:D2}/01");
        var offset = ((int)firstDay.DayOfWeek + 1) % 7;
        for (var i = 0; i < offset; i++)
            DaysGrid.Children.Add(new TextBlock());

        var daysInMonth = PersianDateHelper.GetDaysInPersianMonth(_displayYear, _displayMonth);
        for (var day = 1; day <= daysInMonth; day++)
        {
            var currentDate = PersianDateHelper.FromPersianDate($"{_displayYear:D4}/{_displayMonth:D2}/{day:D2}");
            var button = new Button
            {
                Content = day.ToString("D2"),
                Margin = new Thickness(2),
                Padding = new Thickness(0),
                MinHeight = 30,
                IsEnabled = IsDateAllowed(currentDate),
                Tag = currentDate
            };

            if (SelectedDate.HasValue && SelectedDate.Value.Date == currentDate.Date)
            {
                button.Background = new SolidColorBrush(Color.FromRgb(14, 116, 144));
                button.Foreground = Brushes.White;
            }

            button.Click += DayButton_Click;
            DaysGrid.Children.Add(button);
        }

        while (DaysGrid.Children.Count < 42)
            DaysGrid.Children.Add(new TextBlock());
    }

    private void DayButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: DateTime date })
            SelectDate(date);
    }

    private bool IsDateAllowed(DateTime date)
    {
        if (MinDate.HasValue && date.Date < MinDate.Value.Date)
            return false;

        if (MaxDate.HasValue && date.Date > MaxDate.Value.Date)
            return false;

        return true;
    }
}
