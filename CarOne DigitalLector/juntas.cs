using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheArtOfDev.HtmlRenderer.Adapters.Entities;
using System.IO;
using System.Reflection;

namespace CarOne_DigitalLector
{
    public partial class juntas : Form
    {
        string login, password, idadmin,f_departamento,f_objetivo,marca,agencia,ids,quien,nombrearchivo, losarchivos = "";
        bool tconexion;
        TabControl tc;

        public juntas(int ancho, int altura, string log, string pas, bool tipoconex, string seccion, string idadmin,string marca,string agencia)
        {
            int i,j,ajuste;
            string[] pedazos,pedazos2;
            string resultado = "",losobjetivos = "";

            InitializeComponent();
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);            
            this.Width = ancho;
            this.Height = altura;            
            login = log;
            password = pas;
            tconexion = tipoconex;
            this.idadmin = idadmin;
            this.marca = marca;
            this.agencia = agencia;
            t4.Height = 280;


            /*Assembly ensamble = Assembly.GetExecutingAssembly();
            StreamReader reader = new StreamReader(ensamble.GetManifestResourceStream("waiting01.html"));
            wb01.DocumentText = reader.ReadToEnd();*/
            

            /*
            //MIENTRAS
            resultado = "Administracion||Autos Nuevos||F&I||Hojalateria y Pintura||Redes Sociales||Refacciones||Seminuevos||Servicio";
            losobjetivos = "{\"objetivosinfo\":[{\"departamento\":\"Administracion\",\"objetivo\":\"Eficientar el control Interno\"},{\"departamento\":\"Administracion\",\"objetivo\":\"Control de gastos\"},{\"departamento\":\"Administracion\",\"objetivo\":\"Contabilidad confiable y oportuna\"},{\"departamento\":\"Autos Nuevos\",\"objetivo\":\"Unidades nuevas de más de 180 días\"},{\"departamento\":\"Autos Nuevos\",\"objetivo\":\"Unidades Demos de más de 180 días\"},{\"departamento\":\"Autos Nuevos\",\"objetivo\":\"Inventario de unidades nuevas\"},{\"departamento\":\"Autos Nuevos\",\"objetivo\":\"Compra de unidades nuevas\"},{\"departamento\":\"Autos Nuevos\",\"objetivo\":\"Venta de productos de valor agregado\"},{\"departamento\":\"Autos Nuevos\",\"objetivo\":\"Toma de unidades seminuevas\"},{\"departamento\":\"Autos Nuevos\",\"objetivo\":\"Unidades facturadas no entregadas\"},{\"departamento\":\"Autos Nuevos\",\"objetivo\":\"Porcentaje de cierre por vendedor\"},{\"departamento\":\"F&I\",\"objetivo\":\"Ventas de productos de valor agregado\"},{\"departamento\":\"F&I\",\"objetivo\":\"Promedio de ventas de accesorios por unidad\"},{\"departamento\":\"F&I\",\"objetivo\":\"Venta de contratos con financieras\"},{\"departamento\":\"F&I\",\"objetivo\":\"Venta de contratos con bancos\"},{\"departamento\":\"F&I\",\"objetivo\":\"Venta de garantias extendidas\"},{\"departamento\":\"F&I\",\"objetivo\":\"Venta de accesorios\"},{\"departamento\":\"F&I\",\"objetivo\":\"Venta de seguros\"},{\"departamento\":\"F&I\",\"objetivo\":\"Que vendedor vende accesorios\"},{\"departamento\":\"F&I\",\"objetivo\":\"Penetracion con fin de marca\"},{\"departamento\":\"Hojalateria y Pintura\",\"objetivo\":\"Ordenes en proceso\"},{\"departamento\":\"Hojalateria y Pintura\",\"objetivo\":\"Ordenes con mas de 30 días\"},{\"departamento\":\"Hojalateria y Pintura\",\"objetivo\":\"Refacciones pendientes\"},{\"departamento\":\"Hojalateria y Pintura\",\"objetivo\":\"Ordenes canceladas\"},{\"departamento\":\"Hojalateria y Pintura\",\"objetivo\":\"Cantidad de unidades recibidas\"},{\"departamento\":\"Hojalateria y Pintura\",\"objetivo\":\"Periodo de venta por unidad\"},{\"departamento\":\"Hojalateria y Pintura\",\"objetivo\":\"Consumo de insumos\"},{\"departamento\":\"Hojalateria y Pintura\",\"objetivo\":\"% de utilidad por orden\"},{\"departamento\":\"Redes Sociales\",\"objetivo\":\"Verificar plan comercial pautado por unidad\"},{\"departamento\":\"Redes Sociales\",\"objetivo\":\"Conversión de visitas y ventas segun el FUNNEL\"},{\"departamento\":\"Redes Sociales\",\"objetivo\":\"Agendas trabajadas en tiempo y forma\"},{\"departamento\":\"Redes Sociales\",\"objetivo\":\"Atención y envio de documentos en los primeros 10 min. desde la llegada del LEAD\"},{\"departamento\":\"Redes Sociales\",\"objetivo\":\"Seguimiento de las grabaciones en el sistema 100%\"},{\"departamento\":\"Redes Sociales\",\"objetivo\":\"Contar con comentarios concretos en los seguimientos\"},{\"departamento\":\"Redes Sociales\",\"objetivo\":\"Documentos cargados y con buena calidad dentro del sistema\"},{\"departamento\":\"Refacciones\",\"objetivo\":\"Ventas al Día\"},{\"departamento\":\"Refacciones\",\"objetivo\":\"Compras\"},{\"departamento\":\"Refacciones\",\"objetivo\":\"Material obsoleto\"},{\"departamento\":\"Refacciones\",\"objetivo\":\"Inventario\"},{\"departamento\":\"Refacciones\",\"objetivo\":\"Pendientes de refacciones\"},{\"departamento\":\"Refacciones\",\"objetivo\":\"Cartera\"},{\"departamento\":\"Seminuevos\",\"objetivo\":\"Ventas al dia\"},{\"departamento\":\"Seminuevos\",\"objetivo\":\"Antigüedad de unidades\"},{\"departamento\":\"Seminuevos\",\"objetivo\":\"Toma de unidades\"},{\"departamento\":\"Seminuevos\",\"objetivo\":\"Promociones de redes sociales\"},{\"departamento\":\"Seminuevos\",\"objetivo\":\"Análisis de venta por vendedor\"},{\"departamento\":\"Seminuevos\",\"objetivo\":\"Porcentaje de tomas\"},{\"departamento\":\"Seminuevos\",\"objetivo\":\"Porcentaje de ventas\"},{\"departamento\":\"Servicio\",\"objetivo\":\"Ordenes en proceso\"},{\"departamento\":\"Servicio\",\"objetivo\":\"Citas Diarias\"},{\"departamento\":\"Servicio\",\"objetivo\":\"Ventas Adicionales\"},{\"departamento\":\"Servicio\",\"objetivo\":\"Promedio por orden\"},{\"departamento\":\"Servicio\",\"objetivo\":\"Ordenes en garantía\"},{\"departamento\":\"Servicio\",\"objetivo\":\"Ordenes internas\"},{\"departamento\":\"Servicio\",\"objetivo\":\"Cancelación de ordenes\"},{\"departamento\":\"Servicio\",\"objetivo\":\"Cartera de garantías\"}]}";
            */

