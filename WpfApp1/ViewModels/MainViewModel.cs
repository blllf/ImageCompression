using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ImageItem> _images = new();

        [ObservableProperty]
        private int _quality = 80; // 默认 80%

        [ObservableProperty]
        private string _outputFolder = "";

        [ObservableProperty]
        private bool _isProcessing;

        public IReadOnlyList<string> OutputFormats { get; } = new[] { "jpg", "png", "webp" };

        // 当前选中的格式（默认 jpg）
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsQualityEnabled))]
        private string _selectedOutputFormat = "jpg";

        // 新增只读属性：是否启用质量控件
        public bool IsQualityEnabled => !string.Equals(SelectedOutputFormat, "png", StringComparison.OrdinalIgnoreCase);

        // 新增：当不在处理中时，允许点击按钮
        public bool CanProcess => !IsProcessing;

        // 这个方法必须和上面的字段/属性在同一类中！
        partial void OnIsProcessingChanged(bool value) {
            // 当 IsProcessing 改变时，通知 UI：CanProcess 也变了
            OnPropertyChanged(nameof(CanProcess));
        }

        [RelayCommand]
        private void SelectImages() {
            var dialog = new OpenFileDialog {
                Multiselect = true,
                Filter = "图像文件|*.jpg;*.jpeg;*.png;*.webp;*.bmp"
            };
            if (dialog.ShowDialog() == true) {
                LoadImages(dialog.FileNames);
            }
        }

        [RelayCommand]
        private void SelectOutputFolder() {
            var dialog = new OpenFolderDialog();
            if (dialog.ShowDialog() == true) {
                OutputFolder = dialog.FolderName;
            }
        }

        private void LoadImages(string[] paths) {
            Images.Clear();
            foreach (var path in paths) {
                //var size = new FileInfo(path).Length;
                //Images.Add(new ImageItem { OriginalPath = path, OriginalSize = size });
                try {
                    var size = new FileInfo(path).Length;
                    var thumbnail = CreateThumbnail(path, 80, 60); // 宽80，高60

                    Images.Add(new ImageItem {
                        OriginalPath = path,
                        OriginalSize = size,
                        Thumbnail = thumbnail
                    });
                }
                catch (Exception ex) {
                    // 跳过无效图片（如损坏文件）
                    MessageBox.Show($"无法加载图片 {path}：{ex.Message}", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        // 创建缩略图的方法（线程安全，仅用于 UI 线程）
        private BitmapImage CreateThumbnail(string imagePath, int width, int height) {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(imagePath);
            bitmap.DecodePixelWidth = width;
            bitmap.DecodePixelHeight = height;
            bitmap.CacheOption = BitmapCacheOption.OnLoad; // 立即加载，避免文件被占用
            bitmap.EndInit();
            bitmap.Freeze(); // 允许跨线程使用（虽此处不需要，但好习惯）
            return bitmap;
        }

        [RelayCommand]
        private async Task ProcessImagesAsync() {
            if (Images.Count == 0) {
                MessageBox.Show("请先选择图片！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(OutputFolder)) {
                MessageBox.Show("请选择输出文件夹！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsProcessing = true;
            try {
                var tasks = new List<Task>();
                foreach (var item in Images) {
                    var newExt = SelectedOutputFormat.ToLowerInvariant();
                    if (newExt == "jpeg") {
                        newExt = "jpg";
                    }
                    var ext = Path.GetExtension(item.OriginalPath).TrimStart('.');
                    var outputName = Path.ChangeExtension(Path.GetFileName(item.OriginalPath), newExt);
                    var outputPath = Path.Combine(OutputFolder, outputName);
                    item.OutputPath = outputPath;

                    tasks.Add(ImageProcessor.ProcessImageAsync(item.OriginalPath, outputPath, Quality, newExt));
                }

                await Task.WhenAll(tasks);
                MessageBox.Show($"处理完成！共 {Images.Count} 张图片。", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) {
                MessageBox.Show($"处理失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally {
                IsProcessing = false;
            }
        }

        [RelayCommand]
        private void ClearImages() {
            Images.Clear(); // 只清空图片列表，其他都不动
        }


    }
}
