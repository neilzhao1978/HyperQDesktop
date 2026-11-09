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
        public void LoadEditable_ReadsEverySupportedFormatOnWhite()
        {
            var formats = new[]
            {
                Tuple.Create("signature.PNG", ImageFormat.Png), Tuple.Create("signature.jpg", ImageFormat.Jpeg),
                Tuple.Create("signature.bmp", ImageFormat.Bmp), Tuple.Create("signature.gif", ImageFormat.Gif),
                Tuple.Create("signature.tif", ImageFormat.Tiff), Tuple.Create("signature.tiff", ImageFormat.Tiff)
            };
            foreach (Tuple<string, ImageFormat> format in formats)
            {
                string path = Path.Combine(directory, format.Item1);
                using (Bitmap bitmap = CreateSignature(200, 100))
                {
                    bitmap.Save(path, format.Item2);
                }
                using (Bitmap editable = UserImageStore.LoadEditable(path))
                {
                    Assert.AreEqual(200, editable.Width, format.Item1);
                    Assert.AreEqual(255, editable.GetPixel(5, 5).A, format.Item1);
                    Assert.IsTrue(editable.GetPixel(100, 50).GetBrightness() < 0.2f, format.Item1);
                }
            }
        }

        [TestMethod]
        public void LoadEditable_TurnsTransparencyWhite()
        {
            string path = Path.Combine(directory, "transparent.png");
            using (var bitmap = new Bitmap(200, 100, PixelFormat.Format32bppArgb))
            {
                bitmap.Save(path, ImageFormat.Png);
            }
            using (Bitmap editable = UserImageStore.LoadEditable(path))
            {
                Assert.AreEqual(255, editable.GetPixel(5, 5).R);
                Assert.AreEqual(255, editable.GetPixel(5, 5).A);
            }
        }

        [TestMethod]
        public void LoadEditable_GoesByContentButRefusesOtherFiles()
        {
            string renamed = Path.Combine(directory, "renamed.png");
            using (var bitmap = new Bitmap(20, 20))
            {
                bitmap.Save(renamed, ImageFormat.Jpeg);
            }
            using (Bitmap editable = UserImageStore.LoadEditable(renamed))
            {
                Assert.AreEqual(20, editable.Width);
            }

            string corrupt = Path.Combine(directory, "corrupt.png");
            File.WriteAllBytes(corrupt, new byte[] { 1, 2, 3 });
            string other = Path.Combine(directory, "other.txt");
            File.WriteAllBytes(other, new byte[] { 1, 2, 3 });
            Assert.ThrowsException<InvalidDataException>(() => UserImageStore.LoadEditable(corrupt));
            Assert.ThrowsException<InvalidDataException>(() => UserImageStore.LoadEditable(other));
        }

        [TestMethod]
        public void EncodePng_KeepsTransparencyOfATinyCut()
        {
            using (var bitmap = new Bitmap(20, 10, PixelFormat.Format32bppArgb))
            {
                byte[] bytes = UserImageStore.EncodePng(bitmap);
                Assert.IsTrue(UserImageStore.IsPng(bytes));
                using (var preview = (Bitmap)UserImageStore.CreatePreview(bytes))
                {
                    Assert.AreEqual(20, preview.Width);
                    Assert.AreEqual(0, preview.GetPixel(10, 5).A);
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
        public void Cutout_ClearsShadowedPaperAndKeepsInk()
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
                    foreach (int x in new[] { 10, 300, 590 })
                    {
                        Assert.AreEqual(0, session.Cutout.GetPixel(x, 20).A, "paper at x=" + x);
                    }
                    foreach (int x in new[] { 100, 300, 500 })
                    {
                        Color ink = session.Cutout.GetPixel(x, 100);
                        Assert.AreEqual(255, ink.A, "ink at x=" + x);
                        Assert.IsTrue(ink.R < 80 && ink.B > ink.R, "ink at x=" + x + ": " + ink);
                    }
                    session.SetStrength(60);
                    Assert.IsTrue(session.Edited);
                    session.SetStrength(SignatureEditSession.DefaultStrength);
                    Assert.IsFalse(session.Edited);
                }
            }
        }

        [TestMethod]
        public void Cutout_KeepsAThickStroke()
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
                    Assert.AreEqual(255, session.Cutout.GetPixel(200, 200).A);
                    Assert.IsTrue(session.Cutout.GetPixel(200, 200).R < 40);
                    Assert.AreEqual(0, session.Cutout.GetPixel(20, 20).A);
                }
            }
        }

        [TestMethod]
        public void Frame_StartsAroundTheSignatureAndCanBeReset()
        {
            using (Bitmap bitmap = CreateSignature(300, 200))
            using (var session = new SignatureEditSession(bitmap))
            {
                // The stroke is 100 x 20 at (100, 90); the margin is at least 4 pixels.
                Assert.AreEqual(new Rectangle(96, 86, 108, 28), session.Frame);
                Assert.IsFalse(session.Edited);

                session.SetFrame(new Rectangle(50, 40, 200, 120));
                Assert.IsTrue(session.Edited);
                using (Bitmap result = session.CreateResult())
                {
                    Assert.AreEqual(new Size(200, 120), result.Size);
                    Assert.AreEqual(0, result.GetPixel(2, 2).A);
                    Assert.AreEqual(255, result.GetPixel(100, 60).A);
                }

                session.Reset();
                Assert.AreEqual(new Rectangle(96, 86, 108, 28), session.Frame);
                Assert.IsFalse(session.Edited);
            }
        }

        [TestMethod]
        public void Frame_IsClampedAndIgnoresASlip()
        {
            using (Bitmap bitmap = CreateSignature(100, 100))
            using (var session = new SignatureEditSession(bitmap))
            {
                session.SetFrame(new Rectangle(60, 60, 500, 500));
                Assert.AreEqual(new Rectangle(60, 60, 40, 40), session.Frame);
                session.SetFrame(new Rectangle(10, 10, 3, 3));
                Assert.AreEqual(new Rectangle(60, 60, 40, 40), session.Frame);
                session.SetFrame(new Rectangle(500, 500, 10, 10));
                Assert.AreEqual(new Rectangle(60, 60, 40, 40), session.Frame);
            }
        }

        [TestMethod]
        public void Frame_OfABlankPictureIsTheWholePicture()
        {
            using (var bitmap = new Bitmap(50, 40, PixelFormat.Format32bppArgb))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);
                }
                using (var session = new SignatureEditSession(bitmap))
                {
                    Assert.AreEqual(new Rectangle(0, 0, 50, 40), session.Frame);
                }
            }
        }

        [TestMethod]
        public void Erase_ClearsTheStrokeAndIsOneUndoStep()
        {
            using (Bitmap bitmap = CreateSignature(300, 200))
            using (var session = new SignatureEditSession(bitmap))
            {
                session.BeginErase();
                session.EraseLine(new Point(110, 100), new Point(130, 100), 30);
                session.EraseLine(new Point(130, 100), new Point(130, 100), 30);
                Assert.AreEqual(0, session.Cutout.GetPixel(120, 100).A);
                Assert.AreEqual(255, session.Photo.GetPixel(120, 100).R);
                Assert.AreEqual(255, session.Cutout.GetPixel(180, 100).A);

                // It survives a new cut-out, and the erased part does not count as paper.
                session.SetStrength(30);
                Assert.AreEqual(0, session.Cutout.GetPixel(120, 100).A);
                session.SetStrength(SignatureEditSession.DefaultStrength);

                session.Undo();
                Assert.AreEqual(255, session.Cutout.GetPixel(120, 100).A);
                Assert.AreEqual(0, session.Photo.GetPixel(120, 100).R);
                Assert.IsFalse(session.CanUndo);
            }
        }

        [TestMethod]
        public void Erase_OnGreyPaperDoesNotTurnThePaperIntoInk()
        {
            using (var bitmap = new Bitmap(300, 200, PixelFormat.Format32bppArgb))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.FromArgb(180, 180, 180));
                    graphics.FillRectangle(Brushes.Black, 100, 90, 100, 20);
                }
                using (var session = new SignatureEditSession(bitmap))
                {
                    session.BeginErase();
                    session.EraseLine(new Point(50, 50), new Point(50, 50), 60);
                    session.SetStrength(30);
                    Assert.AreEqual(0, session.Cutout.GetPixel(90, 50).A);
                }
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
                Assert.IsTrue(session.Edited, "the oldest strokes can no longer be undone");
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