            if (tconexion)  //cliente intranet
            {
                cliente_intranet.serviciowebSoapClient cliente5 = new cliente_intranet.serviciowebSoapClient();
                resultado = cliente5.getdepartamentos();

                if (resultado.Substring(0, 7) == "Error: ") { MessageBox.Show(resultado); return; }
            }
            else  //cliente_internet internet
            {
                cliente_internet.serviciowebSoapClient cliente5 = new cliente_internet.serviciowebSoapClient();
                resultado = cliente5.getdepartamentos();

                if (resultado.Substring(0, 7) == "Error: ") { MessageBox.Show(resultado); return; }
            }

            if (tconexion)  //cliente intranet
            {
                cliente_intranet.serviciowebSoapClient cliente5 = new cliente_intranet.serviciowebSoapClient();
                losobjetivos = cliente5.get_objetivos(idadmin);

                if (losobjetivos.Substring(0, 7) == "Error: ") { MessageBox.Show(losobjetivos); return; }
            }
            else  //cliente_internet internet
            {
                cliente_internet.serviciowebSoapClient cliente5 = new cliente_internet.serviciowebSoapClient();
                losobjetivos = cliente5.get_objetivos(idadmin);

                if (losobjetivos.Substring(0, 7) == "Error: ") { MessageBox.Show(losobjetivos); return; }
            }

            


