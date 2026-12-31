// TEMPORARY (throwaway CI branch only): renders the Keyboard Shortcuts window to PNG.
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using geetRPCS.Services;
using geetRPCS.UI.Modern;

namespace Tests
{
    internal static class Shot
    {
        private sealed class Host : IHotkeyHost
        {
            public Dictionary<string, string> Load() => new Dictionary<string, string>();
            public void Save(Dictionary<string, string> map) { }
            public bool Sound { get; set; } = true;
            public bool IsAvailable(HotkeyGesture gesture) => true;
        }

        public static void Run()
        {
            WpfHost.EnsureInitialized();
            Directory.CreateDirectory("shots");
            foreach (var mode in new[] { "Dark", "Light" })
            {
                WpfHost.ApplyThemeMode(mode);
                var w = new HotkeyManagerWindow(new Host()) { WindowStartupLocation = WindowStartupLocation.Manual, Left = 0, Top = 0 };
                w.Show();
                w.UpdateLayout();
                System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                var root = (FrameworkElement)VisualTreeHelper.GetChild(w, 0); // whole client area incl. margins
                int pw = (int)Math.Ceiling(root.ActualWidth * 2), ph = (int)Math.Ceiling(root.ActualHeight * 2);
                var rtb = new RenderTargetBitmap(pw, ph, 192, 192, PixelFormats.Pbgra32);
                var dv = new DrawingVisual();
                using (var dc = dv.RenderOpen())
                {
                    dc.DrawRectangle(w.Background, null, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
                    dc.DrawRectangle(new VisualBrush(root) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top, ViewboxUnits = BrushMappingMode.Absolute, Viewbox = new Rect(0, 0, root.ActualWidth, root.ActualHeight) }, null, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
                }
                rtb.Render(dv);
                var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(rtb));
                using (var fs = File.Create($"shots/hotkeys-{mode.ToLowerInvariant()}.png")) enc.Save(fs);
                Console.WriteLine($"SHOT {mode}: window {w.ActualWidth}x{w.ActualHeight}, content {root.ActualWidth}x{root.ActualHeight}");
                w.Close();
            }
        }
    }
}
