using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using HyperQAnalysisRest.Printouts;

namespace PrintPlugin
{
    /// <summary>
    /// The print form (报告打印) of the Rprint_WH report format, the 武汉 customer's own
    /// (RprintWHReportFactory; template Templates\Rprint_WH_template.xlsx, layout
    /// RestReportTemplate.RprintWH). It is the standard form with the conclusion part of the
    /// customer's dialog (the zhulihua branch) in place of the 心电图结论 and 心肌缺血程度 cards:
    ///
    ///   检查结论          free text + 显示结论 (suggestions other than 检查建议)   (sheet A21)
    ///   建议              free text + 显示建议 (the 检查建议 suggestions)          (A23)
    ///   操作人员 / 报告医师 the 操作人员 picked from the launcher's users (F24), the 报告医师
    ///                     typed or filled from ENS (J24)
    ///
    /// There is no 心肌缺血程度 choice, so nothing writes a risk line into the conclusion, and
    /// the 常规心电图 text from ENS is not printed (the sheet has no place for it).
    ///
    /// Signatures, in the 检查信息 card: first 操作人员签名, whose 选择操作人员 button picks a
    /// launcher user (OperatorPicker), whose own signature image prints at 操作人员 (the name
    /// when that user has none); under it 报告医师签名, the logged-in user's, which prints at
    /// 报告医师 after 确认签名 as in the standard form. The Stress analyzer's counterpart is
    /// MedicalAnalysisFormWH.
    /// </summary>
    public class RestMedicalAnalysisFormWH : RestMedicalAnalysisForm
    {
        private const string CONCLUSION_TITLE = "检查结论";
        private const string ADVICE_TITLE = "建议";
        private const string SIGNERS_TITLE = "操作人员与报告医师";
        // The suggestion type that goes into 建议; every other type is a conclusion.
        private const string RECOMMENDATION_TYPE = "检查建议";

        // Built in CreateConclusionCards, which the base constructor calls before this
        // constructor's body runs.
        private TextBox txtRecommendations;
        private Button btnShowConclusions;
        private Button btnShowRecommendations;
        private TableLayoutPanel signerFields;
        private SuggestionPicker _conclusionPicker;
        private SuggestionPicker _recommendationPicker;
        // Built with the 检查信息 card, once the report format is loaded.
        private OperatorPicker _operatorPicker;

        public RestMedicalAnalysisFormWH(PrintForm hostPrintForm, IRestReportFactory reportFactory)
            : base(hostPrintForm, reportFactory)
        {
            this.Name = "RestMedicalAnalysisFormWH";

            _conclusionPicker = new SuggestionPicker(this, FinalConclusionBox, SuggestionCatalog.REST, "结论",
                type => !string.Equals(type, RECOMMENDATION_TYPE, StringComparison.Ordinal));
            _recommendationPicker = new SuggestionPicker(this, txtRecommendations, SuggestionCatalog.REST, "建议",
                type => string.Equals(type, RECOMMENDATION_TYPE, StringComparison.Ordinal));
            // One list at a time beside the form.
            btnShowConclusions.Click += (s, e) => { _recommendationPicker.Hide(); _conclusionPicker.Toggle(); };
            btnShowRecommendations.Click += (s, e) => { _conclusionPicker.Hide(); _recommendationPicker.Toggle(); };
            _conclusionPicker.ShownChanged += (s, e) => btnShowConclusions.Text = _conclusionPicker.Visible ? "隐藏结论" : "显示结论";
            _recommendationPicker.ShownChanged += (s, e) => btnShowRecommendations.Text = _recommendationPicker.Visible ? "隐藏建议" : "显示建议";
        }

        protected override bool HasRiskLevel => false;

        protected override string SignatureCaption => "报告医师签名";

        // ---- The conclusion part ----