            if (resultado!="")
            {
                pedazos = Regex.Split(resultado, "\\|\\|");
                tc = new TabControl();
                tc.Location = new Point(20, 20);
                pan1.Location= new Point(25, 40);
                //tc.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Left);
                tc.Width = (ancho - 30);
                tc.Height = (altura - 60);
                pan1.Width = (ancho - 55);
                pan1.Height = (altura - 40);
                //pan1.BackColor = Color.Transparent;
                //pan1.BackColor = Color.FromArgb(150, 0, 119, 255);
                pan1.BackColor = Color.FromArgb(150, 255, 255, 255);
                //tc.Appearance = TabAppearance.FlatButtons;
                tc.Font = new Font("arial", 12);
                tc.SelectedIndexChanged += new EventHandler(tc_SelectedIndexChanged);
                tc.DrawMode = TabDrawMode.OwnerDrawFixed;
                tc.DrawItem += tc_DrawItem;
                ajuste = 0;

                for (i = 0; i < pedazos.Length; i++)
                {
                    if (i == 0) f_departamento = pedazos[i];
                    TabPage myTabPage = new TabPage(pedazos[i]);
                    myTabPage.Tag = i;                    
                    myTabPage.BackgroundImage = Properties.Resources.plantilla02;
                    myTabPage.BackgroundImageLayout = ImageLayout.Stretch;
                    myTabPage.AutoScroll = true;

                    if (losobjetivos != "")
                    {
                        pedazos2 = Regex.Split(busca_objetivos(losobjetivos, pedazos[i]), "\\+\\+");

                        for (j = 0; j < pedazos2.Length; j++)
                        {
                            LinkLabel mylink = new LinkLabel();
                            mylink.Location = new Point(50, (50+ajuste));
                            mylink.Width = (ancho - 100);
                            mylink.Height = 30;
                            mylink.BackColor = Color.Transparent;
                            mylink.ForeColor = Color.White;
                            mylink.ActiveLinkColor = Color.Yellow;
                            mylink.VisitedLinkColor = Color.White;
                            mylink.LinkColor = Color.White;
                            mylink.Font = new Font("arial", 14);
                            mylink.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
                            mylink.Text = pedazos2[j];
                            mylink.LinkClicked += new LinkLabelLinkClickedEventHandler(mylink_LinkClicked);
                            myTabPage.Controls.Add(mylink);
                            ajuste += 30;
                        }

                        ajuste = 0;
                    }
                                        
                    tc.TabPages.Add(myTabPage);
                }

                this.Controls.Add(tc);
            }
        }

        private void tc_SelectedIndexChanged(Object sender, EventArgs e)
        {
            TabPage tp = tc.TabPages[tc.SelectedIndex];
            f_departamento = tp.Text;
        }

        private void mylink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            //MessageBox.Show("haz dado un click");


            string resultado2 = "";
            //MessageBox.Show(((LinkLabel)sender).Text);
            f_objetivo = ((LinkLabel)sender).Text;
            //MessageBox.Show(f_departamento + " - " + f_objetivo);
            t4.Visible = false;
            hide_botones();
            clean_inputs();
            bot1.Visible = true;
            bot2.Visible = true;

            dgv.DataSource = null;
            dgv.Rows.Clear();
            quien = "";

            //MIENTRAS
            //resultado2="";
            /////////////

            if (tconexion)  //cliente intranet
            {
                cliente_intranet.serviciowebSoapClient cliente6 = new cliente_intranet.serviciowebSoapClient();
               resultado2 = cliente6.get_juntas(idadmin, f_departamento, f_objetivo);

                if (resultado2.Substring(0, 7) == "Error: ") MessageBox.Show(resultado2);
                else fill_dgv(resultado2);
            }
            else  //cliente_internet internet
            {
                cliente_internet.serviciowebSoapClient cliente6 = new cliente_internet.serviciowebSoapClient();
                resultado2 = cliente6.get_juntas(idadmin, f_departamento, f_objetivo);

                if (resultado2.Substring(0, 7) == "Error: ") MessageBox.Show(resultado2);
                else fill_dgv(resultado2);
            }
            
