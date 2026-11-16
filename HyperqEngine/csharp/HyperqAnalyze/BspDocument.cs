using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace HyperqEngine
{
    internal sealed class Elem
    {
        public string Name, XmlType, Value, ArrType;

        public Elem(string name, string xmlType, string value, string arrType = null)
        {
            Name = name; XmlType = xmlType; Value = value; ArrType = arrType;
        }

        public List<KeyValuePair<string, string>> Attrs()
        {
            var attrs = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("type", XmlType) };
            if (ArrType != null) attrs.Add(new KeyValuePair<string, string>("arrType", ArrType));
            attrs.Add(new KeyValuePair<string, string>("val", Value));
            return attrs;
        }
    }

    internal sealed class DataObject
    {
        public string Cls;
        public List<Elem> Elems;
        public readonly List<KeyValuePair<string, List<KeyValuePair<string, string>>>> Children =
            new List<KeyValuePair<string, List<KeyValuePair<string, string>>>>();

        public DataObject(string cls, List<Elem> elems) { Cls = cls; Elems = elems; }
    }

    /// <summary>
    /// `_bsp` document and the original software's two writers (Python: analyze/bspfile.py).
    /// Rest: StoreTests.Save XmlWriter (Indent, NewLineOnAttributes, UTF-8 with BOM).
    /// Stress: StoreTests.AddHQData re-saves through XmlDocument (attributes on one line, no BOM).
    /// Lines end with CRLF; there is no newline at the end of the file.
    /// </summary>
    internal sealed class BspDocument
    {
        private const string Indent = "  ";
        private const string NewLine = "\r\n";
        private const int ObjectDepth = 2, FieldDepth = 3;   // indent levels: <HyperQTest> / <Groups> / object / field
        private static readonly byte[] Utf8Bom = { 0xEF, 0xBB, 0xBF };
        public string TestType;
        public readonly List<KeyValuePair<string, List<DataObject>>> Groups = new List<KeyValuePair<string, List<DataObject>>>();

        public void Add(string group, params DataObject[] objects)
        {
            Groups.Add(new KeyValuePair<string, List<DataObject>>(group, new List<DataObject>(objects)));
        }

        public static string DateTimeText(DateTime t)
        {
            return t.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }

        /// <summary>XmlDataObject's common elements.</summary>
        public static List<Elem> Common(DateTime created, DateTime modified)
        {
            return new List<Elem>
            {
                new Elem("UniqueId", "String", Guid.NewGuid().ToString()),
                new Elem("Created", "DATETIME", DateTimeText(created)),
                new Elem("Modified", "DATETIME", DateTimeText(modified))
            };
        }

        private static string Escape(string v)
        {
            return v.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        private string Render(bool attrsOnNewLines)
        {
            var lines = new List<string> { "<HyperQTest>" };
            Action<int, string, List<KeyValuePair<string, string>>, bool> open = (depth, tag, attrs, empty) =>
            {
                string pad = string.Concat(System.Linq.Enumerable.Repeat(Indent, depth));
                string tail = empty ? " />" : ">";
                var parts = new List<string>();
                foreach (var kv in attrs) parts.Add(kv.Key + "=\"" + Escape(kv.Value) + "\"");
                if (parts.Count == 0) lines.Add(pad + "<" + tag + tail);
                else if (attrsOnNewLines)
                {
                    lines.Add(pad + "<" + tag);
                    for (int i = 0; i < parts.Count - 1; i++) lines.Add(pad + Indent + parts[i]);
                    lines.Add(pad + Indent + parts[parts.Count - 1] + tail);
                }
                else lines.Add(pad + "<" + tag + " " + string.Join(" ", parts) + tail);
            };
            foreach (var g in Groups)
            {
                lines.Add(Indent + "<" + g.Key + "s>");
                foreach (DataObject obj in g.Value)
                {
                    open(ObjectDepth, obj.Cls, new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("type", "Persistence.DataObj." + obj.Cls) }, false);
                    foreach (Elem e in obj.Elems) open(FieldDepth, e.Name, e.Attrs(), true);
                    foreach (var c in obj.Children) open(FieldDepth, c.Key, c.Value, true);
                    lines.Add(Indent + Indent + "</" + obj.Cls + ">");
                }
                lines.Add(Indent + "</" + g.Key + "s>");
            }
            lines.Add("</HyperQTest>");
            return string.Join(NewLine, lines);
        }

        public void Write(string path)
        {
            bool rest = TestType == "Rest";
            string text = Render(rest);
            byte[] body = new UTF8Encoding(false).GetBytes(text);
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                if (rest) fs.Write(Utf8Bom, 0, Utf8Bom.Length);
                fs.Write(body, 0, body.Length);
            }
        }
    }
}
