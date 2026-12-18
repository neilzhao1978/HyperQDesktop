using EcgDongshengWinForms.Models;
using EcgDongshengWinForms.Services;
using EcgDongshengWinForms.Utils;

namespace EcgDongshengWinForms.Forms
{
    public partial class FrmPacsWorklist : Form
    {
        private const string RegisterButtonText = "登记";
        private const string CancelRegisterButtonText = "取消登记";

        private readonly InterfaceSyncService? _syncService;
        private readonly InterfaceConfig _config;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private int _totalRows;
        private bool _isRegisterStatusOperationRunning;
        private int PageSize => Math.Max(_config.PageSize, 1);

        public FrmPacsWorklist()
        {
            _config = new InterfaceConfig();
            InitializeComponent();
        }

        public FrmPacsWorklist(InterfaceSyncService syncService, InterfaceConfig config)
        {
            _syncService = syncService;
            _config = config;
            InitializeComponent();
        }

        private PacsApply? GetSelectedApply()
        {
            if (dgvApplyList.CurrentRow?.DataBoundItem is PacsApply apply) return apply;
            MessageBox.Show("请选择一条体检申请。", "提示");
            return null;
        }

        private bool TryGetSyncService(out InterfaceSyncService syncService)
        {
            if (_syncService != null)
            {
                syncService = _syncService;
                return true;
            }

            lblStatus.Text = "设计时预览";
            syncService = null!;
            return false;
        }

        private async Task RefreshApplyListAsync()
        {
            if (!TryGetSyncService(out var syncService)) return;

            try
            {
                var filterSentApplies = chkFilterSent.Checked;
                var recentDays = GetRecentDaysFilter();
                lblStatus.Text = $"正在读取体检申请，第 {_currentPage} 页...";
                _totalRows = await syncService.CountPendingAppliesAsync(filterSentApplies, recentDays);
                _totalPages = Math.Max(1, (int)Math.Ceiling(_totalRows / (double)PageSize));
                if (_currentPage > _totalPages)
                {
                    _currentPage = _totalPages;
                }

                var list = await syncService.GetPendingAppliesAsync(_currentPage, PageSize, filterSentApplies, recentDays);
                bindingSource.DataSource = list;
                UpdatePagingControls();
                UpdateRegisterButton();
                lblStatus.Text = $"读取完成，共 {_totalRows} 条待检申请，第 {_currentPage}/{_totalPages} 页，每页 {PageSize} 条。过滤已发送：{(filterSentApplies ? "是" : "否")}。只看最近：{(recentDays.HasValue ? $"{recentDays.Value} 天" : "否")}。当前模式：{(_config.UseMockRepository ? "Mock演示" : "真实数据库")}";
                LogHelper.Info($"读取待检申请第 {_currentPage} 页 {list.Count} 条，总数 {_totalRows} 条，过滤已发送：{filterSentApplies}，最近天数：{recentDays?.ToString() ?? "不限"}");
            }
            catch (Exception ex)
            {
                lblStatus.Text = "读取失败：" + ex.Message;
                UpdatePagingControls();
                UpdateRegisterButton();
                LogHelper.Error(ex.ToString());
                MessageBox.Show(ex.Message, "接口异常");
            }
        }

        private int? GetRecentDaysFilter()
        {
            if (!chkRecentOnly.Checked)
            {
                return null;
            }

            return int.TryParse(cboRecentDays.Text.Trim(), out var days)
                ? Math.Max(days, 1)
                : 1;
        }

        private void NormalizeRecentDaysText()
        {
            var days = GetRecentDaysFilter() ?? 1;
            cboRecentDays.Text = days.ToString();
        }

        private void UpdatePagingControls()
        {
            lblPageInfo.Text = $"第 {_currentPage}/{_totalPages} 页";
            btnPreviousPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
        }

        private void UpdateRegisterButton()
        {
            if (_isRegisterStatusOperationRunning)
            {
                btnRegister.Enabled = false;
                return;
            }

            if (dgvApplyList.CurrentRow?.DataBoundItem is not PacsApply apply)
            {
                btnRegister.Enabled = false;
                btnRegister.Text = RegisterButtonText;
                return;
            }

            btnRegister.Enabled = true;
            btnRegister.Text = ShouldSendRegister(apply) ? RegisterButtonText : CancelRegisterButtonText;
        }

        private static bool ShouldSendRegister(PacsApply apply)
        {
            return apply.RegisterStatus?.Trim() switch
            {
                "0" or "2" or "默认" or "取消登记" => true,
                _ => false
            };
        }

        private async Task RegisterAsync(PacsApply apply)
        {
            if (!TryGetSyncService(out var syncService)) return;

            try
            {
                var ok = await syncService.RegisterPatientAsync(apply);
                MessageBox.Show(ok ? "登记状态回传成功。" : "登记状态回传失败。", "登记");
                await RefreshApplyListAsync();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex.ToString());
                MessageBox.Show(ex.Message, "登记失败");
            }
        }

