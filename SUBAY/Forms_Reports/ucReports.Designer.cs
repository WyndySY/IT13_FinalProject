namespace SUBAY.Forms_Reports
{
    partial class ucReports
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlOptions = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.cboParam = new System.Windows.Forms.ComboBox();
            this.lblParam = new System.Windows.Forms.Label();
            this.rbSummary = new System.Windows.Forms.RadioButton();
            this.rbSchedule = new System.Windows.Forms.RadioButton();
            this.rbRoster = new System.Windows.Forms.RadioButton();
            this.rbGrades = new System.Windows.Forms.RadioButton();
            this.rbCOR = new System.Windows.Forms.RadioButton();
            this.lblChoose = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.pnlPreview = new System.Windows.Forms.Panel();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.lblFooter = new System.Windows.Forms.Label();
            this.lblReportInfo = new System.Windows.Forms.Label();
            this.lblReportTitle = new System.Windows.Forms.Label();
            this.pnlOptions.SuspendLayout();
            this.pnlPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            //
            // pnlOptions
            //
            this.pnlOptions.AutoScroll = true;
            this.pnlOptions.BackColor = System.Drawing.Color.White;
            this.pnlOptions.Controls.Add(this.lblHint);
            this.pnlOptions.Controls.Add(this.btnPrint);
            this.pnlOptions.Controls.Add(this.btnPreview);
            this.pnlOptions.Controls.Add(this.btnGenerate);
            this.pnlOptions.Controls.Add(this.cboParam);
            this.pnlOptions.Controls.Add(this.lblParam);
            this.pnlOptions.Controls.Add(this.rbSummary);
            this.pnlOptions.Controls.Add(this.rbSchedule);
            this.pnlOptions.Controls.Add(this.rbRoster);
            this.pnlOptions.Controls.Add(this.rbGrades);
            this.pnlOptions.Controls.Add(this.rbCOR);
            this.pnlOptions.Controls.Add(this.lblChoose);
            this.pnlOptions.Controls.Add(this.lblTitle);
            this.pnlOptions.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlOptions.Location = new System.Drawing.Point(0, 0);
            this.pnlOptions.Name = "pnlOptions";
            this.pnlOptions.Size = new System.Drawing.Size(300, 581);
            this.pnlOptions.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(67, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Reports";
            //
            // lblChoose
            //
            this.lblChoose.AutoSize = true;
            this.lblChoose.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblChoose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblChoose.Location = new System.Drawing.Point(18, 52);
            this.lblChoose.Name = "lblChoose";
            this.lblChoose.Size = new System.Drawing.Size(130, 17);
            this.lblChoose.TabIndex = 1;
            this.lblChoose.Text = "1. Choose a report";
            //
            // rbCOR
            //
            this.rbCOR.AutoSize = true;
            this.rbCOR.Checked = true;
            this.rbCOR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbCOR.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbCOR.Location = new System.Drawing.Point(22, 76);
            this.rbCOR.Name = "rbCOR";
            this.rbCOR.Size = new System.Drawing.Size(250, 23);
            this.rbCOR.TabIndex = 2;
            this.rbCOR.TabStop = true;
            this.rbCOR.Text = "Certificate of Registration (COR)";
            this.rbCOR.UseVisualStyleBackColor = true;
            this.rbCOR.CheckedChanged += new System.EventHandler(this.ReportType_CheckedChanged);
            //
            // rbGrades
            //
            this.rbGrades.AutoSize = true;
            this.rbGrades.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbGrades.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbGrades.Location = new System.Drawing.Point(22, 104);
            this.rbGrades.Name = "rbGrades";
            this.rbGrades.Size = new System.Drawing.Size(170, 23);
            this.rbGrades.TabIndex = 3;
            this.rbGrades.Text = "Student Grade Report";
            this.rbGrades.UseVisualStyleBackColor = true;
            this.rbGrades.CheckedChanged += new System.EventHandler(this.ReportType_CheckedChanged);
            //
            // rbRoster
            //
            this.rbRoster.AutoSize = true;
            this.rbRoster.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbRoster.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbRoster.Location = new System.Drawing.Point(22, 132);
            this.rbRoster.Name = "rbRoster";
            this.rbRoster.Size = new System.Drawing.Size(200, 23);
            this.rbRoster.TabIndex = 4;
            this.rbRoster.Text = "Class List (Section Roster)";
            this.rbRoster.UseVisualStyleBackColor = true;
            this.rbRoster.CheckedChanged += new System.EventHandler(this.ReportType_CheckedChanged);
            //
            // rbSchedule
            //
            this.rbSchedule.AutoSize = true;
            this.rbSchedule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbSchedule.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbSchedule.Location = new System.Drawing.Point(22, 160);
            this.rbSchedule.Name = "rbSchedule";
            this.rbSchedule.Size = new System.Drawing.Size(180, 23);
            this.rbSchedule.TabIndex = 5;
            this.rbSchedule.Text = "Section Class Schedule";
            this.rbSchedule.UseVisualStyleBackColor = true;
            this.rbSchedule.CheckedChanged += new System.EventHandler(this.ReportType_CheckedChanged);
            //
            // rbSummary
            //
            this.rbSummary.AutoSize = true;
            this.rbSummary.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbSummary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbSummary.Location = new System.Drawing.Point(22, 188);
            this.rbSummary.Name = "rbSummary";
            this.rbSummary.Size = new System.Drawing.Size(200, 23);
            this.rbSummary.TabIndex = 6;
            this.rbSummary.Text = "Enrollment Summary (Term)";
            this.rbSummary.UseVisualStyleBackColor = true;
            this.rbSummary.CheckedChanged += new System.EventHandler(this.ReportType_CheckedChanged);
            //
            // lblParam
            //
            this.lblParam.AutoSize = true;
            this.lblParam.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblParam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblParam.Location = new System.Drawing.Point(18, 226);
            this.lblParam.Name = "lblParam";
            this.lblParam.Size = new System.Drawing.Size(160, 17);
            this.lblParam.TabIndex = 7;
            this.lblParam.Text = "2. Choose ...";
            //
            // cboParam
            //
            this.cboParam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboParam.DropDownWidth = 480;
            this.cboParam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboParam.FormattingEnabled = true;
            this.cboParam.Location = new System.Drawing.Point(20, 248);
            this.cboParam.Name = "cboParam";
            this.cboParam.Size = new System.Drawing.Size(260, 25);
            this.cboParam.TabIndex = 8;
            //
            // btnGenerate
            //
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(20, 290);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(260, 38);
            this.btnGenerate.TabIndex = 9;
            this.btnGenerate.Text = "3. Show Report";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            //
            // btnPreview
            //
            this.btnPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreview.FlatAppearance.BorderSize = 0;
            this.btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPreview.ForeColor = System.Drawing.Color.White;
            this.btnPreview.Location = new System.Drawing.Point(20, 336);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(260, 38);
            this.btnPreview.TabIndex = 10;
            this.btnPreview.Text = "Print Preview";
            this.btnPreview.UseVisualStyleBackColor = false;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            //
            // btnPrint
            //
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnPrint.Location = new System.Drawing.Point(20, 382);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(260, 38);
            this.btnPrint.TabIndex = 11;
            this.btnPrint.Text = "Print...";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            //
            // lblHint
            //
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblHint.Location = new System.Drawing.Point(18, 430);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(262, 48);
            this.lblHint.TabIndex = 12;
            this.lblHint.Text = "Tip: to save a report as a PDF file, click Print... and choose the printer \"Microsoft Print to PDF\".";
            //
            // pnlGap
            //
            this.pnlGap.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlGap.Location = new System.Drawing.Point(300, 0);
            this.pnlGap.Name = "pnlGap";
            this.pnlGap.Size = new System.Drawing.Size(20, 581);
            this.pnlGap.TabIndex = 1;
            //
            // pnlPreview
            //
            this.pnlPreview.BackColor = System.Drawing.Color.White;
            this.pnlPreview.Controls.Add(this.dgvReport);
            this.pnlPreview.Controls.Add(this.lblFooter);
            this.pnlPreview.Controls.Add(this.lblReportInfo);
            this.pnlPreview.Controls.Add(this.lblReportTitle);
            this.pnlPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreview.Location = new System.Drawing.Point(320, 0);
            this.pnlPreview.Name = "pnlPreview";
            this.pnlPreview.Padding = new System.Windows.Forms.Padding(20, 16, 20, 12);
            this.pnlPreview.Size = new System.Drawing.Size(594, 581);
            this.pnlPreview.TabIndex = 2;
            //
            // lblReportTitle
            //
            this.lblReportTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblReportTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblReportTitle.Location = new System.Drawing.Point(20, 16);
            this.lblReportTitle.Name = "lblReportTitle";
            this.lblReportTitle.Size = new System.Drawing.Size(554, 34);
            this.lblReportTitle.TabIndex = 0;
            this.lblReportTitle.Text = "Report Preview";
            //
            // lblReportInfo
            //
            this.lblReportInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReportInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblReportInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblReportInfo.Location = new System.Drawing.Point(20, 50);
            this.lblReportInfo.Name = "lblReportInfo";
            this.lblReportInfo.Size = new System.Drawing.Size(554, 90);
            this.lblReportInfo.TabIndex = 1;
            this.lblReportInfo.Text = "Choose a report on the left, then click Show Report.";
            //
            // lblFooter
            //
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblFooter.Location = new System.Drawing.Point(20, 521);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(554, 48);
            this.lblFooter.TabIndex = 3;
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dgvReport
            //
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(20, 140);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Size = new System.Drawing.Size(554, 381);
            this.dgvReport.TabIndex = 2;
            this.dgvReport.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvReport_DataBindingComplete);
            //
            // ucReports
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.pnlPreview);
            this.Controls.Add(this.pnlGap);
            this.Controls.Add(this.pnlOptions);
            this.Name = "ucReports";
            this.Size = new System.Drawing.Size(914, 581);
            this.Load += new System.EventHandler(this.ucReports_Load);
            this.pnlOptions.ResumeLayout(false);
            this.pnlOptions.PerformLayout();
            this.pnlPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlOptions;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblChoose;
        private System.Windows.Forms.RadioButton rbCOR;
        private System.Windows.Forms.RadioButton rbGrades;
        private System.Windows.Forms.RadioButton rbRoster;
        private System.Windows.Forms.RadioButton rbSchedule;
        private System.Windows.Forms.RadioButton rbSummary;
        private System.Windows.Forms.Label lblParam;
        private System.Windows.Forms.ComboBox cboParam;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel pnlGap;
        private System.Windows.Forms.Panel pnlPreview;
        private System.Windows.Forms.Label lblReportTitle;
        private System.Windows.Forms.Label lblReportInfo;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblFooter;
    }
}
