namespace CarOne_DigitalLector
{
    partial class modal_downloadfile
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(modal_downloadfile));
            this.pan1 = new System.Windows.Forms.Panel();
            this.rvelocidad = new System.Windows.Forms.Label();
            this.lspeed = new System.Windows.Forms.Label();
            this.rdescargado = new System.Windows.Forms.Label();
            this.ldownloaded = new System.Windows.Forms.Label();
            this.bresume = new System.Windows.Forms.Button();
            this.bpause = new System.Windows.Forms.Button();
            this.bstart = new System.Windows.Forms.Button();
            this.lporcentaje = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.rstatus = new System.Windows.Forms.Label();
            this.lstatus = new System.Windows.Forms.Label();
            this.bclose = new System.Windows.Forms.PictureBox();
            this.bopen = new System.Windows.Forms.Button();
            this.pan1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bclose)).BeginInit();
            this.SuspendLayout();
            // 
            // pan1
            // 
            this.pan1.Controls.Add(this.bopen);
            this.pan1.Controls.Add(this.bclose);
            this.pan1.Controls.Add(this.rvelocidad);
            this.pan1.Controls.Add(this.lspeed);
            this.pan1.Controls.Add(this.rdescargado);
            this.pan1.Controls.Add(this.ldownloaded);
            this.pan1.Controls.Add(this.bresume);
            this.pan1.Controls.Add(this.bpause);
            this.pan1.Controls.Add(this.bstart);
            this.pan1.Controls.Add(this.lporcentaje);
            this.pan1.Controls.Add(this.progressBar);
            this.pan1.Controls.Add(this.rstatus);
            this.pan1.Controls.Add(this.lstatus);
            this.pan1.Location = new System.Drawing.Point(11, 11);
            this.pan1.Name = "pan1";
            this.pan1.Size = new System.Drawing.Size(898, 192);
            this.pan1.TabIndex = 13;
            // 
            // rvelocidad
            // 
            this.rvelocidad.AutoSize = true;
            this.rvelocidad.BackColor = System.Drawing.Color.SteelBlue;
            this.rvelocidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rvelocidad.ForeColor = System.Drawing.Color.White;
            this.rvelocidad.Location = new System.Drawing.Point(112, 165);
            this.rvelocidad.Name = "rvelocidad";
            this.rvelocidad.Size = new System.Drawing.Size(49, 20);
            this.rvelocidad.TabIndex = 21;
            this.rvelocidad.Text = "0 MB";
            // 
            // lspeed
            // 
            this.lspeed.AutoSize = true;
            this.lspeed.BackColor = System.Drawing.Color.SteelBlue;
            this.lspeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lspeed.ForeColor = System.Drawing.Color.White;
            this.lspeed.Location = new System.Drawing.Point(16, 165);
            this.lspeed.Name = "lspeed";
            this.lspeed.Size = new System.Drawing.Size(92, 20);
            this.lspeed.TabIndex = 20;
            this.lspeed.Text = "Velocidad: ";
            // 
            // rdescargado
            // 
            this.rdescargado.AutoSize = true;
            this.rdescargado.BackColor = System.Drawing.Color.SteelBlue;
            this.rdescargado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdescargado.ForeColor = System.Drawing.Color.White;
            this.rdescargado.Location = new System.Drawing.Point(113, 134);
            this.rdescargado.Name = "rdescargado";
            this.rdescargado.Size = new System.Drawing.Size(49, 20);
            this.rdescargado.TabIndex = 19;
            this.rdescargado.Text = "0 MB";
            // 
            // ldownloaded
            // 
            this.ldownloaded.AutoSize = true;
            this.ldownloaded.BackColor = System.Drawing.Color.SteelBlue;
            this.ldownloaded.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ldownloaded.ForeColor = System.Drawing.Color.White;
            this.ldownloaded.Location = new System.Drawing.Point(2, 134);
            this.ldownloaded.Name = "ldownloaded";
            this.ldownloaded.Size = new System.Drawing.Size(110, 20);
            this.ldownloaded.TabIndex = 18;
            this.ldownloaded.Text = "Descargado: ";
            // 
            // bresume
            // 
            this.bresume.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bresume.Location = new System.Drawing.Point(398, 88);
            this.bresume.Name = "bresume";
            this.bresume.Size = new System.Drawing.Size(180, 30);
            this.bresume.TabIndex = 17;
            this.bresume.Text = "Continuar Descarga";
            this.bresume.UseVisualStyleBackColor = true;
            this.bresume.Click += new System.EventHandler(this.bresume_Click);
            // 
            // bpause
            // 
            this.bpause.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bpause.Location = new System.Drawing.Point(231, 88);
            this.bpause.Name = "bpause";
            this.bpause.Size = new System.Drawing.Size(150, 30);
            this.bpause.TabIndex = 16;
            this.bpause.Text = "Pausar Descarga";
            this.bpause.UseVisualStyleBackColor = true;
            this.bpause.Click += new System.EventHandler(this.bpause_Click);
            // 
            // bstart
            // 
            this.bstart.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bstart.Location = new System.Drawing.Point(44, 88);
            this.bstart.Name = "bstart";
            this.bstart.Size = new System.Drawing.Size(171, 30);
            this.bstart.TabIndex = 15;
            this.bstart.Text = "Descargar Archivo";
            this.bstart.UseVisualStyleBackColor = true;
            this.bstart.Click += new System.EventHandler(this.bstart_Click);
            // 
            // lporcentaje
            // 
            this.lporcentaje.AutoSize = true;
            this.lporcentaje.BackColor = System.Drawing.Color.SteelBlue;
            this.lporcentaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lporcentaje.ForeColor = System.Drawing.Color.White;
            this.lporcentaje.Location = new System.Drawing.Point(686, 55);
            this.lporcentaje.Name = "lporcentaje";
            this.lporcentaje.Size = new System.Drawing.Size(36, 20);
            this.lporcentaje.TabIndex = 14;
            this.lporcentaje.Text = "???";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(44, 48);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(636, 23);
            this.progressBar.TabIndex = 13;
            // 
            // rstatus
            // 
            this.rstatus.AutoSize = true;
            this.rstatus.BackColor = System.Drawing.Color.SteelBlue;
            this.rstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rstatus.ForeColor = System.Drawing.Color.White;
            this.rstatus.Location = new System.Drawing.Point(105, 7);
            this.rstatus.Name = "rstatus";
            this.rstatus.Size = new System.Drawing.Size(36, 20);
            this.rstatus.TabIndex = 12;
            this.rstatus.Text = "???";
            // 
            // lstatus
            // 
            this.lstatus.AutoSize = true;
            this.lstatus.BackColor = System.Drawing.Color.SteelBlue;
            this.lstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstatus.ForeColor = System.Drawing.Color.White;
            this.lstatus.Location = new System.Drawing.Point(41, 7);
            this.lstatus.Name = "lstatus";
            this.lstatus.Size = new System.Drawing.Size(67, 20);
            this.lstatus.TabIndex = 11;
            this.lstatus.Text = "Status: ";
            // 
            // bclose
            // 
            this.bclose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bclose.BackColor = System.Drawing.Color.Transparent;
            this.bclose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bclose.Image = ((System.Drawing.Image)(resources.GetObject("bclose.Image")));
            this.bclose.Location = new System.Drawing.Point(857, 7);
            this.bclose.Margin = new System.Windows.Forms.Padding(4);
            this.bclose.Name = "bclose";
            this.bclose.Size = new System.Drawing.Size(36, 34);
            this.bclose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.bclose.TabIndex = 22;
            this.bclose.TabStop = false;
            this.bclose.Click += new System.EventHandler(this.bclose_Click_1);
            // 
            // bopen
            // 
            this.bopen.Enabled = false;
            this.bopen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bopen.Location = new System.Drawing.Point(594, 88);
            this.bopen.Name = "bopen";
            this.bopen.Size = new System.Drawing.Size(150, 30);
            this.bopen.TabIndex = 23;
            this.bopen.Text = "Abrir Descarga";
            this.bopen.UseVisualStyleBackColor = true;
            this.bopen.Click += new System.EventHandler(this.bopen_Click);
            // 
            // modal_downloadfile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(925, 215);
            this.Controls.Add(this.pan1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "modal_downloadfile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "modal_downloadfile";
            this.pan1.ResumeLayout(false);
            this.pan1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bclose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pan1;
        private System.Windows.Forms.PictureBox bclose;
        private System.Windows.Forms.Label rvelocidad;
        private System.Windows.Forms.Label lspeed;
        private System.Windows.Forms.Label rdescargado;
        private System.Windows.Forms.Label ldownloaded;
        private System.Windows.Forms.Button bresume;
        private System.Windows.Forms.Button bpause;
        private System.Windows.Forms.Button bstart;
        private System.Windows.Forms.Label lporcentaje;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label rstatus;
        private System.Windows.Forms.Label lstatus;
        private System.Windows.Forms.Button bopen;
    }
}