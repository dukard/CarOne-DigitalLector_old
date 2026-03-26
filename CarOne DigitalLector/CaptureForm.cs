using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace CarOne_DigitalLector
{
    /* NOTE: This form is a base for the EnrollmentForm and the VerificationForm,
		All changes in the CaptureForm will be reflected in all its derived forms.
	*/
    public partial class CaptureForm : Form, DPFP.Capture.EventHandler
    {
        public string elid, elnombre;
        delegate void Function();   // a simple delegate for marshalling calls from event handlers to the GUI thread

        public CaptureForm()
        {
            InitializeComponent();
            panel.BackColor = Color.FromArgb(30, 255, 255, 255);
            //lbl1.Parent = panel;
            //lbl1.BackColor = lbl1.Parent.BackColor; ;
            //Prompt.BackgroundImage = Properties.Resources.sidebar03;
            //PromptLabel.BackColor= Color.FromArgb(80, 40, 80, 60);
            //Picture.BackColor = Color.Transparent;   
        }

        protected override void OnPaintBackground(PaintEventArgs e) { /*  */ }

        protected virtual void Init()
        {
            try
            {
                Capturer = new DPFP.Capture.Capture();				// Create a capture operation.

                if (null != Capturer)
                    Capturer.EventHandler = this;					// Subscribe for capturing events.
                else
                    SetPrompt("No se puede iniciar la operación de captura!");
            }
            catch
            {
                MessageBox.Show("No se puede iniciar la operación de captura!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected virtual void Process(DPFP.Sample Sample)
        {
            // Draw fingerprint sample image.
            DrawPicture(ConvertSampleToBitmap(Sample));
        }

        protected void Start()
        {
            if (null != Capturer)
            {
                try
                {
                    Capturer.StartCapture();
                    SetPrompt("Primero selecciona el Participante de la lista, y después, Usando el lector de Huella, Scanea la huella de tu dedo.");
                    //MessageBox.Show(dgv.Rows[dgv.CurrentRow.Index].Cells[0].Value.ToString());
                    elid = dgv.Rows[dgv.CurrentRow.Index].Cells[0].Value.ToString();
                    elnombre = dgv.Rows[dgv.CurrentRow.Index].Cells[1].Value.ToString();
                }
                catch
                {
                    SetPrompt("No se puede iniciar captura!");
                }
            }
        }

        protected void Stop()
        {
            if (null != Capturer)
            {
                try
                {
                    Capturer.StopCapture();
                }
                catch
                {
                    SetPrompt("No se puede terminar captura!");
                }
            }
        }

        #region Form Event Handlers:

        private void CaptureForm_Load(object sender, EventArgs e)
        {
            Init();
            Start();                                                // Start capture operation.
        }

        private void CaptureForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Stop();
        }
        #endregion

        #region EventHandler Members:

        public void OnComplete(object Capture, string ReaderSerialNumber, DPFP.Sample Sample)
        {
            MakeReport("La lectura de huella fué capturado.");
            SetPrompt("Scanea la misma huella de nuevo.");
            Process(Sample);
        }

        public void OnFingerGone(object Capture, string ReaderSerialNumber)
        {
            MakeReport("El dedo fué removido del lector." + "\r\n=======================");
        }

        public void OnFingerTouch(object Capture, string ReaderSerialNumber)
        {
            MakeReport("El lector fué tocado.");
        }

        public void OnReaderConnect(object Capture, string ReaderSerialNumber)
        {
            MakeReport("El lector fué conectado.");
        }

        public void OnReaderDisconnect(object Capture, string ReaderSerialNumber)
        {
            MakeReport("El lector fué desconectado.");
        }

        public void OnSampleQuality(object Capture, string ReaderSerialNumber, DPFP.Capture.CaptureFeedback CaptureFeedback)
        {
            if (CaptureFeedback == DPFP.Capture.CaptureFeedback.Good)
                MakeReport("La calidad de la muestra de la huella es buena.");
            else
                MakeReport("La calidad de la muestra de la huella es pobre.");
        }
        #endregion

        protected Bitmap ConvertSampleToBitmap(DPFP.Sample Sample)
        {
            DPFP.Capture.SampleConversion Convertor = new DPFP.Capture.SampleConversion();  // Create a sample convertor.
            Bitmap bitmap = null;                                                           // TODO: the size doesn't matter
            Convertor.ConvertToPicture(Sample, ref bitmap);                                 // TODO: return bitmap as a result
            return bitmap;
        }

        protected DPFP.FeatureSet ExtractFeatures(DPFP.Sample Sample, DPFP.Processing.DataPurpose Purpose)
        {
            DPFP.Processing.FeatureExtraction Extractor = new DPFP.Processing.FeatureExtraction();  // Create a feature extractor
            DPFP.Capture.CaptureFeedback feedback = DPFP.Capture.CaptureFeedback.None;
            DPFP.FeatureSet features = new DPFP.FeatureSet();
            Extractor.CreateFeatureSet(Sample, Purpose, ref feedback, ref features);            // TODO: return features as a result?
            if (feedback == DPFP.Capture.CaptureFeedback.Good)
                return features;
            else
                return null;
        }


        protected void llenar(bool tipoconect, string idadmin)
        {
            //MIENTRAS
            //fill_dgv("{\"participantesinfo\":[{\"id\":1,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Redes Sociales\",\"puesto\":\"Gerente General\",\"nombre\":\"juan carlos orantes osuna\",\"email\":\"caronesite@gmail.com\",\"telefono\":\"8117494646\",\"idadmin\":\"2\",\"login\":\"1\",\"pass\":\"1\",\"os\":\"android\",\"tokendevice\":\"c2SPzUg0R-GlqjPupfJvhz:APA91bGOlwChmd_UQfodthhN0Oe6KZAaN2ykG0xPmSp-s9_AE_xjajDLeFuiiKdjVv7tnRLJ6WmkGI6-OTv7z-zLMQN4ivPBzjOx9MmOx33yRNYrj3YbGmFFdb4dcx2VncHiyGYU9hyS\"},{\"id\":2,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Redes Sociales\",\"puesto\":\"Gerente de Ventas de Autos Nuevos\",\"nombre\":\"pedro paramo\",\"email\":\"jorantes@carone.com.mx\",\"telefono\":\"8117494646\",\"idadmin\":\"2\",\"login\":\"2\",\"pass\":\"2\",\"os\":\"android\",\"tokendevice\":\"\"},{\"id\":3,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Redes Sociales\",\"puesto\":\"Gerente de Ventas de Seminuevos\",\"nombre\":\"david gonzalez\",\"email\":\"caronesite@gmail.com\",\"telefono\":\"8117494646\",\"idadmin\":\"2\",\"login\":\"3\",\"pass\":\"3\",\"os\":\"android\",\"tokendevice\":\"\"},{\"id\":4,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Redes Sociales\",\"puesto\":\"Supervisor de Redes Sociales\",\"nombre\":\"saul pasos\",\"email\":\"tusk.linux@gmail.com\",\"telefono\":\"145874521\",\"idadmin\":\"2\",\"login\":\"4\",\"pass\":\"4\",\"os\":\"android\",\"tokendevice\":\"\"},{\"id\":5,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Redes Sociales\",\"puesto\":\"Supervisor de Mercadotecnia\",\"nombre\":\"jose alvarez\",\"email\":\"dukard@hotmail.com\",\"telefono\":\"8117494646\",\"idadmin\":\"2\",\"login\":\"5\",\"pass\":\"5\",\"os\":\"android\",\"tokendevice\":\"\"},{\"id\":6,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Autos Nuevos\",\"puesto\":\"Gerente General\",\"nombre\":\"proculo adame\",\"email\":\"procu@hotmail.com\",\"telefono\":\"4712589\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"6\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":7,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Autos Nuevos\",\"puesto\":\"Gerente de Ventas de Autos Nuevos\",\"nombre\":\"luis ansi\",\"email\":\"luisa@carone.com.mx\",\"telefono\":\"1587424\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"7\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":8,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Autos Nuevos\",\"puesto\":\"Gerente de HyP\",\"nombre\":\"marcos perez\",\"email\":\"mark@yahoo.com\",\"telefono\":\"78452169\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"8\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":9,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Autos Nuevos\",\"puesto\":\"Gerente Administrativo\",\"nombre\":\"hugo nuñez\",\"email\":\"hugo@gmail.com\",\"telefono\":\"1547823\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"9\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":10,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Autos Nuevos\",\"puesto\":\"Gerente de Ventas de Seminuevos\",\"nombre\":\"martin\",\"email\":\"lutero\",\"telefono\":\"15478641\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"10\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":11,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Autos Nuevos\",\"puesto\":\"Administracion de Ventas\",\"nombre\":\"lucas salazar\",\"email\":\"lucas@hotmail.com\",\"telefono\":\"168432158\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"11\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":12,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Hojalateria y Pintura\",\"puesto\":\"Gerente General\",\"nombre\":\"leonardo r\",\"email\":\"leonardo@gmail.com\",\"telefono\":\"11564889\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"12\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":13,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Hojalateria y Pintura\",\"puesto\":\"Gerente de Refacciones\",\"nombre\":\"daniel r\",\"email\":\"daniel@gmail.com\",\"telefono\":\"21321564\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"13\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":14,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Hojalateria y Pintura\",\"puesto\":\"Gerente de Almacen\",\"nombre\":\"mateo r\",\"email\":\"mateo@gmail.com\",\"telefono\":\"541866631\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"14\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":15,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Hojalateria y Pintura\",\"puesto\":\"Gerente de HyP\",\"nombre\":\"alejandro r\",\"email\":\"alex@gmail.com\",\"telefono\":\"78633114\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"15\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":16,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Hojalateria y Pintura\",\"puesto\":\"Gerente Administrativo\",\"nombre\":\"patricio r\",\"email\":\"patricio@gmail.com\",\"telefono\":\"11255884\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"16\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":17,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Hojalateria y Pintura\",\"puesto\":\"Supervisor de HyP\",\"nombre\":\"bob r\",\"email\":\"boby@gmail.com\",\"telefono\":\"515178565\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"17\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":18,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Hojalateria y Pintura\",\"puesto\":\"Supervisor de Mercadotecnia\",\"nombre\":\"pablo\",\"email\":\"pablin@gmail.com\",\"telefono\":\"21415554\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"18\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":19,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Seminuevos\",\"puesto\":\"Gerente General\",\"nombre\":\"manuel j\",\"email\":\"manuel@hotmail.com\",\"telefono\":\"16561561561\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"19\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":20,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Seminuevos\",\"puesto\":\"Gerente de Ventas de Seminuevos\",\"nombre\":\"alvaro j\",\"email\":\"alvaro@hotmail.com\",\"telefono\":\"165948352156\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"20\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":21,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Seminuevos\",\"puesto\":\"Gerente de Ventas de Autos Nuevos\",\"nombre\":\" adrian j\",\"email\":\"adrian@hotmail.com\",\"telefono\":\"65156489465\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"21\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":22,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Seminuevos\",\"puesto\":\"Gerente de HyP\",\"nombre\":\"mario j\",\"email\":\"mario@hotmail.com\",\"telefono\":\"56156168484161\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"22\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":23,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Seminuevos\",\"puesto\":\"Gerente de F&I\",\"nombre\":\"enzo j\",\"email\":\"enzo@hotmail.com\",\"telefono\":\"631561984\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"23\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":24,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Seminuevos\",\"puesto\":\"Supervisor de Redes Sociales\",\"nombre\":\"diego j\",\"email\":\"diego@hotmail.com\",\"telefono\":\"651561561\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"24\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":25,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Seminuevos\",\"puesto\":\"Supervisor de Mercadotecnia\",\"nombre\":\"maki\",\"email\":\"maki@hotmail.com\",\"telefono\":\"65156444\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"25\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":26,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"F&I\",\"puesto\":\"Gerente General\",\"nombre\":\"izan m\",\"email\":\"izan@yahoo.com\",\"telefono\":\"6516546854\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"26\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":27,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"F&I\",\"puesto\":\"Gerente de Ventas de Autos Nuevos\",\"nombre\":\"javier m\",\"email\":\"javier@yahoo.com\",\"telefono\":\"245561561\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"27\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":28,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"F&I\",\"puesto\":\"Supervisor de Ventas\",\"nombre\":\"davier m\",\"email\":\"davier@yahoo.com\",\"telefono\":\"651644165\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"28\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":29,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"F&I\",\"puesto\":\"Supervisor de Redes Sociales\",\"nombre\":\"bruno m\",\"email\":\"bruno@yahoo.com\",\"telefono\":\"651641651\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"29\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":30,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"F&I\",\"puesto\":\"Gerente de F&I\",\"nombre\":\"oliver m\",\"email\":\"oliver@yahoo.com\",\"telefono\":\"6516191\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"30\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":31,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"F&I\",\"puesto\":\"Gerente Administrativo\",\"nombre\":\"miguel m\",\"email\":\"miguel@yahoo.com\",\"telefono\":\"631651651651\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"31\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":32,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Servicio\",\"puesto\":\"Gerente General\",\"nombre\":\"antonio x\",\"email\":\"antonio@carone.com.mx\",\"telefono\":\"65156165156\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"32\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":33,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Servicio\",\"puesto\":\"Gerente de Servicio\",\"nombre\":\"marcos x\",\"email\":\"marcos@carone.com.mx\",\"telefono\":\"651561651\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"33\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":34,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Servicio\",\"puesto\":\"Jefe de Almacen\",\"nombre\":\"carlos x\",\"email\":\"carlos@carone.com.mx\",\"telefono\":\"156413156\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"34\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":35,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Servicio\",\"puesto\":\"Gerente Administrativo\",\"nombre\":\"angel x\",\"email\":\"angel@carone.com.mx\",\"telefono\":\"315648941\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"35\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":36,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Servicio\",\"puesto\":\"Gerente de Refacciones\",\"nombre\":\"gonzalo x\",\"email\":\"gonzalo@carone.com.mx\",\"telefono\":\"616518942\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"36\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":37,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Servicio\",\"puesto\":\"Jefe de Mecanicos\",\"nombre\":\"gael x\",\"email\":\"gael@carone.com.mx\",\"telefono\":\"316548946541\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"37\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":38,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Servicio\",\"puesto\":\"Responsable de BDC\",\"nombre\":\"sergio x\",\"email\":\"sergio@carone.com.mx\",\"telefono\":\"31561154\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"38\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":39,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Servicio\",\"puesto\":\"Responsable de Garantias\",\"nombre\":\"nicolas\",\"email\":\"nicolas@carone.com.mx\",\"telefono\":\"3156161561\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"39\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":40,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Refacciones\",\"puesto\":\"Gerente General\",\"nombre\":\"dylan l\",\"email\":\"dylan@gmail.com\",\"telefono\":\"65156156156\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"40\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":41,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Refacciones\",\"puesto\":\"Gerente de Refacciones\",\"nombre\":\"gabriel l\",\"email\":\"gabriel@gmail.com\",\"telefono\":\"6516514841\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"41\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":42,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Refacciones\",\"puesto\":\"Gerente de Almacen\",\"nombre\":\"jorge l\",\"email\":\"jorge@gmail.com\",\"telefono\":\"651651111\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"42\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":43,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Refacciones\",\"puesto\":\"Gerente de Servicio\",\"nombre\":\"adam l\",\"email\":\"adam@gmail.com\",\"telefono\":\"6516515618\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"43\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":44,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Refacciones\",\"puesto\":\"Gerente de HyP\",\"nombre\":\"erik l\",\"email\":\"erik@gmail.com\",\"telefono\":\"984132151\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"44\",\"os\":\"\",\"tokendevice\":\"\"},{\"id\":45,\"marca\":\"VOLKSWAGEN\",\"agencia\":\"GONZALITOS\",\"departamento\":\"Refacciones\",\"puesto\":\"Gerente Administrativo\",\"nombre\":\"samuel l\",\"email\":\"samuel@gmail.com\",\"telefono\":\"98418897\",\"idadmin\":\"2\",\"login\":\"\",\"pass\":\"45\",\"os\":\"\",\"tokendevice\":\"\"}]}");
            /////////////


            if (tipoconect)  //cliente intranet
            {
                cliente_intranet.serviciowebSoapClient cliente3 = new cliente_intranet.serviciowebSoapClient();
                string resultado = cliente3.participantes(idadmin);

                if (resultado.Substring(0, 7) == "Error: ") MessageBox.Show(resultado);
                else fill_dgv(resultado);
            }
            else  //cliente_internet internet
            {
                cliente_internet.serviciowebSoapClient cliente3 = new cliente_internet.serviciowebSoapClient();
                string resultado = cliente3.participantes(idadmin);

                if (resultado.Substring(0, 7) == "Error: ") MessageBox.Show(resultado);
                else fill_dgv(resultado);
            }

        
        }

        protected void fill_dgv(string resultado)
        {
            int n;
            dgv.Columns[0].Width = 50;
            dgv.Columns[1].Width = (dgv.Width - 150);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkGray;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("arial", 14, FontStyle.Bold);

            var json_obj = JsonConvert.DeserializeObject<dynamic>(resultado);

            foreach (var item in json_obj["participantesinfo"])
            {
                //MessageBox.Show(item["id"].ToString() + " -- " + item["nombre"].ToString());
                n = dgv.Rows.Add();
                dgv.Rows[n].Cells[0].Value = item["id"].ToString();
                dgv.Rows[n].Cells[1].Value = item["nombre"].ToString();
                dgv.Rows[n].DefaultCellStyle.ForeColor = Color.DarkGray;
                dgv.Rows[n].DefaultCellStyle.Font = new Font("arial", 12, FontStyle.Bold);
            }

            
        }


        protected void SetStatus(string status, int ancho, int altura)
        {
            this.Invoke(new Function(delegate () {
                StatusLine.Text = status;
            }));
        }

        protected void SetPrompt(string prompt)
        {
            this.Invoke(new Function(delegate () {
                Prompt.Text = prompt;
            }));
        }
        protected void MakeReport(string message)
        {
            this.Invoke(new Function(delegate () {
                StatusText.AppendText(message + "\r\n");
            }));
        }

        private void DrawPicture(Bitmap bitmap)
        {
            this.Invoke(new Function(delegate () {
                Picture.Image = new Bitmap(bitmap, Picture.Size);   // fit the image into the picture box
            }));
        }

       
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                //MessageBox.Show(dgv.Rows[e.RowIndex].Cells[0].Value.ToString() + " - " + dgv.Rows[e.RowIndex].Cells[1].Value.ToString());
                elid = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
                elnombre = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
        }

        private DPFP.Capture.Capture Capturer;


    }
}