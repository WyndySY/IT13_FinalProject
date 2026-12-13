namespace SUBAY.Forms_Core
{
    partial class ucDashboard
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
            this.lblDate = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardStudents = new System.Windows.Forms.Panel();
            this.lblStudentsValue = new System.Windows.Forms.Label();
            this.lblStudentsTitle = new System.Windows.Forms.Label();
            this.pnlStudentsAccent = new System.Windows.Forms.Panel();
            this.pnlCardInstructors = new System.Windows.Forms.Panel();
            this.lblInstructorsValue = new System.Windows.Forms.Label();
            this.lblInstructorsTitle = new System.Windows.Forms.Label();
            this.pnlInstructorsAccent = new System.Windows.Forms.Panel();
            this.pnlCardPrograms = new System.Windows.Forms.Panel();
            this.lblProgramsValue = new System.Windows.Forms.Label();
            this.lblProgramsTitle = new System.Windows.Forms.Label();
            this.pnlProgramsAccent = new System.Windows.Forms.Panel();
            this.pnlCardEnrolled = new System.Windows.Forms.Panel();
            this.lblEnrolledValue = new System.Windows.Forms.Label();
            this.lblEnrolledTitle = new System.Windows.Forms.Label();
            this.pnlEnrolledAccent = new System.Windows.Forms.Panel();
            this.pnlRecentWrap = new System.Windows.Forms.Panel();
            this.pnlRecent = new System.Windows.Forms.Panel();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.lblRecentBadge = new System.Windows.Forms.Label();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.pnlCardStudents.SuspendLayout();
            this.pnlCardInstructors.SuspendLayout();
            this.pnlCardPrograms.SuspendLayout();
            this.pnlCardEnrolled.SuspendLayout();
            this.pnlRecentWrap.SuspendLayout();
            this.pnlRecent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.Controls.Add(this.lblDate);
            this.pnlTop.Controls.Add(this.lblSubtitle);
            this.pnlTop.Controls.Add(this.lblWelcome);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(914, 70);
            this.pnlTop.TabIndex = 0;
            //
            // lblDate
            //
            this.lblDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDate.Location = new System.Drawing.Point(694, 8);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(220, 32);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Mon, Jan 1, 2026";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(2, 34);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(258, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Here is a quick summary of SUBAY today.";
            //
            // lblWelcome
            //
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblWelcome.Location = new System.Drawing.Point(0, 4);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(150, 25);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome back!";
            //
            // tlpCards
            //
            this.tlpCards.ColumnCount = 4;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.Controls.Add(this.pnlCardStudents, 0, 0);
            this.tlpCards.Controls.Add(this.pnlCardInstructors, 1, 0);
            this.tlpCards.Controls.Add(this.pnlCardPrograms, 2, 0);
            this.tlpCards.Controls.Add(this.pnlCardEnrolled, 3, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCards.Location = new System.Drawing.Point(0, 70);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(914, 124);
            this.tlpCards.TabIndex = 1;
            //
            // pnlCardStudents
            //
            this.pnlCardStudents.BackColor = System.Drawing.Color.White;
            this.pnlCardStudents.Controls.Add(this.lblStudentsValue);
            this.pnlCardStudents.Controls.Add(this.lblStudentsTitle);
            this.pnlCardStudents.Controls.Add(this.pnlStudentsAccent);
            this.pnlCardStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardStudents.Location = new System.Drawing.Point(0, 0);
            this.pnlCardStudents.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlCardStudents.Name = "pnlCardStudents";
            this.pnlCardStudents.Size = new System.Drawing.Size(212, 110);
            this.pnlCardStudents.TabIndex = 0;
            //
            // lblStudentsValue
            //
            this.lblStudentsValue.AutoSize = true;
            this.lblStudentsValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblStudentsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblStudentsValue.Location = new System.Drawing.Point(20, 44);
            this.lblStudentsValue.Name = "lblStudentsValue";
            this.lblStudentsValue.Size = new System.Drawing.Size(36, 45);
            this.lblStudentsValue.TabIndex = 2;
            this.lblStudentsValue.Text = "0";
            //
            // lblStudentsTitle
            //
            this.lblStudentsTitle.AutoSize = true;
            this.lblStudentsTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStudentsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblStudentsTitle.Location = new System.Drawing.Point(22, 18);
            this.lblStudentsTitle.Name = "lblStudentsTitle";
            this.lblStudentsTitle.Size = new System.Drawing.Size(98, 19);
            this.lblStudentsTitle.TabIndex = 1;
            this.lblStudentsTitle.Text = "Total Students";
            //
            // pnlStudentsAccent
            //
            this.pnlStudentsAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.pnlStudentsAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStudentsAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlStudentsAccent.Name = "pnlStudentsAccent";
            this.pnlStudentsAccent.Size = new System.Drawing.Size(6, 110);
            this.pnlStudentsAccent.TabIndex = 0;
            //
            // pnlCardInstructors
            //
            this.pnlCardInstructors.BackColor = System.Drawing.Color.White;
            this.pnlCardInstructors.Controls.Add(this.lblInstructorsValue);
            this.pnlCardInstructors.Controls.Add(this.lblInstructorsTitle);
            this.pnlCardInstructors.Controls.Add(this.pnlInstructorsAccent);
            this.pnlCardInstructors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardInstructors.Location = new System.Drawing.Point(228, 0);
            this.pnlCardInstructors.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlCardInstructors.Name = "pnlCardInstructors";
            this.pnlCardInstructors.Size = new System.Drawing.Size(212, 110);
            this.pnlCardInstructors.TabIndex = 1;
            //
            // lblInstructorsValue
            //
            this.lblInstructorsValue.AutoSize = true;
            this.lblInstructorsValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblInstructorsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblInstructorsValue.Location = new System.Drawing.Point(20, 44);
            this.lblInstructorsValue.Name = "lblInstructorsValue";
            this.lblInstructorsValue.Size = new System.Drawing.Size(36, 45);
            this.lblInstructorsValue.TabIndex = 2;
            this.lblInstructorsValue.Text = "0";
            //
            // lblInstructorsTitle
            //
            this.lblInstructorsTitle.AutoSize = true;
            this.lblInstructorsTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInstructorsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblInstructorsTitle.Location = new System.Drawing.Point(22, 18);
            this.lblInstructorsTitle.Name = "lblInstructorsTitle";
            this.lblInstructorsTitle.Size = new System.Drawing.Size(77, 19);
            this.lblInstructorsTitle.TabIndex = 1;
            this.lblInstructorsTitle.Text = "Instructors";
            //
            // pnlInstructorsAccent
            //
            this.pnlInstructorsAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.pnlInstructorsAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlInstructorsAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlInstructorsAccent.Name = "pnlInstructorsAccent";
            this.pnlInstructorsAccent.Size = new System.Drawing.Size(6, 110);
            this.pnlInstructorsAccent.TabIndex = 0;
            //
            // pnlCardPrograms
            //
            this.pnlCardPrograms.BackColor = System.Drawing.Color.White;
            this.pnlCardPrograms.Controls.Add(this.lblProgramsValue);
            this.pnlCardPrograms.Controls.Add(this.lblProgramsTitle);
            this.pnlCardPrograms.Controls.Add(this.pnlProgramsAccent);
            this.pnlCardPrograms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardPrograms.Location = new System.Drawing.Point(456, 0);
            this.pnlCardPrograms.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlCardPrograms.Name = "pnlCardPrograms";
            this.pnlCardPrograms.Size = new System.Drawing.Size(212, 110);
            this.pnlCardPrograms.TabIndex = 2;
            //
            // lblProgramsValue
            //
            this.lblProgramsValue.AutoSize = true;
            this.lblProgramsValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblProgramsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblProgramsValue.Location = new System.Drawing.Point(20, 44);
            this.lblProgramsValue.Name = "lblProgramsValue";
            this.lblProgramsValue.Size = new System.Drawing.Size(36, 45);
            this.lblProgramsValue.TabIndex = 2;
            this.lblProgramsValue.Text = "0";
            //
            // lblProgramsTitle
            //
            this.lblProgramsTitle.AutoSize = true;
            this.lblProgramsTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblProgramsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblProgramsTitle.Location = new System.Drawing.Point(22, 18);
            this.lblProgramsTitle.Name = "lblProgramsTitle";
            this.lblProgramsTitle.Size = new System.Drawing.Size(67, 19);
            this.lblProgramsTitle.TabIndex = 1;
            this.lblProgramsTitle.Text = "Programs";
            //
            // pnlProgramsAccent
            //
            this.pnlProgramsAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.pnlProgramsAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlProgramsAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlProgramsAccent.Name = "pnlProgramsAccent";
            this.pnlProgramsAccent.Size = new System.Drawing.Size(6, 110);
            this.pnlProgramsAccent.TabIndex = 0;
            //
            // pnlCardEnrolled
            //
            this.pnlCardEnrolled.BackColor = System.Drawing.Color.White;
            this.pnlCardEnrolled.Controls.Add(this.lblEnrolledValue);
            this.pnlCardEnrolled.Controls.Add(this.lblEnrolledTitle);
            this.pnlCardEnrolled.Controls.Add(this.pnlEnrolledAccent);
            this.pnlCardEnrolled.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardEnrolled.Location = new System.Drawing.Point(684, 0);
            this.pnlCardEnrolled.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCardEnrolled.Name = "pnlCardEnrolled";
            this.pnlCardEnrolled.Size = new System.Drawing.Size(214, 110);
            this.pnlCardEnrolled.TabIndex = 3;
            //
            // lblEnrolledValue
            //
            this.lblEnrolledValue.AutoSize = true;
            this.lblEnrolledValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblEnrolledValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblEnrolledValue.Location = new System.Drawing.Point(20, 44);
            this.lblEnrolledValue.Name = "lblEnrolledValue";
            this.lblEnrolledValue.Size = new System.Drawing.Size(36, 45);
            this.lblEnrolledValue.TabIndex = 2;
            this.lblEnrolledValue.Text = "0";
            //
            // lblEnrolledTitle
            //
            this.lblEnrolledTitle.AutoSize = true;
            this.lblEnrolledTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEnrolledTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblEnrolledTitle.Location = new System.Drawing.Point(22, 18);
            this.lblEnrolledTitle.Name = "lblEnrolledTitle";
            this.lblEnrolledTitle.Size = new System.Drawing.Size(126, 19);
            this.lblEnrolledTitle.TabIndex = 1;
            this.lblEnrolledTitle.Text = "Enrolled This Term";
            //
            // pnlEnrolledAccent
            //
            this.pnlEnrolledAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(51)))), ((int)(((byte)(234)))));
            this.pnlEnrolledAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlEnrolledAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlEnrolledAccent.Name = "pnlEnrolledAccent";
            this.pnlEnrolledAccent.Size = new System.Drawing.Size(6, 110);
            this.pnlEnrolledAccent.TabIndex = 0;
            //
            // pnlRecentWrap
            //
            this.pnlRecentWrap.Controls.Add(this.pnlRecent);
            this.pnlRecentWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecentWrap.Location = new System.Drawing.Point(0, 194);
            this.pnlRecentWrap.Name = "pnlRecentWrap";
            this.pnlRecentWrap.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.pnlRecentWrap.Size = new System.Drawing.Size(914, 387);
            this.pnlRecentWrap.TabIndex = 2;
            //
            // pnlRecent
            //
            this.pnlRecent.BackColor = System.Drawing.Color.White;
            this.pnlRecent.Controls.Add(this.dgvRecent);
            this.pnlRecent.Controls.Add(this.lblRecentBadge);
            this.pnlRecent.Controls.Add(this.lblRecentTitle);
            this.pnlRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecent.Location = new System.Drawing.Point(0, 20);
            this.pnlRecent.Name = "pnlRecent";
            this.pnlRecent.Padding = new System.Windows.Forms.Padding(16);
            this.pnlRecent.Size = new System.Drawing.Size(914, 381);
            this.pnlRecent.TabIndex = 0;
            //
            // dgvRecent
            //
            this.dgvRecent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecent.Location = new System.Drawing.Point(16, 50);
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.Size = new System.Drawing.Size(882, 315);
            this.dgvRecent.TabIndex = 1;
            //
            // 
            // lblRecentBadge
            // 
            this.lblRecentBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRecentBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblRecentBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRecentBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblRecentBadge.Location = new System.Drawing.Point(790, 18);
            this.lblRecentBadge.Name = "lblRecentBadge";
            this.lblRecentBadge.Size = new System.Drawing.Size(108, 24);
            this.lblRecentBadge.TabIndex = 2;
            this.lblRecentBadge.Text = "Sample Preview";
            this.lblRecentBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRecentTitle
            //
            this.lblRecentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblRecentTitle.Location = new System.Drawing.Point(16, 16);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(882, 34);
            this.lblRecentTitle.TabIndex = 0;
            this.lblRecentTitle.Text = "Recently Registered Students";
            //
            // ucDashboard
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.pnlRecentWrap);
            this.Controls.Add(this.tlpCards);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucDashboard";
            this.Size = new System.Drawing.Size(914, 581);
            this.Load += new System.EventHandler(this.ucDashboard_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tlpCards.ResumeLayout(false);
            this.pnlCardStudents.ResumeLayout(false);
            this.pnlCardStudents.PerformLayout();
            this.pnlCardInstructors.ResumeLayout(false);
            this.pnlCardInstructors.PerformLayout();
            this.pnlCardPrograms.ResumeLayout(false);
            this.pnlCardPrograms.PerformLayout();
            this.pnlCardEnrolled.ResumeLayout(false);
            this.pnlCardEnrolled.PerformLayout();
            this.pnlRecentWrap.ResumeLayout(false);
            this.pnlRecent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel pnlCardStudents;
        private System.Windows.Forms.Panel pnlStudentsAccent;
        private System.Windows.Forms.Label lblStudentsTitle;
        private System.Windows.Forms.Label lblStudentsValue;
        private System.Windows.Forms.Panel pnlCardInstructors;
        private System.Windows.Forms.Panel pnlInstructorsAccent;
        private System.Windows.Forms.Label lblInstructorsTitle;
        private System.Windows.Forms.Label lblInstructorsValue;
        private System.Windows.Forms.Panel pnlCardPrograms;
        private System.Windows.Forms.Panel pnlProgramsAccent;
        private System.Windows.Forms.Label lblProgramsTitle;
        private System.Windows.Forms.Label lblProgramsValue;
        private System.Windows.Forms.Panel pnlCardEnrolled;
        private System.Windows.Forms.Panel pnlEnrolledAccent;
        private System.Windows.Forms.Label lblEnrolledTitle;
        private System.Windows.Forms.Label lblEnrolledValue;
        private System.Windows.Forms.Panel pnlRecentWrap;
        private System.Windows.Forms.Panel pnlRecent;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.Label lblRecentBadge;
        private System.Windows.Forms.DataGridView dgvRecent;
    }
}
