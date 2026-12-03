namespace SUBAY.Forms_Transactions
{
    partial class ucGrades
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
            this.lblFormula = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.cboClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.pnlSheet = new System.Windows.Forms.Panel();
            this.dgvGrades = new System.Windows.Forms.DataGridView();
            this.lblCounts = new System.Windows.Forms.Label();
            this.lblSheetTitle = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlSheet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblFormula);
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Controls.Add(this.btnSave);
            this.pnlTop.Controls.Add(this.cboClass);
            this.pnlTop.Controls.Add(this.lblClass);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(914, 146);
            this.pnlTop.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(97, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Grade Sheet";
            //
            // lblClass
            //
            this.lblClass.AutoSize = true;
            this.lblClass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblClass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblClass.Location = new System.Drawing.Point(18, 50);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(124, 17);
            this.lblClass.TabIndex = 1;
            this.lblClass.Text = "Subject && Section *";
            //
            // cboClass
            //
            this.cboClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClass.DropDownWidth = 600;
            this.cboClass.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboClass.FormattingEnabled = true;
            this.cboClass.Location = new System.Drawing.Point(20, 72);
            this.cboClass.Name = "cboClass";
            this.cboClass.Size = new System.Drawing.Size(560, 28);
            this.cboClass.TabIndex = 2;
            this.cboClass.SelectionChangeCommitted += new System.EventHandler(this.cboClass_SelectionChangeCommitted);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(596, 67);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(140, 38);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save Grades";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnDelete
            //
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(746, 67);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 38);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Delete Grade";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // lblFormula
            //
            this.lblFormula.AutoSize = true;
            this.lblFormula.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFormula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblFormula.Location = new System.Drawing.Point(18, 114);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Size = new System.Drawing.Size(300, 15);
            this.lblFormula.TabIndex = 5;
            this.lblFormula.Text = "Final Grade = ...";
            //
            // pnlGap
            //
            this.pnlGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap.Location = new System.Drawing.Point(0, 146);
            this.pnlGap.Name = "pnlGap";
            this.pnlGap.Size = new System.Drawing.Size(914, 16);
            this.pnlGap.TabIndex = 1;
            //
            // pnlSheet
            //
            this.pnlSheet.BackColor = System.Drawing.Color.White;
            this.pnlSheet.Controls.Add(this.dgvGrades);
            this.pnlSheet.Controls.Add(this.lblCounts);
            this.pnlSheet.Controls.Add(this.lblSheetTitle);
            this.pnlSheet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSheet.Location = new System.Drawing.Point(0, 162);
            this.pnlSheet.Name = "pnlSheet";
            this.pnlSheet.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this.pnlSheet.Size = new System.Drawing.Size(914, 419);
            this.pnlSheet.TabIndex = 2;
            //
            // lblSheetTitle
            //
            this.lblSheetTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSheetTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSheetTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSheetTitle.Location = new System.Drawing.Point(16, 12);
            this.lblSheetTitle.Name = "lblSheetTitle";
            this.lblSheetTitle.Size = new System.Drawing.Size(882, 30);
            this.lblSheetTitle.TabIndex = 0;
            this.lblSheetTitle.Text = "Students  (type scores from 0 to 100; leave blank if not yet given)";
            //
            // lblCounts
            //
            this.lblCounts.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblCounts.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCounts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCounts.Location = new System.Drawing.Point(16, 387);
            this.lblCounts.Name = "lblCounts";
            this.lblCounts.Size = new System.Drawing.Size(882, 24);
            this.lblCounts.TabIndex = 2;
            this.lblCounts.Text = "0 student(s)";
            this.lblCounts.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // dgvGrades
            //
            this.dgvGrades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGrades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGrades.Location = new System.Drawing.Point(16, 42);
            this.dgvGrades.Name = "dgvGrades";
            this.dgvGrades.Size = new System.Drawing.Size(882, 345);
            this.dgvGrades.TabIndex = 1;
            this.dgvGrades.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvGrades_CellFormatting);
            this.dgvGrades.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvGrades_CellValidating);
            this.dgvGrades.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrades_CellValueChanged);
            this.dgvGrades.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvGrades_DataError);
            //
            // ucGrades
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.pnlSheet);
            this.Controls.Add(this.pnlGap);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucGrades";
            this.Size = new System.Drawing.Size(914, 581);
            this.Load += new System.EventHandler(this.ucGrades_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlSheet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cboClass;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.Panel pnlGap;
        private System.Windows.Forms.Panel pnlSheet;
        private System.Windows.Forms.Label lblSheetTitle;
        private System.Windows.Forms.Label lblCounts;
        private System.Windows.Forms.DataGridView dgvGrades;
    }
}
