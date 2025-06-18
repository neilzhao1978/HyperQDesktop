namespace BspUniform1
{
    partial class AcdResultForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textBoxExerciseHeartConclution = new System.Windows.Forms.TextBox();
            this.groupBoxCV = new System.Windows.Forms.GroupBox();
            this.textBoxSpecialWvLeadName = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.groupBoxST = new System.Windows.Forms.GroupBox();
            this.radioButtonStSemiP = new System.Windows.Forms.RadioButton();
            this.radioButtonStN = new System.Windows.Forms.RadioButton();
            this.radioButtonStP = new System.Windows.Forms.RadioButton();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.printResult = new System.Windows.Forms.Button();
            this.textBoxAge = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.textBoxGender = new System.Windows.Forms.TextBox();
            this.labelPercentageOfBlock = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.指标 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.I = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.II = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.III = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aVR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aVL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aVF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.V1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.V2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.V3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.V4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.V5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.V6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelAiResult = new System.Windows.Forms.Label();
            this.labelExerciseTime = new System.Windows.Forms.Label();
            this.textBoxDiagnosis = new System.Windows.Forms.TextBox();
            this.textBoxExerciseDuration = new System.Windows.Forms.TextBox();
            this.textBoxQRSDuration = new System.Windows.Forms.TextBox();
            this.labelMaxVoltage = new System.Windows.Forms.Label();
            this.labelQrsTime = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelFirstPageMain = new System.Windows.Forms.Panel();
            this.panelForPageOneInput = new System.Windows.Forms.Panel();
            this.textBoxMaxOutputPower = new System.Windows.Forms.TextBox();
            this.textBoxRestHr = new System.Windows.Forms.TextBox();
            this.textBoxHrPercent = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxMaxHr = new System.Windows.Forms.TextBox();
            this.labelMaxHr = new System.Windows.Forms.Label();
            this.textBoxTargetHr = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.acdResultBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label22 = new System.Windows.Forms.Label();
            this.textBoxMedicineIn48H = new System.Windows.Forms.TextBox();
            this.radioButtonNarrowOther = new System.Windows.Forms.RadioButton();
            this.label17 = new System.Windows.Forms.Label();
            this.radioButtonNarrowLess25 = new System.Windows.Forms.RadioButton();
            this.radioButtonNarrow25to75 = new System.Windows.Forms.RadioButton();
            this.radioButtonNarrowBig75 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.groupBoxCV.SuspendLayout();
            this.groupBoxST.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panelFirstPageMain.SuspendLayout();
            this.panelForPageOneInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.acdResultBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "姓名：";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(67, 23);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(141, 20);
            this.textBoxName.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(543, 721);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(72, 25);
            this.button1.TabIndex = 6;
            this.button1.Text = "关闭";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBoxExerciseHeartConclution
            // 
            this.textBoxExerciseHeartConclution.AutoCompleteCustomSource.AddRange(new string[] {
            "1. 阴性",
            "2. 阳性",
            "3. 疑似阳性"});
            this.textBoxExerciseHeartConclution.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.textBoxExerciseHeartConclution.Location = new System.Drawing.Point(6, 55);
            this.textBoxExerciseHeartConclution.Multiline = true;
            this.textBoxExerciseHeartConclution.Name = "textBoxExerciseHeartConclution";
            this.textBoxExerciseHeartConclution.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxExerciseHeartConclution.Size = new System.Drawing.Size(606, 55);
            this.textBoxExerciseHeartConclution.TabIndex = 6;
            this.textBoxExerciseHeartConclution.TextChanged += new System.EventHandler(this.textBoxExerciseHeartConclution_TextChanged);
            this.textBoxExerciseHeartConclution.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxExerciseHeartConclution_KeyDown);
            // 
            // groupBoxCV
            // 
            this.groupBoxCV.Controls.Add(this.radioButton1);
            this.groupBoxCV.Controls.Add(this.radioButtonNarrowOther);
            this.groupBoxCV.Controls.Add(this.label17);
            this.groupBoxCV.Controls.Add(this.radioButtonNarrowLess25);
            this.groupBoxCV.Controls.Add(this.radioButtonNarrow25to75);
            this.groupBoxCV.Controls.Add(this.radioButtonNarrowBig75);
            this.groupBoxCV.Controls.Add(this.textBoxSpecialWvLeadName);
            this.groupBoxCV.Controls.Add(this.label27);
            this.groupBoxCV.Location = new System.Drawing.Point(10, 544);
            this.groupBoxCV.Name = "groupBoxCV";
            this.groupBoxCV.Size = new System.Drawing.Size(620, 89);
            this.groupBoxCV.TabIndex = 112;
            this.groupBoxCV.TabStop = false;
            this.groupBoxCV.Text = "高频QRS心肌缺血数据分析";
            // 
            // textBoxSpecialWvLeadName
            // 
            this.textBoxSpecialWvLeadName.Location = new System.Drawing.Point(151, 27);
            this.textBoxSpecialWvLeadName.Name = "textBoxSpecialWvLeadName";
            this.textBoxSpecialWvLeadName.Size = new System.Drawing.Size(393, 20);
            this.textBoxSpecialWvLeadName.TabIndex = 102;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(8, 30);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(90, 13);
            this.label27.TabIndex = 103;
            this.label27.Text = "阳性/临界导联: ";
            // 
            // groupBoxST
            // 
            this.groupBoxST.Controls.Add(this.textBoxExerciseHeartConclution);
            this.groupBoxST.Controls.Add(this.radioButtonStSemiP);
            this.groupBoxST.Controls.Add(this.radioButtonStN);
            this.groupBoxST.Controls.Add(this.radioButtonStP);
            this.groupBoxST.Controls.Add(this.textBox1);
            this.groupBoxST.Location = new System.Drawing.Point(6, 413);
            this.groupBoxST.Name = "groupBoxST";
            this.groupBoxST.Size = new System.Drawing.Size(624, 117);
            this.groupBoxST.TabIndex = 111;
            this.groupBoxST.TabStop = false;
            this.groupBoxST.Text = "运动负荷ST段心肌缺血数据分析";
            // 
            // radioButtonStSemiP
            // 
            this.radioButtonStSemiP.AutoSize = true;
            this.radioButtonStSemiP.Location = new System.Drawing.Point(157, 32);
            this.radioButtonStSemiP.Name = "radioButtonStSemiP";
            this.radioButtonStSemiP.Size = new System.Drawing.Size(73, 17);
            this.radioButtonStSemiP.TabIndex = 118;
            this.radioButtonStSemiP.Text = "可疑阳性";
            this.radioButtonStSemiP.UseVisualStyleBackColor = true;
            this.radioButtonStSemiP.CheckedChanged += new System.EventHandler(this.radioButtonStSemiP_CheckedChanged);
            // 
            // radioButtonStN
            // 
            this.radioButtonStN.AutoSize = true;
            this.radioButtonStN.Location = new System.Drawing.Point(19, 32);
            this.radioButtonStN.Name = "radioButtonStN";
            this.radioButtonStN.Size = new System.Drawing.Size(49, 17);
            this.radioButtonStN.TabIndex = 115;
            this.radioButtonStN.Text = "阴性";
            this.radioButtonStN.UseVisualStyleBackColor = true;
            this.radioButtonStN.CheckedChanged += new System.EventHandler(this.radioButtonStN_CheckedChanged);
            // 
            // radioButtonStP
            // 
            this.radioButtonStP.AutoSize = true;
            this.radioButtonStP.Location = new System.Drawing.Point(86, 32);
            this.radioButtonStP.Name = "radioButtonStP";
            this.radioButtonStP.Size = new System.Drawing.Size(49, 17);
            this.radioButtonStP.TabIndex = 116;
            this.radioButtonStP.Text = "阳性";
            this.radioButtonStP.UseVisualStyleBackColor = true;
            this.radioButtonStP.CheckedChanged += new System.EventHandler(this.radioButtonStP_CheckedChanged);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(-187, 460);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(78, 20);
            this.textBox1.TabIndex = 117;
            this.textBox1.Text = "V1, V2, V3";
            // 
            // printResult
            // 
            this.printResult.Location = new System.Drawing.Point(389, 721);
            this.printResult.Name = "printResult";
            this.printResult.Size = new System.Drawing.Size(133, 25);
            this.printResult.TabIndex = 32;
            this.printResult.Text = "打印";
            this.printResult.UseVisualStyleBackColor = true;
            this.printResult.Click += new System.EventHandler(this.buttonPrint_Click);
            // 
            // textBoxAge
            // 
            this.textBoxAge.Location = new System.Drawing.Point(282, 23);
            this.textBoxAge.Name = "textBoxAge";
            this.textBoxAge.Size = new System.Drawing.Size(37, 20);
            this.textBoxAge.TabIndex = 36;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(227, 27);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 13);
            this.label7.TabIndex = 35;
            this.label7.Text = "年龄：";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(351, 27);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(43, 13);
            this.label11.TabIndex = 37;
            this.label11.Text = "性别：";
            // 
            // textBoxGender
            // 
            this.textBoxGender.Location = new System.Drawing.Point(400, 22);
            this.textBoxGender.Name = "textBoxGender";
            this.textBoxGender.Size = new System.Drawing.Size(31, 20);
            this.textBoxGender.TabIndex = 38;
            // 
            // labelPercentageOfBlock
            // 
            this.labelPercentageOfBlock.Location = new System.Drawing.Point(0, 0);
            this.labelPercentageOfBlock.Name = "labelPercentageOfBlock";
            this.labelPercentageOfBlock.Size = new System.Drawing.Size(100, 23);
            this.labelPercentageOfBlock.TabIndex = 0;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(0, 0);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(100, 23);
            this.progressBar1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.指标,
            this.I,
            this.II,
            this.III,
            this.aVR,
            this.aVL,
            this.aVF,
            this.V1,
            this.V2,
            this.V3,
            this.V4,
            this.V5,
            this.V6});
            this.dataGridView1.Location = new System.Drawing.Point(6, 120);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(624, 287);
            this.dataGridView1.TabIndex = 8;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // 指标
            // 
            this.指标.DataPropertyName = "name";
            this.指标.HeaderText = "指标";
            this.指标.Name = "指标";
            this.指标.ReadOnly = true;
            // 
            // I
            // 
            this.I.DataPropertyName = "IValue";
            this.I.HeaderText = "I";
            this.I.Name = "I";
            this.I.ReadOnly = true;
            this.I.Width = 40;
            // 
            // II
            // 
            this.II.DataPropertyName = "IiValue";
            this.II.HeaderText = "II";
            this.II.Name = "II";
            this.II.ReadOnly = true;
            this.II.Width = 40;
            // 
            // III
            // 
            this.III.DataPropertyName = "IiiValue";
            this.III.HeaderText = "III";
            this.III.Name = "III";
            this.III.ReadOnly = true;
            this.III.Width = 40;
            // 
            // aVR
            // 
            this.aVR.DataPropertyName = "AvrValue";
            this.aVR.HeaderText = "aVR";
            this.aVR.Name = "aVR";
            this.aVR.ReadOnly = true;
            this.aVR.Width = 40;
            // 
            // aVL
            // 
            this.aVL.DataPropertyName = "AvlValue";
            this.aVL.HeaderText = "aVL";
            this.aVL.Name = "aVL";
            this.aVL.ReadOnly = true;
            this.aVL.Width = 40;
            // 
            // aVF
            // 
            this.aVF.DataPropertyName = "AvfValue";
            this.aVF.HeaderText = "aVF";
            this.aVF.Name = "aVF";
            this.aVF.ReadOnly = true;
            this.aVF.Width = 40;
            // 
            // V1
            // 
            this.V1.DataPropertyName = "V1Value";
            this.V1.HeaderText = "V1";
            this.V1.Name = "V1";
            this.V1.ReadOnly = true;
            this.V1.Width = 40;
            // 
            // V2
            // 
            this.V2.DataPropertyName = "V2Value";
            this.V2.HeaderText = "V2";
            this.V2.Name = "V2";
            this.V2.ReadOnly = true;
            this.V2.Width = 40;
            // 
            // V3
            // 
            this.V3.DataPropertyName = "V3Value";
            this.V3.HeaderText = "V3";
            this.V3.Name = "V3";
            this.V3.ReadOnly = true;
            this.V3.Width = 40;
            // 
            // V4
            // 
            this.V4.DataPropertyName = "V4Value";
            this.V4.HeaderText = "V4";
            this.V4.Name = "V4";
            this.V4.ReadOnly = true;
            this.V4.Width = 40;
            // 
            // V5
            // 
            this.V5.DataPropertyName = "V5Value";
            this.V5.HeaderText = "V5";
            this.V5.Name = "V5";
            this.V5.ReadOnly = true;
            this.V5.Width = 40;
            // 
            // V6
            // 
            this.V6.DataPropertyName = "V6Value";
            this.V6.HeaderText = "V6";
            this.V6.Name = "V6";
            this.V6.ReadOnly = true;
            this.V6.Width = 40;
            // 
            // labelAiResult
            // 
            this.labelAiResult.AutoSize = true;
            this.labelAiResult.Location = new System.Drawing.Point(108, 647);
            this.labelAiResult.Name = "labelAiResult";
            this.labelAiResult.Size = new System.Drawing.Size(41, 12);
            this.labelAiResult.TabIndex = 4;
            this.labelAiResult.Text = "结论：";
            this.labelAiResult.Visible = false;
            // 
            // labelExerciseTime
            // 
            this.labelExerciseTime.AutoSize = true;
            this.labelExerciseTime.Location = new System.Drawing.Point(423, 50);
            this.labelExerciseTime.Name = "labelExerciseTime";
            this.labelExerciseTime.Size = new System.Drawing.Size(89, 13);
            this.labelExerciseTime.TabIndex = 21;
            this.labelExerciseTime.Text = "运动时长(min)：";
            // 
            // textBoxDiagnosis
            // 
            this.textBoxDiagnosis.Location = new System.Drawing.Point(155, 697);
            this.textBoxDiagnosis.Multiline = true;
            this.textBoxDiagnosis.Name = "textBoxDiagnosis";
            this.textBoxDiagnosis.Size = new System.Drawing.Size(462, 45);
            this.textBoxDiagnosis.TabIndex = 5;
            // 
            // textBoxExerciseDuration
            // 
            this.textBoxExerciseDuration.Location = new System.Drawing.Point(518, 43);
            this.textBoxExerciseDuration.Name = "textBoxExerciseDuration";
            this.textBoxExerciseDuration.Size = new System.Drawing.Size(86, 20);
            this.textBoxExerciseDuration.TabIndex = 29;
            // 
            // textBoxQRSDuration
            // 
            this.textBoxQRSDuration.Location = new System.Drawing.Point(321, 43);
            this.textBoxQRSDuration.Name = "textBoxQRSDuration";
            this.textBoxQRSDuration.Size = new System.Drawing.Size(86, 20);
            this.textBoxQRSDuration.TabIndex = 30;
            // 
            // labelMaxVoltage
            // 
            this.labelMaxVoltage.AutoSize = true;
            this.labelMaxVoltage.Location = new System.Drawing.Point(426, 18);
            this.labelMaxVoltage.Name = "labelMaxVoltage";
            this.labelMaxVoltage.Size = new System.Drawing.Size(86, 13);
            this.labelMaxVoltage.TabIndex = 31;
            this.labelMaxVoltage.Text = "最大电压(uV)：";
            // 
            // labelQrsTime
            // 
            this.labelQrsTime.AutoSize = true;
            this.labelQrsTime.Location = new System.Drawing.Point(225, 50);
            this.labelQrsTime.Name = "labelQrsTime";
            this.labelQrsTime.Size = new System.Drawing.Size(90, 13);
            this.labelQrsTime.TabIndex = 32;
            this.labelQrsTime.Text = "高频QRS时限：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(36, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 36;
            this.label2.Text = "静息心率：";
            // 
            // panelFirstPageMain
            // 
            this.panelFirstPageMain.Controls.Add(this.groupBoxCV);
            this.panelFirstPageMain.Controls.Add(this.textBoxMedicineIn48H);
            this.panelFirstPageMain.Controls.Add(this.label22);
            this.panelFirstPageMain.Controls.Add(this.dataGridView1);
            this.panelFirstPageMain.Controls.Add(this.panelForPageOneInput);
            this.panelFirstPageMain.Controls.Add(this.groupBoxST);
            this.panelFirstPageMain.Location = new System.Drawing.Point(2, 55);
            this.panelFirstPageMain.Name = "panelFirstPageMain";
            this.panelFirstPageMain.Size = new System.Drawing.Size(635, 645);
            this.panelFirstPageMain.TabIndex = 26;
            // 
            // panelForPageOneInput
            // 
            this.panelForPageOneInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelForPageOneInput.Controls.Add(this.textBoxMaxOutputPower);
            this.panelForPageOneInput.Controls.Add(this.textBoxRestHr);
            this.panelForPageOneInput.Controls.Add(this.textBoxExerciseDuration);
            this.panelForPageOneInput.Controls.Add(this.labelExerciseTime);
            this.panelForPageOneInput.Controls.Add(this.textBoxHrPercent);
            this.panelForPageOneInput.Controls.Add(this.label5);
            this.panelForPageOneInput.Controls.Add(this.label2);
            this.panelForPageOneInput.Controls.Add(this.labelQrsTime);
            this.panelForPageOneInput.Controls.Add(this.labelMaxVoltage);
            this.panelForPageOneInput.Controls.Add(this.textBoxQRSDuration);
            this.panelForPageOneInput.Controls.Add(this.textBoxMaxHr);
            this.panelForPageOneInput.Controls.Add(this.textBoxDiagnosis);
            this.panelForPageOneInput.Controls.Add(this.labelMaxHr);
            this.panelForPageOneInput.Location = new System.Drawing.Point(0, 29);
            this.panelForPageOneInput.Name = "panelForPageOneInput";
            this.panelForPageOneInput.Size = new System.Drawing.Size(630, 85);
            this.panelForPageOneInput.TabIndex = 52;
            // 
            // textBoxMaxOutputPower
            // 
            this.textBoxMaxOutputPower.Location = new System.Drawing.Point(519, 11);
            this.textBoxMaxOutputPower.Name = "textBoxMaxOutputPower";
            this.textBoxMaxOutputPower.Size = new System.Drawing.Size(86, 20);
            this.textBoxMaxOutputPower.TabIndex = 28;
            // 
            // textBoxRestHr
            // 
            this.textBoxRestHr.Location = new System.Drawing.Point(118, 43);
            this.textBoxRestHr.Name = "textBoxRestHr";
            this.textBoxRestHr.Size = new System.Drawing.Size(86, 20);
            this.textBoxRestHr.TabIndex = 37;
            // 
            // textBoxHrPercent
            // 
            this.textBoxHrPercent.Location = new System.Drawing.Point(321, 11);
            this.textBoxHrPercent.Name = "textBoxHrPercent";
            this.textBoxHrPercent.Size = new System.Drawing.Size(86, 20);
            this.textBoxHrPercent.TabIndex = 49;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(36, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 42;
            this.label5.Text = "最大心率：";
            // 
            // textBoxMaxHr
            // 
            this.textBoxMaxHr.Location = new System.Drawing.Point(119, 11);
            this.textBoxMaxHr.Name = "textBoxMaxHr";
            this.textBoxMaxHr.Size = new System.Drawing.Size(86, 20);
            this.textBoxMaxHr.TabIndex = 27;
            // 
            // labelMaxHr
            // 
            this.labelMaxHr.AutoSize = true;
            this.labelMaxHr.Location = new System.Drawing.Point(226, 18);
            this.labelMaxHr.Name = "labelMaxHr";
            this.labelMaxHr.Size = new System.Drawing.Size(91, 13);
            this.labelMaxHr.TabIndex = 9;
            this.labelMaxHr.Text = "最大心率比值：";
            // 
            // textBoxTargetHr
            // 
            this.textBoxTargetHr.Location = new System.Drawing.Point(522, 23);
            this.textBoxTargetHr.Name = "textBoxTargetHr";
            this.textBoxTargetHr.Size = new System.Drawing.Size(50, 20);
            this.textBoxTargetHr.TabIndex = 40;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(451, 26);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(67, 13);
            this.label16.TabIndex = 39;
            this.label16.Text = "目标心率：";
            // 
            // acdResultBindingSource
            // 
            this.acdResultBindingSource.DataSource = typeof(BspUniform1.bspFileFormat.AcdResult);
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(3, 7);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(115, 13);
            this.label22.TabIndex = 6;
            this.label22.Text = "48小时内用药名称：";
            // 
            // textBoxMedicineIn48H
            // 
            this.textBoxMedicineIn48H.Location = new System.Drawing.Point(119, 3);
            this.textBoxMedicineIn48H.Name = "textBoxMedicineIn48H";
            this.textBoxMedicineIn48H.Size = new System.Drawing.Size(511, 20);
            this.textBoxMedicineIn48H.TabIndex = 7;
            // 
            // radioButtonNarrowOther
            // 
            this.radioButtonNarrowOther.AutoSize = true;
            this.radioButtonNarrowOther.Location = new System.Drawing.Point(394, 53);
            this.radioButtonNarrowOther.Name = "radioButtonNarrowOther";
            this.radioButtonNarrowOther.Size = new System.Drawing.Size(61, 17);
            this.radioButtonNarrowOther.TabIndex = 109;
            this.radioButtonNarrowOther.Text = "高风险";
            this.radioButtonNarrowOther.UseVisualStyleBackColor = true;
            this.radioButtonNarrowOther.CheckedChanged += new System.EventHandler(this.radioButtonNarrowOther_CheckedChanged);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(6, 57);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(139, 13);
            this.label17.TabIndex = 105;
            this.label17.Text = "心肌细胞缺血风险等级：";
            // 
            // radioButtonNarrowLess25
            // 
            this.radioButtonNarrowLess25.AutoSize = true;
            this.radioButtonNarrowLess25.Location = new System.Drawing.Point(151, 53);
            this.radioButtonNarrowLess25.Name = "radioButtonNarrowLess25";
            this.radioButtonNarrowLess25.Size = new System.Drawing.Size(61, 17);
            this.radioButtonNarrowLess25.TabIndex = 106;
            this.radioButtonNarrowLess25.Text = "低风险";
            this.radioButtonNarrowLess25.UseVisualStyleBackColor = true;
            this.radioButtonNarrowLess25.CheckedChanged += new System.EventHandler(this.radioButtonNarrowLess25_CheckedChanged);
            // 
            // radioButtonNarrow25to75
            // 
            this.radioButtonNarrow25to75.AutoSize = true;
            this.radioButtonNarrow25to75.Location = new System.Drawing.Point(228, 53);
            this.radioButtonNarrow25to75.Name = "radioButtonNarrow25to75";
            this.radioButtonNarrow25to75.Size = new System.Drawing.Size(73, 17);
            this.radioButtonNarrow25to75.TabIndex = 107;
            this.radioButtonNarrow25to75.Text = "存在风险";
            this.radioButtonNarrow25to75.UseVisualStyleBackColor = true;
            this.radioButtonNarrow25to75.CheckedChanged += new System.EventHandler(this.radioButtonNarrow25to75_CheckedChanged);
            // 
            // radioButtonNarrowBig75
            // 
            this.radioButtonNarrowBig75.AutoSize = true;
            this.radioButtonNarrowBig75.Location = new System.Drawing.Point(317, 53);
            this.radioButtonNarrowBig75.Name = "radioButtonNarrowBig75";
            this.radioButtonNarrowBig75.Size = new System.Drawing.Size(61, 17);
            this.radioButtonNarrowBig75.TabIndex = 108;
            this.radioButtonNarrowBig75.Text = "中风险";
            this.radioButtonNarrowBig75.UseVisualStyleBackColor = true;
            this.radioButtonNarrowBig75.CheckedChanged += new System.EventHandler(this.radioButtonNarrowBig75_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(471, 51);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(73, 17);
            this.radioButton1.TabIndex = 110;
            this.radioButton1.Text = "极高风险";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // AcdResultForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(640, 759);
            this.Controls.Add(this.textBoxTargetHr);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.textBoxGender);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.textBoxAge);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.printResult);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panelFirstPageMain);
            this.MaximizeBox = false;
            this.Name = "AcdResultForm";
            this.ShowIcon = false;
            this.Text = "数据显示";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AcdResultForm_FormClosing);
            this.Load += new System.EventHandler(this.AcdResultForm_Load);
            this.VisibleChanged += new System.EventHandler(this.AcdResultForm_VisibleChanged);
            this.groupBoxCV.ResumeLayout(false);
            this.groupBoxCV.PerformLayout();
            this.groupBoxST.ResumeLayout(false);
            this.groupBoxST.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panelFirstPageMain.ResumeLayout(false);
            this.panelFirstPageMain.PerformLayout();
            this.panelForPageOneInput.ResumeLayout(false);
            this.panelForPageOneInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.acdResultBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBoxExerciseHeartConclution;
        private System.Windows.Forms.Button printResult;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox textBoxSpecialWvLeadName;
        private System.Windows.Forms.GroupBox groupBoxST;
        private System.Windows.Forms.GroupBox groupBoxCV;
        private System.Windows.Forms.TextBox textBoxAge;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBoxGender;
        private System.Windows.Forms.RadioButton radioButtonStN;
        private System.Windows.Forms.RadioButton radioButtonStP;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn 指标;
        private System.Windows.Forms.DataGridViewTextBoxColumn I;
        private System.Windows.Forms.DataGridViewTextBoxColumn II;
        private System.Windows.Forms.DataGridViewTextBoxColumn III;
        private System.Windows.Forms.DataGridViewTextBoxColumn aVR;
        private System.Windows.Forms.DataGridViewTextBoxColumn aVL;
        private System.Windows.Forms.DataGridViewTextBoxColumn aVF;
        private System.Windows.Forms.DataGridViewTextBoxColumn V1;
        private System.Windows.Forms.DataGridViewTextBoxColumn V2;
        private System.Windows.Forms.DataGridViewTextBoxColumn V3;
        private System.Windows.Forms.DataGridViewTextBoxColumn V4;
        private System.Windows.Forms.DataGridViewTextBoxColumn V5;
        private System.Windows.Forms.DataGridViewTextBoxColumn V6;
        private System.Windows.Forms.Label labelAiResult;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label labelPercentageOfBlock;
        private System.Windows.Forms.Label labelExerciseTime;
        private System.Windows.Forms.TextBox textBoxDiagnosis;
        private System.Windows.Forms.TextBox textBoxExerciseDuration;
        private System.Windows.Forms.TextBox textBoxQRSDuration;
        private System.Windows.Forms.Label labelMaxVoltage;
        private System.Windows.Forms.Label labelQrsTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelFirstPageMain;
        private System.Windows.Forms.Panel panelForPageOneInput;
        private System.Windows.Forms.TextBox textBoxMaxOutputPower;
        private System.Windows.Forms.TextBox textBoxRestHr;
        private System.Windows.Forms.BindingSource acdResultBindingSource;
        private System.Windows.Forms.TextBox textBoxTargetHr;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.RadioButton radioButtonStSemiP;
        private System.Windows.Forms.TextBox textBoxHrPercent;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxMaxHr;
        private System.Windows.Forms.Label labelMaxHr;
        private System.Windows.Forms.TextBox textBoxMedicineIn48H;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.RadioButton radioButtonNarrowOther;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.RadioButton radioButtonNarrowLess25;
        private System.Windows.Forms.RadioButton radioButtonNarrow25to75;
        private System.Windows.Forms.RadioButton radioButtonNarrowBig75;
        private System.Windows.Forms.RadioButton radioButton1;
    }
}