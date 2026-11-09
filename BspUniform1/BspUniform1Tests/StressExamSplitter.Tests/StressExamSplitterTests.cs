using Microsoft.VisualStudio.TestTools.UnitTesting;
using StressExamSplitter;
using System;
using System.Globalization;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace StressExamSplitter.Tests
{
    [TestClass]
    public class StressExamSplitterTests
    {
        private string directory;
        private string input;
        private static readonly XNamespace Ns = "urn:hl7-org:v3";

        [TestInitialize]
        public void Initialize()
        {
            directory = Path.Combine(Path.GetTempPath(), "StressSplitterTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            input = Path.Combine(directory, "exam.session.xml");
            CreateExam().Save(input);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        [TestMethod]
        public void Load_ReadsExerciseOffsetsAndSamplingInterval()
        {
            StressExam exam = StressExam.Load(input);
            Assert.AreEqual(12, exam.SampleCount);
            Assert.AreEqual(2, exam.ChannelCount);
            Assert.AreEqual(2m, exam.SamplesPerSecond);
            Assert.AreEqual(6m, exam.DurationSeconds);
            Assert.AreEqual(3, exam.ExerciseStartSample);
            Assert.AreEqual(8, exam.ExerciseEndSample);
            Assert.IsTrue(exam.HasExerciseRange);
            Assert.IsFalse(exam.AssumedSampleRate);
        }

        [TestMethod]
        public void Split_DefaultBoundariesPreserveEverySampleInOrderOnEveryLead()
        {
            byte[] source = File.ReadAllBytes(input);
            StressExam exam = StressExam.Load(input);
            string[] paths = exam.Split(exam.ExerciseStartSample, exam.ExerciseEndSample);
            Assert.AreEqual("exam.session_rest.xml", Path.GetFileName(paths[0]));
            Assert.AreEqual("exam.session_exe.xml", Path.GetFileName(paths[1]));
            Assert.AreEqual("exam.session_rec.xml", Path.GetFileName(paths[2]));
            foreach (string path in paths) Assert.AreEqual(directory, Path.GetDirectoryName(path));
            for (int channel = 0; channel < 2; channel++)
            {
                CollectionAssert.AreEqual(Enumerable.Range(channel * 100, 12).ToArray(), paths.SelectMany(path => Samples(path, channel)).ToArray());
                Assert.AreEqual(3, Samples(paths[0], channel).Length);
                Assert.AreEqual(5, Samples(paths[1], channel).Length);
                Assert.AreEqual(4, Samples(paths[2], channel).Length);
            }
            CollectionAssert.AreEqual(source, File.ReadAllBytes(input));
            Assert.AreEqual(0, Directory.GetFiles(directory, "*.tmp").Length);
        }

        [TestMethod]
        public void Split_CustomBoundariesExportEntireExercisePhase()
        {
            string[] paths = StressExam.Load(input).Split(4, 7);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, Samples(paths[0], 0));
            CollectionAssert.AreEqual(new[] { 4, 5, 6 }, Samples(paths[1], 0));
            CollectionAssert.AreEqual(new[] { 7, 8, 9, 10, 11 }, Samples(paths[2], 0));
        }

        [TestMethod]
        public void Split_UpdatesRecordingTimesAndExerciseOffsetsWithoutChangingOtherMetadata()
        {
            string[] paths = StressExam.Load(input).Split(3, 8);
            var exercise = XDocument.Load(paths[1]);
            var recovery = XDocument.Load(paths[2]);
            Assert.AreEqual("20261028120001.5+0800", (string)exercise.Root.Element(Ns + "effectiveTime").Element(Ns + "low").Attribute("value"));
            Assert.AreEqual("20261028120004+0800", (string)exercise.Root.Element(Ns + "effectiveTime").Element(Ns + "high").Attribute("value"));
            Assert.AreEqual("0 0", (string)exercise.Root.Element(Ns + "effectiveTime").Element(Ns + "width").Attribute("value"));
            Assert.AreEqual("0 0", (string)recovery.Root.Element(Ns + "effectiveTime").Element(Ns + "width").Attribute("value"));
            Assert.AreEqual("synthetic-metadata", (string)exercise.Root.Element(Ns + "id").Attribute("extension"));
            Assert.AreEqual(2.5m, StressExam.Load(paths[1]).DurationSeconds);
        }

        [TestMethod]
        public void Split_MarksEveryPartAsRestWhereverTheRangeIsRepeated()
        {
            var xml = XDocument.Load(input);
            xml.Root.Element(Ns + "effectiveTime").Add(new XElement("exerciseTime", new XAttribute("value", "1 4")));
            xml.Root.Add(new XElement(Ns + "effectiveTime", new XElement("exerciseTime", new XAttribute("value", "1 4"))));
            xml.Save(input);

            foreach (string path in StressExam.Load(input).Split(3, 8))
            {
                var part = XDocument.Load(path);
                var ranges = part.Descendants().Where(element => element.Name.LocalName == "exerciseTime").ToList();
                Assert.AreEqual(2, ranges.Count);
                foreach (XElement range in ranges)
                {
                    Assert.AreEqual("0 0", (string)range.Attribute("value"));
                }
            }
        }

        [TestMethod]
        public void Split_CanRunAgainFromSameLoadedSource()
        {
            StressExam exam = StressExam.Load(input);
            exam.Split(3, 8);
            string[] paths = exam.Split(4, 7, true);
            CollectionAssert.AreEqual(new[] { 4, 5, 6 }, Samples(paths[1], 0));
            Assert.AreEqual("20261028120002+0800", (string)XDocument.Load(paths[1]).Root.Element(Ns + "effectiveTime").Element(Ns + "low").Attribute("value"));
        }

        [TestMethod]
        public void Load_MissingOrInvalidExerciseRangeUsesEditableThirds()
        {
            foreach (string range in new[] { "", "8 2", "-1 4", "1 99", "0 6" })
            {
                CreateExam(range: range).Save(input);
                StressExam exam = StressExam.Load(input);
                Assert.IsFalse(exam.HasExerciseRange);
                Assert.AreEqual(4, exam.ExerciseStartSample);
                Assert.AreEqual(8, exam.ExerciseEndSample);
            }
        }

        [TestMethod]
        public void Load_MissingSampleIntervalUsesLegacy1000Hertz()
        {
            XDocument xml = CreateExam(range: "0.003 0.008");
            xml.Descendants(Ns + "increment").Remove();
            xml.Save(input);
            StressExam exam = StressExam.Load(input);
            Assert.IsTrue(exam.AssumedSampleRate);
            Assert.AreEqual(1000m, exam.SamplesPerSecond);
            Assert.AreEqual(3, exam.ExerciseStartSample);
            Assert.AreEqual(8, exam.ExerciseEndSample);
        }

        [TestMethod]
        public void Load_AcceptsMillisecondSamplingAndRangeUnits()
        {
            XDocument xml = CreateExam(range: "1500 4000");
            xml.Descendants(Ns + "increment").Single().SetAttributeValue("value", "500");
            xml.Descendants(Ns + "increment").Single().SetAttributeValue("unit", "ms");
            xml.Root.Element(Ns + "effectiveTime").Element(Ns + "width").SetAttributeValue("unit", "ms");
            xml.Save(input);
            StressExam exam = StressExam.Load(input);
            Assert.AreEqual(0.5m, exam.SampleIntervalSeconds);
            Assert.AreEqual(3, exam.ExerciseStartSample);
            Assert.AreEqual(8, exam.ExerciseEndSample);
        }

        [TestMethod]
        public void Load_AcceptsAlternateNamespacePrefixAndWhitespace()
        {
            XDocument xml = CreateExam();
            xml.Root.Add(new XAttribute(XNamespace.Xmlns + "ecg", Ns));
            xml.Descendants(Ns + "digits").First().Value = " \n0\t1  2\r\n3 4 5 6\t7 8 9 10 11 \n";
            xml.Root.Element(Ns + "effectiveTime").Add(new XComment("trailing metadata comment"));
            xml.Save(input);
            StressExam exam = StressExam.Load(input);
            Assert.AreEqual(3, exam.ExerciseStartSample);
            string[] paths = exam.Split(3, 8);
            CollectionAssert.AreEqual(new[] { 3, 4, 5, 6, 7 }, Samples(paths[1], 0));
        }

        [TestMethod]
        public void Load_AcceptsUnqualifiedAnnotatedEcg()
        {
            XDocument xml = CreateExam();
            foreach (XElement element in xml.Descendants()) element.Name = element.Name.LocalName;
            xml.Save(input);
            Assert.AreEqual(12, StressExam.Load(input).SampleCount);
        }

        [TestMethod]
        public void Load_RejectsUnequalLeadLengthsInvalidSamplesAndInvalidIntervals()
        {
            XDocument xml = CreateExam();
            xml.Descendants(Ns + "digits").Last().Value = "1 2 3";
            xml.Save(input);
            Assert.ThrowsException<InvalidDataException>(() => StressExam.Load(input));
            xml = CreateExam();
            xml.Descendants(Ns + "digits").Last().Value = "1 invalid 3";
            xml.Save(input);
            Assert.ThrowsException<InvalidDataException>(() => StressExam.Load(input));
            foreach (string value in new[] { "0", "-1", "NaN" })
            {
                xml = CreateExam();
                xml.Descendants(Ns + "increment").Single().SetAttributeValue("value", value);
                xml.Save(input);
                Assert.ThrowsException<InvalidDataException>(() => StressExam.Load(input));
            }
        }

        [TestMethod]
        public void Load_RejectsNonEcgAndExternalEntityXml()
        {
            File.WriteAllText(input, "<other />");
            Assert.ThrowsException<InvalidDataException>(() => StressExam.Load(input));
            File.WriteAllText(input, "<!DOCTYPE AnnotatedECG [<!ENTITY test SYSTEM 'file:///missing'>]><AnnotatedECG>&test;</AnnotatedECG>");
            Assert.ThrowsException<System.Xml.XmlException>(() => StressExam.Load(input));
        }

        [TestMethod]
        public void Split_InvalidBoundariesCreateNoOutputFiles()
        {
            StressExam exam = StressExam.Load(input);
            foreach (int[] range in new[] { new[] { 0, 8 }, new[] { 3, 3 }, new[] { 8, 3 }, new[] { 3, 12 } })
                Assert.ThrowsException<ArgumentOutOfRangeException>(() => exam.Split(range[0], range[1]));
            Assert.AreEqual(1, Directory.GetFiles(directory).Length);
        }

        [TestMethod]
        public void Split_ExistingFilesRequireExplicitOverwrite()
        {
            StressExam exam = StressExam.Load(input);
            string[] paths = exam.GetOutputPaths();
            foreach (string path in paths) File.WriteAllText(path, "original output");
            Assert.ThrowsException<IOException>(() => exam.Split(3, 8));
            foreach (string path in paths) Assert.AreEqual("original output", File.ReadAllText(path));
            exam.Split(3, 8, true);
            Assert.AreEqual(5, Samples(paths[1], 0).Length);
            Assert.AreEqual(0, Directory.GetFiles(directory, "*.bak").Length);
        }

        [TestMethod]
        public void Split_LockedOutputRollsBackAlreadyReplacedFiles()
        {
            StressExam exam = StressExam.Load(input);
            string[] paths = exam.GetOutputPaths();
            foreach (string path in paths) File.WriteAllText(path, "original output");
            using (var locked = new FileStream(paths[1], FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                Assert.ThrowsException<IOException>(() => exam.Split(3, 8, true));
            foreach (string path in paths) Assert.AreEqual("original output", File.ReadAllText(path));
            Assert.AreEqual(4, Directory.GetFiles(directory).Length);
        }

        [TestMethod]
        public void Split_CancelledExportLeavesSourceUnchangedAndNoPartialOutputs()
        {
            byte[] original = File.ReadAllBytes(input);
            StressExam exam = StressExam.Load(input);
            using (var cancellation = new CancellationTokenSource())
            {
                cancellation.Cancel();
                Assert.ThrowsException<OperationCanceledException>(() => exam.Split(3, 8, false, null, cancellation.Token));
            }
            CollectionAssert.AreEqual(original, File.ReadAllBytes(input));
            Assert.AreEqual(1, Directory.GetFiles(directory).Length);
        }

        [TestMethod]
        public void Split_CancelAfterFirstPhaseRestoresLoadedRecording()
        {
            StressExam exam = StressExam.Load(input);
            using (var cancellation = new CancellationTokenSource())
            {
                var updates = new InlineProgress(value => cancellation.Cancel());
                Assert.ThrowsException<OperationCanceledException>(() => exam.Split(3, 8, false, updates, cancellation.Token));
            }
            Assert.AreEqual(1, Directory.GetFiles(directory).Length);
            string[] paths = exam.Split(3, 8);
            CollectionAssert.AreEqual(new[] { 3, 4, 5, 6, 7 }, Samples(paths[1], 0));
            Assert.AreEqual("20261028120001.5+0800", (string)XDocument.Load(paths[1]).Root.Element(Ns + "effectiveTime").Element(Ns + "low").Attribute("value"));
        }

        private sealed class InlineProgress : IProgress<int>
        {
            private readonly Action<int> callback;
            internal InlineProgress(Action<int> callback) { this.callback = callback; }
            public void Report(int value) { callback(value); }
        }

        [TestMethod]
        public void DualMarkerSlider_ClampsMarkersAndPreventsCrossing()
        {
            using (var slider = new DualMarkerSlider())
            {
                slider.SetRange(12, 3, 8);
                slider.MoveLower(10);
                Assert.AreEqual(7, slider.LowerValue);
                slider.MoveUpper(1);
                Assert.AreEqual(8, slider.UpperValue);
                slider.MoveLower(-1);
                slider.MoveUpper(99);
                Assert.AreEqual(1, slider.LowerValue);
                Assert.AreEqual(11, slider.UpperValue);
            }
        }

        [TestMethod]
        public void Load_RejectsSequencesWithDifferentSampleClocks()
        {
            XDocument xml = CreateExam();
            var second = new XElement(xml.Root.Element(Ns + "component"));
            xml.Root.Add(second);
            second.Descendants(Ns + "increment").Single().SetAttributeValue("value", "0.25");
            xml.Save(input);
            Assert.ThrowsException<InvalidDataException>(() => StressExam.Load(input));
            second.Descendants(Ns + "increment").Single().SetAttributeValue("value", "0.5");
            second.Descendants(Ns + "effectiveTime").Single().Element(Ns + "low").SetAttributeValue("value", "20261028120001+0800");
            xml.Save(input);
            Assert.ThrowsException<InvalidDataException>(() => StressExam.Load(input));
        }

        [TestMethod]
        public void Split_AbsoluteTimeAxisMovesToSegmentStart()
        {
            XDocument xml = CreateExam();
            var sequence = xml.Descendants(Ns + "sequence").First();
            sequence.Element(Ns + "code").SetAttributeValue("code", "TIME_ABSOLUTE");
            sequence.Descendants(Ns + "head").Single().SetAttributeValue("value", "20261028120000+0800");
            xml.Save(input);
            string[] paths = StressExam.Load(input).Split(3, 8);
            Assert.AreEqual("20261028120001.5+0800", (string)XDocument.Load(paths[1]).Descendants(Ns + "head").Single().Attribute("value"));
        }

        [TestMethod]
        public void SplitterForm_LoadAdjustResetReloadAndExportUseSelectedMarkers()
        {
            RunSta(() =>
            {
                using (var form = new SplitterForm())
                {
                    form.ShowInTaskbar = false;
                    form.StartPosition = FormStartPosition.Manual;
                    form.Location = new Point(-3000, -3000);
                    form.Show();
                    var export = (Button)form.Controls.Find("exportButton", true)[0];
                    Assert.IsFalse(export.Enabled);
                    Task load = form.LoadExamAsync(input);
                    PumpUntil(() => load.IsCompleted);
                    load.GetAwaiter().GetResult();
                    var slider = (DualMarkerSlider)form.Controls.Find("timeline", true)[0];
                    var start = (NumericUpDown)form.Controls.Find("startSeconds", true)[0];
                    var end = (NumericUpDown)form.Controls.Find("endSeconds", true)[0];
                    Assert.AreEqual(3, slider.LowerValue);
                    Assert.AreEqual(8, slider.UpperValue);
                    start.Value = 2;
                    end.Value = 3.5m;
                    Assert.AreEqual(4, slider.LowerValue);
                    Assert.AreEqual(7, slider.UpperValue);
                    ((Button)form.Controls.Find("resetButton", true)[0]).PerformClick();
                    Assert.AreEqual(3, slider.LowerValue);
                    Assert.AreEqual(8, slider.UpperValue);
                    load = form.LoadExamAsync(input);
                    // Repainting during a second load must not use the cleared exam instance.
                    form.Refresh();
                    PumpUntil(() => load.IsCompleted);
                    load.GetAwaiter().GetResult();
                    start.Value = 2;
                    end.Value = 3.5m;
                    export.PerformClick();
                    PumpUntil(() => export.Enabled);
                    CollectionAssert.AreEqual(new[] { 4, 5, 6 }, Samples(StressExam.Load(input).GetOutputPaths()[1], 0));
                    form.Close();
                }
            });
        }

        private static void PumpUntil(Func<bool> complete)
        {
            var timeout = System.Diagnostics.Stopwatch.StartNew();
            while (!complete())
            {
                if (timeout.Elapsed > TimeSpan.FromSeconds(10)) Assert.Fail("UI operation timed out.");
                Application.DoEvents();
                Thread.Sleep(1);
            }
        }

        private static void RunSta(Action action)
        {
            Exception error = null;
            var thread = new Thread(() =>
            {
                try { action(); }
                catch (Exception ex) { error = ex; }
            }) { IsBackground = true };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            if (!thread.Join(TimeSpan.FromSeconds(30))) Assert.Fail("UI verification timed out.");
            if (error != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
        }

        internal static XDocument CreateExam(string range = "1.5 4")
        {
            var time = new XElement(Ns + "effectiveTime",
                new XElement(Ns + "low", new XAttribute("value", "20261028120000+0800")),
                new XElement(Ns + "high", new XAttribute("value", "20261028120006+0800")));
            if (range.Length > 0) time.Add(new XElement(Ns + "width", new XAttribute("value", range), new XAttribute("unit", "s")));
            var set = new XElement(Ns + "sequenceSet",
                new XElement(Ns + "component", new XElement(Ns + "sequence",
                    new XElement(Ns + "code", new XAttribute("code", "TIME_RELATIVE")),
                    new XElement(Ns + "value",
                        new XElement(Ns + "head", new XAttribute("value", "0"), new XAttribute("unit", "s")),
                        new XElement(Ns + "increment", new XAttribute("value", "0.5"), new XAttribute("unit", "s"))))));
            for (int i = 0; i < 2; i++)
                set.Add(new XElement(Ns + "component", new XElement(Ns + "sequence",
                    new XElement(Ns + "code", new XAttribute("code", i == 0 ? "MDC_ECG_LEAD_I" : "MDC_ECG_LEAD_II")),
                    new XElement(Ns + "value",
                        new XElement(Ns + "origin", new XAttribute("value", "0"), new XAttribute("unit", "uV")),
                        new XElement(Ns + "scale", new XAttribute("value", "1"), new XAttribute("unit", "uV")),
                        new XElement(Ns + "digits", string.Join(" ", Enumerable.Range(i * 100, 12).Select(value => value.ToString(CultureInfo.InvariantCulture))))))));
            return new XDocument(new XElement(Ns + "AnnotatedECG",
                new XElement(Ns + "id", new XAttribute("extension", "synthetic-metadata")), time,
                new XElement(Ns + "component", new XElement(Ns + "series", new XElement(time), new XElement(Ns + "component", set)))));
        }

        private static int[] Samples(string path, int channel)
        {
            return XDocument.Load(path).Descendants(Ns + "digits").ElementAt(channel).Value
                .Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        }
    }
}
