using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PrintPlugin
{
    /// <summary>
    /// The dropdown of the lead table's waveform row: a click on a lead's cell lists the
    /// waveform names (WaveformCatalog) under the cell, the current one ticked; picking one
    /// calls back with it. A value the list does not hold (an older report, a name deleted
    /// in the launcher) is offered first, so it can be kept. Replaces the click-to-cycle of
    /// earlier versions. The same file is in both print plugins.
    /// </summary>
    internal static class WaveformPicker
    {
        internal static void Show(DataGridView grid, int rowIndex, int columnIndex, IList<string> names, Action<string> picked)
        {
            DataGridViewCell cell = grid.Rows[rowIndex].Cells[columnIndex];
            string current = (cell.Value as string ?? string.Empty).Trim();

            var menu = new ContextMenuStrip { ShowCheckMargin = true, ShowImageMargin = false, Font = grid.Font };
            var items = new List<string>();
            if (current.Length > 0 && !names.Contains(current))
            {
                items.Add(current);
            }
            items.AddRange(names);
            foreach (string name in items)
            {
                var item = new ToolStripMenuItem(name) { Checked = name == current };
                item.Click += (s, e) => picked(name);
                menu.Items.Add(item);
            }
            menu.Closed += (s, e) => grid.BeginInvoke((Action)menu.Dispose);
            Rectangle bounds = grid.GetCellDisplayRectangle(columnIndex, rowIndex, false);
            menu.MinimumSize = new Size(Math.Max(bounds.Width, 80), 0);
            menu.Show(grid, new Point(bounds.Left, bounds.Bottom));
        }
    }
}
