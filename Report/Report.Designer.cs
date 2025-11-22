
namespace Report
{
    partial class Report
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Report));
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.Subject = new Guna.UI.WinForms.GunaComboBox();
            this.ClassCombo = new Guna.UI.WinForms.GunaComboBox();
            this.Grade = new Guna.UI.WinForms.GunaComboBox();
            this.Remarks = new Guna.UI.WinForms.GunaComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtStudentID = new Guna.UI.WinForms.GunaTextBox();
            this.txtName = new Guna.UI.WinForms.GunaTextBox();
            this.txtTotal = new Guna.UI.WinForms.GunaTextBox();
            this.txtExam = new Guna.UI.WinForms.GunaTextBox();
            this.txtClassScore = new Guna.UI.WinForms.GunaTextBox();
            this.txtPosition = new Guna.UI.WinForms.GunaTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.btnViewExams = new Guna.UI.WinForms.GunaButton();
            this.btnSave = new Guna.UI.WinForms.GunaButton();
            this.btnUpdate = new Guna.UI.WinForms.GunaButton();
            this.btnDeleteExams = new Guna.UI.WinForms.GunaButton();
            this.btnResetExam = new Guna.UI.WinForms.GunaButton();
            this.btnPrint = new Guna.UI.WinForms.GunaButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(5, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(220, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Report Card";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(224, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(76, 42);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(557, 60);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(790, 693);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gray;
            this.panel1.Location = new System.Drawing.Point(548, 60);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(3, 900);
            this.panel1.TabIndex = 3;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(896, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 42);
            this.label2.TabIndex = 4;
            this.label2.Text = "Results";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(11, 132);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 24);
            this.label3.TabIndex = 5;
            this.label3.Text = "StudentID";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(8, 204);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 24);
            this.label4.TabIndex = 6;
            this.label4.Text = "Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(18, 526);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(113, 24);
            this.label5.TabIndex = 7;
            this.label5.Text = "Class Score";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(22, 587);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(118, 24);
            this.label7.TabIndex = 9;
            this.label7.Text = "Exam Score";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(22, 713);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(82, 24);
            this.label8.TabIndex = 10;
            this.label8.Text = "Position";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(22, 656);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(111, 24);
            this.label9.TabIndex = 11;
            this.label9.Text = "Total Score";
            // 
            // Subject
            // 
            this.Subject.BackColor = System.Drawing.Color.Transparent;
            this.Subject.BaseColor = System.Drawing.Color.White;
            this.Subject.BorderColor = System.Drawing.Color.Silver;
            this.Subject.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Subject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Subject.FocusedColor = System.Drawing.Color.Empty;
            this.Subject.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Subject.ForeColor = System.Drawing.Color.Black;
            this.Subject.FormattingEnabled = true;
            this.Subject.Items.AddRange(new object[] {
            "English",
            "Maths",
            "Science",
            "Social Studies",
            "RME",
            "ICT",
            "OWOP",
            "History",
            "Creative Arts"});
            this.Subject.Location = new System.Drawing.Point(92, 345);
            this.Subject.Name = "Subject";
            this.Subject.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.Subject.OnHoverItemForeColor = System.Drawing.Color.White;
            this.Subject.Radius = 12;
            this.Subject.Size = new System.Drawing.Size(175, 30);
            this.Subject.TabIndex = 18;
            // 
            // ClassCombo
            // 
            this.ClassCombo.BackColor = System.Drawing.Color.Transparent;
            this.ClassCombo.BaseColor = System.Drawing.Color.White;
            this.ClassCombo.BorderColor = System.Drawing.Color.Silver;
            this.ClassCombo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.ClassCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ClassCombo.FocusedColor = System.Drawing.Color.Empty;
            this.ClassCombo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClassCombo.ForeColor = System.Drawing.Color.Black;
            this.ClassCombo.FormattingEnabled = true;
            this.ClassCombo.Items.AddRange(new object[] {
            "Primary One",
            "Primary Two",
            "Primary Three",
            "Primary Four",
            "Primary Five",
            "Primary Six"});
            this.ClassCombo.Location = new System.Drawing.Point(80, 275);
            this.ClassCombo.Name = "ClassCombo";
            this.ClassCombo.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.ClassCombo.OnHoverItemForeColor = System.Drawing.Color.White;
            this.ClassCombo.Radius = 12;
            this.ClassCombo.Size = new System.Drawing.Size(198, 30);
            this.ClassCombo.TabIndex = 17;
            // 
            // Grade
            // 
            this.Grade.BackColor = System.Drawing.Color.Transparent;
            this.Grade.BaseColor = System.Drawing.Color.White;
            this.Grade.BorderColor = System.Drawing.Color.Silver;
            this.Grade.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Grade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Grade.FocusedColor = System.Drawing.Color.Empty;
            this.Grade.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Grade.ForeColor = System.Drawing.Color.Black;
            this.Grade.FormattingEnabled = true;
            this.Grade.Items.AddRange(new object[] {
            "A",
            "B+",
            "B",
            "C+",
            "C",
            "D",
            "E",
            "F"});
            this.Grade.Location = new System.Drawing.Point(388, 131);
            this.Grade.Name = "Grade";
            this.Grade.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.Grade.OnHoverItemForeColor = System.Drawing.Color.White;
            this.Grade.Radius = 12;
            this.Grade.Size = new System.Drawing.Size(154, 30);
            this.Grade.TabIndex = 20;
            // 
            // Remarks
            // 
            this.Remarks.BackColor = System.Drawing.Color.Transparent;
            this.Remarks.BaseColor = System.Drawing.Color.White;
            this.Remarks.BorderColor = System.Drawing.Color.Silver;
            this.Remarks.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Remarks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Remarks.FocusedColor = System.Drawing.Color.Empty;
            this.Remarks.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Remarks.ForeColor = System.Drawing.Color.Black;
            this.Remarks.FormattingEnabled = true;
            this.Remarks.Items.AddRange(new object[] {
            "Excellent",
            "Very Good",
            "Good",
            "High Average",
            "Low Average",
            "Low",
            "Lower",
            "Lowest"});
            this.Remarks.Location = new System.Drawing.Point(409, 204);
            this.Remarks.Name = "Remarks";
            this.Remarks.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.Remarks.OnHoverItemForeColor = System.Drawing.Color.White;
            this.Remarks.Radius = 12;
            this.Remarks.Size = new System.Drawing.Size(133, 30);
            this.Remarks.TabIndex = 19;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(14, 276);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 24);
            this.label6.TabIndex = 21;
            this.label6.Text = "Class";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(15, 346);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(77, 24);
            this.label10.TabIndex = 22;
            this.label10.Text = "Subject";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(316, 137);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(66, 24);
            this.label11.TabIndex = 23;
            this.label11.Text = "Grade";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(316, 208);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(90, 24);
            this.label12.TabIndex = 24;
            this.label12.Text = "Remarks";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Location = new System.Drawing.Point(297, 60);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(3, 900);
            this.panel2.TabIndex = 25;
            // 
            // txtStudentID
            // 
            this.txtStudentID.BackColor = System.Drawing.Color.Transparent;
            this.txtStudentID.BaseColor = System.Drawing.Color.White;
            this.txtStudentID.BorderColor = System.Drawing.Color.Silver;
            this.txtStudentID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtStudentID.FocusedBaseColor = System.Drawing.Color.White;
            this.txtStudentID.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtStudentID.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtStudentID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStudentID.Location = new System.Drawing.Point(118, 132);
            this.txtStudentID.Name = "txtStudentID";
            this.txtStudentID.PasswordChar = '\0';
            this.txtStudentID.Radius = 12;
            this.txtStudentID.SelectedText = "";
            this.txtStudentID.Size = new System.Drawing.Size(160, 30);
            this.txtStudentID.TabIndex = 26;
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.Transparent;
            this.txtName.BaseColor = System.Drawing.Color.White;
            this.txtName.BorderColor = System.Drawing.Color.Silver;
            this.txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtName.FocusedBaseColor = System.Drawing.Color.White;
            this.txtName.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtName.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtName.Location = new System.Drawing.Point(80, 204);
            this.txtName.Name = "txtName";
            this.txtName.PasswordChar = '\0';
            this.txtName.Radius = 12;
            this.txtName.SelectedText = "";
            this.txtName.Size = new System.Drawing.Size(198, 30);
            this.txtName.TabIndex = 27;
            // 
            // txtTotal
            // 
            this.txtTotal.BackColor = System.Drawing.Color.Transparent;
            this.txtTotal.BaseColor = System.Drawing.Color.White;
            this.txtTotal.BorderColor = System.Drawing.Color.Silver;
            this.txtTotal.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTotal.FocusedBaseColor = System.Drawing.Color.White;
            this.txtTotal.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtTotal.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.ForeColor = System.Drawing.Color.Black;
            this.txtTotal.Location = new System.Drawing.Point(136, 656);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.PasswordChar = '\0';
            this.txtTotal.Radius = 12;
            this.txtTotal.SelectedText = "";
            this.txtTotal.Size = new System.Drawing.Size(90, 28);
            this.txtTotal.TabIndex = 28;
            // 
            // txtExam
            // 
            this.txtExam.BackColor = System.Drawing.Color.Transparent;
            this.txtExam.BaseColor = System.Drawing.Color.White;
            this.txtExam.BorderColor = System.Drawing.Color.Silver;
            this.txtExam.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtExam.FocusedBaseColor = System.Drawing.Color.White;
            this.txtExam.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtExam.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtExam.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExam.ForeColor = System.Drawing.Color.Black;
            this.txtExam.Location = new System.Drawing.Point(141, 587);
            this.txtExam.Name = "txtExam";
            this.txtExam.PasswordChar = '\0';
            this.txtExam.Radius = 12;
            this.txtExam.SelectedText = "";
            this.txtExam.Size = new System.Drawing.Size(81, 28);
            this.txtExam.TabIndex = 29;
            // 
            // txtClassScore
            // 
            this.txtClassScore.BackColor = System.Drawing.Color.Transparent;
            this.txtClassScore.BaseColor = System.Drawing.Color.White;
            this.txtClassScore.BorderColor = System.Drawing.Color.Silver;
            this.txtClassScore.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtClassScore.FocusedBaseColor = System.Drawing.Color.White;
            this.txtClassScore.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtClassScore.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtClassScore.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClassScore.ForeColor = System.Drawing.Color.Black;
            this.txtClassScore.Location = new System.Drawing.Point(137, 526);
            this.txtClassScore.Name = "txtClassScore";
            this.txtClassScore.PasswordChar = '\0';
            this.txtClassScore.Radius = 12;
            this.txtClassScore.SelectedText = "";
            this.txtClassScore.Size = new System.Drawing.Size(85, 28);
            this.txtClassScore.TabIndex = 30;
            // 
            // txtPosition
            // 
            this.txtPosition.BackColor = System.Drawing.Color.Transparent;
            this.txtPosition.BaseColor = System.Drawing.Color.White;
            this.txtPosition.BorderColor = System.Drawing.Color.Silver;
            this.txtPosition.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPosition.FocusedBaseColor = System.Drawing.Color.White;
            this.txtPosition.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtPosition.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtPosition.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPosition.ForeColor = System.Drawing.Color.Black;
            this.txtPosition.Location = new System.Drawing.Point(137, 713);
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.PasswordChar = '\0';
            this.txtPosition.Radius = 12;
            this.txtPosition.SelectedText = "";
            this.txtPosition.Size = new System.Drawing.Size(85, 28);
            this.txtPosition.TabIndex = 31;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Pristina", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(19, 85);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(52, 18);
            this.label13.TabIndex = 32;
            this.label13.Text = "*Details*";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Pristina", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(22, 485);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(90, 21);
            this.label14.TabIndex = 33;
            this.label14.Text = "*Performance*";
            // 
            // btnViewExams
            // 
            this.btnViewExams.AnimationHoverSpeed = 0.07F;
            this.btnViewExams.AnimationSpeed = 0.03F;
            this.btnViewExams.BackColor = System.Drawing.Color.Transparent;
            this.btnViewExams.BaseColor = System.Drawing.Color.DimGray;
            this.btnViewExams.BorderColor = System.Drawing.Color.Black;
            this.btnViewExams.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnViewExams.FocusedColor = System.Drawing.Color.Empty;
            this.btnViewExams.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewExams.ForeColor = System.Drawing.Color.White;
            this.btnViewExams.Image = ((System.Drawing.Image)(resources.GetObject("btnViewExams.Image")));
            this.btnViewExams.ImageSize = new System.Drawing.Size(19, 19);
            this.btnViewExams.Location = new System.Drawing.Point(437, 711);
            this.btnViewExams.Name = "btnViewExams";
            this.btnViewExams.OnHoverBaseColor = System.Drawing.Color.Silver;
            this.btnViewExams.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnViewExams.OnHoverForeColor = System.Drawing.Color.White;
            this.btnViewExams.OnHoverImage = null;
            this.btnViewExams.OnPressedColor = System.Drawing.Color.Black;
            this.btnViewExams.Radius = 15;
            this.btnViewExams.Size = new System.Drawing.Size(111, 42);
            this.btnViewExams.TabIndex = 59;
            this.btnViewExams.Text = "View";
            this.btnViewExams.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnSave
            // 
            this.btnSave.AnimationHoverSpeed = 0.07F;
            this.btnSave.AnimationSpeed = 0.03F;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BaseColor = System.Drawing.Color.DimGray;
            this.btnSave.BorderColor = System.Drawing.Color.Black;
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnSave.FocusedColor = System.Drawing.Color.Empty;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageSize = new System.Drawing.Size(19, 19);
            this.btnSave.Location = new System.Drawing.Point(300, 549);
            this.btnSave.Name = "btnSave";
            this.btnSave.OnHoverBaseColor = System.Drawing.Color.Silver;
            this.btnSave.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnSave.OnHoverForeColor = System.Drawing.Color.White;
            this.btnSave.OnHoverImage = null;
            this.btnSave.OnPressedColor = System.Drawing.Color.Black;
            this.btnSave.Radius = 15;
            this.btnSave.Size = new System.Drawing.Size(111, 42);
            this.btnSave.TabIndex = 58;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnUpdate
            // 
            this.btnUpdate.AnimationHoverSpeed = 0.07F;
            this.btnUpdate.AnimationSpeed = 0.03F;
            this.btnUpdate.BackColor = System.Drawing.Color.Transparent;
            this.btnUpdate.BaseColor = System.Drawing.Color.DimGray;
            this.btnUpdate.BorderColor = System.Drawing.Color.Black;
            this.btnUpdate.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnUpdate.FocusedColor = System.Drawing.Color.Empty;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Image = ((System.Drawing.Image)(resources.GetObject("btnUpdate.Image")));
            this.btnUpdate.ImageSize = new System.Drawing.Size(19, 19);
            this.btnUpdate.Location = new System.Drawing.Point(431, 549);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.OnHoverBaseColor = System.Drawing.Color.Silver;
            this.btnUpdate.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnUpdate.OnHoverForeColor = System.Drawing.Color.White;
            this.btnUpdate.OnHoverImage = null;
            this.btnUpdate.OnPressedColor = System.Drawing.Color.Black;
            this.btnUpdate.Radius = 15;
            this.btnUpdate.Size = new System.Drawing.Size(111, 42);
            this.btnUpdate.TabIndex = 57;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnDeleteExams
            // 
            this.btnDeleteExams.AnimationHoverSpeed = 0.07F;
            this.btnDeleteExams.AnimationSpeed = 0.03F;
            this.btnDeleteExams.BackColor = System.Drawing.Color.Transparent;
            this.btnDeleteExams.BaseColor = System.Drawing.Color.DimGray;
            this.btnDeleteExams.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteExams.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnDeleteExams.FocusedColor = System.Drawing.Color.Empty;
            this.btnDeleteExams.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteExams.ForeColor = System.Drawing.Color.White;
            this.btnDeleteExams.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleteExams.Image")));
            this.btnDeleteExams.ImageSize = new System.Drawing.Size(19, 19);
            this.btnDeleteExams.Location = new System.Drawing.Point(431, 620);
            this.btnDeleteExams.Name = "btnDeleteExams";
            this.btnDeleteExams.OnHoverBaseColor = System.Drawing.Color.Silver;
            this.btnDeleteExams.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnDeleteExams.OnHoverForeColor = System.Drawing.Color.White;
            this.btnDeleteExams.OnHoverImage = null;
            this.btnDeleteExams.OnPressedColor = System.Drawing.Color.Black;
            this.btnDeleteExams.Radius = 15;
            this.btnDeleteExams.Size = new System.Drawing.Size(111, 42);
            this.btnDeleteExams.TabIndex = 56;
            this.btnDeleteExams.Text = "Delete";
            this.btnDeleteExams.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnResetExam
            // 
            this.btnResetExam.AnimationHoverSpeed = 0.07F;
            this.btnResetExam.AnimationSpeed = 0.03F;
            this.btnResetExam.BackColor = System.Drawing.Color.Transparent;
            this.btnResetExam.BaseColor = System.Drawing.Color.DimGray;
            this.btnResetExam.BorderColor = System.Drawing.Color.Black;
            this.btnResetExam.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnResetExam.FocusedColor = System.Drawing.Color.Empty;
            this.btnResetExam.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetExam.ForeColor = System.Drawing.Color.White;
            this.btnResetExam.Image = ((System.Drawing.Image)(resources.GetObject("btnResetExam.Image")));
            this.btnResetExam.ImageSize = new System.Drawing.Size(19, 19);
            this.btnResetExam.Location = new System.Drawing.Point(300, 620);
            this.btnResetExam.Name = "btnResetExam";
            this.btnResetExam.OnHoverBaseColor = System.Drawing.Color.Silver;
            this.btnResetExam.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnResetExam.OnHoverForeColor = System.Drawing.Color.White;
            this.btnResetExam.OnHoverImage = null;
            this.btnResetExam.OnPressedColor = System.Drawing.Color.Black;
            this.btnResetExam.Radius = 15;
            this.btnResetExam.Size = new System.Drawing.Size(111, 42);
            this.btnResetExam.TabIndex = 55;
            this.btnResetExam.Text = "Reset";
            this.btnResetExam.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnPrint
            // 
            this.btnPrint.AnimationHoverSpeed = 0.07F;
            this.btnPrint.AnimationSpeed = 0.03F;
            this.btnPrint.BackColor = System.Drawing.Color.Transparent;
            this.btnPrint.BaseColor = System.Drawing.Color.DimGray;
            this.btnPrint.BorderColor = System.Drawing.Color.Black;
            this.btnPrint.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnPrint.FocusedColor = System.Drawing.Color.Empty;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.Image")));
            this.btnPrint.ImageSize = new System.Drawing.Size(19, 19);
            this.btnPrint.Location = new System.Drawing.Point(300, 711);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.OnHoverBaseColor = System.Drawing.Color.Silver;
            this.btnPrint.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnPrint.OnHoverForeColor = System.Drawing.Color.White;
            this.btnPrint.OnHoverImage = null;
            this.btnPrint.OnPressedColor = System.Drawing.Color.Black;
            this.btnPrint.Radius = 15;
            this.btnPrint.Size = new System.Drawing.Size(111, 42);
            this.btnPrint.TabIndex = 60;
            this.btnPrint.Text = "Print";
            this.btnPrint.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnViewExams);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDeleteExams);
            this.Controls.Add(this.btnResetExam);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txtPosition);
            this.Controls.Add(this.txtClassScore);
            this.Controls.Add(this.txtExam);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtStudentID);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Grade);
            this.Controls.Add(this.Remarks);
            this.Controls.Add(this.Subject);
            this.Controls.Add(this.ClassCombo);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "Report";
            this.Size = new System.Drawing.Size(1366, 768);
            this.Load += new System.EventHandler(this.Report_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private Guna.UI.WinForms.GunaComboBox Subject;
        private Guna.UI.WinForms.GunaComboBox ClassCombo;
        private Guna.UI.WinForms.GunaComboBox Grade;
        private Guna.UI.WinForms.GunaComboBox Remarks;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI.WinForms.GunaTextBox txtStudentID;
        private Guna.UI.WinForms.GunaTextBox txtName;
        private Guna.UI.WinForms.GunaTextBox txtTotal;
        private Guna.UI.WinForms.GunaTextBox txtExam;
        private Guna.UI.WinForms.GunaTextBox txtClassScore;
        private Guna.UI.WinForms.GunaTextBox txtPosition;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private Guna.UI.WinForms.GunaButton btnViewExams;
        private Guna.UI.WinForms.GunaButton btnSave;
        private Guna.UI.WinForms.GunaButton btnUpdate;
        private Guna.UI.WinForms.GunaButton btnDeleteExams;
        private Guna.UI.WinForms.GunaButton btnResetExam;
        private Guna.UI.WinForms.GunaButton btnPrint;
    }
}
