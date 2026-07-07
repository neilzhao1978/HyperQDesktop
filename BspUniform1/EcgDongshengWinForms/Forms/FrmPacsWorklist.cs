using EcgDongshengWinForms.Models;
using EcgDongshengWinForms.Services;
using EcgDongshengWinForms.Utils;

namespace EcgDongshengWinForms.Forms;

public class FrmPacsWorklist : Form
{
    private readonly InterfaceSyncService _syncService;
    private readonly InterfaceConfig _config;
    private readonly BindingSource _bindingSource = new();

    private DataGridView dgvApplyList = null!;
    private Button btnRefresh = null!;
    private Button btnRegister = null!;
    private Button btnCancelRegister = null!;
    private Button btnStartExam = null!;
    private Button btnUploadReport = null!;
    private Button btnConfig = null!;
    private Label lblStatus = null!;

    public FrmPacsWorklist(InterfaceSyncService syncService, InterfaceConfig config)
    {
        _syncService = syncService;
        _config = config;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "东昇体检系统 - ECG接口示例";
        Width = 1100;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;

        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(8),
            FlowDirection = FlowDirection.LeftToRight
        };

        btnRefresh = CreateButton("刷新待检");
        btnRegister = CreateButton("登记");
        btnCancelRegister = CreateButton("取消登记");
        btnStartExam = CreateButton("模拟开始检查");
        btnUploadReport = CreateButton("上传PDF报告");
        btnConfig = CreateButton("接口配置");

        topPanel.Controls.AddRange(new Control[] { btnRefresh, btnRegister, btnCancelRegister, btnStartExam, btnUploadReport, btnConfig });

        dgvApplyList = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = true,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            DataSource = _bindingSource
        };

        lblStatus = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 28,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0),
            Text = "就绪"
        };

        Controls.Add(dgvApplyList);
        Controls.Add(topPanel);
        Controls.Add(lblStatus);

        Load += async (_, _) => await RefreshApplyListAsync();
        btnRefresh.Click += async (_, _) => await RefreshApplyListAsync();
        btnRegister.Click += async (_, _) => await RegisterAsync();
        btnCancelRegister.Click += async (_, _) => await CancelRegisterAsync();
        btnStartExam.Click += (_, _) => StartExam();
        btnUploadReport.Click += async (_, _) => await UploadReportAsync();
        btnConfig.Click += (_, _) => new FrmInterfaceConfig(_config).ShowDialog(this);
    }

    private static Button CreateButton(string text)
    {
        return new Button { Text = text, Width = 120, Height = 30, Margin = new Padding(4) };
    }

    private PacsApply? GetSelectedApply()
    {
        if (dgvApplyList.CurrentRow?.DataBoundItem is PacsApply apply) return apply;
        MessageBox.Show("请选择一条体检申请。", "提示");
        return null;
    }

    private async Task RefreshApplyListAsync()
    {
        try
        {
            lblStatus.Text = "正在读取体检申请...";
            var list = await _syncService.GetPendingAppliesAsync();
            _bindingSource.DataSource = list;
            lblStatus.Text = $"读取完成，共 {list.Count} 条待检申请。当前模式：{(_config.UseMockRepository ? "Mock演示" : "真实数据库")}";
            LogHelper.Info($"读取待检申请 {list.Count} 条");
        }
        catch (Exception ex)
        {
            lblStatus.Text = "读取失败：" + ex.Message;
            LogHelper.Error(ex.ToString());
            MessageBox.Show(ex.Message, "接口异常");
        }
    }

    private async Task RegisterAsync()
    {
        var apply = GetSelectedApply();
        if (apply == null) return;

        try
        {
            var ok = await _syncService.RegisterPatientAsync(apply);
            MessageBox.Show(ok ? "登记状态回传成功。" : "登记状态回传失败。", "登记");
            await RefreshApplyListAsync();
        }
        catch (Exception ex)
        {
            LogHelper.Error(ex.ToString());
            MessageBox.Show(ex.Message, "登记失败");
        }
    }

    private async Task CancelRegisterAsync()
    {
        var apply = GetSelectedApply();
        if (apply == null) return;

        try
        {
            var ok = await _syncService.CancelRegisterAsync(apply);
            MessageBox.Show(ok ? "取消登记成功。" : "取消登记失败。", "取消登记");
            await RefreshApplyListAsync();
        }
        catch (Exception ex)
        {
            LogHelper.Error(ex.ToString());
            MessageBox.Show(ex.Message, "取消登记失败");
        }
    }

    private void StartExam()
    {
        var apply = GetSelectedApply();
        if (apply == null) return;

        MessageBox.Show(
            $"这里接入你原有ECG采集入口。\n\n患者：{apply.PatientName}\n体检号：{apply.PhysicalExamNo}\n申请号：{apply.ApplyNo}",
            "ECG检查入口");
    }

    private async Task UploadReportAsync()
    {
        var apply = GetSelectedApply();
        if (apply == null) return;

        using var dialog = new OpenFileDialog { Filter = "PDF报告|*.pdf", Title = "选择ECG PDF报告" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        using var form = new FrmReportInput();
        if (form.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var ok = await _syncService.UploadEcgReportAsync(
                apply,
                dialog.FileName,
                form.Description,
                form.Conclusion,
                form.PositiveFlag,
                form.ExamDoctorName,
                form.ExamDoctorCode,
                form.AuditDoctorName,
                form.AuditDoctorCode);

            MessageBox.Show(ok ? "报告上传成功。" : "报告上传失败。", "报告上传");
        }
        catch (Exception ex)
        {
            LogHelper.Error(ex.ToString());
            MessageBox.Show(ex.Message, "上传失败");
        }
    }
}
