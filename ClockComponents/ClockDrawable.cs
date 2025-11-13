using Microsoft.Maui.Graphics;
using System;

namespace AnalogClockApp;

public class ClockDrawable : IDrawable
{
    public DateTime Time { get; set; } = DateTime.Now;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.SaveState();

        float w = dirtyRect.Width;
        float h = dirtyRect.Height;
        float cx = w / 2f;
        float cy = h / 2f;
        float radius = Math.Min(w, h) / 2f * 0.9f;

        canvas.Translate(cx, cy);

        // фон циферблата
        canvas.FillColor = Color.FromArgb("#fefefe");
        canvas.FillCircle(0, 0, radius);

        // ободок
        canvas.StrokeColor = Color.FromArgb("#222");
        canvas.StrokeSize = 4;
        canvas.DrawCircle(0, 0, radius);

        // лёгкая внутренняя тень
        canvas.SaveState();
        canvas.FillColor = Color.FromArgb("#22000000");
        canvas.FillCircle(4, 4, radius * 0.98f);
        canvas.RestoreState();

        // деления и цифры
        for (int i = 0; i < 60; i++)
        {
            float angle = i * 6f * MathF.PI / 180f;
            float inner = (i % 5 == 0) ? radius * 0.82f : radius * 0.9f;
            float outer = radius;

            float x1 = MathF.Cos(angle - MathF.PI / 2) * inner;
            float y1 = MathF.Sin(angle - MathF.PI / 2) * inner;
            float x2 = MathF.Cos(angle - MathF.PI / 2) * outer;
            float y2 = MathF.Sin(angle - MathF.PI / 2) * outer;

            canvas.StrokeColor = (i % 5 == 0) ? Colors.Black : Color.FromArgb("#666");
            canvas.StrokeSize = (i % 5 == 0) ? 3 : 1;
            canvas.DrawLine(x1, y1, x2, y2);

            // цифры
            if (i % 5 == 0)
            {
                int number = i / 5 == 0 ? 12 : i / 5;
                float numAngle = (i * 6f - 90f) * MathF.PI / 180f;
                float textRadius = radius * 0.7f;

                float tx = MathF.Cos(numAngle) * textRadius;
                float ty = MathF.Sin(numAngle) * textRadius;

                float fontSize = radius * 0.12f;

                // безопасно устанавливаем размер и цвет шрифта
                canvas.FontColor = Colors.Black;
                canvas.FontSize = fontSize;

                string text = number.ToString();

                // используем GetStringSize с null для font — чтобы не ссылаться на canvas.Font (нет геттера)
                var textMetrics = canvas.GetStringSize(text, null, fontSize);

                canvas.DrawString(text,
                    tx - textMetrics.Width / 2,
                    ty - textMetrics.Height / 2,
                    HorizontalAlignment.Left);
            }
        }

        // углы стрелок
        float second = Time.Second + Time.Millisecond / 1000f;
        float minute = Time.Minute + second / 60f;
        float hour = (Time.Hour % 12) + minute / 60f;

        float secAngle = second * 6f;
        float minAngle = minute * 6f;
        float hourAngle = hour * 30f;

        // стрелки
        DrawHand(canvas, hourAngle, radius * 0.5f, 6, Colors.Black, shadow: true);
        DrawHand(canvas, minAngle, radius * 0.7f, 3, Color.FromArgb("#222"), shadow: true);
        DrawHand(canvas, secAngle, radius * 0.8f, 2, Colors.Red, shadow: false);

        // центр
        canvas.FillColor = Colors.Black;
        canvas.FillCircle(0, 0, radius * 0.05f);

        canvas.RestoreState();
    }

    private void DrawHand(ICanvas canvas, float angle, float length, float thickness, Color color, bool shadow)
    {
        canvas.SaveState();
        canvas.Rotate(angle);

        if (shadow)
        {
            // лёгкая тень под стрелкой
            canvas.StrokeColor = Color.FromArgb("#33000000");
            canvas.StrokeSize = thickness + 1;
            canvas.DrawLine(2, 2, 2, -length + 2);
        }

        canvas.StrokeColor = color;
        canvas.StrokeSize = thickness;
        canvas.DrawLine(0, 0, 0, -length);

        canvas.RestoreState();
    }
}
