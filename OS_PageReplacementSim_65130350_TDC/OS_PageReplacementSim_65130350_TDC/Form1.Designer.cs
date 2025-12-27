namespace OS_PageReplacementSim_65130350_TDC
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.numFrames = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRefString = new System.Windows.Forms.TextBox();
            this.cboAlgorithm = new System.Windows.Forms.ComboBox();
            this.btnSimulate = new System.Windows.Forms.Button();
            this.dgvResult = new System.Windows.Forms.DataGridView();
            this.lblPageFaults = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numFrames)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(107, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(173, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Số khung trang (Frames):";
            // 
            // numFrames
            // 
            this.numFrames.Location = new System.Drawing.Point(340, 23);
            this.numFrames.Name = "numFrames";
            this.numFrames.Size = new System.Drawing.Size(150, 27);
            this.numFrames.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(46, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(234, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Chuỗi truy xuất (Reference String):";
            // 
            // txtRefString
            // 
            this.txtRefString.Location = new System.Drawing.Point(340, 59);
            this.txtRefString.Name = "txtRefString";
            this.txtRefString.Size = new System.Drawing.Size(125, 27);
            this.txtRefString.TabIndex = 3;
            // 
            // cboAlgorithm
            // 
            this.cboAlgorithm.FormattingEnabled = true;
            this.cboAlgorithm.Items.AddRange(new object[] {
            "FIFO",
            "OPT",
            "LRU",
            "Second Chance"});
            this.cboAlgorithm.Location = new System.Drawing.Point(339, 102);
            this.cboAlgorithm.Name = "cboAlgorithm";
            this.cboAlgorithm.Size = new System.Drawing.Size(151, 28);
            this.cboAlgorithm.TabIndex = 4;
            // 
            // btnSimulate
            // 
            this.btnSimulate.Location = new System.Drawing.Point(186, 102);
            this.btnSimulate.Name = "btnSimulate";
            this.btnSimulate.Size = new System.Drawing.Size(94, 29);
            this.btnSimulate.TabIndex = 5;
            this.btnSimulate.Text = "Mô phỏng";
            this.btnSimulate.UseVisualStyleBackColor = true;
            this.btnSimulate.Click += new System.EventHandler(this.btnSimulate_Click);
            // 
            // dgvResult
            // 
            this.dgvResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResult.Location = new System.Drawing.Point(17, 158);
            this.dgvResult.Name = "dgvResult";
            this.dgvResult.RowHeadersWidth = 51;
            this.dgvResult.Size = new System.Drawing.Size(473, 201);
            this.dgvResult.TabIndex = 6;
            // 
            // lblPageFaults
            // 
            this.lblPageFaults.AutoSize = true;
            this.lblPageFaults.Location = new System.Drawing.Point(537, 228);
            this.lblPageFaults.Name = "lblPageFaults";
            this.lblPageFaults.Size = new System.Drawing.Size(0, 20);
            this.lblPageFaults.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblPageFaults);
            this.Controls.Add(this.dgvResult);
            this.Controls.Add(this.btnSimulate);
            this.Controls.Add(this.cboAlgorithm);
            this.Controls.Add(this.txtRefString);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numFrames);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Mô phỏng thay thế trang";
            ((System.ComponentModel.ISupportInitialize)(this.numFrames)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numFrames;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtRefString;
        private System.Windows.Forms.ComboBox cboAlgorithm;
        private System.Windows.Forms.Button btnSimulate;
        private System.Windows.Forms.DataGridView dgvResult;
        private System.Windows.Forms.Label lblPageFaults;
    }
}