using System.Resources;

namespace StressExamSplitter
{
    internal static class UiText
    {
        private static readonly ResourceManager Resources = new ResourceManager(
            "StressExamSplitter.UiText", typeof(UiText).Assembly);

        internal static string Get(string key) => Resources.GetString(key);
        internal static string Format(string key, params object[] values) => string.Format(Get(key), values);
    }
}
