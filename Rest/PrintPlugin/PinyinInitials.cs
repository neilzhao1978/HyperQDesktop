using System.Globalization;
using System.Text;

namespace PrintPlugin
{
    /// <summary>
    /// The pinyin initials of a Chinese name, e.g. 阿司匹林 → ASPL, used to find a medicine by
    /// typing its initials. It needs no pinyin dictionary: Windows sorts Chinese ("zh-CN")
    /// in pinyin order, so a character's initial is that of the last letter boundary it sorts
    /// after. A character with several readings gets the one Windows sorts by; the stored
    /// initials can be corrected by hand in the launcher's 药品管理. Latin letters and digits are kept
    /// (upper case); anything else is dropped. The same file is in the launcher (BspUniform1)
    /// and in both print plugins.
    /// </summary>
    internal static class PinyinInitials
    {
        private const string LETTERS = "ABCDEFGHJKLMNOPQRSTWXYZ";
        // The first character of each initial in pinyin order (no syllable starts with I, U or V).
        private const string BOUNDARIES = "阿八嚓咑妸发旮哈丌咔垃妈拏噢妑七呥仨他屲夕丫帀";

        private static readonly CompareInfo Pinyin = CultureInfo.GetCultureInfo("zh-CN").CompareInfo;

        public static string Of(string text)
        {
            StringBuilder initials = new StringBuilder();
            foreach (char ch in text ?? string.Empty)
            {
                if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9'))
                {
                    initials.Append(char.ToUpperInvariant(ch));
                }
                else if (ch >= '㐀' && ch <= '鿿')
                {
                    string character = ch.ToString();
                    for (int i = BOUNDARIES.Length - 1; i >= 0; i--)
                    {
                        if (Pinyin.Compare(character, BOUNDARIES[i].ToString()) >= 0)
                        {
                            initials.Append(LETTERS[i]);
                            break;
                        }
                    }
                }
            }
            return initials.ToString();
        }
    }
}
