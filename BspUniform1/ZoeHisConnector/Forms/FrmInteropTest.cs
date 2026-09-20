using System.Text;
using ZoeHisConnector.Interop;
using ZoeHisConnector.Interop.Models;

namespace ZoeHisConnector.Forms;

/// <summary>
/// 互联互通接口联调窗口（命令行加 --interop-test 启动）。
/// 主界面保持与 DongshengHisConnector 一致，联调功能单独放在这里。
/// </summary>
public class FrmInteropTest : Form
{
    private readonly InteropOptions _options;

    private readonly ComboBox _cmbAction = new();
    private readonly TextBox _txtParam = new();
    private readonly TextBox _txtRequest = new();
    private readonly TextBox _txtResponse = new();
    private readonly Button _btnPreview = new();
    private readonly Button _btnSend = new();
    private readonly Label _lblUrl = new();

    public FrmInteropTest(InteropOptions options)
    {
        _options = options;
        BuildUi();
    }

    private void BuildUi()
    {
        Text = "互联互通接口联调";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(980, 680);
        Font = new Font("微软雅黑", 9F);

        _lblUrl.Text = "平台地址：" + (string.IsNullOrWhiteSpace(_options.GetResolvedServiceUrl())
            ? "(未配置 Interop.ServiceUrl)"
            : _options.GetResolvedServiceUrl());
        _lblUrl.AutoSize = true;
        _lblUrl.Location = new Point(12, 14);

        _cmbAction.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbAction.Location = new Point(12, 40);
        _cmbAction.Width = 260;
        _cmbAction.Items.AddRange(new object[]
        {
            InteropActions.GetClinicItemDict,
            InteropActions.OrganizationInfoQuery,
            InteropActions.ProviderInfoQuery,
            InteropActions.CheckAppInfoQuery,
            InteropActions.CheckAppointStatusInfoQuery,
            InteropActions.CheckStatusInfoQuery,
            InteropActions.CheckStatusInfoUpdate,
            InteropActions.SendEcgReport,
            InteropActions.SendEcgCriticalValue,
            InteropActions.ResponseEcgCriticalValue
        });
        _cmbAction.SelectedIndex = 0;

        _txtParam.Location = new Point(284, 40);
        _txtParam.Width = 420;


        _btnPreview.Text = "生成报文";
        _btnPreview.Location = new Point(716, 38);
        _btnPreview.Size = new Size(110, 26);
        _btnPreview.Click += (_, _) => Preview();

        _btnSend.Text = "发送";
        _btnSend.Location = new Point(838, 38);
        _btnSend.Size = new Size(110, 26);
        _btnSend.Click += async (_, _) => await SendAsync();

        _txtRequest.Multiline = true;
        _txtRequest.ScrollBars = ScrollBars.Both;
        _txtRequest.WordWrap = false;
        _txtRequest.Font = new Font("Consolas", 9F);
        _txtRequest.Location = new Point(12, 76);
        _txtRequest.Size = new Size(936, 270);
        _txtRequest.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        _txtResponse.Multiline = true;
        _txtResponse.ReadOnly = true;
        _txtResponse.ScrollBars = ScrollBars.Both;
        _txtResponse.WordWrap = false;
        _txtResponse.Font = new Font("Consolas", 9F);
        _txtResponse.Location = new Point(12, 356);
        _txtResponse.Size = new Size(936, 306);
        _txtResponse.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        Controls.AddRange(new Control[]
        {
            _lblUrl, _cmbAction, _txtParam, _btnPreview, _btnSend, _txtRequest, _txtResponse
        });
    }

    /// <summary>只生成 msgHeader + msgBody，不联网，用来先跟智业核对报文。</summary>
    private void Preview()
    {
        try
        {
            var action = (string)_cmbAction.SelectedItem!;
            var recorder = new RecordingTransport();
            using var client = new InteropClient(recorder, _options);

            InvokeAction(client, action).GetAwaiter().GetResult();

            _txtRequest.Text = recorder.Text;
            _txtResponse.Text = "（仅生成报文，未发送）";
        }
        catch (Exception ex)
        {
            _txtRequest.Text = Describe(ex);
        }
    }

    private async Task SendAsync()
    {
        _btnSend.Enabled = false;
        _txtResponse.Text = "发送中…";

        try
        {
            var action = (string)_cmbAction.SelectedItem!;
            var recorder = new RecordingTransport(new SoapInteropTransport(_options));
            using var client = new InteropClient(recorder, _options);

            var summary = await InvokeAction(client, action);

            _txtRequest.Text = recorder.Text;
            _txtResponse.Text = summary + Environment.NewLine + Environment.NewLine + recorder.Response;
        }
        catch (Exception ex)
        {
            _txtResponse.Text = Describe(ex);
        }
        finally
        {
            _btnSend.Enabled = true;
        }
    }

