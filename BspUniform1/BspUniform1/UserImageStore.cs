using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace BspUniform1
{
    internal sealed class UserImageStore
    {
        internal const int MaximumImageBytes = 100 * 1024;
        // A larger source is refused before decoding; ReadSignature shrinks anything in between.
        internal const long MaximumSourceBytes = 50L * 1024 * 1024;
        internal const int EditMaximumSide = 2400;
        private const int ShrinkStartSide = 1600;
        private const int ShrinkMinimumSide = 64;
        private const int ExifOrientationId = 0x0112;
        private readonly string databaseDirectory;

        internal UserImageStore(string databaseFile)
        {
            databaseDirectory = Path.GetDirectoryName(Path.GetFullPath(databaseFile));
        }

        internal string DefaultDirectory => Path.Combine(databaseDirectory, "UserImages");

        internal static byte[] ReadJpeg(string fileName)
        {
            CheckJpegExtension(fileName);

            // Check the size before reading or decoding the image. Keep the validated bytes so
            // later changes to the source file cannot bypass validation when the user saves.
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
                return bytes;
            }
        }

        // The user editor's picker: an upright JPEG under the limit is taken as it is (ReadJpeg).
        // Anything else is stored as a JPEG too, because the print plugins place the signature as
        // one: a larger JPEG or any PNG is scaled down if needed and re-encoded until it fits, so a
        // photographed signature can be used. A PNG's transparency becomes white, like the report.
        internal static byte[] ReadSignature(string fileName, out long originalBytes)
        {
            bool png = CheckSignatureExtension(fileName);
            originalBytes = new FileInfo(fileName).Length;
            if (!png && originalBytes < MaximumImageBytes)
            {
                byte[] bytes = ReadJpeg(fileName);
                using (var stream = new MemoryStream(bytes, false))
                using (var image = Image.FromStream(stream, true, true))
                {
                    return ExifOrientation(image) == RotateFlipType.RotateNoneFlipNone ? bytes : ShrinkJpeg(image);
                }
            }
            return WithSourceImage(fileName, png, originalBytes, ShrinkJpeg);
        }

        // The chosen file as the signature editor works on it.
        internal static Bitmap LoadEditable(string fileName)
        {
            bool png = CheckSignatureExtension(fileName);
            return WithSourceImage(fileName, png, new FileInfo(fileName).Length, CreateEditable);
        }

        // Opaque on white and upright. Only a very large photograph is scaled, and well above what
        // the stored signature keeps, so that cropping a small part of it still leaves enough.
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

        private static T WithSourceImage<T>(string fileName, bool png, long length, Func<Image, T> use)
        {
            if (length == 0)
            {
                throw new InvalidDataException(UserManagementResources.Get("ImageTooLarge"));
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
                    if (image.RawFormat.Guid != (png ? ImageFormat.Png : ImageFormat.Jpeg).Guid)
                    {
                        throw new InvalidDataException(UserManagementResources.Get("SignatureFormatOnly"));
                    }
                    return use(image);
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

        // Longest side first capped at ShrinkStartSide, then reduced by a quarter while no quality
        // step brings the file under the limit. A small image gets at least the first attempt.
        internal static byte[] ShrinkJpeg(Image image)
        {
            RotateFlipType orientation = ExifOrientation(image);
            bool swapped = orientation == RotateFlipType.Rotate90FlipNone || orientation == RotateFlipType.Rotate270FlipNone ||
                orientation == RotateFlipType.Rotate90FlipX || orientation == RotateFlipType.Rotate270FlipX;
            ImageCodecInfo encoder = Array.Find(ImageCodecInfo.GetImageEncoders(), codec => codec.FormatID == ImageFormat.Jpeg.Guid);
            double side = Math.Min(Math.Max(image.Width, image.Height), ShrinkStartSide);
            do
            {
                double scale = side / Math.Max(image.Width, image.Height);
                int width = Math.Max(1, (int)Math.Round(image.Width * scale));
                int height = Math.Max(1, (int)Math.Round(image.Height * scale));
                using (var bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb))
                {
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        graphics.Clear(Color.White);
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        graphics.DrawImage(image, 0, 0, width, height);
                    }
                    // The bitmap carries no EXIF, so apply a camera's orientation to the pixels.
                    bitmap.RotateFlip(orientation);
                    foreach (long quality in new long[] { 90, 80, 70, 60 })
                    {
                        using (var output = new MemoryStream())
                        using (var parameters = new EncoderParameters(1))
                        {
                            parameters.Param[0] = new EncoderParameter(Encoder.Quality, quality);
                            bitmap.Save(output, encoder, parameters);
                            if (output.Length < MaximumImageBytes)
                            {
                                return output.ToArray();
                            }
                        }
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

        // True for a PNG, false for a JPEG; any other extension is refused.
        private static bool CheckSignatureExtension(string fileName)
        {
            if (string.Equals(Path.GetExtension(fileName), ".png", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            string extension = Path.GetExtension(fileName);
            if (!string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(extension, ".jpeg", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(UserManagementResources.Get("SignatureFormatOnly"));
            }
            return false;
        }

        private static void CheckJpegExtension(string fileName)
        {
            string extension = Path.GetExtension(fileName);
            if (!string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(extension, ".jpeg", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(UserManagementResources.Get("JpegOnly"));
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
                    if (image.RawFormat.Guid != ImageFormat.Jpeg.Guid)
                    {
                        throw new InvalidDataException(UserManagementResources.Get("JpegOnly"));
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
            string relativePath = Path.Combine("UserImages", Guid.NewGuid().ToString("N") + ".jpg");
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
            return CreatePreview(ReadJpeg(ResolvePath(storedPath)));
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
                Guid imageId;
                // Only clean up files created by this store, never an imported source file.
                if (string.Equals(Path.GetDirectoryName(fullPath), DefaultDirectory, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(Path.GetExtension(fullPath), ".jpg", StringComparison.OrdinalIgnoreCase) &&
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
