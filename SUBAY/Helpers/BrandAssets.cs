using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;

namespace SUBAY.Helpers
{
    /// <summary>
    /// Loads embedded brand assets (logo &amp; app icon) and draws crisp
    /// anti-aliased vector icons for navigation and KPI badges.
    /// </summary>
    public static class BrandAssets
    {
        private static Image _logoImage;
        private static Icon _appIcon;

        public static Image GetLogoImage()
        {
            if (_logoImage != null)
                return _logoImage;

            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream stream = asm.GetManifestResourceStream("SUBAY.Assets.subay-logo.png"))
                {
                    if (stream != null)
                    {
                        using (Bitmap temp = new Bitmap(stream))
                        {
                            _logoImage = new Bitmap(temp);
                        }
                    }
                }
            }
            catch
            {
                // Keep Designer safe if resource is unavailable at design time.
            }

            return _logoImage;
        }

        public static Icon GetAppIcon()
        {
            if (_appIcon != null)
                return _appIcon;

            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream stream = asm.GetManifestResourceStream("SUBAY.Assets.subay.ico"))
                {
                    if (stream != null)
                    {
                        _appIcon = new Icon(stream);
                    }
                }
            }
            catch
            {
                // Keep Designer safe if resource is unavailable at design time.
            }

            return _appIcon;
        }

        /// <summary>
        /// Draws a crisp vector line icon inside the given bounds.
        /// </summary>
        public static void DrawNavIcon(Graphics g, string iconKey, Rectangle bounds, Color color)
        {
            if (g == null || bounds.Width <= 0 || bounds.Height <= 0)
                return;

            SmoothingMode prevMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float x = bounds.X;
            float y = bounds.Y;
            float w = bounds.Width;
            float h = bounds.Height;
            float stroke = Math.Max(1.4f, w * 0.1f);

            using (Pen pen = new Pen(color, stroke))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                string key = (iconKey ?? "").ToLowerInvariant();
                switch (key)
                {
                    case "dashboard":
                        // 4-tile grid
                        g.DrawRectangle(pen, x + w * 0.10f, y + h * 0.10f, w * 0.32f, h * 0.32f);
                        g.DrawRectangle(pen, x + w * 0.58f, y + h * 0.10f, w * 0.32f, h * 0.32f);
                        g.DrawRectangle(pen, x + w * 0.10f, y + h * 0.58f, w * 0.32f, h * 0.32f);
                        g.DrawRectangle(pen, x + w * 0.58f, y + h * 0.58f, w * 0.32f, h * 0.32f);
                        break;

                    case "students":
                        // Person silhouette
                        g.DrawEllipse(pen, x + w * 0.30f, y + h * 0.10f, w * 0.40f, h * 0.40f);
                        g.DrawArc(pen, x + w * 0.14f, y + h * 0.58f, w * 0.72f, h * 0.60f, 180, 180);
                        break;

                    case "programs":
                        // Open book
                        g.DrawLine(pen, x + w * 0.50f, y + h * 0.25f, x + w * 0.50f, y + h * 0.85f);
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + w * 0.10f, y + h * 0.20f),
                            new PointF(x + w * 0.50f, y + h * 0.26f),
                            new PointF(x + w * 0.90f, y + h * 0.20f),
                            new PointF(x + w * 0.90f, y + h * 0.78f),
                            new PointF(x + w * 0.50f, y + h * 0.85f),
                            new PointF(x + w * 0.10f, y + h * 0.78f),
                            new PointF(x + w * 0.10f, y + h * 0.20f)
                        });
                        break;

                    case "instructors":
                        // Faculty badge / person with collar
                        g.DrawEllipse(pen, x + w * 0.32f, y + h * 0.10f, w * 0.36f, h * 0.36f);
                        g.DrawRectangle(pen, x + w * 0.16f, y + h * 0.54f, w * 0.68f, h * 0.34f);
                        g.DrawLine(pen, x + w * 0.34f, y + h * 0.71f, x + w * 0.66f, y + h * 0.71f);
                        break;

                    case "subjects":
                        // Document with lines
                        g.DrawRectangle(pen, x + w * 0.18f, y + h * 0.10f, w * 0.64f, h * 0.80f);
                        g.DrawLine(pen, x + w * 0.32f, y + h * 0.34f, x + w * 0.68f, y + h * 0.34f);
                        g.DrawLine(pen, x + w * 0.32f, y + h * 0.52f, x + w * 0.68f, y + h * 0.52f);
                        g.DrawLine(pen, x + w * 0.32f, y + h * 0.70f, x + w * 0.54f, y + h * 0.70f);
                        break;

                    case "sections":
                        // Stacked layers / groups
                        g.DrawPolygon(pen, new[]
                        {
                            new PointF(x + w * 0.50f, y + h * 0.10f),
                            new PointF(x + w * 0.90f, y + h * 0.32f),
                            new PointF(x + w * 0.50f, y + h * 0.54f),
                            new PointF(x + w * 0.10f, y + h * 0.32f)
                        });
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + w * 0.12f, y + h * 0.54f),
                            new PointF(x + w * 0.50f, y + h * 0.74f),
                            new PointF(x + w * 0.88f, y + h * 0.54f)
                        });
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + w * 0.12f, y + h * 0.72f),
                            new PointF(x + w * 0.50f, y + h * 0.92f),
                            new PointF(x + w * 0.88f, y + h * 0.72f)
                        });
                        break;

                    case "schedules":
                        // Calendar
                        g.DrawRectangle(pen, x + w * 0.12f, y + h * 0.22f, w * 0.76f, h * 0.66f);
                        g.DrawLine(pen, x + w * 0.12f, y + h * 0.44f, x + w * 0.88f, y + h * 0.44f);
                        g.DrawLine(pen, x + w * 0.32f, y + h * 0.10f, x + w * 0.32f, y + h * 0.28f);
                        g.DrawLine(pen, x + w * 0.68f, y + h * 0.10f, x + w * 0.68f, y + h * 0.28f);
                        break;

                    case "enrollment":
                        // Clipboard check
                        g.DrawRectangle(pen, x + w * 0.18f, y + h * 0.18f, w * 0.64f, h * 0.72f);
                        g.DrawRectangle(pen, x + w * 0.36f, y + h * 0.08f, w * 0.28f, h * 0.14f);
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + w * 0.32f, y + h * 0.56f),
                            new PointF(x + w * 0.46f, y + h * 0.70f),
                            new PointF(x + w * 0.70f, y + h * 0.44f)
                        });
                        break;

                    case "attendance":
                    case "enrolled":
                        // Check circle
                        g.DrawEllipse(pen, x + w * 0.10f, y + h * 0.10f, w * 0.80f, h * 0.80f);
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + w * 0.30f, y + h * 0.52f),
                            new PointF(x + w * 0.45f, y + h * 0.67f),
                            new PointF(x + w * 0.72f, y + h * 0.36f)
                        });
                        break;

                    case "grades":
                        // Bar chart
                        g.DrawLine(pen, x + w * 0.14f, y + h * 0.86f, x + w * 0.86f, y + h * 0.86f);
                        g.DrawLine(pen, x + w * 0.26f, y + h * 0.86f, x + w * 0.26f, y + h * 0.52f);
                        g.DrawLine(pen, x + w * 0.50f, y + h * 0.86f, x + w * 0.50f, y + h * 0.22f);
                        g.DrawLine(pen, x + w * 0.74f, y + h * 0.86f, x + w * 0.74f, y + h * 0.38f);
                        break;

                    case "reports":
                        // Trend chart / report
                        g.DrawRectangle(pen, x + w * 0.14f, y + h * 0.14f, w * 0.72f, h * 0.72f);
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + w * 0.28f, y + h * 0.64f),
                            new PointF(x + w * 0.44f, y + h * 0.46f),
                            new PointF(x + w * 0.58f, y + h * 0.56f),
                            new PointF(x + w * 0.74f, y + h * 0.34f)
                        });
                        break;

                    case "users":
                        // Shield
                        g.DrawPolygon(pen, new[]
                        {
                            new PointF(x + w * 0.50f, y + h * 0.10f),
                            new PointF(x + w * 0.84f, y + h * 0.24f),
                            new PointF(x + w * 0.80f, y + h * 0.62f),
                            new PointF(x + w * 0.50f, y + h * 0.90f),
                            new PointF(x + w * 0.20f, y + h * 0.62f),
                            new PointF(x + w * 0.16f, y + h * 0.24f)
                        });
                        break;

                    case "logout":
                        // Door + exit arrow
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + w * 0.46f, y + h * 0.16f),
                            new PointF(x + w * 0.16f, y + h * 0.16f),
                            new PointF(x + w * 0.16f, y + h * 0.84f),
                            new PointF(x + w * 0.46f, y + h * 0.84f)
                        });
                        g.DrawLine(pen, x + w * 0.42f, y + h * 0.50f, x + w * 0.86f, y + h * 0.50f);
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + w * 0.68f, y + h * 0.32f),
                            new PointF(x + w * 0.86f, y + h * 0.50f),
                            new PointF(x + w * 0.68f, y + h * 0.68f)
                        });
                        break;

                    default:
                        g.DrawEllipse(pen, x + w * 0.20f, y + h * 0.20f, w * 0.60f, h * 0.60f);
                        break;
                }
            }

            g.SmoothingMode = prevMode;
        }
    }
}
