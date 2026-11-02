namespace BspUniform1
{
    partial class EcgViewer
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
            this.formsPlot2 = new ScottPlot.FormsPlot();
            this.formsPlot4 = new ScottPlot.FormsPlot();
            this.formsPlot1 = new ScottPlot.FormsPlot();
            this.formsPlot3 = new ScottPlot.FormsPlot();
            this.formsPlot5 = new ScottPlot.FormsPlot();
            this.SuspendLayout();
            // 
            // formsPlot2
            // 
            this.formsPlot2.Location = new System.Drawing.Point(-2, -1);
            this.formsPlot2.Margin = new System.Windows.Forms.Padding(0);
            this.formsPlot2.Name = "formsPlot2";
            this.formsPlot2.Size = new System.Drawing.Size(467, 235);
            this.formsPlot2.TabIndex = 1;
            // 
            // formsPlot4
            // 
            this.formsPlot4.Location = new System.Drawing.Point(-2, 870);
            this.formsPlot4.Margin = new System.Windows.Forms.Padding(0);
            this.formsPlot4.Name = "formsPlot4";
            this.formsPlot4.Size = new System.Drawing.Size(626, 192);
            this.formsPlot4.TabIndex = 6;
            // 
            // formsPlot1
            // 
            this.formsPlot1.Location = new System.Drawing.Point(-2, 210);
            this.formsPlot1.Margin = new System.Windows.Forms.Padding(0);
            this.formsPlot1.Name = "formsPlot1";
            this.formsPlot1.Size = new System.Drawing.Size(467, 235);
            this.formsPlot1.TabIndex = 7;
            // 
            // formsPlot3
            // 
            this.formsPlot3.Location = new System.Drawing.Point(-2, 421);
            this.formsPlot3.Margin = new System.Windows.Forms.Padding(0);
            this.formsPlot3.Name = "formsPlot3";
            this.formsPlot3.Size = new System.Drawing.Size(467, 235);
            this.formsPlot3.TabIndex = 8;
            // 
            // formsPlot5
            // 
            this.formsPlot5.Location = new System.Drawing.Point(-2, 635);
            this.formsPlot5.Margin = new System.Windows.Forms.Padding(0);
            this.formsPlot5.Name = "formsPlot5";
            this.formsPlot5.Size = new System.Drawing.Size(467, 235);
            this.formsPlot5.TabIndex = 9;
            // 
            // EcgViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1545, 875);
            this.Controls.Add(this.formsPlot5);
            this.Controls.Add(this.formsPlot3);
            this.Controls.Add(this.formsPlot1);
            this.Controls.Add(this.formsPlot4);
            this.Controls.Add(this.formsPlot2);
            this.Name = "EcgViewer";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.EcgViewer_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ScottPlot.FormsPlot formsPlot6;
        private ScottPlot.FormsPlot formsPlot2;
        private ScottPlot.FormsPlot formsPlot4;
        private ScottPlot.FormsPlot formsPlot1;
        private ScottPlot.FormsPlot formsPlot3;
        private ScottPlot.FormsPlot formsPlot5;
    }
}