    private async Task<string> InvokeAction(InteropClient client, string action)
    {
        var param = _txtParam.Text.Trim();

        switch (action)
        {
            case InteropActions.GetClinicItemDict:
            {
                var items = await client.Dictionaries.GetClinicItemDictAsync(
                    new ClinicItemQuery { ItemName = param });
                return $"返回 {items.Count} 条项目字典。";
            }

            case InteropActions.OrganizationInfoQuery:
            {
                var orgs = await client.Directory.QueryOrganizationsAsync(
                    new OrganizationQuery { OrganizationName = param });
                return $"返回 {orgs.Count} 个科室。";
            }

            case InteropActions.ProviderInfoQuery:
            {
                var providers = await client.Directory.QueryProvidersAsync(
                    new ProviderQuery { ProviderName = param });
                return $"返回 {providers.Count} 名人员。";
            }

            case InteropActions.CheckAppInfoQuery:
            {
                var applies = await client.CheckApplies.QueryAsync(
                    new CheckApplyQuery { ApplyNo = param });
                return $"返回 {applies.Count} 条检查申请。";
            }

            case InteropActions.CheckAppointStatusInfoQuery:
            {
                var appoints = await client.Appointments.QueryAsync(
                    new CheckStatusQuery { ApplyNo = param });
                return $"返回 {appoints.Count} 条预约状态。";
            }

            case InteropActions.CheckStatusInfoQuery:
            {
                var statuses = await client.CheckStatuses.QueryAsync(
                    new CheckStatusQuery { ApplyNo = param });
                return $"返回 {statuses.Count} 条检查状态。";
            }

            case InteropActions.CheckStatusInfoUpdate:
            {
                var ack = await client.CheckStatuses.UpdateAsync(
                    new CheckStatusInfo
                    {
                        ApplyNo = param,
                        StatusCode = "active",
                        ExamStatusCode = "3",
                        ExamStatusName = "已出报告",
                        OperateTime = DateTime.Now,
                        Operator = new OperatorInfo(_options.CallOperator, _options.CallOperator),
                        ExecDeptCode = _options.ExamDeptCode,
                        ExecDeptName = _options.ExamDeptName
                    },
                    new PatientInfo { PatientId = "TEST" });
                return ack.Success ? "确认：AA 成功。" : "确认：AE 失败 —— " + ack.Message;
            }

            case InteropActions.SendEcgReport:
            {
                await client.Reports.SendEcgReportAsync(SampleReport(param));
                return "已推送报告。";
            }

            case InteropActions.SendEcgCriticalValue:
            {
                await client.CriticalValues.SendEcgAsync(new CriticalValueRequest
                {
                    ReportBillNo = string.IsNullOrEmpty(param) ? "TEST" : param,
                    SubjectClass = SubjectClass.Ecg,
                    VisitType = VisitType.Outpatient,
                    ReportTime = DateTime.Now
                });
                return "已发送危急值。";
            }

            case InteropActions.ResponseEcgCriticalValue:
            {
                await client.CriticalValues.RespondEcgAsync(new CriticalValueResponse
                {
                    ReportBillNo = string.IsNullOrEmpty(param) ? "TEST" : param,
                    SubjectClass = SubjectClass.Ecg,
                    VisitType = VisitType.Outpatient,
                    ResponseTime = DateTime.Now
                });
                return "已发送危急值反馈。";
            }

            default:
                return "未实现的联调动作：" + action;
        }
    }

    private ExamReport SampleReport(string reportNo) => new()
    {
        ReportNo = string.IsNullOrEmpty(reportNo) ? "TEST" : reportNo,
        SubjectClass = SubjectClass.Ecg,
        VisitType = VisitType.Outpatient,
        PatientSex = ReportGender.Unknown,
        ReportTitle = "心电图检查报告",
        ReportTime = DateTime.Now,
        ExamDept = _options.ExamDeptCode
    };

    private static string Describe(Exception ex) =>
        ex is InteropException interop && !string.IsNullOrWhiteSpace(interop.ResponseXml)
            ? interop.Message + Environment.NewLine + Environment.NewLine + interop.ResponseXml
            : ex.ToString();

    /// <summary>
    /// 记录报文的传输装饰器：不带内层传输时只记录不发送（生成报文模式）。
    /// </summary>
    private sealed class RecordingTransport : IInteropTransport, IDisposable
    {
        private readonly IInteropTransport? _inner;
        private readonly StringBuilder _log = new();

        public RecordingTransport(IInteropTransport? inner = null) => _inner = inner;

        public string Text => _log.ToString();
        public string Response { get; private set; } = string.Empty;

        public async Task<string> CallAsync(
            string action, string msgHeader, string msgBody, CancellationToken cancellationToken = default)
        {
            _log.AppendLine("=== " + action + " / msgHeader ===")
                .AppendLine(msgHeader)
                .AppendLine()
                .AppendLine("=== " + action + " / msgBody ===")
                .AppendLine(msgBody);

            if (_inner is null)
                return string.Empty;

            Response = await _inner.CallAsync(action, msgHeader, msgBody, cancellationToken);
            return Response;
        }

        public void Dispose() => (_inner as IDisposable)?.Dispose();
    }
}
