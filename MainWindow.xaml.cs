using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace RaytracerWPF
{
    public partial class MainWindow : Window
    {
        private Scene _scene = new Scene();

        public MainWindow()
        {
            InitializeComponent();
            StatusText.Text = "Готово. Выберите режим рендеринга.";
        }

        private void RenderBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int w = int.Parse(WidthBox.Text);
                int h = int.Parse(HeightBox.Text);

                RenderMode mode = GetSelectedRenderMode();

                _scene = new Scene();

                ParseSphereLine(Sphere1Box.Text);
                if (!string.IsNullOrWhiteSpace(Sphere2Box.Text))
                    ParseSphereLine(Sphere2Box.Text);
                if (!string.IsNullOrWhiteSpace(Sphere3Box.Text))
                    ParseSphereLine(Sphere3Box.Text);

                var lightParts = LightBox.Text.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => double.Parse(p, CultureInfo.InvariantCulture)).ToArray();
                _scene.LightPos = new Vec(lightParts[0], lightParts[1], lightParts[2]);

                _scene.Camera = Camera.CreateLookAt(new Vec(0, 0, 0), new Vec(0, 0, -1), new Vec(0, 1, 0), fovDeg: 60, aspect: (double)w / h);

                var renderer = new Renderer();
                var bmp = renderer.RenderToBitmap(_scene, w, h, mode);
                Viewport.Source = bmp;

                StatusText.Text = $"Рендер готов: {w}x{h} - {GetModeDescription(mode)}";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Ошибка: " + ex.Message;
            }
        }

        private RenderMode GetSelectedRenderMode()
        {
            return RenderModeCombo.SelectedIndex switch
            {
                0 => RenderMode.Full,
                1 => RenderMode.GeometryOnly,
                2 => RenderMode.DiffuseOnly,
                3 => RenderMode.ShadowsOnly,
                4 => RenderMode.Normals,
                _ => RenderMode.Full
            };
        }

        private string GetModeDescription(RenderMode mode)
        {
            return mode switch
            {
                RenderMode.Full => "Полный рендеринг",
                RenderMode.GeometryOnly => "Только геометрия",
                RenderMode.DiffuseOnly => "Диффузное освещение",
                RenderMode.ShadowsOnly => "Карта теней",
                RenderMode.Normals => "Визуализация нормалей",
                _ => "Неизвестный режим"
            };
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Viewport.Source is not BitmapSource bmp)
                {
                    StatusText.Text = "Сначала выполните рендер.";
                    return;
                }

                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PNG Image|*.png",
                    FileName = $"raytrace_{DateTime.Now:yyyyMMdd_HHmmss}.png"
                };

                if (dlg.ShowDialog() == true)
                {
                    using var fs = File.Create(dlg.FileName);
                    var encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(bmp));
                    encoder.Save(fs);
                    StatusText.Text = $"Сохранено: {dlg.FileName}";
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = "Ошибка сохранения: " + ex.Message;
            }
        }

        private void ParseSphereLine(string line)
        {
            var p = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(t => double.Parse(t, CultureInfo.InvariantCulture)).ToArray();
            if (p.Length < 7) throw new Exception("Ожидалось 7 чисел: x y z radius R G B");
            _scene.Objects.Add(new Sphere(new Vec(p[0], p[1], p[2]), p[3], new Vec(p[4], p[5], p[6])));
        }
    }
}