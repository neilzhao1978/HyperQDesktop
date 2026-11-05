using BspUniform1;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace BspUniform1Tests
{
    [TestClass]
    public class SignatureEditingTests
    {
        private string directory;

        [TestInitialize]
        public void Initialize()
        {
            directory = Path.Combine(Path.GetTempPath(), "BspSignatureTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
        }

        [TestCleanup]
        public void Cleanup()
        {
            Directory.Delete(directory, true);
        }

        [TestMethod]
        public void ReadSignature_ConvertsTransparentPngToJpegOnWhite()
        {
            string path = Path.Combine(directory, "signature.PNG");
            using (var bitmap = new Bitmap(200, 100, PixelFormat.Format32bppArgb))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.FillRectangle(Brushes.Black, 80, 40, 40, 20);
                }
                bitmap.Save(path, ImageFormat.Png);
            }

            long original;
            byte[] bytes = UserImageStore.ReadSignature(path, out original);

            using (var preview = (Bitmap)UserImageStore.CreatePreview(bytes))
            {
                Assert.AreEqual(200, preview.Width);
                Assert.IsTrue(preview.GetPixel(5, 5).GetBrightness() > 0.95f, "transparency becomes white");
                Assert.IsTrue(preview.GetPixel(100, 50).GetBrightness() < 0.1f, "ink stays");
            }
            using (Bitmap editable = UserImageStore.LoadEditable(path))
            {
                Assert.AreEqual(255, editable.GetPixel(5, 5).R);
                Assert.AreEqual(255, editable.GetPixel(5, 5).A);
            }
        }

        [TestMethod]
        public void ReadSignature_RefusesOtherContentAndExtensions()
        {
            string renamed = Path.Combine(directory, "renamed.png");
            using (var bitmap = new Bitmap(20, 20))
            {
                bitmap.Save(renamed, ImageFormat.Jpeg);
            }
            string corrupt = Path.Combine(directory, "corrupt.png");
            File.WriteAllBytes(corrupt, new byte[] { 1, 2, 3 });
            string other = Path.Combine(directory, "other.bmp");
            File.WriteAllBytes(other, new byte[] { 1, 2, 3 });

            long original;
            Assert.ThrowsException<InvalidDataException>(() => UserImageStore.ReadSignature(renamed, out original));
            Assert.ThrowsException<InvalidDataException>(() => UserImageStore.ReadSignature(corrupt, out original));
            Assert.ThrowsException<InvalidDataException>(() => UserImageStore.ReadSignature(other, out original));
        }

        [TestMethod]
        public void ShrinkJpeg_AcceptsATinyCrop()
        {
            using (var bitmap = new Bitmap(20, 10))
            {
                using (Image preview = UserImageStore.CreatePreview(UserImageStore.ShrinkJpeg(bitmap)))
                {
                    Assert.AreEqual(20, preview.Width);
                }
            }
        }

        [TestMethod]
        public void CreateEditable_LimitsAVeryLargeImage()
        {
            using (var bitmap = new Bitmap(4800, 1200))
            using (Bitmap editable = UserImageStore.CreateEditable(bitmap))
            {
                Assert.AreEqual(UserImageStore.EditMaximumSide, editable.Width);
                Assert.AreEqual(UserImageStore.EditMaximumSide / 4, editable.Height);
            }
        }

        [TestMethod]
        public void BackgroundRemoval_WhitensShadowedPaperAndKeepsInk()
        {
            // Paper from bright on the left to a heavy shadow on the right, with a blue stroke:
            // no single brightness threshold separates these.
            using (var bitmap = new Bitmap(600, 200, PixelFormat.Format32bppArgb))
            {
                for (int x = 0; x < 600; x++)
                {
                    int level = 245 - x * 110 / 600;
                    for (int y = 0; y < 200; y++)
                    {
                        bool stroke = y >= 95 && y < 105 && x >= 50 && x < 550;
                        bitmap.SetPixel(x, y, stroke ? Color.FromArgb(20, 30, level / 2) : Color.FromArgb(level, level, level));
                    }
                }

                using (var session = new SignatureEditSession(bitmap))
                {
                    Assert.IsFalse(session.Edited);
                    session.SetBackgroundRemoval(25);
                    Assert.IsTrue(session.Edited);
                    foreach (int x in new[] { 10, 300, 590 })
                    {
                        Assert.AreEqual(255, session.Display.GetPixel(x, 20).R, "paper at x=" + x);
                    }
                    foreach (int x in new[] { 100, 300, 500 })
                    {
                        Color ink = session.Display.GetPixel(x, 100);
                        Assert.IsTrue(ink.R < 80 && ink.B > ink.R, "ink at x=" + x + ": " + ink);
                    }
                    session.SetBackgroundRemoval(0);
                    Assert.IsFalse(session.Edited);
                    Assert.AreEqual(bitmap.GetPixel(590, 20).ToArgb(), session.Display.GetPixel(590, 20).ToArgb());
                }
            }
        }

        [TestMethod]
        public void BackgroundRemoval_KeepsAThickStroke()
        {
            using (var bitmap = new Bitmap(400, 400, PixelFormat.Format32bppArgb))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.FromArgb(220, 220, 220));
                    graphics.FillRectangle(Brushes.Black, 150, 150, 100, 100);
                }
                using (var session = new SignatureEditSession(bitmap))
                {
                    session.SetBackgroundRemoval(25);
                    Assert.IsTrue(session.Display.GetPixel(200, 200).R < 40);
                    Assert.AreEqual(255, session.Display.GetPixel(20, 20).R);
                }
            }
        }

        [TestMethod]
        public void CropAndAutoCrop_ChangeTheSizeAndCanBeUndone()
        {
            using (Bitmap bitmap = CreateSignature(300, 200))
            using (var session = new SignatureEditSession(bitmap))
            {
                Assert.IsFalse(session.CanUndo);
                session.Crop(new Rectangle(50, 40, 200, 120));
                Assert.AreEqual(new Size(200, 120), session.Display.Size);
                Assert.IsTrue(session.Edited);

                session.Undo();
                Assert.AreEqual(new Size(300, 200), session.Display.Size);
                Assert.IsFalse(session.Edited);

                Assert.IsTrue(session.AutoCrop());
                // The stroke is 100 x 20 at (100, 90); the margin is at least 4 pixels.
                Assert.AreEqual(new Size(108, 28), session.Display.Size);
                Assert.IsFalse(session.AutoCrop(), "nothing left to cut");

                session.Reset();
                Assert.AreEqual(new Size(300, 200), session.Display.Size);
                Assert.IsFalse(session.CanUndo);
            }
        }

        [TestMethod]
        public void Crop_IsClampedToTheImage()
        {
            using (Bitmap bitmap = CreateSignature(100, 100))
            using (var session = new SignatureEditSession(bitmap))
            {
                session.Crop(new Rectangle(60, 60, 500, 500));
                Assert.AreEqual(new Size(40, 40), session.Display.Size);
                session.Crop(new Rectangle(500, 500, 10, 10));
                Assert.AreEqual(new Size(40, 40), session.Display.Size);
            }
        }

        [TestMethod]
        public void Erase_WhitensTheStrokeAndIsOneUndoStep()
        {
            using (Bitmap bitmap = CreateSignature(300, 200))
            using (var session = new SignatureEditSession(bitmap))
            {
                session.BeginErase();
                session.EraseLine(new Point(110, 100), new Point(130, 100), 30);
                session.EraseLine(new Point(130, 100), new Point(130, 100), 30);
                Assert.AreEqual(255, session.Display.GetPixel(120, 100).R);
                Assert.AreEqual(0, session.Display.GetPixel(180, 100).R);
                using (Bitmap result = session.CreateResult())
                {
                    Assert.AreEqual(255, result.GetPixel(120, 100).R);
                }

                session.Undo();
                Assert.AreEqual(0, session.Display.GetPixel(120, 100).R);
                Assert.IsFalse(session.CanUndo);
            }
        }

        [TestMethod]
        public void Undo_KeepsOnlyTheLastSteps()
        {
            using (Bitmap bitmap = CreateSignature(100, 100))
            using (var session = new SignatureEditSession(bitmap))
            {
                for (int i = 0; i < 8; i++)
                {
                    session.BeginErase();
                }
                int steps = 0;
                while (session.CanUndo)
                {
                    session.Undo();
                    steps++;
                }
                Assert.AreEqual(5, steps);
            }
        }

        [TestMethod]
        public void ZoomRectangle_CentresTheImage()
        {
            Assert.AreEqual(new Rectangle(0, 50, 400, 100), SignatureEditSession.ZoomRectangle(new Size(800, 200), new Size(400, 200)));
            Assert.AreEqual(new Rectangle(150, 0, 100, 200), SignatureEditSession.ZoomRectangle(new Size(50, 100), new Size(400, 200)));
        }

        // White with one black stroke of 100 x 20 in the middle.
        private static Bitmap CreateSignature(int width, int height)
        {
            var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                graphics.FillRectangle(Brushes.Black, width / 2 - 50, height / 2 - 10, 100, 20);
            }
            return bitmap;
        }
    }
}
