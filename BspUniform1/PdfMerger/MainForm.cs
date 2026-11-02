using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PdfMerger
{
    public partial class MainForm : Form
    {
        private readonly List<PdfFileItem> allFiles = new List<PdfFileItem>();
        private readonly List<string> selectedFileOrder = new List<string>();
        private BindingList<PdfFileItem> visibleFiles = new BindingList<PdfFileItem>();
        private string currentFolder;
        private bool isUpdatingSelection;

        public MainForm()
        {
            InitializeComponent();
            currentFolder = FolderSettings.Load();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            txtFolder.Text = currentFolder;
            ReloadFiles();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择包含 PDF 文件的文件夹";
                dialog.SelectedPath = Directory.Exists(currentFolder)
                    ? currentFolder
                    : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                dialog.ShowNewFolderButton = false;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                currentFolder = dialog.SelectedPath;
                txtFolder.Text = currentFolder;
                SaveCurrentFolder();
                ReloadFiles();
            }
        }

        private void SaveCurrentFolder()
        {
            try
            {
                FolderSettings.Save(currentFolder);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    "已选择文件夹，但无法保存设置：\r\n" + exception.Message,
                    "设置保存失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ReloadFiles();
        }

        private void ReloadFiles()
        {
            allFiles.Clear();

            if (!Directory.Exists(currentFolder))
            {
                selectedFileOrder.Clear();
                ApplyFilters();
                SetStatus("文件夹不存在。", true);
                return;
            }

            try
            {
                allFiles.AddRange(new DirectoryInfo(currentFolder)
                    .EnumerateFiles("*", SearchOption.TopDirectoryOnly)
                    .Where(file => string.Equals(file.Extension, ".pdf", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(file => file.CreationTime)
                    .ThenBy(file => file.Name, StringComparer.CurrentCultureIgnoreCase)
                    .Select(file => new PdfFileItem
                    {
                        FileName = file.Name,
                        CreationTime = file.CreationTime,
                        Size = FormatFileSize(file.Length),
                        FullPath = file.FullName
                    }));

                var availablePaths = new HashSet<string>(
                    allFiles.Select(file => file.FullPath),
                    StringComparer.OrdinalIgnoreCase);
                selectedFileOrder.RemoveAll(path => !availablePaths.Contains(path));

                var selectedPaths = new HashSet<string>(
                    selectedFileOrder,
                    StringComparer.OrdinalIgnoreCase);
                foreach (PdfFileItem file in allFiles)
                {
                    file.Selected = selectedPaths.Contains(file.FullPath);
                }

                ApplyFilters();
            }
            catch (Exception exception)
            {
                selectedFileOrder.Clear();
                ApplyFilters();
                SetStatus("无法读取文件夹：" + exception.Message, true);
            }
        }

        private void DateFilter_CheckedChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            DateTime today = DateTime.Today;
            DateTime yesterday = today.AddDays(-1);

            visibleFiles = new BindingList<PdfFileItem>(allFiles
                .Where(file =>
                {
                    DateTime date = file.CreationTime.Date;
                    if (date == today)
                    {
                        return chkToday.Checked;
                    }

                    if (date == yesterday)
                    {
                        return chkYesterday.Checked;
                    }

                    return chkOtherDates.Checked;
                })
                .OrderByDescending(file => file.CreationTime)
                .ThenBy(file => file.FileName, StringComparer.CurrentCultureIgnoreCase)
                .ToList());

            dgvFiles.DataSource = visibleFiles;
            UpdateSelectionState();
        }

        private void dgvFiles_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvFiles.IsCurrentCellDirty)
            {
                dgvFiles.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvFiles_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (!isUpdatingSelection && e.RowIndex >= 0 && e.ColumnIndex == colSelected.Index)
            {
                SynchronizeSelectedFileOrder();
                UpdateSelectionState();
            }
        }

        private void dgvFiles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= visibleFiles.Count)
            {
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(visibleFiles[e.RowIndex].FullPath)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    "无法打开 PDF 文件：" + exception.Message,
                    "打开失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            SetVisibleSelection(true);
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            SetVisibleSelection(false);
        }

        private void SetVisibleSelection(bool selected)
        {
            isUpdatingSelection = true;
            try
            {
                foreach (PdfFileItem file in visibleFiles)
                {
                    file.Selected = selected;
                }
            }
            finally
            {
                isUpdatingSelection = false;
            }

            dgvFiles.Refresh();
            SynchronizeSelectedFileOrder();
            UpdateSelectionState();
        }

        private void SynchronizeSelectedFileOrder()
        {
            var selectedPaths = new HashSet<string>(
                allFiles.Where(file => file.Selected).Select(file => file.FullPath),
                StringComparer.OrdinalIgnoreCase);

            selectedFileOrder.RemoveAll(path => !selectedPaths.Contains(path));

            var orderedPaths = new HashSet<string>(
                selectedFileOrder,
                StringComparer.OrdinalIgnoreCase);
            foreach (PdfFileItem file in allFiles.Where(file => file.Selected))
            {
                if (orderedPaths.Add(file.FullPath))
                {
                    selectedFileOrder.Add(file.FullPath);
                }
            }

            UpdateSelectedFilesText();
        }

        private void UpdateSelectedFilesText(int selectedLine = -1)
        {
            txtSelectedFiles.Lines = selectedFileOrder
                .Select(Path.GetFileName)
                .ToArray();

            bool canReorder = selectedFileOrder.Count > 1;
            btnMoveUp.Enabled = canReorder;
            btnMoveDown.Enabled = canReorder;

            if (selectedLine < 0 || selectedLine >= selectedFileOrder.Count)
            {
                return;
            }

            int selectionStart = txtSelectedFiles.GetFirstCharIndexFromLine(selectedLine);
            if (selectionStart < 0)
            {
                return;
            }

            txtSelectedFiles.SelectionStart = selectionStart;
            txtSelectedFiles.SelectionLength = Path.GetFileName(selectedFileOrder[selectedLine]).Length;
            txtSelectedFiles.ScrollToCaret();
            txtSelectedFiles.Focus();
        }

        private void btnMoveUp_Click(object sender, EventArgs e)
        {
            MoveSelectedFile(-1);
        }

        private void btnMoveDown_Click(object sender, EventArgs e)
        {
            MoveSelectedFile(1);
        }

        private void MoveSelectedFile(int offset)
        {
            if (selectedFileOrder.Count < 2)
            {
                return;
            }

            int selectedLine = txtSelectedFiles.GetLineFromCharIndex(txtSelectedFiles.SelectionStart);
            int targetLine = selectedLine + offset;
            if (selectedLine < 0 || selectedLine >= selectedFileOrder.Count ||
                targetLine < 0 || targetLine >= selectedFileOrder.Count)
            {
                return;
            }

            string selectedPath = selectedFileOrder[selectedLine];
            selectedFileOrder[selectedLine] = selectedFileOrder[targetLine];
            selectedFileOrder[targetLine] = selectedPath;
            UpdateSelectedFilesText(targetLine);
        }

        private void UpdateSelectionState()
        {
            int selectedCount = selectedFileOrder.Count;
            btnMerge.Enabled = selectedCount >= 2;
            UpdateSelectedFilesText();
            SetStatus($"显示 {visibleFiles.Count} 个文件，已选择 {selectedCount} 个。", false);
        }

        private void btnMerge_Click(object sender, EventArgs e)
        {
            dgvFiles.EndEdit();
            SynchronizeSelectedFileOrder();

            List<string> sourceFiles = selectedFileOrder.ToList();

            if (sourceFiles.Count < 2)
            {
                MessageBox.Show(
                    this,
                    "请至少选择两个 PDF 文件。",
                    "无法合并",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "保存合并后的 PDF";
                dialog.Filter = "PDF 文件 (*.pdf)|*.pdf";
                dialog.DefaultExt = "pdf";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;
                dialog.InitialDirectory = currentFolder;
                dialog.FileName = "Merged_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    UseWaitCursor = true;
                    btnMerge.Enabled = false;
                    SetStatus("正在合并 PDF 文件...", false);
                    Application.DoEvents();

                    PdfMergeService.Merge(sourceFiles, dialog.FileName);
                    ReloadFiles();

                    MessageBox.Show(
                        this,
                        "PDF 文件已合并并保存到：\r\n" + dialog.FileName,
                        "合并完成",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception exception)
                {
                    SetStatus("合并失败。", true);
                    MessageBox.Show(
                        this,
                        "PDF 文件合并失败：\r\n" + exception.Message,
                        "合并失败",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    UseWaitCursor = false;
                    UpdateSelectionState();
                }
            }
        }

        private void SetStatus(string message, bool isError)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = isError
                ? System.Drawing.Color.Firebrick
                : System.Drawing.SystemColors.ControlText;
        }

        private static string FormatFileSize(long bytes)
        {
            const double kilobyte = 1024d;
            const double megabyte = kilobyte * 1024d;
            const double gigabyte = megabyte * 1024d;

            if (bytes >= gigabyte)
            {
                return (bytes / gigabyte).ToString("0.##") + " GB";
            }

            if (bytes >= megabyte)
            {
                return (bytes / megabyte).ToString("0.##") + " MB";
            }

            if (bytes >= kilobyte)
            {
                return (bytes / kilobyte).ToString("0.##") + " KB";
            }

            return bytes + " B";
        }
    }
}
