using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace WpfApp1.Models
{
    public class ImageItem
    {
        public string OriginalPath { get; set; }
        public string FileName => Path.GetFileName(OriginalPath);
        public long OriginalSize { get; set; }
        public string OutputPath { get; set; } = string.Empty;
        public BitmapImage Thumbnail { get; set; } = new();
    }
}
