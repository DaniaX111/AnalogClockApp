using Microsoft.Maui.Controls;
using System;

namespace AnalogClockApp;

public partial class MainPage : ContentPage
{
    private readonly ClockDrawable _drawable;

    public MainPage()
    {
        InitializeComponent();

        _drawable = new ClockDrawable { Time = DateTime.Now };
        ClockView.Drawable = _drawable;

        // таймер на обновление стрелок и текста
        Dispatcher.StartTimer(TimeSpan.FromSeconds(0.1), () =>
        {
            var now = DateTime.Now;
            _drawable.Time = now;
            ClockView.Invalidate();

            TimeLabel.Text = now.ToString("HH:mm:ss");
            return true;
        });

    }
}