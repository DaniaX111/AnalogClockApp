using Microsoft.Maui.Graphics;
using System;

namespace AnalogClockApp;

public class ClockDrawable : IDrawable
{
    public DateTime Time { get; set; } = DateTime.Now;
    
    // 
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.SaveState();

        // --- настройки и центр ---
        float w = dirtyRect.Width;
        float h = dirtyRect.Height;
        float cx = w / 2f;
        float cy = h / 2f;
        float radius = Math.Min(w, h) / 2f * 0.9f;

        // на случай отладки видим область
        // canvas.FillColor = Color.FromArgb("#10FF0000"); canvas.FillRectangle(dirtyRect);

        canvas.Translate(cx, cy);

        // фон циферблата
        canvas.FillColor = Colors.Wheat;
        canvas.FillCircle(0, 0, radius);

        // ободок
        canvas.StrokeColor = Colors.Blue;
        canvas.StrokeSize = 7;
        canvas.DrawCircle(0, 0, radius);

        // деления и цифры
        for (int i = 0; i < 60; i++)
        {
            // угол в радианах (сдвиг -90°, чтобы 12 было сверху)
            float angle = (i * 6f - 90f) * MathF.PI / 180f;

            float inner = (i % 5 == 0) ? radius * 0.85f : radius * 0.93f;
            float outer = radius;

            float x1 = MathF.Cos(angle) * inner;
            float y1 = MathF.Sin(angle) * inner;
            float x2 = MathF.Cos(angle) * outer;
            float y2 = MathF.Sin(angle) * outer;

            canvas.StrokeColor = (i % 5 == 0) ? Colors.Black : Colors.Gray;
            canvas.StrokeSize = (i % 5 == 0) ? 3 : 1;
            canvas.DrawLine(x1, y1, x2, y2);

            // цифры на каждом 5-м делении
            if (i % 5 == 0)
            {
                int number = i / 5 == 0 ? 12 : i / 5;
                float textAngle = (i * 6f - 90f) * MathF.PI / 180f;
                float textRadius = radius * 0.72f;

                float tx = MathF.Cos(textAngle) * textRadius;
                float ty = MathF.Sin(textAngle) * textRadius;

                string text = number.ToString();

                // безопасно задаём шрифт/размер/цвет
                canvas.Font = Microsoft.Maui.Graphics.Font.Default;      // setter only — безопасно
                float fontSize = Math.Max(12f, radius * 0.14f);
                canvas.FontSize = fontSize;
                canvas.FontColor = Colors.Blue;

                // используем перегрузку DrawString с прямоугольником — она центрирует текст
                // создаём небольшой прямоугольник вокруг точки (tx,ty)
                var rect = new RectF(tx - fontSize, ty - fontSize, fontSize * 2, fontSize * 2);

                canvas.DrawString(text, rect, HorizontalAlignment.Center, VerticalAlignment.Center);
            }
        }

        // углы стрелок (с учётом миллисекунд для плавности)
        float second = Time.Second + Time.Millisecond / 1000f;
        float minute = Time.Minute + second / 60f;
        float hour = (Time.Hour % 12) + minute / 60f;

        float secAngle = second * 6f;
        float minAngle = minute * 6f;
        float hourAngle = hour * 30f;

        // стрелки
        DrawHand(canvas, hourAngle, radius * 0.5f, 8, Colors.Black);
        DrawHand(canvas, minAngle, radius * 0.7f, 6, Colors.Black);
        DrawHand(canvas, secAngle, radius * 0.85f, 3, Colors.Red);

        // центр
        canvas.FillColor = Colors.Black;
        canvas.FillCircle(0, 0, radius * 0.05f);

        canvas.RestoreState();
    }
    
    private void DrawHand(ICanvas canvas, float angle, float length, float thickness, Color color)
    {
        canvas.SaveState();
        canvas.Rotate(angle);  // Поворачиваем систему координат на нужный угол
        canvas.StrokeColor = color;  // Цвет стрелки
        canvas.StrokeSize = thickness;  // Толщина стрелки
        canvas.DrawLine(0, 0, 0, -length);  // Рисуем стрелку от центра вверх
        canvas.RestoreState();
    }
}
