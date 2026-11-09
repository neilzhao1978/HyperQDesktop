using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using HyperQAnalysis.Printouts;

namespace PrintPlugin
{
    /// <summary>
    /// The print form (报告打印) of the Sprint_WH report format, the 武汉 customer's own
    /// (SprintWHReportFactory; template Templates\Sprint_WH_template.xlsx, layout
    /// StressReportTemplate.SprintWH). It is the standard form with the conclusion part of the
    /// customer's dialog (the zhulihua branch) in place of the ST and 心肌缺血程度 cards:
    ///
    ///   1、ECG运动负荷试验检测结论   free text, no 阳性 / 阴性 / 可疑阳性 choice   (sheet A26)
    ///   2、高频QRS运动负荷试验检测结论 free text + 显示结论 (suggestions other than 检查建议) (A28)
    ///   3、建议                       free text + 显示建议 (the 检查建议 suggestions)      (A30)
    ///   操作人员 / 报告医师            the 操作人员 picked from the launcher's users (F31), the
    ///                                 报告医师 typed or filled from ENS (J31)
    ///
    /// There is no 心肌缺血程度 choice, so nothing writes a risk line into the conclusion.
    ///
    /// Signatures, in the right column: first 操作人员签名, whose 选择操作人员 button picks a
    /// launcher user (OperatorPicker), whose own signature image prints at 操作人员 (the name
    /// when that user has none); under it 报告医师签名, the logged-in user's, which prints at
    /// 报告医师 after 确认签名 as in the standard form.
    /// </summary>
    public class MedicalAnalysisFormWH : MedicalAnalysisForm
    {
        private const string ECG_TITLE = "1、ECG运动负荷试验检测结论";
        private const string QRS_TITLE = "2、高频QRS运动负荷试验检测结论";
        private const string ADVICE_TITLE = "3、建议";
        private const string SIGNERS_TITLE = "操作人员与报告医师";
        // The suggestion type that goes into 3、建议; every other type is a conclusion.
        private const string RECOMMENDATION_TYPE = "检查建议";

        // Built in CreateConclusionCards, which the base constructor calls before this
        // constructor's body runs.
        private TextBox txtRecommendations;
        private Button btnShowConclusions;
        private Button btnShowRecommendations;
        private TableLayoutPanel signerFields;
        private SuggestionPicker _conclusionPicker;
        private SuggestionPicker _recommendationPicker;
        private OperatorPicker _operatorPicker;

        public MedicalAnalysisFormWH(PrintForm hostPrintForm, IStressReportFactory reportFactory)
            : base(hostPrintForm, reportFactory)
        {
            this.Name = "MedicalAnalysisFormWH";

            _conclusionPicker = new SuggestionPicker(this, FinalConclusionBox, SuggestionCatalog.STRESS, "结论",
                type => !string.Equals(type, RECOMMENDATION_TYPE, StringComparison.Ordinal));
            _recommendationPicker = new SuggestionPicker(this, txtRecommendations, SuggestionCatalog.STRESS, "建议",
                type => string.Equals(type, RECOMMENDATION_TYPE, StringComparison.Ordinal));
            // One list at a time beside the form.
            btnShowConclusions.Click += (s, e) => { _recommendationPicker.Hide(); _conclusionPicker.Toggle(); };
            btnShowRecommendations.Click += (s, e) => { _conclusionPicker.Hide(); _recommendationPicker.Toggle(); };
            _conclusionPicker.ShownChanged += (s, e) => btnShowConclusions.Text = _conclusionPicker.Visible ? "隐藏结论" : "显示结论";
            _recommendationPicker.ShownChanged += (s, e) => btnShowRecommendations.Text = _recommendationPicker.Visible ? "隐藏建议" : "显示建议";
        }

        protected override bool HasStResultChoice => false;

        protected override bool HasRiskLevel => false;

        protected override string SignatureCardTitle => "报告医师签名";

        // ---- The conclusion part ----

        protected override Control[] CreateConclusionCards()
        {
            // The standard form's boxes, so everything that fills and prints them stays as it is.
            TextBox ecg = StConclusionBox;
            ecg.Height = 52;
            TableLayoutPanel ecgCard = PrintFormStyle.CreateCard(this.Font, "grpEcgConclusion", ECG_TITLE,
                PrintFormStyle.CreateStack("ecgConclusion", ecg));

            btnShowConclusions = CreateSideButton("btnShowConclusions", "显示结论");
            TableLayoutPanel qrsCard = PrintFormStyle.CreateCard(this.Font, "grpQrsConclusion", QRS_TITLE,
                BoxWithButton("qrsConclusion", FinalConclusionBox, btnShowConclusions));

            txtRecommendations = new TextBox
            {
                Name = "txtRecommendations", Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 52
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

            return new Control[] { ecgCard, qrsCard, adviceCard, signerCard };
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

        protected override void OnFormDataLoaded(bool fromReport)
        {
            // A saved report brings its 建议; a fresh one starts empty.
            if (!fromReport) ReportData.Recommendations = string.Empty;
            SetTextSilently(txtRecommendations, ReportData.Recommendations ?? string.Empty);
            // The data may have been replaced by the saved report's: the operator's signature again.
            _operatorPicker?.Sync();
        }

        // ---- 操作人员 and 报告医师 ----

        // Shown under 建议 instead of in the 检查信息 card.
        protected override bool ShowOnExamInfoCard(ExamInfoField key)
        {
            return key != ExamInfoField.Operator && key != ExamInfoField.Doctor;
        }

        protected override void OnExamInfoBoxesCreated()
        {
            string operatorCaption = ExamInfoCaption(ExamInfoField.Operator) ?? "操作人员";
            // 操作人员 under 建议 shows the name; it is chosen with 选择操作人员 in the 操作人员签名
            // card, so the box is read-only. 报告医师 beside it is typed or filled from ENS.
            TextBox operatorBox = ExamInfoBox(ExamInfoField.Operator);
            if (operatorBox != null)
            {
                operatorBox.ReadOnly = true;
                PrintFormStyle.AddField(signerFields, 0, 0, operatorCaption + ":", operatorBox);
            }
            TextBox doctorBox = ExamInfoBox(ExamInfoField.Doctor);
            if (doctorBox != null)
            {
                PrintFormStyle.AddField(signerFields, 1, 0, (ExamInfoCaption(ExamInfoField.Doctor) ?? "报告医师") + ":", doctorBox);
            }
            if (operatorBox == null) return;

            // 操作人员签名 in the right column, above the logged-in user's 报告医师签名.
            _operatorPicker = new OperatorPicker(operatorBox, operatorCaption, image => ReportData.OperatorSignatureImage = image);
            Control content = PrintFormStyle.CreateStack("operatorSignature",
                _operatorPicker.Picture, _operatorPicker.SelectButton, _operatorPicker.Status);
            AddExamInfoColumnCard(PrintFormStyle.CreateCard(this.Font, "grpOperatorSignature", operatorCaption + "签名", content),
                aboveSignature: true);
            _operatorPicker.Sync();
        }
    }
}
