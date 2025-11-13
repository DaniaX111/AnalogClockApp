namespace AnalogClockApp
{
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

            // Draw clock face directly:
            DrawClockFace(canvas, radius);

            // Compute angles
            float second = Time.Second + Time.Millisecond / 1000f;
            float minute = Time.Minute + second / 60f;
            float hour = (Time.Hour % 12) + minute / 60f;

            float secAngle = second * 6f;
            float minAngle = minute * 6f;
            float hourAngle = hour * 30f;

            // Draw hands
            DrawHand(canvas, hourAngle, radius * 0.5f, 8, Colors.Black);
            DrawHand(canvas, minAngle, radius * 0.7f, 6, Colors.Black);
            DrawHand(canvas, secAngle, radius * 0.85f, 3, Colors.Red);

            // Center
            canvas.FillColor = Colors.Black;
            canvas.FillCircle(0, 0, radius * 0.05f);

            canvas.RestoreState();
        }

        private void DrawClockFace(ICanvas canvas, float radius)
        {
            // Background
            canvas.FillColor = Colors.Wheat;
            canvas.FillCircle(0, 0, radius);

            // Rim
            canvas.StrokeColor = Colors.Blue;
            canvas.StrokeSize = 7;
            canvas.DrawCircle(0, 0, radius);

            // Marks & numbers
            for (int i = 0; i < 60; i++)
            {
                float angle = (i * 6f - 90f) * MathF.PI / 180f;
                float inner = (i % 5 == 0) ? radius * 0.85f : radius * 0.93f;
                float outer = radius;
                int? number = (i % 5 == 0) ? (i / 5 == 0 ? 12 : i / 5) : null;

                float x1 = MathF.Cos(angle) * inner;
                float y1 = MathF.Sin(angle) * inner;
                float x2 = MathF.Cos(angle) * outer;
                float y2 = MathF.Sin(angle) * outer;

                canvas.StrokeColor = (i % 5 == 0) ? Colors.Black : Colors.Gray;
                canvas.StrokeSize = (i % 5 == 0) ? 3 : 1;
                canvas.DrawLine(x1, y1, x2, y2);

                if (number.HasValue)
                {
                    float textRadius = radius * 0.72f;
                    float tx = MathF.Cos(angle) * textRadius;
                    float ty = MathF.Sin(angle) * textRadius;

                    canvas.Font = Microsoft.Maui.Graphics.Font.Default;
                    float fontSize = Math.Max(12f, radius * 0.14f);
                    canvas.FontSize = fontSize;
                    canvas.FontColor = Colors.Blue;

                    var rect = new RectF(tx - fontSize, ty - fontSize, fontSize * 2, fontSize * 2);
                    canvas.DrawString(number.Value.ToString(), rect, HorizontalAlignment.Center, VerticalAlignment.Center);
                }
            }
        }

        private void DrawHand(ICanvas canvas, float angle, float length, float thickness, Color color)
        {
            canvas.SaveState();
            canvas.Rotate(angle);
            canvas.StrokeColor = color;
            canvas.StrokeSize = thickness;
            canvas.DrawLine(0, 0, 0, -length);
            canvas.RestoreState();
        }
    }
}
