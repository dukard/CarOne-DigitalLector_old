using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarOne_DigitalLector
{
    public partial class capturarhuella : CaptureForm
    {
        public delegate void OnTemplateEventHandler(DPFP.Template template);
        public event OnTemplateEventHandler OnTemplate;
        string login, password, idadmin;
        bool tconexion;


        public capturarhuella(int ancho, int altura, string log, string pas, bool tipoconex, string seccion, string idadmin)
        {
            InitializeComponent();
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);

            this.Width = ancho;
            this.Height = altura;
            //this.BackColor = Color.FromArgb(0, 40, 80, 80);
            //if (tipoconex) tipo = "http://192.168.11.171:8880/";
            //else tipo = "http://prospectos.carone.com.mx:8880/";
            login = log;
            password = pas;
            tconexion = tipoconex;
            this.idadmin = idadmin;
            llenar(tipoconex, idadmin);
        }

        //protected override void OnPaintBackground(PaintEventArgs e) { /**/ }

        protected override void Init()
        {
            base.Init();
            base.Text = "Captura de huellas dactilares";
            Enroller = new DPFP.Processing.Enrollment();            // Create an enrollment.
            UpdateStatus();
        }

        protected override void Process(DPFP.Sample Sample)
        {
            base.Process(Sample);

            // Process the sample and create a feature set for the enrollment purpose.
            DPFP.FeatureSet features = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Enrollment);

            // Check quality of the sample and add to enroller if it's good
            if (features != null) try
                {
                    MakeReport("La huella fué agregada.");
                    Enroller.AddFeatures(features);     // Add feature set to template.
                }
                finally
                {
                    UpdateStatus();

                    // Check if template has been created.
                    switch (Enroller.TemplateStatus)
                    {
                        case DPFP.Processing.Enrollment.Status.Ready:   // report success and stop capturing
                            OnTemplate(Enroller.Template);
                            SetPrompt("Registro de Huella Completado.");
                            //MessageBox.Show(elid + " -- " + elnombre);
                            Stop();
                            break;

                        case DPFP.Processing.Enrollment.Status.Failed:  // report failure and restart capturing
                            Enroller.Clear();
                            Stop();
                            UpdateStatus();
                            OnTemplate(null);
                            Start();
                            break;
                    }
                }
        }

        private void UpdateStatus()
        {
            // Show number of samples needed.
            SetStatus(String.Format("Lecturas de huellas necesarias: {0}", Enroller.FeaturesNeeded), this.Width, this.Height);
        }

        private DPFP.Processing.Enrollment Enroller;




    }
}
