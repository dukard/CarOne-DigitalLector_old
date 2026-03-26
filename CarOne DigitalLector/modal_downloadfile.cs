using AltoHttp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarOne_DigitalLector
{
    public partial class modal_downloadfile : Form
    {
        HttpDownloader httpdownloader;
        bool tconex;
        string narchivo="";
        string url1 = "http://192.168.11.171:8880/ws4/losarchivos/",url2 = "http://prospectos.carone.com.mx:8880/ws4/losarchivos/";

        public modal_downloadfile(bool tipo_conex,string archivo)
        {
            InitializeComponent();
            tconex = tipo_conex;
            narchivo = archivo;
            pan1.BackColor = Color.FromArgb(150, 4, 103, 153);
            rstatus.Text =narchivo;
            url1 += narchivo;
            url2 += narchivo;
        }

        protected override void OnPaintBackground(PaintEventArgs e) { /*  */ }

        private void bclose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bstart_Click(object sender, EventArgs e)
        {
            if (tconex)  //cliente intranet
            {
                httpdownloader = new HttpDownloader(url1,$"{Application.StartupPath}\\{Path.GetFileName(url1)}");                
            }
            else  //cliente_internet internet
            {
                httpdownloader = new HttpDownloader(url2, $"{Application.StartupPath}\\{Path.GetFileName(url2)}");
            }

            httpdownloader.DownloadCompleted += httpdownloader_DownloadCompleted;
            httpdownloader.ProgressChanged += httpdownloader_ProgressChanged;
            httpdownloader.Start();
        }

        private void httpdownloader_ProgressChanged(Object sender, AltoHttp.ProgressChangedEventArgs e)
        {
            progressBar.Value = (int)e.Progress;
            lporcentaje.Text = $"{e.Progress.ToString("0.00")} %";
            rvelocidad.Text = String.Format("{0}  MB/s",(e.SpeedInBytes/1024d/1024d).ToString("0.00"));
            rdescargado.Text= String.Format("{0}  MB/s", (httpdownloader.TotalBytesReceived/1024d/1024d).ToString("0.00"));
            rstatus.Text = "Downloading ...";
        }

        private void httpdownloader_DownloadCompleted(Object sender, EventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                rstatus.Text = "Descarga Terminada !";
                lporcentaje.Text = "100 %";
                bstart.Enabled = false;
                bpause.Enabled = false;
                bresume.Enabled = false;
                bopen.Enabled = true;                
            });
        }

        private void bpause_Click(object sender, EventArgs e)
        {
            if (httpdownloader != null) httpdownloader.Pause();
        }

        private void bresume_Click(object sender, EventArgs e)
        {
            if (httpdownloader != null) httpdownloader.Resume();
        }

        private void bopen_Click(object sender, EventArgs e)
        {
            if (tconex)  //cliente intranet
            {
                Process.Start($"{Application.StartupPath}\\{Path.GetFileName(url1)}");
            }
            else  //cliente_internet internet
            {
                Process.Start($"{Application.StartupPath}\\{Path.GetFileName(url2)}");
            }
        }



    }
}
