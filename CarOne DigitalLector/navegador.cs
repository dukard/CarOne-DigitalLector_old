using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarOne_DigitalLector
{
    public partial class navegador : Form
    {
        string tipo;

        public navegador(int ancho,int altura,string log,string pas,bool tipoconex,string seccion)
        {
            InitializeComponent();
            
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.Width = ancho;
            this.Height = altura;
            //string html = Properties.Resources.waiting2;            
            wb.DocumentText = "0";
            wb.Document.OpenNew(true);

            /*var filePath = System.Reflection.Assembly.GetExecutingAssembly().Location + "\\..\\..\\Resources\noimage2.png";
            wb.DocumentText = "<img src='" + filePath + "' />";
            */

            wb.Document.Write("<html><head><title></title><body><center><h1>Cargando ...</h1><br/><br/><br/><!-- <img src='icon2.png' /> --></center></body></head></html>");
            //wb.Document.Write("<html><head><style>body{    margin: 0;    padding: 0;    font-family: verdana;}.center{    position: absolute;    top: 50%;    left: 50%;    transform: translate(-50%,-50%);}.ring{    width: 300px;    height: 300px;    border-radius: 50%;    box-shadow: 0 4px 0 #FFFFFF;    background: transparent;    animation: animate 1s linear infinite;}.text{    width: 300px;    height: 300px;    border-radius: 50%;    color: #FFFFFF;    position: absolute;    top: 0;    left: 0;    text-align: center;    line-height:300px;    font-size: 2em;    background: transparent;    box-shadow: 0 0 5px rgba(0,0,0,0.2);}@keyframes animate{    0%    {        transform:rotate(0deg);    }    100% {        transform: rotate(720deg);    }}</style><title></title></head><body><div class=\"center\">    <div class=\"text\">Cargando...</div>    <div class=\"ring\"></div></div></body></html>");
            wb.Refresh();
            
            
            if (tipoconex) tipo = "http://192.168.11.171:8880/";
            else tipo = "http://prospectos.carone.com.mx:8880/";


            //////wb.Navigate(tipo + "ws4/losarchivos/waiting3.html");



            wb.Navigate(tipo + "juntas/index.aspx?log=" + log + "&pas=" + pas + "&seccion=" + seccion);
            
            
            //wb.Navigate("http://prospectos.carone.com.mx:8880/quest2");
        }

        protected override void OnPaintBackground(PaintEventArgs e) { /* Ignore */ }

       
    }
}