        protected override Control[] CreateConclusionCards()
        {
            // The standard form's conclusion box, so everything that fills and prints it stays.
            TextBox conclusion = FinalConclusionBox;
            conclusion.Height = 84;
            btnShowConclusions = CreateSideButton("btnShowConclusions", "显示结论");
            TableLayoutPanel conclusionCard = PrintFormStyle.CreateCard(this.Font, "grpConclusion", CONCLUSION_TITLE,
                BoxWithButton("conclusion", conclusion, btnShowConclusions));

            txtRecommendations = new TextBox
            {
                Name = "txtRecommendations", Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 84
            };
            PrintFormStyle.StyleTextBox(txtRecommendations);
            txtRecommendations.TextChanged += (s, e) =>
            {
                if (!EventsSuspended) ReportData.Recommendations = txtRecommendations.Text;
            };
            btnShowRecommendations = CreateSideButton("btnShowRecommendations", "显示建议");
            TableLayoutPanel adviceCard = PrintFormStyle.CreateCard(this.Font, "grpRecommendations", ADVICE_TITLE,
                BoxWithButton("recommendations", txtRecommendations, btnShowRecommendations));

            // 操作人员 | 报告医师; the boxes go in once the 检查信息 fields exist (OnExamInfoBoxesCreated).
            signerFields = PrintFormStyle.CreateFieldGrid("signerFields", 1, 50, 50);
            TableLayoutPanel signerCard = PrintFormStyle.CreateCard(this.Font, "grpSigners", SIGNERS_TITLE, signerFields);
            signerCard.Margin = Padding.Empty;

            return new Control[] { conclusionCard, adviceCard, signerCard };
        }

        private static Button CreateSideButton(string name, string text)
        {
            Button button = new Button { Name = name, Text = text };
            PrintFormStyle.StyleButton(button);
            button.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            button.Margin = new Padding(12, 4, 0, 0);
            return button;
        }

        // A multiline box with its button to the right, at the top.
        private static TableLayoutPanel BoxWithButton(string name, TextBox box, Button button)
        {
            var panel = new TableLayoutPanel
            {
                Name = name, Dock = DockStyle.Fill, AutoSize = true,
                ColumnCount = 2, RowCount = 1, Margin = Padding.Empty
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(box, 0, 0);
            panel.Controls.Add(button, 1, 0);
            return panel;
        }

        // ---- 操作人员 and 报告医师 ----

        // Shown under 建议 instead of in the 检查信息 card.
        protected override bool ShowOnExamInfoCard(ExamInfoField key)
        {
            return key != ExamInfoField.Operator && key != ExamInfoField.Doctor;
        }

        // 操作人员签名 goes above the logged-in user's 报告医师签名.
        protected override bool ExtrasAboveSignature => true;

        // 操作人员签名 in the 检查信息 card, laid out like the signature under it: caption on the
        // left; picture, 选择操作人员 and the status on the right. The boxes exist by now.
        protected override Control CreateExamInfoExtras()
        {
            TextBox operatorBox = ExamInfoBox(ExamInfoField.Operator);
            if (operatorBox == null) return null;
            string caption = ExamInfoCaption(ExamInfoField.Operator) ?? "操作人员";
            _operatorPicker = new OperatorPicker(operatorBox, caption, image => ReportData.OperatorSignatureImage = image);

            var panel = new TableLayoutPanel
            {
                Name = "operatorSignature", Dock = DockStyle.Fill, AutoSize = true,
                ColumnCount = 2, RowCount = 3, Margin = new Padding(0, 4, 0, 0)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label label = PrintFormStyle.CreateCaption(caption + "签名:");
            label.Dock = DockStyle.None;
            label.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            label.Margin = new Padding(0, 6, 6, 0);
            panel.Controls.Add(label, 0, 0);
            panel.Controls.Add(_operatorPicker.Picture, 1, 0);
            panel.Controls.Add(_operatorPicker.SelectButton, 1, 1);
            panel.Controls.Add(_operatorPicker.Status, 1, 2);
            return panel;
        }

        protected override void OnExamInfoBoxesCreated()
        {
            // 操作人员 under 建议 shows the name; it is chosen with 选择操作人员 in the 检查信息
            // card, so the box is read-only. 报告医师 beside it is typed or filled from ENS.
            signerFields.SuspendLayout();
            TextBox operatorBox = ExamInfoBox(ExamInfoField.Operator);
            if (operatorBox != null)
            {
                operatorBox.ReadOnly = true;
                PrintFormStyle.AddField(signerFields, 0, 0, (ExamInfoCaption(ExamInfoField.Operator) ?? "操作人员") + ":", operatorBox);
            }
            TextBox doctorBox = ExamInfoBox(ExamInfoField.Doctor);
            if (doctorBox != null)
            {
                PrintFormStyle.AddField(signerFields, 1, 0, (ExamInfoCaption(ExamInfoField.Doctor) ?? "报告医师") + ":", doctorBox);
            }
            signerFields.ResumeLayout(true);
            _operatorPicker?.Sync();
        }
    }
}
