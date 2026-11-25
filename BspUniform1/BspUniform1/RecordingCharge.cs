using System;

namespace BspUniform1
{
    /// <summary>
    /// The launcher's analysis point for a recording, spent once: analysing the same recording
    /// again (重分析, a deleted _bsp) costs nothing. Which recordings were charged is kept in the
    /// signed, machine-bound ledger of License.dll (AnalyzedRecordings, ledger "Launcher"); a
    /// recording is known by a hash of its whole content, so another recording, or a forged or
    /// copied _bsp, is charged as usual. The analyzers keep their own ledgers for their tests.
    /// </summary>
    internal static class RecordingCharge
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(RecordingCharge));

        internal static void ChargeOnce(string recordingFile)
        {
            string recording = global::License.AnalyzedRecordings.Fingerprint(recordingFile, null);
            if (global::License.AnalyzedRecordings.IsCharged(global::License.AnalyzedRecordings.LauncherLedger, recording))
            {
                _log.Info("No license point used for " + recordingFile + ": this recording was already charged");
                return;
            }
            string result = License.Instance.UseLicense();
            if (result == "success")
            {
                global::License.AnalyzedRecordings.RecordCharge(global::License.AnalyzedRecordings.LauncherLedger, recording);
                _log.Info("License point used for " + recordingFile);
            }
        }
    }
}