        private async Task CancelRegisterAsync(PacsApply apply)
        {
            if (!TryGetSyncService(out var syncService)) return;

            try
            {
                var ok = await syncService.CancelRegisterAsync(apply);
                MessageBox.Show(ok ? "取消登记成功。" : "取消登记失败。", "取消登记");
                await RefreshApplyListAsync();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex.ToString());
                MessageBox.Show(ex.Message, "取消登记失败");
            }
        }

        private async Task SendRegisterStatusAsync()
        {
            if (_isRegisterStatusOperationRunning) return;

            var apply = GetSelectedApply();
            if (apply == null) return;

            _isRegisterStatusOperationRunning = true;
            btnRegister.Enabled = false;

            try
            {
                if (ShouldSendRegister(apply))
                {
                    await RegisterAsync(apply);
                }
                else
                {
                    await CancelRegisterAsync(apply);
                }
            }
            finally
            {
                _isRegisterStatusOperationRunning = false;
                UpdateRegisterButton();
            }
        }

        private async Task UploadReportAsync()
        {
            if (!TryGetSyncService(out var syncService)) return;

            var apply = GetSelectedApply();
            if (apply == null) return;

            await UploadReportAsync(syncService, apply);
        }

        private async Task UploadReportAsync(InterfaceSyncService syncService, PacsApply apply)
        {
            PacsResult? existingResult;
            try
            {
                existingResult = await syncService.GetLatestPacsResultAsync(apply.PhysicalExamNo, apply.ApplyNo);
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex.ToString());
                MessageBox.Show("读取已有报告结果失败：" + ex.Message, "读取失败");
                return;
            }

            using var form = new FrmReportInput(apply, _config, existingResult);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var ok = await syncService.UploadPacsResultAsync(form.Result);
                MessageBox.Show(ok ? "报告结果保存成功。" : "报告结果保存失败。", "报告上传");
                await RefreshApplyListAsync();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex.ToString());
                MessageBox.Show(ex.Message, "保存失败");
            }
        }

        private async void FrmPacsWorklist_Load(object? sender, EventArgs e)
        {
            await RefreshApplyListAsync();
        }

        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            _currentPage = 1;
            await RefreshApplyListAsync();
        }

        private async void btnPreviousPage_Click(object? sender, EventArgs e)
        {
            if (_currentPage <= 1) return;
            _currentPage--;
            await RefreshApplyListAsync();
        }

        private async void btnNextPage_Click(object? sender, EventArgs e)
        {
            if (_currentPage >= _totalPages) return;
            _currentPage++;
            await RefreshApplyListAsync();
        }

        private async void chkFilterSent_CheckedChanged(object? sender, EventArgs e)
        {
            _currentPage = 1;
            await RefreshApplyListAsync();
        }

        private async void chkRecentOnly_CheckedChanged(object? sender, EventArgs e)
        {
            cboRecentDays.Enabled = chkRecentOnly.Checked;
            lblRecentDays.Enabled = chkRecentOnly.Checked;
            _currentPage = 1;
            await RefreshApplyListAsync();
        }

        private async void cboRecentDays_SelectedIndexChanged(object? sender, EventArgs e)
        {
            _currentPage = 1;
            await RefreshApplyListAsync();
        }

        private async void cboRecentDays_Leave(object? sender, EventArgs e)
        {
            NormalizeRecentDaysText();
            _currentPage = 1;
            await RefreshApplyListAsync();
        }

        private async void cboRecentDays_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
            NormalizeRecentDaysText();
            _currentPage = 1;
            await RefreshApplyListAsync();
        }

        private async void btnRegister_Click(object? sender, EventArgs e)
        {
            await SendRegisterStatusAsync();
        }

        private async void btnUploadReport_Click(object? sender, EventArgs e)
        {
            await UploadReportAsync();
        }

        private async void dgvApplyList_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !TryGetSyncService(out var syncService)) return;
            if (dgvApplyList.Rows[e.RowIndex].DataBoundItem is not PacsApply apply) return;

            await UploadReportAsync(syncService, apply);
        }

        private void dgvApplyList_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            var columnName = dgvApplyList.Columns[e.ColumnIndex].Name;

            if (columnName == "colGenderCode")
            {
                e.Value = e.Value?.ToString() switch
                {
                    "1" => "男",
                    "2" => "女",
                    _ => e.Value
                };
                e.FormattingApplied = true;
                return;
            }

            if (columnName == "colRegisterStatus")
            {
                e.Value = e.Value?.ToString() switch
                {
                    "0" => "默认",
                    "1" => "已登记",
                    "2" => "取消登记",
                    _ => e.Value
                };
                e.FormattingApplied = true;
            }
        }

        private void dgvApplyList_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateRegisterButton();
        }

        private void btnConfig_Click(object? sender, EventArgs e)
        {
            using var form = new FrmInterfaceConfig(_config);
            form.ShowDialog(this);
        }
    }
}
