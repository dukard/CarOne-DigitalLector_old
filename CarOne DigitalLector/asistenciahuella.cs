using DPFP;
using DPFP.Verification;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarOne_DigitalLector
{
    public partial class asistenciahuella : VerificarForm2
    {
        private DPFP.Template Template2;
        private DPFP.Verification.Verification Verificador;
        string login, password, idadmin;
        bool tconexion;


        public asistenciahuella(int ancho, int altura, string log, string pas, bool tipoconex, string seccion, string idadmin)
        {
            InitializeComponent();
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);

            this.Width = ancho;
            this.Height = altura;
            login = log;
            password = pas;
            tconexion = tipoconex;
            this.idadmin = idadmin;
        }

        protected override void Init()
        {
            base.Init();
            base.Text = "Verificacion de huella dactilar.";
            Verificador = new DPFP.Verification.Verification();
            UpdateStatus(0);
        }

        private void UpdateStatus(int FAR)
        {
            SetStatus(String.Format("Rango de aceptación de falsedad (FAR) = {0}", FAR));
        }

        protected override void Process(DPFP.Sample Sample)
        {
            base.Process(Sample);

            // Process the sample and create a feature set for the enrollment purpose.
            DPFP.FeatureSet features = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Verification);

            // Check quality of the sample and start verification if it's good
            // TODO: move to a separate task
            if (features != null)
            {
                // Compare the feature set with our template
                DPFP.Verification.Verification.Result result = new DPFP.Verification.Verification.Result();
                DPFP.Template template = new DPFP.Template();
                Stream stream;
                byte[] newbytefile;
                string resultado = "";

                ///////MIENTRAS
                //resultado = "{\"reghuellainfo\":[{\"nombre\":\"juan carlos orantes osuna\",\"huellabyte\":\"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\"}]}";


                if (tconexion)  //cliente intranet
                {
                    cliente_intranet.serviciowebSoapClient cliente5 = new cliente_intranet.serviciowebSoapClient();
                    resultado = cliente5.leer_reghuella(idadmin);

                    if (resultado.Substring(0, 7) == "Error: ")
                    {
                        MessageBox.Show(resultado);
                        return;
                    }
                }
                else  //cliente_internet internet
                {
                    cliente_internet.serviciowebSoapClient cliente5 = new cliente_internet.serviciowebSoapClient();
                    resultado = cliente5.leer_reghuella(idadmin);

                    if (resultado.Substring(0, 7) == "Error: ")
                    {
                        MessageBox.Show(resultado);
                        return;
                    }
                }

                if (resultado != "")
                {
                    var json_obj = JsonConvert.DeserializeObject<dynamic>(resultado);

                    foreach (var item in json_obj["reghuellainfo"])
                    {
                        //MessageBox.Show(item["nombre"].ToString() + " -- " + item["huellabyte"].ToString());
                        newbytefile = Convert.FromBase64String(item["huellabyte"].ToString());
                        stream = new MemoryStream(newbytefile);
                        template = new DPFP.Template(stream);
                        Verificador.Verify(features, template, ref result);
                        UpdateStatus(result.FARAchieved);
                        string idparticipante = item["idparticipante"].ToString();

                        if (result.Verified)
                        {
                            resultado = "";

                            if (tconexion)  //cliente intranet
                            {
                                cliente_intranet.serviciowebSoapClient cliente5 = new cliente_intranet.serviciowebSoapClient();
                                resultado = cliente5.reg_asistencia(idadmin, idparticipante);

                                if (resultado.Substring(0, 7) == "Error: ")
                                {
                                    MessageBox.Show(resultado);
                                    return;
                                }
                            }
                            else  //cliente_internet internet
                            {
                                cliente_internet.serviciowebSoapClient cliente5 = new cliente_internet.serviciowebSoapClient();
                                resultado = cliente5.reg_asistencia(idadmin, idparticipante);

                                if (resultado.Substring(0, 7) == "Error: ")
                                {
                                    MessageBox.Show(resultado);
                                    return;
                                }
                            }


                            MakeReport(item["nombre"].ToString() + ". Tu asistencia Fué Registrada.");
                            break;
                            //return;
                        }

                    }
                }





                /////////////////////
                /*Verificator.Verify(features, Template, ref result);
                UpdateStatus(result.FARAchieved);
                if (result.Verified)
                    MakeReport("The fingerprint was VERIFIED.");
                else
                    MakeReport("The fingerprint was NOT VERIFIED.");
                */
                ////////////////////////
            }
        }



        public void Verify(DPFP.Template template2)
        {
            Template2 = template2;
            ShowDialog();
        }








    }
}
