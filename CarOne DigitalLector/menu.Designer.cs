
namespace CarOne_DigitalLector
{
    partial class menu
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(menu));
            this.sidebar = new System.Windows.Forms.Panel();
            this.b4 = new System.Windows.Forms.Button();
            this.b3 = new System.Windows.Forms.Button();
            this.sublector = new System.Windows.Forms.Panel();
            this.subb5 = new System.Windows.Forms.Button();
            this.subb4 = new System.Windows.Forms.Button();
            this.subb3 = new System.Windows.Forms.Button();
            this.b2 = new System.Windows.Forms.Button();
            this.subaltas = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.subb2 = new System.Windows.Forms.Button();
            this.subb1 = new System.Windows.Forms.Button();
            this.b1 = new System.Windows.Forms.Button();
            this.tilebar = new System.Windows.Forms.Panel();
            this.toptitulo = new System.Windows.Forms.Label();
            this.hamburger = new System.Windows.Forms.PictureBox();
            this.titulo = new System.Windows.Forms.PictureBox();
            this.bmin = new System.Windows.Forms.PictureBox();
            this.bclose = new System.Windows.Forms.PictureBox();
            this.sidebartimer = new System.Windows.Forms.Timer(this.components);
            this.main_panel = new System.Windows.Forms.Panel();
            this.sidebar.SuspendLayout();
            this.sublector.SuspendLayout();
            this.subaltas.SuspendLayout();
            this.tilebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hamburger)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.titulo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bmin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bclose)).BeginInit();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.sidebar03;
            this.sidebar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.sidebar.Controls.Add(this.b4);
            this.sidebar.Controls.Add(this.b3);
            this.sidebar.Controls.Add(this.sublector);
            this.sidebar.Controls.Add(this.b2);
            this.sidebar.Controls.Add(this.subaltas);
            this.sidebar.Controls.Add(this.b1);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 40);
            this.sidebar.MaximumSize = new System.Drawing.Size(277, 0);
            this.sidebar.MinimumSize = new System.Drawing.Size(45, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Padding = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.sidebar.Size = new System.Drawing.Size(277, 489);
            this.sidebar.TabIndex = 11;
            this.sidebar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sidebar_MouseDown);
            // 
            // b4
            // 
            this.b4.BackColor = System.Drawing.Color.Transparent;
            this.b4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.b4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.b4.Dock = System.Windows.Forms.DockStyle.Top;
            this.b4.FlatAppearance.BorderSize = 0;
            this.b4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.b4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.b4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b4.ForeColor = System.Drawing.Color.White;
            this.b4.Location = new System.Drawing.Point(5, 386);
            this.b4.Name = "b4";
            this.b4.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.b4.Size = new System.Drawing.Size(267, 45);
            this.b4.TabIndex = 5;
            this.b4.TabStop = false;
            this.b4.Tag = "9";
            this.b4.Text = "Permisos";
            this.b4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.b4.UseVisualStyleBackColor = false;
            this.b4.Click += new System.EventHandler(this.botones_Click);
            // 
            // b3
            // 
            this.b3.BackColor = System.Drawing.Color.Transparent;
            this.b3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.b3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.b3.Dock = System.Windows.Forms.DockStyle.Top;
            this.b3.FlatAppearance.BorderSize = 0;
            this.b3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.b3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.b3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b3.ForeColor = System.Drawing.Color.White;
            this.b3.Location = new System.Drawing.Point(5, 341);
            this.b3.Name = "b3";
            this.b3.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.b3.Size = new System.Drawing.Size(267, 45);
            this.b3.TabIndex = 4;
            this.b3.TabStop = false;
            this.b3.Tag = "3";
            this.b3.Text = "Juntas";
            this.b3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.b3.UseVisualStyleBackColor = false;
            this.b3.Click += new System.EventHandler(this.botones_Click);
            this.b3.MouseLeave += new System.EventHandler(this.manage_leave);
            this.b3.MouseHover += new System.EventHandler(this.manage_hover);
            // 
            // sublector
            // 
            this.sublector.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.sidebar03;
            this.sublector.Controls.Add(this.subb5);
            this.sublector.Controls.Add(this.subb4);
            this.sublector.Controls.Add(this.subb3);
            this.sublector.Dock = System.Windows.Forms.DockStyle.Top;
            this.sublector.Location = new System.Drawing.Point(5, 195);
            this.sublector.Name = "sublector";
            this.sublector.Size = new System.Drawing.Size(267, 146);
            this.sublector.TabIndex = 3;
            // 
            // subb5
            // 
            this.subb5.BackColor = System.Drawing.Color.Transparent;
            this.subb5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.subb5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.subb5.Dock = System.Windows.Forms.DockStyle.Top;
            this.subb5.FlatAppearance.BorderSize = 0;
            this.subb5.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.subb5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.subb5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.subb5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subb5.ForeColor = System.Drawing.Color.White;
            this.subb5.Location = new System.Drawing.Point(0, 90);
            this.subb5.Name = "subb5";
            this.subb5.Padding = new System.Windows.Forms.Padding(70, 0, 0, 0);
            this.subb5.Size = new System.Drawing.Size(267, 45);
            this.subb5.TabIndex = 2;
            this.subb5.TabStop = false;
            this.subb5.Tag = "8";
            this.subb5.Text = "Asistencia";
            this.subb5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.subb5.UseVisualStyleBackColor = false;
            this.subb5.Click += new System.EventHandler(this.botones_Click);
            this.subb5.MouseLeave += new System.EventHandler(this.manage_leave);
            this.subb5.MouseHover += new System.EventHandler(this.managesub_hover);
            // 
            // subb4
            // 
            this.subb4.BackColor = System.Drawing.Color.Transparent;
            this.subb4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.subb4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.subb4.Dock = System.Windows.Forms.DockStyle.Top;
            this.subb4.FlatAppearance.BorderSize = 0;
            this.subb4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.subb4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.subb4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.subb4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subb4.ForeColor = System.Drawing.Color.White;
            this.subb4.Location = new System.Drawing.Point(0, 45);
            this.subb4.Name = "subb4";
            this.subb4.Padding = new System.Windows.Forms.Padding(70, 0, 0, 0);
            this.subb4.Size = new System.Drawing.Size(267, 45);
            this.subb4.TabIndex = 1;
            this.subb4.TabStop = false;
            this.subb4.Tag = "7";
            this.subb4.Text = "Verificar Huella";
            this.subb4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.subb4.UseVisualStyleBackColor = false;
            this.subb4.Click += new System.EventHandler(this.botones_Click);
            this.subb4.MouseLeave += new System.EventHandler(this.manage_leave);
            this.subb4.MouseHover += new System.EventHandler(this.managesub_hover);
            // 
            // subb3
            // 
            this.subb3.BackColor = System.Drawing.Color.Transparent;
            this.subb3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.subb3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.subb3.Dock = System.Windows.Forms.DockStyle.Top;
            this.subb3.FlatAppearance.BorderSize = 0;
            this.subb3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.subb3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.subb3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.subb3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subb3.ForeColor = System.Drawing.Color.White;
            this.subb3.Location = new System.Drawing.Point(0, 0);
            this.subb3.Name = "subb3";
            this.subb3.Padding = new System.Windows.Forms.Padding(70, 0, 0, 0);
            this.subb3.Size = new System.Drawing.Size(267, 45);
            this.subb3.TabIndex = 0;
            this.subb3.TabStop = false;
            this.subb3.Tag = "6";
            this.subb3.Text = "Registrar Huella";
            this.subb3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.subb3.UseVisualStyleBackColor = false;
            this.subb3.Click += new System.EventHandler(this.botones_Click);
            this.subb3.MouseLeave += new System.EventHandler(this.manage_leave);
            this.subb3.MouseHover += new System.EventHandler(this.managesub_hover);
            // 
            // b2
            // 
            this.b2.BackColor = System.Drawing.Color.Transparent;
            this.b2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.b2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.b2.Dock = System.Windows.Forms.DockStyle.Top;
            this.b2.FlatAppearance.BorderSize = 0;
            this.b2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.b2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.b2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b2.ForeColor = System.Drawing.Color.White;
            this.b2.Location = new System.Drawing.Point(5, 150);
            this.b2.Name = "b2";
            this.b2.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.b2.Size = new System.Drawing.Size(267, 45);
            this.b2.TabIndex = 2;
            this.b2.TabStop = false;
            this.b2.Tag = "2";
            this.b2.Text = "Lector Dactilar";
            this.b2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.b2.UseVisualStyleBackColor = false;
            this.b2.Click += new System.EventHandler(this.botones_Click);
            this.b2.MouseLeave += new System.EventHandler(this.manage_leave);
            this.b2.MouseHover += new System.EventHandler(this.manage_hover);
            // 
            // subaltas
            // 
            this.subaltas.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.sidebar03;
            this.subaltas.Controls.Add(this.button1);
            this.subaltas.Controls.Add(this.subb2);
            this.subaltas.Controls.Add(this.subb1);
            this.subaltas.Dock = System.Windows.Forms.DockStyle.Top;
            this.subaltas.Location = new System.Drawing.Point(5, 50);
            this.subaltas.Name = "subaltas";
            this.subaltas.Size = new System.Drawing.Size(267, 100);
            this.subaltas.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Dock = System.Windows.Forms.DockStyle.Top;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(0, 90);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(70, 0, 0, 0);
            this.button1.Size = new System.Drawing.Size(267, 45);
            this.button1.TabIndex = 6;
            this.button1.TabStop = false;
            this.button1.Tag = "5";
            this.button1.Text = "Permisos";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // subb2
            // 
            this.subb2.BackColor = System.Drawing.Color.Transparent;
            this.subb2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.subb2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.subb2.Dock = System.Windows.Forms.DockStyle.Top;
            this.subb2.FlatAppearance.BorderSize = 0;
            this.subb2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.subb2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.subb2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.subb2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subb2.ForeColor = System.Drawing.Color.White;
            this.subb2.Location = new System.Drawing.Point(0, 45);
            this.subb2.Name = "subb2";
            this.subb2.Padding = new System.Windows.Forms.Padding(70, 0, 0, 0);
            this.subb2.Size = new System.Drawing.Size(267, 45);
            this.subb2.TabIndex = 1;
            this.subb2.TabStop = false;
            this.subb2.Tag = "5";
            this.subb2.Text = "Participantes";
            this.subb2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.subb2.UseVisualStyleBackColor = false;
            this.subb2.Click += new System.EventHandler(this.botones_Click);
            this.subb2.MouseLeave += new System.EventHandler(this.manage_leave);
            this.subb2.MouseHover += new System.EventHandler(this.managesub_hover);
            // 
            // subb1
            // 
            this.subb1.BackColor = System.Drawing.Color.Transparent;
            this.subb1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.subb1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.subb1.Dock = System.Windows.Forms.DockStyle.Top;
            this.subb1.FlatAppearance.BorderSize = 0;
            this.subb1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.subb1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.subb1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.subb1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subb1.ForeColor = System.Drawing.Color.White;
            this.subb1.Location = new System.Drawing.Point(0, 0);
            this.subb1.Name = "subb1";
            this.subb1.Padding = new System.Windows.Forms.Padding(70, 0, 0, 0);
            this.subb1.Size = new System.Drawing.Size(267, 45);
            this.subb1.TabIndex = 0;
            this.subb1.TabStop = false;
            this.subb1.Tag = "4";
            this.subb1.Text = "Objetivos";
            this.subb1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.subb1.UseVisualStyleBackColor = false;
            this.subb1.Click += new System.EventHandler(this.botones_Click);
            this.subb1.MouseLeave += new System.EventHandler(this.manage_leave);
            this.subb1.MouseHover += new System.EventHandler(this.managesub_hover);
            // 
            // b1
            // 
            this.b1.BackColor = System.Drawing.Color.Transparent;
            this.b1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.b1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.b1.Dock = System.Windows.Forms.DockStyle.Top;
            this.b1.FlatAppearance.BorderSize = 0;
            this.b1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.b1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.b1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b1.ForeColor = System.Drawing.Color.White;
            this.b1.Location = new System.Drawing.Point(5, 5);
            this.b1.Name = "b1";
            this.b1.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.b1.Size = new System.Drawing.Size(267, 45);
            this.b1.TabIndex = 0;
            this.b1.TabStop = false;
            this.b1.Tag = "1";
            this.b1.Text = "Altas";
            this.b1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.b1.UseVisualStyleBackColor = false;
            this.b1.Click += new System.EventHandler(this.botones_Click);
            this.b1.MouseLeave += new System.EventHandler(this.manage_leave);
            this.b1.MouseHover += new System.EventHandler(this.manage_hover);
            // 
            // tilebar
            // 
            this.tilebar.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.sidebar03;
            this.tilebar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tilebar.Controls.Add(this.toptitulo);
            this.tilebar.Controls.Add(this.hamburger);
            this.tilebar.Controls.Add(this.titulo);
            this.tilebar.Controls.Add(this.bmin);
            this.tilebar.Controls.Add(this.bclose);
            this.tilebar.Dock = System.Windows.Forms.DockStyle.Top;
            this.tilebar.Location = new System.Drawing.Point(0, 0);
            this.tilebar.Name = "tilebar";
            this.tilebar.Size = new System.Drawing.Size(963, 40);
            this.tilebar.TabIndex = 12;
            this.tilebar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tilebar_MouseDown);
            // 
            // toptitulo
            // 
            this.toptitulo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.toptitulo.AutoSize = true;
            this.toptitulo.BackColor = System.Drawing.Color.Transparent;
            this.toptitulo.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toptitulo.ForeColor = System.Drawing.Color.White;
            this.toptitulo.Location = new System.Drawing.Point(627, 6);
            this.toptitulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.toptitulo.Name = "toptitulo";
            this.toptitulo.Size = new System.Drawing.Size(44, 26);
            this.toptitulo.TabIndex = 15;
            this.toptitulo.Text = "[   ]";
            this.toptitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toptitulo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.toptitulo_MouseDown);
            // 
            // hamburger
            // 
            this.hamburger.Cursor = System.Windows.Forms.Cursors.Hand;
            this.hamburger.Image = global::CarOne_DigitalLector.Properties.Resources.hsmenu;
            this.hamburger.Location = new System.Drawing.Point(7, 5);
            this.hamburger.Name = "hamburger";
            this.hamburger.Size = new System.Drawing.Size(28, 28);
            this.hamburger.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.hamburger.TabIndex = 14;
            this.hamburger.TabStop = false;
            this.hamburger.Click += new System.EventHandler(this.hamburger_Click_1);
            // 
            // titulo
            // 
            this.titulo.Image = global::CarOne_DigitalLector.Properties.Resources.titulo;
            this.titulo.Location = new System.Drawing.Point(50, -11);
            this.titulo.Name = "titulo";
            this.titulo.Size = new System.Drawing.Size(227, 60);
            this.titulo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.titulo.TabIndex = 13;
            this.titulo.TabStop = false;
            this.titulo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.titulo_MouseDown);
            // 
            // bmin
            // 
            this.bmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bmin.BackColor = System.Drawing.Color.Transparent;
            this.bmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bmin.Image = ((System.Drawing.Image)(resources.GetObject("bmin.Image")));
            this.bmin.Location = new System.Drawing.Point(900, 3);
            this.bmin.Name = "bmin";
            this.bmin.Size = new System.Drawing.Size(27, 28);
            this.bmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.bmin.TabIndex = 12;
            this.bmin.TabStop = false;
            this.bmin.Click += new System.EventHandler(this.bmin_Click);
            // 
            // bclose
            // 
            this.bclose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bclose.BackColor = System.Drawing.Color.Transparent;
            this.bclose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bclose.Image = ((System.Drawing.Image)(resources.GetObject("bclose.Image")));
            this.bclose.Location = new System.Drawing.Point(933, 3);
            this.bclose.Name = "bclose";
            this.bclose.Size = new System.Drawing.Size(27, 28);
            this.bclose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.bclose.TabIndex = 11;
            this.bclose.TabStop = false;
            this.bclose.Click += new System.EventHandler(this.bclose_Click);
            // 
            // sidebartimer
            // 
            this.sidebartimer.Interval = 10;
            this.sidebartimer.Tick += new System.EventHandler(this.sidebartimer_Tick);
            // 
            // main_panel
            // 
            this.main_panel.BackColor = System.Drawing.Color.Transparent;
            this.main_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.main_panel.Location = new System.Drawing.Point(277, 40);
            this.main_panel.Name = "main_panel";
            this.main_panel.Size = new System.Drawing.Size(686, 489);
            this.main_panel.TabIndex = 13;
            this.main_panel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.main_panel_MouseDown);
            // 
            // menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::CarOne_DigitalLector.Properties.Resources.qqqq;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(963, 529);
            this.Controls.Add(this.main_panel);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.tilebar);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "menu";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.menu_FormClosed);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.menu_MouseDown);
            this.sidebar.ResumeLayout(false);
            this.sublector.ResumeLayout(false);
            this.subaltas.ResumeLayout(false);
            this.tilebar.ResumeLayout(false);
            this.tilebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hamburger)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.titulo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bmin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bclose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel tilebar;
        private System.Windows.Forms.PictureBox bmin;
        private System.Windows.Forms.PictureBox bclose;
        private System.Windows.Forms.PictureBox titulo;
        private System.Windows.Forms.Timer sidebartimer;
        private System.Windows.Forms.PictureBox hamburger;
        private System.Windows.Forms.Button b1;
        private System.Windows.Forms.Panel subaltas;
        private System.Windows.Forms.Button subb1;
        private System.Windows.Forms.Button subb2;
        private System.Windows.Forms.Button b2;
        private System.Windows.Forms.Panel sublector;
        private System.Windows.Forms.Button subb5;
        private System.Windows.Forms.Button subb4;
        private System.Windows.Forms.Button subb3;
        private System.Windows.Forms.Button b3;
        private System.Windows.Forms.Panel main_panel;
        private System.Windows.Forms.Label toptitulo;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button b4;
    }
}