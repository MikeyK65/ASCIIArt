using System.Diagnostics;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace ASCIIArt
{
    public partial class Form1 : Form
    {
        private const string AsciiRamp = "@%#*+=-:. ";
        private const int ImageCharactersPerLine = 120;
        private const int VideoCharactersPerLine = 96;
        private const float AsciiFontSize = 8f;

        private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".bmp", ".gif"
        };

        private static readonly HashSet<string> VideoExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".mp4", ".mov", ".avi", ".wmv", ".mkv"
        };

        private string? selectedFilePath;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object? sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            selectedFilePath = openFileDialog.FileName;
            txtSelectedFile.Text = selectedFilePath;
            lblStatus.Text = "Ready to convert.";
            btnConvert.Enabled = true;
            lnkSavedFile.Visible = false;
            lnkSavedFile.Text = string.Empty;
            lnkSavedFile.Tag = null;
        }

        private async void btnConvert_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedFilePath) || !File.Exists(selectedFilePath))
            {
                lblStatus.Text = "Please select a valid source file.";
                btnConvert.Enabled = false;
                return;
            }

            ToggleUi(false);
            lblStatus.Text = "Converting file to ASCII art...";
            lnkSavedFile.Visible = false;

            try
            {
                string outputPath = await Task.Run(() => ConvertSelectedFile(selectedFilePath));
                lblStatus.Text = $"Saved ASCII art to: {outputPath}";
                lnkSavedFile.Text = outputPath;
                lnkSavedFile.Tag = outputPath;
                lnkSavedFile.Visible = true;
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Conversion failed: {ex.Message}";
            }
            finally
            {
                ToggleUi(true);
            }
        }

        private void lnkSavedFile_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lnkSavedFile.Tag is not string outputPath || !File.Exists(outputPath))
            {
                lblStatus.Text = "The saved output file could not be found.";
                lnkSavedFile.Visible = false;
                return;
            }

            Process.Start(new ProcessStartInfo(outputPath)
            {
                UseShellExecute = true
            });
        }

        private void ToggleUi(bool isEnabled)
        {
            btnBrowse.Enabled = isEnabled;
            btnConvert.Enabled = isEnabled && !string.IsNullOrWhiteSpace(selectedFilePath);
        }

        private static string ConvertSelectedFile(string sourcePath)
        {
            string extension = Path.GetExtension(sourcePath);
            bool isImage = ImageExtensions.Contains(extension);
            bool isVideo = VideoExtensions.Contains(extension);

            if (!isImage && !isVideo)
            {
                throw new NotSupportedException("Please choose a supported image or video file.");
            }

            if (isVideo)
            {
                return ConvertVideoToAsciiHtml(sourcePath);
            }

            using Bitmap sourceBitmap = LoadImageBitmap(sourcePath);
            using Bitmap asciiBitmap = BuildAsciiBitmap(sourceBitmap);

            string outputDirectory = Path.Combine(Path.GetDirectoryName(sourcePath)!, "output");
            Directory.CreateDirectory(outputDirectory);

            string outputName = $"{Path.GetFileNameWithoutExtension(sourcePath)}_ascii{extension}";
            string outputPath = Path.Combine(outputDirectory, outputName);
            asciiBitmap.Save(outputPath, GetImageFormat(extension));
            return outputPath;
        }

        private static Bitmap LoadImageBitmap(string sourcePath)
        {
            using FileStream fileStream = File.OpenRead(sourcePath);
            using Image image = Image.FromStream(fileStream);
            return new Bitmap(image);
        }

        private static Bitmap BuildAsciiBitmap(Bitmap sourceBitmap)
        {
            string asciiText = BuildAsciiText(sourceBitmap, ImageCharactersPerLine);
            return RenderAsciiBitmap(asciiText);
        }

        private static string BuildAsciiText(Bitmap sourceBitmap, int maxCharactersPerLine)
        {
            int outputWidth = Math.Min(maxCharactersPerLine, Math.Max(1, sourceBitmap.Width));
            double aspectRatio = (double)sourceBitmap.Height / sourceBitmap.Width;
            int outputHeight = Math.Max(1, (int)Math.Round(outputWidth * aspectRatio * 0.5));

            using Bitmap resizedBitmap = new(outputWidth, outputHeight, PixelFormat.Format24bppRgb);
            using (Graphics resizeGraphics = Graphics.FromImage(resizedBitmap))
            {
                resizeGraphics.Clear(Color.Black);
                resizeGraphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                resizeGraphics.DrawImage(sourceBitmap, 0, 0, outputWidth, outputHeight);
            }

            StringBuilder asciiBuilder = new();
            for (int y = 0; y < resizedBitmap.Height; y++)
            {
                for (int x = 0; x < resizedBitmap.Width; x++)
                {
                    Color pixel = resizedBitmap.GetPixel(x, y);
                    int brightness = (pixel.R + pixel.G + pixel.B) / 3;
                    int index = brightness * (AsciiRamp.Length - 1) / 255;
                    asciiBuilder.Append(AsciiRamp[index]);
                }

                asciiBuilder.AppendLine();
            }

            return asciiBuilder.ToString();
        }

        private static Bitmap RenderAsciiBitmap(string asciiText)
        {
            string[] lines = asciiText
                .Split(Environment.NewLine, StringSplitOptions.None)
                .Where(line => !string.IsNullOrEmpty(line))
                .ToArray();

            using Font font = new("Consolas", AsciiFontSize, GraphicsUnit.Point);
            using Bitmap measureBitmap = new(1, 1);
            using Graphics measureGraphics = Graphics.FromImage(measureBitmap);
            SizeF textSize = measureGraphics.MeasureString(asciiText, font, int.MaxValue, StringFormat.GenericTypographic);

            int padding = 16;
            int bitmapWidth = Math.Max(1, (int)Math.Ceiling(textSize.Width) + (padding * 2));
            int lineHeight = Math.Max(1, (int)Math.Ceiling(font.GetHeight(measureGraphics)));
            int bitmapHeight = Math.Max(1, (lineHeight * Math.Max(1, lines.Length)) + (padding * 2));

            Bitmap result = new(bitmapWidth, bitmapHeight, PixelFormat.Format24bppRgb);
            using Graphics graphics = Graphics.FromImage(result);
            using SolidBrush textBrush = new(Color.White);

            graphics.Clear(Color.Black);
            graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            graphics.DrawString(asciiText, font, textBrush, new PointF(padding, padding), StringFormat.GenericTypographic);

            return result;
        }

        private static string ConvertVideoToAsciiHtml(string sourcePath)
        {
            const double targetFramesPerSecond = 10d;

            string outputDirectory = Path.Combine(Path.GetDirectoryName(sourcePath)!, "output");
            Directory.CreateDirectory(outputDirectory);

            string outputName = $"{Path.GetFileNameWithoutExtension(sourcePath)}_ascii.html";
            string outputPath = Path.Combine(outputDirectory, outputName);

            using OpenCvSharp.VideoCapture capture = new(sourcePath);
            if (!capture.IsOpened())
            {
                throw new InvalidOperationException("The selected video could not be opened.");
            }

            double sourceFramesPerSecond = capture.Fps;
            if (double.IsNaN(sourceFramesPerSecond) || double.IsInfinity(sourceFramesPerSecond) || sourceFramesPerSecond <= 0)
            {
                sourceFramesPerSecond = targetFramesPerSecond;
            }

            int frameStep = Math.Max(1, (int)Math.Round(sourceFramesPerSecond / targetFramesPerSecond));
            int frameDelayMilliseconds = Math.Max(1, (int)Math.Round((1000d * frameStep) / sourceFramesPerSecond));

            using StreamWriter writer = new(outputPath, false, new UTF8Encoding(false));
            WriteAsciiVideoHtmlHeader(writer, Path.GetFileName(sourcePath), frameDelayMilliseconds);

            using OpenCvSharp.Mat frame = new();
            bool wroteFrames = false;
            int frameIndex = 0;

            while (capture.Read(frame))
            {
                if (frame.Empty())
                {
                    break;
                }

                if (frameIndex++ % frameStep != 0)
                {
                    continue;
                }

                using Bitmap frameBitmap = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(frame);
                string asciiFrame = BuildAsciiText(frameBitmap, VideoCharactersPerLine);

                if (wroteFrames)
                {
                    writer.WriteLine(",");
                }

                writer.Write(JsonSerializer.Serialize(asciiFrame));
                wroteFrames = true;
            }

            if (!wroteFrames)
            {
                throw new InvalidOperationException("No frames could be read from the selected video.");
            }

            WriteAsciiVideoHtmlFooter(writer);
            return outputPath;
        }

        private static void WriteAsciiVideoHtmlHeader(StreamWriter writer, string sourceFileName, int frameDelayMilliseconds)
        {
            string safeTitle = System.Net.WebUtility.HtmlEncode(sourceFileName);

            writer.WriteLine("<!DOCTYPE html>");
            writer.WriteLine("<html lang=\"en\">");
            writer.WriteLine("<head>");
            writer.WriteLine("  <meta charset=\"utf-8\" />");
            writer.WriteLine($"  <title>{safeTitle} - ASCII Video</title>");
            writer.WriteLine("  <style>");
            writer.WriteLine("    body { margin: 0; padding: 16px; background: #000; color: #fff; font-family: Consolas, 'Courier New', monospace; }");
            writer.WriteLine("    .meta { margin-bottom: 12px; color: #9f9f9f; }");
            writer.WriteLine("    pre { margin: 0; font-size: 8px; line-height: 8px; white-space: pre; } ");
            writer.WriteLine("  </style>");
            writer.WriteLine("</head>");
            writer.WriteLine("<body>");
            writer.WriteLine($"  <div class=\"meta\">ASCII video generated from {safeTitle}</div>");
            writer.WriteLine("  <pre id=\"frame\"></pre>");
            writer.WriteLine("  <script>");
            writer.WriteLine($"    const frameDelay = {frameDelayMilliseconds};");
            writer.WriteLine("    const frames = [");
        }

        private static void WriteAsciiVideoHtmlFooter(StreamWriter writer)
        {
            writer.WriteLine();
            writer.WriteLine("    ];");
            writer.WriteLine("    const frameElement = document.getElementById('frame');");
            writer.WriteLine("    let frameIndex = 0;");
            writer.WriteLine("    const renderFrame = () => {");
            writer.WriteLine("      frameElement.textContent = frames[frameIndex];");
            writer.WriteLine("      frameIndex = (frameIndex + 1) % frames.length;");
            writer.WriteLine("    };");
            writer.WriteLine("    renderFrame();");
            writer.WriteLine("    if (frames.length > 1) {");
            writer.WriteLine("      setInterval(renderFrame, frameDelay);");
            writer.WriteLine("    }");
            writer.WriteLine("  </script>");
            writer.WriteLine("</body>");
            writer.WriteLine("</html>");
        }

        private static ImageFormat GetImageFormat(string extension)
        {
            return extension.ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                ".png" => ImageFormat.Png,
                ".bmp" => ImageFormat.Bmp,
                ".gif" => ImageFormat.Gif,
                _ => throw new NotSupportedException("Please choose a supported image file.")
            };
        }

        private static class ShellThumbnailProvider
        {
            public static Bitmap GetThumbnail(string filePath, Size size)
            {
                Guid factoryId = typeof(IShellItemImageFactory).GUID;
                SHCreateItemFromParsingName(filePath, IntPtr.Zero, ref factoryId, out IShellItemImageFactory factory);
                factory.GetImage(new NativeSize(size.Width, size.Height), ShellItemImageOptions.BiggerSizeOk | ShellItemImageOptions.ThumbnailOnly, out IntPtr hBitmap);

                if (hBitmap == IntPtr.Zero)
                {
                    throw new InvalidOperationException("A preview image could not be created for the selected video.");
                }

                try
                {
                    using Image image = Image.FromHbitmap(hBitmap);
                    return new Bitmap(image);
                }
                finally
                {
                    DeleteObject(hBitmap);
                }
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private readonly struct NativeSize(int width, int height)
        {
            public readonly int Width = width;
            public readonly int Height = height;
        }

        [Flags]
        private enum ShellItemImageOptions
        {
            BiggerSizeOk = 0x1,
            ThumbnailOnly = 0x8
        }

        [ComImport]
        [Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IShellItemImageFactory
        {
            void GetImage(NativeSize size, ShellItemImageOptions flags, out IntPtr phbm);
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        private static extern void SHCreateItemFromParsingName(
            string path,
            IntPtr pbc,
            ref Guid riid,
            [MarshalAs(UnmanagedType.Interface)] out IShellItemImageFactory shellItemImageFactory);

        [DllImport("gdi32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DeleteObject(IntPtr hObject);
    }
}
