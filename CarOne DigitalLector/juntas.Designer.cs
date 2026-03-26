namespace CarOne_DigitalLector
{
    partial class juntas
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(juntas));
            this.pan1 = new System.Windows.Forms.Panel();
            this.bot6 = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.concepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.responsable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fechainicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fechacompromiso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pavance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fechajunta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bot5 = new System.Windows.Forms.Button();
            this.bot2 = new System.Windows.Forms.Button();
            this.bot1 = new System.Windows.Forms.Button();
            this.bot4 = new System.Windows.Forms.Button();
            this.bot3 = new System.Windows.Forms.Button();
            this.t4 = new System.Windows.Forms.Panel();
            this.b1 = new System.Windows.Forms.Button();
            this.tarchivo = new System.Windows.Forms.TextBox();
            this.dtp3 = new System.Windows.Forms.DateTimePicker();
            this.t3 = new System.Windows.Forms.TextBox();
            this.dtp2 = new System.Windows.Forms.DateTimePicker();
            this.t2 = new System.Windows.Forms.TextBox();
            this.t1 = new System.Windows.Forms.TextBox();
            this.dtp1 = new System.Windows.Forms.DateTimePicker();
            this.lbl6 = new System.Windows.Forms.Label();
            this.lbl5 = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.ofd = new System.Windows.Forms.OpenFileDialog();
            this.pan1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.t4.SuspendLayout();
            this.SuspendLayout();
            // 
            // pan1
            // 
            this.pan1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pan1.BackColor = System.Drawing.Color.Transparent;
            this.pan1.Controls.Add(this.bot6);
            this.pan1.Controls.Add(this.dgv);
            this.pan1.Controls.Add(this.bot5);
            this.pan1.Controls.Add(this.bot2);
            this.pan1.Controls.Add(this.bot1);
            this.pan1.Controls.Add(this.bot4);
            this.pan1.Controls.Add(this.bot3);
            this.pan1.Controls.Add(this.t4);
            this.pan1.Location = new System.Drawing.Point(16, -38);
            this.pan1.Margin = new System.Windows.Forms.Padding(2);
            this.pan1.Name = "pan1";
            this.pan1.Size = new System.Drawing.Size(928, 585);
            this.pan1.TabIndex = 0;
            this.pan1.Visible = false;
            // 
            // bot6
            // 
            this.bot6.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.bot6.BackColor = System.Drawing.Color.Transparent;
            this.bot6.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.b6;
            this.bot6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bot6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bot6.FlatAppearance.BorderSize = 0;
            this.bot6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bot6.Location = new System.Drawing.Point(28, 492);
            this.bot6.Margin = new System.Windows.Forms.Padding(2);
            this.bot6.Name = "bot6";
            this.bot6.Size = new System.Drawing.Size(90, 37);
            this.bot6.TabIndex = 27;
            this.bot6.UseVisualStyleBackColor = false;
            this.bot6.Click += new System.EventHandler(this.bot6_Click);
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.concepto,
            this.responsable,
            this.fechainicio,
            this.fechacompromiso,
            this.pavance,
            this.fechajunta});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv.Location = new System.Drawing.Point(21, 15);
            this.dgv.Margin = new System.Windows.Forms.Padding(2);
            this.dgv.MultiSelect = false;
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Gray;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv.RowHeadersWidth = 51;
            this.dgv.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv.RowTemplate.Height = 24;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(889, 244);
            this.dgv.TabIndex = 26;
            // 
            // id
            // 
            this.id.HeaderText = "Id";
            this.id.MinimumWidth = 6;
            this.id.Name = "id";
            this.id.ReadOnly = true;
            this.id.Width = 43;
            // 
            // concepto
            // 
            this.concepto.HeaderText = "Concepto/Actividad";
            this.concepto.MinimumWidth = 6;
            this.concepto.Name = "concepto";
            this.concepto.ReadOnly = true;
            this.concepto.Width = 154;
            // 
            // responsable
            // 
            this.responsable.HeaderText = "Responsable";
            this.responsable.MinimumWidth = 6;
            this.responsable.Name = "responsable";
            this.responsable.ReadOnly = true;
            this.responsable.Width = 115;
            // 
            // fechainicio
            // 
            this.fechainicio.HeaderText = "Fecha Inicio";
            this.fechainicio.MinimumWidth = 6;
            this.fechainicio.Name = "fechainicio";
            this.fechainicio.ReadOnly = true;
            this.fechainicio.Width = 99;
            // 
            // fechacompromiso
            // 
            this.fechacompromiso.HeaderText = "Fecha Compromiso";
            this.fechacompromiso.MinimumWidth = 6;
            this.fechacompromiso.Name = "fechacompromiso";
            this.fechacompromiso.ReadOnly = true;
            this.fechacompromiso.Width = 142;
            // 
            // pavance
            // 
            this.pavance.HeaderText = "Porcentaje de Avance";
            this.pavance.MinimumWidth = 6;
            this.pavance.Name = "pavance";
            this.pavance.ReadOnly = true;
            this.pavance.Width = 114;
            // 
            // fechajunta
            // 
            this.fechajunta.HeaderText = "Fecha de La Junta";
            this.fechajunta.MinimumWidth = 6;
            this.fechajunta.Name = "fechajunta";
            this.fechajunta.ReadOnly = true;
            this.fechajunta.Width = 106;
            // 
            // bot5
            // 
            this.bot5.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.bot5.BackColor = System.Drawing.Color.Transparent;
            this.bot5.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.b5;
            this.bot5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bot5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bot5.FlatAppearance.BorderSize = 0;
            this.bot5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bot5.Location = new System.Drawing.Point(182, 492);
            this.bot5.Margin = new System.Windows.Forms.Padding(2);
            this.bot5.Name = "bot5";
            this.bot5.Size = new System.Drawing.Size(90, 37);
            this.bot5.TabIndex = 25;
            this.bot5.UseVisualStyleBackColor = false;
            this.bot5.Click += new System.EventHandler(this.bot5_Click);
            // 
            // bot2
            // 
            this.bot2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.bot2.BackColor = System.Drawing.Color.Transparent;
            this.bot2.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.b4;
            this.bot2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bot2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bot2.FlatAppearance.BorderSize = 0;
            this.bot2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bot2.Location = new System.Drawing.Point(580, 492);
            this.bot2.Margin = new System.Windows.Forms.Padding(2);
            this.bot2.Name = "bot2";
            this.bot2.Size = new System.Drawing.Size(90, 37);
            this.bot2.TabIndex = 24;
            this.bot2.UseVisualStyleBackColor = false;
            this.bot2.Click += new System.EventHandler(this.bot2_Click);
            // 
            // bot1
            // 
            this.bot1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.bot1.BackColor = System.Drawing.Color.Transparent;
            this.bot1.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.b3;
            this.bot1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bot1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bot1.FlatAppearance.BorderSize = 0;
            this.bot1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bot1.Location = new System.Drawing.Point(682, 492);
            this.bot1.Margin = new System.Windows.Forms.Padding(2);
            this.bot1.Name = "bot1";
            this.bot1.Size = new System.Drawing.Size(90, 37);
            this.bot1.TabIndex = 23;
            this.bot1.UseVisualStyleBackColor = false;
            this.bot1.Click += new System.EventHandler(this.bot1_Click);
            // 
            // bot4
            // 
            this.bot4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.bot4.BackColor = System.Drawing.Color.Transparent;
            this.bot4.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.b1;
            this.bot4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bot4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bot4.FlatAppearance.BorderSize = 0;
            this.bot4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bot4.Location = new System.Drawing.Point(478, 492);
            this.bot4.Margin = new System.Windows.Forms.Padding(2);
            this.bot4.Name = "bot4";
            this.bot4.Size = new System.Drawing.Size(90, 37);
            this.bot4.TabIndex = 22;
            this.bot4.UseVisualStyleBackColor = false;
            this.bot4.Click += new System.EventHandler(this.bot4_Click);
            // 
            // bot3
            // 
            this.bot3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.bot3.BackColor = System.Drawing.Color.Transparent;
            this.bot3.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.b2;
            this.bot3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bot3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bot3.FlatAppearance.BorderSize = 0;
            this.bot3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bot3.Location = new System.Drawing.Point(376, 492);
            this.bot3.Margin = new System.Windows.Forms.Padding(2);
            this.bot3.Name = "bot3";
            this.bot3.Size = new System.Drawing.Size(90, 37);
            this.bot3.TabIndex = 21;
            this.bot3.UseVisualStyleBackColor = false;
            this.bot3.Click += new System.EventHandler(this.bot3_Click);
            // 
            // t4
            // 
            this.t4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.t4.BackColor = System.Drawing.Color.White;
            this.t4.Controls.Add(this.b1);
            this.t4.Controls.Add(this.tarchivo);
            this.t4.Controls.Add(this.dtp3);
            this.t4.Controls.Add(this.t3);
            this.t4.Controls.Add(this.dtp2);
            this.t4.Controls.Add(this.t2);
            this.t4.Controls.Add(this.t1);
            this.t4.Controls.Add(this.dtp1);
            this.t4.Controls.Add(this.lbl6);
            this.t4.Controls.Add(this.lbl5);
            this.t4.Controls.Add(this.lbl4);
            this.t4.Controls.Add(this.lbl3);
            this.t4.Controls.Add(this.lbl2);
            this.t4.Controls.Add(this.lbl1);
            this.t4.Location = new System.Drawing.Point(21, 262);
            this.t4.Margin = new System.Windows.Forms.Padding(2);
            this.t4.Name = "t4";
            this.t4.Size = new System.Drawing.Size(889, 228);
            this.t4.TabIndex = 4;
            this.t4.Visible = false;
            // 
            // b1
            // 
            this.b1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b1.Location = new System.Drawing.Point(99, 198);
            this.b1.Margin = new System.Windows.Forms.Padding(2);
            this.b1.Name = "b1";
            this.b1.Size = new System.Drawing.Size(103, 24);
            this.b1.TabIndex = 18;
            this.b1.Text = "Archivo";
            this.b1.UseVisualStyleBackColor = true;
            this.b1.Click += new System.EventHandler(this.b1_Click);
            // 
            // tarchivo
            // 
            this.tarchivo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tarchivo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarchivo.Location = new System.Drawing.Point(206, 198);
            this.tarchivo.Margin = new System.Windows.Forms.Padding(2);
            this.tarchivo.MaxLength = 3;
            this.tarchivo.Name = "tarchivo";
            this.tarchivo.Size = new System.Drawing.Size(650, 26);
            this.tarchivo.TabIndex = 17;
            // 
            // dtp3
            // 
            this.dtp3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtp3.CalendarFont = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp3.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp3.Location = new System.Drawing.Point(206, 170);
            this.dtp3.Margin = new System.Windows.Forms.Padding(2);
            this.dtp3.MinDate = new System.DateTime(2022, 1, 1, 0, 0, 0, 0);
            this.dtp3.Name = "dtp3";
            this.dtp3.Size = new System.Drawing.Size(650, 26);
            this.dtp3.TabIndex = 16;
            // 
            // t3
            // 
            this.t3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.t3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.t3.Location = new System.Drawing.Point(206, 141);
            this.t3.Margin = new System.Windows.Forms.Padding(2);
            this.t3.MaxLength = 3;
            this.t3.Name = "t3";
            this.t3.Size = new System.Drawing.Size(650, 26);
            this.t3.TabIndex = 15;
            // 
            // dtp2
            // 
            this.dtp2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtp2.CalendarFont = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp2.Location = new System.Drawing.Point(206, 112);
            this.dtp2.Margin = new System.Windows.Forms.Padding(2);
            this.dtp2.MinDate = new System.DateTime(2022, 1, 1, 0, 0, 0, 0);
            this.dtp2.Name = "dtp2";
            this.dtp2.Size = new System.Drawing.Size(650, 26);
            this.dtp2.TabIndex = 14;
            // 
            // t2
            // 
            this.t2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.t2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.t2.Location = new System.Drawing.Point(206, 52);
            this.t2.Margin = new System.Windows.Forms.Padding(2);
            this.t2.MaxLength = 50;
            this.t2.Name = "t2";
            this.t2.Size = new System.Drawing.Size(650, 26);
            this.t2.TabIndex = 12;
            // 
            // t1
            // 
            this.t1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.t1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.t1.Location = new System.Drawing.Point(206, 3);
            this.t1.Margin = new System.Windows.Forms.Padding(2);
            this.t1.MaxLength = 5000;
            this.t1.Multiline = true;
            this.t1.Name = "t1";
            this.t1.Size = new System.Drawing.Size(650, 44);
            this.t1.TabIndex = 11;
            // 
            // dtp1
            // 
            this.dtp1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtp1.CalendarFont = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp1.Location = new System.Drawing.Point(206, 84);
            this.dtp1.Margin = new System.Windows.Forms.Padding(2);
            this.dtp1.MinDate = new System.DateTime(2022, 1, 1, 0, 0, 0, 0);
            this.dtp1.Name = "dtp1";
            this.dtp1.Size = new System.Drawing.Size(650, 26);
            this.dtp1.TabIndex = 13;
            // 
            // lbl6
            // 
            this.lbl6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl6.Location = new System.Drawing.Point(15, 170);
            this.lbl6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl6.Name = "lbl6";
            this.lbl6.Size = new System.Drawing.Size(188, 20);
            this.lbl6.TabIndex = 9;
            this.lbl6.Tag = "";
            this.lbl6.Text = "Fecha de la Junta:";
            this.lbl6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl5
            // 
            this.lbl5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl5.Location = new System.Drawing.Point(15, 139);
            this.lbl5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl5.Name = "lbl5";
            this.lbl5.Size = new System.Drawing.Size(188, 20);
            this.lbl5.TabIndex = 8;
            this.lbl5.Tag = "";
            this.lbl5.Text = "Porcentaje de Avance:";
            this.lbl5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl4
            // 
            this.lbl4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.Location = new System.Drawing.Point(15, 111);
            this.lbl4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(188, 20);
            this.lbl4.TabIndex = 7;
            this.lbl4.Tag = "";
            this.lbl4.Text = "Fecha Compromiso:";
            this.lbl4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl3
            // 
            this.lbl3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.Location = new System.Drawing.Point(15, 84);
            this.lbl3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(188, 20);
            this.lbl3.TabIndex = 6;
            this.lbl3.Tag = "Fecha Compromiso:";
            this.lbl3.Text = "Fecha Inicio:";
            this.lbl3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl2
            // 
            this.lbl2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.Location = new System.Drawing.Point(15, 51);
            this.lbl2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(188, 20);
            this.lbl2.TabIndex = 5;
            this.lbl2.Text = "Responsable:";
            this.lbl2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl1
            // 
            this.lbl1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.Location = new System.Drawing.Point(15, 15);
            this.lbl1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(188, 20);
            this.lbl1.TabIndex = 4;
            this.lbl1.Text = "Concepto/Actividad:";
            this.lbl1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // juntas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 609);
            this.Controls.Add(this.pan1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "juntas";
            this.Text = "juntas";
            this.pan1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.t4.ResumeLayout(false);
            this.t4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pan1;
        private System.Windows.Forms.Panel t4;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl6;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.DateTimePicker dtp1;
        private System.Windows.Forms.TextBox t1;
        private System.Windows.Forms.DateTimePicker dtp3;
        private System.Windows.Forms.TextBox t3;
        private System.Windows.Forms.DateTimePicker dtp2;
        private System.Windows.Forms.TextBox t2;
        private System.Windows.Forms.Button bot2;
        private System.Windows.Forms.Button bot1;
        private System.Windows.Forms.Button bot4;
        private System.Windows.Forms.Button bot3;
        private System.Windows.Forms.Button bot5;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn concepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn responsable;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechainicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechacompromiso;
        private System.Windows.Forms.DataGridViewTextBoxColumn pavance;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechajunta;
        private System.Windows.Forms.Button bot6;
        private System.Windows.Forms.TextBox tarchivo;
        private System.Windows.Forms.Button b1;
        private System.Windows.Forms.OpenFileDialog ofd;
    }
}