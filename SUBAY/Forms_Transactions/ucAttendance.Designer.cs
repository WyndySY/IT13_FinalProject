namespace SUBAY.Forms_Transactions
{
    partial class ucAttendance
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnDeleteDate = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnMarkAll = new System.Windows.Forms.Button();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.cboClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlRoster = new System.Windows.Forms.Panel();
            this.dgvRoster = new System.Windows.Forms.DataGridView();
            this.lblCounts = new System.Windows.Forms.Label();
            this.lblRosterTitle = new System.Windows.Forms.Label();
            this.pnlGap2 = new System.Windows.Forms.Panel();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.dgvSummary = new System.Windows.Forms.DataGridView();
            this.lblSessions = new System.Windows.Forms.Label();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlRoster.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoster)).BeginInit();
            this.pnlSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblInfo);
            this.pnlTop.Controls.Add(this.btnDeleteDate);
            this.pnlTop.Controls.Add(this.btnSave);
            this.pnlTop.Controls.Add(this.btnMarkAll);
            this.pnlTop.Controls.Add(this.dtpDate);
            this.pnlTop.Controls.Add(this.lblDate);
            this.pnlTop.Controls.Add(this.cboClass);
            this.pnlTop.Controls.Add(this.lblClass);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(914, 168);
            this.pnlTop.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(136, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Daily Attendance";
            //
            // lblClass
            //
            this.lblClass.AutoSize = true;
            this.lblClass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblClass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblClass.Location = new System.Drawing.Point(18, 50);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(50, 17);
            this.lblClass.TabIndex = 1;
            this.lblClass.Text = "Class *";
            //
            // cboClass
            //
            this.cboClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClass.DropDownWidth = 560;
            this.cboClass.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboClass.FormattingEnabled = true;
            this.cboClass.Location = new System.Drawing.Point(20, 72);
            this.cboClass.Name = "cboClass";
            this.cboClass.Size = new System.Drawing.Size(470, 28);
            this.cboClass.TabIndex = 2;
            this.cboClass.SelectionChangeCommitted += new System.EventHandler(this.cboClass_SelectionChangeCommitted);
            //
            // lblDate
            //
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDate.Location = new System.Drawing.Point(506, 50);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(45, 17);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Date *";
            //
            // dtpDate
            //
            this.dtpDate.CustomFormat = "ddd, MMM dd, yyyy";
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(508, 72);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(190, 27);
            this.dtpDate.TabIndex = 4;
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
            //
            // btnMarkAll
            //
            this.btnMarkAll.BackColor = System.Drawing.Color.White;
            this.btnMarkAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnMarkAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnMarkAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkAll.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnMarkAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnMarkAll.Location = new System.Drawing.Point(20, 114);
            this.btnMarkAll.Name = "btnMarkAll";
            this.btnMarkAll.Size = new System.Drawing.Size(150, 38);
            this.btnMarkAll.TabIndex = 5;
            this.btnMarkAll.Text = "Mark All Present";
            this.btnMarkAll.UseVisualStyleBackColor = false;
            this.btnMarkAll.Click += new System.EventHandler(this.btnMarkAll_Click);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(180, 114);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 38);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Save Attendance";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnDeleteDate
            //
            this.btnDeleteDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDeleteDate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteDate.FlatAppearance.BorderSize = 0;
            this.btnDeleteDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteDate.ForeColor = System.Drawing.Color.White;
            this.btnDeleteDate.Location = new System.Drawing.Point(340, 114);
            this.btnDeleteDate.Name = "btnDeleteDate";
            this.btnDeleteDate.Size = new System.Drawing.Size(150, 38);
            this.btnDeleteDate.TabIndex = 7;
            this.btnDeleteDate.Text = "Delete This Date";
            this.btnDeleteDate.UseVisualStyleBackColor = false;
            this.btnDeleteDate.Click += new System.EventHandler(this.btnDeleteDate_Click);
            //
            // lblInfo
            //
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblInfo.Location = new System.Drawing.Point(506, 124);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(140, 17);
            this.lblInfo.TabIndex = 8;
            this.lblInfo.Text = "Choose a class first.";
            //
            // pnlGap
            //
            this.pnlGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap.Location = new System.Drawing.Point(0, 168);
            this.pnlGap.Name = "pnlGap";
            this.pnlGap.Size = new System.Drawing.Size(914, 16);
            this.pnlGap.TabIndex = 1;
            //
            // pnlBody
            //
            this.pnlBody.Controls.Add(this.pnlRoster);
            this.pnlBody.Controls.Add(this.pnlGap2);
            this.pnlBody.Controls.Add(this.pnlSummary);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 184);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(914, 397);
            this.pnlBody.TabIndex = 2;
            //
            // pnlRoster
            //
            this.pnlRoster.BackColor = System.Drawing.Color.White;
            this.pnlRoster.Controls.Add(this.dgvRoster);
            this.pnlRoster.Controls.Add(this.lblCounts);
            this.pnlRoster.Controls.Add(this.lblRosterTitle);
            this.pnlRoster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoster.Location = new System.Drawing.Point(0, 0);
            this.pnlRoster.Name = "pnlRoster";
            this.pnlRoster.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this.pnlRoster.Size = new System.Drawing.Size(478, 397);
            this.pnlRoster.TabIndex = 0;
            //
            // lblRosterTitle
            //
            this.lblRosterTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRosterTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRosterTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblRosterTitle.Location = new System.Drawing.Point(16, 12);
            this.lblRosterTitle.Name = "lblRosterTitle";
            this.lblRosterTitle.Size = new System.Drawing.Size(446, 30);
            this.lblRosterTitle.TabIndex = 0;
            this.lblRosterTitle.Text = "Class Roster  (choose a status for each student)";
            //
            // lblCounts
            //
            this.lblCounts.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblCounts.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCounts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCounts.Location = new System.Drawing.Point(16, 365);
            this.lblCounts.Name = "lblCounts";
            this.lblCounts.Size = new System.Drawing.Size(446, 24);
            this.lblCounts.TabIndex = 2;
            this.lblCounts.Text = "0 student(s)";
            this.lblCounts.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // dgvRoster
            //
            this.dgvRoster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRoster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRoster.Location = new System.Drawing.Point(16, 42);
            this.dgvRoster.Name = "dgvRoster";
            this.dgvRoster.Size = new System.Drawing.Size(446, 323);
            this.dgvRoster.TabIndex = 1;
            this.dgvRoster.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRoster_CellFormatting);
            this.dgvRoster.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRoster_CellValueChanged);
            this.dgvRoster.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvRoster_CurrentCellDirtyStateChanged);
            this.dgvRoster.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvRoster_DataError);
            //
            // pnlGap2
            //
            this.pnlGap2.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGap2.Location = new System.Drawing.Point(478, 0);
            this.pnlGap2.Name = "pnlGap2";
            this.pnlGap2.Size = new System.Drawing.Size(16, 397);
            this.pnlGap2.TabIndex = 1;
            //
            // pnlSummary
            //
            this.pnlSummary.BackColor = System.Drawing.Color.White;
            this.pnlSummary.Controls.Add(this.dgvSummary);
            this.pnlSummary.Controls.Add(this.lblSessions);
            this.pnlSummary.Controls.Add(this.lblSummaryTitle);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSummary.Location = new System.Drawing.Point(494, 0);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this.pnlSummary.Size = new System.Drawing.Size(420, 397);
            this.pnlSummary.TabIndex = 2;
            //
            // lblSummaryTitle
            //
            this.lblSummaryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSummaryTitle.Location = new System.Drawing.Point(16, 12);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(388, 30);
            this.lblSummaryTitle.TabIndex = 0;
            this.lblSummaryTitle.Text = "Attendance Summary  (whole term, this class)";
            //
            // lblSessions
            //
            this.lblSessions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSessions.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSessions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSessions.Location = new System.Drawing.Point(16, 365);
            this.lblSessions.Name = "lblSessions";
            this.lblSessions.Size = new System.Drawing.Size(388, 24);
            this.lblSessions.TabIndex = 2;
            this.lblSessions.Text = "0 meeting(s) recorded";
            this.lblSessions.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // dgvSummary
            //
            this.dgvSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSummary.Location = new System.Drawing.Point(16, 42);
            this.dgvSummary.Name = "dgvSummary";
            this.dgvSummary.Size = new System.Drawing.Size(388, 323);
            this.dgvSummary.TabIndex = 1;
            this.dgvSummary.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvSummary_DataBindingComplete);
            //
            // ucAttendance
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlGap);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucAttendance";
            this.Size = new System.Drawing.Size(914, 581);
            this.Load += new System.EventHandler(this.ucAttendance_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlRoster.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoster)).EndInit();
            this.pnlSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cboClass;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnMarkAll;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDeleteDate;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Panel pnlGap;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlRoster;
        private System.Windows.Forms.Label lblRosterTitle;
        private System.Windows.Forms.Label lblCounts;
        private System.Windows.Forms.DataGridView dgvRoster;
        private System.Windows.Forms.Panel pnlGap2;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.Label lblSessions;
        private System.Windows.Forms.DataGridView dgvSummary;
    }
}
