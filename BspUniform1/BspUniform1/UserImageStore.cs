using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace BspUniform1
{
    internal sealed class UserImageStore
    {
        internal const int MaximumImageBytes = 100 * 1024;
        private readonly string databaseDirectory;

        internal UserImageStore(string databaseFile)
        {
            databaseDirectory = Path.GetDirectoryName(Path.GetFullPath(databaseFile));
        }

        internal string DefaultDirectory => Path.Combine(databaseDirectory, "UserImages");

        internal static byte[] ReadJpeg(string fileName)
        {
            string extension = Path.GetExtension(fileName);
            if (!string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(extension, ".jpeg", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(UserManagementResources.Get("JpegOnly"));
            }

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
