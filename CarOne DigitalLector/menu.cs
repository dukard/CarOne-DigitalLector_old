using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Newtonsoft.Json;

namespace CarOne_DigitalLector
{
    public partial class menu : Form
    {
        string admindat, log, pas, idadmin,marca,agencia;
        bool sidebarexpand, tipo_conex;
        private Form activeform;
        delegate void Function();	// a simple delegate for marshalling calls from event handlers to the GUI thread
        private DPFP.Template Template;        
        capturarhuella capture;
        verificarhuella capture2;
        asistenciahuella capture3;
        juntas capture4;

        public menu(string admin_dat, bool conex)
        {
            int h, w, h1, w1;
            InitializeComponent();
            //MessageBox.Show(admin_dat);

            tipo_conex = conex;
            admindat = admin_dat;

            var json_obj = JsonConvert.DeserializeObject<dynamic>(admindat);

            foreach (var item in json_obj["admininfo"])
            {
                //MessageBox.Show(item["login"].ToString() + " -- " + item["pass"].ToString());
                log = item["login"].ToString();
                pas = item["pass"].ToString();
                idadmin = item["id"].ToString();
                marca = item["marca"].ToString();
                agencia = item["agencia"].ToString();
            }

            //this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            //this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            h = Screen.PrimaryScreen.WorkingArea.Height;
            w = Screen.PrimaryScreen.WorkingArea.Width;
            //this.ClientSize = new Size(w, h);
            this.Size = new Size(w - 100, h - 100);
            w1 = (w / 2) - ((w - 100) / 2);
            h1 = (h / 2) - ((h - 100) / 2);
            this.Location = new Point(w1, h1);
            tilebar.BackColor = Color.FromArgb(0, 0, 0, 0);
            sidebar.BackColor = Color.FromArgb(0, 0, 0, 0);
            sidebar.Width = 45;
            activeform = null;
            toptitulo.Location = new Point(((w / 2) - 50), 5);
            adecuar_paneles();
        }

        private void adecuar_paneles()
        {
            subaltas.Visible = false;
            sublector.Visible = false;
        }

        private void hide_paneles()
        {
            if (subaltas.Visible == true) subaltas.Visible = false;
            if (sublector.Visible == true) sublector.Visible = false;
        }

        private void show_panel(Panel submenu)
        {
            if (submenu.Visible == false)
            {
                hide_paneles();
                submenu.Visible = true;
            }
            else
            {
                submenu.Visible = false;
            }
        }


        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);




        private void menu_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Owner.Dispose();
            Application.Exit();
        }

        private void toptitulo_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void menu_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void main_panel_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void tilebar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void sidebar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }


        private void titulo_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }


        private void bclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void bmin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void sidebartimer_Tick(object sender, EventArgs e)
        {
            if (sidebarexpand)
            {
                toptitulo.Text = "[   ]";
                if (activeform != null) activeform.Close();
                hide_paneles();

                //si sidebar esta expandido, minimizar
                sidebar.Width -= 30;
                if (sidebar.Width == sidebar.MinimumSize.Width)
                {
                    sidebarexpand = false;
                    sidebartimer.Stop();
                }
            }
            else
            {
                sidebar.Width += 30;
                if (sidebar.Width == sidebar.MaximumSize.Width)
                {
                    sidebarexpand = true;
                    sidebartimer.Stop();
                }
            }
        }

        private void hamburger_Click_1(object sender, EventArgs e)
        {
            sidebartimer.Start();
        }

        private void botones_Click(object sender, EventArgs e)        {
            Button boton = (Button)sender;
            switch (boton.Tag.ToString())
            {
                case "1": show_panel(subaltas); break;
                case "2": show_panel(sublector); break;
                //case "3": toptitulo.Text = "[ Juntas ]"; openchildform(new navegador(main_panel.Width, main_panel.Height, log, pas, tipo_conex, "juntas")); break;
                case "3": toptitulo.Text = "[ Juntas ]"; capture4 = new juntas(main_panel.Width, main_panel.Height, log, pas, tipo_conex, "juntas", idadmin,marca,agencia); openchildform(capture4); break;
                case "4": toptitulo.Text = "[ Objetivos ]"; openchildform(new navegador(main_panel.Width, main_panel.Height, log, pas, tipo_conex, "objetivos")); break;
                case "5": toptitulo.Text = "[ Participantes ]"; openchildform(new navegador(main_panel.Width, main_panel.Height, log, pas, tipo_conex, "participantes")); break;
                case "6": toptitulo.Text = "[ Registrar Huella ]"; capture = new capturarhuella(main_panel.Width, main_panel.Height, log, pas, tipo_conex, "participantes_list", idadmin); openchildform(capture); break;
                case "7": toptitulo.Text = "[ Verificar Huella ]"; capture2 = new verificarhuella(main_panel.Width, main_panel.Height, log, pas, tipo_conex, "verificar_huella", idadmin); openchildform(capture2); break;
                case "8": toptitulo.Text = "[ Asistencia ]"; capture3 = new asistenciahuella(main_panel.Width, main_panel.Height, log, pas, tipo_conex, "asistencia_huella", idadmin); openchildform(capture3); break;
                case "9": toptitulo.Text = "[ Permisos ]"; openchildform(new navegador(main_panel.Width, main_panel.Height, log, pas, tipo_conex, "permisos")); break;
            }
        }

        private void openchildform(Form childform)
        {
            if (activeform != null)
            {
                activeform.Close();
            }
            activeform = childform;
            childform.TopLevel = false;
            childform.FormBorderStyle = FormBorderStyle.None;
            childform.Dock = DockStyle.Fill;
            childform.Width = main_panel.Width;
            childform.Height = main_panel.Height;
            main_panel.Controls.Add(childform);
            main_panel.Tag = childform;
            childform.BringToFront();
            if (childform.Text == "capturarhuella") capture.OnTemplate += this.OnTemplate;
            childform.Show();
        }

        
        private void OnTemplate(DPFP.Template template)
        {
            this.Invoke(new Function(delegate ()
            {
                Template = template;
                //VerifyButton.Enabled = SaveButton.Enabled = (Template != null);
                if (Template != null)
                {
                    //MessageBox.Show("El registro de las huellas se ha completado.", "Registro de huellas");
                    byte[] streamhuella = Template.Bytes;
                    //MessageBox.Show(capture.elid + " -- " + capture.elnombre);


                    if (tipo_conex)  //cliente intranet
                    {
                        cliente_intranet.serviciowebSoapClient cliente4 = new cliente_intranet.serviciowebSoapClient();
                        string resultado = cliente4.insert_update_huella(idadmin, capture.elid, capture.elnombre, streamhuella);
                        MessageBox.Show(resultado);
                    }
                    else  //cliente_internet internet
                    {
                        cliente_internet.serviciowebSoapClient cliente4 = new cliente_internet.serviciowebSoapClient();
                        string resultado = cliente4.insert_update_huella(idadmin, capture.elid, capture.elnombre, streamhuella);
                        MessageBox.Show(resultado);
                    }
                }
                else
                    MessageBox.Show("El registro de las huellas no se ha completado. Repita el Registro de las huellas.", "Registro de huellas");
            }));
        }

        private void manage_hover(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            boton.BackgroundImage = Properties.Resources.botonb;
        }

        private void managesub_hover(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            boton.BackgroundImage = Properties.Resources.botonc;
        }

        private void manage_leave(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            boton.BackgroundImage = null;
        }


    }
}
