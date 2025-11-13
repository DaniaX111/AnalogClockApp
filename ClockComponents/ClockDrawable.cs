using Microsoft.Maui.Graphics;
using System;

namespace AnalogClockApp;

public class ClockDrawable : IDrawable
{
    public DateTime Time { get; set; } = DateTime.Now;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.SaveState();

        var w = dirtyRect.Width;
        var h = dirtyRect.Height;
        var cx = w / 2f;
        var cy = h / 2f;
        var radius = Math.Min(w, h) / 2f * 0.9f;

        canvas.Translate(cx, cy);

        // циферблат
        canvas.StrokeColor = Colors.Black;
        canvas.StrokeSize = 3;
        canvas.FillColor = Colors.White;
        canvas.FillCircle(0, 0, radius);
        canvas.DrawCircle(0, 0, radius);

        // деления
        for (int i = 0; i < 60; i++)
        {
            float angle = i * 6f * MathF.PI / 180f;
            float inner = (i % 5 == 0) ? radius * 0.85f : radius * 0.92f;
            float outer = radius;
            float x1 = MathF.Cos(angle - MathF.PI / 2) * inner;
            float y1 = MathF.Sin(angle - MathF.PI / 2) * inner;
            float x2 = MathF.Cos(angle - MathF.PI / 2) * outer;
            float y2 = MathF.Sin(angle - MathF.PI / 2) * outer;

            canvas.StrokeSize = (i % 5 == 0) ? 3 : 1;
            canvas.DrawLine(x1, y1, x2, y2);
        }

        // стрелки
        float second = Time.Second + Time.Millisecond / 1000f;
        float minute = Time.Minute + second / 60f;
        float hour = (Time.Hour % 12) + minute / 60f;

        float secAngle = second * 6f;
        float minAngle = minute * 6f;
        float hourAngle = hour * 30f;

        // часовая
        canvas.SaveState();
        canvas.Rotate(hourAngle);
        canvas.StrokeSize = 6;
        canvas.DrawLine(0, 0, 0, -radius * 0.5f);
        canvas.RestoreState();

        // минутная
        canvas.SaveState();
        canvas.Rotate(minAngle);
        canvas.StrokeSize = 3;
        canvas.DrawLine(0, 0, 0, -radius * 0.7f);
        canvas.RestoreState();

        // секундная
        canvas.SaveState();
        canvas.Rotate(secAngle);
        canvas.StrokeColor = Colors.Red;
        canvas.StrokeSize = 2;
        canvas.DrawLine(0, radius * 0.1f, 0, -radius * 0.8f);
        canvas.RestoreState();

        // центр
        canvas.FillColor = Colors.Black;
        canvas.FillCircle(0, 0, radius * 0.05f);

        canvas.RestoreState();
    }
}
