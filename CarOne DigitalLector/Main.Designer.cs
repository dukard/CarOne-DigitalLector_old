
namespace CarOne_DigitalLector
{
    partial class Main
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.t1 = new System.Windows.Forms.TextBox();
            this.t2 = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.benviar = new System.Windows.Forms.Button();
            this.bclose = new System.Windows.Forms.PictureBox();
            this.bmin = new System.Windows.Forms.PictureBox();
            this.lbl = new System.Windows.Forms.Label();
            this.toggle1 = new System.Windows.Forms.PictureBox();
            this.pan1 = new System.Windows.Forms.Panel();
            this.pan2 = new System.Windows.Forms.Panel();
            this.waiting01 = new Bunifu.UI.WinForms.BunifuCircleProgress();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bclose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bmin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.toggle1)).BeginInit();
            this.pan1.SuspendLayout();
            this.pan2.SuspendLayout();
            this.SuspendLayout();
            // 
            // t1
            // 
            this.t1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(13)))), ((int)(((byte)(95)))));
            this.t1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.t1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.t1.ForeColor = System.Drawing.Color.DimGray;
            this.t1.Location = new System.Drawing.Point(8, 79);
            this.t1.Name = "t1";
            this.t1.Size = new System.Drawing.Size(414, 22);
            this.t1.TabIndex = 1;
            this.t1.Text = "USUARIO";
            this.t1.Enter += new System.EventHandler(this.t1_Enter);
            this.t1.Leave += new System.EventHandler(this.t1_Leave);
            // 
            // t2
            // 
            this.t2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(13)))), ((int)(((byte)(95)))));
            this.t2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.t2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.t2.ForeColor = System.Drawing.Color.DimGray;
            this.t2.Location = new System.Drawing.Point(8, 151);
            this.t2.Name = "t2";
            this.t2.Size = new System.Drawing.Size(414, 22);
            this.t2.TabIndex = 2;
            this.t2.Text = "PASSWORD";
            this.t2.Enter += new System.EventHandler(this.t2_Enter);
            this.t2.Leave += new System.EventHandler(this.t2_Leave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(8, 103);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(412, 2);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(8, 175);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(412, 2);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // benviar
            // 
            this.benviar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(13)))), ((int)(((byte)(95)))));
            this.benviar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.benviar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Navy;
            this.benviar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Blue;
            this.benviar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.benviar.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.benviar.ForeColor = System.Drawing.Color.White;
            this.benviar.Location = new System.Drawing.Point(8, 224);
            this.benviar.Name = "benviar";
            this.benviar.Size = new System.Drawing.Size(412, 40);
            this.benviar.TabIndex = 0;
            this.benviar.Text = "Enviar";
            this.benviar.UseVisualStyleBackColor = false;
            this.benviar.Click += new System.EventHandler(this.benviar_Click);
            // 
            // bclose
            // 
            this.bclose.BackColor = System.Drawing.Color.Transparent;
            this.bclose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bclose.Image = ((System.Drawing.Image)(resources.GetObject("bclose.Image")));
            this.bclose.Location = new System.Drawing.Point(4, 2);
            this.bclose.Name = "bclose";
            this.bclose.Size = new System.Drawing.Size(27, 28);
            this.bclose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.bclose.TabIndex = 4;
            this.bclose.TabStop = false;
            this.bclose.Click += new System.EventHandler(this.bclose_Click);
            // 
            // bmin
            // 
            this.bmin.BackColor = System.Drawing.Color.Transparent;
            this.bmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bmin.Image = ((System.Drawing.Image)(resources.GetObject("bmin.Image")));
            this.bmin.Location = new System.Drawing.Point(37, 3);
            this.bmin.Name = "bmin";
            this.bmin.Size = new System.Drawing.Size(27, 28);
            this.bmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.bmin.TabIndex = 5;
            this.bmin.TabStop = false;
            this.bmin.Click += new System.EventHandler(this.bmin_Click);
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.BackColor = System.Drawing.Color.Transparent;
            this.lbl.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.ForeColor = System.Drawing.Color.White;
            this.lbl.Location = new System.Drawing.Point(154, 0);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(180, 15);
            this.lbl.TabIndex = 6;
            this.lbl.Text = "Tipo de Conexión:  Internet";
            this.lbl.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lbl_MouseDown);
            // 
            // toggle1
            // 
            this.toggle1.BackColor = System.Drawing.Color.Transparent;
            this.toggle1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.toggle1.Image = ((System.Drawing.Image)(resources.GetObject("toggle1.Image")));
            this.toggle1.Location = new System.Drawing.Point(108, -2);
            this.toggle1.Name = "toggle1";
            this.toggle1.Size = new System.Drawing.Size(41, 19);
            this.toggle1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.toggle1.TabIndex = 7;
            this.toggle1.TabStop = false;
            this.toggle1.Click += new System.EventHandler(this.toggle1_Click);
            // 
            // pan1
            // 
            this.pan1.BackColor = System.Drawing.Color.Transparent;
            this.pan1.Controls.Add(this.benviar);
            this.pan1.Controls.Add(this.t1);
            this.pan1.Controls.Add(this.toggle1);
            this.pan1.Controls.Add(this.t2);
            this.pan1.Controls.Add(this.lbl);
            this.pan1.Controls.Add(this.pictureBox1);
            this.pan1.Controls.Add(this.pictureBox2);
            this.pan1.Location = new System.Drawing.Point(308, 8);
            this.pan1.Name = "pan1";
            this.pan1.Size = new System.Drawing.Size(432, 316);
            this.pan1.TabIndex = 17;
            this.pan1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pan1_MouseDown);
            // 
            // pan2
            // 
            this.pan2.BackColor = System.Drawing.Color.Transparent;
            this.pan2.Controls.Add(this.waiting01);
            this.pan2.Location = new System.Drawing.Point(22, 71);
            this.pan2.Name = "pan2";
            this.pan2.Size = new System.Drawing.Size(232, 227);
            this.pan2.TabIndex = 18;
            this.pan2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pan2_MouseDown);
            // 
            // waiting01
            // 
            this.waiting01.Animated = true;
            this.waiting01.AnimationInterval = 3;
            this.waiting01.AnimationSpeed = 1;
            this.waiting01.BackColor = System.Drawing.Color.Transparent;
            this.waiting01.CircleMargin = 10;
            this.waiting01.Font = new System.Drawing.Font("Microsoft Sans Serif", 40F, System.Drawing.FontStyle.Bold);
            this.waiting01.ForeColor = System.Drawing.Color.Transparent;
            this.waiting01.IsPercentage = false;
            this.waiting01.LineProgressThickness = 10;
            this.waiting01.LineThickness = 10;
            this.waiting01.Location = new System.Drawing.Point(47, 49);
            this.waiting01.Name = "waiting01";
            this.waiting01.ProgressAnimationSpeed = 200;
            this.waiting01.ProgressBackColor = System.Drawing.Color.Transparent;
            this.waiting01.ProgressColor = System.Drawing.Color.DodgerBlue;
            this.waiting01.ProgressColor2 = System.Drawing.Color.DodgerBlue;
            this.waiting01.ProgressEndCap = Bunifu.UI.WinForms.BunifuCircleProgress.CapStyles.Round;
            this.waiting01.ProgressFillStyle = Bunifu.UI.WinForms.BunifuCircleProgress.FillStyles.Solid;
            this.waiting01.ProgressStartCap = Bunifu.UI.WinForms.BunifuCircleProgress.CapStyles.Round;
            this.waiting01.SecondaryFont = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.waiting01.Size = new System.Drawing.Size(134, 134);
            this.waiting01.SubScriptColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.waiting01.SubScriptMargin = new System.Windows.Forms.Padding(5, -20, 0, 0);
            this.waiting01.SubScriptText = "";
            this.waiting01.SuperScriptColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.waiting01.SuperScriptMargin = new System.Windows.Forms.Padding(5, 20, 0, 0);
            this.waiting01.SuperScriptText = "";
            this.waiting01.TabIndex = 16;
            this.waiting01.Text = "30";
            this.waiting01.TextMargin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.waiting01.Value = 30;
            this.waiting01.ValueByTransition = 30;
            this.waiting01.ValueMargin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(780, 330);
            this.Controls.Add(this.pan1);
            this.Controls.Add(this.bmin);
            this.Controls.Add(this.bclose);
            this.Controls.Add(this.pan2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Main";
            this.Opacity = 0.95D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CarOne Digital Lector";
            this.Load += new System.EventHandler(this.Main_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Main_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bclose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bmin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.toggle1)).EndInit();
            this.pan1.ResumeLayout(false);
            this.pan1.PerformLayout();
            this.pan2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox t1;
        private System.Windows.Forms.TextBox t2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button benviar;
        private System.Windows.Forms.PictureBox bclose;
        private System.Windows.Forms.PictureBox bmin;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.PictureBox toggle1;
        private System.Windows.Forms.Panel pan1;
        private System.Windows.Forms.Panel pan2;
        private Bunifu.UI.WinForms.BunifuCircleProgress waiting01;
    }
}

