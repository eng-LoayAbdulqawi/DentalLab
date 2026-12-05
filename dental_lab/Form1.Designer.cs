namespace dental_lab
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_reports = new System.Windows.Forms.Button();
            this.btn_pyments = new System.Windows.Forms.Button();
            this.btn_doctors = new System.Windows.Forms.Button();
            this.btn_cases = new System.Windows.Forms.Button();
            this.project_name = new System.Windows.Forms.Label();
            this.btn_dashbord = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.total_paid = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.today_total = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.price_total = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.case_total = new System.Windows.Forms.Label();
            this.title_total = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.chartDoctors = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpYear = new System.Windows.Forms.DateTimePicker();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoctors)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(36)))), ((int)(((byte)(58)))));
            this.panel1.Controls.Add(this.btn_reports);
            this.panel1.Controls.Add(this.btn_pyments);
            this.panel1.Controls.Add(this.btn_doctors);
            this.panel1.Controls.Add(this.btn_cases);
            this.panel1.Controls.Add(this.project_name);
            this.panel1.Controls.Add(this.btn_dashbord);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(1215, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(370, 778);
            this.panel1.TabIndex = 0;
            // 
            // btn_reports
            // 
            this.btn_reports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(36)))), ((int)(((byte)(58)))));
            this.btn_reports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_reports.FlatAppearance.BorderSize = 0;
            this.btn_reports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_reports.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_reports.ForeColor = System.Drawing.Color.White;
            this.btn_reports.Location = new System.Drawing.Point(73, 450);
            this.btn_reports.Name = "btn_reports";
            this.btn_reports.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_reports.Size = new System.Drawing.Size(262, 53);
            this.btn_reports.TabIndex = 5;
            this.btn_reports.Text = "التقارير";
            this.btn_reports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_reports.UseVisualStyleBackColor = false;
            // 
            // btn_pyments
            // 
            this.btn_pyments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(36)))), ((int)(((byte)(58)))));
            this.btn_pyments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_pyments.FlatAppearance.BorderSize = 0;
            this.btn_pyments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_pyments.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_pyments.ForeColor = System.Drawing.Color.White;
            this.btn_pyments.Location = new System.Drawing.Point(73, 363);
            this.btn_pyments.Name = "btn_pyments";
            this.btn_pyments.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_pyments.Size = new System.Drawing.Size(262, 53);
            this.btn_pyments.TabIndex = 4;
            this.btn_pyments.Text = "المدفوعات";
            this.btn_pyments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_pyments.UseVisualStyleBackColor = false;
            // 
            // btn_doctors
            // 
            this.btn_doctors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(36)))), ((int)(((byte)(58)))));
            this.btn_doctors.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_doctors.FlatAppearance.BorderSize = 0;
            this.btn_doctors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_doctors.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_doctors.ForeColor = System.Drawing.Color.White;
            this.btn_doctors.Location = new System.Drawing.Point(73, 285);
            this.btn_doctors.Name = "btn_doctors";
            this.btn_doctors.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_doctors.Size = new System.Drawing.Size(262, 53);
            this.btn_doctors.TabIndex = 3;
            this.btn_doctors.Text = "الاطباء";
            this.btn_doctors.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_doctors.UseVisualStyleBackColor = false;
            // 
            // btn_cases
            // 
            this.btn_cases.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(36)))), ((int)(((byte)(58)))));
            this.btn_cases.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cases.FlatAppearance.BorderSize = 0;
            this.btn_cases.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cases.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cases.ForeColor = System.Drawing.Color.White;
            this.btn_cases.Location = new System.Drawing.Point(73, 211);
            this.btn_cases.Name = "btn_cases";
            this.btn_cases.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_cases.Size = new System.Drawing.Size(262, 53);
            this.btn_cases.TabIndex = 2;
            this.btn_cases.Text = "الحالات";
            this.btn_cases.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cases.UseVisualStyleBackColor = false;
            // 
            // project_name
            // 
            this.project_name.AutoSize = true;
            this.project_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.project_name.ForeColor = System.Drawing.Color.White;
            this.project_name.Location = new System.Drawing.Point(54, 25);
            this.project_name.Name = "project_name";
            this.project_name.Size = new System.Drawing.Size(261, 46);
            this.project_name.TabIndex = 1;
            this.project_name.Text = "DentalLab 🦷";
            // 
            // btn_dashbord
            // 
            this.btn_dashbord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(36)))), ((int)(((byte)(58)))));
            this.btn_dashbord.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_dashbord.FlatAppearance.BorderSize = 0;
            this.btn_dashbord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_dashbord.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_dashbord.ForeColor = System.Drawing.Color.White;
            this.btn_dashbord.Location = new System.Drawing.Point(73, 125);
            this.btn_dashbord.Name = "btn_dashbord";
            this.btn_dashbord.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_dashbord.Size = new System.Drawing.Size(262, 53);
            this.btn_dashbord.TabIndex = 0;
            this.btn_dashbord.Text = "لوحة التحكم";
            this.btn_dashbord.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_dashbord.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(36)))), ((int)(((byte)(58)))));
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1215, 123);
            this.panel2.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button1.BackgroundImage")));
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(24, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 66);
            this.button1.TabIndex = 4;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(482, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(219, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "نظام اداة الحالات والحسابات";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(453, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(263, 46);
            this.label2.TabIndex = 2;
            this.label2.Text = "ادرة معمل الاتقان";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.total_paid);
            this.panel3.Controls.Add(this.label4);
            this.panel3.ForeColor = System.Drawing.Color.Black;
            this.panel3.Location = new System.Drawing.Point(60, 614);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(235, 117);
            this.panel3.TabIndex = 2;
            // 
            // total_paid
            // 
            this.total_paid.AutoSize = true;
            this.total_paid.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.total_paid.Location = new System.Drawing.Point(93, 70);
            this.total_paid.Name = "total_paid";
            this.total_paid.Size = new System.Drawing.Size(28, 30);
            this.total_paid.TabIndex = 1;
            this.total_paid.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(22, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(173, 36);
            this.label4.TabIndex = 0;
            this.label4.Text = "اجمالي المدفوع";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.today_total);
            this.panel4.Controls.Add(this.label6);
            this.panel4.ForeColor = System.Drawing.Color.Black;
            this.panel4.Location = new System.Drawing.Point(657, 614);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(235, 127);
            this.panel4.TabIndex = 3;
            // 
            // today_total
            // 
            this.today_total.AutoSize = true;
            this.today_total.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.today_total.Location = new System.Drawing.Point(93, 70);
            this.today_total.Name = "today_total";
            this.today_total.Size = new System.Drawing.Size(28, 30);
            this.today_total.TabIndex = 1;
            this.today_total.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(41, 23);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(135, 36);
            this.label6.TabIndex = 0;
            this.label6.Text = "حالات اليوم";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.White;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel5.Controls.Add(this.price_total);
            this.panel5.Controls.Add(this.label8);
            this.panel5.ForeColor = System.Drawing.Color.Black;
            this.panel5.Location = new System.Drawing.Point(365, 614);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(235, 117);
            this.panel5.TabIndex = 4;
            this.panel5.UseWaitCursor = true;
            // 
            // price_total
            // 
            this.price_total.AutoSize = true;
            this.price_total.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price_total.Location = new System.Drawing.Point(96, 70);
            this.price_total.Name = "price_total";
            this.price_total.Size = new System.Drawing.Size(28, 30);
            this.price_total.TabIndex = 1;
            this.price_total.Text = "0";
            this.price_total.UseWaitCursor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(3, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(224, 36);
            this.label8.TabIndex = 0;
            this.label8.Text = "اجمالي قيمة الاعمال";
            this.label8.UseWaitCursor = true;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.White;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel6.Controls.Add(this.case_total);
            this.panel6.Controls.Add(this.title_total);
            this.panel6.ForeColor = System.Drawing.Color.Black;
            this.panel6.Location = new System.Drawing.Point(954, 614);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(235, 127);
            this.panel6.TabIndex = 5;
            // 
            // case_total
            // 
            this.case_total.AutoSize = true;
            this.case_total.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.case_total.Location = new System.Drawing.Point(93, 70);
            this.case_total.Name = "case_total";
            this.case_total.Size = new System.Drawing.Size(28, 30);
            this.case_total.TabIndex = 1;
            this.case_total.Text = "0";
            // 
            // title_total
            // 
            this.title_total.AutoSize = true;
            this.title_total.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title_total.Location = new System.Drawing.Point(33, 23);
            this.title_total.Name = "title_total";
            this.title_total.Size = new System.Drawing.Size(156, 36);
            this.title_total.TabIndex = 0;
            this.title_total.Text = "الحالات الكلية";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Showcard Gothic", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(999, 142);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(187, 50);
            this.label11.TabIndex = 6;
            this.label11.Text = "لوحة التحكم";
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.dtpYear);
            this.panel7.Controls.Add(this.chartDoctors);
            this.panel7.Controls.Add(this.cmbMonth);
            this.panel7.Controls.Add(this.label12);
            this.panel7.Location = new System.Drawing.Point(35, 162);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(901, 341);
            this.panel7.TabIndex = 7;
            // 
            // chartDoctors
            // 
            chartArea3.Name = "ChartArea1";
            this.chartDoctors.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartDoctors.Legends.Add(legend3);
            this.chartDoctors.Location = new System.Drawing.Point(79, 41);
            this.chartDoctors.Name = "chartDoctors";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartDoctors.Series.Add(series3);
            this.chartDoctors.Size = new System.Drawing.Size(724, 300);
            this.chartDoctors.TabIndex = 2;
            this.chartDoctors.Text = "chart1";
            // 
            // cmbMonth
            // 
            this.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMonth.FormattingEnabled = true;
            this.cmbMonth.Location = new System.Drawing.Point(643, 4);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbMonth.Size = new System.Drawing.Size(121, 28);
            this.cmbMonth.TabIndex = 1;
            this.cmbMonth.SelectedIndexChanged += new System.EventHandler(this.cmbMonth_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(823, 12);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(62, 20);
            this.label12.TabIndex = 0;
            this.label12.Text = "احصائيات";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(941, 536);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 39);
            this.label1.TabIndex = 2;
            this.label1.Text = "احصائيات هذا الشهر";
            // 
            // dtpYear
            // 
            this.dtpYear.CustomFormat = "yyyy";
            this.dtpYear.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpYear.Location = new System.Drawing.Point(499, 4);
            this.dtpYear.Name = "dtpYear";
            this.dtpYear.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpYear.RightToLeftLayout = true;
            this.dtpYear.ShowUpDown = true;
            this.dtpYear.Size = new System.Drawing.Size(105, 26);
            this.dtpYear.TabIndex = 3;
            this.dtpYear.ValueChanged += new System.EventHandler(this.dtpYear_ValueChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1585, 778);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel7);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.RightToLeftLayout = true;
            this.Text = "                                                       ";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoctors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label project_name;
        private System.Windows.Forms.Button btn_dashbord;
        private System.Windows.Forms.Button btn_reports;
        private System.Windows.Forms.Button btn_pyments;
        private System.Windows.Forms.Button btn_doctors;
        private System.Windows.Forms.Button btn_cases;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label total_paid;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label today_total;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label price_total;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label case_total;
        private System.Windows.Forms.Label title_total;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoctors;
        private System.Windows.Forms.ComboBox cmbMonth;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpYear;
    }
}

