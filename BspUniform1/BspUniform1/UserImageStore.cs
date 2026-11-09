using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace BspUniform1
{
    /// <summary>
    /// The users' signature images. Any supported picture can be chosen (LoadEditable); the editor
    /// turns it into a cut-out, and that is stored as a transparent PNG (EncodePng). JPEG files
    /// saved by earlier versions stay valid and are read and published as they are.
    /// </summary>
    internal sealed class UserImageStore
    {
        internal const int MaximumImageBytes = 100 * 1024;
        // A larger source is refused before decoding.
        internal const long MaximumSourceBytes = 50L * 1024 * 1024;
        internal const int EditMaximumSide = 2400;
        private const int ShrinkStartSide = 1200;
        private const int ShrinkMinimumSide = 64;
        private const int ExifOrientationId = 0x0112;
        private static readonly string[] SignatureExtensions =
        {
            ".jpg", ".jpeg", ".jfif", ".png", ".bmp", ".dib", ".gif", ".tif", ".tiff"
        };
        private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        private readonly string databaseDirectory;

        internal UserImageStore(string databaseFile)
        {
            databaseDirectory = Path.GetDirectoryName(Path.GetFullPath(databaseFile));
        }

        internal string DefaultDirectory => Path.Combine(databaseDirectory, "UserImages");

        internal static bool IsPng(byte[] bytes)
        {
            if (bytes == null || bytes.Length < PngSignature.Length)
            {
                return false;
            }
            for (int i = 0; i < PngSignature.Length; i++)
            {
                if (bytes[i] != PngSignature[i])
                {
                    return false;
                }
            }
            return true;
        }

        // A stored signature: a JPEG or a PNG under the limit, whose content matches its extension.
        // Keep the validated bytes so later changes to the file cannot bypass validation.
        internal static byte[] ReadStored(string fileName)
        {
            string extension = Path.GetExtension(fileName);
            bool png = string.Equals(extension, ".png", StringComparison.OrdinalIgnoreCase);
            if (!png && !string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(extension, ".jpeg", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(UserManagementResources.Get("InvalidImage"));
            }

            // Check the size before reading or decoding the image.
            using (var stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length == 0 || stream.Length >= MaximumImageBytes)
                {
                    throw new InvalidDataException(UserManagementResources.Get("ImageTooLarge"));
                }

                var bytes = new byte[(int)stream.Length];
                int offset = 0;
                while (offset < bytes.Length)
                {
                    int read = stream.Read(bytes, offset, bytes.Length - offset);
                    if (read == 0)
                    {
                        throw new EndOfStreamException();
                    }
                    offset += read;
                }
                using (CreatePreview(bytes)) { }
                if (IsPng(bytes) != png)
                {
                    throw new InvalidDataException(UserManagementResources.Get("InvalidImage"));
                }
                return bytes;
            }
        }

        // The chosen file as the signature editor works on it. The extension must be a supported
        // one; the content then decides, so a JPEG saved under a .png name is simply a JPEG.
        internal static Bitmap LoadEditable(string fileName)
        {
            if (Array.FindIndex(SignatureExtensions, extension =>
                string.Equals(extension, Path.GetExtension(fileName), StringComparison.OrdinalIgnoreCase)) < 0)
            {
                throw new InvalidDataException(UserManagementResources.Get("SignatureFormatOnly"));
            }

            long length = new FileInfo(fileName).Length;
            if (length == 0)
            {
                throw new InvalidDataException(UserManagementResources.Get("InvalidImage"));
            }
            if (length > MaximumSourceBytes)
            {
                throw new InvalidDataException(UserManagementResources.Get("SourceTooLarge"));
            }

            try
            {
                using (var stream = new MemoryStream(File.ReadAllBytes(fileName), false))
                using (var image = Image.FromStream(stream, true, true))
                {
                    if (!IsSupported(image.RawFormat))
                    {
                        throw new InvalidDataException(UserManagementResources.Get("SignatureFormatOnly"));
                    }
                    return CreateEditable(image);
                }
            }
            catch (ArgumentException ex)
            {
                throw new InvalidDataException(UserManagementResources.Get("InvalidImage"), ex);
            }
            catch (OutOfMemoryException ex)
            {
                throw new InvalidDataException(UserManagementResources.Get("InvalidImage"), ex);
            }
        }

        private static bool IsSupported(ImageFormat format)
        {
            return format.Guid == ImageFormat.Jpeg.Guid || format.Guid == ImageFormat.Png.Guid ||
                format.Guid == ImageFormat.Bmp.Guid || format.Guid == ImageFormat.Gif.Guid ||
                format.Guid == ImageFormat.Tiff.Guid;
        }

        // Opaque on white and upright. Only a very large photograph is scaled, and well above what
        // the stored signature keeps, so that framing a small part of it still leaves enough.
        internal static Bitmap CreateEditable(Image image)
        {
            RotateFlipType orientation = ExifOrientation(image);
            double scale = Math.Min(1d, (double)EditMaximumSide / Math.Max(image.Width, image.Height));
            int width = Math.Max(1, (int)Math.Round(image.Width * scale));
            int height = Math.Max(1, (int)Math.Round(image.Height * scale));
            var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.DrawImage(image, 0, 0, width, height);
            }
            bitmap.RotateFlip(orientation);
            return bitmap;
        }

        // The cut-out as it is stored: a PNG that keeps its transparency, the longest side first
        // capped at ShrinkStartSide (far more than the report cell shows), then reduced by a
        // quarter until the file is under the limit.
        internal static byte[] EncodePng(Image image)
        {
            double side = Math.Min(Math.Max(image.Width, image.Height), ShrinkStartSide);
            do
            {
                double scale = side / Math.Max(image.Width, image.Height);
                int width = Math.Max(1, (int)Math.Round(image.Width * scale));
                int height = Math.Max(1, (int)Math.Round(image.Height * scale));
                using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
                using (var output = new MemoryStream())
                {
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        graphics.DrawImage(image, 0, 0, width, height);
                    }
                    bitmap.Save(output, ImageFormat.Png);
                    if (output.Length < MaximumImageBytes)
                    {
                        return output.ToArray();
                    }
                }
                side *= 0.75;
            }
            while (side >= ShrinkMinimumSide);
            throw new InvalidDataException(UserManagementResources.Get("ImageTooLarge"));
        }

        private static RotateFlipType ExifOrientation(Image image)
        {
            if (Array.IndexOf(image.PropertyIdList, ExifOrientationId) < 0)
            {
                return RotateFlipType.RotateNoneFlipNone;
            }
            byte[] value = image.GetPropertyItem(ExifOrientationId).Value;
            switch (value != null && value.Length > 0 ? value[0] : 1)
            {
                case 2: return RotateFlipType.RotateNoneFlipX;
                case 3: return RotateFlipType.Rotate180FlipNone;
                case 4: return RotateFlipType.Rotate180FlipX;
                case 5: return RotateFlipType.Rotate90FlipX;
                case 6: return RotateFlipType.Rotate90FlipNone;
                case 7: return RotateFlipType.Rotate270FlipX;
                case 8: return RotateFlipType.Rotate270FlipNone;
                default: return RotateFlipType.RotateNoneFlipNone;
            }
        }

        internal static Image CreatePreview(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0 || bytes.Length >= MaximumImageBytes)
            {
                throw new InvalidDataException(UserManagementResources.Get("ImageTooLarge"));
            }

            try
            {
                using (var stream = new MemoryStream(bytes, false))
                using (var image = Image.FromStream(stream, true, true))
                {
                    if (image.RawFormat.Guid != ImageFormat.Jpeg.Guid && image.RawFormat.Guid != ImageFormat.Png.Guid)
                    {
                        throw new InvalidDataException(UserManagementResources.Get("InvalidImage"));
                    }
                    // Detach the preview from the stream so neither the source nor saved file is locked.
                    return new Bitmap(image);
                }
            }
            catch (ArgumentException ex)
            {
                throw new InvalidDataException(UserManagementResources.Get("InvalidImage"), ex);
            }
            catch (OutOfMemoryException ex)
            {
                throw new InvalidDataException(UserManagementResources.Get("InvalidImage"), ex);
            }
        }

        internal string Save(byte[] bytes)
        {
            using (CreatePreview(bytes)) { }
            Directory.CreateDirectory(DefaultDirectory);
            string relativePath = Path.Combine("UserImages", Guid.NewGuid().ToString("N") + (IsPng(bytes) ? ".png" : ".jpg"));
            string fullPath = ResolvePath(relativePath);
            try
            {
                using (var stream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    stream.Write(bytes, 0, bytes.Length);
                }
                return relativePath;
            }
            catch
            {
                TryDelete(relativePath);
                throw;
            }
        }

        internal string ResolvePath(string storedPath)
        {
            return Path.GetFullPath(Path.Combine(databaseDirectory, storedPath));
        }

        internal Image LoadPreview(string storedPath)
        {
            return CreatePreview(ReadStored(ResolvePath(storedPath)));
        }

        internal void TryDelete(string storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath))
            {
                return;
            }

            try
            {
                string fullPath = ResolvePath(storedPath);
                string extension = Path.GetExtension(fullPath);
                Guid imageId;
                // Only clean up files created by this store, never an imported source file.
                if (string.Equals(Path.GetDirectoryName(fullPath), DefaultDirectory, StringComparison.OrdinalIgnoreCase) &&
                    (string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(extension, ".png", StringComparison.OrdinalIgnoreCase)) &&
                    Guid.TryParseExact(Path.GetFileNameWithoutExtension(fullPath), "N", out imageId))
                {
                    File.Delete(fullPath);
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            catch (ArgumentException) { }
            catch (NotSupportedException) { }
        }
    }
}
