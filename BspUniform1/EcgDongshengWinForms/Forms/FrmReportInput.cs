namespace EcgDongshengWinForms.Forms;

public class FrmReportInput : Form
{
    private TextBox txtDescription = null!;
    private TextBox txtConclusion = null!;
    private ComboBox cboPositiveFlag = null!;
    private TextBox txtExamDoctorName = null!;
    private TextBox txtExamDoctorCode = null!;
    private TextBox txtAuditDoctorName = null!;
    private TextBox txtAuditDoctorCode = null!;

    public string Description => txtDescription.Text.Trim();
    public string Conclusion => txtConclusion.Text.Trim();
    public string PositiveFlag => cboPositiveFlag.SelectedValue?.ToString() ?? "0";
    public string ExamDoctorName => txtExamDoctorName.Text.Trim();
    public string ExamDoctorCode => txtExamDoctorCode.Text.Trim();
    public string AuditDoctorName => txtAuditDoctorName.Text.Trim();
    public string AuditDoctorCode => txtAuditDoctorCode.Text.Trim();

    public FrmReportInput()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "填写ECG报告回传信息";
        Width = 620;
        Height = 470;
        StartPosition = FormStartPosition.CenterParent;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(12)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        txtDescription = AddTextBox(panel, 0, "检查描述：", "窦性心律，心率72次/分，ST-T未见明显异常。");
        txtConclusion = AddTextBox(panel, 1, "报告结论：", "正常心电图");

        panel.Controls.Add(new Label { Text = "阴阳值：", TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill }, 0, 2);
        cboPositiveFlag = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        cboPositiveFlag.DisplayMember = "Text";
        cboPositiveFlag.ValueMember = "Value";
        cboPositiveFlag.DataSource = new[]
        {
            new { Text = "0 - 阴性", Value = "0" },
            new { Text = "1 - 阳性", Value = "1" },
            new { Text = "2 - 重大阳性/危急值", Value = "2" }
        };
        panel.Controls.Add(cboPositiveFlag, 1, 2);

        txtExamDoctorName = AddTextBox(panel, 3, "检查医生：", "李医生");
        txtExamDoctorCode = AddTextBox(panel, 4, "检查医生编码：", "D1001");
        txtAuditDoctorName = AddTextBox(panel, 5, "审核医生：", "王主任");
        txtAuditDoctorCode = AddTextBox(panel, 6, "审核医生编码：", "D1002");

        var btnOk = new Button { Text = "确定上传", Width = 100, Height = 32, Anchor = AnchorStyles.Right };
        btnOk.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(Description) || string.IsNullOrWhiteSpace(Conclusion))
            {
                MessageBox.Show("检查描述和报告结论不能为空。", "提示");
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };
        panel.Controls.Add(new Label(), 0, 7);
        panel.Controls.Add(btnOk, 1, 7);

        Controls.Add(panel);
    }

    private static TextBox AddTextBox(TableLayoutPanel panel, int row, string label, string defaultValue)
    {
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, row <= 1 ? 70 : 38));
        panel.Controls.Add(new Label { Text = label, TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill }, 0, row);
        var textBox = new TextBox { Dock = DockStyle.Fill, Text = defaultValue, Multiline = row <= 1 };
        panel.Controls.Add(textBox, 1, row);
        return textBox;
    }
}
