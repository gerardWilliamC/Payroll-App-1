namespace Payroll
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
            this.emnum = new System.Windows.Forms.Label();
            this.dep = new System.Windows.Forms.Label();
            this.birh = new System.Windows.Forms.Label();
            this.binh = new System.Windows.Forms.Label();
            this.bii = new System.Windows.Forms.Label();
            this.ebi = new System.Windows.Forms.GroupBox();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.txtEmployeeStatus = new System.Windows.Forms.TextBox();
            this.txtQualifiedDependentStatus = new System.Windows.Forms.TextBox();
            this.txtPayDate = new System.Windows.Forms.TextBox();
            this.txtCivilStatus = new System.Windows.Forms.TextBox();
            this.txtEmployeeNumber = new System.Windows.Forms.TextBox();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.qds = new System.Windows.Forms.Label();
            this.pd = new System.Windows.Forms.Label();
            this.fn = new System.Windows.Forms.Label();
            this.cs = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.des = new System.Windows.Forms.Label();
            this.sn = new System.Windows.Forms.Label();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.es = new System.Windows.Forms.Label();
            this.mn = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.bi = new System.Windows.Forms.GroupBox();
            this.txtBIincomepercutoff = new System.Windows.Forms.TextBox();
            this.txtBIrateperhour = new System.Windows.Forms.TextBox();
            this.txtBIhourspercutoff = new System.Windows.Forms.TextBox();
            this.oi = new System.Windows.Forms.GroupBox();
            this.txtOIincomepercutoff = new System.Windows.Forms.TextBox();
            this.oirh = new System.Windows.Forms.Label();
            this.txtOIrateperhour = new System.Windows.Forms.TextBox();
            this.oii = new System.Windows.Forms.Label();
            this.txtOIhourspercutoff = new System.Windows.Forms.TextBox();
            this.oinh = new System.Windows.Forms.Label();
            this.si = new System.Windows.Forms.GroupBox();
            this.txtSIgrossincome = new System.Windows.Forms.TextBox();
            this.txtSInetincome = new System.Windows.Forms.TextBox();
            this.sini = new System.Windows.Forms.Label();
            this.sigi = new System.Windows.Forms.Label();
            this.rd = new System.Windows.Forms.GroupBox();
            this.txtRDincometaxcontribution = new System.Windows.Forms.TextBox();
            this.txtRDpagibigcontribution = new System.Windows.Forms.TextBox();
            this.rditc = new System.Windows.Forms.Label();
            this.txtRDssscontribution = new System.Windows.Forms.TextBox();
            this.txtRDphilhealthcontribution = new System.Windows.Forms.TextBox();
            this.rdphc = new System.Windows.Forms.Label();
            this.rdpc = new System.Windows.Forms.Label();
            this.rdsssc = new System.Windows.Forms.Label();
            this.od = new System.Windows.Forms.GroupBox();
            this.txtODotherloans = new System.Windows.Forms.TextBox();
            this.txtODsalaryloan = new System.Windows.Forms.TextBox();
            this.txtODfacultysavingsloan = new System.Windows.Forms.TextBox();
            this.txtODfacultysavingsdeposit = new System.Windows.Forms.TextBox();
            this.txtODsssloan = new System.Windows.Forms.TextBox();
            this.txtODpagibigloan = new System.Windows.Forms.TextBox();
            this.odol = new System.Windows.Forms.Label();
            this.odfsl = new System.Windows.Forms.Label();
            this.odsl = new System.Windows.Forms.Label();
            this.odpl = new System.Windows.Forms.Label();
            this.odfsd = new System.Windows.Forms.Label();
            this.odsssl = new System.Windows.Forms.Label();
            this.ds = new System.Windows.Forms.GroupBox();
            this.txtDStotaldeductions = new System.Windows.Forms.TextBox();
            this.dstd = new System.Windows.Forms.Label();
            this.hi = new System.Windows.Forms.GroupBox();
            this.txtHIincomepercutoff = new System.Windows.Forms.TextBox();
            this.txtHIrateperhour = new System.Windows.Forms.TextBox();
            this.txtHIhourspercutoff = new System.Windows.Forms.TextBox();
            this.hirh = new System.Windows.Forms.Label();
            this.hinh = new System.Windows.Forms.Label();
            this.hii = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnPrintPayslip = new System.Windows.Forms.Button();
            this.btnPreviewDetails = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.ebi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.bi.SuspendLayout();
            this.oi.SuspendLayout();
            this.si.SuspendLayout();
            this.rd.SuspendLayout();
            this.od.SuspendLayout();
            this.ds.SuspendLayout();
            this.hi.SuspendLayout();
            this.SuspendLayout();
            // 
            // emnum
            // 
            this.emnum.AutoSize = true;
            this.emnum.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emnum.Location = new System.Drawing.Point(892, 244);
            this.emnum.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.emnum.Name = "emnum";
            this.emnum.Size = new System.Drawing.Size(194, 24);
            this.emnum.TabIndex = 1;
            this.emnum.Text = "Employee Number";
            // 
            // dep
            // 
            this.dep.AutoSize = true;
            this.dep.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dep.Location = new System.Drawing.Point(954, 333);
            this.dep.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.dep.Name = "dep";
            this.dep.Size = new System.Drawing.Size(128, 24);
            this.dep.TabIndex = 2;
            this.dep.Text = "Department";
            // 
            // birh
            // 
            this.birh.AutoSize = true;
            this.birh.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.birh.Location = new System.Drawing.Point(60, 62);
            this.birh.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.birh.Name = "birh";
            this.birh.Size = new System.Drawing.Size(122, 24);
            this.birh.TabIndex = 3;
            this.birh.Text = "Rate / Hour";
            // 
            // binh
            // 
            this.binh.AutoSize = true;
            this.binh.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.binh.Location = new System.Drawing.Point(60, 98);
            this.binh.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.binh.Name = "binh";
            this.binh.Size = new System.Drawing.Size(153, 48);
            this.binh.TabIndex = 4;
            this.binh.Text = "No. of Hours / \r\nCut Off";
            // 
            // bii
            // 
            this.bii.AutoSize = true;
            this.bii.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bii.Location = new System.Drawing.Point(60, 156);
            this.bii.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.bii.Name = "bii";
            this.bii.Size = new System.Drawing.Size(102, 48);
            this.bii.TabIndex = 5;
            this.bii.Text = "Income / \r\nCut Off";
            // 
            // ebi
            // 
            this.ebi.Controls.Add(this.txtDesignation);
            this.ebi.Controls.Add(this.txtEmployeeStatus);
            this.ebi.Controls.Add(this.txtQualifiedDependentStatus);
            this.ebi.Controls.Add(this.txtPayDate);
            this.ebi.Controls.Add(this.txtCivilStatus);
            this.ebi.Controls.Add(this.txtEmployeeNumber);
            this.ebi.Controls.Add(this.txtDepartment);
            this.ebi.Controls.Add(this.pictureBox1);
            this.ebi.Controls.Add(this.emnum);
            this.ebi.Controls.Add(this.dep);
            this.ebi.Controls.Add(this.qds);
            this.ebi.Controls.Add(this.pd);
            this.ebi.Controls.Add(this.fn);
            this.ebi.Controls.Add(this.cs);
            this.ebi.Controls.Add(this.txtMiddleName);
            this.ebi.Controls.Add(this.des);
            this.ebi.Controls.Add(this.sn);
            this.ebi.Controls.Add(this.txtSurname);
            this.ebi.Controls.Add(this.es);
            this.ebi.Controls.Add(this.mn);
            this.ebi.Controls.Add(this.txtFirstName);
            this.ebi.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ebi.Location = new System.Drawing.Point(96, 90);
            this.ebi.Margin = new System.Windows.Forms.Padding(6);
            this.ebi.Name = "ebi";
            this.ebi.Padding = new System.Windows.Forms.Padding(6);
            this.ebi.Size = new System.Drawing.Size(1150, 463);
            this.ebi.TabIndex = 12;
            this.ebi.TabStop = false;
            this.ebi.Text = "EMPLOYEE BASIC INFO";
            // 
            // txtDesignation
            // 
            this.txtDesignation.Location = new System.Drawing.Point(346, 387);
            this.txtDesignation.Margin = new System.Windows.Forms.Padding(6);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(380, 37);
            this.txtDesignation.TabIndex = 29;
            // 
            // txtEmployeeStatus
            // 
            this.txtEmployeeStatus.Location = new System.Drawing.Point(346, 340);
            this.txtEmployeeStatus.Margin = new System.Windows.Forms.Padding(6);
            this.txtEmployeeStatus.Name = "txtEmployeeStatus";
            this.txtEmployeeStatus.Size = new System.Drawing.Size(380, 37);
            this.txtEmployeeStatus.TabIndex = 27;
            // 
            // txtQualifiedDependentStatus
            // 
            this.txtQualifiedDependentStatus.Location = new System.Drawing.Point(346, 248);
            this.txtQualifiedDependentStatus.Margin = new System.Windows.Forms.Padding(6);
            this.txtQualifiedDependentStatus.Name = "txtQualifiedDependentStatus";
            this.txtQualifiedDependentStatus.Size = new System.Drawing.Size(380, 37);
            this.txtQualifiedDependentStatus.TabIndex = 26;
            // 
            // txtPayDate
            // 
            this.txtPayDate.Location = new System.Drawing.Point(346, 294);
            this.txtPayDate.Margin = new System.Windows.Forms.Padding(6);
            this.txtPayDate.Name = "txtPayDate";
            this.txtPayDate.Size = new System.Drawing.Size(380, 37);
            this.txtPayDate.TabIndex = 25;
            // 
            // txtCivilStatus
            // 
            this.txtCivilStatus.Location = new System.Drawing.Point(346, 202);
            this.txtCivilStatus.Margin = new System.Windows.Forms.Padding(6);
            this.txtCivilStatus.Name = "txtCivilStatus";
            this.txtCivilStatus.Size = new System.Drawing.Size(380, 37);
            this.txtCivilStatus.TabIndex = 24;
            // 
            // txtEmployeeNumber
            // 
            this.txtEmployeeNumber.Location = new System.Drawing.Point(826, 281);
            this.txtEmployeeNumber.Margin = new System.Windows.Forms.Padding(6);
            this.txtEmployeeNumber.Name = "txtEmployeeNumber";
            this.txtEmployeeNumber.Size = new System.Drawing.Size(248, 37);
            this.txtEmployeeNumber.TabIndex = 23;
            // 
            // txtDepartment
            // 
            this.txtDepartment.Location = new System.Drawing.Point(826, 373);
            this.txtDepartment.Margin = new System.Windows.Forms.Padding(6);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(248, 37);
            this.txtDepartment.TabIndex = 22;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(858, 60);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(216, 173);
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // qds
            // 
            this.qds.AutoSize = true;
            this.qds.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.qds.Location = new System.Drawing.Point(60, 263);
            this.qds.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.qds.Name = "qds";
            this.qds.Size = new System.Drawing.Size(257, 24);
            this.qds.TabIndex = 10;
            this.qds.Text = "Number of Dependent(s)";
            // 
            // pd
            // 
            this.pd.AutoSize = true;
            this.pd.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pd.Location = new System.Drawing.Point(60, 310);
            this.pd.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pd.Name = "pd";
            this.pd.Size = new System.Drawing.Size(99, 24);
            this.pd.TabIndex = 11;
            this.pd.Text = "Pay Date";
            // 
            // fn
            // 
            this.fn.AutoSize = true;
            this.fn.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fn.Location = new System.Drawing.Point(60, 75);
            this.fn.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.fn.Name = "fn";
            this.fn.Size = new System.Drawing.Size(118, 24);
            this.fn.TabIndex = 6;
            this.fn.Text = "First Name";
            // 
            // cs
            // 
            this.cs.AutoSize = true;
            this.cs.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cs.Location = new System.Drawing.Point(60, 217);
            this.cs.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.cs.Name = "cs";
            this.cs.Size = new System.Drawing.Size(124, 24);
            this.cs.TabIndex = 9;
            this.cs.Text = "Civil Status";
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.Location = new System.Drawing.Point(346, 106);
            this.txtMiddleName.Margin = new System.Windows.Forms.Padding(6);
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(380, 37);
            this.txtMiddleName.TabIndex = 17;
            // 
            // des
            // 
            this.des.AutoSize = true;
            this.des.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.des.Location = new System.Drawing.Point(60, 402);
            this.des.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.des.Name = "des";
            this.des.Size = new System.Drawing.Size(130, 24);
            this.des.TabIndex = 13;
            this.des.Text = "Designation";
            // 
            // sn
            // 
            this.sn.AutoSize = true;
            this.sn.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sn.Location = new System.Drawing.Point(60, 167);
            this.sn.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.sn.Name = "sn";
            this.sn.Size = new System.Drawing.Size(101, 24);
            this.sn.TabIndex = 8;
            this.sn.Text = "Surname";
            // 
            // txtSurname
            // 
            this.txtSurname.Location = new System.Drawing.Point(346, 152);
            this.txtSurname.Margin = new System.Windows.Forms.Padding(6);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.Size = new System.Drawing.Size(380, 37);
            this.txtSurname.TabIndex = 16;
            // 
            // es
            // 
            this.es.AutoSize = true;
            this.es.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.es.Location = new System.Drawing.Point(60, 356);
            this.es.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.es.Name = "es";
            this.es.Size = new System.Drawing.Size(180, 24);
            this.es.TabIndex = 12;
            this.es.Text = "Employee Status";
            // 
            // mn
            // 
            this.mn.AutoSize = true;
            this.mn.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mn.Location = new System.Drawing.Point(60, 121);
            this.mn.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.mn.Name = "mn";
            this.mn.Size = new System.Drawing.Size(138, 24);
            this.mn.TabIndex = 7;
            this.mn.Text = "Middle Name";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(346, 60);
            this.txtFirstName.Margin = new System.Windows.Forms.Padding(6);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(380, 37);
            this.txtFirstName.TabIndex = 14;
            // 
            // bi
            // 
            this.bi.Controls.Add(this.txtBIincomepercutoff);
            this.bi.Controls.Add(this.txtBIrateperhour);
            this.bi.Controls.Add(this.txtBIhourspercutoff);
            this.bi.Controls.Add(this.birh);
            this.bi.Controls.Add(this.binh);
            this.bi.Controls.Add(this.bii);
            this.bi.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bi.Location = new System.Drawing.Point(96, 569);
            this.bi.Margin = new System.Windows.Forms.Padding(6);
            this.bi.Name = "bi";
            this.bi.Padding = new System.Windows.Forms.Padding(6);
            this.bi.Size = new System.Drawing.Size(578, 246);
            this.bi.TabIndex = 13;
            this.bi.TabStop = false;
            this.bi.Text = "BASIC PAY";
            // 
            // txtBIincomepercutoff
            // 
            this.txtBIincomepercutoff.Location = new System.Drawing.Point(346, 160);
            this.txtBIincomepercutoff.Margin = new System.Windows.Forms.Padding(6);
            this.txtBIincomepercutoff.Name = "txtBIincomepercutoff";
            this.txtBIincomepercutoff.Size = new System.Drawing.Size(154, 37);
            this.txtBIincomepercutoff.TabIndex = 23;
            // 
            // txtBIrateperhour
            // 
            this.txtBIrateperhour.Location = new System.Drawing.Point(346, 52);
            this.txtBIrateperhour.Margin = new System.Windows.Forms.Padding(6);
            this.txtBIrateperhour.Name = "txtBIrateperhour";
            this.txtBIrateperhour.Size = new System.Drawing.Size(154, 37);
            this.txtBIrateperhour.TabIndex = 22;
            // 
            // txtBIhourspercutoff
            // 
            this.txtBIhourspercutoff.Location = new System.Drawing.Point(346, 110);
            this.txtBIhourspercutoff.Margin = new System.Windows.Forms.Padding(6);
            this.txtBIhourspercutoff.Name = "txtBIhourspercutoff";
            this.txtBIhourspercutoff.Size = new System.Drawing.Size(154, 37);
            this.txtBIhourspercutoff.TabIndex = 21;
            // 
            // oi
            // 
            this.oi.Controls.Add(this.txtOIincomepercutoff);
            this.oi.Controls.Add(this.oirh);
            this.oi.Controls.Add(this.txtOIrateperhour);
            this.oi.Controls.Add(this.oii);
            this.oi.Controls.Add(this.txtOIhourspercutoff);
            this.oi.Controls.Add(this.oinh);
            this.oi.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.oi.Location = new System.Drawing.Point(96, 1073);
            this.oi.Margin = new System.Windows.Forms.Padding(6);
            this.oi.Name = "oi";
            this.oi.Padding = new System.Windows.Forms.Padding(6);
            this.oi.Size = new System.Drawing.Size(578, 221);
            this.oi.TabIndex = 15;
            this.oi.TabStop = false;
            this.oi.Text = "OTHER INCOME";
            // 
            // txtOIincomepercutoff
            // 
            this.txtOIincomepercutoff.Location = new System.Drawing.Point(346, 156);
            this.txtOIincomepercutoff.Margin = new System.Windows.Forms.Padding(6);
            this.txtOIincomepercutoff.Name = "txtOIincomepercutoff";
            this.txtOIincomepercutoff.Size = new System.Drawing.Size(154, 37);
            this.txtOIincomepercutoff.TabIndex = 35;
            // 
            // oirh
            // 
            this.oirh.AutoSize = true;
            this.oirh.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.oirh.Location = new System.Drawing.Point(60, 54);
            this.oirh.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.oirh.Name = "oirh";
            this.oirh.Size = new System.Drawing.Size(122, 24);
            this.oirh.TabIndex = 30;
            this.oirh.Text = "Rate / Hour";
            // 
            // txtOIrateperhour
            // 
            this.txtOIrateperhour.Location = new System.Drawing.Point(346, 48);
            this.txtOIrateperhour.Margin = new System.Windows.Forms.Padding(6);
            this.txtOIrateperhour.Name = "txtOIrateperhour";
            this.txtOIrateperhour.Size = new System.Drawing.Size(154, 37);
            this.txtOIrateperhour.TabIndex = 34;
            // 
            // oii
            // 
            this.oii.AutoSize = true;
            this.oii.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.oii.Location = new System.Drawing.Point(60, 148);
            this.oii.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.oii.Name = "oii";
            this.oii.Size = new System.Drawing.Size(102, 48);
            this.oii.TabIndex = 32;
            this.oii.Text = "Income / \r\nCut Off";
            // 
            // txtOIhourspercutoff
            // 
            this.txtOIhourspercutoff.Location = new System.Drawing.Point(346, 106);
            this.txtOIhourspercutoff.Margin = new System.Windows.Forms.Padding(6);
            this.txtOIhourspercutoff.Name = "txtOIhourspercutoff";
            this.txtOIhourspercutoff.Size = new System.Drawing.Size(154, 37);
            this.txtOIhourspercutoff.TabIndex = 33;
            // 
            // oinh
            // 
            this.oinh.AutoSize = true;
            this.oinh.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.oinh.Location = new System.Drawing.Point(60, 90);
            this.oinh.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.oinh.Name = "oinh";
            this.oinh.Size = new System.Drawing.Size(153, 48);
            this.oinh.TabIndex = 31;
            this.oinh.Text = "No. of Hours / \r\nCut Off";
            // 
            // si
            // 
            this.si.Controls.Add(this.txtSIgrossincome);
            this.si.Controls.Add(this.txtSInetincome);
            this.si.Controls.Add(this.sini);
            this.si.Controls.Add(this.sigi);
            this.si.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.si.Location = new System.Drawing.Point(96, 1306);
            this.si.Margin = new System.Windows.Forms.Padding(6);
            this.si.Name = "si";
            this.si.Padding = new System.Windows.Forms.Padding(6);
            this.si.Size = new System.Drawing.Size(578, 221);
            this.si.TabIndex = 16;
            this.si.TabStop = false;
            this.si.Text = "INCOME SUMMARY";
            // 
            // txtSIgrossincome
            // 
            this.txtSIgrossincome.Location = new System.Drawing.Point(346, 54);
            this.txtSIgrossincome.Margin = new System.Windows.Forms.Padding(6);
            this.txtSIgrossincome.Name = "txtSIgrossincome";
            this.txtSIgrossincome.Size = new System.Drawing.Size(154, 37);
            this.txtSIgrossincome.TabIndex = 37;
            // 
            // txtSInetincome
            // 
            this.txtSInetincome.Location = new System.Drawing.Point(346, 112);
            this.txtSInetincome.Margin = new System.Windows.Forms.Padding(6);
            this.txtSInetincome.Name = "txtSInetincome";
            this.txtSInetincome.Size = new System.Drawing.Size(154, 37);
            this.txtSInetincome.TabIndex = 36;
            // 
            // sini
            // 
            this.sini.AutoSize = true;
            this.sini.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sini.Location = new System.Drawing.Point(60, 125);
            this.sini.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.sini.Name = "sini";
            this.sini.Size = new System.Drawing.Size(123, 24);
            this.sini.TabIndex = 13;
            this.sini.Text = "Net Income";
            // 
            // sigi
            // 
            this.sigi.AutoSize = true;
            this.sigi.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sigi.Location = new System.Drawing.Point(60, 67);
            this.sigi.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.sigi.Name = "sigi";
            this.sigi.Size = new System.Drawing.Size(151, 24);
            this.sigi.TabIndex = 12;
            this.sigi.Text = "Gross Income";
            // 
            // rd
            // 
            this.rd.Controls.Add(this.txtRDincometaxcontribution);
            this.rd.Controls.Add(this.txtRDpagibigcontribution);
            this.rd.Controls.Add(this.rditc);
            this.rd.Controls.Add(this.txtRDssscontribution);
            this.rd.Controls.Add(this.txtRDphilhealthcontribution);
            this.rd.Controls.Add(this.rdphc);
            this.rd.Controls.Add(this.rdpc);
            this.rd.Controls.Add(this.rdsssc);
            this.rd.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd.Location = new System.Drawing.Point(686, 569);
            this.rd.Margin = new System.Windows.Forms.Padding(6);
            this.rd.Name = "rd";
            this.rd.Padding = new System.Windows.Forms.Padding(6);
            this.rd.Size = new System.Drawing.Size(560, 246);
            this.rd.TabIndex = 15;
            this.rd.TabStop = false;
            this.rd.Text = "REGULAR DEDUCTIONS";
            // 
            // txtRDincometaxcontribution
            // 
            this.txtRDincometaxcontribution.Location = new System.Drawing.Point(330, 185);
            this.txtRDincometaxcontribution.Margin = new System.Windows.Forms.Padding(6);
            this.txtRDincometaxcontribution.Name = "txtRDincometaxcontribution";
            this.txtRDincometaxcontribution.Size = new System.Drawing.Size(154, 37);
            this.txtRDincometaxcontribution.TabIndex = 27;
            // 
            // txtRDpagibigcontribution
            // 
            this.txtRDpagibigcontribution.Location = new System.Drawing.Point(330, 137);
            this.txtRDpagibigcontribution.Margin = new System.Windows.Forms.Padding(6);
            this.txtRDpagibigcontribution.Name = "txtRDpagibigcontribution";
            this.txtRDpagibigcontribution.Size = new System.Drawing.Size(154, 37);
            this.txtRDpagibigcontribution.TabIndex = 26;
            // 
            // rditc
            // 
            this.rditc.AutoSize = true;
            this.rditc.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rditc.Location = new System.Drawing.Point(68, 198);
            this.rditc.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.rditc.Name = "rditc";
            this.rditc.Size = new System.Drawing.Size(256, 24);
            this.rditc.TabIndex = 9;
            this.rditc.Text = "Income Tax Contribution";
            // 
            // txtRDssscontribution
            // 
            this.txtRDssscontribution.Location = new System.Drawing.Point(330, 48);
            this.txtRDssscontribution.Margin = new System.Windows.Forms.Padding(6);
            this.txtRDssscontribution.Name = "txtRDssscontribution";
            this.txtRDssscontribution.Size = new System.Drawing.Size(154, 37);
            this.txtRDssscontribution.TabIndex = 25;
            // 
            // txtRDphilhealthcontribution
            // 
            this.txtRDphilhealthcontribution.Location = new System.Drawing.Point(330, 92);
            this.txtRDphilhealthcontribution.Margin = new System.Windows.Forms.Padding(6);
            this.txtRDphilhealthcontribution.Name = "txtRDphilhealthcontribution";
            this.txtRDphilhealthcontribution.Size = new System.Drawing.Size(154, 37);
            this.txtRDphilhealthcontribution.TabIndex = 24;
            // 
            // rdphc
            // 
            this.rdphc.AutoSize = true;
            this.rdphc.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdphc.Location = new System.Drawing.Point(68, 106);
            this.rdphc.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.rdphc.Name = "rdphc";
            this.rdphc.Size = new System.Drawing.Size(241, 24);
            this.rdphc.TabIndex = 7;
            this.rdphc.Text = "PhilHealth Contribution";
            // 
            // rdpc
            // 
            this.rdpc.AutoSize = true;
            this.rdpc.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdpc.Location = new System.Drawing.Point(68, 150);
            this.rdpc.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.rdpc.Name = "rdpc";
            this.rdpc.Size = new System.Drawing.Size(216, 24);
            this.rdpc.TabIndex = 8;
            this.rdpc.Text = "Pagibig Contribution";
            // 
            // rdsssc
            // 
            this.rdsssc.AutoSize = true;
            this.rdsssc.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdsssc.Location = new System.Drawing.Point(68, 54);
            this.rdsssc.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.rdsssc.Name = "rdsssc";
            this.rdsssc.Size = new System.Drawing.Size(183, 24);
            this.rdsssc.TabIndex = 6;
            this.rdsssc.Text = "SSS Contribution";
            // 
            // od
            // 
            this.od.Controls.Add(this.txtODotherloans);
            this.od.Controls.Add(this.txtODsalaryloan);
            this.od.Controls.Add(this.txtODfacultysavingsloan);
            this.od.Controls.Add(this.txtODfacultysavingsdeposit);
            this.od.Controls.Add(this.txtODsssloan);
            this.od.Controls.Add(this.txtODpagibigloan);
            this.od.Controls.Add(this.odol);
            this.od.Controls.Add(this.odfsl);
            this.od.Controls.Add(this.odsl);
            this.od.Controls.Add(this.odpl);
            this.od.Controls.Add(this.odfsd);
            this.od.Controls.Add(this.odsssl);
            this.od.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.od.Location = new System.Drawing.Point(686, 827);
            this.od.Margin = new System.Windows.Forms.Padding(6);
            this.od.Name = "od";
            this.od.Padding = new System.Windows.Forms.Padding(6);
            this.od.Size = new System.Drawing.Size(562, 467);
            this.od.TabIndex = 15;
            this.od.TabStop = false;
            this.od.Text = "OTHER DEDUCTIONS";
            // 
            // txtODotherloans
            // 
            this.txtODotherloans.Location = new System.Drawing.Point(330, 321);
            this.txtODotherloans.Margin = new System.Windows.Forms.Padding(6);
            this.txtODotherloans.Name = "txtODotherloans";
            this.txtODotherloans.Size = new System.Drawing.Size(154, 37);
            this.txtODotherloans.TabIndex = 33;
            // 
            // txtODsalaryloan
            // 
            this.txtODsalaryloan.Location = new System.Drawing.Point(330, 273);
            this.txtODsalaryloan.Margin = new System.Windows.Forms.Padding(6);
            this.txtODsalaryloan.Name = "txtODsalaryloan";
            this.txtODsalaryloan.Size = new System.Drawing.Size(154, 37);
            this.txtODsalaryloan.TabIndex = 32;
            // 
            // txtODfacultysavingsloan
            // 
            this.txtODfacultysavingsloan.Location = new System.Drawing.Point(330, 227);
            this.txtODfacultysavingsloan.Margin = new System.Windows.Forms.Padding(6);
            this.txtODfacultysavingsloan.Name = "txtODfacultysavingsloan";
            this.txtODfacultysavingsloan.Size = new System.Drawing.Size(154, 37);
            this.txtODfacultysavingsloan.TabIndex = 31;
            // 
            // txtODfacultysavingsdeposit
            // 
            this.txtODfacultysavingsdeposit.Location = new System.Drawing.Point(330, 179);
            this.txtODfacultysavingsdeposit.Margin = new System.Windows.Forms.Padding(6);
            this.txtODfacultysavingsdeposit.Name = "txtODfacultysavingsdeposit";
            this.txtODfacultysavingsdeposit.Size = new System.Drawing.Size(154, 37);
            this.txtODfacultysavingsdeposit.TabIndex = 30;
            // 
            // txtODsssloan
            // 
            this.txtODsssloan.Location = new System.Drawing.Point(330, 90);
            this.txtODsssloan.Margin = new System.Windows.Forms.Padding(6);
            this.txtODsssloan.Name = "txtODsssloan";
            this.txtODsssloan.Size = new System.Drawing.Size(154, 37);
            this.txtODsssloan.TabIndex = 29;
            // 
            // txtODpagibigloan
            // 
            this.txtODpagibigloan.Location = new System.Drawing.Point(330, 135);
            this.txtODpagibigloan.Margin = new System.Windows.Forms.Padding(6);
            this.txtODpagibigloan.Name = "txtODpagibigloan";
            this.txtODpagibigloan.Size = new System.Drawing.Size(154, 37);
            this.txtODpagibigloan.TabIndex = 28;
            // 
            // odol
            // 
            this.odol.AutoSize = true;
            this.odol.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.odol.Location = new System.Drawing.Point(68, 335);
            this.odol.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.odol.Name = "odol";
            this.odol.Size = new System.Drawing.Size(135, 24);
            this.odol.TabIndex = 11;
            this.odol.Text = "Other Loans";
            // 
            // odfsl
            // 
            this.odfsl.AutoSize = true;
            this.odfsl.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.odfsl.Location = new System.Drawing.Point(68, 240);
            this.odfsl.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.odfsl.Name = "odfsl";
            this.odfsl.Size = new System.Drawing.Size(228, 24);
            this.odfsl.TabIndex = 10;
            this.odfsl.Text = "Faculty Savings Loan";
            // 
            // odsl
            // 
            this.odsl.AutoSize = true;
            this.odsl.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.odsl.Location = new System.Drawing.Point(68, 287);
            this.odsl.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.odsl.Name = "odsl";
            this.odsl.Size = new System.Drawing.Size(129, 24);
            this.odsl.TabIndex = 9;
            this.odsl.Text = "Salary Loan";
            // 
            // odpl
            // 
            this.odpl.AutoSize = true;
            this.odpl.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.odpl.Location = new System.Drawing.Point(68, 148);
            this.odpl.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.odpl.Name = "odpl";
            this.odpl.Size = new System.Drawing.Size(142, 24);
            this.odpl.TabIndex = 7;
            this.odpl.Text = "Pagibig Loan";
            // 
            // odfsd
            // 
            this.odfsd.AutoSize = true;
            this.odfsd.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.odfsd.Location = new System.Drawing.Point(68, 192);
            this.odfsd.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.odfsd.Name = "odfsd";
            this.odfsd.Size = new System.Drawing.Size(254, 24);
            this.odfsd.TabIndex = 8;
            this.odfsd.Text = "Faculty Savings Deposit";
            // 
            // odsssl
            // 
            this.odsssl.AutoSize = true;
            this.odsssl.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.odsssl.Location = new System.Drawing.Point(68, 104);
            this.odsssl.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.odsssl.Name = "odsssl";
            this.odsssl.Size = new System.Drawing.Size(109, 24);
            this.odsssl.TabIndex = 6;
            this.odsssl.Text = "SSS Loan";
            // 
            // ds
            // 
            this.ds.Controls.Add(this.txtDStotaldeductions);
            this.ds.Controls.Add(this.dstd);
            this.ds.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ds.Location = new System.Drawing.Point(684, 1306);
            this.ds.Margin = new System.Windows.Forms.Padding(6);
            this.ds.Name = "ds";
            this.ds.Padding = new System.Windows.Forms.Padding(6);
            this.ds.Size = new System.Drawing.Size(562, 221);
            this.ds.TabIndex = 15;
            this.ds.TabStop = false;
            this.ds.Text = "DEDUCTION SUMMARY";
            // 
            // txtDStotaldeductions
            // 
            this.txtDStotaldeductions.Location = new System.Drawing.Point(332, 67);
            this.txtDStotaldeductions.Margin = new System.Windows.Forms.Padding(6);
            this.txtDStotaldeductions.Name = "txtDStotaldeductions";
            this.txtDStotaldeductions.Size = new System.Drawing.Size(154, 37);
            this.txtDStotaldeductions.TabIndex = 34;
            // 
            // dstd
            // 
            this.dstd.AutoSize = true;
            this.dstd.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dstd.Location = new System.Drawing.Point(70, 81);
            this.dstd.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.dstd.Name = "dstd";
            this.dstd.Size = new System.Drawing.Size(179, 24);
            this.dstd.TabIndex = 8;
            this.dstd.Text = "Total Deductions";
            // 
            // hi
            // 
            this.hi.Controls.Add(this.txtHIincomepercutoff);
            this.hi.Controls.Add(this.txtHIrateperhour);
            this.hi.Controls.Add(this.txtHIhourspercutoff);
            this.hi.Controls.Add(this.hirh);
            this.hi.Controls.Add(this.hinh);
            this.hi.Controls.Add(this.hii);
            this.hi.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hi.Location = new System.Drawing.Point(96, 827);
            this.hi.Margin = new System.Windows.Forms.Padding(6);
            this.hi.Name = "hi";
            this.hi.Padding = new System.Windows.Forms.Padding(6);
            this.hi.Size = new System.Drawing.Size(578, 246);
            this.hi.TabIndex = 14;
            this.hi.TabStop = false;
            this.hi.Text = "HONORARIUM";
            // 
            // txtHIincomepercutoff
            // 
            this.txtHIincomepercutoff.Location = new System.Drawing.Point(346, 156);
            this.txtHIincomepercutoff.Margin = new System.Windows.Forms.Padding(6);
            this.txtHIincomepercutoff.Name = "txtHIincomepercutoff";
            this.txtHIincomepercutoff.Size = new System.Drawing.Size(154, 37);
            this.txtHIincomepercutoff.TabIndex = 29;
            // 
            // txtHIrateperhour
            // 
            this.txtHIrateperhour.Location = new System.Drawing.Point(346, 48);
            this.txtHIrateperhour.Margin = new System.Windows.Forms.Padding(6);
            this.txtHIrateperhour.Name = "txtHIrateperhour";
            this.txtHIrateperhour.Size = new System.Drawing.Size(154, 37);
            this.txtHIrateperhour.TabIndex = 28;
            // 
            // txtHIhourspercutoff
            // 
            this.txtHIhourspercutoff.Location = new System.Drawing.Point(346, 106);
            this.txtHIhourspercutoff.Margin = new System.Windows.Forms.Padding(6);
            this.txtHIhourspercutoff.Name = "txtHIhourspercutoff";
            this.txtHIhourspercutoff.Size = new System.Drawing.Size(154, 37);
            this.txtHIhourspercutoff.TabIndex = 27;
            // 
            // hirh
            // 
            this.hirh.AutoSize = true;
            this.hirh.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hirh.Location = new System.Drawing.Point(60, 54);
            this.hirh.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.hirh.Name = "hirh";
            this.hirh.Size = new System.Drawing.Size(122, 24);
            this.hirh.TabIndex = 24;
            this.hirh.Text = "Rate / Hour";
            // 
            // hinh
            // 
            this.hinh.AutoSize = true;
            this.hinh.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hinh.Location = new System.Drawing.Point(60, 90);
            this.hinh.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.hinh.Name = "hinh";
            this.hinh.Size = new System.Drawing.Size(153, 48);
            this.hinh.TabIndex = 25;
            this.hinh.Text = "No. of Hours / \r\nCut Off";
            // 
            // hii
            // 
            this.hii.AutoSize = true;
            this.hii.Font = new System.Drawing.Font("Arial", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hii.Location = new System.Drawing.Point(60, 148);
            this.hii.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.hii.Name = "hii";
            this.hii.Size = new System.Drawing.Size(102, 48);
            this.hii.TabIndex = 26;
            this.hii.Text = "Income / \r\nCut Off";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnCalculate.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Location = new System.Drawing.Point(198, 1540);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(6);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(232, 44);
            this.btnCalculate.TabIndex = 17;
            this.btnCalculate.Text = "CALCULATE";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.SystemColors.Info;
            this.btnNew.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNew.Location = new System.Drawing.Point(198, 1596);
            this.btnNew.Margin = new System.Windows.Forms.Padding(6);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(232, 44);
            this.btnNew.TabIndex = 18;
            this.btnNew.Text = "NEW";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnCancel.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(442, 1539);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(6);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(232, 47);
            this.btnCancel.TabIndex = 19;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnPrintPayslip
            // 
            this.btnPrintPayslip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnPrintPayslip.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintPayslip.Location = new System.Drawing.Point(684, 1540);
            this.btnPrintPayslip.Margin = new System.Windows.Forms.Padding(6);
            this.btnPrintPayslip.Name = "btnPrintPayslip";
            this.btnPrintPayslip.Size = new System.Drawing.Size(232, 100);
            this.btnPrintPayslip.TabIndex = 20;
            this.btnPrintPayslip.Text = "PRINT PAYSLIP";
            this.btnPrintPayslip.UseVisualStyleBackColor = false;
            this.btnPrintPayslip.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnPreviewDetails
            // 
            this.btnPreviewDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnPreviewDetails.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreviewDetails.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnPreviewDetails.Location = new System.Drawing.Point(928, 1539);
            this.btnPreviewDetails.Margin = new System.Windows.Forms.Padding(6);
            this.btnPreviewDetails.Name = "btnPreviewDetails";
            this.btnPreviewDetails.Size = new System.Drawing.Size(232, 101);
            this.btnPreviewDetails.TabIndex = 21;
            this.btnPreviewDetails.Text = "PREVIEW PAYSLIP DETAILS";
            this.btnPreviewDetails.UseVisualStyleBackColor = false;
            this.btnPreviewDetails.Click += new System.EventHandler(this.btnPreviewDetails_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnExit.Font = new System.Drawing.Font("Arial Black", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(442, 1598);
            this.btnExit.Margin = new System.Windows.Forms.Padding(6);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(232, 42);
            this.btnExit.TabIndex = 22;
            this.btnExit.Text = "EXIT";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1324, 1679);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnPreviewDetails);
            this.Controls.Add(this.btnPrintPayslip);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.ds);
            this.Controls.Add(this.od);
            this.Controls.Add(this.rd);
            this.Controls.Add(this.si);
            this.Controls.Add(this.oi);
            this.Controls.Add(this.hi);
            this.Controls.Add(this.bi);
            this.Controls.Add(this.ebi);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximumSize = new System.Drawing.Size(1350, 1750);
            this.MinimumSize = new System.Drawing.Size(1350, 1750);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ebi.ResumeLayout(false);
            this.ebi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.bi.ResumeLayout(false);
            this.bi.PerformLayout();
            this.oi.ResumeLayout(false);
            this.oi.PerformLayout();
            this.si.ResumeLayout(false);
            this.si.PerformLayout();
            this.rd.ResumeLayout(false);
            this.rd.PerformLayout();
            this.od.ResumeLayout(false);
            this.od.PerformLayout();
            this.ds.ResumeLayout(false);
            this.ds.PerformLayout();
            this.hi.ResumeLayout(false);
            this.hi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label emnum;
        private System.Windows.Forms.Label dep;
        private System.Windows.Forms.Label birh;
        private System.Windows.Forms.Label binh;
        private System.Windows.Forms.Label bii;
        private System.Windows.Forms.GroupBox ebi;
        private System.Windows.Forms.GroupBox bi;
        private System.Windows.Forms.GroupBox oi;
        private System.Windows.Forms.GroupBox si;
        private System.Windows.Forms.Label sini;
        private System.Windows.Forms.Label sigi;
        private System.Windows.Forms.GroupBox rd;
        private System.Windows.Forms.Label rdphc;
        private System.Windows.Forms.Label rdpc;
        private System.Windows.Forms.Label rdsssc;
        private System.Windows.Forms.GroupBox od;
        private System.Windows.Forms.Label odpl;
        private System.Windows.Forms.Label odfsd;
        private System.Windows.Forms.Label odsssl;
        private System.Windows.Forms.GroupBox ds;
        private System.Windows.Forms.Label dstd;
        private System.Windows.Forms.Label mn;
        private System.Windows.Forms.Label sn;
        private System.Windows.Forms.Label fn;
        private System.Windows.Forms.GroupBox hi;
        private System.Windows.Forms.Label odfsl;
        private System.Windows.Forms.Label odsl;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label odol;
        private System.Windows.Forms.Label rditc;
        private System.Windows.Forms.Label es;
        private System.Windows.Forms.Label des;
        private System.Windows.Forms.Label pd;
        private System.Windows.Forms.Label cs;
        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtBIincomepercutoff;
        private System.Windows.Forms.TextBox txtBIrateperhour;
        private System.Windows.Forms.TextBox txtBIhourspercutoff;
        private System.Windows.Forms.TextBox txtHIincomepercutoff;
        private System.Windows.Forms.TextBox txtHIrateperhour;
        private System.Windows.Forms.TextBox txtHIhourspercutoff;
        private System.Windows.Forms.Label hirh;
        private System.Windows.Forms.Label hinh;
        private System.Windows.Forms.Label hii;
        private System.Windows.Forms.TextBox txtOIincomepercutoff;
        private System.Windows.Forms.Label oirh;
        private System.Windows.Forms.TextBox txtOIrateperhour;
        private System.Windows.Forms.Label oii;
        private System.Windows.Forms.TextBox txtOIhourspercutoff;
        private System.Windows.Forms.Label oinh;
        private System.Windows.Forms.TextBox txtSIgrossincome;
        private System.Windows.Forms.TextBox txtSInetincome;
        private System.Windows.Forms.TextBox txtRDincometaxcontribution;
        private System.Windows.Forms.TextBox txtRDpagibigcontribution;
        private System.Windows.Forms.TextBox txtRDssscontribution;
        private System.Windows.Forms.TextBox txtRDphilhealthcontribution;
        private System.Windows.Forms.TextBox txtODotherloans;
        private System.Windows.Forms.TextBox txtODsalaryloan;
        private System.Windows.Forms.TextBox txtODfacultysavingsloan;
        private System.Windows.Forms.TextBox txtODfacultysavingsdeposit;
        private System.Windows.Forms.TextBox txtODsssloan;
        private System.Windows.Forms.TextBox txtODpagibigloan;
        private System.Windows.Forms.TextBox txtDStotaldeductions;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnPrintPayslip;
        private System.Windows.Forms.Button btnPreviewDetails;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.TextBox txtEmployeeStatus;
        private System.Windows.Forms.TextBox txtPayDate;
        private System.Windows.Forms.TextBox txtCivilStatus;
        private System.Windows.Forms.TextBox txtQualifiedDependentStatus;
        private System.Windows.Forms.Label qds;
        private System.Windows.Forms.Button btnExit;
    }
}

