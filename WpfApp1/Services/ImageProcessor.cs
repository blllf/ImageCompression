using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Services
{
    public static class ImageProcessor
    {
        public static async Task ProcessImageAsync(string inputPath, string outputPath, int quality, string outputFormat) {
            using var image = await Image.LoadAsync(inputPath);

            IImageEncoder encoder;

            switch (outputFormat.ToLower()) {
                case "jpg":
                case "jpeg":
                    encoder = new JpegEncoder { Quality = quality, SkipMetadata = true, ColorType = JpegEncodingColor.YCbCrRatio420 };
                    break;
                case "png":
                    //// 根据 quality 值选择压缩级别
                    //var compressionLevel = quality switch {
                    //    >= 90 => PngCompressionLevel.BestSpeed,    // 最快压缩速度，文件相对较大
                    //    >= 70 => PngCompressionLevel.DefaultCompression,    
                    //    _ => PngCompressionLevel.BestCompression    //最高压缩率，文件最小但处理时间最长
                    //};
                    //encoder = new PngEncoder { CompressionLevel = compressionLevel , ColorType = PngColorType.RgbWithAlpha, Quantizer };
                    // 判断是否适合量化（简单规则：尺寸小 or 颜色少）
                    bool shouldQuantize = image.Width * image.Height < 5_000_000; // 小于 5000万像素

                    if (shouldQuantize) {
                        image.Mutate(ctx => ctx.Quantize());
                        encoder = new PngEncoder {
                            CompressionLevel = PngCompressionLevel.BestCompression,
                            ColorType = PngColorType.Palette
                        };
                    }
                    else {
                        // 大图或照片类，不量化（但其实不该用 PNG！）
                        encoder = new PngEncoder {
                            CompressionLevel = PngCompressionLevel.DefaultCompression,
                        };
                    }
                    break;
                case "webp":
                    encoder = new WebpEncoder { Quality = quality };
                    break;
                default:
                    throw new NotSupportedException($"不支持的格式: {outputFormat}");
            }

            await image.SaveAsync(outputPath, encoder);
        }
    }
}
