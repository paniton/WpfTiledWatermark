using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace WpfTiledWatermark;

public partial class MainWindow : Window
{
    private readonly List<string> _loadedFilePaths = new();
    private BitmapSource? _currentSourceBitmap;
    private BitmapSource? _currentWatermarkedBitmap;
    private bool _isLoaded;

    public MainWindow()
    {
        InitializeComponent();

        var systemFonts = Fonts.SystemFontFamilies
            .Select(f => f.Source)
            .OrderBy(name => name)
            .ToList();

        CmbFontFamily.ItemsSource = systemFonts;
        CmbFontFamily.SelectedItem = systemFonts.Contains("Segoe UI") ? "Segoe UI" : systemFonts.FirstOrDefault();

        _isLoaded = true;
    }

    private void BtnOpenImage_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "เลือกรูปภาพ JPEG หรือ PNG (เลือกได้ 1 หรือหลายไฟล์)",
            Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|PNG (*.png)|*.png",
            Multiselect = true
        };

        if (dialog.ShowDialog() == true)
        {
            LoadImageFiles(dialog.FileNames);
        }
    }

    private void BtnClearImages_Click(object sender, RoutedEventArgs e)
    {
        _loadedFilePaths.Clear();
        LstFiles.Items.Clear();
        _currentSourceBitmap = null;
        _currentWatermarkedBitmap = null;
        ImgPreview.Source = null;
        TxtDropHint.Visibility = Visibility.Visible;
        BtnSaveImage.IsEnabled = false;
        UpdateUiState();
    }

    private void LoadImageFiles(IEnumerable<string> filePaths)
    {
        var validFiles = filePaths
            .Where(File.Exists)
            .Where(p => Path.GetExtension(p).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (validFiles.Count == 0)
        {
            MessageBox.Show("ไม่พบไฟล์รูปภาพนามสกุล .jpg, .jpeg หรือ .png ที่ถูกต้อง", "แจ้งเตือน", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _loadedFilePaths.Clear();
        _loadedFilePaths.AddRange(validFiles);

        LstFiles.Items.Clear();
        foreach (string path in _loadedFilePaths)
        {
            LstFiles.Items.Add(Path.GetFileName(path));
        }

        BtnSaveImage.IsEnabled = true;
        TxtDropHint.Visibility = Visibility.Collapsed;
        UpdateUiState();

        // เลือกแสดงตัวอย่างไฟล์แรก
        LstFiles.SelectedIndex = 0;
    }

    private void UpdateUiState()
    {
        int count = _loadedFilePaths.Count;
        TxtFileListHeader.Text = $"รายการรูปภาพที่โหลด ({count} ไฟล์)";
        BtnSaveImage.Content = count > 1
            ? $"บันทึกทั้งหมดเป็นไฟล์ ZIP ({count} รูป)"
            : "บันทึกรูปภาพที่ใส่ลายน้ำ";
    }

    private void LstFiles_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (LstFiles.SelectedIndex < 0 || LstFiles.SelectedIndex >= _loadedFilePaths.Count) return;

        string selectedPath = _loadedFilePaths[LstFiles.SelectedIndex];
        _currentSourceBitmap = LoadBitmapFromFile(selectedPath);
        RefreshPreview();
    }

    private void Setting_Changed(object sender, RoutedEventArgs e)
    {
        if (!_isLoaded || _currentSourceBitmap == null) return;
        RefreshPreview();
    }

    private void RefreshPreview()
    {
        if (_currentSourceBitmap == null) return;
        _currentWatermarkedBitmap = RenderTiledWatermark(_currentSourceBitmap);
        ImgPreview.Source = _currentWatermarkedBitmap;
    }

    private void BtnSaveImage_Click(object sender, RoutedEventArgs e)
    {
        if (_loadedFilePaths.Count == 0) return;

        try
        {
            if (_loadedFilePaths.Count == 1)
            {
                SaveSingleImage();
            }
            else
            {
                SaveMultipleImagesAsZip();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"เกิดข้อผิดพลาดระหว่างบันทึกไฟล์:\n{ex.Message}", "ข้อผิดพลาด", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SaveSingleImage()
    {
        string sourcePath = _loadedFilePaths[0];
        string originalExt = Path.GetExtension(sourcePath).ToLowerInvariant();
        string baseName = Path.GetFileNameWithoutExtension(sourcePath);
        bool preferJpeg = originalExt is ".jpg" or ".jpeg";

        var dialog = new SaveFileDialog
        {
            Title = "ระบุชื่อไฟล์รูปภาพที่ต้องการบันทึก",
            Filter = preferJpeg
                ? "JPEG Image (*.jpg)|*.jpg|PNG Image (*.png)|*.png"
                : "PNG Image (*.png)|*.png|JPEG Image (*.jpg)|*.jpg",
            DefaultExt = preferJpeg ? ".jpg" : ".png",
            FileName = $"{baseName}_watermarked{(preferJpeg ? ".jpg" : ".png")}"
        };

        if (dialog.ShowDialog() == true)
        {
            BitmapSource source = LoadBitmapFromFile(sourcePath);
            BitmapSource rendered = RenderTiledWatermark(source);

            string targetExt = Path.GetExtension(dialog.FileName).ToLowerInvariant();
            byte[] encodedBytes = EncodeBitmap(rendered, targetExt);
            File.WriteAllBytes(dialog.FileName, encodedBytes);

            MessageBox.Show("บันทึกรูปภาพเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void SaveMultipleImagesAsZip()
    {
        var dialog = new SaveFileDialog
        {
            Title = "ระบุชื่อไฟล์ ZIP ที่ต้องการบันทึก",
            Filter = "ZIP Archive (*.zip)|*.zip",
            DefaultExt = ".zip",
            FileName = "watermarked_images.zip"
        };

        if (dialog.ShowDialog() == true)
        {
            using var zipMemory = new MemoryStream();
            using (var archive = new ZipArchive(zipMemory, ZipArchiveMode.Create, leaveOpen: true))
            {
                var usedEntryNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (string filePath in _loadedFilePaths)
                {
                    BitmapSource source = LoadBitmapFromFile(filePath);
                    BitmapSource rendered = RenderTiledWatermark(source);

                    string ext = Path.GetExtension(filePath).ToLowerInvariant();
                    string outputExt = ext is ".jpg" or ".jpeg" ? ext : ".png";
                    byte[] imageBytes = EncodeBitmap(rendered, outputExt);

                    string baseName = Path.GetFileNameWithoutExtension(filePath);
                    string entryName = $"{baseName}_watermarked{outputExt}";
                    int dupIndex = 1;
                    while (!usedEntryNames.Add(entryName))
                    {
                        entryName = $"{baseName}_watermarked ({dupIndex++}){outputExt}";
                    }

                    ZipArchiveEntry entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
                    using Stream entryStream = entry.Open();
                    entryStream.Write(imageBytes, 0, imageBytes.Length);
                }
            }

            File.WriteAllBytes(dialog.FileName, zipMemory.ToArray());
            MessageBox.Show(
                $"บันทึกไฟล์ ZIP เรียบร้อยแล้ว ({_loadedFilePaths.Count} รูปภาพ)",
                "สำเร็จ",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    private static BitmapSource LoadBitmapFromFile(string filePath)
    {
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.UriSource = new Uri(Path.GetFullPath(filePath));
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }

    private static byte[] EncodeBitmap(BitmapSource bitmap, string extension)
    {
        BitmapEncoder encoder = extension is ".jpg" or ".jpeg"
            ? new JpegBitmapEncoder { QualityLevel = 92 }
            : new PngBitmapEncoder();

        encoder.Frames.Add(BitmapFrame.Create(bitmap));

        using var ms = new MemoryStream();
        encoder.Save(ms);
        return ms.ToArray();
    }

    private Color GetSelectedTextColor()
    {
        if (CmbColor.SelectedItem is ComboBoxItem item && item.Tag is string colorName)
        {
            return (Color)ColorConverter.ConvertFromString(colorName);
        }
        return Colors.White;
    }

    private BitmapSource RenderTiledWatermark(BitmapSource sourceBitmap)
    {
        int pixelWidth = sourceBitmap.PixelWidth;
        int pixelHeight = sourceBitmap.PixelHeight;
        double dpiX = sourceBitmap.DpiX > 0 ? sourceBitmap.DpiX : 96;
        double dpiY = sourceBitmap.DpiY > 0 ? sourceBitmap.DpiY : 96;

        double dipWidth = pixelWidth * 96.0 / dpiX;
        double dipHeight = pixelHeight * 96.0 / dpiY;

        string text = string.IsNullOrWhiteSpace(TxtWatermark.Text) ? "WATERMARK" : TxtWatermark.Text;
        string fontName = CmbFontFamily.SelectedItem as string ?? "Segoe UI";
        double fontSize = SldFontSize.Value;
        double angle = SldAngle.Value;
        double opacity = SldOpacity.Value;
        double stepX = SldStepX.Value;
        double stepY = SldStepY.Value;

        var visual = new DrawingVisual();
        using (DrawingContext dc = visual.RenderOpen())
        {
            dc.DrawImage(sourceBitmap, new Rect(0, 0, dipWidth, dipHeight));

            var brush = new SolidColorBrush(GetSelectedTextColor()) { Opacity = opacity };
            brush.Freeze();

            var formattedText = new FormattedText(
                text,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(new FontFamily(fontName), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal),
                fontSize,
                brush,
                96.0 / dpiX);

            double diagonal = Math.Sqrt(dipWidth * dipWidth + dipHeight * dipHeight);
            double startX = -diagonal;
            double endX = dipWidth + diagonal;
            double startY = -diagonal;
            double endY = dipHeight + diagonal;

            int rowIndex = 0;
            for (double y = startY; y <= endY; y += stepY)
            {
                double rowOffsetX = (rowIndex % 2 == 1) ? stepX / 2.0 : 0.0;

                for (double x = startX; x <= endX; x += stepX)
                {
                    double drawX = x + rowOffsetX;
                    var transformGroup = new TransformGroup();
                    transformGroup.Children.Add(new RotateTransform(angle, drawX, y));
                    transformGroup.Freeze();

                    dc.PushTransform(transformGroup);
                    dc.DrawText(formattedText, new Point(drawX, y));
                    dc.Pop();
                }

                rowIndex++;
            }
        }

        var rtb = new RenderTargetBitmap(pixelWidth, pixelHeight, dpiX, dpiY, PixelFormats.Pbgra32);
        rtb.Render(visual);
        rtb.Freeze();
        return rtb;
    }

    private void Window_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void Window_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            LoadImageFiles(files);
        }
    }

    private void BtnAbout_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "WPF Text Tiled Watermark\n" +
            "License: Apache License, Version 2.0\n\n" +
            "แจกจ่ายฟรีทั้ง Source Code และ Binary ผ่านทาง GitHub\n" +
            "เครดิต AI Agent: พัฒนาและปรับปรุงโครงสร้างโค้ดด้วยความช่วยเหลือจาก AI Agent (Gemini) โดยมีมนุษย์เป็นผู้กำกับดูแลและตรวจสอบ",
            "About - Apache License 2.0",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}