using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace BspUniform1
{
    /// <summary>
    /// A hidden menu of the helper programs shipped beside the launcher (HyperQBatch,
    /// StressExamSplitter, PdfMerger, EcgDataMasker, ECGViewer, the HIS connectors). It opens
    /// on Shift + right-click anywhere in the main window. The window is covered with buttons
    /// and pictures, so a mouse event on the form itself would rarely fire; an application
    /// message filter sees the click on whatever control is under the mouse instead, and keeps
    /// that control's own context menu from opening for it. A program that is not there is
    /// listed greyed out, with the path it was looked for at as its tooltip.
    /// </summary>
    internal sealed class ToolsMenu : IMessageFilter
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ToolsMenu));

        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_RBUTTONUP = 0x0205;

        // Caption and path, relative to the launcher's folder; null makes a separator. The HIS
        // connector of the 文件列表 button takes its path from the HisConnectorPath setting.
        private static readonly string[][] Tools =
        {
            new[] { "HyperQ 批量分析", "HyperQBatch.exe" },
            new[] { "运动试验 XML 分段工具", "StressExamSplitter.exe" },
            new[] { "PDF 合并工具", "PdfMerger.exe" },
            new[] { "心电数据脱敏", "EcgDataMasker.exe" },
            new[] { "心电图查看器", "ECGViewer.exe" },
            null,
            new[] { "HIS 连接工具（东胜）", null },
            new[] { "HIS 连接工具（Zoe）", @"ZoeHisConnector\ZoeHisConnector.exe" },
        };

        private const string DefaultHisConnector = @".\DongShengHisConnector\DongshengHisConnector.exe";

        private readonly Form _form;
        private readonly ContextMenuStrip _menu = new ContextMenuStrip();

        private ToolsMenu(Form form)
        {
            _form = form;
        }

        /// <summary>Gives <paramref name="form"/> the menu while it is shown.</summary>
        internal static void Attach(Form form)
        {
            ToolsMenu menu = new ToolsMenu(form);
            // Only while the window is on screen: the launcher also creates a MainForm it never
            // shows (the MDI shell's export helper).
            form.Shown += (s, e) => Application.AddMessageFilter(menu);
            form.FormClosed += (s, e) =>
            {
                Application.RemoveMessageFilter(menu);
                menu._menu.Dispose();
            };
        }

        public bool PreFilterMessage(ref Message m)
        {
            if ((m.Msg != WM_RBUTTONDOWN && m.Msg != WM_RBUTTONUP) || (Control.ModifierKeys & Keys.Shift) == 0)
            {
                return false;
            }
            Control target = Control.FromChildHandle(m.HWnd);
            // Any control of this window, the MDI shell's child windows included; not a dialog.
            if (target == null || (target != _form && target.TopLevelControl != _form))
            {
                return false;
            }
            if (m.Msg == WM_RBUTTONUP)
            {
                // Filled here, not in Opening: a menu that has no items yet cancels its opening.
                // Rebuilt each time, so a tool installed meanwhile shows up.
                Fill();
                _menu.Show(Cursor.Position);
            }
            // Both halves of the click are taken, so the control's own menu stays shut.
            return true;
        }

        private void Fill()
        {
            _menu.Items.Clear();
            foreach (string[] tool in Tools)
            {
                if (tool == null)
                {
                    _menu.Items.Add(new ToolStripSeparator());
                    continue;
                }
                string path = Util.ResolveAppPath(tool[1] ?? HisConnectorPath());
                ToolStripMenuItem item = new ToolStripMenuItem(tool[0]);
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                {
                    item.Enabled = false;
                    item.ToolTipText = "未找到：" + path;
                }
                else
                {
                    item.ToolTipText = path;
                    item.Click += (s, e) => Start(tool[0], path);
                }
                _menu.Items.Add(item);
            }
            _menu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem folder = new ToolStripMenuItem("打开程序文件夹");
            folder.Click += (s, e) => Start("程序文件夹", "explorer.exe", "\"" + AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\') + "\"");
            _menu.Items.Add(folder);
        }

        private static string HisConnectorPath()
        {
            string configured = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).AppSettings.Settings["HisConnectorPath"]?.Value;
            return string.IsNullOrWhiteSpace(configured) ? DefaultHisConnector : configured;
        }

        // Started like every other helper (Util.StartProcess logs it and reports a failure),
        // in its own folder, not elevated.
        private static void Start(string caption, string path, string arguments = "")
        {
            _log.Info("Tools menu: " + caption + " (" + path + " " + arguments + ")");
            Process process = new Process();
            process.StartInfo.UseShellExecute = true;
            process.StartInfo.FileName = path;
            process.StartInfo.Arguments = arguments;
            if (File.Exists(path))
            {
                process.StartInfo.WorkingDirectory = Util.WorkingFolderOf(path);
            }
            Util.StartProcess(process, false);
        }
    }
}
