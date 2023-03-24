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
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelPercentageOfBlock = new System.Windows.Forms.Label();
            this.textBoxDiagnosis = new System.Windows.Forms.TextBox();
            this.labelAiResult = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.printHyperQTrends = new System.Windows.Forms.Button();
            this.labelMaxHr = new System.Windows.Forms.Label();
            this.labelExerciseTime = new System.Windows.Forms.Label();
            this.labelLeadSituation = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelRestDifferOf12Leads = new System.Windows.Forms.Label();
            this.labelRestAverageOfChest = new System.Windows.Forms.Label();
            this.restAverageOf12Leads = new System.Windows.Forms.TextBox();
            this.restAverageOfLimb = new System.Windows.Forms.TextBox();
            this.restAverageOfChest = new System.Windows.Forms.TextBox();
            this.restDifferOf12Leads = new System.Windows.Forms.TextBox();
            this.labelRestAverageOfLimb = new System.Windows.Forms.Label();
            this.labelRestAverageOf12Leads = new System.Windows.Forms.Label();
            this.AnnCorrectBtn = new System.Windows.Forms.Button();
            this.textBoxConclution = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.labelQrsTime = new System.Windows.Forms.Label();
            this.labelMaxVoltage = new System.Windows.Forms.Label();
            this.textBoxQRSDuration = new System.Windows.Forms.TextBox();
            this.textBoxExerciseDuration = new System.Windows.Forms.TextBox();
            this.textBoxMaxOutputPower = new System.Windows.Forms.TextBox();
            this.textBoxTargetHr = new System.Windows.Forms.TextBox();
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxMyocardialIschemiaLeveal = new System.Windows.Forms.TextBox();
            this.textBoxmyocardialIschemiaPositionLeveal = new System.Windows.Forms.TextBox();
            this.textBoxCoronaryStenosis = new System.Windows.Forms.TextBox();
            this.textBoxExerciseHeartConclution = new System.Windows.Forms.TextBox();
            this.textBoxPastHeartConclution = new System.Windows.Forms.TextBox();
            this.buttonPreStep = new System.Windows.Forms.Button();
            this.buttonNextStep = new System.Windows.Forms.Button();
            this.printResult = new System.Windows.Forms.Button();
            this.save = new System.Windows.Forms.Button();
            this.needHyperTrends = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // progressBar1
            // 
            this.progressBar1.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.progressBar1.Location = new System.Drawing.Point(154, 380);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(346, 23);
            this.progressBar1.TabIndex = 0;
            this.progressBar1.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "姓名：";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(67, 21);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(260, 21);
            this.textBoxName.TabIndex = 2;
            // 
            // labelPercentageOfBlock
            // 
            this.labelPercentageOfBlock.AutoSize = true;
            this.labelPercentageOfBlock.Location = new System.Drawing.Point(12, 391);
            this.labelPercentageOfBlock.Name = "labelPercentageOfBlock";
            this.labelPercentageOfBlock.Size = new System.Drawing.Size(137, 12);
            this.labelPercentageOfBlock.TabIndex = 3;
            this.labelPercentageOfBlock.Text = "血管堵塞程度(AI估算)：";
            this.labelPercentageOfBlock.Visible = false;
            // 
            // textBoxDiagnosis
            // 
            this.textBoxDiagnosis.Location = new System.Drawing.Point(154, 409);
            this.textBoxDiagnosis.Multiline = true;
            this.textBoxDiagnosis.Name = "textBoxDiagnosis";
            this.textBoxDiagnosis.Size = new System.Drawing.Size(462, 52);
            this.textBoxDiagnosis.TabIndex = 5;
            this.textBoxDiagnosis.Visible = false;
            // 
            // labelAiResult
            // 
            this.labelAiResult.AutoSize = true;
            this.labelAiResult.Location = new System.Drawing.Point(14, 434);
            this.labelAiResult.Name = "labelAiResult";
            this.labelAiResult.Size = new System.Drawing.Size(125, 12);
            this.labelAiResult.TabIndex = 4;
            this.labelAiResult.Text = "冠脉狭窄AI诊断结果：";
            this.labelAiResult.Visible = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(519, 620);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 6;
            this.button1.Text = "关闭";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // printHyperQTrends
            // 
            this.printHyperQTrends.Location = new System.Drawing.Point(16, 591);
            this.printHyperQTrends.Name = "printHyperQTrends";
            this.printHyperQTrends.Size = new System.Drawing.Size(109, 23);
            this.printHyperQTrends.TabIndex = 7;
            this.printHyperQTrends.Text = "打印HyperQ趋势图";
            this.printHyperQTrends.UseVisualStyleBackColor = true;
            this.printHyperQTrends.Visible = false;
            this.printHyperQTrends.Click += new System.EventHandler(this.printHyperQTrends_Click);
            // 
            // labelMaxHr
            // 
            this.labelMaxHr.AutoSize = true;
            this.labelMaxHr.Location = new System.Drawing.Point(38, 25);
            this.labelMaxHr.Name = "labelMaxHr";
            this.labelMaxHr.Size = new System.Drawing.Size(83, 12);
            this.labelMaxHr.TabIndex = 9;
            this.labelMaxHr.Text = "最大心率(%)：";
            // 
            // labelExerciseTime
            // 
            this.labelExerciseTime.AutoSize = true;
            this.labelExerciseTime.Location = new System.Drawing.Point(292, 25);
            this.labelExerciseTime.Name = "labelExerciseTime";
            this.labelExerciseTime.Size = new System.Drawing.Size(95, 12);
            this.labelExerciseTime.TabIndex = 21;
            this.labelExerciseTime.Text = "运动时长(min)：";
            // 
            // labelLeadSituation
            // 
            this.labelLeadSituation.AutoSize = true;
            this.labelLeadSituation.Location = new System.Drawing.Point(36, 102);
            this.labelLeadSituation.Name = "labelLeadSituation";
            this.labelLeadSituation.Size = new System.Drawing.Size(65, 12);
            this.labelLeadSituation.TabIndex = 25;
            this.labelLeadSituation.Text = "导联情况：";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.labelRestDifferOf12Leads);
            this.panel1.Controls.Add(this.labelRestAverageOfChest);
            this.panel1.Controls.Add(this.restAverageOf12Leads);
            this.panel1.Controls.Add(this.restAverageOfLimb);
            this.panel1.Controls.Add(this.restAverageOfChest);
            this.panel1.Controls.Add(this.restDifferOf12Leads);
            this.panel1.Controls.Add(this.labelRestAverageOfLimb);
            this.panel1.Controls.Add(this.labelRestAverageOf12Leads);
            this.panel1.Controls.Add(this.AnnCorrectBtn);
            this.panel1.Controls.Add(this.textBoxConclution);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.labelQrsTime);
            this.panel1.Controls.Add(this.labelMaxVoltage);
            this.panel1.Controls.Add(this.textBoxQRSDuration);
            this.panel1.Controls.Add(this.textBoxExerciseDuration);
            this.panel1.Controls.Add(this.labelLeadSituation);
            this.panel1.Controls.Add(this.textBoxMaxOutputPower);
            this.panel1.Controls.Add(this.textBoxTargetHr);
            this.panel1.Controls.Add(this.textBoxDiagnosis);
            this.panel1.Controls.Add(this.labelExerciseTime);
            this.panel1.Controls.Add(this.labelMaxHr);
            this.panel1.Controls.Add(this.labelPercentageOfBlock);
            this.panel1.Controls.Add(this.progressBar1);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.labelAiResult);
            this.panel1.Location = new System.Drawing.Point(0, 51);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(627, 524);
            this.panel1.TabIndex = 26;
            // 
            // labelRestDifferOf12Leads
            // 
            this.labelRestDifferOf12Leads.AutoSize = true;
            this.labelRestDifferOf12Leads.Location = new System.Drawing.Point(380, 423);
            this.labelRestDifferOf12Leads.Name = "labelRestDifferOf12Leads";
            this.labelRestDifferOf12Leads.Size = new System.Drawing.Size(71, 12);
            this.labelRestDifferOf12Leads.TabIndex = 43;
            this.labelRestDifferOf12Leads.Text = "12导电压差:";
            this.labelRestDifferOf12Leads.Visible = false;
            // 
            // labelRestAverageOfChest
            // 
            this.labelRestAverageOfChest.AutoSize = true;
            this.labelRestAverageOfChest.Location = new System.Drawing.Point(65, 420);
            this.labelRestAverageOfChest.Name = "labelRestAverageOfChest";
            this.labelRestAverageOfChest.Size = new System.Drawing.Size(71, 12);
            this.labelRestAverageOfChest.TabIndex = 42;
            this.labelRestAverageOfChest.Text = "胸导平均值:";
            this.labelRestAverageOfChest.Visible = false;
            // 
            // restAverageOf12Leads
            // 
            this.restAverageOf12Leads.Location = new System.Drawing.Point(155, 388);
            this.restAverageOf12Leads.Name = "restAverageOf12Leads";
            this.restAverageOf12Leads.Size = new System.Drawing.Size(141, 21);
            this.restAverageOf12Leads.TabIndex = 41;
            this.restAverageOf12Leads.Visible = false;
            // 
            // restAverageOfLimb
            // 
            this.restAverageOfLimb.Location = new System.Drawing.Point(481, 388);
            this.restAverageOfLimb.Name = "restAverageOfLimb";
            this.restAverageOfLimb.Size = new System.Drawing.Size(134, 21);
            this.restAverageOfLimb.TabIndex = 40;
            this.restAverageOfLimb.Visible = false;
            // 
            // restAverageOfChest
            // 
            this.restAverageOfChest.Location = new System.Drawing.Point(154, 420);
            this.restAverageOfChest.Name = "restAverageOfChest";
            this.restAverageOfChest.Size = new System.Drawing.Size(142, 21);
            this.restAverageOfChest.TabIndex = 39;
            this.restAverageOfChest.Visible = false;
            // 
            // restDifferOf12Leads
            // 
            this.restDifferOf12Leads.Location = new System.Drawing.Point(481, 420);
            this.restDifferOf12Leads.Name = "restDifferOf12Leads";
            this.restDifferOf12Leads.Size = new System.Drawing.Size(134, 21);
            this.restDifferOf12Leads.TabIndex = 38;
            this.restDifferOf12Leads.Visible = false;
            // 
            // labelRestAverageOfLimb
            // 
            this.labelRestAverageOfLimb.AutoSize = true;
            this.labelRestAverageOfLimb.Location = new System.Drawing.Point(380, 391);
            this.labelRestAverageOfLimb.Name = "labelRestAverageOfLimb";
            this.labelRestAverageOfLimb.Size = new System.Drawing.Size(71, 12);
            this.labelRestAverageOfLimb.TabIndex = 37;
            this.labelRestAverageOfLimb.Text = "肢体平均值:";
            this.labelRestAverageOfLimb.Visible = false;
            // 
            // labelRestAverageOf12Leads
            // 
            this.labelRestAverageOf12Leads.AutoSize = true;
            this.labelRestAverageOf12Leads.Location = new System.Drawing.Point(65, 391);
            this.labelRestAverageOf12Leads.Name = "labelRestAverageOf12Leads";
            this.labelRestAverageOf12Leads.Size = new System.Drawing.Size(71, 12);
            this.labelRestAverageOf12Leads.TabIndex = 36;
            this.labelRestAverageOf12Leads.Text = "12导平均值:";
            this.labelRestAverageOf12Leads.Visible = false;
            // 
            // button7
            // 
            this.AnnCorrectBtn.Location = new System.Drawing.Point(507, 380);
            this.AnnCorrectBtn.Name = "button7";
            this.AnnCorrectBtn.Size = new System.Drawing.Size(109, 23);
            this.AnnCorrectBtn.TabIndex = 35;
            this.AnnCorrectBtn.Text = "ANN校正";
            this.AnnCorrectBtn.UseVisualStyleBackColor = true;
            this.AnnCorrectBtn.Visible = false;
            this.AnnCorrectBtn.Click += new System.EventHandler(this.annCorect_Click);
            // 
            // textBoxConclution
            // 
            this.textBoxConclution.Location = new System.Drawing.Point(154, 469);
            this.textBoxConclution.Multiline = true;
            this.textBoxConclution.Name = "textBoxConclution";
            this.textBoxConclution.Size = new System.Drawing.Size(462, 52);
            this.textBoxConclution.TabIndex = 34;
            this.textBoxConclution.Text = "1、心脏既往情况：\r\n2、心肌细胞活力状态：\r\n3、心肌缺血程度：            ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(96, 485);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(41, 12);
            this.label10.TabIndex = 33;
            this.label10.Text = "结论：";
            // 
            // labelQrsTime
            // 
            this.labelQrsTime.AutoSize = true;
            this.labelQrsTime.Location = new System.Drawing.Point(280, 57);
            this.labelQrsTime.Name = "labelQrsTime";
            this.labelQrsTime.Size = new System.Drawing.Size(107, 12);
            this.labelQrsTime.TabIndex = 32;
            this.labelQrsTime.Text = "QRS持续时间(ms)：";
            // 
            // labelMaxVoltage
            // 
            this.labelMaxVoltage.AutoSize = true;
            this.labelMaxVoltage.Location = new System.Drawing.Point(32, 57);
            this.labelMaxVoltage.Name = "labelMaxVoltage";
            this.labelMaxVoltage.Size = new System.Drawing.Size(89, 12);
            this.labelMaxVoltage.TabIndex = 31;
            this.labelMaxVoltage.Text = "最大电压(uV)：";
            // 
            // textBoxQRSDuration
            // 
            this.textBoxQRSDuration.Location = new System.Drawing.Point(393, 54);
            this.textBoxQRSDuration.Name = "textBoxQRSDuration";
            this.textBoxQRSDuration.Size = new System.Drawing.Size(134, 21);
            this.textBoxQRSDuration.TabIndex = 30;
            // 
            // textBoxExerciseDuration
            // 
            this.textBoxExerciseDuration.Location = new System.Drawing.Point(393, 22);
            this.textBoxExerciseDuration.Name = "textBoxExerciseDuration";
            this.textBoxExerciseDuration.Size = new System.Drawing.Size(134, 21);
            this.textBoxExerciseDuration.TabIndex = 29;
            // 
            // textBoxMaxOutputPower
            // 
            this.textBoxMaxOutputPower.Location = new System.Drawing.Point(127, 54);
            this.textBoxMaxOutputPower.Name = "textBoxMaxOutputPower";
            this.textBoxMaxOutputPower.Size = new System.Drawing.Size(142, 21);
            this.textBoxMaxOutputPower.TabIndex = 28;
            // 
            // textBoxTargetHr
            // 
            this.textBoxTargetHr.Location = new System.Drawing.Point(127, 22);
            this.textBoxTargetHr.Name = "textBoxTargetHr";
            this.textBoxTargetHr.Size = new System.Drawing.Size(142, 21);
            this.textBoxTargetHr.TabIndex = 27;
            // 
            // dataGridView1
            // 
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
            this.dataGridView1.Location = new System.Drawing.Point(5, 117);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(622, 234);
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
            // panel2
            // 
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.textBoxMyocardialIschemiaLeveal);
            this.panel2.Controls.Add(this.textBoxmyocardialIschemiaPositionLeveal);
            this.panel2.Controls.Add(this.textBoxCoronaryStenosis);
            this.panel2.Controls.Add(this.textBoxExerciseHeartConclution);
            this.panel2.Controls.Add(this.textBoxPastHeartConclution);
            this.panel2.Location = new System.Drawing.Point(0, 51);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(627, 524);
            this.panel2.TabIndex = 31;
            this.panel2.Visible = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(12, 374);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(209, 12);
            this.label14.TabIndex = 14;
            this.label14.Text = "心室壁肌整体各部位缺血情况及程度: ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(12, 286);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(257, 12);
            this.label13.TabIndex = 13;
            this.label13.Text = "冠脉狭窄血管对应心室壁位置，心肌缺血程度: ";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(12, 201);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(125, 12);
            this.label12.TabIndex = 12;
            this.label12.Text = "冠脉狭窄(定性定量): ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(12, 27);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(89, 12);
            this.label11.TabIndex = 11;
            this.label11.Text = "心脏既往情况：";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 111);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(359, 12);
            this.label7.TabIndex = 10;
            this.label7.Text = "运动负荷状态下(ST段)心脏缺血数据：（键入1,2,3选择自动结论）\r\n";
            // 
            // textBoxMyocardialIschemiaLeveal
            // 
            this.textBoxMyocardialIschemiaLeveal.Location = new System.Drawing.Point(34, 305);
            this.textBoxMyocardialIschemiaLeveal.Multiline = true;
            this.textBoxMyocardialIschemiaLeveal.Name = "textBoxMyocardialIschemiaLeveal";
            this.textBoxMyocardialIschemiaLeveal.Size = new System.Drawing.Size(582, 51);
            this.textBoxMyocardialIschemiaLeveal.TabIndex = 9;
            // 
            // textBoxmyocardialIschemiaPositionLeveal
            // 
            this.textBoxmyocardialIschemiaPositionLeveal.Location = new System.Drawing.Point(34, 393);
            this.textBoxmyocardialIschemiaPositionLeveal.Multiline = true;
            this.textBoxmyocardialIschemiaPositionLeveal.Name = "textBoxmyocardialIschemiaPositionLeveal";
            this.textBoxmyocardialIschemiaPositionLeveal.Size = new System.Drawing.Size(582, 51);
            this.textBoxmyocardialIschemiaPositionLeveal.TabIndex = 8;
            // 
            // textBoxCoronaryStenosis
            // 
            this.textBoxCoronaryStenosis.Location = new System.Drawing.Point(34, 219);
            this.textBoxCoronaryStenosis.Multiline = true;
            this.textBoxCoronaryStenosis.Name = "textBoxCoronaryStenosis";
            this.textBoxCoronaryStenosis.Size = new System.Drawing.Size(582, 51);
            this.textBoxCoronaryStenosis.TabIndex = 7;
            // 
            // textBoxExerciseHeartConclution
            // 
            this.textBoxExerciseHeartConclution.AutoCompleteCustomSource.AddRange(new string[] {
            "1. 阴性",
            "2. 阳性",
            "3. 疑似阳性"});
            this.textBoxExerciseHeartConclution.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.textBoxExerciseHeartConclution.Location = new System.Drawing.Point(34, 130);
            this.textBoxExerciseHeartConclution.Multiline = true;
            this.textBoxExerciseHeartConclution.Name = "textBoxExerciseHeartConclution";
            this.textBoxExerciseHeartConclution.Size = new System.Drawing.Size(582, 51);
            this.textBoxExerciseHeartConclution.TabIndex = 6;
            this.textBoxExerciseHeartConclution.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxExerciseHeartConclution_KeyDown);
            // 
            // textBoxPastHeartConclution
            // 
            this.textBoxPastHeartConclution.Location = new System.Drawing.Point(34, 42);
            this.textBoxPastHeartConclution.Multiline = true;
            this.textBoxPastHeartConclution.Name = "textBoxPastHeartConclution";
            this.textBoxPastHeartConclution.Size = new System.Drawing.Size(582, 51);
            this.textBoxPastHeartConclution.TabIndex = 5;
            // 
            // buttonPreStep
            // 
            this.buttonPreStep.Location = new System.Drawing.Point(199, 620);
            this.buttonPreStep.Name = "buttonPreStep";
            this.buttonPreStep.Size = new System.Drawing.Size(70, 23);
            this.buttonPreStep.TabIndex = 27;
            this.buttonPreStep.Text = "上一步";
            this.buttonPreStep.UseVisualStyleBackColor = true;
            this.buttonPreStep.Visible = false;
            this.buttonPreStep.Click += new System.EventHandler(this.preStepButton_Click);
            // 
            // buttonNextStep
            // 
            this.buttonNextStep.Location = new System.Drawing.Point(275, 620);
            this.buttonNextStep.Name = "buttonNextStep";
            this.buttonNextStep.Size = new System.Drawing.Size(66, 23);
            this.buttonNextStep.TabIndex = 28;
            this.buttonNextStep.Text = "下一步";
            this.buttonNextStep.UseVisualStyleBackColor = true;
            this.buttonNextStep.Click += new System.EventHandler(this.nextBtn_Click);
            // 
            // button5
            // 
            this.printResult.Location = new System.Drawing.Point(14, 620);
            this.printResult.Name = "button5";
            this.printResult.Size = new System.Drawing.Size(109, 23);
            this.printResult.TabIndex = 32;
            this.printResult.Text = "打印诊断结果";
            this.printResult.UseVisualStyleBackColor = true;
            this.printResult.Click += new System.EventHandler(this.buttonPrint_Click);
            // 
            // button6
            // 
            this.save.Location = new System.Drawing.Point(425, 620);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(75, 23);
            this.save.TabIndex = 33;
            this.save.Text = "保存";
            this.save.UseVisualStyleBackColor = true;
            this.save.Click += new System.EventHandler(this.button6_Click);
            // 
            // checkBox1
            // 
            this.needHyperTrends.AutoSize = true;
            this.needHyperTrends.Checked = true;
            this.needHyperTrends.CheckState = System.Windows.Forms.CheckState.Checked;
            this.needHyperTrends.Location = new System.Drawing.Point(13, 650);
            this.needHyperTrends.Name = "checkBox1";
            this.needHyperTrends.Size = new System.Drawing.Size(120, 16);
            this.needHyperTrends.TabIndex = 34;
            this.needHyperTrends.Text = "打印HyperQ趋势图";
            this.needHyperTrends.UseVisualStyleBackColor = true;
            this.needHyperTrends.Visible = false;
            // 
            // AcdResultForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(628, 671);
            this.Controls.Add(this.needHyperTrends);
            this.Controls.Add(this.save);
            this.Controls.Add(this.printResult);
            this.Controls.Add(this.buttonNextStep);
            this.Controls.Add(this.buttonPreStep);
            this.Controls.Add(this.printHyperQTrends);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.MaximizeBox = false;
            this.Name = "AcdResultForm";
            this.ShowIcon = false;
            this.Text = "工具";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AcdResultForm_FormClosing);
            this.Load += new System.EventHandler(this.AcdResultForm_Load);
            this.VisibleChanged += new System.EventHandler(this.AcdResultForm_VisibleChanged);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelPercentageOfBlock;
        private System.Windows.Forms.TextBox textBoxDiagnosis;
        private System.Windows.Forms.Label labelAiResult;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button printHyperQTrends;
        private System.Windows.Forms.Label labelMaxHr;
        private System.Windows.Forms.Label labelExerciseTime;
        private System.Windows.Forms.Label labelLeadSituation;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBoxQRSDuration;
        private System.Windows.Forms.TextBox textBoxExerciseDuration;
        private System.Windows.Forms.TextBox textBoxMaxOutputPower;
        private System.Windows.Forms.TextBox textBoxTargetHr;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button buttonPreStep;
        private System.Windows.Forms.Button buttonNextStep;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBoxMyocardialIschemiaLeveal;
        private System.Windows.Forms.TextBox textBoxmyocardialIschemiaPositionLeveal;
        private System.Windows.Forms.TextBox textBoxCoronaryStenosis;
        private System.Windows.Forms.TextBox textBoxExerciseHeartConclution;
        private System.Windows.Forms.TextBox textBoxPastHeartConclution;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label labelMaxVoltage;
        private System.Windows.Forms.Label labelQrsTime;
        private System.Windows.Forms.Button printResult;
        private System.Windows.Forms.Button save;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn tableDataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox textBoxConclution;
        private System.Windows.Forms.Label label10;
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
        private System.Windows.Forms.Button AnnCorrectBtn;
        private System.Windows.Forms.CheckBox needHyperTrends;
        private System.Windows.Forms.Label labelRestDifferOf12Leads;
        private System.Windows.Forms.Label labelRestAverageOfChest;
        private System.Windows.Forms.TextBox restAverageOf12Leads;
        private System.Windows.Forms.TextBox restAverageOfLimb;
        private System.Windows.Forms.TextBox restAverageOfChest;
        private System.Windows.Forms.TextBox restDifferOf12Leads;
        private System.Windows.Forms.Label labelRestAverageOfLimb;
        private System.Windows.Forms.Label labelRestAverageOf12Leads;
    }
}