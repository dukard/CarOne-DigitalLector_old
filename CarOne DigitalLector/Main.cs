using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace CarOne_DigitalLector
{
    public partial class Main : Form
    {
        bool btoggle = false;

        public Main()
        {
            InitializeComponent();
            pan2.Size = new Size(432, 316);
            pan2.Location = new Point(308,8);
            waiting01.Location = new Point(149,91);            
            waiting01.Value = 30;
            waiting01.SubScriptText = "";
            waiting01.SuperScriptText = "";
            waiting01.Text = "";
            waiting01.AnimationInterval = 3;
            waiting01.AnimationSpeed = 1;
            waiting01.ProgressBackColor = Color.Transparent;
            pan2.Visible = false;


            /*
            ////MIENTRAS
            this.ShowInTaskbar = false;
            //menu formmenu = new menu("{\"admininfo\":[{\"id\":2,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Autos Nuevos\",\"puesto\":\"Gerente General\",\"nombre\":\"prueba2\",\"email\":\"juan2@gmail.com\",\"telefono\":\"154214587\",\"login\":\"ansinaes\",\"pass\":\"ansinaes\"}]}", true);
            //menu formmenu = new menu("{\"admininfo\":[{\"id\":2,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Autos Nuevos\",\"puesto\":\"Gerente General\",\"nombre\":\"prueba2\",\"email\":\"juan2@gmail.com\",\"telefono\":\"154214587\",\"login\":\"ansinaes\",\"pass\":\"ansinaes\"}]}", false);
            formmenu.Show(this);
            this.Hide();
            */
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // turn on WS_EX_TOOLWINDOW style bit
                cp.ExStyle |= 0x80;
                return cp;
            }
        }


        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd,int wmsg,int wparam,int lparam);


        private void Main_Load(object sender, EventArgs e)
        {
            if (btoggle)
            {
                toggle1.Image = Properties.Resources.togg1;
                lbl.Text = "Tipo de Conexión:  Intranet";
            }
            else
            {
                toggle1.Image = Properties.Resources.togg0;
                lbl.Text = "Tipo de Conexión:  Internet";
            }

            /*toggle1.Image = Image.FromFile(System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal) + @"\togg1.png");
             if (pictureBox1.Image != null)
             { pictureBox1.Image.Dispose();  
               pictureBox1.Image = null;  
             }*/

        }

        private void t1_Enter(object sender, EventArgs e)
        {
            if (t1.Text == "USUARIO")
            {
                t1.Text = "";
                t1.ForeColor = Color.White;
            }
        }

        private void t1_Leave(object sender, EventArgs e)
        {
            if (t1.Text == "")
            {
                t1.Text = "USUARIO";
                t1.ForeColor = Color.DimGray;
            }
        }

        private void t2_Enter(object sender, EventArgs e)
        {
            if (t2.Text == "PASSWORD")
            {
                t2.Text = "";
                t2.ForeColor = Color.White;
                t2.UseSystemPasswordChar = true;
            }
        }

        private void t2_Leave(object sender, EventArgs e)
        {
            if (t2.Text == "")
            {
                t2.Text = "PASSWORD";
                t2.ForeColor = Color.DimGray;
                t2.UseSystemPasswordChar = false;
            }
        }

        private void bclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void bmin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Main_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle,0x112,0xf012,0);
        }

        private void lbl_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void pan1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void pan2_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void toggle1_Click(object sender, EventArgs e)
        {
            btoggle = !btoggle;

            if (btoggle)
            {
                toggle1.Image = Properties.Resources.togg1;
                lbl.Text = "Tipo de Conexión:  Intranet";
            }
            else
            {
                toggle1.Image = Properties.Resources.togg0;
                lbl.Text = "Tipo de Conexión:  Internet";
            }
        }

        private void benviar_Click(object sender, EventArgs e)
        {
            if (btoggle)  //cliente intranet
            {
                pan1.Visible = false;
                pan2.Visible = true;
                cliente_intranet.serviciowebSoapClient cliente2 = new cliente_intranet.serviciowebSoapClient();
                string resultado = cliente2.login_admin(t1.Text.Trim(), t2.Text.Trim());

                if (resultado.Substring(0, 7) == "Error: ")
                {
                    MessageBox.Show(resultado);
                    pan1.Visible = true;
                    pan2.Visible = false;
                }
                else
                {
                    menu formmenu = new menu(resultado,btoggle);
                    formmenu.Show(this);
                    this.Hide();
                    this.ShowInTaskbar = false;
                }
            }
            else  //cliente_internet internet
            {
                pan1.Visible = false;
                pan2.Visible = true;
                cliente_internet.serviciowebSoapClient cliente2 = new cliente_internet.serviciowebSoapClient();
                string resultado = cliente2.login_admin(t1.Text.Trim(), t2.Text.Trim());

                if (resultado.Substring(0, 7) == "Error: ")
                {
                    MessageBox.Show(resultado);
                    pan1.Visible = true;
                    pan2.Visible = false;
                }
                else
                {
                    menu formmenu = new menu(resultado, btoggle);
                    formmenu.Show(this);
                    this.Hide();
                    this.ShowInTaskbar = false;
                }
            }

        }



        
    }
}