            tc.Visible = false;
            pan1.Visible = true;
        }

        protected string busca_objetivos(string losobjetivos, string dpto)
        {
            string cad = "";
            var json_obj = JsonConvert.DeserializeObject<dynamic>(losobjetivos);

            foreach (var item in json_obj["objetivosinfo"])
            {
                if (item["departamento"].ToString() == dpto) cad += item["objetivo"].ToString() + "++";
            }

            if (cad != "") cad = cad.Substring(0, (cad.Length - 2));

            return cad;
        }



        private void bot1_Click(object sender, EventArgs e)
        {
            quien = "nuevo";
            clean_inputs();
            hide_botones();
            t4.Visible = true;
            bot3.Visible = true;
            bot4.Visible = true;
            nombrearchivo = "";
            tarchivo.Text = "";
            t1.Focus();
        }

        private void bot3_Click(object sender, EventArgs e)
        {            
            hide_botones();
            t4.Visible = false;
            bot1.Visible = true;
            bot2.Visible = true;
            nombrearchivo = "";
            tarchivo.Text = "";
        }

        private void bot6_Click(object sender, EventArgs e)
        {
            string resultado4;

            try
            {
                if (dgv.Rows.Count < 1) return;
                
                DialogResult dr = MessageBox.Show("Estas seguro de borrar el registro Id = " + dgv.Rows[dgv.CurrentRow.Index].Cells[0].Value.ToString() + "?", "Borrar Registro", MessageBoxButtons.YesNo);
               
                switch (dr)
                {
                    case DialogResult.Yes:
                        borrar_reg(dgv.Rows[dgv.CurrentRow.Index].Cells[0].Value.ToString());
                        break;
                    case DialogResult.No:
                        return;
                }
            }
            catch (Exception er)
            {
                MessageBox.Show(er.ToString());
                return;
            }

            dgv.DataSource = null;
            dgv.Rows.Clear();

            //MIENTRAS
            //resultado3="";
            /////////////

            if (tconexion)  //cliente intranet
            {
                cliente_internet.serviciowebSoapClient cliente10 = new cliente_internet.serviciowebSoapClient();
                resultado4 = cliente10.get_juntas(idadmin, f_departamento, f_objetivo);

                if (resultado4.Substring(0, 7) == "Error: ") MessageBox.Show(resultado4);
                else fill_dgv(resultado4);
            }
            else  //cliente_internet internet
            {
                cliente_internet.serviciowebSoapClient cliente10 = new cliente_internet.serviciowebSoapClient();
                resultado4 = cliente10.get_juntas(idadmin, f_departamento, f_objetivo);

                if (resultado4.Substring(0, 7) == "Error: ") MessageBox.Show(resultado4);
                else fill_dgv(resultado4);
            }

            hide_botones();
            t4.Visible = false;
            bot1.Visible = true;
            bot2.Visible = true;

        }

        protected void borrar_reg(string ids)
        {
            if (tconexion)  //cliente intranet
            {
                cliente_internet.serviciowebSoapClient cliente8 = new cliente_internet.serviciowebSoapClient();
                string res2 = cliente8.delete_juntas(ids);

                if (res2.Substring(0, 7) == "Error: ") MessageBox.Show(res2);
                else MessageBox.Show(res2);
            }
            else  //cliente_internet internet
            {
                cliente_internet.serviciowebSoapClient cliente8 = new cliente_internet.serviciowebSoapClient();
                string res2 = cliente8.delete_juntas(ids);

                if (res2.Substring(0, 7) == "Error: ") MessageBox.Show(res2);
                else MessageBox.Show(res2);
            }
        }

        private void b1_Click(object sender, EventArgs e)
        {
            //select file
            DialogResult result = ofd.ShowDialog();
            
            if (result == DialogResult.OK)
            {
                tarchivo.Text = ofd.FileName;
                nombrearchivo = ofd.SafeFileName;
            }
        }

        private void bot4_Click(object sender, EventArgs e)
        {
            string resultado3 = "";

            //TODAVIA NO
            /************
            if (quien == "nuevo")
            {
                if (tconexion)  //cliente intranet
                {
                    cliente_internet.serviciowebSoapClient cliente7 = new cliente_internet.serviciowebSoapClient();
                    String json_string = "{\"insertjuntasinfo\":[{\"idadmin\":" + idadmin + ",\"marca\":\"" + marca + "\",\"agencia\":\"" + agencia + "\",\"dpto\":\"" + f_departamento + "\",\"objetivo\":\"" + f_objetivo + "\",\"concepto\":\"" + t1.Text.Trim() + "\",\"responsable\":\"" + t2.Text.Trim() + "\",\"fechainicio\":\"" + dtp1.Text + "\",\"fechacompromiso\":\"" + dtp2.Text + "\",\"pavance\":\"" + t3.Text.Trim() + "\",\"fechajunta\":\"" + dtp3.Text + "\"}]}";
                    string res = cliente7.insert_juntas2(json_string);

                    if (res.Substring(0, 7) == "Error: ") MessageBox.Show(res);
                    else MessageBox.Show(res);
                }
                else  //cliente_internet internet
                {
                    cliente_internet.serviciowebSoapClient cliente7 = new cliente_internet.serviciowebSoapClient();
                    String json_string = "{\"insertjuntasinfo\":[{\"idadmin\":" + idadmin + ",\"marca\":\"" + marca + "\",\"agencia\":\"" + agencia + "\",\"dpto\":\"" + f_departamento + "\",\"objetivo\":\"" + f_objetivo + "\",\"concepto\":\"" + t1.Text.Trim() + "\",\"responsable\":\"" + t2.Text.Trim() + "\",\"fechainicio\":\"" + dtp1.Text + "\",\"fechacompromiso\":\"" + dtp2.Text + "\",\"pavance\":\"" + t3.Text.Trim() + "\",\"fechajunta\":\"" + dtp3.Text + "\"}]}";
                    string res = cliente7.insert_juntas2(json_string);

                    if (res.Substring(0, 7) == "Error: ") MessageBox.Show(res);
                    else MessageBox.Show(res);
                }
            }
            else if (quien == "editar")
            {
                if (tconexion)  //cliente intranet
                {
                    cliente_internet.serviciowebSoapClient cliente7 = new cliente_internet.serviciowebSoapClient();                    
                    string res = cliente7.update_juntas(ids, t1.Text.Trim(), t2.Text.Trim(), dtp1.Text, dtp2.Text, t3.Text.Trim(), dtp3.Text);

                    if (res.Substring(0, 7) == "Error: ") MessageBox.Show(res);
                    else MessageBox.Show(res);
                }
                else  //cliente_internet internet
                {
                    cliente_internet.serviciowebSoapClient cliente7 = new cliente_internet.serviciowebSoapClient();
                    string res = cliente7.update_juntas(ids, t1.Text.Trim(), t2.Text.Trim(), dtp1.Text, dtp2.Text, t3.Text.Trim(), dtp3.Text);

                    if (res.Substring(0, 7) == "Error: ") MessageBox.Show(res);
                    else MessageBox.Show(res);
                }
            }******/

            byte[] bytes=null;

            if (tarchivo.Text.Trim()!="") bytes = GetBytesByPath(tarchivo.Text.Trim());

            if (quien == "nuevo")
            {
                if (tconexion)  //cliente intranet
                {
                    cliente_internet.serviciowebSoapClient cliente7 = new cliente_internet.serviciowebSoapClient();
                    string res = cliente7.insert_juntas3(idadmin, marca, agencia, f_departamento, f_objetivo, t1.Text.Trim(), t2.Text.Trim(), dtp1.Text, dtp2.Text, t3.Text.Trim(), dtp3.Text,nombrearchivo, bytes);

                    if (res.Substring(0, 7) == "Error: ")
                    {
                        MessageBox.Show(res);
                        return;
                    }
                    else MessageBox.Show(res);
                }
                else  //cliente_internet internet
                {
                    cliente_internet.serviciowebSoapClient cliente7 = new cliente_internet.serviciowebSoapClient();
                    string res = cliente7.insert_juntas3(idadmin, marca, agencia, f_departamento, f_objetivo, t1.Text.Trim(), t2.Text.Trim(), dtp1.Text, dtp2.Text, t3.Text.Trim(), dtp3.Text, nombrearchivo, bytes);

                    if (res.Substring(0, 7) == "Error: ")
                    {
                        MessageBox.Show(res);
                        return;
                    }
                    else MessageBox.Show(res);
                }
            }
            else if(quien=="editar")
            {
                if (tconexion)  //cliente intranet
                {
                    cliente_internet.serviciowebSoapClient cliente7 = new cliente_internet.serviciowebSoapClient();
                    string res = cliente7.update_juntas3(ids,t1.Text.Trim(), t2.Text.Trim(), dtp1.Text, dtp2.Text, t3.Text.Trim(), dtp3.Text, nombrearchivo, bytes);

                    if (res.Substring(0, 7) == "Error: ")
                    {
                        MessageBox.Show(res);
                        return;
                    }
                    else MessageBox.Show(res);
                }
                else  //cliente_internet internet
                {
                    cliente_internet.serviciowebSoapClient cliente7 = new cliente_internet.serviciowebSoapClient();
                    string res = cliente7.update_juntas3(ids,t1.Text.Trim(), t2.Text.Trim(), dtp1.Text, dtp2.Text, t3.Text.Trim(), dtp3.Text, nombrearchivo, bytes);

                    if (res.Substring(0, 7) == "Error: ")
                    {
                        MessageBox.Show(res);
                        return;
                    }
                    else MessageBox.Show(res);
                }
            }

            dgv.DataSource = null;
            dgv.Rows.Clear();

            //MIENTRAS
            //resultado3="";
            /////////////

            if (tconexion)  //cliente intranet
            {
                cliente_internet.serviciowebSoapClient cliente8 = new cliente_internet.serviciowebSoapClient();
                resultado3 = cliente8.get_juntas(idadmin, f_departamento, f_objetivo);

                if (resultado3.Substring(0, 7) == "Error: ") MessageBox.Show(resultado3);
                else fill_dgv(resultado3);
            }
            else  //cliente_internet internet
            {
                cliente_internet.serviciowebSoapClient cliente8 = new cliente_internet.serviciowebSoapClient();
                resultado3 = cliente8.get_juntas(idadmin, f_departamento, f_objetivo);

                if (resultado3.Substring(0, 7) == "Error: ") MessageBox.Show(resultado3);
                else fill_dgv(resultado3);
            }

            

            hide_botones();
            t4.Visible = false;
            bot1.Visible = true;
            bot2.Visible = true;
            
        }

        public static byte[] GetBytesByPath(string path)
        {
            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            byte[] bytes = br.ReadBytes((int)fs.Length);
            fs.Flush();
            fs.Close();
            return bytes;
        }



        private void bot5_Click(object sender, EventArgs e)
        {
            pan1.Visible = false;
            tc.Visible = true;
            nombrearchivo = "";
            tarchivo.Text = "";
        }

        protected void clean_inputs()
        {
            t1.Text = "";
            t2.Text = "";
            t3.Text = "";
            dtp1.Text = "";
            dtp2.Text = "";
            dtp3.Text = "";            
        }

        private void bot2_Click(object sender, EventArgs e)
        {
            quien = "editar";
            ids= dgv.Rows[dgv.CurrentRow.Index].Cells[0].Value.ToString();
            t1.Text= dgv.Rows[dgv.CurrentRow.Index].Cells[1].Value.ToString();
            t2.Text = dgv.Rows[dgv.CurrentRow.Index].Cells[2].Value.ToString();
            dtp1.Text= dgv.Rows[dgv.CurrentRow.Index].Cells[3].Value.ToString();
            dtp2.Text = dgv.Rows[dgv.CurrentRow.Index].Cells[4].Value.ToString();
            t3.Text = dgv.Rows[dgv.CurrentRow.Index].Cells[5].Value.ToString();
            dtp3.Text = dgv.Rows[dgv.CurrentRow.Index].Cells[6].Value.ToString();
            nombrearchivo = "";
            tarchivo.Text = "";
            hide_botones();
            t4.Visible = true;
            bot3.Visible = true;
            bot4.Visible = true;
            t1.Focus();
        }

        protected void hide_botones()
        {
            t4.Visible = false;
            bot1.Visible = false;
            bot2.Visible = false;
            bot3.Visible = false;
            bot4.Visible = false;
        }

        
        protected override void OnPaintBackground(PaintEventArgs e) { /*  */ }

        private void tc_DrawItem(object sender, DrawItemEventArgs e)
        {
            SolidBrush RedTextBrush = new SolidBrush(Color.Red);


            e.DrawBackground();
            Color tabTextColor = Color.FromArgb(5, 255, 255, 255);
            var color = Color.FromArgb(100, 1, 84, 153);
            TextRenderer.DrawText(e.Graphics, tc.TabPages[e.Index].Text, e.Font, e.Bounds, color);

            /*Font BoldFont = new Font(tc.Font.Name, tc.Font.Size, FontStyle.Regular);
            SolidBrush RedTextBrush = new SolidBrush(Color.Red);
            Rectangle HeaderRect = tc.GetTabRect(e.Index);
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            e.Graphics.DrawString(tc.TabPages[e.Index].Text, BoldFont, RedTextBrush, HeaderRect, sf);
            */
        }

        protected void fill_dgv(string resultado)
        {
            int n;
            string narchivo;

            dgv.DataSource = null;
            dgv.Rows.Clear();

            dgv.Columns[0].Width = 50;
            dgv.Columns[1].Width = (dgv.Width - 150);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkGray;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("arial", 10, FontStyle.Bold);

            var json_obj = JsonConvert.DeserializeObject<dynamic>(resultado);

            foreach (var item in json_obj["lasjuntasinfo"])
            {                
                //MessageBox.Show(item["id"].ToString() + " -- " + item["nombre"].ToString());
                n = dgv.Rows.Add();
                dgv.Rows[n].Cells[0].Value = item["id"].ToString();
                dgv.Rows[n].Cells[1].Value = item["concepto"].ToString();
                dgv.Rows[n].Cells[2].Value = item["responsable"].ToString();
                dgv.Rows[n].Cells[3].Value = item["fechainicio"].ToString();
                dgv.Rows[n].Cells[4].Value = item["fechacompromiso"].ToString();
                dgv.Rows[n].Cells[5].Value = item["pavance"].ToString();
                dgv.Rows[n].Cells[6].Value = item["fechajunta"].ToString();

                narchivo = "";
                narchivo = buscar_nom_arch(item["id"].ToString());

                if (narchivo != "")
                {
                    DataGridViewButtonColumn archiveButtonColumn = new DataGridViewButtonColumn();
                    archiveButtonColumn.UseColumnTextForButtonValue = false;
                    archiveButtonColumn.Name = "Archivo";
                    archiveButtonColumn.Text = narchivo;
                    int columnIndex = 7;

                    if (dgv.Columns["Archivo"] == null)
                    {
                        dgv.Columns.Insert(columnIndex, archiveButtonColumn);
                    }

                    dgv.Rows[n].Cells[7].Value = narchivo;
                }
                
                dgv.Rows[n].DefaultCellStyle.ForeColor = Color.DarkGray;
                dgv.Rows[n].DefaultCellStyle.Font = new Font("arial", 10, FontStyle.Bold);
            }


            dgv.CellClick += dgv_CellClick;
        }

        private string buscar_nom_arch(string idlasjuntas)
        {

            if (tconexion)  //cliente intranet
            {
                cliente_intranet.serviciowebSoapClient cliente5 = new cliente_intranet.serviciowebSoapClient();
                losarchivos = cliente5.get_archivos();

                if (losarchivos.Substring(0, 7) == "Error: ")
                {

                    if (losarchivos != "Error: Sin Datos")
                    {
                        MessageBox.Show(losarchivos);
                        return "";
                    }

                    losarchivos = "";
                }
            }
            else  //cliente_internet internet
            {
                cliente_internet.serviciowebSoapClient cliente5 = new cliente_internet.serviciowebSoapClient();
                losarchivos = cliente5.get_archivos();

                if (losarchivos.Substring(0, 7) == "Error: ")
                {
                    if (losarchivos != "Error: Sin Datos")
                    {
                        MessageBox.Show(losarchivos);
                        return "";
                    }

                    losarchivos = "";
                }
            }

            if (losarchivos != "")
            {
                var json_obj = JsonConvert.DeserializeObject<dynamic>(losarchivos);

                foreach (var item in json_obj["losarchivosinfo"])
                {
                    if (idlasjuntas == item["idlasjuntas"].ToString()) return item["nombrearchivo"].ToString();
                }
            }

            return "";
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgv.ColumnCount > 7)
                {
                    if (e.ColumnIndex == dgv.Columns["Archivo"].Index)
                    {
                        if (dgv.Rows[dgv.CurrentRow.Index].Cells[7].Value != null)
                        {
                            //MessageBox.Show(dgv.Rows[dgv.CurrentRow.Index].Cells[7].Value.ToString());
                            modal_downloadfile mdf = new modal_downloadfile(tconexion, dgv.Rows[dgv.CurrentRow.Index].Cells[7].Value.ToString());
                            mdf.ShowDialog(this);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }



    }
}
